using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace StsTools.Game;

/// <summary>
/// GUI ouvert ou fermé et onglet choisi tout seuls au début d'un combat, à sa fin, au début de chaque tour du joueur et
/// en arrivant chez un marchand ou en ouvrant la carte, selon les options du mod (par défaut : rien ne change).
/// </summary>
public static class AutoTabs
{
    /// <summary>Onglets proposés, sauf pour la carte (tous) : pas Path finder, qui ne s'ouvre ni en combat, ni aux récompenses, ni chez un marchand.</summary>
    public static readonly string[] Choices = ModOptions.Tabs.Where(t => t != "Path finder").ToArray();

    /// <summary>Onglet réglé, s'il fait partie des choix (une valeur gardée d'avant, Path finder, est ignorée).</summary>
    private static string? Valid(string? tab) => tab != null && Choices.Contains(tab) ? tab : null;

    /// <summary>La carte vient de s'ouvrir (suivi de <see cref="MapPaths"/>, pas un hook du jeu).</summary>
    internal static void MapOpened() => RunPanel.AutoSwitch(ModOptions.GuiOnMap, ModOptions.TabOnMap, "map opened");

    [HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCombatStart))]
    public static class CombatStartPatch
    {
        public static void Prefix(IRunState runState, ICombatState? combatState)
        {
            if (!PlaySimulation.Active)
                RunPanel.AutoSwitch(ModOptions.GuiOnCombatStart, Valid(ModOptions.TabOnCombatStart), "combat start");
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterCombatEnd))]
    public static class CombatEndPatch
    {
        public static void Prefix(IRunState runState, ICombatState? combatState, CombatRoom room)
        {
            if (!PlaySimulation.Active)
                RunPanel.AutoSwitch(ModOptions.GuiOnCombatEnd, Valid(ModOptions.TabOnCombatEnd), "combat end");
        }
    }

    /// <summary>Début du tour du joueur local (pas ceux des coéquipiers, ni ceux d'une simulation).</summary>
    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterPlayerTurnStart))]
    public static class TurnStartPatch
    {
        public static void Prefix(ICombatState combatState, Player player)
        {
            if (!PlaySimulation.Active && LocalContext.GetMe(player.RunState) == player)
                RunPanel.AutoSwitch(ModOptions.GuiOnTurnStart, Valid(ModOptions.TabOnTurnStart), "turn start");
        }
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterRoomEntered))]
    public static class MerchantPatch
    {
        public static void Prefix(IRunState runState, AbstractRoom room)
        {
            if (room is MerchantRoom && !PlaySimulation.Active)
                RunPanel.AutoSwitch(ModOptions.GuiOnMerchant, Valid(ModOptions.TabOnMerchant), "merchant");
        }
    }
}
