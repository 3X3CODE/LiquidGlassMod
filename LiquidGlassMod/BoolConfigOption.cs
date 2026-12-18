using UnityEngine;

namespace LiquidGlassMod;

// Code from Pix
public sealed class BoolConfigOption(SpriteRenderer check, Material glass)
{
    public const float Duration = 0.4f;
    public static readonly Vector2 Size = new(1.94f, 1.04f);

    public float source;
    public float target;
    public float position;
    public float elapsed;

    public void Initialize()
    {
        position = target = check.enabled ? 1f : 0f;
        Draw(glass, position);
    }

    public void Animate(float dt)
    {
        var next = check.enabled ? 1f : 0f;
        if (target != next)
        {
            source = position;
            target = next;
            elapsed = 0f;
        }

        if (position == target)
            return;

        elapsed = Mathf.Min(Duration, elapsed + dt);
        var t = elapsed / Duration;
        var spring = Mathf.Lerp(Utilities.EaseInOutBack(t), Utilities.EaseInOutElastic(t), 0.35f);
        position = Mathf.Lerp(source, target, Mathf.Lerp(t, spring, 0.4f));
        Draw(glass, position);
    }

    public static void Draw(Material glass, float position)
    {
        var travel = 4f * position * (1f - position);
        glass.SetFloat(Utilities.Switch, position);
        glass.SetFloat(Utilities.Readability, 1f - 0.88f * travel);
        glass.SetColor(Utilities.SolidTint, Color.Lerp(new Color(0.16f, 0.20f, 0.24f),
            new Color(0.04f, 0.59f, 0.48f), position));
    }
}
