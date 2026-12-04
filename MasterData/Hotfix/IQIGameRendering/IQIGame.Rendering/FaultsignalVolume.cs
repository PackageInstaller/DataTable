using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/FaultsignalVolume(故障效果)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("FaultsignalVolume(故障效果)", GameRender.PropertyType.None, 1, null)]
public class FaultsignalVolume : BaseVolume, IPostProcessComponent
{
	[IQIGameSign("Intensity", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	[IQIGameSign("BlockSize", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter blockSize = new ClampedFloatParameter(24f, 4f, 128f);

	[IQIGameSign("BlockFrequency", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter blockFrequency = new ClampedFloatParameter(0.35f, 0f, 1f);

	[IQIGameSign("OffsetFrequency", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter offsetFrequency = new ClampedFloatParameter(0.25f, 0f, 1f);

	[IQIGameSign("OffsetStrength", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter offsetStrength = new ClampedFloatParameter(18f, 0f, 96f);

	private const string intensityKey = "intensity";

	private const string blockSizeKey = "blockSize";

	private const string blockFrequencyKey = "blockFrequency";

	private const string offsetFrequencyKey = "offsetFrequency";

	private const string offsetStrengthKey = "offsetStrength";

	public override string Name => CaptureID + GameRender.FaultsignalVolume;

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
		context.type = GameRender.ShaderEffectType.Faultsignal;
		Block.AddValue(GameRender.ShaderKeywords.FaultsignalParams, new Vector4(intensity.value, blockSize.value, blockFrequency.value, offsetFrequency.value));
		Block.AddValue(GameRender.ShaderKeywords.FaultsignalParams2, new Vector4(offsetStrength.value, 0f, 0f, 0f));
		GameRender.RenderingUnit(context);
		return true;
	}

	public override void SetFloat(string key, float val)
	{
		switch (key)
		{
		case "intensity":
			intensity.value = val;
			break;
		case "blockSize":
			blockSize.value = val;
			break;
		case "blockFrequency":
			blockFrequency.value = val;
			break;
		case "offsetFrequency":
			offsetFrequency.value = val;
			break;
		case "offsetStrength":
			offsetStrength.value = val;
			break;
		}
	}

	public override float GetFloat(string key)
	{
		return key switch
		{
			"intensity" => intensity.value, 
			"blockSize" => blockSize.value, 
			"blockFrequency" => blockFrequency.value, 
			"offsetFrequency" => offsetFrequency.value, 
			"offsetStrength" => offsetStrength.value, 
			_ => 0f, 
		};
	}
}
