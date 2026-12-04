using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/RoomView(房间视野)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("RoomView(房间视野)", GameRender.PropertyType.None, 1, null)]
public class RoomViewVolume : BaseVolume, IPostProcessComponent
{
	public Texture3DParameter noise = new Texture3DParameter(null);

	[IQIGameSign("FogDensity 密度", GameRender.PropertyType.Float, 1, null)]
	public FloatParameter FogDensity = new FloatParameter(1f);

	[IQIGameSign("FogColor 颜色", GameRender.PropertyType.Color, 1, null)]
	public ColorParameter FogColor = new ColorParameter(Color.white);

	[IQIGameSign("FogStart 开始距离", GameRender.PropertyType.Float, 1, null)]
	public FloatParameter FogStart = new FloatParameter(0.1f);

	[IQIGameSign("FogEnd 结束距离", GameRender.PropertyType.Float, 1, null)]
	public FloatParameter FogEnd = new FloatParameter(1.1f);

	[IQIGameSign("FogEdgeSoftness 边缘柔和度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter FogEdgeSoftness = new ClampedFloatParameter(1f, 0f, 1f);

	[IQIGameSign("FogXSpeed X流动速度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter FogXSpeed = new ClampedFloatParameter(0.04f, 0f, 0.5f);

	[IQIGameSign("FogYSpeed Y流动速度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter FogYSpeed = new ClampedFloatParameter(0.01f, 0f, 0.5f);

	[IQIGameSign("NoiseAmount 噪声密度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter NoiseAmount = new ClampedFloatParameter(0.5f, 0f, 1f);

	[IQIGameSign("FogHeight 高度", GameRender.PropertyType.Float, 1, null)]
	public FloatParameter FogHeight = new FloatParameter(0.1f);

	public ClampedFloatParameter UseSkyColor = new ClampedFloatParameter(0f, 0f, 1f);

	private const string FogDensityKey = "FogDensity";

	private const string FogStartKey = "FogStart";

	private const string FogEndKey = "FogEnd";

	private const string FogEdgeSoftnessKey = "FogEdgeSoftness";

	private const string FogXSpeedKey = "FogXSpeed";

	private const string FogYSpeedKey = "FogYSpeed";

	private const string NoiseAmountKey = "NoiseAmount";

	private const string FogHeightKey = "FogHeight";

	public override string Name => CaptureID + GameRender.RoomViewVolume;

	public override bool IsUberPost()
	{
		return true;
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		if (FogDensity.value <= 0f)
		{
			return false;
		}
		cmd.DisableShaderKeyword(GameRender.ShaderKeywords.FogEnable);
		cmd.EnableShaderKeyword(GameRender.ShaderKeywords.RoomViewEnable);
		if ((bool)noise.value)
		{
			cmd.SetGlobalTexture(GameRender.ShaderKeywords.FogNoise, noise.value);
		}
		cmd.SetGlobalVector(value: new Vector4(FogStart.value, FogEnd.value, FogHeight.value, FogDensity.value), name: GameRender.ShaderKeywords.FogLinear);
		cmd.SetGlobalFloat(GameRender.ShaderKeywords.FogEdgeSoftness, FogEdgeSoftness.value);
		cmd.SetGlobalVector(value: new Vector4(FogXSpeed.value, FogYSpeed.value, NoiseAmount.value, UseSkyColor.value), name: GameRender.ShaderKeywords.FogParams);
		cmd.SetGlobalColor(GameRender.ShaderKeywords.FogColor, FogColor.value);
		return false;
	}

	public override void SetFloat(string key, float val)
	{
		switch (key)
		{
		case "FogDensity":
			FogDensity.value = val;
			break;
		case "FogStart":
			FogStart.value = val;
			break;
		case "FogEnd":
			FogEnd.value = val;
			break;
		case "FogEdgeSoftness":
			FogEdgeSoftness.value = val;
			break;
		case "FogXSpeed":
			FogXSpeed.value = val;
			break;
		case "FogYSpeed":
			FogYSpeed.value = val;
			break;
		case "NoiseAmount":
			NoiseAmount.value = val;
			break;
		case "FogHeight":
			FogHeight.value = val;
			break;
		}
	}

	public override float GetFloat(string key)
	{
		return key switch
		{
			"FogDensity" => FogDensity.value, 
			"FogStart" => FogStart.value, 
			"FogEnd" => FogEnd.value, 
			"FogEdgeSoftness" => FogEdgeSoftness.value, 
			"FogXSpeed" => FogXSpeed.value, 
			"FogYSpeed" => FogYSpeed.value, 
			"NoiseAmount" => NoiseAmount.value, 
			"FogHeight" => FogHeight.value, 
			_ => 0f, 
		};
	}

	public override void SetColor(string key, Color val)
	{
		FogColor.value = val;
	}

	public override Color GetColor(string key)
	{
		return FogColor.value;
	}
}
