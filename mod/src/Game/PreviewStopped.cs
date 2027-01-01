using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;

namespace StsTools.Game;

/// <summary>
/// Avis au joueur : un aperçu a changé sa partie, les aperçus sont arrêtés (<see cref="PlaySimulation"/>). Recommencer le
/// combat (Save and Quit, Continue) repart de la sauvegarde faite à l'entrée de la salle, sans l'effet en trop.
/// </summary>
internal static class PreviewStopped
{
    private const float Seconds = 30;

    public static void Show() => Callable.From(Add).CallDeferred();

    private static void Add()
    {
        try
        {
            if (Engine.GetMainLoop() is not SceneTree tree)
                return;
            // Au-dessus de tout, sans dépendre de l'écran affiché
            var layer = new CanvasLayer { Name = "StsToolsPreviewStopped", Layer = 100 };
            var box = new PanelContainer { Position = new Vector2(24, 110), MouseFilter = Control.MouseFilterEnum.Stop };
            box.AddThemeStyleboxOverride("panel", new StyleBoxFlat
            {
                BgColor = new Color(0.04f, 0.05f, 0.08f, 0.95f),
                BorderColor = new Color(StsColors.gold, 0.5f),
                BorderWidthLeft = 2, BorderWidthTop = 2, BorderWidthRight = 2, BorderWidthBottom = 2,
                CornerRadiusTopLeft = 8, CornerRadiusTopRight = 8, CornerRadiusBottomLeft = 8, CornerRadiusBottomRight = 8,
                ContentMarginLeft = 16, ContentMarginRight = 16, ContentMarginTop = 10, ContentMarginBottom = 12,
            });
            var column = new VBoxContainer();
            column.AddThemeConstantOverride("separation", 8);
            box.AddChild(column);
            var label = new Label
            {
                Text = "STS Tools: a preview changed your combat by mistake.\n"
                    + "Previews are now off until you restart the game.\n"
                    + "To undo it, restart this combat: Save and Quit, then Continue.\n"
                    + "Please report this bug from the pause menu.",
                MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            label.AddThemeColorOverride("font_color", StsColors.gold);
            label.AddThemeFontSizeOverride("font_size", 20);
            column.AddChild(label);
            var close = new Button { Text = "OK", FocusMode = Control.FocusModeEnum.None };
            close.AddThemeFontSizeOverride("font_size", 18);
            close.Pressed += layer.QueueFree;
            column.AddChild(close);
            layer.AddChild(box);
            tree.Root.AddChild(layer);
            tree.CreateTimer(Seconds).Timeout += () =>
            {
                if (GodotObject.IsInstanceValid(layer))
                    layer.QueueFree();
            };
        }
        catch (Exception e)
        {
            Log.Warn($"[{ModEntry.Id}] cannot show the preview notice: {e.Message}");
        }
    }
}
