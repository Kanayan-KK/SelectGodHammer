using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx;
using HarmonyLib;

namespace SelectGodHammer;

public static class ModInfo
{
    public const string Guid = "Elin.SelectGodHammer";
    public const string Name = "Select God Hammer";
    public const string Version = "1.0.0";
}

[BepInPlugin(ModInfo.Guid, ModInfo.Name, ModInfo.Version)]
internal class Plugin : BaseUnityPlugin
{
    internal static Plugin? Instance;
    public static BepInEx.Configuration.ConfigEntry<bool>? EnableTierLimit;
    public static BepInEx.Configuration.ConfigEntry<bool>? EnableGodLimit;
    public static BepInEx.Configuration.ConfigEntry<bool>? ExcludeImpossibleTiers;

    private void Awake()
    {
        Instance = this;
        EnableTierLimit = Config.Bind("General", "EnableTierLimit", true, "If true, limits the material choice based on the statue's level. If false, shows all materials of the group.");
        EnableGodLimit = Config.Bind("General", "EnableGodLimit", true, "If true, limits materials based on the god (Earth=Metal, Element=Leather). If false, shows both Metal and Leather candidates.");
        ExcludeImpossibleTiers = Config.Bind("General", "ExcludeImpossibleTiers", true, "If true, excludes materials with Tier 5 or higher (which are normally unobtainable) when TierLimit is disabled.");
        Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), ModInfo.Guid);
    }

    internal static void LogDebug(object message, [CallerMemberName] string caller = "")
    {
        Instance?.Logger.LogDebug($"[{caller}] {message}");
    }

    internal static void LogInfo(object message)
    {
        Instance?.Logger.LogInfo(message);
    }

    internal static void LogError(object message)
    {
        Instance?.Logger.LogError(message);
    }
}