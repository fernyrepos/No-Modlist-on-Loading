using HarmonyLib;
using Verse;

namespace NoModlistonLoading
{
    public class NoModlistonLoadingMod : Mod
    {
        public NoModlistonLoadingMod(ModContentPack pack) : base(pack)
        {
            new Harmony("NoModlistonLoadingMod").PatchAll();
        }
    }
}