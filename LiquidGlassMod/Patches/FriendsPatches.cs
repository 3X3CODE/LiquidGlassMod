using HarmonyLib;
using LiquidGlassMod.Components;
using TMPro;
using UnityEngine;

namespace LiquidGlassMod.Patches;

[HarmonyPatch]
public static class FriendsPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(AccountTab), nameof(AccountTab.Awake))]
    public static void AccountTabAwakePostfix(AccountTab __instance)
    {
        var header = __instance.GetComponentInChildren<SlicedAspectScaler>(true);
        if (header?.GetComponentInChildren<SpriteRenderer>(true) is not { drawMode: SpriteDrawMode.Sliced } bar)
            return;

        GlassPanel.Attach(bar, frost: 0.34f);
        Utilities.StyleButtons(bar.transform);
        foreach (var banner in bar.GetComponentsInChildren<NewRequestBanner>(true))
        {
            Utilities.StyleRequest(banner.activeBanner, 0.65f);
            Utilities.StyleRequest(banner.inactiveBanner, 0.42f);
            foreach (var label in banner.notifText)
                label.color = Color.white;
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(FriendListNotification), nameof(FriendListNotification.SetUp))]
    public static void FriendListNotificationSetUpPostfix(FriendListNotification __instance)
    {
        foreach (var layer in __instance.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (layer.drawMode != SpriteDrawMode.Sliced)
                continue;

            if (layer.transform.parent == __instance.transform)
                GlassPanel.Attach(layer, frost: 0.65f);
            else
                layer.enabled = false;
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(FriendsListUI), nameof(FriendsListUI.Open))]
    public static void FriendsListUIOpenPostfix(FriendsListUI __instance)
    {
        if (!__instance.IsOpen)
            return;

        var menu = __instance.FriendCodeText.transform.parent;
        if (menu.TryGetComponent<MenuReveal>(out _))
            return;

        Utilities.StylePhone(menu);
        Utilities.StyleScrollbars(menu);
        Utilities.StyleFriendTabs(__instance);

        foreach (var button in menu.GetComponentsInChildren<PassiveButton>(true))
        {
            if (!button.TryGetComponent(out SpriteRenderer face) || face.drawMode != SpriteDrawMode.Sliced)
                continue;

            var control = GlassControl.Attach(button, face);
            if (button.gameObject == __instance.PlatformFriendsButton)
                control.tabContent = __instance.PlatformFriendArea;
            else if (__instance.InactiveAllFriends.transform.parent == button.transform)
                control.tabContent = __instance.FriendArea;
            else
                control.highlightOnHover = true;

            foreach (var layer in face.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (layer != face && layer.drawMode == SpriteDrawMode.Sliced)
                    layer.forceRenderingOff = true;
            }
        }

        foreach (var label in menu.GetComponentsInChildren<TextMeshPro>(true))
            label.color = Color.white;

        Utilities.BringForward(__instance.AddFriendArea.outputText);
        menu.gameObject.AddComponent<MenuReveal>();
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(FriendsListBar), nameof(FriendsListBar.Start))]
    public static void FriendsListBarStartPostfix(FriendsListBar __instance)
    {
        foreach (var label in __instance.GetComponentsInChildren<TextMeshPro>(true))
            label.color = Color.white;

        foreach (var face in __instance.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (face.transform.parent != __instance.transform || face.drawMode != SpriteDrawMode.Sliced)
                continue;

            var glass = GlassPanel.Attach(face, frost: 0.66f);
            Utilities.SetMask(glass, 51f);
            if (face == __instance.InactiveSprite)
                glass.SetFloat(Utilities.Opacity, 0.45f);
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(FriendsListConfirmMenu), nameof(FriendsListConfirmMenu.WaitForConfirm))]
    public static void FriendsListConfirmMenuWaitForConfirmPostfix(FriendsListConfirmMenu __instance) => Utilities.StylePopup(__instance.transform, __instance.GetComponentInChildren<SpriteRenderer>(true));
}
