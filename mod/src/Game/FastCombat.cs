using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Nodes.Screens.PauseMenu;
using MegaCrit.Sts2.Core.Nodes.Screens.Settings;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Managers;
using MegaCrit.Sts2.Core.Settings;

namespace StsTools.Game;

/// <summary>
/// Option « Fast mode » (onglet Mod des options du jeu) : en combat, plus aucune animation qui rallonge le combat.
/// Pendant un combat, la vitesse du jeu passe au mode Instant prévu par le jeu (commande de console « instant ») :
/// attentes des commandes (attaques, effets, intentions, tours des ennemis), cartes qui changent de pile, morts. Le
/// réglage du joueur (Normal ou Fast) revient dès la fin du combat et c'est toujours lui qui est sauvegardé.
/// Les déplacements de cartes que le combat attend (pioche, défausse, carte jouée, épuisée, pouvoir) vont
/// <see cref="TweenSpeed"/> fois plus vite : ce sont les tweens attendus avec la salle de combat pour propriétaire.
/// Aussi pendant « Save and Quit » (menu pause) et « Continue » (menu principal), du clic jusqu'au fondu d'entrée qui
/// les termine (menu principal, ou partie chargée) : pas de fondu de sortie ni d'entrée, entrée dans la salle sans
/// animation.
/// Les animations qui ne font rien attendre restent celles du réglage du joueur : apparition des barres de vie et du
/// Block, effet de disparition des monstres morts, effets visuels des cartes et des attaques.
/// </summary>
public static class FastCombat
{
    private static bool _installed;

    /// <summary>Réglage du joueur pendant que le jeu est en Instant ; null hors d'un combat accéléré.</summary>
    private static FastModeType? _saved;

    private static PrefsSave? Prefs => SaveManager.Instance?.PrefsSave;

    /// <summary>Accélération des tweens que le combat attend.</summary>
    private const float TweenSpeed = 10;

    /// <summary>
    /// Tween attendu par le combat (propriétaire : la salle de combat ; les effets visuels attendent les leurs, avec
    /// eux-mêmes pour propriétaire, et ne sont pas touchés) : joué plus vite.
    /// </summary>
    [HarmonyPatch(typeof(TweenHelper), nameof(TweenHelper.AwaitFinished))]
    public static class AwaitedTweenPatch
    {
        public static void Prefix(Tween tween, Node owner)
        {
            if (_saved != null && owner is NCombatRoom && tween != null && tween.IsValid())
                tween.SetSpeedScale(TweenSpeed);
        }
    }

    public static void Install()
    {
        if (_installed || Engine.GetMainLoop() is not SceneTree tree)
            return;
        _installed = true;
        tree.ProcessFrame += Update;
    }

    /// <summary>
    /// « Save and Quit » ou « Continue » cliqué, fondu d'entrée qui le termine pas encore parti ; date du clic (secours
    /// si ce fondu n'arrive pas : erreur de chargement).
    /// </summary>
    private static ulong? _transition;

    private const ulong TransitionTimeoutMs = 20000;

    /// <summary>Instant tout de suite : le fondu de sortie part dans le même appel que le clic.</summary>
    private static void BeginTransition()
    {
        if (!ModOptions.FastCombat)
            return;
        _transition = Time.GetTicksMsec();
        Update();
    }

    [HarmonyPatch(typeof(NPauseMenu), "OnSaveAndQuitButtonPressed")]
    public static class SaveAndQuitPatch
    {
        public static void Prefix() => BeginTransition();
    }

    [HarmonyPatch(typeof(NMainMenu), "OnContinueButtonPressed")]
    public static class ContinuePatch
    {
        public static void Prefix() => BeginTransition();
    }

    /// <summary>
    /// Fondu d'entrée (menu principal après Save and Quit, partie après Continue) : fait tout de suite en Instant, il
    /// termine le passage ; le réglage du joueur revient à l'image suivante (hors combat).
    /// </summary>
    [HarmonyPatch(typeof(NTransition), nameof(NTransition.FadeIn))]
    public static class FadeInPatch
    {
        public static void Postfix() => _transition = null;
    }

    private static void Update()
    {
        try
        {
            if (Prefs is not { } prefs)
                return;
            if (_transition is { } since && Time.GetTicksMsec() - since > TransitionTimeoutMs)
                _transition = null;
            bool wanted = ModOptions.FastCombat && (CombatManager.Instance is { IsInProgress: true } || _transition != null);
            if (wanted)
            {
                // Réglage changé pendant le combat (options du jeu) : c'est lui qui reviendra
                if (prefs.FastMode != FastModeType.Instant)
                {
                    _saved = prefs.FastMode;
                    prefs.FastMode = FastModeType.Instant;
                }
            }
            else
                Restore();
        }
        catch (Exception e)
        {
            Log.Warn($"[{ModEntry.Id}] fast mode: {e.Message}");
        }
    }

    private static void Restore()
    {
        if (_saved is not { } real || Prefs is not { } prefs)
            return;
        if (prefs.FastMode == FastModeType.Instant)
            prefs.FastMode = real;
        _saved = null;
    }

    /// <summary>Le réglage du joueur, le temps d'un appel ; vrai s'il faudra remettre Instant après.</summary>
    private static bool Suspend()
    {
        if (_saved is not { } real || Prefs is not { FastMode: FastModeType.Instant } prefs)
            return false;
        prefs.FastMode = real;
        return true;
    }

    private static void Resume(bool suspended)
    {
        if (suspended && _saved != null && Prefs is { } prefs)
            prefs.FastMode = FastModeType.Instant;
    }

    /// <summary>Le fichier des préférences garde toujours le réglage du joueur, jamais Instant.</summary>
    [HarmonyPatch(typeof(PrefsSaveManager), nameof(PrefsSaveManager.SavePrefs))]
    public static class SavePrefsPatch
    {
        public static void Prefix(out bool __state) => __state = Suspend();

        public static void Finalizer(bool __state) => Resume(__state);
    }

    /// <summary>Case Fast mode des options ouverte pendant un combat : elle montre le réglage du joueur.</summary>
    [HarmonyPatch(typeof(NFastModeTickbox), nameof(NFastModeTickbox.SetFromSettings))]
    public static class TickboxPatch
    {
        public static void Prefix(out bool __state) => __state = Suspend();

        public static void Finalizer(bool __state) => Resume(__state);
    }

    // Animations qui ne font rien attendre : celles du réglage du joueur

    [HarmonyPatch(typeof(NCreatureStateDisplay), nameof(NCreatureStateDisplay.AnimateIn))]
    public static class HealthBarInPatch
    {
        public static void Prefix(out bool __state) => __state = Suspend();

        public static void Finalizer(bool __state) => Resume(__state);
    }

    [HarmonyPatch(typeof(NCreatureStateDisplay), nameof(NCreatureStateDisplay.AnimateOut))]
    public static class HealthBarOutPatch
    {
        public static void Prefix(out bool __state) => __state = Suspend();

        public static void Finalizer(bool __state) => Resume(__state);
    }

    [HarmonyPatch(typeof(NHealthBar), nameof(NHealthBar.AnimateInBlock))]
    public static class BlockInPatch
    {
        public static void Prefix(out bool __state) => __state = Suspend();

        public static void Finalizer(bool __state) => Resume(__state);
    }

    /// <summary>Effet de disparition d'un monstre mort : joué à côté, le combat ne l'attend pas en Instant.</summary>
    [HarmonyPatch]
    public static class DeathVfxPatch
    {
        // Les deux surcharges (un monstre, ou plusieurs à la fois) : nommée seule, Harmony refusait de choisir
        public static IEnumerable<MethodBase> TargetMethods() =>
            AccessTools.GetDeclaredMethods(typeof(NMonsterDeathVfx)).Where(m => m.Name == nameof(NMonsterDeathVfx.Create));

        public static void Prefix(out bool __state) => __state = Suspend();

        public static void Finalizer(bool __state) => Resume(__state);
    }
}
