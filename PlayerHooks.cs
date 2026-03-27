using HarmonyLib;
using Menumancer.hud;

namespace BepInExTemplate;

[HarmonyPatch]
internal class MainLogic
{
    // Prefix on Game1.Initialize – logs a message
    [HarmonyPrefix]
    [HarmonyPatch(typeof(ProjectMage.Game1), "Initialize")]
    public static void DrawPluginText(ProjectMage.Game1 __instance)
    {
        System.ConsoleColor colour = System.Console.ForegroundColor;
        System.Console.ForegroundColor = System.ConsoleColor.Green;
        System.Console.WriteLine($"Game1 initialising => {__instance}");
        System.Console.ForegroundColor = colour;
    }

    // Postfix on PlayerMgr.Draw – draws configurable text
    [HarmonyPostfix]
    [HarmonyPatch(typeof(ProjectMage.player.PlayerMgr), "Draw")]
    public static void DrawPluginText()
    {
        if (!Plugin.ShowText) return;

        Text.DrawText(
            new System.Text.StringBuilder(Plugin.DrawText),
                      Plugin.TextPosition,
                      Plugin.TextColor,
                      Plugin.TextScale,
                      0  // depth
        );
    }

    // ReversePatch for GetMainPlayer – you can call this in other patches
    [HarmonyReversePatch]
    [HarmonyPatch(typeof(ProjectMage.player.PlayerMgr), "GetMainPlayer")]
    internal static ProjectMage.player.Player GetMainPlayer()
    {
        // This will be replaced by the original method
        throw new System.NotImplementedException("Gets replaced with PlayerMgr.GetMainPlayer()");
    }
}
