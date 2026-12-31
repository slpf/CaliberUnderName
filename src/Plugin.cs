using System;
using BepInEx;
using System.Reflection;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using CaliberUnderName;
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
[BepInDependency(AmandsSensePatch.PluginGuid, BepInDependency.DependencyFlags.SoftDependency)]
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
        
        AmandsSensePatch.EnableIfAvailable();
        
        AddComponent<UpdateComponent>();
    }
    
    public class UpdateComponent(IntPtr pointer) : MonoBehaviour(pointer)
    {
        private void LateUpdate()
        {
            if (!TradingShowNamePatch.InTraderScreen) return;

            var keyNow = Settings.EnableShowNamesInTrading.Value && Settings.ShowNamesKeyBind.Value.IsPressed();
            if (keyNow == TradingShowNamePatch.KeyHeld) return;

            TradingShowNamePatch.KeyHeld = keyNow;
            TradingShowNamePatch.UpdateTradingViews();
        }
    }
}
