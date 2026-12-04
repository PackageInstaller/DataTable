using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/LiftGammaGainVolume(调色盘)", new Type[] { typeof(UniversalRenderPipeline) })]
public class LiftGammaGainVolume : BaseVolume, IPostProcessComponent
{
	public Vector4Parameter Lift = new Vector4Parameter(new Vector4(1f, 1f, 1f, 0f));

	public Vector4Parameter Gamma = new Vector4Parameter(new Vector4(1f, 1f, 1f, 0f));

	public Vector4Parameter Gain = new Vector4Parameter(new Vector4(1f, 1f, 1f, 0f));

	private Vector4 emptyValue = new Vector4(1f, 1f, 1f, 0f);

	public override string Name => CaptureID + GameRender.LiftGammaGainVolume;

	public override bool IsUberPost()
	{
		return true;
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		cmd.SetGlobalFloat(GameRender.ShaderKeywords.UsedColorWheels, 1f);
		var (value, value2, value3) = ColorUtils.PrepareLiftGammaGain(Lift.overrideState ? Lift.value : emptyValue, Gamma.overrideState ? Gamma.value : emptyValue, Gain.overrideState ? Gain.value : emptyValue);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.Lift, value);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.Gamma, value2);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.Gain, value3);
		return false;
	}
}
