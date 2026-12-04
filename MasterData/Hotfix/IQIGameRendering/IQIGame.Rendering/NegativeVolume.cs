using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/NegativeVolume(负片)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("NegativeVolume(负片)", GameRender.PropertyType.None, 1, null)]
public class NegativeVolume : BaseVolume, IPostProcessComponent
{
	[IQIGameSign("Intensity 强度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	[IQIGameSign("Color Enhance 色彩增强", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter colorEnhance = new ClampedFloatParameter(1f, 0f, 2f);

	private const string intensityKey = "intensity";

	private const string colorEnhanceKey = "colorEnhance";

	public override string Name => CaptureID + GameRender.NegativeVolume;

	public override bool IsUberPost()
	{
		return true;
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		if (intensity.value <= 0f)
		{
			return false;
		}
		cmd.SetGlobalVector(GameRender.ShaderKeywords.NegativeParams, new Vector4(intensity.value, colorEnhance.value, 0f, 0f));
		return false;
	}

	public override void SetFloat(string key, float val)
	{
		if (!(key == "intensity"))
		{
			if (key == "colorEnhance")
			{
				colorEnhance.value = val;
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
			if (key == "colorEnhance")
			{
				return colorEnhance.value;
			}
			return 0f;
		}
		return intensity.value;
	}
}
