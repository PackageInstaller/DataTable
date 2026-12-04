using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/Bloom(辉光)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("Bloom(辉光)", GameRender.PropertyType.None, 1, null)]
public class BloomVolume : BaseVolume
{
	[IQIGameSign("Threshold 阈值", GameRender.PropertyType.Float, 1, null)]
	public FloatParameter threshold = new FloatParameter(1f);

	public FloatParameter clamp = new FloatParameter(5f);

	[IQIGameSign("Intensity 强度", GameRender.PropertyType.Float, 1, null)]
	public FloatParameter intensity = new FloatParameter(0f);

	public ClampedFloatParameter sigma = new ClampedFloatParameter(0f, 0.1f, 10f);

	public ClampedFloatParameter radius = new ClampedFloatParameter(0f, 0f, 1f);

	[IQIGameSign("Color 颜色", GameRender.PropertyType.Color, 1, null)]
	public ColorParameter color = new ColorParameter(Color.white);

	public FloatParameter smooth = new FloatParameter(2.51f);

	public FloatParameter brightnessThreshold = new FloatParameter(0.03f);

	public FloatParameter expDark = new FloatParameter(0f);

	public FloatParameter expLight = new FloatParameter(1f);

	public ClampedIntParameter iterTimes = new ClampedIntParameter(2, 2, 8);

	public ClampedIntParameter quality = new ClampedIntParameter(1, 1, 5);

	public BoolParameter useUnityBloom = new BoolParameter(value: false);

	private RenderTargetHandle thresholdCache;

	private RenderTargetHandle blurCache;

	public override string Name => CaptureID + GameRender.BloomVolumeKey;

	public override bool IsUberPost()
	{
		return true;
	}

	protected override void OnEnabled()
	{
		thresholdCache = default;
		thresholdCache.Init("BloomThresholdTemp");
		blurCache = default;
		blurCache.Init(GameRender.ShaderKeywords.BloomBlurTex);
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		if (intensity.value <= 0f)
		{
			return false;
		}
		cmd.EnableShaderKeyword(GameRender.ShaderKeywords.BloomEnable);
		GraphicsFormat graphicsFormat;
		if (SystemInfo.IsFormatSupported(GraphicsFormat.B10G11R11_UFloatPack32, FormatUsage.Blend))
		{
			graphicsFormat = GraphicsFormat.B10G11R11_UFloatPack32;
		}
		else
		{
			graphicsFormat = ((QualitySettings.activeColorSpace == ColorSpace.Linear) ? GraphicsFormat.R8G8B8A8_SRGB : GraphicsFormat.R8G8B8A8_UNorm);
		}
		RenderTextureDescriptor descriptor = context.descriptor;
		if (true)
		{
			descriptor.width >>= 1;
			descriptor.height >>= 1;
		}
		descriptor.graphicsFormat = graphicsFormat;
		int temporaryRT = GameRender.Instance.GetTemporaryRT(cmd, thresholdCache.id, descriptor);
		GameRender.Instance.GetTemporaryRT(cmd, blurCache.id, descriptor);
		RenderTargetHandle inputHandle = context.inputHandle;
		RenderTargetHandle outputHandle = context.outputHandle;
		RenderTextureDescriptor descriptor2 = context.descriptor;
		context.outputHandle = thresholdCache;
		BrightnessFilter(context);
		context.inputHandle = thresholdCache;
		context.outputHandle = blurCache;
		context.descriptor = descriptor;
		Blur(context);
		cmd.SetGlobalTexture(GameRender.ShaderKeywords.BloomBlurTex, blurCache.Identifier());
		cmd.SetGlobalVector(value: new Vector4(smooth.value, brightnessThreshold.value, expDark.value, expLight.value), name: GameRender.ShaderKeywords.SigmoidParams);
		Color color = this.color.value * intensity.value;
		cmd.SetGlobalColor(value: new Color(Mathf.GammaToLinearSpace(color.r), Mathf.GammaToLinearSpace(color.g), Mathf.GammaToLinearSpace(color.b), 1f), name: GameRender.ShaderKeywords.BloomColor);
		context.inputHandle = inputHandle;
		context.outputHandle = outputHandle;
		context.descriptor = descriptor2;
		GameRender.Instance.ReleaseTemporaryRT(cmd, temporaryRT);
		return false;
	}

	private void BrightnessFilter(GameRender.EffectContext unit)
	{
		unit.type = GameRender.ShaderEffectType.BrightnessFilter;
		float value = Mathf.GammaToLinearSpace(threshold.value);
		Block.AddValue(GameRender.ShaderKeywords.ThresholdKey, value);
		Block.AddValue(GameRender.ShaderKeywords.ClampKey, clamp.value);
		GameRender.RenderingUnit(unit);
	}

	private void Blur(GameRender.EffectContext unit)
	{
		unit.type = (useUnityBloom.value ? GameRender.ShaderEffectType.UnityBloomGaussianBlur : GameRender.ShaderEffectType.LODGaussianBlur);
		Block.AddValue(GameRender.ShaderKeywords.BlurRadiusKey, radius.value);
		Block.AddValue(GameRender.ShaderKeywords.RadiusKey, radius.value);
		Block.AddValue(GameRender.ShaderKeywords.TimesKey, iterTimes.value);
		Block.AddValue(GameRender.ShaderKeywords.Mode, quality.value);
		Block.AddValue(GameRender.ShaderKeywords.Sigma, sigma.value);
		GameRender.RenderingUnit(unit);
	}

	private void SigmoidBlend(GameRender.EffectContext unit)
	{
		unit.type = GameRender.ShaderEffectType.SigmoidBlend;
		Block.AddValue(GameRender.ShaderKeywords.SigmoidParams, new Vector4(smooth.value, brightnessThreshold.value, expDark.value, expLight.value));
		Color color = this.color.value * intensity.value;
		Color value = new Color(Mathf.GammaToLinearSpace(color.r), Mathf.GammaToLinearSpace(color.g), Mathf.GammaToLinearSpace(color.b));
		Block.AddValue(GameRender.ShaderKeywords.Color, value);
		GameRender.RenderingUnit(unit);
	}

	public override void SetFloat(string key, float val)
	{
		intensity.value = val;
	}

	public override float GetFloat(string key)
	{
		return intensity.value;
	}

	public override void SetColor(string key, Color val)
	{
		color.value = val;
	}

	public override Color GetColor(string key)
	{
		return color.value;
	}
}
