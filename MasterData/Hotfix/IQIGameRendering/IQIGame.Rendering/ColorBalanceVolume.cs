using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/ColorBalanceVolume(色彩平衡)", new Type[] { typeof(UniversalRenderPipeline) })]
public class ColorBalanceVolume : BaseVolume, IPostProcessComponent
{
	public Vector4Parameter shadows = new Vector4Parameter(new Vector4(1f, 1f, 1f, 0f));

	public Vector4Parameter midtones = new Vector4Parameter(new Vector4(1f, 1f, 1f, 0f));

	public Vector4Parameter highlights = new Vector4Parameter(new Vector4(1f, 1f, 1f, 0f));

	public MinFloatParameter shadowsStart = new MinFloatParameter(0f, 0f);

	public MinFloatParameter shadowsEnd = new MinFloatParameter(0.3f, 0f);

	public MinFloatParameter highlightsStart = new MinFloatParameter(0.55f, 0f);

	public MinFloatParameter highlightsEnd = new MinFloatParameter(1f, 0f);

	private Vector4 emptyValue = new Vector4(1f, 1f, 1f, 0f);

	public override string Name => CaptureID + GameRender.ColorBalanceVolume;

	public override bool IsUberPost()
	{
		return true;
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		cmd.SetGlobalFloat(GameRender.ShaderKeywords.UsedColorBalance, 1f);
		cmd.SetGlobalVector(value: new Vector4(shadowsStart.value, shadowsEnd.value, highlightsStart.value, highlightsEnd.value), name: GameRender.ShaderKeywords.ShaHiLimits);
		var (value, value2, value3) = ColorUtils.PrepareShadowsMidtonesHighlights(shadows.overrideState ? shadows.value : emptyValue, midtones.overrideState ? midtones.value : emptyValue, highlights.overrideState ? highlights.value : emptyValue);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.Shadows, value);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.Midtones, value2);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.Highlights, value3);
		return false;
	}
}
