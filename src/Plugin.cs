using System;
using BepInEx;
using System.Reflection;
using ArmorClassIcon;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using CaliberUnderName.Patches;
using UnityEngine;

[assembly: AssemblyProduct(ModInfo.Name)]
[assembly: AssemblyTitle(ModInfo.Name)]
[assembly: AssemblyDescription(ModInfo.Description)]
[assembly: AssemblyCopyright(ModInfo.Copyright)]
[assembly: AssemblyVersion(ModInfo.Version)]
[assembly: AssemblyFileVersion(ModInfo.Version)]
[assembly: AssemblyInformationalVersion(ModInfo.Version)]

namespace CaliberUnderName;

[BepInPlugin(ModInfo.Guid, ModInfo.ClientName, ModInfo.Version)]
[BepInDependency("xyz.drakia.Sense", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("com.sptushonka.core")]
public class Plugin : BasePlugin
{
    public static ManualLogSource LogSource;
    
    public override void Load()
    {
        LogSource = Log;
        
        Settings.Init(Config);
        
        new InitPatch().Enable();
        new CaliberInWeaponInscriptionPatch().Enable();
        new AmmoSortingComparatorPatch().Enable();
        new LootNamePatch().Enable();
        
        CaliberInNamePatch.Enable();
        TradingShowNamePatch.Enable();
        
        if (HarmonyLib.AccessTools.TypeByName("AmandsSense.Components.AmandsSenseItem") != null)
        {
            Settings.InitAmandsSense();
            new AmandsSensePatch().Enable();
        }
        
        AddComponent<UpdateComponent>();
    }
    
    public class UpdateComponent(IntPtr pointer) : MonoBehaviour(pointer)
    {
        private void LateUpdate()
        {
            if (!Settings.EnableShowNamesInTrading.Value || !TradingShowNamePatch.InTraderScreen) return;

            var keyNow = Settings.ShowNamesKeyBind.Value.IsPressed();
            if (keyNow == TradingShowNamePatch.KeyHeld) return;

            TradingShowNamePatch.KeyHeld = keyNow;
            TradingShowNamePatch.UpdateTradingViews();
        }
    }
}