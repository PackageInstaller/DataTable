using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/SharpenVolume(锐化)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("SharpenVolume(锐化)", GameRender.PropertyType.None, 1, null)]
public class SharpenVolume : BaseVolume, IPostProcessComponent
{
	public enum SharpenMode
	{
		Mobile,
		Strong
	}

	[Tooltip("锐化模式")]
	public EnumTypeParameter<SharpenMode> mode = new EnumTypeParameter<SharpenMode>(SharpenMode.Mobile);

	[IQIGameSign("Intensity 强度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 2f);

	[IQIGameSign("Threshold 阈值", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter threshold = new ClampedFloatParameter(0.02f, 0f, 0.2f);

	private const string intensityKey = "intensity";

	private const string thresholdKey = "threshold";

	private const string modeKey = "mode";

	public override string Name => CaptureID + GameRender.SharpenVolume;

	public override bool IsActive()
	{
		if (base.IsActive())
		{
			return intensity.value > 0f;
		}
		return false;
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		context.type = GameRender.ShaderEffectType.Sharpen;
		Block.AddValue(GameRender.ShaderKeywords.SharpenParams, new Vector4(intensity.value, threshold.value, 0f, 0f));
		Block.AddValue(GameRender.ShaderKeywords.SharpenMode, (int)mode.value);
		GameRender.RenderingUnit(context);
		return true;
	}

	public override void SetFloat(string key, float val)
	{
		if (!(key == "intensity"))
		{
			if (key == "threshold")
			{
				threshold.value = val;
			}
		}
		else
		{
			intensity.value = val;
		}
	}

	public override float GetFloat(string key)
	{
		if (!(key == "intensity"))
		{
			if (key == "threshold")
			{
				return threshold.value;
			}
			return 0f;
		}
		return intensity.value;
	}

	public override void SetInt(string key, int val)
	{
		if (key == "mode")
		{
			mode.value = (SharpenMode)val;
		}
	}

	public override int GetInt(string key)
	{
		if (key == "mode")
		{
			return (int)mode.value;
		}
		return 0;
	}
}
