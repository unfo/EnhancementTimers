using BepInEx;
using BepInEx.Logging;

namespace EnhancementTimers
{
    [BepInPlugin("fi.jw.voidcrew.timers", "Enhancement Timers", "1.0.0.0")]
    [BepInProcess("Void Crew.exe")]
    public class Plugin : BaseUnityPlugin
    {
        internal static new ManualLogSource Logger;
            
        private void Awake()
        {
            // Plugin startup logic
            Logger = base.Logger;
            Logger.LogInfo($"Enhancement timers is loaded!");
        }
    }
}
