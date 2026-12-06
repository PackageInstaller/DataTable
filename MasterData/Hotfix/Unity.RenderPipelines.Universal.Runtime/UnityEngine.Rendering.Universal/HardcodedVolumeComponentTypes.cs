using System;
using System.Collections.Generic;
using CharacterRimLightRenderFeature;
using RenderObjectsIdMask;

namespace UnityEngine.Rendering.Universal;

internal static class HardcodedVolumeComponentTypes
{
	private static readonly Type[] s_Types = new Type[57]
	{
		typeof(RenderIDMaskVolume),
		typeof(CharacterRimLightVolume),
		typeof(AnamorphicFlares),
		typeof(BarrelDistortion),
		typeof(Bloom),
		typeof(BloomExt),
		typeof(ChannelMixer),
		typeof(ChromaticAberration),
		typeof(CloudShadow),
		typeof(ColorAdjustments),
		typeof(ColorCurves),
		typeof(ColorLookup),
		typeof(ComicRadialLine),
		typeof(Crack),
		typeof(CRTScanline),
		typeof(DarKovFogOfWar),
		typeof(DepthOfField),
		typeof(EdgeDetect),
		typeof(ExponentialHeightFog),
		typeof(EyeAdaptation),
		typeof(FadingEdge),
		typeof(FidelityFXSuperResolution),
		typeof(FilmGrain),
		typeof(FogOfWar),
		typeof(FullScreenBG),
		typeof(GenerateMask),
		typeof(GFMotionBlur),
		typeof(GroundTruthAmbientOcclusion),
		typeof(LensDistortion),
		typeof(LiftGammaGain),
		typeof(LightShaft),
		typeof(MotionBlur),
		typeof(OpaqueDepthOfField),
		typeof(OutlineAndFresnel),
		typeof(PaniniProjection),
		typeof(PlanarReflectionVolume),
		typeof(PurkinjeShift),
		typeof(RadialBlur),
		typeof(RenderGachaTransparentAfterDOF),
		typeof(RollbackEffect),
		typeof(ScanLineEx),
		typeof(SceneColorLookup),
		typeof(SceneGaussianBlur),
		typeof(SceneScanLine),
		typeof(SceneShadowsMidtonesHighlights),
		typeof(ScreenSpaceAmbientOcclusion),
		typeof(ShadowsMidtonesHighlights),
		typeof(Sharpen),
		typeof(SplitToning),
		typeof(Streak),
		typeof(SunFlares),
		typeof(TAA),
		typeof(TemporalAntiAliasing),
		typeof(TextureOverlay),
		typeof(Tonemapping),
		typeof(Vignette),
		typeof(WhiteBalance)
	};

	public static IEnumerable<Type> GetTypes()
	{
		return s_Types;
	}
}
