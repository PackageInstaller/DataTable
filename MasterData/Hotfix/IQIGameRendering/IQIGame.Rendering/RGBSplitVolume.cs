using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/RGBSplitVolume(色散)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("RGBSplit(色散)", GameRender.PropertyType.None, 1, null)]
public class RGBSplitVolume : BaseVolume, IPostProcessComponent
{
	public ClampedFloatParameter r = new ClampedFloatParameter(0f, -1f, 1f);

	public ClampedFloatParameter g = new ClampedFloatParameter(0f, -1f, 1f);

	public ClampedFloatParameter b = new ClampedFloatParameter(0f, -1f, 1f);

	[IQIGameSign("Intensity 强度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	private const string rKey = "r";

	private const string gKey = "g";

	private const string bKey = "b";

	private const string intensityKey = "intensity";

	public override string Name => CaptureID + GameRender.RGBSplit;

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
		cmd.EnableShaderKeyword(GameRender.ShaderKeywords.RGBSplitEnable);
		cmd.SetGlobalVector(GameRender.ShaderKeywords.RGBSplitParams, new Vector4(r.value, g.value, b.value, intensity.value * 0.02f));
		return false;
	}

	public override void SetFloat(string key, float val)
	{
		switch (key)
		{
		case "r":
			r.value = val;
			break;
		case "g":
			g.value = val;
			break;
		case "b":
			b.value = val;
			break;
		case "intensity":
			intensity.value = val;
			break;
		}
	}

	public override float GetFloat(string key)
	{
		return key switch
		{
			"r" => r.value, 
			"g" => g.value, 
			"b" => b.value, 
			"intensity" => intensity.value, 
			_ => 0f, 
		};
	}
}
