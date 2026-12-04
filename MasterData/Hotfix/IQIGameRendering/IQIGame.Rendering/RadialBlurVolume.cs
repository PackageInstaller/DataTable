using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/RadialBlurVolume(径向模糊)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("RadialBlurVolume(径向模糊)", GameRender.PropertyType.None, 1, null)]
public class RadialBlurVolume : BaseVolume, IPostProcessComponent
{
	[IQIGameSign("X 模糊方向", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter X = new ClampedFloatParameter(0.5f, 0f, 1f);

	[IQIGameSign("Y 模糊方向", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter Y = new ClampedFloatParameter(0.5f, 0f, 1f);

	[IQIGameSign("Intensity 强度", GameRender.PropertyType.Float, 1, null)]
	public FloatParameter Intensity = new FloatParameter(1f);

	[IQIGameSign("Radius 光圈", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter Radius = new ClampedFloatParameter(0f, 0f, 1f);

	public ClampedIntParameter Times = new ClampedIntParameter(8, 8, 16);

	private const string XKey = "X";

	private const string YKey = "Y";

	private const string IntensityKey = "Intensity";

	private const string RadiusKey = "Radius";

	public override string Name => CaptureID + GameRender.RadialBlurVolume;

	public override bool IsUberPost()
	{
		return false;
	}

	public override bool IsActive()
	{
		if (base.IsActive())
		{
			return Intensity.value > 0f;
		}
		return false;
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		if (Intensity.value <= 0f)
		{
			return false;
		}
		context.type = GameRender.ShaderEffectType.RadialBlur;
		Block.AddValue(GameRender.ShaderKeywords.Params, new Vector4(X.value, Y.value, Intensity.value, Radius.value));
		Block.AddValue(GameRender.ShaderKeywords.TimesKey, Times.value);
		GameRender.RenderingUnit(context);
		return true;
	}

	public override void SetFloat(string key, float val)
	{
		switch (key)
		{
		case "X":
			X.value = val;
			break;
		case "Y":
			Y.value = val;
			break;
		case "Intensity":
			Intensity.value = val;
			break;
		case "Radius":
			Radius.value = val;
			break;
		}
	}

	public override float GetFloat(string key)
	{
		return key switch
		{
			"X" => X.value, 
			"Y" => Y.value, 
			"Intensity" => Intensity.value, 
			"Radius" => Radius.value, 
			_ => 0f, 
		};
	}
}
