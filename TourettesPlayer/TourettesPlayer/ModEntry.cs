using StardewModdingAPI;

namespace TourettesPlayer
{

    /// <summary>The mod entry point.</summary>
    internal sealed class ModEntry : Mod
    {
        public override void Entry(IModHelper helper)
        {
            this.Monitor.Log("Hello World! My mod has loaded.", LogLevel.Info);
        }
    }
}
