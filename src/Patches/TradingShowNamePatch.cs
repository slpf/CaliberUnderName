using System.Reflection;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CaliberUnderName.Patches;

public static class TradingShowNamePatch
{
    internal static bool InTraderScreen = false;
    internal static bool KeyHeld = false;

    private static TraderDealScreen _dealScreen;

    public static void Enable()
    {
        new TradingScreenShowPatch().Enable();
        new TradingScreenClosePatch().Enable();
        new TradingUpdateInfoPatch().Enable();
    }
    
    public static void UpdateTradingViews()
    {
        if (_dealScreen == null) return;

        UpdateGrid(_dealScreen._traderGridView);
        UpdateGrid(_dealScreen._stashGridView);
    }

    private static void UpdateGrid(object gridView)
    {
        if (gridView is not GridView grid) return;

        foreach (var view in grid.GridItemViews)
        {
            if (view is TradingItemView tradingView) tradingView.UpdateInfo();
        }
    }
    
    public class TradingScreenShowPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(TraderDealScreen), nameof(TraderDealScreen.Show));
        }

        [PatchPostfix]
        public static void Postfix(TraderDealScreen __instance)
        {
            InTraderScreen = true;
            _dealScreen = __instance;
        } 
    }

    public class TradingScreenClosePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(TraderDealScreen), nameof(TraderDealScreen.Close));
        }

        [PatchPostfix]
        public static void Postfix()
        {
            InTraderScreen = false;
            KeyHeld = false;
            _dealScreen = null;
        }
    }
    
    public class TradingUpdateInfoPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(TradingItemView), nameof(TradingItemView.UpdateInfo));
        }
        
        [PatchPostfix]
        public static void Postfix(TradingItemView __instance)
        {
            if (!Settings.EnableShowNamesInTrading.Value || !KeyHeld) return;
    
            var caption = __instance.Caption;
            var price = __instance._price;
            var currency = __instance._currency;
            var schemeIcon = __instance._schemeIcon;

            if (caption != null)
            {
                caption.gameObject.SetActive(true);
                var caliberKey = Helper.GetCaliber(__instance.Item);
                var hasCaliber = caliberKey != null && !string.IsNullOrEmpty(Settings.GetCaliber(caliberKey));
                caption.overflowMode = hasCaliber ? TextOverflowModes.Overflow : TextOverflowModes.Truncate;
                
                caption.rectTransform.offsetMin = new Vector2(2, caption.rectTransform.offsetMin.y);
                caption.rectTransform.offsetMax = new Vector2(-2, caption.rectTransform.offsetMax.y);
            }
            
            if (price != null) price.gameObject.SetActive(false);
            if (currency != null) currency.gameObject.SetActive(false);
            if (schemeIcon != null) schemeIcon.gameObject.SetActive(false);
        }
    }
}