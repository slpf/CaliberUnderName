using System.Linq;
using System.Reflection;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using TMPro;
using UnityEngine;

namespace CaliberUnderName.Patches;

public static class CaliberInNamePatch
{
    internal const float TradingPadding = 2f;

    internal static void ApplyCaptionLayout(GridItemView view)
    {
        var caption = view.Caption;
        if (caption == null) return;

        var count = Helper.GetCaliberNames(view.Item).Length;
        caption.overflowMode = count > 0 ? TextOverflowModes.Overflow : TextOverflowModes.Truncate;
        var rect = caption.rectTransform;
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, 16f + caption.fontSize * count);
    }

    public static void Enable()
    {
        new CaliberInShortName().Enable();
        new CaptionMaxLinesPatch().Enable();
    }
    
    public class CaliberInShortName : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GridItemView), "ItemShortName");
        }

        [PatchPostfix]
        public static void Postfix(GridItemView __instance, ref string __result)
        {
            if (__instance.GetType() != typeof(GridItemView) && __instance is not TradingItemView) return;
            if (__instance is TradingItemView && !Settings.EnableShowNamesInTrading.Value) return;
            
            var caption = __instance.Caption;
            if (caption == null) return;
            
            var maxWidth = ((RectTransform) __instance.transform).rect.width;
            var caliberNames = Helper.GetCaliberNames(__instance.Item);
            if (caliberNames.Length > 0)
            {
                if (__instance is TradingItemView) maxWidth -= 2f * TradingPadding;
                var captionWidth = caption.rectTransform.rect.width;
                if (captionWidth > 0f && (maxWidth <= 0f || captionWidth < maxWidth)) maxWidth = captionWidth;
                var margin = caption.margin;
                maxWidth -= margin.x + margin.z;

                __result = Helper.StripAfter(__result, " - ");
                if (Settings.StripValueMarks.Value) __result = Helper.RemoveMarks(__result);
            }
            
            __result = TruncateToFit(caption, __result, maxWidth);
            
            if (caliberNames.Length == 0) return;
            
            var hexColor = $"#{ColorUtility.ToHtmlStringRGBA(Settings.CaliberColor.Value)}";
            var caliberBlock = string.Join("\n", caliberNames
                .Select(n => $"<color={hexColor}>{TruncateToFit(caption, n, maxWidth)}</color>"));

            __result = Settings.SwapName.Value ? $"{caliberBlock}\n{__result}" : $"{__result}\n{caliberBlock}";
        }

        private static string TruncateToFit(TextMeshProUGUI tmp, string text, float maxWidth)
        {
            if (maxWidth <= 0f || string.IsNullOrEmpty(text) || tmp.GetPreferredValues(text).x <= maxWidth) return text;

            var lo = 1; 
            var hi = text.Length - 1;

            while (lo < hi)
            {
                var mid = (lo + hi + 1) / 2;
                if (tmp.GetPreferredValues(text[..mid]).x <= maxWidth)
                {
                    lo = mid;
                }
                else
                {
                    hi = mid - 1;
                }
            }

            return text[..lo];
        }
    }
    
    public class CaptionMaxLinesPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GridItemView), "UpdateItemName");
        }

        [PatchPostfix]
        public static void Postfix(GridItemView __instance)
        {
            if (__instance.GetType() != typeof(GridItemView)) return;

            ApplyCaptionLayout(__instance);
        }
    }
}
