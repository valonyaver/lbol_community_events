using HarmonyLib;

namespace lbol_community_events
{
    public static class PInfo
    {
        // each loaded plugin needs to have a unique GUID. usually author+generalCategory+Name is good enough
        public const string GUID = "valon.LBOL.events.lbol_community_events";
        public const string Name = "LBoL community event pack";
        public const string version = "1.0.0";
        public static readonly Harmony harmony = new Harmony(GUID);

    }
}
