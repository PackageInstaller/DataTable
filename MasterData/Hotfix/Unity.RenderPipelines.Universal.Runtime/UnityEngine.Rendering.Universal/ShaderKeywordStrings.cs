using System;

namespace UnityEngine.Rendering.Universal;

public static class ShaderKeywordStrings
{
	public static readonly string MainLightShadows = "_MAIN_LIGHT_SHADOWS";

	public static readonly string MainLightShadowCascades = "_MAIN_LIGHT_SHADOWS_CASCADE";

	public static readonly string AdditionalLightsVertex = "_ADDITIONAL_LIGHTS_VERTEX";

	public static readonly string AdditionalLightsPixel = "_ADDITIONAL_LIGHTS";

	public static readonly string AdditionalLightShadows = "_ADDITIONAL_LIGHT_SHADOWS";

	public static readonly string SoftShadows = "_SHADOWS_SOFT";

	public static readonly string MixedLightingSubtractive = "_MIXED_LIGHTING_SUBTRACTIVE";

	public static readonly string MixedLightingShadowMask = "_MIXED_LIGHTING_SHADOWMASK";

	public static readonly string MainLightCookie = "_MAIN_LIGHT_COOKIE";

	public static readonly string AdditionalLightsCookie = "_ADDITIONAL_LIGHTS_COOKIE";

	public static readonly string DepthNoMsaa = "_DEPTH_NO_MSAA";

	public static readonly string DepthMsaa2 = "_DEPTH_MSAA_2";

	public static readonly string DepthMsaa4 = "_DEPTH_MSAA_4";

	public static readonly string LinearToSRGBConversion = "_LINEAR_TO_SRGB_CONVERSION";

	public static readonly string ForGammaUILinearToSRGBConversion = "_FOR_GAMMA_UI_LINEAR_TO_SRGB_CONVERSION";

	public static readonly string ForGammaUISRGBToLinearConversion = "_FOR_GAMMA_UI_SRGB_TO_LINEAR_CONVERSION";

	[Obsolete("The _KILL_ALPHA shader keyword is deprecated in the Universal Render Pipeline.")]
	public static readonly string KillAlpha = "_KILL_ALPHA";

	public static readonly string SmaaLow = "_SMAA_PRESET_LOW";

	public static readonly string SmaaMedium = "_SMAA_PRESET_MEDIUM";

	public static readonly string SmaaHigh = "_SMAA_PRESET_HIGH";

	public static readonly string PaniniGeneric = "_GENERIC";

	public static readonly string PaniniUnitDistance = "_UNIT_DISTANCE";

	public static readonly string BloomLQ = "_BLOOM_LQ";

	public static readonly string BloomHQ = "_BLOOM_HQ";

	public static readonly string BloomEXT = "_BLOOM_EXT";

	public static readonly string BloomToon = "_BLOOM_TOON";

	public static readonly string BloomLQDirt = "_BLOOM_LQ_DIRT";

	public static readonly string BloomHQDirt = "_BLOOM_HQ_DIRT";

	public static readonly string BloomUseLuminace = "_BLOOM_USE_LUMINACE";

	public static readonly string LightShaft = "_LIGHT_SHAFT";

	public static readonly string SSAO = "_SSAO";

	public static readonly string UseRGBM = "_USE_RGBM";

	public static readonly string Distortion = "_DISTORTION";

	public static readonly string ChromaticAberration = "_CHROMATIC_ABERRATION";

	public static readonly string HDRGrading = "_HDR_GRADING";

	public static readonly string TonemapACES = "_TONEMAP_ACES";

	public static readonly string TonemapNeutral = "_TONEMAP_NEUTRAL";

	public static readonly string TonemapUnrealFilmic = "_TONEMAP_UNREAL_FILMIC";

	public static readonly string FilmGrain = "_FILM_GRAIN";

	public static readonly string FullScreenBG = "_FULLSCREEN_BG";

	public static readonly string OutlineAndFresnel = "_OUTLINEANDFRESNEL";

	public static readonly string EnableSceneScanLine = "_ENABLE_SCENE_SCAN_LINE";

	public static readonly string LinearFog = "_LINEAR_FOG_ONLY";

	public static readonly string ExponentialHeightFog = "_EXPONENTIAL_HEIGHT_FOG";

	public static readonly string ExponentialHeightFogOpaquePost = "_EXPONENTIAL_HEIGHT_FOG_OPAQUE_POST";

	public static readonly string MotionVector = "_MOTION_VECTOR";

	public static readonly string TemporalAntiAliasingOn = "_TEMPORAL_ANTI_ALIASING_ON";

	public static readonly string TAAHighQuality = "_TAA_HIGH_QUALITY";

	public static readonly string TAAMediumQuality = "_TAA_MEDIUM_QUALITY";

	public static readonly string TAAEnableAlpha = "_ENABLE_ALPHA";

	public static readonly string FxaaLQ = "_FXAA_LQ";

	public static readonly string FxaaMQ = "_FXAA_MQ";

	public static readonly string FxaaHQ = "_FXAA_HQ";

	public static readonly string Dithering = "_DITHERING";

	public static readonly string TextureOverlay = "_TEXTURE_OVERLAY";

	public static readonly string Mask = "_MASK";

	public static readonly string HighQualitySampling = "_HIGH_QUALITY_SAMPLING";

	public static readonly string MultiRenderTarget = "_MRT";

	public static readonly string MultiRenderSubpass = "_MULTI_RENDER_SUBPASS";

	public static readonly string BOX_SCAN_LINE = "_BOX_SCAN_LINE";

	public static readonly string RADIAL_SCAN_LINE = "_RADIAL_SCAN_LINE";

	public static readonly string BarrelDistortion = "_BARREL_DISTORTION";

	public static readonly string RARELY_USE_VARIENT = "_RARELY_USE_VARIENT";
}
