using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/BlackWhiteVolume(黑白闪)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("BlackWhiteVolume(黑白闪)", GameRender.PropertyType.None, 1, null)]
public class BlackWhiteVolume : BaseVolume, IPostProcessComponent
{
	[IQIGameSign("笔触贴图", GameRender.PropertyType.Texture, 1, null)]
	public Texture2DParameter brushTex = new Texture2DParameter(null);

	[IQIGameSign("黑白过渡阈值", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter threshold = new ClampedFloatParameter(0.5f, 0f, 1f);

	[IQIGameSign("笔触强度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter brushIntensity = new ClampedFloatParameter(0f, 0f, 1f);

	[IQIGameSign("黑色区域颜色", GameRender.PropertyType.Color, 1, null)]
	public ColorParameter blackColor = new ColorParameter(Color.black);

	[IQIGameSign("白色区域颜色", GameRender.PropertyType.Color, 1, null)]
	public ColorParameter whiteColor = new ColorParameter(Color.white);

	private const string brushTexKey = "brushTex";

	private const string thresholdKey = "threshold";

	private const string brushIntensityKey = "brushIntensity";

	private const string blackColorKey = "blackColor";

	private const string whiteColorKey = "whiteColor";

	public override string Name => CaptureID + GameRender.BlackWhiteVolume;

	public override bool IsUberPost()
	{
		return true;
	}

	public override bool IsActive()
	{
		return base.IsActive();
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		cmd.EnableShaderKeyword(GameRender.ShaderKeywords.BlackWhiteFlickerEnable);
		cmd.SetGlobalColor(GameRender.ShaderKeywords.BlackFlickerColor, blackColor.value);
		cmd.SetGlobalColor(GameRender.ShaderKeywords.WhiteFlickerColor, whiteColor.value);
		cmd.SetGlobalTexture(GameRender.ShaderKeywords.FlickerBrushTex, brushTex.value);
		float value = threshold.value;
		float value2 = brushIntensity.value;
		cmd.SetGlobalVector(value: new Vector4(value, value2, 0f, 0f), name: GameRender.ShaderKeywords.BlackWhiteParams);
		return false;
	}

	public override void SetFloat(string key, float val)
	{
		if (!(key == "threshold"))
		{
			if (key == "brushIntensity")
			{
				brushIntensity.value = val;
			}
		}
		else
		{
			threshold.value = val;
		}
	}

	public override float GetFloat(string key)
	{
		if (!(key == "threshold"))
		{
			if (key == "brushIntensity")
			{
				return brushIntensity.value;
			}
			return 0f;
		}
		return threshold.value;
	}

	public override void SetColor(string key, Color val)
	{
		if (!(key == "blackColor"))
		{
			if (key == "whiteColor")
			{
				whiteColor.value = val;
			}
		}
		else
		{
			blackColor.value = val;
		}
	}

	public override Color GetColor(string key)
	{
		if (!(key == "blackColor"))
		{
			if (key == "whiteColor")
			{
				return whiteColor.value;
			}
			return default;
		}
		return blackColor.value;
	}

	public override void SetTexture(string key, Texture val)
	{
		brushTex.value = val;
	}

	public override Texture GetTexture(string key)
	{
		return brushTex.value;
	}
}
