using BepInEx;
using BepInEx.Configuration;
using Common;
using HarmonyLib;
using System.IO;
using System.Timers;

namespace BepInExTemplate;

[BepInPlugin(PluginInfo.PluginGuid, PluginInfo.PluginName, PluginInfo.PluginVersion)]
public class Plugin : BepInEx.NetLauncher.Common.BasePlugin
{
    // Static properties for other classes (e.g., harmony patches) to read
    public static string DrawText { get; private set; } = "Plugin Template";
    public static Common.Color TextColor { get; private set; } = Common.Color.White;
    public static Vector2 TextPosition { get; private set; } = new Vector2(200, 200);
    public static float TextScale { get; private set; } = 1.0f;
    public static bool ShowText { get; private set; } = true;

    // Config entries
    private ConfigEntry<string> textConfig;
    private ConfigEntry<string> colorConfig;
    private ConfigEntry<string> positionConfig;
    private ConfigEntry<float> scaleConfig;
    private ConfigEntry<bool> showConfig;

    // File watcher and debounce timer
    private FileSystemWatcher configWatcher;
    private Timer debounceTimer;

    [System.Runtime.CompilerServices.MethodImpl(
        System.Runtime.CompilerServices.MethodImplOptions.NoOptimization |
        System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        public override void Load()
        {
            // Bind config entries
            textConfig = Config.Bind(
                "Display",
                "Text",
                "Plugin Template",
                "Text to draw on screen."
            );

            colorConfig = Config.Bind(
                "Display",
                "Color",
                "White",
                "Color of the text. Options: White, Red, Green, Blue, Yellow, Cyan, Magenta."
            );

            positionConfig = Config.Bind(
                "Display",
                "Position",
                "200,200",
                "Position (X,Y) of the text on screen."
            );

            scaleConfig = Config.Bind(
                "Display",
                "Scale",
                1.0f,
                "Scale factor for the text size."
            );

            showConfig = Config.Bind(
                "Display",
                "ShowText",
                true,
                "Whether to draw the text at all."
            );

            // Initial load of values
            UpdateConfigValues();

            // Setup file watcher for live config reload
            string configFilePath = Config.ConfigFilePath;
            string configDirectory = Path.GetDirectoryName(configFilePath);
            string configFileName = Path.GetFileName(configFilePath);

            if (!string.IsNullOrEmpty(configDirectory))
            {
                configWatcher = new FileSystemWatcher(configDirectory, configFileName)
                {
                    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size,
                    EnableRaisingEvents = true
                };
                configWatcher.Changed += OnConfigFileChanged;

                debounceTimer = new Timer(500) { AutoReset = false };
                debounceTimer.Elapsed += (sender, args) =>
                {
                    Config.Reload();
                    UpdateConfigValues();
                    Log.LogInfo("Config reloaded.");
                };
            }
            else
            {
                Log.LogWarning("Could not determine config file directory; file watching disabled.");
            }

            // Apply Harmony patches
            var harmony = new Harmony(PluginInfo.PluginGuid);
            harmony.PatchAll();

            Log.LogInfo($"{PluginInfo.PluginName} v{PluginInfo.PluginVersion} loaded.");
        }

        private void OnConfigFileChanged(object sender, FileSystemEventArgs e)
        {
            debounceTimer?.Stop();
            debounceTimer?.Start();
        }

        private void UpdateConfigValues()
        {
            DrawText = textConfig.Value;

            // Parse color from string
            string colorName = colorConfig.Value.ToLowerInvariant();
            TextColor = colorName switch
            {
                "white" => Common.Color.White,
                "red" => Common.Color.Red,
                "green" => Common.Color.Green,
                "blue" => Common.Color.Blue,
                "yellow" => Common.Color.Yellow,
                "cyan" => Common.Color.Cyan,
                "magenta" => Common.Color.Magenta,
                _ => Common.Color.White
            };

            // Parse position
            string[] posParts = positionConfig.Value.Split(',');
            if (posParts.Length == 2 &&
                float.TryParse(posParts[0], out float x) &&
                float.TryParse(posParts[1], out float y))
            {
                TextPosition = new Vector2(x, y);
            }
            else
            {
                TextPosition = new Vector2(200, 200);
                Log.LogWarning($"Failed to parse position '{positionConfig.Value}', using default (200,200).");
            }

            TextScale = scaleConfig.Value;
            ShowText = showConfig.Value;
        }

        public override bool Unload()
        {
            configWatcher?.Dispose();
            debounceTimer?.Dispose();
            return base.Unload();
        }
}
