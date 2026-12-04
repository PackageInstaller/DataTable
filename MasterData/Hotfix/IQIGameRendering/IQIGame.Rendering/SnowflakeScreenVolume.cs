using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/SnowflakeScreenVolume(雪花屏)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("SnowflakeScreenVolume(雪花屏)", GameRender.PropertyType.None, 1, null)]
public class SnowflakeScreenVolume : BaseVolume, IPostProcessComponent
{
	[IQIGameSign("Intensity 强度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	[IQIGameSign("Size 雪花大小", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter size = new ClampedFloatParameter(2f, 1f, 64f);

	[IQIGameSign("Speed 闪烁速度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter speed = new ClampedFloatParameter(30f, 0f, 120f);

	private const string intensityKey = "intensity";

	private const string sizeKey = "size";

	private const string speedKey = "speed";

	public override string Name => CaptureID + GameRender.SnowflakeScreenVolume;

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
		context.type = GameRender.ShaderEffectType.SnowflakeScreen;
		Block.AddValue(GameRender.ShaderKeywords.SnowflakeScreenParams, new Vector4(intensity.value, size.value, speed.value, 0f));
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
		case "size":
			size.value = val;
			break;
		case "speed":
			speed.value = val;
			break;
		}
	}

	public override float GetFloat(string key)
	{
		return key switch
		{
			"intensity" => intensity.value, 
			"size" => size.value, 
			"speed" => speed.value, 
			_ => 0f, 
		};
	}
}
