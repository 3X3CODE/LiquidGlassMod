using Reactor.Utilities;
using Reactor.Utilities.Extensions;
using UnityEngine;

namespace LiquidGlassMod;

public static class AssetLoader
{
    public static readonly AssetBundle Bundle = AssetBundleManager.Load("liquidglass");
    public static readonly Shader LiquidGlassShader = Bundle.LoadAsset<Shader>("LiquidGlass.shader")?.DontUnload();
    public static readonly Sprite? Nebula = Bundle.LoadAsset<Sprite>("Nebula.png")?.DontUnload();
}
