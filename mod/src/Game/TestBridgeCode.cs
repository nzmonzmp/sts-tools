#if TESTBRIDGE
using System.Text.Json;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.GameActions;
using MegaCrit.Sts2.Core.Runs;

namespace StsTools.Game;

/// <summary>
/// Pont de test : actions jouées par code, sans souris, comme le joueur automatique du jeu (AutoSlay), pour rejouer
/// une partie démo de sts2-coach dans le vrai jeu (un clic pendant une animation est ignoré par le jeu).
/// </summary>
public static partial class TestBridge
{
    /// <summary>Joueur local de la partie en cours, sans le suivi du mod (coupé en mode pont seul).</summary>
    private static MegaCrit.Sts2.Core.Entities.Players.Player? Moi =>
        RunManager.Instance is { IsInProgress: true } run && run.DebugOnlyGetState() is { } state
            ? MegaCrit.Sts2.Core.Context.LocalContext.GetMe(state) : null;

    /// <summary>État court en JSON : barre du haut, deck, et en combat main, énergie, bloc, ennemis, prêt à jouer.</summary>
    private static string EtatCode()
    {
        var p = Moi ?? throw new InvalidOperationException("not in a run");
        var run = RunManager.Instance;
        var d = new Dictionary<string, object?>
        {
            ["pv"] = p.Creature.CurrentHp, ["pvm"] = p.Creature.MaxHp, ["or"] = p.Gold,
            ["deck"] = p.Deck.Cards.Select(c => c.Id.Entry + (c.IsUpgraded ? "+" + (c.CurrentUpgradeLevel > 1 ? c.CurrentUpgradeLevel.ToString() : "") : "")).ToList(),
            ["potions"] = p.PotionSlots.Select(x => x?.Id.Entry).ToList(),
            ["file_vide"] = run.ActionQueueSet?.IsEmpty ?? true,
        };
        if (p.PlayerCombatState is { } pcs && CombatManager.Instance.IsInProgress && p.Creature.CombatState is { } cs)
        {
            d["combat"] = new Dictionary<string, object?>
            {
                ["pv"] = p.Creature.CurrentHp, ["bl"] = p.Creature.Block, ["en"] = pcs.Energy, ["tour"] = pcs.TurnNumber,
                ["phase"] = pcs.Phase.ToString(),
                ["main"] = pcs.Hand.Cards.Select(c => c.Title).ToList(),
                ["ennemis"] = cs.Enemies.Where(e => e.IsAlive).Select(e => new[] { e.CurrentHp, e.Block }).ToList(),
            };
        }
        return JsonSerializer.Serialize(d);
    }

    private static MegaCrit.Sts2.Core.Entities.Creatures.Creature? CibleCode(string? arg)
    {
        if (arg == null)
            return null;
        var p = Moi!;
        var vivants = p.Creature.CombatState!.Enemies.Where(e => e.IsAlive).ToList();
        int i = int.Parse(arg);
        return i >= 0 && i < vivants.Count ? vivants[i] : throw new ArgumentException($"no enemy {i} ({vivants.Count} alive)");
    }

    /// <summary>Commandes par code ; null si la commande n'en est pas une.</summary>
    private static string? ExecuteCode(string cmd, string[] args)
    {
        switch (cmd)
        {
            case "fastmode":
            {
                // fastmode on|off : option « Fast mode » du mod (FastCombat), appliquée dès l'image suivante
                bool v = args.ElementAtOrDefault(0) is "on" or "1" or "true";
                ModOptions.Set(s => s.FastCombat = v);
                return $"fast mode {(ModOptions.FastCombat ? "on" : "off")}";
            }
            case "etat":
                return EtatCode();
            case "jouer":
            {
                // jouer <carte de la main> [<ennemi vivant>] : comme une carte jouée à la main (CardModel.TryManualPlay)
                var p = Moi ?? throw new InvalidOperationException("not in a run");
                var hand = p.PlayerCombatState?.Hand.Cards ?? throw new InvalidOperationException("not in combat");
                int i = int.Parse(args[0]);
                if (i < 0 || i >= hand.Count)
                    throw new ArgumentException($"no card {i} in hand ({hand.Count} cards)");
                var card = hand[i];
                var target = CibleCode(args.ElementAtOrDefault(1));
                if (!card.TryManualPlay(target))
                    throw new InvalidOperationException($"{card.Title} cannot be played on {target?.ToString() ?? "no target"}");
                return $"played {i} {card.Title}";
            }
            case "finir":
            {
                // fin du tour, comme le bouton (NEndTurnButton : EndPlayerTurnAction)
                var p = Moi ?? throw new InvalidOperationException("not in a run");
                var pcs = p.PlayerCombatState ?? throw new InvalidOperationException("not in combat");
                RunManager.Instance.ActionQueueSynchronizer.RequestEnqueue(new EndPlayerTurnAction(p, pcs.TurnNumber));
                return "end turn enqueued";
            }
            case "potion":
            {
                // potion <emplacement> [<ennemi vivant>] : PotionModel.EnqueueManualUse
                var p = Moi ?? throw new InvalidOperationException("not in a run");
                int slot = int.Parse(args[0]);
                var potion = p.PotionSlots.ElementAtOrDefault(slot) ?? throw new ArgumentException($"no potion in slot {slot}");
                potion.EnqueueManualUse(CibleCode(args.ElementAtOrDefault(1)));
                return $"potion {slot} {potion.Id.Entry} used";
            }
            case "jeter":
            {
                // jeter <emplacement> : comme le bouton « jeter » de la potion (NPotionPopup.OnDiscardButtonPressed)
                var p = Moi ?? throw new InvalidOperationException("not in a run");
                int slot = int.Parse(args[0]);
                var potion = p.PotionSlots.ElementAtOrDefault(slot) ?? throw new ArgumentException($"no potion in slot {slot}");
                RunManager.Instance.ActionQueueSynchronizer.RequestEnqueue(
                    new MegaCrit.Sts2.Core.GameActions.DiscardPotionGameAction(p, (uint)slot, MegaCrit.Sts2.Core.Combat.CombatManager.Instance.IsInProgress));
                return $"potion {slot} {potion.Id.Entry} discarded";
            }
            case "presser":
            {
                // presser <chemin du nœud> : ForceClick d'un contrôle cliquable, ou signal Pressed d'une carte de grille
                var node = Tree.Root.GetNodeOrNull(args[0]) ?? throw new ArgumentException($"no node {args[0]}");
                switch (node)
                {
                    case MegaCrit.Sts2.Core.Nodes.Cards.Holders.NCardHolder holder:
                        holder.EmitSignal(MegaCrit.Sts2.Core.Nodes.Cards.Holders.NCardHolder.SignalName.Pressed, holder);
                        return $"pressed card {holder.CardNode?.Model?.Title}";
                    case MegaCrit.Sts2.Core.Nodes.GodotExtensions.NClickableControl c:
                        c.ForceClick();
                        return $"pressed {c.GetType().Name}";
                    default:
                        throw new ArgumentException($"{node.GetType().Name} is not clickable");
                }
            }
            case "cartes":
            {
                // cartes visibles hors de la main avec leur chemin (pour presser) ; pendant une sélection dans la main
                // (Gambler's Brew, True Grit…), les cartes restées dans la main, dans l'ordre de la pile Hand : presser
                // l'une d'elles la sélectionne (NPlayerHand.OnHolderPressed), et elle quitte alors la liste
                var cards = MegaCrit.Sts2.Core.Nodes.Combat.NPlayerHand.Instance is { IsInCardSelection: true }
                    ? HandHolders().Cast<MegaCrit.Sts2.Core.Nodes.Cards.Holders.NCardHolder>().ToList()
                    : ScreenCards();
                return string.Join("\n", cards.Select((h, i) => $"{i}: {h.CardNode!.Model!.Title} ({h.GetPath()})"));
            }
        }
        return null;
    }
}
#endif
