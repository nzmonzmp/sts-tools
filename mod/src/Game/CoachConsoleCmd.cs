#if TESTBRIDGE
// Build de test seulement (dotnet build -p:TestBridge=true) : jamais dans le mod donné aux joueurs
using Godot;
using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Players;

namespace StsTools.Game;

/// <summary>
/// Commande de la console du jeu : « conseil » lance le coach de sts2-coach (conseil en direct dans un terminal à côté
/// du jeu). Le jeu tourne dans le conteneur de Steam (pressure-vessel), qui n'a ni terminal ni l'environnement du
/// coach : la commande dépose seulement une demande, <c>user://StsTools/coach/lancer</c>, qu'un service de la machine
/// (<c>sts2-conseil.path</c>, installé par <c>sts2-coach/outils/installer_lanceur_conseil.sh</c>) voit et qui ouvre le
/// terminal. Aucun code du coach ici.
/// </summary>
public sealed class CoachConsoleCmd : AbstractConsoleCmd
{
    public override string CmdName => "conseil";

    public override string Args => "";

    public override string Description => "Starts the sts2-coach live advice in a terminal next to the game";

    public override bool IsNetworked => false;

    public override CmdResult Process(Player? issuingPlayer, string[] args)
    {
        string dir = ProjectSettings.GlobalizePath("user://StsTools/coach");
        try
        {
            System.IO.Directory.CreateDirectory(dir);
            System.IO.File.WriteAllText(System.IO.Path.Combine(dir, "lancer"), System.DateTime.Now.ToString("O"));
        }
        catch (System.Exception e)
        {
            return new CmdResult(success: false, $"Cannot request the coach: {e.Message}");
        }
        return new CmdResult(success: true, "Coach requested: a terminal opens if the launcher is installed (sts2-conseil.path)");
    }
}
#endif
