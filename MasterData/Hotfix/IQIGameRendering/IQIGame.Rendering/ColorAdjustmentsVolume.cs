using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/ColorAdjustmentsVolume(校色)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("ColorAdjustmentsVolume(校色)", GameRender.PropertyType.None, 1, null)]
public class ColorAdjustmentsVolume : BaseVolume, IPostProcessComponent
{
	[IQIGameSign("PostExposure 曝光", GameRender.PropertyType.Float, 1, null)]
	public FloatParameter postExposure = new FloatParameter(1f);

	[IQIGameSign("contrast 对比度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter contrast = new ClampedFloatParameter(0f, -100f, 100f);

	[IQIGameSign("Hue", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter hueShift = new ClampedFloatParameter(0f, -180f, 180f);

	[IQIGameSign("Saturation 饱和度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter saturation = new ClampedFloatParameter(0f, -100f, 100f);

	[IQIGameSign("ColorFilter 颜色过滤", GameRender.PropertyType.Color, 1, null)]
	public ColorParameter colorFilter = new ColorParameter(Color.white, hdr: true, showAlpha: false, showEyeDropper: true);

	private const string postExposureKey = "postExposure";

	private const string contrastKey = "contrast";

	private const string hueShiftKey = "hueShift";

	private const string saturationKey = "saturation";

	private const string colorFilterKey = "colorFilter";

	public override string Name => CaptureID + GameRender.ColorAdjustmentsVolume;

	public override bool IsUberPost()
	{
		return true;
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		cmd.SetGlobalVector(value: new Vector4(hueShift.value / 360f, saturation.value / 100f + 1f, contrast.value / 100f + 1f, Mathf.Pow(2f, postExposure.value)), name: GameRender.ShaderKeywords.ColorAdjustParams);
		cmd.SetGlobalColor(GameRender.ShaderKeywords.ColorFilterParams, colorFilter.value);
		return false;
	}

	public override void SetFloat(string key, float val)
	{
		switch (key)
		{
		case "postExposure":
			postExposure.value = val;
			break;
		case "contrast":
			contrast.value = val;
			break;
		case "hueShift":
			hueShift.value = val;
			break;
		case "saturation":
			saturation.value = val;
			break;
		}
	}

	public override float GetFloat(string key)
	{
		return key switch
		{
			"postExposure" => postExposure.value, 
			"contrast" => contrast.value, 
			"hueShift" => hueShift.value, 
			"saturation" => saturation.value, 
			_ => 0f, 
		};
	}

	public override void SetColor(string key, Color val)
	{
		colorFilter.value = val;
	}

	public override Color GetColor(string key)
	{
		return colorFilter.value;
	}
}
