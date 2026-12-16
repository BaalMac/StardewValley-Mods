using StardewModdingAPI;

namespace HelloWorld
{
    public class ModEntry : Mod
    {
        public override void Entry(IModHelper helper)
        {
            this.Monitor.Log("Hello World! My mod has loaded.", LogLevel.Info);
        }
    }
}
