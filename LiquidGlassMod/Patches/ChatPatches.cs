using AmongUs.QuickChat;
using HarmonyLib;
using LiquidGlassMod.Components;
using UnityEngine;

namespace LiquidGlassMod.Patches;

[HarmonyPatch]
public static class ChatPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(ChatController), nameof(ChatController.Awake))]
    public static void ChatControllerAwakePostfix(ChatController __instance)
    {
        const float duration = 0.22f;
        __instance.chatAnimationIn = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 3f / duration),
            new Keyframe(duration, 1f, 0f, 0f));

        var free = __instance.freeChatField;
        var quick = __instance.quickChatField;
        var inset = free.transform.localPosition.x;
        var panel = Overlay(__instance.backgroundImage, Vector2.right * inset);
        panel.size += Vector2.right * (2f * inset);

        var menu = __instance.quickChatMenu;
        var swatch = menu.container.Find("Background/Swatch").GetComponent<SpriteRenderer>();
        GlassPanel.Attach(swatch, frost: 0.9f);
        var header = new Color(0.045f, 0.085f, 0.13f);
        menu.topContentBlocker.GetComponentInChildren<SpriteRenderer>(true).color = header;
        menu.landingPage.contentBlocker.GetComponentInChildren<SpriteRenderer>(true).color = header;
        StyleButton(menu.header.backButton);

        StyleInput(free);
        StyleInput(quick);
        foreach (var action in new[]{ free.submitButton, quick.submitButton, quick.clearButton, quick.undoButton })
            StyleButton(action.button, action.collider);

        UpdateCharCountPostfix(free);
        free.textArea.outputText.color = quick.text.color = new Color(0.035f, 0.07f, 0.11f);
        quick.placeholderText.color = new Color(0.21f, 0.29f, 0.36f);
    }

    public static void StyleInput(AbstractChatInputField field)
    {
        var background = field.Background;
        background.transform.localPosition += Vector3.forward * 0.05f;
        var glass = GlassPanel.Attach(background, frost: 0.94f);
        glass.SetColor(Utilities.SolidTint, new Color(0.88f, 0.94f, 0.98f));
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(QuickChatMenuLandingPageButton), nameof(QuickChatMenuLandingPageButton.Setup))]
    public static void QuickChatCategorySetupPostfix(QuickChatMenuLandingPageButton __instance)
    {
        foreach (var shine in __instance.shineSprites)
            shine.forceRenderingOff = true;

        StyleButton(__instance.Button);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(AbstractQuickChatMenuPhrasesPageButton), nameof(AbstractQuickChatMenuPhrasesPageButton.Setup))]
    public static void QuickChatPhraseSetupPostfix(AbstractQuickChatMenuPhrasesPageButton __instance)
    {
        StyleButton(__instance.Button);
        foreach (var background in __instance.BackgroundSprites)
        {
            if (background.sprite != Utilities.Quad)
                background.forceRenderingOff = true;
        }
    }

    public static void StyleButton(PassiveButton button, Collider2D? hoverArea = null)
    {
        if (button.TryGetComponent<GlassControl>(out _))
            return;

        var idle = button.inactiveSprites.transform.Find("Background").GetComponent<SpriteRenderer>();
        var hover = button.activeSprites.transform.Find("Background").GetComponent<SpriteRenderer>();
        var control = GlassControl.Attach(button, idle);
        control.hoverArea = hoverArea;
        var glass = control.glass;
        Utilities.ApplyGlass(hover, glass);
        var tint = idle.color;
        control.idleTint = Color.Lerp(new Color(0.065f, 0.2f, 0.32f), tint, 0.18f * (1f - tint.grayscale));
        glass.SetColor(Utilities.SolidTint, control.idleTint);
        glass.SetFloat(Utilities.Readability, 0.91f);
        glass.SetFloat(Utilities.Opacity, 1f);
        glass.SetFloat(Utilities.ShadowPadding, 2f);
        idle.color = hover.color = Color.white;

        var disabledSprites = button.disabledSprites;
        if (disabledSprites)
        {
            var disabled = disabledSprites.transform.Find("Background").GetComponent<SpriteRenderer>();
            Utilities.ApplyGlass(disabled, glass);
            disabled.color = new Color(1f, 1f, 1f, 0.88f);
        }

        Utilities.WhiteButtonText(button, new Color(0.8f, 0.86f, 0.91f));
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(FreeChatInputField), nameof(FreeChatInputField.UpdateCharCount))]
    public static void UpdateCharCountPostfix(FreeChatInputField __instance)
    {
        var counter = __instance.charCountText;
        if (counter.color == Color.black)
            counter.color = Color.white;
        else if (counter.color == Color.red)
            counter.color = new Color(1f, 0.5f, 0.46f);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ChatBubble), nameof(ChatBubble.SetText))]
    public static void ChatBubbleSetTextPostfix(ChatBubble __instance, string chatText)
    {
        if (string.IsNullOrEmpty(chatText) || !__instance.NameText.isActiveAndEnabled)
            return;

        if (!__instance.TryGetComponent(out BubbleReveal reveal))
            reveal = __instance.gameObject.AddComponent<BubbleReveal>();

        reveal.Play(__instance.Player.transform.localPosition.x);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(ChatBubble), nameof(ChatBubble.AlignChildren))]
    public static void ChatBubbleAlignChildrenPostfix(ChatBubble __instance)
    {
        var source = __instance.Background;
        var mask = __instance.MaskArea;
        mask.color = Color.clear;

        var overlay = Overlay(source, mask.transform.localPosition - source.transform.localPosition);
        overlay.size = mask.size;
        var glass = overlay.sharedMaterial;
        glass.SetFloat(Utilities.ShadowPadding, 0f);
        var text = __instance.TextArea;
        var outgoing = text.rectTransform.pivot.x > 0.5f;
        glass.SetColor(Utilities.SolidTint, outgoing ? new Color(0.07f, 0.26f, 0.4f) : new Color(0.11f, 0.18f, 0.25f));
        if (text.color == Color.black)
            text.color = Color.white;
        else if (text.color == Color.red)
            text.color = new Color(1f, 0.66f, 0.61f);
        glass.SetFloat(Utilities.Opacity, Mathf.Lerp(0.65f, 1f, source.color.a));
        Utilities.SetMask(glass, source.sharedMaterial.GetFloat(PlayerMaterial.MaskLayer));
    }

    public static SpriteRenderer Overlay(SpriteRenderer source, Vector2 offset)
    {
        if (source.GetComponentInChildren<GlassPanel>(true) is GlassPanel panel)
            return panel.GetComponent<SpriteRenderer>();

        var overlay = Utilities.CreateRenderer(source.transform, "Glass", source.gameObject.layer);
        overlay.transform.localPosition = new Vector3(offset.x, offset.y, 0.04f);
        overlay.sprite = source.sprite;
        GlassPanel.Attach(overlay, frost: 0.92f);
        source.forceRenderingOff = true;
        return overlay;
    }
}
