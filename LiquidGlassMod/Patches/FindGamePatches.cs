using HarmonyLib;
using LiquidGlassMod.Components;
using UnityEngine;

namespace LiquidGlassMod.Patches;

[HarmonyPatch]
public static class FindGamePatches
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(FindAGameManager), nameof(FindAGameManager.Start))]
    public static void FindAGameManagerStartPostfix(FindAGameManager __instance)
    {
        Utilities.AddNebula();
        var container = __instance.container;
        Utilities.StyleBackdrop(container, 0.62f);
        Utilities.StyleButtons(container);
        Utilities.StyleOnlineLabels(container);
        __instance.filtersFoundNums[0].transform.parent.localPosition += Vector3.back * 0.12f;

        var filter = __instance.filterPopUp;
        var tabs = filter.tabButtons;
        var panel = tabs[0].transform.parent.parent;
        Utilities.StyleBackdrop(panel, 0.82f);
        Utilities.StyleFilterPage(filter.generalContainer.transform);
        Utilities.StyleFilterPage(filter.chatContainer.transform);
        GlassPanel.Attach(filter.tooltip.transform.parent.GetComponent<SpriteRenderer>(), frost: 0.8f);
        Utilities.StyleButtons(panel);
        Utilities.StyleScrollbars(panel);
        TabLens.Group(tabs);

        var details = __instance.findGameMoreInfoPopUp.transform;
        Utilities.StyleBackdrop(details, Utilities.PopupFrost);
        Utilities.StyleButtons(details);
        foreach (var face in details.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (Utilities.IsPanel(face))
                GlassPanel.Attach(face, frost: Utilities.PopupLabelFrost);
        }

        Utilities.StyleAlert(__instance.clearFilterPop.transform);

        var listings = __instance.gameContainers;
        foreach (var listing in listings)
            Utilities.StyleListing(listing);

        var list = listings[0].transform.parent;
        for (var i = 0; i < list.childCount; i++)
        {
            var child = list.GetChild(i);
            if (child.TryGetComponent(out SpriteRenderer handle) && child.TryGetComponent(out PassiveButton button))
                GlassControl.Attach(button, handle).glass.SetFloat(Utilities.CornerRadius, 22f);
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(FilterOptionUI), nameof(FilterOptionUI.SetupButtonMaskLayer))]
    public static void FilterOptionUISetupButtonMaskLayerPostfix(FilterOptionUI __instance)
    {
        const float mask = 51f;
        if (__instance.GetBlackSquare() is SpriteRenderer title)
            Utilities.SetMask(GlassPanel.Attach(title, frost: 0.7f), mask);

        foreach (var button in __instance.GetButtons())
        {
            if (Utilities.StyleButton(button) is not GlassControl control)
                continue;

            Utilities.SetMask(control.glass, mask);
            var label = button.buttonText;
            var rect = label.rectTransform;
            rect.sizeDelta = new Vector2(control.face.size.x * 0.88f / rect.localScale.x, rect.sizeDelta.y);
            if (!label.enableAutoSizing)
            {
                label.fontSizeMax = label.fontSize;
                label.fontSizeMin = label.fontSize * 0.65f;
                label.enableAutoSizing = true;
            }
            label.enableWordWrapping = false;
            Utilities.CenterLabel(label, control.face);
            Utilities.WhiteButtonText(button);
        }
    }
}
