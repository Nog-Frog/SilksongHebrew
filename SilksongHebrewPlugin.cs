using BepInEx;

namespace SilksongHebrew;

// TODO - adjust the plugin guid as needed
[BepInAutoPlugin(id: "io.github.nog-frog.silksonghebrew")]
public partial class SilksongHebrewPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        // Put your initialization logic here
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }
}
