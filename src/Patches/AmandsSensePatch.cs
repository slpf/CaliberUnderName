using System;
using System.Reflection;
using BepInEx.Unity.IL2CPP;
using EFT.Interactive;
using SPTushonka.Reflection.Patching;
using TMPro;

namespace CaliberUnderName.Patches;

public class AmandsSensePatch(MethodInfo target) : ModulePatch
{
    internal const string PluginGuid = "xyz.drakia.Sense";
    private static FieldInfo _nameTextField;
    private static FieldInfo _descriptionTextField;

    internal static void EnableIfAvailable()
    {
        if (!IL2CPPChainloader.Instance.Plugins.TryGetValue(PluginGuid, out var plugin) || plugin.Instance == null)
            return;

        try
        {
            var assembly = plugin.Instance.GetType().Assembly;
            var itemType = assembly.GetType("AmandsSense.Components.AmandsSenseItem");
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var method = itemType?.GetMethod("SetSense", flags | BindingFlags.DeclaredOnly, [typeof(ObservedLootItem)]);
            var name = itemType?.GetField("nameText", flags);
            var description = itemType?.GetField("descriptionText", flags);
            if (method?.ReturnType != typeof(void) || name?.FieldType != typeof(TextMeshPro) ||
                description?.FieldType != typeof(TextMeshPro))
            {
                Plugin.LogSource.LogWarning("Unsupported AmandsSense API. Caliber integration disabled.");
                return;
            }

            _nameTextField = name;
            _descriptionTextField = description;
            Settings.InitAmandsSense();
            new AmandsSensePatch(method).Enable();
        }
        catch (Exception exception)
        {
            Plugin.LogSource.LogWarning($"Failed to enable AmandsSense integration: {exception}");
        }
    }

    protected override MethodBase GetTargetMethod() => target;
    
    [PatchPostfix]
    public static void Postfix(object __instance, ObservedLootItem __0)
    {
        if (!Settings.EnableCaliberInSense.Value || __0?.Item == null) return;

        var caliberName = string.Join(" / ", Helper.GetCaliberNames(__0.Item));
        if (string.IsNullOrEmpty(caliberName)) return;
        
        var nameText = _nameTextField.GetValue(__instance) as TextMeshPro;

        if (nameText != null && !string.IsNullOrEmpty(nameText.text))
        {
            nameText.text = CleanSenseName(nameText.text);
        }

        var descText = _descriptionTextField.GetValue(__instance) as TextMeshPro;
        if (descText == null) return;

        descText.text = string.IsNullOrEmpty(descText.text) ? caliberName : $"{descText.text} - {caliberName}";
    }
    
    private static string CleanSenseName(string text)
    {
        var raw = text.Replace("<b>", "").Replace("</b>", "");
        raw = Helper.StripAfter(raw, " - ");
        if (Settings.StripValueMarksInRaid.Value) raw = Helper.RemoveMarks(raw);
        return "<b>" + raw + "</b>";
    }
}
