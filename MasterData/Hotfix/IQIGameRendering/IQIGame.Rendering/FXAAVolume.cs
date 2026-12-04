using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/FXAAVolume(快速近似抗锯齿)", new Type[] { typeof(UniversalRenderPipeline) })]
public class FXAAVolume : BaseVolume, IPostProcessComponent
{
	[IQIGameSign("Sharpen Intensity", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter sharpenIntensity = new ClampedFloatParameter(0f, 0f, 1f);

	[IQIGameSign("Sharpen Threshold", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter sharpenThreshold = new ClampedFloatParameter(0.02f, 0f, 0.2f);

	public override string Name => CaptureID + GameRender.FXAAVolume;

	public override bool IsUberPost()
	{
		return true;
	}

	public override bool IsActive()
	{
		if (base.IsActive())
		{
			return GameRenderLOD.Instance.FXAAEnabled;
		}
		return false;
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		cmd.EnableShaderKeyword(GameRender.ShaderKeywords.UnityFXAAEnable);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.FXAAParams, new Vector4(sharpenIntensity.value, sharpenThreshold.value, 0f, 0f));
		return false;
	}
}
