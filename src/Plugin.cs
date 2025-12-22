using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx;
using HarmonyLib;

namespace SelectGodHammer;

public static class ModInfo
{
    public const string Guid = "Elin.SelectGodHammer";
    public const string Name = "Select God Hammer";
    public const string Version = "1.0.1";
}

[BepInPlugin(ModInfo.Guid, ModInfo.Name, ModInfo.Version)]
internal class Plugin : BaseUnityPlugin
{
    internal static Plugin? Instance;
    public static BepInEx.Configuration.ConfigEntry<bool>? EnableLevelLimit;
    public static BepInEx.Configuration.ConfigEntry<bool>? EnableGodLimit;
    public static BepInEx.Configuration.ConfigEntry<bool>? EnableTierLimit;
    public static BepInEx.Configuration.ConfigEntry<int>? ChoiceCount;

    private void Awake()
    {
        Instance = this;
        EnableLevelLimit = Config.Bind("General", "Enable Level Limit", true, "Limits selectable Tiers based on statue level");
        EnableGodLimit = Config.Bind("General", "Enable God Limit", true, "Limits material groups (Metal/Leather) based on the god");
        EnableTierLimit = Config.Bind("General", "Enable Tier Limit", true, "Limits Tier 5+ materials which are normally unobtainable");
        ChoiceCount = Config.Bind("General", "ChoiceCount", 0, "Number of choices to display. 0 = All.");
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