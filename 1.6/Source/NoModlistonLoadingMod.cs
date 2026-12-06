using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace NoModlistonLoading
{
    public class NoModlistonLoadingMod : Mod
    {
        public NoModlistonLoadingMod(ModContentPack pack) : base(pack)
        {
            new Harmony("NoModlistonLoadingMod").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
        }
    }
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public class HotSwappableAttribute : Attribute
    {
    }

    [HarmonyPatch(typeof(ModSummaryWindow), "GetEffectiveSize")]
    public static class ModSummaryWindow_GetEffectiveSize_Patch
    {
        public static bool Prefix(ref Vector2 __result)
        {
            __result = new Vector2(ModSummaryWindow.WindowSize.x, ModSummaryWindow_DrawContents_Patch.WindowHeightCollapsed);
            return false;
        }
    }
    
    [HotSwappable]
    [HarmonyPatch(typeof(ModSummaryWindow), "DrawContents")]
    public static class ModSummaryWindow_DrawContents_Patch
    {
        public static float WindowHeightCollapsed => 150f;
        private const float ExpansionListHeight = 94f;
        private const float ListElementIconSize = 32f;

        public static bool Prefix(Rect rect)
        {
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;
            float sideMargin = 17f;
            float itemListInnerMargin = 8f;
            float labelXOffset = sideMargin + 4f;
            float contentHeight = Text.LineHeight + 4f + ExpansionListHeight;
            float verticalOffset = (WindowHeightCollapsed - contentHeight) / 2f;
            Rect labelRect = new Rect(rect.x + labelXOffset, rect.y + verticalOffset, rect.width - labelXOffset * 2f, Text.LineHeight);
            Widgets.Label(labelRect, "OfficialContent".Translate());
            Rect expansionListOuterRect = new Rect(rect.x + sideMargin, labelRect.yMax + 4f, rect.width - sideMargin * 2f, ExpansionListHeight);
            Widgets.DrawBoxSolid(expansionListOuterRect, ModSummaryWindow.ModInfoListBackground);
            List<GenUI.AnonymousStackElement> list = new List<GenUI.AnonymousStackElement>();
            Text.Anchor = TextAnchor.MiddleLeft;
            for (int i = 0; i < ModLister.AllExpansions.Count; i++)
            {
                ExpansionDef exp = ModLister.AllExpansions[i];
                list.Add(new GenUI.AnonymousStackElement
                {
                    drawer = delegate (Rect r)
                    {
                        bool isActive = exp.Status == ExpansionStatus.Active;
                        Widgets.DrawBoxSolid(r, isActive ? ModSummaryWindow.ModInfoListItemBackground : ModSummaryWindow.ModInfoListItemBackgroundDisabled);
                        Widgets.DrawHighlightIfMouseover(r);
                        if (!exp.isCore && !exp.StoreURL.NullOrEmpty() && Widgets.ButtonInvisible(r))
                        {
                            SteamUtility.OpenUrl(exp.StoreURL);
                        }
                        GUI.color = (isActive ? Color.white : ModSummaryWindow.DisabledIconTint);
                        Material material = (isActive ? null : TexUI.GrayscaleGUI);
                        Rect iconRect = new Rect(r.x + itemListInnerMargin, r.y + 2f, ListElementIconSize, ListElementIconSize);
                        float textBlockOffset = 42f;

                        GenUI.DrawTextureWithMaterial(iconRect, exp.IconFromStatus, material);

                        GUI.color = (isActive ? Color.white : Color.grey);
                        Rect textRect = new Rect(r.x + itemListInnerMargin + textBlockOffset, r.y, r.width - textBlockOffset, r.height);
                        if (exp.Status != ExpansionStatus.Active)
                        {
                            TaggedString statusString = ((exp.Status == ExpansionStatus.Installed) ? "DisabledLower" : "ContentNotInstalled").Translate().ToLower();
                            Widgets.Label(textRect, exp.label + " (" + statusString + ")");
                        }
                        else
                        {
                            Widgets.Label(textRect, exp.label);
                        }
                        GUI.color = Color.white;
                        if (Mouse.IsOver(r))
                        {
                            string tooltipText = exp.label + "\n" + exp.StatusDescription + "\n\n" + exp.description.StripTags();
                            TooltipHandler.TipRegion(r, new TipSignal(() => tooltipText, exp.GetHashCode() * 37));
                        }
                    }
                });
            }

            Rect innerListRect = expansionListOuterRect.ContractedBy(itemListInnerMargin);
            GenUI.DrawElementStackVertical(
                innerListRect,
                ModSummaryWindow.ListElementSize.y,
                list,
                (r, obj) => obj.drawer(r),
                obj => ModSummaryWindow.ListElementSize.x,
                6f);
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;

            return false;
        }
    }
}
