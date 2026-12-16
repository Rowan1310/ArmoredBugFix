
using StardewModdingAPI;

namespace ArmoredBugFix;

public sealed class ModEntry : Mod
{
    private ModConfig Config = new();

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();

        Monitor.Log(
            "Armored Bug Fix initialized.",
            LogLevel.Info
        );

        Monitor.Log(
            $"Mod enabled: {Config.Enabled}",
            LogLevel.Info
        );
    }
}
