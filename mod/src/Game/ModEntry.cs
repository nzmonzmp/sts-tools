using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace StsTools.Game;

/// <summary>Point d'entrée appelé par le ModManager du jeu au démarrage.</summary>
[ModInitializer(nameof(Init))]
public static class ModEntry
{
    public const string Id = "StsTools";

    public static Harmony? Harmony { get; private set; }

    public static void Init()
    {
        // En premier : archive la session précédente si elle a planté, journal de celle-ci
        BugReport.Start();
        Harmony = new Harmony("nzmonzmp." + Id);
        // Seulement les patchs nécessaires avant le menu principal (EarlyPatch) ; les autres une fois le menu affiché
        foreach (var type in AccessTools.GetTypesFromAssembly(typeof(ModEntry).Assembly))
            if (type.IsDefined(typeof(EarlyPatchAttribute), false))
                Harmony.CreateClassProcessor(type).Patch();
#if TESTBRIDGE
        TestBridge.Start();
#endif
        Log.Info($"[{Id}] initialized");
    }

    private static bool _latePatched;

    /// <summary>Patch du pont de test (sauvegardes bloquées pendant une partie de test…) : gardé en mode pont seul.</summary>
    private static bool IsBridgePatch(Type type)
    {
#if TESTBRIDGE
        for (var t = type.DeclaringType; t != null; t = t.DeclaringType)
            if (t == typeof(TestBridge))
                return true;
#endif
        return false;
    }

#if TESTBRIDGE
    /// <summary>
    /// Build de test, fichier test/pont-seul présent (parties démo de sts2-coach) : seuls le pont de test et les
    /// patchs du démarrage (sauvegardes normales) ; aucune fonction du mod ne se mêle de la partie.
    /// </summary>
    public static bool PontSeul => File.Exists(ProjectSettings.GlobalizePath("user://StsTools/test/pont-seul"));
#else
    public static bool PontSeul => false;
#endif

    /// <summary>
    /// Tous les autres patchs, posés au premier affichage du menu principal : posés au démarrage, ils ralentissaient
    /// l'initialisation du jeu, qui se bloquait alors (écran noir) une fois sur trois ou quatre avant le menu.
    /// </summary>
    public static void ApplyLatePatches()
    {
        if (_latePatched || Harmony == null)
            return;
        _latePatched = true;
#if TESTBRIDGE
        // Si l'arbre de scène n'existait pas encore à l'initialisation du mod
        TestBridge.Start();
#endif
        if (PontSeul)
            Log.Warn($"[{Id}] bridge only: mod features off (test/pont-seul), test bridge patches kept (saves blocked in test runs)");
        foreach (var type in AccessTools.GetTypesFromAssembly(typeof(ModEntry).Assembly))
            if (type.IsDefined(typeof(HarmonyPatch), false) && !type.IsDefined(typeof(EarlyPatchAttribute), false)
                && (!PontSeul || IsBridgePatch(type)))
                try
                {
                    Harmony.CreateClassProcessor(type).Patch();
                }
                catch (Exception e)
                {
                    Log.Warn($"[{Id}] cannot apply {type.Name}: {e.Message}");
                }
    }
}

/// <summary>
/// Patch posé dès le démarrage du jeu (sauvegardes, menu principal) ; les autres le sont une fois le menu affiché
/// (<see cref="ModEntry.ApplyLatePatches"/>).
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class EarlyPatchAttribute : Attribute;
