using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/VignetteVolume(暗角)", new Type[] { typeof(UniversalRenderPipeline) })]
public class VignetteVolume : BaseVolume, IPostProcessComponent
{
	public ColorParameter color = new ColorParameter(Color.black);

	public Vector2Parameter center = new Vector2Parameter(new Vector2(0.5f, 0.5f));

	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	public ClampedFloatParameter smoothness = new ClampedFloatParameter(0.01f, 0.01f, 1f);

	public BoolParameter rounded = new BoolParameter(value: false);

	public override string Name => CaptureID + GameRender.VignetteVolumeKey;

	public override bool IsUberPost()
	{
		return true;
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		Vector4 value = new Vector4(color.value.r, color.value.g, color.value.b, intensity.value * 3f);
		float w = (rounded.value ? ((float)context.descriptor.width / (float)context.descriptor.height) : 1f);
		Vector4 value2 = new Vector4(center.value.x, center.value.y, smoothness.value * 5f, w);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.VignetteColor, value);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.VignetteParams, value2);
		return false;
	}
}
