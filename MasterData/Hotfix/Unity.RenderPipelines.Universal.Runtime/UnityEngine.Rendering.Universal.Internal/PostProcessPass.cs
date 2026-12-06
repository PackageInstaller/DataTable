using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal.Internal;

public class PostProcessPass : ScriptableRenderPass
{
	private enum BLOOM_FORMAT
	{
		EXTENSION = 0,
		STANDARD = 5
	}

	private struct AnamorphicFlaresMipData
	{
		public int rtDown;

		public int rtUp;

		public int width;

		public int height;

		public int rtDownOriginal;

		public int rtUpOriginal;
	}

	private class MaterialLibrary
	{
		public readonly Material stopNaN;

		public readonly Material edgeDetect;

		public readonly Material crack;

		public readonly Material subpixelMorphologicalAntialiasing;

		public readonly Material gaussianDepthOfField;

		public readonly Material bokehDepthOfField;

		public readonly Material cameraMotionBlur;

		public readonly Material paniniProjection;

		public readonly Material bloom;

		public readonly Material uber;

		public readonly Material finalPass;

		public readonly Material taa;

		public readonly Material eyeAdaptation;

		public readonly Material anamorphicFlares;

		public readonly Material cameraGFMotionBlur;

		public readonly Material cameraRadialBlur;

		public readonly Material temporalAntiAliasing;

		public readonly Material scanLineEx;

		public readonly Material fogOfWar;

		public readonly Material sceneGaussianBlur;

		public readonly Material easu;

		public readonly Material lightShaft;

		public MaterialLibrary(PostProcessData data)
		{
			stopNaN = Load(data.shaders.stopNanPS);
			edgeDetect = Load(data.shaders.edgeDetectPS);
			crack = Load(data.shaders.crackPS);
			subpixelMorphologicalAntialiasing = Load(data.shaders.subpixelMorphologicalAntialiasingPS);
			gaussianDepthOfField = Load(data.shaders.gaussianDepthOfFieldPS);
			bokehDepthOfField = Load(data.shaders.bokehDepthOfFieldPS);
			cameraMotionBlur = Load(data.shaders.cameraMotionBlurPS);
			cameraGFMotionBlur = Load(data.shaders.cameraGFMotionBlurPS);
			cameraRadialBlur = Load(data.shaders.cameraRadialBlurPS);
			paniniProjection = Load(data.shaders.paniniProjectionPS);
			bloom = Load(data.shaders.bloomPS);
			uber = Load(data.shaders.uberPostPS);
			finalPass = Load(data.shaders.finalPostPassPS);
			eyeAdaptation = Load(data.shaders.eyeAdaptationPS);
			anamorphicFlares = Load(data.shaders.anamorphicFlaresPS);
			temporalAntiAliasing = Load(data.shaders.temporalAntiAliasingPS);
			scanLineEx = Load(data.shaders.scanLineExPS);
			fogOfWar = Load(data.shaders.fogOfWar);
			sceneGaussianBlur = Load(data.shaders.sceneGaussianBlur);
			easu = Load(data.shaders.easuPS);
			lightShaft = Load(data.shaders.lightShaftPS);
		}

		private Material Load(Shader shader)
		{
			if (shader == null)
			{
				Debug.LogErrorFormat("Missing shader. " + GetType().DeclaringType.Name + " render pass will not execute. Check for missing reference in the renderer resources.");
				return null;
			}
			if (!shader.isSupported)
			{
				return null;
			}
			return CoreUtils.CreateEngineMaterial(shader);
		}

		internal void Cleanup()
		{
			CoreUtils.Destroy(stopNaN);
			CoreUtils.Destroy(edgeDetect);
			CoreUtils.Destroy(crack);
			CoreUtils.Destroy(subpixelMorphologicalAntialiasing);
			CoreUtils.Destroy(gaussianDepthOfField);
			CoreUtils.Destroy(bokehDepthOfField);
			CoreUtils.Destroy(cameraMotionBlur);
			CoreUtils.Destroy(paniniProjection);
			CoreUtils.Destroy(bloom);
			CoreUtils.Destroy(uber);
			CoreUtils.Destroy(finalPass);
			CoreUtils.Destroy(scanLineEx);
			CoreUtils.Destroy(fogOfWar);
			CoreUtils.Destroy(sceneGaussianBlur);
			CoreUtils.Destroy(lightShaft);
		}
	}

	private static class ShaderConstants
	{
		public static readonly int _BlitTex = Shader.PropertyToID("_BlitTex");

		public static readonly int _TempDepth = Shader.PropertyToID("_TempDepth");

		public static readonly int _TempTarget = Shader.PropertyToID("_TempTarget");

		public static readonly int _TempTarget2 = Shader.PropertyToID("_TempTarget2");

		public static readonly int _UpscaledTexture = Shader.PropertyToID("_UpscaledTexture");

		public static readonly int _StencilRef = Shader.PropertyToID("_StencilRef");

		public static readonly int _StencilMask = Shader.PropertyToID("_StencilMask");

		public static readonly int _FullCoCTexture = Shader.PropertyToID("_FullCoCTexture");

		public static readonly int _HalfCoCTexture = Shader.PropertyToID("_HalfCoCTexture");

		public static readonly int _DofTexture = Shader.PropertyToID("_DofTexture");

		public static readonly int _CoCParams = Shader.PropertyToID("_CoCParams");

		public static readonly int _BokehKernel = Shader.PropertyToID("_BokehKernel");

		public static readonly int _PongTexture = Shader.PropertyToID("_PongTexture");

		public static readonly int _PingTexture = Shader.PropertyToID("_PingTexture");

		public static readonly int _Metrics = Shader.PropertyToID("_Metrics");

		public static readonly int _AreaTexture = Shader.PropertyToID("_AreaTexture");

		public static readonly int _SearchTexture = Shader.PropertyToID("_SearchTexture");

		public static readonly int _EdgeTexture = Shader.PropertyToID("_EdgeTexture");

		public static readonly int _BlendTexture = Shader.PropertyToID("_BlendTexture");

		public static readonly int _ColorTexture = Shader.PropertyToID("_ColorTexture");

		public static readonly int _CameraColorTexture = Shader.PropertyToID("_CameraColorTexture");

		public static readonly int _CameraColorTextureExt = Shader.PropertyToID("_CameraColorTextureExt");

		public static readonly int _CameraDepthTexture = Shader.PropertyToID("_CameraDepthTexture");

		public static readonly int _Params = Shader.PropertyToID("_Params");

		public static readonly int _ParamsMobile = Shader.PropertyToID("_ParamsMobile");

		public static readonly int _ParamsMobileTintA = Shader.PropertyToID("_ParamsMobileTintA");

		public static readonly int _ParamsMobileTintB = Shader.PropertyToID("_ParamsMobileTintB");

		public static readonly int _MainTexLowMip = Shader.PropertyToID("_MainTexLowMip");

		public static readonly int _Bloom_Params = Shader.PropertyToID("_Bloom_Params");

		public static readonly int _Bloom_RGBM = Shader.PropertyToID("_Bloom_RGBM");

		public static readonly int _Bloom_ColorParams = Shader.PropertyToID("_Bloom_ColorParams");

		public static readonly int _Bloom_Texture = Shader.PropertyToID("_Bloom_Texture");

		public static readonly int _Bloom_Texture_Setup = Shader.PropertyToID("_Bloom_Texture_Setup");

		public static readonly int _Use_Distortion = Shader.PropertyToID("_Use_Distortion");

		public static readonly int _Use_Chromatic_Aberration = Shader.PropertyToID("_Use_Chromatic_Aberration");

		public static readonly int _LensDirt_Texture = Shader.PropertyToID("_LensDirt_Texture");

		public static readonly int _LensDirt_Params = Shader.PropertyToID("_LensDirt_Params");

		public static readonly int _LensDirt_Intensity = Shader.PropertyToID("_LensDirt_Intensity");

		public static readonly int _Distortion_Params1 = Shader.PropertyToID("_Distortion_Params1");

		public static readonly int _Distortion_Params2 = Shader.PropertyToID("_Distortion_Params2");

		public static readonly int _Chroma_Params = Shader.PropertyToID("_Chroma_Params");

		public static readonly int _Vignette_Params1 = Shader.PropertyToID("_Vignette_Params1");

		public static readonly int _Vignette_Params2 = Shader.PropertyToID("_Vignette_Params2");

		public static readonly int _VignetteWhiteCapable = Shader.PropertyToID("_VignetteWhiteCapable");

		public static readonly int _Lut_Params = Shader.PropertyToID("_Lut_Params");

		public static readonly int _UserLut_Params = Shader.PropertyToID("_UserLut_Params");

		public static readonly int _InternalLut = Shader.PropertyToID("_InternalLut");

		public static readonly int _UserLut = Shader.PropertyToID("_UserLut");

		public static readonly int _Overlay_Texture = Shader.PropertyToID("_Overlay_Texture");

		public static readonly int _Crack_NormalMap = Shader.PropertyToID("_Crack_NormalMap");

		public static readonly int _Crack_Strength_Threshold_Cutoff = Shader.PropertyToID("_Crack_Strength_Threshold_Cutoff");

		public static readonly int _FullscreenProjMat = Shader.PropertyToID("_FullscreenProjMat");

		public static readonly int _Mask_Texture = Shader.PropertyToID("_Mask_Texture");

		public static readonly int _MaskTextureEnable = Shader.PropertyToID("_MaskTextureEnable");

		public static readonly int _AntiShimmer = Shader.PropertyToID("_AntiShimmer");

		public static readonly int _AdaptiveResolve = Shader.PropertyToID("_AdaptiveResolve");

		public static readonly int _ControlParams = Shader.PropertyToID("_ControlParams");

		public static readonly int _Accum = Shader.PropertyToID("_Accum");

		public static readonly int _FadingEdgeParams1 = Shader.PropertyToID("_FadingEdge_Params1");

		public static readonly int _FadingEdgeParams2 = Shader.PropertyToID("_FadingEdge_Params2");

		public static readonly int _FullScreenBgTex = Shader.PropertyToID("_FullScreenBgTex");

		public static readonly int _FullScreenParams = Shader.PropertyToID("_FullScreenParams");

		public static readonly int _SunData = Shader.PropertyToID("_SunData");

		public static readonly int _SunPos = Shader.PropertyToID("_SunPos");

		public static readonly int _SunTintColor = Shader.PropertyToID("_SunTint");

		public static readonly int _CoronaRays1 = Shader.PropertyToID("_SunCoronaRays1");

		public static readonly int _CoronaRays2 = Shader.PropertyToID("_SunCoronaRays2");

		public static readonly int _Ghosts1 = Shader.PropertyToID("_SunGhosts1");

		public static readonly int _Ghosts2 = Shader.PropertyToID("_SunGhosts2");

		public static readonly int _Ghosts3 = Shader.PropertyToID("_SunGhosts3");

		public static readonly int _Ghosts4 = Shader.PropertyToID("_SunGhosts4");

		public static readonly int _Ghosts5 = Shader.PropertyToID("_SunGhosts5");

		public static readonly int _Ghosts6 = Shader.PropertyToID("_SunGhosts6");

		public static readonly int _Ghosts7 = Shader.PropertyToID("_SunGhosts7");

		public static readonly int _GhostsTint1 = Shader.PropertyToID("_SunGhostsTint1");

		public static readonly int _GhostsTint2 = Shader.PropertyToID("_SunGhostsTint2");

		public static readonly int _GhostsTint3 = Shader.PropertyToID("_SunGhostsTint3");

		public static readonly int _GhostsTint4 = Shader.PropertyToID("_SunGhostsTint4");

		public static readonly int _GhostsTint5 = Shader.PropertyToID("_SunGhostsTint5");

		public static readonly int _GhostsTint6 = Shader.PropertyToID("_SunGhostsTint6");

		public static readonly int _GhostsTint7 = Shader.PropertyToID("_SunGhostsTint7");

		public static readonly int _Halo = Shader.PropertyToID("_SunHalo");

		public static readonly int _FlareTex = Shader.PropertyToID("_FlareTex");

		public static readonly int _OcclusionDepth = Shader.PropertyToID("_SunOcclusionDepth");

		public static readonly int _SharpenParam0 = Shader.PropertyToID("_SharpenParam0");

		public static readonly int _SharpenParam1 = Shader.PropertyToID("_SharpenParam1");

		public static readonly int _Purkinje = Shader.PropertyToID("_Purkinje");

		public static int[] _EyeAdaptationRT;

		public static readonly int _EAMainTex = Shader.PropertyToID("_EAMainTex");

		public static readonly int _EALumSrc = Shader.PropertyToID("_EALumSrc");

		public static readonly int _EAHist = Shader.PropertyToID("_EAHist");

		public static readonly int _EAParams = Shader.PropertyToID("_EyeAdaptation");

		public static readonly int _AFMainTex = Shader.PropertyToID("_MainTex");

		public static readonly int _AFCombineTex = Shader.PropertyToID("_CombineTex");

		public static int _TempBlurOneDirRT = Shader.PropertyToID("_TempBlurOneDir0");

		public static readonly int _TempBlurOneDirRTOriginal = Shader.PropertyToID("_TempBlurOneDir0");

		public static readonly int _AFTex = Shader.PropertyToID("_AFTex");

		public static readonly int _AFEnable = Shader.PropertyToID("_AfEnable");

		public static readonly int _AFData = Shader.PropertyToID("_AFData");

		public static readonly int _AFDepthThreshold = Shader.PropertyToID("_AFDepthThreshold");

		public static readonly int _AFNearThreshold = Shader.PropertyToID("_AFNearThreshold");

		public static readonly int _AFTintColor = Shader.PropertyToID("_AFTint");

		public static readonly int _WorldToScanLineExObjectMatrix = Shader.PropertyToID("_WorldToScanLineExObjectMatrix");

		public static readonly int _ScanLineColor = Shader.PropertyToID("_ScanLineColor");

		public static readonly int _ScanRange = Shader.PropertyToID("_ScanRange");

		public static readonly int _MaxScanRange = Shader.PropertyToID("_MaxScanRange");

		public static readonly int _ScanFadeExponent = Shader.PropertyToID("_ScanFadeExponent");

		public static readonly int _GroundLineSoftness = Shader.PropertyToID("_GroundLineSoftness");

		public static readonly int _GroundLineTiling = Shader.PropertyToID("_GroundLineTiling");

		public static readonly int _GroundLineFineness = Shader.PropertyToID("_GroundLineFineness");

		public static readonly int _GroundLineColor = Shader.PropertyToID("_GroundLineColor");

		public static readonly int _GroundLineOffset = Shader.PropertyToID("_GroundLineOffset");

		public static readonly int _ChromaticIntensity = Shader.PropertyToID("_ChromaticIntensity");

		public static readonly int _RadialScanLineWidth = Shader.PropertyToID("_RadialScanLineWidth");

		public static readonly int _CloudTexture = Shader.PropertyToID("_CloudTex");

		public static readonly int _CloudSpeedAndTilling = Shader.PropertyToID("_CloudSpeedAndTilling");

		public static readonly int _CloudPower = Shader.PropertyToID("_CloudPower");

		public static readonly int _CloudColor = Shader.PropertyToID("_CloudColor");

		public static readonly int _CloudNoise = Shader.PropertyToID("_CloudNoise");

		public static readonly int _SceneCamInvViewProjMatrix = Shader.PropertyToID("_SceneCamInvViewProjMatrix");

		public static readonly int _EnableCloudMask = Shader.PropertyToID("_EnableCloudMask");

		public static readonly int _CloudMaskTexture = Shader.PropertyToID("_CloudMaskTex");

		public static readonly int _CloudMaskTillingOffset = Shader.PropertyToID("_CloudMaskTillingOffset");

		public static readonly int _SceneGaussianMaxRadius = Shader.PropertyToID("_MaxRadius");

		public static readonly int _KawaseBlur_OriginalTex = Shader.PropertyToID("_KawaseBlur_OriginalTex");

		public static readonly int _KawaseBlur_TargetSize = Shader.PropertyToID("_KawaseBlur_TargetSize");

		public static readonly int _KawaseBlur_Offset = Shader.PropertyToID("_KawaseBlur_Offset");

		public static readonly int _KawaseBlur_ColorThreshold = Shader.PropertyToID("_KawaseBlur_ColorThreshold");

		public static int[] _BloomMipUp;

		public static int[] _BloomMipDown;

		public static readonly int _Invers_Y = Shader.PropertyToID("_Invers_Y");

		public static readonly int _TAATextureSize = Shader.PropertyToID("_TextureSize");

		public static readonly int _TAASharpen = Shader.PropertyToID("_Sharpen");

		public static readonly int _TAAHistoryBuffer = Shader.PropertyToID("_HistoryBuffer");

		public static readonly int _TAAHistoryLuminance = Shader.PropertyToID("_HistoryLuminance");

		public static readonly int _TAALuminanceTexture = Shader.PropertyToID("_LuminanceTexture");

		public static readonly int _FOWFogColor = Shader.PropertyToID("_FOWFogColor");

		public static readonly int _FOWMapParams = Shader.PropertyToID("_FOWMapParams");

		public static readonly int _FOWEnabled = Shader.PropertyToID("_FOWEnabled");

		public static readonly int _VisionFogCameraEnabled = Shader.PropertyToID("_VisionFogCameraEnabled");

		public static readonly int _DarKovFOWFogColor = Shader.PropertyToID("_DarKovFOWFogColor");

		public static readonly int _DarKovWorldMin = Shader.PropertyToID("_WorldMin");

		public static readonly int _DarKovWorldSize = Shader.PropertyToID("_WorldSize");

		public static readonly int _RollbackIntensity = Shader.PropertyToID("_RollbackIntensity");

		public static readonly int _RollbackTexture = Shader.PropertyToID("_RollbackTexture");

		public static readonly int _RollbackTexture_ST = Shader.PropertyToID("_RollbackTexture_ST");

		public static readonly int _RollbackPanner = Shader.PropertyToID("_RollbackPanner");

		public static readonly int _BarrelDistortion_Intensity = Shader.PropertyToID("_BarrelDistortion_Intensity");

		public static readonly int _BarrelDistortion_Params = Shader.PropertyToID("_BarrelDistortion_Params");

		public static readonly int _SplitScreenIntensity = Shader.PropertyToID("_SplitScreenIntensity");

		public static readonly int _SplitScreenLeft = Shader.PropertyToID("_SplitScreenLeft");

		public static readonly int _SplitScreenRight = Shader.PropertyToID("_SplitScreenRight");

		public static readonly int _SplitScreenLine = Shader.PropertyToID("_SplitScreenLine");

		public static readonly int _SplitScreenEdge = Shader.PropertyToID("_SplitScreenEdge");

		public static readonly int _SplitScreenEdgeColor = Shader.PropertyToID("_SplitScreenEdgeColor");

		public static readonly int _Desaturate_Params = Shader.PropertyToID("_Desaturate_Params");

		public static readonly int _DesaturateColor1 = Shader.PropertyToID("_DesaturateColor1");

		public static readonly int _DesaturateColor2 = Shader.PropertyToID("_DesaturateColor2");

		public static readonly int _ComicRadialLineParams1 = Shader.PropertyToID("_ComicRadialLineParams1");

		public static readonly int _ComicRadialLineParams2 = Shader.PropertyToID("_ComicRadialLineParams2");

		public static readonly int _CRTEffectParams = Shader.PropertyToID("_CRTEffectParams");

		public static readonly int _FsrEasuUberPost = Shader.PropertyToID("_FsrEasu");

		public static readonly int _FsrEasuSourceTex = Shader.PropertyToID("_SourceTex");

		public static readonly int _FsrEasuSourceSize = Shader.PropertyToID("_SourceSize");

		public static readonly int _FsrEasuConstants0 = Shader.PropertyToID("_FsrEasuConstants0");

		public static readonly int _FsrEasuConstants1 = Shader.PropertyToID("_FsrEasuConstants1");

		public static readonly int _FsrEasuConstants2 = Shader.PropertyToID("_FsrEasuConstants2");

		public static readonly int _FsrEasuConstants3 = Shader.PropertyToID("_FsrEasuConstants3");

		public static readonly int _FsrRcasConstants = Shader.PropertyToID("_FsrRcasConstants");

		public static int[] _LightShafts;

		public static readonly int _LightShaftParams1 = Shader.PropertyToID("_LightShaftParams1");

		public static readonly int _LightShaftParams2 = Shader.PropertyToID("_LightShaftParams2");

		public static readonly int _LightShaftParams3 = Shader.PropertyToID("_LightShaftParams3");

		public static readonly int _LightShaftParams4 = Shader.PropertyToID("_LightShaftParams4");

		public static readonly int _LightShaft_Texture = Shader.PropertyToID("_LightShaft_Texture");

		public static readonly int _AlphaOutput = Shader.PropertyToID("_AlphaOutput");
	}

	private RenderTextureDescriptor m_Descriptor;

	private RenderTargetHandle m_ColorSource;

	private RenderTargetHandle m_ColorDestination;

	private RenderTargetHandle m_DepthSource;

	private RenderTargetHandle m_DepthDestination;

	private RenderTargetHandle m_ColorSourceExt;

	private RenderTargetHandle m_InternalLut;

	private RenderTargetHandle m_Mask;

	private const string k_RenderPostProcessingTag = "Render PostProcessing Effects Pass";

	private const string k_RenderFinalPostProcessingTag = "Render Final PostProcessing Pass";

	private MaterialLibrary m_Materials;

	private PostProcessData m_Data;

	private EdgeDetect m_EdgeDetect;

	private DepthOfField m_DepthOfField;

	private MotionBlur m_MotionBlur;

	private GFMotionBlur m_GFMotionBlur;

	private RadialBlur m_RadialBlur;

	private SceneGaussianBlur m_SceneGaussianBlur;

	private PaniniProjection m_PaniniProjection;

	private Bloom m_Bloom;

	private BloomExt m_BloomExt;

	private BLOOM_FORMAT m_bloomFormat;

	private LensDistortion m_LensDistortion;

	private ChromaticAberration m_ChromaticAberration;

	private Vignette m_Vignette;

	private ColorLookup m_ColorLookup;

	private ColorAdjustments m_ColorAdjustments;

	private Tonemapping m_Tonemapping;

	private FilmGrain m_FilmGrain;

	private Crack m_Crack;

	private FadingEdge m_FadingEdge;

	private FullScreenBG m_FullScreenBG;

	private SunFlares m_SunFlares;

	private AnamorphicFlares m_AnamorphicFlares;

	private Sharpen m_Sharpen;

	private PurkinjeShift m_PurkinjeShift;

	private EyeAdaptation m_EyeAdaptation;

	private TemporalAntiAliasing m_TemporalAntiAliasing;

	private ScanLineEx m_ScanLineEx;

	private FogOfWar m_FogOfWar;

	private DarKovFogOfWar m_DarKovFogOfWar;

	private CloudShadow m_CloudShadow;

	private FidelityFXSuperResolution m_FSR;

	private RenderGachaTransparentAfterDOF m_RenderGachaTransparent;

	private LightShaft m_LightShaft;

	private RollbackEffect m_RollbackEffect;

	private BarrelDistortion m_BarrelDistortion;

	private SplitScreen m_SplitScreen;

	private ComicRadialLine m_ComicLine;

	private CRTScanline m_CRTScanline;

	private const int k_MaxLightShaftPyramidSize = 2;

	private AnamorphicFlaresMipData[] rtAF;

	private const int k_AFPyramidSize = 5;

	private const int k_EAPyramidSize = 9;

	private const int k_MaxPyramidSize = 16;

	private readonly GraphicsFormat m_DefaultHDRFormat;

	private bool m_UseRGBM;

	private readonly GraphicsFormat m_GaussianCoCFormat;

	private Matrix4x4 m_PrevViewProjM = Matrix4x4.identity;

	private bool m_ResetHistory;

	private int m_DitheringTextureIndex;

	private RenderTargetIdentifier[] m_MRT2;

	private Vector4[] m_BokehKernel;

	private int m_BokehHash;

	private bool m_IsStereo;

	private int m_AccumIndex;

	private bool m_IsFinalPass;

	private bool m_HasFinalPass;

	private bool m_EnableSRGBConversionIfNeeded;

	private bool hasTAA;

	private Material m_BlitMaterial;

	private Material m_CameraAttachmentBlitMaterial;

	private RenderStateBlock m_GachaMainSceneRenderStateBlock;

	private RenderStateBlock m_GachaCCTVSceneRenderStateBlock;

	private List<ShaderTagId> m_GachaShaderTagIdList;

	private const string _PostProcessResultRTName = "_PostProcessResultTexture";

	private bool m_EnableMultiSubpass;

	private bool m_IsLastCameraInStack = true;

	private RenderTexture rtEAacum;

	private RenderTexture rtEAHist;

	private float sunFlareCurrentIntensity;

	private Vector4 sunLastScrPos;

	private float sunFlareTime;

	private float sunLastRot;

	private Vector3 camPrevForward;

	private Vector3 camPrevPos;

	private float currSens;

	private RenderTexture[] m_HistoryBuffers = new RenderTexture[4];

	private static readonly Vector2 k_DefaultLeftCenter = new Vector2(0.25f, 0.5f);

	private static readonly Vector2 k_DefaultRightCenter = new Vector2(0.75f, 0.5f);

	public static bool IsCaptureRequested { get; set; } = false;

	public static RenderTexture _PostProcessResultRT { get; private set; } = null;

	public PostProcessPass(RenderPassEvent evt, PostProcessData data, Material blitMaterial = null, Material cameraAttachmentBlitMaterial = null)
	{
		renderPassEvent = evt;
		m_Data = data;
		m_Materials = new MaterialLibrary(data);
		m_BlitMaterial = blitMaterial;
		m_CameraAttachmentBlitMaterial = cameraAttachmentBlitMaterial;
		if (SystemInfo.IsFormatSupported(GraphicsFormat.B10G11R11_UFloatPack32, FormatUsage.Blend))
		{
			m_DefaultHDRFormat = GraphicsFormat.B10G11R11_UFloatPack32;
			m_UseRGBM = false;
		}
		else
		{
			m_DefaultHDRFormat = ((QualitySettings.activeColorSpace == ColorSpace.Linear) ? GraphicsFormat.R8G8B8A8_SRGB : GraphicsFormat.R8G8B8A8_UNorm);
			m_UseRGBM = true;
		}
		if (SystemInfo.IsFormatSupported(GraphicsFormat.R16_UNorm, FormatUsage.Blend))
		{
			m_GaussianCoCFormat = GraphicsFormat.R16_UNorm;
		}
		else if (SystemInfo.IsFormatSupported(GraphicsFormat.R16_SFloat, FormatUsage.Blend))
		{
			m_GaussianCoCFormat = GraphicsFormat.R16_SFloat;
		}
		else
		{
			m_GaussianCoCFormat = GraphicsFormat.R8_UNorm;
		}
		ShaderConstants._BloomMipUp = new int[16];
		ShaderConstants._BloomMipDown = new int[16];
		for (int i = 0; i < 16; i++)
		{
			ShaderConstants._BloomMipUp[i] = Shader.PropertyToID("_BloomMipUp" + i);
			ShaderConstants._BloomMipDown[i] = Shader.PropertyToID("_BloomMipDown" + i);
		}
		ShaderConstants._EyeAdaptationRT = new int[9];
		for (int j = 0; j < 9; j++)
		{
			ShaderConstants._EyeAdaptationRT[j] = Shader.PropertyToID("__EAMip" + j);
		}
		if (rtAF == null || rtAF.Length != 6)
		{
			rtAF = new AnamorphicFlaresMipData[6];
		}
		for (int k = 0; k < rtAF.Length; k++)
		{
			rtAF[k].rtDown = (rtAF[k].rtDownOriginal = Shader.PropertyToID("_AFDownMip" + k));
			rtAF[k].rtUp = (rtAF[k].rtUpOriginal = Shader.PropertyToID("_AFUpMip" + k));
		}
		m_MRT2 = new RenderTargetIdentifier[2];
		m_ResetHistory = true;
		m_GachaShaderTagIdList = new List<ShaderTagId>();
		m_GachaShaderTagIdList.Add(new ShaderTagId("UniversalForward"));
		m_GachaShaderTagIdList.Add(new ShaderTagId("LightweightForward"));
		m_GachaShaderTagIdList.Add(new ShaderTagId("SRPDefaultUnlit"));
		ShaderConstants._LightShafts = new int[2];
		for (int l = 0; l < 2; l++)
		{
			ShaderConstants._LightShafts[l] = Shader.PropertyToID("_LightShafts" + l);
		}
	}

	public void Cleanup()
	{
		m_Materials.Cleanup();
		if (m_HistoryBuffers[0] != null)
		{
			m_HistoryBuffers[0].Release();
			m_HistoryBuffers[0] = null;
		}
		if (m_HistoryBuffers[1] != null)
		{
			m_HistoryBuffers[1].Release();
			m_HistoryBuffers[1] = null;
		}
		if (m_HistoryBuffers[2] != null)
		{
			m_HistoryBuffers[2].Release();
			m_HistoryBuffers[2] = null;
		}
		if (m_HistoryBuffers[3] != null)
		{
			m_HistoryBuffers[3].Release();
			m_HistoryBuffers[3] = null;
		}
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		if (!IsCaptureRequested && _PostProcessResultRT != null)
		{
			_PostProcessResultRT.Release();
			_PostProcessResultRT = null;
		}
	}

	public void Setup(in RenderTextureDescriptor baseDescriptor, in RenderTargetHandle colorSource, in RenderTargetHandle colorDestination, in RenderTargetHandle depthSource, in RenderTargetHandle depthDestination, in RenderTargetHandle colorSourceExt, in RenderTargetHandle internalLut, in RenderTargetHandle mask, bool hasFinalPass, bool enableSRGBConversion)
	{
		m_Descriptor = baseDescriptor;
		m_ColorSource = colorSource;
		m_ColorDestination = colorDestination;
		m_DepthSource = depthSource;
		m_DepthDestination = depthDestination;
		m_ColorSourceExt = colorSourceExt;
		m_InternalLut = internalLut;
		m_Mask = mask;
		m_IsFinalPass = false;
		m_HasFinalPass = hasFinalPass;
		m_EnableSRGBConversionIfNeeded = enableSRGBConversion;
	}

	public void SetEnableMultiSubpass(bool EnableMultiSubpass)
	{
		m_EnableMultiSubpass = EnableMultiSubpass;
	}

	public void SetIsLastCameraInStack(bool isLastCameraInStack)
	{
		m_IsLastCameraInStack = isLastCameraInStack;
	}

	public void SetupFinalPass(in RenderTextureDescriptor baseDescriptor, in RenderTargetHandle colorSource, in RenderTargetHandle colorDestination, in RenderTargetHandle depthSource, in RenderTargetHandle depthDestination)
	{
		m_Descriptor = baseDescriptor;
		m_ColorSource = colorSource;
		m_ColorDestination = colorDestination;
		m_DepthSource = depthSource;
		m_DepthDestination = depthDestination;
		m_IsFinalPass = true;
		m_HasFinalPass = false;
		m_EnableSRGBConversionIfNeeded = true;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		if (!(m_ColorDestination == RenderTargetHandle.CameraTarget) && !(m_ColorDestination == RenderTargetHandle.VirtualColorCameraTarget))
		{
			RenderTextureDescriptor desc = cameraTextureDescriptor;
			desc.msaaSamples = 1;
			desc.depthBufferBits = 0;
			cmd.GetTemporaryRT(m_ColorDestination.id, desc, FilterMode.Bilinear);
		}
	}

	public void ResetHistory()
	{
		m_ResetHistory = true;
	}

	public bool CanRunOnTile()
	{
		return false;
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		VolumeStack stack = VolumeManager.instance.stack;
		m_EdgeDetect = stack.GetComponent<EdgeDetect>();
		m_DepthOfField = stack.GetComponent<DepthOfField>();
		m_MotionBlur = stack.GetComponent<MotionBlur>();
		m_GFMotionBlur = stack.GetComponent<GFMotionBlur>();
		m_RadialBlur = stack.GetComponent<RadialBlur>();
		m_SceneGaussianBlur = stack.GetComponent<SceneGaussianBlur>();
		m_PaniniProjection = stack.GetComponent<PaniniProjection>();
		m_Bloom = stack.GetComponent<Bloom>();
		m_BloomExt = stack.GetComponent<BloomExt>();
		m_LensDistortion = stack.GetComponent<LensDistortion>();
		m_ChromaticAberration = stack.GetComponent<ChromaticAberration>();
		m_Vignette = stack.GetComponent<Vignette>();
		m_ColorLookup = stack.GetComponent<ColorLookup>();
		m_ColorAdjustments = stack.GetComponent<ColorAdjustments>();
		m_Tonemapping = stack.GetComponent<Tonemapping>();
		m_FilmGrain = stack.GetComponent<FilmGrain>();
		m_Crack = stack.GetComponent<Crack>();
		m_FadingEdge = stack.GetComponent<FadingEdge>();
		m_FullScreenBG = stack.GetComponent<FullScreenBG>();
		m_ComicLine = stack.GetComponent<ComicRadialLine>();
		m_CRTScanline = stack.GetComponent<CRTScanline>();
		m_SunFlares = stack.GetComponent<SunFlares>();
		m_AnamorphicFlares = stack.GetComponent<AnamorphicFlares>();
		m_Sharpen = stack.GetComponent<Sharpen>();
		m_PurkinjeShift = stack.GetComponent<PurkinjeShift>();
		m_EyeAdaptation = stack.GetComponent<EyeAdaptation>();
		m_TemporalAntiAliasing = stack.GetComponent<TemporalAntiAliasing>();
		m_ScanLineEx = stack.GetComponent<ScanLineEx>();
		m_CloudShadow = stack.GetComponent<CloudShadow>();
		m_FSR = stack.GetComponent<FidelityFXSuperResolution>();
		m_RenderGachaTransparent = stack.GetComponent<RenderGachaTransparentAfterDOF>();
		m_LightShaft = stack.GetComponent<LightShaft>();
		m_FogOfWar = stack.GetComponent<FogOfWar>();
		m_DarKovFogOfWar = stack.GetComponent<DarKovFogOfWar>();
		m_RollbackEffect = stack.GetComponent<RollbackEffect>();
		m_BarrelDistortion = stack.GetComponent<BarrelDistortion>();
		m_SplitScreen = stack.GetComponent<SplitScreen>();
		if (m_IsFinalPass)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get("Render Final PostProcessing Pass");
			RenderFinalPass(commandBuffer, ref renderingData);
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}
		else if (!CanRunOnTile())
		{
			CommandBuffer commandBuffer2 = CommandBufferPool.Get("Render PostProcessing Effects Pass");
			Render(context, commandBuffer2, ref renderingData);
			context.ExecuteCommandBuffer(commandBuffer2);
			CommandBufferPool.Release(commandBuffer2);
		}
		m_ResetHistory = false;
	}

	private RenderTextureDescriptor GetStereoCompatibleDescriptor()
	{
		return GetStereoCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_Descriptor.graphicsFormat);
	}

	private RenderTextureDescriptor GetStereoCompatibleDescriptor(int width, int height, GraphicsFormat format, int depthBufferBits = 0)
	{
		RenderTextureDescriptor descriptor = m_Descriptor;
		descriptor.depthBufferBits = depthBufferBits;
		descriptor.msaaSamples = 1;
		descriptor.width = width;
		descriptor.height = height;
		descriptor.graphicsFormat = format;
		return descriptor;
	}

	private bool RequireSRGBConversionBlitToBackBuffer(CameraData cameraData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (checked(/*Error near IL_0002: Stack underflow*/ - 3) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void Render(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData)
	{
		ref CameraData cameraData = ref renderingData.cameraData;
		m_IsStereo = renderingData.cameraData.isStereoEnabled;
		bool tempTargetUsed = false;
		bool tempTarget2Used = false;
		int source = m_ColorSource.id;
		int destination = -1;
		bool flag = false;
		if (VolumeManager.instance.stack.GetComponent<GenerateMask>().IsActive())
		{
			flag = true;
		}
		cmd.SetGlobalTexture(ShaderConstants._CameraColorTexture, m_ColorSource.Identifier());
		if (renderer.MultiRenderTarget && m_ColorSourceExt != RenderTargetHandle.CameraTarget)
		{
			cmd.SetGlobalTexture(ShaderConstants._CameraColorTextureExt, cameraData.isSceneViewCamera ? ((RenderTargetIdentifier)Texture2D.whiteTexture) : m_ColorSourceExt.Identifier());
		}
		if (m_DepthSource != RenderTargetHandle.CameraTarget)
		{
			cmd.SetGlobalTexture(ShaderConstants._CameraDepthTexture, m_DepthSource.Identifier());
		}
		cmd.SetGlobalMatrix(ShaderConstants._FullscreenProjMat, GL.GetGPUProjectionMatrix(Matrix4x4.identity, renderIntoTexture: true));
		SetupLightShaft(cameraData.camera, cmd, GetSource());
		if (cameraData.isStopNaNEnabled && m_Materials.stopNaN != null)
		{
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.StopNaNs)))
			{
				cmd.Blit(GetSource(), BlitDstDiscardContent(cmd, GetDestination()), m_Materials.stopNaN);
				Swap();
			}
		}
		if (m_EdgeDetect.IsActive() && !cameraData.isSceneViewCamera)
		{
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.EdgeDetect)))
			{
				DoEdgeDetect(cameraData.camera, cmd, GetSource(), GetDestination(), cameraData.pixelRect);
				Swap();
			}
		}
		hasTAA = m_TemporalAntiAliasing.IsActive() && renderingData.cameraData.camera.cameraType == CameraType.Game && renderingData.cameraData.renderType == CameraRenderType.Base;
		if (hasTAA)
		{
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.TemporalAntiAliasing)))
			{
				SetupTemporalAntiAliasing(cmd, GetSource(), GetDestination());
				Swap();
			}
		}
		if (cameraData.antialiasing == AntialiasingMode.SubpixelMorphologicalAntiAliasing && SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2)
		{
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.SMAA)))
			{
				DoSubpixelMorphologicalAntialiasing(ref cameraData, cmd, GetSource(), GetDestination());
				Swap();
			}
		}
		if (m_DepthOfField.IsActive() && m_DepthOfField.renderAfterTransparent.value && !cameraData.isSceneViewCamera)
		{
			URPProfileId marker = ((m_DepthOfField.mode.value == DepthOfFieldMode.Gaussian) ? URPProfileId.GaussianDepthOfField : URPProfileId.BokehDepthOfField);
			using (new ProfilingScope(cmd, ProfilingSampler.Get(marker)))
			{
				DoDepthOfField(cameraData.camera, cmd, GetSource(), GetDestination(), cameraData.pixelRect);
				Swap();
			}
		}
		if (m_RenderGachaTransparent.IsActive() && !cameraData.isSceneViewCamera)
		{
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.RenderGachaTransparentAfterDOF)))
			{
				RenderGachaTransparentAfterDOF(ref renderingData, context, cmd, GetSource(), m_DepthSource.Identifier());
			}
		}
		if (m_MotionBlur.IsActive() && !cameraData.isSceneViewCamera && !m_GFMotionBlur.IsActive())
		{
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.MotionBlur)))
			{
				DoMotionBlur(cameraData.camera, cmd, GetSource(), GetDestination());
				Swap();
			}
		}
		if (m_GFMotionBlur.IsActive() && !cameraData.isSceneViewCamera)
		{
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.GFMotionBlur)))
			{
				DoGFMotionBlur(cameraData.camera, cmd, GetSource(), GetDestination());
				Swap();
			}
		}
		if (m_RadialBlur.IsActive() && !cameraData.isSceneViewCamera)
		{
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.RadialBlur)))
			{
				DoRadialBlur(cameraData.camera, cmd, GetSource(), GetDestination(), cameraData.pixelRect);
				Swap();
			}
		}
		if (m_SceneGaussianBlur.IsActive() && !cameraData.isSceneViewCamera)
		{
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.GaussianBlur)))
			{
				DoSceneKawaseBlurConsole(cmd, cameraData, GetSource(), GetDestination());
				Swap();
			}
		}
		if (m_PaniniProjection.IsActive() && !cameraData.isSceneViewCamera)
		{
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.PaniniProjection)))
			{
				DoPaniniProjection(cameraData.camera, cmd, GetSource(), GetDestination());
				Swap();
			}
		}
		using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.UberPostProcess)))
		{
			m_Materials.uber.shaderKeywords = null;
			if (m_RollbackEffect.IsActive() || m_ChromaticAberration.IsActive() || m_CloudShadow.IsActive() || m_SunFlares.IsActive() || m_ComicLine.IsActive() || m_Sharpen.IsActive() || m_AnamorphicFlares.IsActive() || m_FadingEdge.IsActive() || m_PurkinjeShift.IsActive() || m_EyeAdaptation.IsActive() || m_CRTScanline.IsActive())
			{
				m_Materials.uber.EnableKeyword(ShaderKeywordStrings.RARELY_USE_VARIENT);
			}
			if (m_EyeAdaptation.IsActive() && m_Materials.eyeAdaptation != null)
			{
				using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.EyeAdaptation)))
				{
					DoEyeAdaptation(cmd, GetSource());
				}
			}
			if (m_AnamorphicFlares.IsActive() && m_Materials.anamorphicFlares != null)
			{
				using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.AnamorphicFlares)))
				{
					DoAnamorphicFlares(cmd, GetSource());
				}
			}
			if (m_ScanLineEx.IsActive() && !cameraData.isSceneViewCamera)
			{
				using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.ScanLineEx)))
				{
					SetupScanLineEx(cmd, GetSource(), GetDestination());
					Swap();
				}
			}
			if (m_FogOfWar.IsActive() && !cameraData.isSceneViewCamera && !hasTAA)
			{
				using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.FogOfWar)))
				{
					SetupFogOfWar(cmd, m_Materials.uber);
				}
			}
			else
			{
				m_Materials.uber.SetFloat(ShaderConstants._FOWEnabled, 0f);
			}
			m_Materials.uber.SetFloat(ShaderConstants._VisionFogCameraEnabled, cameraData.isSceneViewCamera ? 0f : 1f);
			if (m_Bloom.IsActive())
			{
				m_bloomFormat = BLOOM_FORMAT.STANDARD;
				using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.Bloom)))
				{
					SetupBloom(cmd, flag ? m_Mask.id : GetSource(), m_Materials.uber);
				}
			}
			else if (m_BloomExt.IsActive())
			{
				m_bloomFormat = BLOOM_FORMAT.EXTENSION;
				using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.BloomExt)))
				{
					SetupBloomExt(cmd, flag ? m_Mask.id : GetSource(), m_Materials.uber);
				}
			}
			SetupMask(cmd, m_Materials.uber, flag);
			SetupLensDistortion(m_Materials.uber, cameraData.isSceneViewCamera);
			SetupChromaticAberration(m_Materials.uber);
			SetupVignette(m_Materials.uber);
			SetupColorGrading(cmd, ref renderingData, m_Materials.uber);
			SetupFadingEdge(m_Materials.uber, cameraData.isSceneViewCamera);
			if (!cameraData.isSceneViewCamera)
			{
				SetupFullScreenBG(cmd, ref renderingData, m_Materials.uber);
			}
			SetupGrain(in cameraData, m_Materials.uber);
			SetupDithering(in cameraData, m_Materials.uber);
			SetupSunFlares(in cameraData, m_Materials.uber);
			SetupSharpen(in cameraData, m_Materials.uber);
			SetupPurkinje(m_Materials.uber);
			SetupRollback(m_Materials.uber);
			SetupComicRadialLine(m_Materials.uber);
			SetupCRTScanline(m_Materials.uber);
			SetupCloudShadow(cmd, ref renderingData, m_Materials.uber);
			if (renderer.MultiRenderSubpass)
			{
				if (cameraData.isSceneViewCamera && SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan)
				{
					m_Materials.uber.SetFloat(ShaderConstants._Invers_Y, 0f);
				}
				else
				{
					m_Materials.uber.SetFloat(ShaderConstants._Invers_Y, (!m_HasFinalPass && m_IsLastCameraInStack) ? 1 : 0);
				}
			}
			if (RequireSRGBConversionBlitToBackBuffer(cameraData) && m_EnableSRGBConversionIfNeeded)
			{
				m_Materials.uber.EnableKeyword(ShaderKeywordStrings.LinearToSRGBConversion);
			}
			cmd.SetGlobalTexture(ShaderConstants._CameraColorTexture, GetSource());
			RenderTargetIdentifier renderTargetIdentifier = ((cameraData.targetTexture != null) ? new RenderTargetIdentifier(cameraData.targetTexture) : ((RenderTargetIdentifier)BuiltinRenderTextureType.CameraTarget));
			renderTargetIdentifier = ((m_ColorDestination == RenderTargetHandle.CameraTarget) ? renderTargetIdentifier : m_ColorDestination.Identifier());
			RenderTargetIdentifier depth = ((m_DepthDestination == RenderTargetHandle.CameraTarget) ? renderTargetIdentifier : m_DepthDestination.Identifier());
			bool flag2 = IsCaptureRequested && !m_HasFinalPass;
			RenderTargetIdentifier renderTargetIdentifier2 = renderTargetIdentifier;
			if (flag2)
			{
				if (_PostProcessResultRT == null || _PostProcessResultRT.width != m_Descriptor.width || _PostProcessResultRT.height != m_Descriptor.height)
				{
					if (_PostProcessResultRT != null)
					{
						_PostProcessResultRT.Release();
					}
					_PostProcessResultRT = new RenderTexture(m_Descriptor.width, m_Descriptor.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.sRGB);
					_PostProcessResultRT.name = "_PostProcessResultTexture";
					_PostProcessResultRT.Create();
				}
				renderTargetIdentifier2 = new RenderTargetIdentifier(_PostProcessResultRT);
				m_Materials.uber.SetFloat(ShaderConstants._AlphaOutput, 0f);
			}
			else
			{
				m_Materials.uber.SetFloat(ShaderConstants._AlphaOutput, 1f);
			}
			if (m_ColorDestination == RenderTargetHandle.VirtualColorCameraTarget)
			{
				m_Materials.uber.EnableKeyword(ShaderKeywordStrings.ForGammaUILinearToSRGBConversion);
			}
			else
			{
				m_Materials.uber.DisableKeyword(ShaderKeywordStrings.ForGammaUILinearToSRGBConversion);
			}
			if ((m_ColorDestination == RenderTargetHandle.CameraTarget || m_ColorDestination == RenderTargetHandle.VirtualColorCameraTarget) && !cameraData.isDefaultViewport && !flag2)
			{
				cmd.SetRenderTarget(renderTargetIdentifier2, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, depth, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
			}
			else if (flag2)
			{
				cmd.SetRenderTarget(renderTargetIdentifier2, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			}
			else
			{
				cmd.SetRenderTarget(renderTargetIdentifier2, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, depth, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
			}
			if (m_ColorDestination == RenderTargetHandle.CameraTarget || m_ColorDestination == RenderTargetHandle.VirtualColorCameraTarget)
			{
				cmd.ClearRenderTarget(clearDepth: true, clearColor: false, Color.black);
			}
			bool num = renderingData.lastCamera || m_ColorDestination == RenderTargetHandle.CameraTarget || m_HasFinalPass || m_ColorDestination == RenderTargetHandle.VirtualColorCameraTarget;
			cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
			if (m_FSR.IsActive() && m_FSR.mode != FSRQualityMode.Low && cameraData.antialiasing != AntialiasingMode.FastApproximateAntialiasing)
			{
				m_Materials.uber.SetFloat(ShaderConstants._FsrEasuUberPost, 1f);
			}
			else
			{
				m_Materials.uber.SetFloat(ShaderConstants._FsrEasuUberPost, 0f);
			}
			if (!cameraData.requiresDepthTextureForSucceedingOperation)
			{
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_Materials.uber, 0, 0);
			}
			else
			{
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_Materials.uber, 0, 1);
			}
			if (flag2)
			{
				cmd.Blit(_PostProcessResultRT, renderTargetIdentifier);
			}
			if (!num)
			{
				ForwardRenderer forwardRenderer = renderer as ForwardRenderer;
				if (forwardRenderer.MobilePlatform)
				{
					cmd.SetGlobalTexture("_CameraColorTexture", renderTargetIdentifier);
					cmd.SetRenderTarget(forwardRenderer.OverlayCameraColorTexture.Identifier(), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, forwardRenderer.OverlayCameraDepthTexture.Identifier(), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
					cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_CameraAttachmentBlitMaterial, 0, 1);
				}
				else
				{
					cmd.SetGlobalTexture(ShaderConstants._BlitTex, renderTargetIdentifier);
					cmd.SetRenderTarget(m_ColorSource.Identifier(), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
					cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_BlitMaterial);
				}
			}
			cmd.SetViewProjectionMatrices(cameraData.camera.worldToCameraMatrix, cameraData.camera.projectionMatrix);
			if (m_Bloom.IsActive() || m_BloomExt.IsActive())
			{
				if (m_bloomFormat == BLOOM_FORMAT.EXTENSION)
				{
					cmd.ReleaseTemporaryRT(ShaderConstants._BloomMipDown[0]);
				}
				cmd.ReleaseTemporaryRT(ShaderConstants._BloomMipUp[0]);
			}
			if (m_AnamorphicFlares.IsActive())
			{
				cmd.ReleaseTemporaryRT(rtAF[0].rtUp);
			}
			if (m_EyeAdaptation.IsActive() || m_PurkinjeShift.IsActive())
			{
				int num2 = ShaderConstants._EyeAdaptationRT.Length - 1;
				cmd.ReleaseTemporaryRT(ShaderConstants._EyeAdaptationRT[num2]);
			}
			if (tempTargetUsed)
			{
				cmd.ReleaseTemporaryRT(ShaderConstants._TempTarget);
			}
			if (tempTarget2Used)
			{
				cmd.ReleaseTemporaryRT(ShaderConstants._TempTarget2);
			}
			if (m_LightShaft.IsActive())
			{
				for (int i = 0; i < 2; i++)
				{
					cmd.ReleaseTemporaryRT(ShaderConstants._LightShafts[i]);
				}
			}
		}
		int GetDestination()
		{
			if (destination == -1)
			{
				cmd.GetTemporaryRT(ShaderConstants._TempTarget, GetStereoCompatibleDescriptor(), FilterMode.Bilinear);
				destination = ShaderConstants._TempTarget;
				tempTargetUsed = true;
			}
			else if (destination == m_ColorSource.id && m_Descriptor.msaaSamples > 1)
			{
				cmd.GetTemporaryRT(ShaderConstants._TempTarget2, GetStereoCompatibleDescriptor(), FilterMode.Bilinear);
				destination = ShaderConstants._TempTarget2;
				tempTarget2Used = true;
			}
			return destination;
		}
		int GetSource()
		{
			return source;
		}
		void Swap()
		{
			CoreUtils.Swap(ref source, ref destination);
		}
	}

	private BuiltinRenderTextureType BlitDstDiscardContent(CommandBuffer cmd, RenderTargetIdentifier rt)
	{
		//IL_0008: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_000a: Stack underflow*/ < 2.2594198E-09f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Invalid branch target*/;
	}

	private void DoEdgeDetect(Camera camera, CommandBuffer cmd, int source, int destination, Rect pixelRect)
	{
		Material edgeDetect = m_Materials.edgeDetect;
		RenderTargetIdentifier source2 = source;
		if (m_EdgeDetect.edgeDetectMode.value < EdgeDetectMode.SobelDepth && m_EdgeDetect.blurMode.value != BlurMode.Off)
		{
			cmd.GetTemporaryRT(ShaderConstants._PingTexture, GetStereoCompatibleDescriptor(), FilterMode.Bilinear);
			cmd.GetTemporaryRT(ShaderConstants._PongTexture, GetStereoCompatibleDescriptor(), FilterMode.Bilinear);
			if (m_EdgeDetect.blurMode.value == BlurMode.GaussianLow)
			{
				cmd.Blit(source, ShaderConstants._PingTexture, edgeDetect, 0);
				cmd.Blit(ShaderConstants._PingTexture, ShaderConstants._PongTexture, edgeDetect, 1);
				source2 = ShaderConstants._PongTexture;
			}
			else if (m_EdgeDetect.blurMode.value == BlurMode.GaussianHigh)
			{
				cmd.Blit(source, ShaderConstants._PingTexture, edgeDetect, 2);
				cmd.Blit(ShaderConstants._PingTexture, ShaderConstants._PongTexture, edgeDetect, 3);
				source2 = ShaderConstants._PongTexture;
			}
		}
		if (m_EdgeDetect.lineOnly.value)
		{
			edgeDetect.EnableKeyword("_LINE_ONLY");
		}
		else
		{
			edgeDetect.DisableKeyword("_LINE_ONLY");
		}
		edgeDetect.SetColor("_LineColor", m_EdgeDetect.lineColor.value);
		edgeDetect.SetVector("_LineParam", new Vector4(m_EdgeDetect.lineThick.value, m_EdgeDetect.edgeMulti.value, m_EdgeDetect.edgeBias.value, m_EdgeDetect.edgeThreshhold.value));
		edgeDetect.SetFloat("_StepEdgeThreshhold", m_EdgeDetect.stepEdgeThreshhold.value ? 1f : 0f);
		switch (m_EdgeDetect.edgeDetectMode.value)
		{
		case EdgeDetectMode.SobelColor:
			cmd.SetGlobalTexture(ShaderConstants._ColorTexture, source);
			cmd.Blit(source2, BlitDstDiscardContent(cmd, destination), edgeDetect, 4);
			break;
		case EdgeDetectMode.ScharrColor:
			cmd.SetGlobalTexture(ShaderConstants._ColorTexture, source);
			cmd.Blit(source2, BlitDstDiscardContent(cmd, destination), edgeDetect, 5);
			break;
		case EdgeDetectMode.SobelDepth:
			cmd.Blit(source, BlitDstDiscardContent(cmd, destination), edgeDetect, 6);
			break;
		case EdgeDetectMode.UESobelDepth:
			cmd.Blit(source, BlitDstDiscardContent(cmd, destination), edgeDetect, 7);
			break;
		}
		if (m_EdgeDetect.edgeDetectMode.value < EdgeDetectMode.SobelDepth && m_EdgeDetect.blurMode.value != BlurMode.Off)
		{
			cmd.ReleaseTemporaryRT(ShaderConstants._PingTexture);
			cmd.ReleaseTemporaryRT(ShaderConstants._PongTexture);
		}
	}

	private void DoSubpixelMorphologicalAntialiasing(ref CameraData cameraData, CommandBuffer cmd, int source, int destination)
	{
		Camera camera = cameraData.camera;
		Rect pixelRect = cameraData.pixelRect;
		Material subpixelMorphologicalAntialiasing = m_Materials.subpixelMorphologicalAntialiasing;
		subpixelMorphologicalAntialiasing.SetVector(ShaderConstants._Metrics, new Vector4(1f / (float)m_Descriptor.width, 1f / (float)m_Descriptor.height, m_Descriptor.width, m_Descriptor.height));
		subpixelMorphologicalAntialiasing.SetTexture(ShaderConstants._AreaTexture, m_Data.textures.smaaAreaTex);
		subpixelMorphologicalAntialiasing.SetTexture(ShaderConstants._SearchTexture, m_Data.textures.smaaSearchTex);
		subpixelMorphologicalAntialiasing.SetInt(ShaderConstants._StencilRef, 64);
		subpixelMorphologicalAntialiasing.SetInt(ShaderConstants._StencilMask, 64);
		subpixelMorphologicalAntialiasing.shaderKeywords = null;
		switch (cameraData.smaaQuality)
		{
		case SMAAQuality.Low:
			subpixelMorphologicalAntialiasing.EnableKeyword(ShaderKeywordStrings.SmaaLow);
			break;
		case SMAAQuality.Medium:
			subpixelMorphologicalAntialiasing.EnableKeyword(ShaderKeywordStrings.SmaaMedium);
			break;
		case SMAAQuality.High:
			subpixelMorphologicalAntialiasing.EnableKeyword(ShaderKeywordStrings.SmaaHigh);
			break;
		}
		RenderTargetIdentifier depth = ShaderConstants._EdgeTexture;
		int depthBufferBits = 24;
		cmd.GetTemporaryRT(ShaderConstants._EdgeTexture, GetStereoCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, GraphicsFormat.R8G8B8A8_UNorm, depthBufferBits), FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._BlendTexture, GetStereoCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, GraphicsFormat.R8G8B8A8_UNorm), FilterMode.Bilinear);
		cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		cmd.SetViewport(pixelRect);
		cmd.SetRenderTarget(new RenderTargetIdentifier(ShaderConstants._EdgeTexture, 0, CubemapFace.Unknown, -1), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, depth, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
		cmd.ClearRenderTarget(clearDepth: true, clearColor: true, Color.clear);
		cmd.SetGlobalTexture(ShaderConstants._ColorTexture, source);
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, subpixelMorphologicalAntialiasing, 0, (int)cameraData.smaaEdgeDetection);
		cmd.SetRenderTarget(new RenderTargetIdentifier(ShaderConstants._BlendTexture, 0, CubemapFace.Unknown, -1), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, depth, RenderBufferLoadAction.Load, RenderBufferStoreAction.DontCare);
		cmd.ClearRenderTarget(clearDepth: false, clearColor: true, Color.clear);
		cmd.SetGlobalTexture(ShaderConstants._ColorTexture, ShaderConstants._EdgeTexture);
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, subpixelMorphologicalAntialiasing, 0, 3);
		cmd.SetRenderTarget(new RenderTargetIdentifier(destination, 0, CubemapFace.Unknown, -1), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
		cmd.SetGlobalTexture(ShaderConstants._ColorTexture, source);
		cmd.SetGlobalTexture(ShaderConstants._BlendTexture, ShaderConstants._BlendTexture);
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, subpixelMorphologicalAntialiasing, 0, 4);
		cmd.ReleaseTemporaryRT(ShaderConstants._EdgeTexture);
		cmd.ReleaseTemporaryRT(ShaderConstants._BlendTexture);
		cmd.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
	}

	private void DoDepthOfField(Camera camera, CommandBuffer cmd, int source, int destination, Rect pixelRect)
	{
		if (m_DepthOfField.mode.value == DepthOfFieldMode.Gaussian)
		{
			DoGaussianDepthOfField(camera, cmd, source, destination, pixelRect);
		}
		else if (m_DepthOfField.mode.value == DepthOfFieldMode.Bokeh)
		{
			DoBokehDepthOfField(cmd, source, destination, pixelRect);
		}
	}

	private void DoGaussianDepthOfField(Camera camera, CommandBuffer cmd, int source, int destination, Rect pixelRect)
	{
		Material gaussianDepthOfField = m_Materials.gaussianDepthOfField;
		int num = m_Descriptor.width / 2;
		int height = m_Descriptor.height / 2;
		float value = m_DepthOfField.gaussianStart.value;
		float y = Mathf.Max(value, m_DepthOfField.gaussianEnd.value);
		float a = m_DepthOfField.gaussianMaxRadius.value * ((float)num / 1080f);
		a = Mathf.Min(a, 5f);
		CoreUtils.SetKeyword(gaussianDepthOfField, ShaderKeywordStrings.HighQualitySampling, m_DepthOfField.highQualitySampling.value);
		gaussianDepthOfField.SetVector(ShaderConstants._CoCParams, new Vector3(value, y, a));
		cmd.GetTemporaryRT(ShaderConstants._FullCoCTexture, GetStereoCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_GaussianCoCFormat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._HalfCoCTexture, GetStereoCompatibleDescriptor(num, height, m_GaussianCoCFormat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._PingTexture, GetStereoCompatibleDescriptor(num, height, m_DefaultHDRFormat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._PongTexture, GetStereoCompatibleDescriptor(num, height, m_DefaultHDRFormat), FilterMode.Bilinear);
		cmd.Blit(source, ShaderConstants._FullCoCTexture, gaussianDepthOfField, 0);
		m_MRT2[0] = ShaderConstants._HalfCoCTexture;
		m_MRT2[1] = ShaderConstants._PingTexture;
		cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		cmd.SetViewport(pixelRect);
		cmd.SetGlobalTexture(ShaderConstants._ColorTexture, source);
		cmd.SetGlobalTexture(ShaderConstants._FullCoCTexture, ShaderConstants._FullCoCTexture);
		cmd.SetRenderTarget(m_MRT2, ShaderConstants._HalfCoCTexture, 0, CubemapFace.Unknown, -1);
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, gaussianDepthOfField, 0, 1);
		cmd.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
		cmd.SetGlobalTexture(ShaderConstants._HalfCoCTexture, ShaderConstants._HalfCoCTexture);
		cmd.Blit(ShaderConstants._PingTexture, ShaderConstants._PongTexture, gaussianDepthOfField, 2);
		cmd.Blit(ShaderConstants._PongTexture, BlitDstDiscardContent(cmd, ShaderConstants._PingTexture), gaussianDepthOfField, 3);
		cmd.SetGlobalTexture(ShaderConstants._ColorTexture, ShaderConstants._PingTexture);
		cmd.SetGlobalTexture(ShaderConstants._FullCoCTexture, ShaderConstants._FullCoCTexture);
		cmd.Blit(source, BlitDstDiscardContent(cmd, destination), gaussianDepthOfField, 4);
		cmd.ReleaseTemporaryRT(ShaderConstants._FullCoCTexture);
		cmd.ReleaseTemporaryRT(ShaderConstants._HalfCoCTexture);
		cmd.ReleaseTemporaryRT(ShaderConstants._PingTexture);
		cmd.ReleaseTemporaryRT(ShaderConstants._PongTexture);
	}

	private void PrepareBokehKernel()
	{
		if (m_BokehKernel == null)
		{
			m_BokehKernel = new Vector4[42];
		}
		int num = 0;
		float num2 = m_DepthOfField.bladeCount.value;
		float p = 1f - m_DepthOfField.bladeCurvature.value;
		float num3 = m_DepthOfField.bladeRotation.value * ((float)Math.PI / 180f);
		for (int i = 1; i < 4; i++)
		{
			float num4 = 1f / 7f;
			float num5 = ((float)i + num4) / (3f + num4);
			int num6 = i * 7;
			for (int j = 0; j < num6; j++)
			{
				float num7 = (float)Math.PI * 2f * (float)j / (float)num6;
				float num8 = Mathf.Cos((float)Math.PI / num2);
				float num9 = Mathf.Cos(num7 - (float)Math.PI * 2f / num2 * Mathf.Floor((num2 * num7 + (float)Math.PI) / ((float)Math.PI * 2f)));
				float num10 = num5 * Mathf.Pow(num8 / num9, p);
				float x = num10 * Mathf.Cos(num7 - num3);
				float y = num10 * Mathf.Sin(num7 - num3);
				m_BokehKernel[num] = new Vector4(x, y);
				num++;
			}
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	private static float GetMaxBokehRadiusInPixels(float viewportHeight)
	{
		/*Error: ldloc 253 (out-of-bounds)*/;
		/*Error near IL_0002: Unknown opcode: 0xF5*/;
	}

	private void DoBokehDepthOfField(CommandBuffer cmd, int source, int destination, Rect pixelRect)
	{
		Material bokehDepthOfField = m_Materials.bokehDepthOfField;
		int num = m_Descriptor.width / 2;
		int num2 = m_Descriptor.height / 2;
		float num3 = m_DepthOfField.focalLength.value / 1000f;
		float num4 = m_DepthOfField.focalLength.value / m_DepthOfField.aperture.value;
		float value = m_DepthOfField.focusDistance.value;
		float y = num4 * num3 / (value - num3);
		float maxBokehRadiusInPixels = GetMaxBokehRadiusInPixels(m_Descriptor.height);
		float w = 1f / ((float)num / (float)num2);
		cmd.SetGlobalVector(ShaderConstants._CoCParams, new Vector4(value, y, maxBokehRadiusInPixels, w));
		int hashCode = m_DepthOfField.GetHashCode();
		if (hashCode != m_BokehHash)
		{
			m_BokehHash = hashCode;
			PrepareBokehKernel();
		}
		cmd.SetGlobalVectorArray(ShaderConstants._BokehKernel, m_BokehKernel);
		cmd.GetTemporaryRT(ShaderConstants._FullCoCTexture, GetStereoCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, GraphicsFormat.R8_UNorm), FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._PingTexture, GetStereoCompatibleDescriptor(num, num2, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._PongTexture, GetStereoCompatibleDescriptor(num, num2, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear);
		cmd.Blit(source, ShaderConstants._FullCoCTexture, bokehDepthOfField, 0);
		cmd.SetGlobalTexture(ShaderConstants._FullCoCTexture, ShaderConstants._FullCoCTexture);
		cmd.Blit(source, ShaderConstants._PingTexture, bokehDepthOfField, 1);
		cmd.Blit(ShaderConstants._PingTexture, ShaderConstants._PongTexture, bokehDepthOfField, 2);
		cmd.Blit(ShaderConstants._PongTexture, BlitDstDiscardContent(cmd, ShaderConstants._PingTexture), bokehDepthOfField, 3);
		cmd.SetGlobalTexture(ShaderConstants._DofTexture, ShaderConstants._PingTexture);
		cmd.Blit(source, BlitDstDiscardContent(cmd, destination), bokehDepthOfField, 4);
		cmd.ReleaseTemporaryRT(ShaderConstants._FullCoCTexture);
		cmd.ReleaseTemporaryRT(ShaderConstants._PingTexture);
		cmd.ReleaseTemporaryRT(ShaderConstants._PongTexture);
	}

	private void RenderGachaTransparentAfterDOF(ref RenderingData renderingData, ScriptableRenderContext context, CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier depth)
	{
		cmd.SetRenderTarget(source, depth);
		context.ExecuteCommandBuffer(cmd);
		cmd.Clear();
		StencilState defaultValue = StencilState.defaultValue;
		defaultValue.enabled = true;
		defaultValue.SetCompareFunction(m_RenderGachaTransparent.mainSceneStencilComp.value);
		defaultValue.SetPassOperation(StencilOp.Keep);
		defaultValue.SetFailOperation(StencilOp.Keep);
		defaultValue.SetZFailOperation(StencilOp.Keep);
		m_GachaMainSceneRenderStateBlock.mask |= RenderStateMask.Stencil;
		m_GachaMainSceneRenderStateBlock.stencilReference = m_RenderGachaTransparent.stencilReference.value;
		m_GachaMainSceneRenderStateBlock.stencilState = defaultValue;
		defaultValue.SetCompareFunction(m_RenderGachaTransparent.cctvSceneStencilComp.value);
		m_GachaCCTVSceneRenderStateBlock.mask |= RenderStateMask.Stencil;
		m_GachaCCTVSceneRenderStateBlock.stencilReference = m_RenderGachaTransparent.stencilReference.value;
		m_GachaCCTVSceneRenderStateBlock.stencilState = defaultValue;
		CullingResults cullResults = renderingData.cullResults;
		DrawingSettings drawingSettings = CreateDrawingSettings(m_GachaShaderTagIdList, ref renderingData, SortingCriteria.CommonTransparent);
		FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.transparent, m_RenderGachaTransparent.mainSceneLayerMask.value);
		context.DrawRenderers(cullResults, ref drawingSettings, ref filteringSettings, ref m_GachaMainSceneRenderStateBlock);
		DrawingSettings drawingSettings2 = CreateDrawingSettings(m_GachaShaderTagIdList, ref renderingData, SortingCriteria.CommonTransparent);
		FilteringSettings filteringSettings2 = new FilteringSettings(RenderQueueRange.transparent, m_RenderGachaTransparent.cctvSceneLayerMask.value);
		context.DrawRenderers(cullResults, ref drawingSettings2, ref filteringSettings2, ref m_GachaCCTVSceneRenderStateBlock);
	}

	private void DoMotionBlur(Camera camera, CommandBuffer cmd, int source, int destination)
	{
		Material cameraMotionBlur = m_Materials.cameraMotionBlur;
		Matrix4x4 nonJitteredProjectionMatrix = camera.nonJitteredProjectionMatrix;
		Matrix4x4 worldToCameraMatrix = camera.worldToCameraMatrix;
		Matrix4x4 matrix4x = nonJitteredProjectionMatrix * worldToCameraMatrix;
		cameraMotionBlur.SetMatrix("_ViewProjM", matrix4x);
		if (m_ResetHistory)
		{
			cameraMotionBlur.SetMatrix("_PrevViewProjM", matrix4x);
		}
		else
		{
			cameraMotionBlur.SetMatrix("_PrevViewProjM", m_PrevViewProjM);
		}
		cameraMotionBlur.SetFloat("_Intensity", m_MotionBlur.intensity.value);
		cameraMotionBlur.SetFloat("_Clamp", m_MotionBlur.clamp.value);
		cmd.Blit(source, BlitDstDiscardContent(cmd, destination), cameraMotionBlur, (int)m_MotionBlur.quality.value);
		m_PrevViewProjM = matrix4x;
	}

	private void DoGFMotionBlur(Camera camera, CommandBuffer cmd, int source, int destination)
	{
		Material cameraGFMotionBlur = m_Materials.cameraGFMotionBlur;
		Matrix4x4 nonJitteredProjectionMatrix = camera.nonJitteredProjectionMatrix;
		Matrix4x4 worldToCameraMatrix = camera.worldToCameraMatrix;
		Matrix4x4 matrix4x = nonJitteredProjectionMatrix * worldToCameraMatrix;
		cameraGFMotionBlur.SetMatrix("_ViewProjM", matrix4x);
		if (m_ResetHistory)
		{
			cameraGFMotionBlur.SetMatrix("_PrevViewProjM", matrix4x);
		}
		else
		{
			cameraGFMotionBlur.SetMatrix("_PrevViewProjM", m_PrevViewProjM);
		}
		cameraGFMotionBlur.SetFloat("_Intensity", m_GFMotionBlur.intensity.value);
		cameraGFMotionBlur.SetFloat("_Clamp", m_GFMotionBlur.clamp.value);
		cameraGFMotionBlur.SetVector("_FocusTarget", m_GFMotionBlur.focusTarget.value.position);
		cameraGFMotionBlur.SetFloat("_FocusRadius", m_GFMotionBlur.focusRadius.value);
		cmd.Blit(source, BlitDstDiscardContent(cmd, destination), cameraGFMotionBlur, (int)m_GFMotionBlur.quality.value);
		m_PrevViewProjM = matrix4x;
	}

	private void DoRadialBlur(Camera camera, CommandBuffer cmd, int source, int destination, Rect pixelRect)
	{
		Material cameraRadialBlur = m_Materials.cameraRadialBlur;
		int value = m_RadialBlur.downScale.value;
		int width = m_Descriptor.width / value;
		int height = m_Descriptor.height / value;
		cmd.GetTemporaryRT(ShaderConstants._PingTexture, GetStereoCompatibleDescriptor(width, height, m_DefaultHDRFormat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._PongTexture, GetStereoCompatibleDescriptor(width, height, m_DefaultHDRFormat), FilterMode.Bilinear);
		cmd.Blit(source, ShaderConstants._PingTexture);
		cameraRadialBlur.SetVector(ShaderConstants._Params, new Vector4(m_RadialBlur.center.value.x, m_RadialBlur.center.value.y, m_RadialBlur.blurStep.value, m_RadialBlur.intensity.value));
		cmd.Blit(ShaderConstants._PingTexture, ShaderConstants._PongTexture, cameraRadialBlur, 0);
		cmd.Blit(ShaderConstants._PongTexture, BlitDstDiscardContent(cmd, ShaderConstants._PingTexture), cameraRadialBlur, 1);
		if (m_RadialBlur.gaussianStep.value > 0)
		{
			cameraRadialBlur.SetFloat("_GaussianRadius", m_RadialBlur.gaussianStep.value);
			cmd.Blit(ShaderConstants._PingTexture, BlitDstDiscardContent(cmd, ShaderConstants._PongTexture), cameraRadialBlur, 3);
			cmd.Blit(ShaderConstants._PongTexture, BlitDstDiscardContent(cmd, ShaderConstants._PingTexture), cameraRadialBlur, 4);
		}
		cameraRadialBlur.SetFloat("_MaskRadius", m_RadialBlur.centerRadius.value);
		cmd.SetGlobalTexture(ShaderConstants._ColorTexture, ShaderConstants._PingTexture);
		cmd.Blit(source, BlitDstDiscardContent(cmd, destination), cameraRadialBlur, 2);
		cmd.ReleaseTemporaryRT(ShaderConstants._PingTexture);
		cmd.ReleaseTemporaryRT(ShaderConstants._PongTexture);
	}

	private void DoPaniniProjection(Camera camera, CommandBuffer cmd, int source, int destination)
	{
		float value = m_PaniniProjection.distance.value;
		Vector2 vector = CalcViewExtents(camera);
		Vector2 vector2 = CalcCropExtents(camera, value);
		float a = vector2.x / vector.x;
		float b = vector2.y / vector.y;
		float value2 = Mathf.Min(a, b);
		float num = value;
		float w = Mathf.Lerp(1f, Mathf.Clamp01(value2), m_PaniniProjection.cropToFit.value);
		Material paniniProjection = m_Materials.paniniProjection;
		paniniProjection.SetVector(ShaderConstants._Params, new Vector4(vector.x, vector.y, num, w));
		paniniProjection.EnableKeyword((1f - Mathf.Abs(num) > float.Epsilon) ? ShaderKeywordStrings.PaniniGeneric : ShaderKeywordStrings.PaniniUnitDistance);
		cmd.Blit(source, BlitDstDiscardContent(cmd, destination), paniniProjection);
	}

	private Vector2 CalcViewExtents(Camera camera)
	{
		float num = camera.fieldOfView * ((float)Math.PI / 180f);
		float num2 = (float)m_Descriptor.width / (float)m_Descriptor.height;
		float num3 = Mathf.Tan(0.5f * num);
		return new Vector2(num2 * num3, num3);
	}

	private Vector2 CalcCropExtents(Camera camera, float d)
	{
		float num = 1f + d;
		Vector2 vector = CalcViewExtents(camera);
		float num2 = Mathf.Sqrt(vector.x * vector.x + 1f);
		float num3 = 1f / num2;
		float num4 = num3 + d;
		return vector * num3 * (num / num4);
	}

	private void SetupBloom(CommandBuffer cmd, int source, Material uberMaterial)
	{
		int num = m_Descriptor.width >> 1;
		int num2 = m_Descriptor.height >> 1;
		int num3 = Mathf.Clamp(Mathf.FloorToInt(Mathf.Log(Mathf.Max(num, num2), 2f) - 1f), 1, 16);
		float value = m_Bloom.clamp.value;
		float num4 = Mathf.GammaToLinearSpace(m_Bloom.threshold.value);
		float w = num4 * 0.5f;
		float x = Mathf.Lerp(0.05f, 0.95f, m_Bloom.scatter.value);
		Material bloom = m_Materials.bloom;
		bloom.SetVector(ShaderConstants._Params, new Vector4(x, value, num4, w));
		CoreUtils.SetKeyword(bloom, ShaderKeywordStrings.BloomHQ, m_Bloom.highQualityFiltering.value);
		CoreUtils.SetKeyword(bloom, ShaderKeywordStrings.UseRGBM, m_UseRGBM);
		RenderTextureDescriptor stereoCompatibleDescriptor = GetStereoCompatibleDescriptor(num, num2, m_DefaultHDRFormat);
		cmd.GetTemporaryRT(ShaderConstants._BloomMipDown[0], stereoCompatibleDescriptor, FilterMode.Bilinear);
		cmd.GetTemporaryRT(ShaderConstants._BloomMipUp[0], stereoCompatibleDescriptor, FilterMode.Bilinear);
		cmd.Blit(source, ShaderConstants._BloomMipDown[0], bloom, 6);
		int num5 = ShaderConstants._BloomMipDown[0];
		for (int i = 1; i < num3; i++)
		{
			num = Mathf.Max(1, num >> 1);
			num2 = Mathf.Max(1, num2 >> 1);
			int num6 = ShaderConstants._BloomMipDown[i];
			int num7 = ShaderConstants._BloomMipUp[i];
			stereoCompatibleDescriptor.width = num;
			stereoCompatibleDescriptor.height = num2;
			cmd.GetTemporaryRT(num6, stereoCompatibleDescriptor, FilterMode.Bilinear);
			cmd.GetTemporaryRT(num7, stereoCompatibleDescriptor, FilterMode.Bilinear);
			cmd.Blit(num5, num7, bloom, 7);
			cmd.Blit(num7, num6, bloom, 8);
			num5 = num6;
		}
		for (int num8 = num3 - 2; num8 >= 0; num8--)
		{
			int num9 = ((num8 == num3 - 2) ? ShaderConstants._BloomMipDown[num8 + 1] : ShaderConstants._BloomMipUp[num8 + 1]);
			int num10 = ShaderConstants._BloomMipDown[num8];
			int num11 = ShaderConstants._BloomMipUp[num8];
			cmd.SetGlobalTexture(ShaderConstants._MainTexLowMip, num9);
			cmd.Blit(num10, BlitDstDiscardContent(cmd, num11), bloom, 9);
		}
		for (int j = 0; j < num3; j++)
		{
			cmd.ReleaseTemporaryRT(ShaderConstants._BloomMipDown[j]);
			if (j > 0)
			{
				cmd.ReleaseTemporaryRT(ShaderConstants._BloomMipUp[j]);
			}
		}
		Color color = m_Bloom.tint.value.linear;
		float num12 = ColorUtils.Luminance(in color);
		color = ((num12 > 0f) ? (color * (1f / num12)) : Color.white);
		uberMaterial.SetVector(value: new Vector4(m_Bloom.intensity.value, color.r, color.g, color.b), nameID: ShaderConstants._Bloom_Params);
		uberMaterial.SetFloat(ShaderConstants._Bloom_RGBM, m_UseRGBM ? 1f : 0f);
		cmd.SetGlobalTexture(ShaderConstants._Bloom_Texture, ShaderConstants._BloomMipUp[0]);
		Texture texture = ((m_Bloom.dirtTexture.value == null) ? Texture2D.blackTexture : m_Bloom.dirtTexture.value);
		float num13 = (float)texture.width / (float)texture.height;
		float num14 = (float)m_Descriptor.width / (float)m_Descriptor.height;
		Vector4 value2 = new Vector4(1f, 1f, 0f, 0f);
		float value3 = m_Bloom.dirtIntensity.value;
		if (num13 > num14)
		{
			value2.x = num14 / num13;
			value2.z = (1f - value2.x) * 0.5f;
		}
		else if (num14 > num13)
		{
			value2.y = num13 / num14;
			value2.w = (1f - value2.y) * 0.5f;
		}
		uberMaterial.SetVector(ShaderConstants._LensDirt_Params, value2);
		uberMaterial.SetFloat(ShaderConstants._LensDirt_Intensity, value3);
		uberMaterial.SetTexture(ShaderConstants._LensDirt_Texture, texture);
		if (m_Bloom.highQualityFiltering.value)
		{
			uberMaterial.EnableKeyword((value3 > 0f) ? ShaderKeywordStrings.BloomHQDirt : ShaderKeywordStrings.BloomHQ);
		}
		else
		{
			uberMaterial.EnableKeyword((value3 > 0f) ? ShaderKeywordStrings.BloomLQDirt : ShaderKeywordStrings.BloomLQ);
		}
	}

	private void SetupBloomExt(CommandBuffer cmd, int source, Material uberMaterial)
	{
		int num = m_Descriptor.width >> 1;
		int num2 = m_Descriptor.height >> 1;
		Material bloom = m_Materials.bloom;
		bloom.SetVector(ShaderConstants._ParamsMobile, new Vector3(m_BloomExt.threshold.value, m_BloomExt.intensity.value, m_BloomExt.clamp.value));
		CoreUtils.SetKeyword(bloom, ShaderKeywordStrings.UseRGBM, m_UseRGBM);
		CoreUtils.SetKeyword(bloom, ShaderKeywordStrings.BloomUseLuminace, m_BloomExt.type.value == BloomExtLookup.Luminace);
		RenderTextureDescriptor stereoCompatibleDescriptor = GetStereoCompatibleDescriptor(num, num2, m_DefaultHDRFormat);
		cmd.GetTemporaryRT(ShaderConstants._BloomMipDown[0], stereoCompatibleDescriptor, FilterMode.Bilinear);
		if (hasTAA)
		{
			cmd.Blit(source, ShaderConstants._BloomMipDown[0], bloom, 5);
		}
		else
		{
			cmd.Blit(source, ShaderConstants._BloomMipDown[0], bloom, (int)m_bloomFormat);
		}
		int num3 = ((!m_BloomExt.highQuality.value) ? 2 : 0);
		float num4 = m_BloomExt.intensity.value;
		if (!m_BloomExt.highQuality.value)
		{
			num4 *= 2.5f;
		}
		int num5 = ShaderConstants._BloomMipDown[0];
		int pass = (int)(1 + num3 + m_bloomFormat);
		for (int i = 1; i <= 4; i++)
		{
			num = Mathf.Max(1, num >> 1);
			num2 = Mathf.Max(1, num2 >> 1);
			stereoCompatibleDescriptor.width = num;
			stereoCompatibleDescriptor.height = num2;
			int num6 = ShaderConstants._BloomMipDown[i];
			cmd.GetTemporaryRT(num6, stereoCompatibleDescriptor, FilterMode.Bilinear);
			cmd.Blit(num5, num6, bloom, pass);
			num5 = num6;
		}
		int pass2 = (int)(2 + num3 + m_bloomFormat);
		num = Mathf.Max(1, num << 1);
		num2 = Mathf.Max(1, num2 << 1);
		stereoCompatibleDescriptor.width = num;
		stereoCompatibleDescriptor.height = num2;
		cmd.GetTemporaryRT(ShaderConstants._BloomMipUp[2], stereoCompatibleDescriptor, FilterMode.Bilinear);
		cmd.SetGlobalTexture(ShaderConstants._MainTexLowMip, ShaderConstants._BloomMipDown[4]);
		Color value = m_BloomExt.tint2.value;
		Color value2 = value;
		value *= num4;
		cmd.SetGlobalColor(ShaderConstants._ParamsMobileTintA, value);
		cmd.SetGlobalColor(ShaderConstants._ParamsMobileTintB, value2);
		cmd.Blit(ShaderConstants._BloomMipDown[3], ShaderConstants._BloomMipUp[2], bloom, pass2);
		num = Mathf.Max(1, num << 1);
		num2 = Mathf.Max(1, num2 << 1);
		stereoCompatibleDescriptor.width = num;
		stereoCompatibleDescriptor.height = num2;
		cmd.GetTemporaryRT(ShaderConstants._BloomMipUp[1], stereoCompatibleDescriptor, FilterMode.Bilinear);
		cmd.SetGlobalTexture(ShaderConstants._MainTexLowMip, ShaderConstants._BloomMipUp[2]);
		value = m_BloomExt.tint1.value;
		value2 = value;
		value *= num4;
		cmd.SetGlobalColor(ShaderConstants._ParamsMobileTintA, value);
		cmd.SetGlobalColor(ShaderConstants._ParamsMobileTintB, value2);
		cmd.Blit(ShaderConstants._BloomMipDown[2], ShaderConstants._BloomMipUp[1], bloom, pass2);
		num = Mathf.Max(1, num << 1);
		num2 = Mathf.Max(1, num2 << 1);
		stereoCompatibleDescriptor.width = num;
		stereoCompatibleDescriptor.height = num2;
		cmd.GetTemporaryRT(ShaderConstants._BloomMipUp[0], stereoCompatibleDescriptor, FilterMode.Bilinear);
		cmd.SetGlobalTexture(ShaderConstants._MainTexLowMip, ShaderConstants._BloomMipUp[1]);
		value = m_BloomExt.tint0.value;
		value2 = value;
		value *= num4;
		value *= 0.5f;
		cmd.SetGlobalColor(ShaderConstants._ParamsMobileTintA, value);
		cmd.SetGlobalColor(ShaderConstants._ParamsMobileTintB, value2);
		cmd.Blit(ShaderConstants._BloomMipDown[1], ShaderConstants._BloomMipUp[0], bloom, pass2);
		for (int j = 1; j <= 4; j++)
		{
			cmd.ReleaseTemporaryRT(ShaderConstants._BloomMipDown[j]);
			if (j <= 2)
			{
				cmd.ReleaseTemporaryRT(ShaderConstants._BloomMipUp[j]);
			}
		}
		uberMaterial.SetFloat(ShaderConstants._Bloom_RGBM, m_UseRGBM ? 1f : 0f);
		uberMaterial.EnableKeyword(m_BloomExt.toonbloom.value ? ShaderKeywordStrings.BloomToon : ShaderKeywordStrings.BloomEXT);
		uberMaterial.SetVector(value: new Vector4(m_BloomExt.exposure.value, m_BloomExt.contrast.value, m_BloomExt.srcblend.value, m_BloomExt.bloomblend.value), nameID: ShaderConstants._Bloom_ColorParams);
		cmd.SetGlobalTexture(ShaderConstants._Bloom_Texture, ShaderConstants._BloomMipUp[0]);
		cmd.SetGlobalTexture(ShaderConstants._Bloom_Texture_Setup, ShaderConstants._BloomMipDown[0]);
	}

	private void DoEyeAdaptation(CommandBuffer cmd, int source)
	{
		if (m_PurkinjeShift.IsActive() || m_EyeAdaptation.IsActive())
		{
			Material eyeAdaptation = m_Materials.eyeAdaptation;
			eyeAdaptation.SetVector(value: new Vector4(m_EyeAdaptation.eyeAdaptationMinExposure.value, m_EyeAdaptation.eyeAdaptationMaxExposure.value, m_EyeAdaptation.eyeAdaptationSpeedToDark.value, m_EyeAdaptation.eyeAdaptationSpeedToLight.value), nameID: ShaderConstants._EAParams);
			int num = (int)Mathf.Pow(2f, ShaderConstants._EyeAdaptationRT.Length);
			RenderTextureDescriptor stereoCompatibleDescriptor = GetStereoCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_Descriptor.graphicsFormat);
			for (int i = 0; i < ShaderConstants._EyeAdaptationRT.Length; i++)
			{
				int width = (stereoCompatibleDescriptor.height = num);
				stereoCompatibleDescriptor.width = width;
				cmd.GetTemporaryRT(ShaderConstants._EyeAdaptationRT[i], stereoCompatibleDescriptor, FilterMode.Bilinear);
				num /= 2;
			}
			cmd.SetRenderTarget(ShaderConstants._EyeAdaptationRT[0]);
			cmd.SetGlobalTexture(ShaderConstants._EAMainTex, source);
			cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, eyeAdaptation, 0, 4);
			int num3 = ShaderConstants._EyeAdaptationRT.Length - 1;
			for (int j = 0; j < num3; j++)
			{
				cmd.SetRenderTarget(ShaderConstants._EyeAdaptationRT[j + 1]);
				cmd.SetGlobalTexture(ShaderConstants._EAMainTex, ShaderConstants._EyeAdaptationRT[j]);
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, eyeAdaptation, 0, (j != 0) ? 1 : 0);
			}
			cmd.SetGlobalTexture(ShaderConstants._EALumSrc, ShaderConstants._EyeAdaptationRT[num3]);
			if (rtEAacum == null)
			{
				RenderTextureDescriptor desc = stereoCompatibleDescriptor;
				int width = (desc.height = 2);
				desc.width = width;
				rtEAacum = new RenderTexture(desc);
				rtEAacum.Create();
				cmd.SetRenderTarget(rtEAacum);
				cmd.SetGlobalTexture(ShaderConstants._EAMainTex, ShaderConstants._EyeAdaptationRT[num3]);
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, eyeAdaptation, 0, 5);
				rtEAHist = new RenderTexture(desc);
				rtEAHist.Create();
				cmd.SetRenderTarget(rtEAHist);
				cmd.SetGlobalTexture(ShaderConstants._EAMainTex, rtEAacum);
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, eyeAdaptation, 0, 5);
			}
			else
			{
				rtEAacum.MarkRestoreExpected();
				cmd.SetRenderTarget(rtEAacum);
				cmd.SetGlobalTexture(ShaderConstants._EAMainTex, ShaderConstants._EyeAdaptationRT[num3]);
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, eyeAdaptation, 0, 2);
				cmd.SetRenderTarget(rtEAHist);
				cmd.SetGlobalTexture(ShaderConstants._EAMainTex, rtEAacum);
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, eyeAdaptation, 0, 3);
			}
			cmd.SetGlobalTexture(ShaderConstants._EAHist, rtEAHist);
			for (int k = 0; k < num3; k++)
			{
				cmd.ReleaseTemporaryRT(ShaderConstants._EyeAdaptationRT[k]);
			}
		}
	}

	private void BlurOneDirection(CommandBuffer cmd, Material material, RenderTextureDescriptor desc, ref int rt, int width, int height, bool vertical)
	{
		desc.width = width;
		desc.height = height;
		cmd.GetTemporaryRT(ShaderConstants._TempBlurOneDirRT, desc, FilterMode.Bilinear);
		int num = rt;
		cmd.SetRenderTarget(ShaderConstants._TempBlurOneDirRT);
		cmd.SetGlobalTexture(ShaderConstants._AFMainTex, num);
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, material, 0, vertical ? 3 : 2);
		int tempBlurOneDirRT = rt;
		rt = ShaderConstants._TempBlurOneDirRT;
		ShaderConstants._TempBlurOneDirRT = tempBlurOneDirRT;
	}

	private void DoAnamorphicFlares(CommandBuffer cmd, int source)
	{
		Material anamorphicFlares = m_Materials.anamorphicFlares;
		if (m_AnamorphicFlares.IsActive())
		{
			float num = m_AnamorphicFlares.anamorphicFlaresThreshold.value;
			if (QualitySettings.activeColorSpace == ColorSpace.Linear)
			{
				num *= num;
			}
			float value = m_AnamorphicFlares.anamorphicFlaresIntensity.value;
			if (value > 0f)
			{
				anamorphicFlares.SetVector(ShaderConstants._AFData, new Vector3(value, num, 0f));
				if (m_AnamorphicFlares.anamorphicFlaresDepthAtten.value > 0f || m_AnamorphicFlares.anamorphicFlaresNearAtten.value > 0f)
				{
					anamorphicFlares.EnableKeyword("ANAMORPHIC_FLARES_USE_DEPTH");
					anamorphicFlares.SetFloat(ShaderConstants._AFDepthThreshold, m_AnamorphicFlares.anamorphicFlaresDepthAtten.value);
					anamorphicFlares.SetFloat(ShaderConstants._AFNearThreshold, m_AnamorphicFlares.anamorphicFlaresNearAtten.value + 1E-05f);
				}
				anamorphicFlares.SetColor(ShaderConstants._AFTintColor, m_AnamorphicFlares.anamorphicFlaresTint.value);
			}
			for (int i = 0; i < rtAF.Length; i++)
			{
				rtAF[i].rtDown = rtAF[i].rtDownOriginal;
				rtAF[i].rtUp = rtAF[i].rtUpOriginal;
			}
			ShaderConstants._TempBlurOneDirRT = ShaderConstants._TempBlurOneDirRTOriginal;
			RenderTextureDescriptor stereoCompatibleDescriptor = GetStereoCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_Descriptor.graphicsFormat);
			int num2 = (int)(Mathf.Lerp(512f, m_Descriptor.width, (float)m_AnamorphicFlares.anamorphicFlaresResolution.value / 10f) / 4f) * 4;
			int num3 = 5;
			int num4 = 2;
			float num5 = (float)stereoCompatibleDescriptor.height / (float)stereoCompatibleDescriptor.width;
			float num6 = m_AnamorphicFlares.anamorphicFlaresSpread.value * (float)num2 / 512f;
			int num7 = num2;
			for (int j = 0; j <= num3; j++)
			{
				int num8 = Mathf.Max(1, (int)((float)num2 * num5 / num6));
				if (m_AnamorphicFlares.anamorphicFlaresVertical.value)
				{
					rtAF[j].width = num7;
					rtAF[j].height = num8;
				}
				else
				{
					rtAF[j].width = num8;
					rtAF[j].height = num7;
				}
				stereoCompatibleDescriptor.width = rtAF[j].width;
				stereoCompatibleDescriptor.height = rtAF[j].height;
				cmd.GetTemporaryRT(rtAF[j].rtDown, stereoCompatibleDescriptor, FilterMode.Bilinear);
				cmd.GetTemporaryRT(rtAF[j].rtUp, stereoCompatibleDescriptor, FilterMode.Bilinear);
				num2 /= num4;
			}
			if (m_AnamorphicFlares.anamorphicFlaresAntiflicker.value)
			{
				cmd.SetRenderTarget(rtAF[0].rtDown);
				cmd.SetGlobalTexture(ShaderConstants._AFMainTex, source);
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, anamorphicFlares, 0, 1);
			}
			else
			{
				cmd.SetRenderTarget(rtAF[0].rtDown);
				cmd.SetGlobalTexture(ShaderConstants._AFMainTex, source);
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, anamorphicFlares, 0, 0);
			}
			BlurOneDirection(cmd, anamorphicFlares, stereoCompatibleDescriptor, ref rtAF[0].rtDown, rtAF[0].width, rtAF[0].height, m_AnamorphicFlares.anamorphicFlaresVertical.value);
			for (int k = 0; k < num3; k++)
			{
				cmd.SetRenderTarget(rtAF[k + 1].rtDown);
				cmd.SetGlobalTexture(ShaderConstants._AFMainTex, rtAF[k].rtDown);
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, anamorphicFlares, 0, 4);
				BlurOneDirection(cmd, anamorphicFlares, stereoCompatibleDescriptor, ref rtAF[k + 1].rtDown, rtAF[k + 1].width, rtAF[k + 1].height, m_AnamorphicFlares.anamorphicFlaresVertical.value);
			}
			int num9 = rtAF[num3].rtDown;
			for (int num10 = num3; num10 > 0; num10--)
			{
				cmd.SetGlobalTexture(ShaderConstants._AFCombineTex, rtAF[num10].rtDown);
				if (num10 == 1)
				{
					cmd.SetRenderTarget(rtAF[num10 - 1].rtUp);
					cmd.SetGlobalTexture(ShaderConstants._AFMainTex, num9);
					cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, anamorphicFlares, 0, 5);
				}
				else
				{
					cmd.SetRenderTarget(rtAF[num10 - 1].rtUp);
					cmd.SetGlobalTexture(ShaderConstants._AFMainTex, num9);
					cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, anamorphicFlares, 0, 6);
				}
				num9 = rtAF[num10 - 1].rtUp;
			}
			cmd.SetGlobalTexture(ShaderConstants._AFTex, rtAF[0].rtUp);
			cmd.SetGlobalFloat(ShaderConstants._AFEnable, 1f);
			cmd.ReleaseTemporaryRT(ShaderConstants._TempBlurOneDirRT);
			for (int l = 0; l < rtAF.Length; l++)
			{
				cmd.ReleaseTemporaryRT(rtAF[l].rtDown);
			}
			for (int m = 1; m < rtAF.Length; m++)
			{
				cmd.ReleaseTemporaryRT(rtAF[m].rtUp);
			}
		}
		else
		{
			cmd.SetGlobalFloat(ShaderConstants._AFEnable, 0f);
		}
	}

	private void SetupMask(CommandBuffer cmd, Material uberMaterial, bool enable)
	{
		if (enable)
		{
			cmd.SetGlobalTexture(ShaderConstants._Mask_Texture, m_Mask.Identifier());
		}
		uberMaterial.SetFloat(ShaderConstants._MaskTextureEnable, enable ? 1 : 0);
	}

	private void SetupLensDistortion(Material material, bool isSceneView)
	{
		float b = 1.6f * Mathf.Max(Mathf.Abs(m_LensDistortion.intensity.value * 100f), 1f);
		float num = (float)Math.PI / 180f * Mathf.Min(160f, b);
		float y = 2f * Mathf.Tan(num * 0.5f);
		Vector2 vector = m_LensDistortion.center.value * 2f - Vector2.one;
		Vector4 value = new Vector4(vector.x, vector.y, Mathf.Max(m_LensDistortion.xMultiplier.value, 0.0001f), Mathf.Max(m_LensDistortion.yMultiplier.value, 0.0001f));
		Vector4 value2 = new Vector4((m_LensDistortion.intensity.value >= 0f) ? num : (1f / num), y, 1f / m_LensDistortion.scale.value, m_LensDistortion.intensity.value * 100f);
		material.SetVector(ShaderConstants._Distortion_Params1, value);
		material.SetVector(ShaderConstants._Distortion_Params2, value2);
		if (m_LensDistortion.IsActive() && !isSceneView)
		{
			material.SetFloat(ShaderConstants._Use_Distortion, 1f);
		}
		else
		{
			material.SetFloat(ShaderConstants._Use_Distortion, 0f);
		}
	}

	private void SetupChromaticAberration(Material material)
	{
		material.SetFloat(ShaderConstants._Chroma_Params, m_ChromaticAberration.intensity.value * 0.05f);
		if (m_ChromaticAberration.IsActive())
		{
			material.SetFloat(ShaderConstants._Use_Chromatic_Aberration, 1f);
		}
		else
		{
			material.SetFloat(ShaderConstants._Use_Chromatic_Aberration, 0f);
		}
	}

	private void SetupVignette(Material material)
	{
		Color value = m_Vignette.color.value;
		Vector2 value2 = m_Vignette.center.value;
		float num = (float)m_Descriptor.width / (float)m_Descriptor.height;
		float value3 = (m_Vignette.whiteCapable.value ? 1f : 0f);
		if (m_IsStereo && XRGraphics.stereoRenderingMode == XRGraphics.StereoRenderingMode.SinglePass)
		{
			num *= 0.5f;
		}
		Vector4 value4 = new Vector4(value.r, value.g, value.b, m_Vignette.rounded.value ? num : 1f);
		Vector4 value5 = new Vector4(value2.x, value2.y, m_Vignette.intensity.value * 3f, m_Vignette.smoothness.value * 5f);
		material.SetVector(ShaderConstants._Vignette_Params1, value4);
		material.SetVector(ShaderConstants._Vignette_Params2, value5);
		material.SetFloat(ShaderConstants._VignetteWhiteCapable, value3);
	}

	private void SetupColorGrading(CommandBuffer cmd, ref RenderingData renderingData, Material material)
	{
		ref PostProcessingData postProcessingData = ref renderingData.postProcessingData;
		bool flag = postProcessingData.gradingMode == ColorGradingMode.HighDynamicRange;
		int lutSize = postProcessingData.lutSize;
		int num = lutSize * lutSize;
		float w = Mathf.Pow(2f, m_ColorAdjustments.postExposure.value);
		cmd.SetGlobalTexture(ShaderConstants._InternalLut, m_InternalLut.Identifier());
		material.SetVector(ShaderConstants._Lut_Params, new Vector4(1f / (float)num, 1f / (float)lutSize, (float)lutSize - 1f, w));
		material.SetTexture(ShaderConstants._UserLut, m_ColorLookup.texture.value);
		material.SetVector(ShaderConstants._UserLut_Params, (!m_ColorLookup.IsActive()) ? Vector4.zero : new Vector4(1f / (float)m_ColorLookup.texture.value.width, 1f / (float)m_ColorLookup.texture.value.height, (float)m_ColorLookup.texture.value.height - 1f, m_ColorLookup.contribution.value));
		if (flag)
		{
			material.EnableKeyword(ShaderKeywordStrings.HDRGrading);
			return;
		}
		switch (m_Tonemapping.mode.value)
		{
		case TonemappingMode.Neutral:
			material.EnableKeyword(ShaderKeywordStrings.TonemapNeutral);
			break;
		case TonemappingMode.ACES:
			material.EnableKeyword(ShaderKeywordStrings.TonemapACES);
			break;
		}
	}

	private void SetupGrain(in CameraData cameraData, Material material)
	{
		if (!m_HasFinalPass && m_FilmGrain.IsActive())
		{
			material.EnableKeyword(ShaderKeywordStrings.FilmGrain);
			PostProcessUtils.ConfigureFilmGrain(m_Data, m_FilmGrain, cameraData.pixelWidth, cameraData.pixelHeight, material);
		}
	}

	private void SetupDithering(in CameraData cameraData, Material material)
	{
		if (!m_HasFinalPass && cameraData.isDitheringEnabled)
		{
			material.EnableKeyword(ShaderKeywordStrings.Dithering);
			m_DitheringTextureIndex = PostProcessUtils.ConfigureDithering(m_Data, m_DitheringTextureIndex, cameraData.pixelWidth, cameraData.pixelHeight, material);
		}
	}

	private void SetupSunFlares(in CameraData cameraData, Material material)
	{
		if (m_SunFlares.IsActive() && !cameraData.isSceneViewCamera)
		{
			Vector3 vector;
			if (m_SunFlares.globalSunDirection.value)
			{
				SunFlareSettings instance = SunFlareSettings.instance;
				if (instance == null || instance.sun == null)
				{
					return;
				}
				vector = instance.sun.forward;
			}
			else
			{
				vector = Quaternion.Euler(m_SunFlares.sunDirection.value) * Vector3.forward;
			}
			Camera camera = cameraData.camera;
			Vector3 position = camera.transform.position - vector * camera.farClipPlane;
			Vector3 vector2 = camera.WorldToViewportPoint(position);
			if (m_EnableMultiSubpass && SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan)
			{
				vector2.y = 1f - vector2.y;
			}
			float b = 0f;
			bool flag = vector2.z > 0f && vector2.x >= -0.1f && vector2.x < 1.1f && vector2.y >= -0.1f && vector2.y < 1.1f;
			if (flag && m_SunFlares.sunFlaresUseLayerMask.value && Physics.Raycast(new Ray(camera.transform.position, -vector), camera.farClipPlane, m_SunFlares.sunFlaresLayerMask.value))
			{
				flag = false;
			}
			if (flag)
			{
				Vector2 vector3 = vector2 - Vector3.one * 0.5f;
				b = m_SunFlares.sunFlaresIntensity.value * Mathf.Clamp01((0.6f - Mathf.Max(Mathf.Abs(vector3.x), Mathf.Abs(vector3.y))) / 0.6f);
			}
			sunFlareCurrentIntensity = Mathf.Lerp(sunFlareCurrentIntensity, b, Application.isPlaying ? (m_SunFlares.sunFlaresAttenSpeed.value * Time.deltaTime) : 1f);
			if (sunFlareCurrentIntensity > 0f)
			{
				sunLastScrPos = vector2;
				Color value = m_SunFlares.sunFlaresTint.value * sunFlareCurrentIntensity;
				value.a = m_SunFlares.sunFlaresTint.value.a;
				material.SetColor(ShaderConstants._SunTintColor, value);
				sunLastScrPos.z = 0.5f + sunFlareTime * m_SunFlares.sunFlaresSolarWindSpeed.value;
				Vector2 vector4 = new Vector2(0.5f - sunLastScrPos.y, sunLastScrPos.x - 0.5f);
				if (!m_SunFlares.sunFlaresRotationDeadZone.value || vector4.sqrMagnitude > 0.00025f)
				{
					sunLastRot = Mathf.Atan2(vector4.x, vector4.y);
				}
				sunLastScrPos.w = sunLastRot;
				sunFlareTime += Time.deltaTime;
				material.SetVector(ShaderConstants._SunPos, sunLastScrPos);
				material.SetVector(ShaderConstants._SunData, new Vector4(m_SunFlares.sunFlaresSunIntensity.value, m_SunFlares.sunFlaresSunDiskSize.value, m_SunFlares.sunFlaresSunRayDiffractionIntensity.value, m_SunFlares.sunFlaresSunRayDiffractionThreshold.value));
				material.SetVector(ShaderConstants._CoronaRays1, new Vector4(m_SunFlares.sunFlaresCoronaRays1Length.value, Mathf.Max((float)m_SunFlares.sunFlaresCoronaRays1Streaks.value / 2f, 1f), Mathf.Max(m_SunFlares.sunFlaresCoronaRays1Spread.value, 0.0001f), m_SunFlares.sunFlaresCoronaRays1AngleOffset.value));
				material.SetVector(ShaderConstants._CoronaRays2, new Vector4(m_SunFlares.sunFlaresCoronaRays2Length.value, Mathf.Max((float)m_SunFlares.sunFlaresCoronaRays2Streaks.value / 2f, 1f), Mathf.Max(m_SunFlares.sunFlaresCoronaRays2Spread.value, 0.0001f), m_SunFlares.sunFlaresCoronaRays2AngleOffset.value));
				material.SetVector(ShaderConstants._Ghosts1, new Vector4(0f, m_SunFlares.sunFlaresGhosts1Size.value, m_SunFlares.sunFlaresGhosts1Offset.value, m_SunFlares.sunFlaresGhosts1Brightness.value));
				material.SetVector(ShaderConstants._Ghosts2, new Vector4(0f, m_SunFlares.sunFlaresGhosts2Size.value, m_SunFlares.sunFlaresGhosts2Offset.value, m_SunFlares.sunFlaresGhosts2Brightness.value));
				material.SetVector(ShaderConstants._Ghosts3, new Vector4(0f, m_SunFlares.sunFlaresGhosts3Size.value, m_SunFlares.sunFlaresGhosts3Offset.value, m_SunFlares.sunFlaresGhosts3Brightness.value));
				material.SetVector(ShaderConstants._Ghosts4, new Vector4(0f, m_SunFlares.sunFlaresGhosts4Size.value, m_SunFlares.sunFlaresGhosts4Offset.value, m_SunFlares.sunFlaresGhosts4Brightness.value));
				material.SetVector(ShaderConstants._Ghosts5, new Vector4(0f, m_SunFlares.sunFlaresGhosts5Size.value, m_SunFlares.sunFlaresGhosts5Offset.value, m_SunFlares.sunFlaresGhosts5Brightness.value));
				material.SetVector(ShaderConstants._Ghosts6, new Vector4(0f, m_SunFlares.sunFlaresGhosts6Size.value, m_SunFlares.sunFlaresGhosts6Offset.value, m_SunFlares.sunFlaresGhosts6Brightness.value));
				material.SetVector(ShaderConstants._Ghosts7, new Vector4(0f, m_SunFlares.sunFlaresGhosts7Size.value, m_SunFlares.sunFlaresGhosts7Offset.value, m_SunFlares.sunFlaresGhosts7Brightness.value));
				material.SetColor(ShaderConstants._GhostsTint1, m_SunFlares.sunFlaresGhosts1Color.value);
				material.SetColor(ShaderConstants._GhostsTint2, m_SunFlares.sunFlaresGhosts2Color.value);
				material.SetColor(ShaderConstants._GhostsTint3, m_SunFlares.sunFlaresGhosts3Color.value);
				material.SetColor(ShaderConstants._GhostsTint4, m_SunFlares.sunFlaresGhosts4Color.value);
				material.SetColor(ShaderConstants._GhostsTint5, m_SunFlares.sunFlaresGhosts5Color.value);
				material.SetColor(ShaderConstants._GhostsTint6, m_SunFlares.sunFlaresGhosts6Color.value);
				material.SetColor(ShaderConstants._GhostsTint7, m_SunFlares.sunFlaresGhosts7Color.value);
				material.SetVector(ShaderConstants._Halo, new Vector3(m_SunFlares.sunFlaresHaloOffset.value, m_SunFlares.sunFlaresHaloAmplitude.value, m_SunFlares.sunFlaresHaloIntensity.value * 100f));
				material.SetFloat(ShaderConstants._OcclusionDepth, (!m_SunFlares.sunFlaresUseLayerMask.value) ? 1 : 0);
				material.SetTexture(ShaderConstants._FlareTex, m_Data.textures.flareTex);
			}
			else
			{
				material.SetVector(ShaderConstants._SunData, new Vector4(0f, 0f, 0f, 1f));
			}
		}
		else
		{
			material.SetVector(ShaderConstants._SunData, new Vector4(0f, 0f, 0f, 1f));
		}
	}

	private void SetupSharpen(in CameraData cameraData, Material material)
	{
		if (m_Sharpen.IsActive())
		{
			material.SetVector(ShaderConstants._SharpenParam0, new Vector4(m_Sharpen.sharpenIntensity.value, (m_Sharpen.sharpenMinMaxDepth.value.x + m_Sharpen.sharpenMinMaxDepth.value.y) * 0.5f, Mathf.Abs(m_Sharpen.sharpenMinMaxDepth.value.y - m_Sharpen.sharpenMinMaxDepth.value.x) * 0.5f));
			float num = m_Sharpen.sharpenIntensity.value;
			float value = m_Sharpen.sharpenMotionSensibility.value;
			if (value > 0f)
			{
				Camera camera = cameraData.camera;
				Vector3 forward = camera.transform.forward;
				Vector3 position = camera.transform.position;
				float num2 = Vector3.Angle(camPrevForward, forward) * value;
				float num3 = (position - camPrevPos).sqrMagnitude * 10f * value;
				float num4 = num2 + num3;
				if (num4 > 0.1f)
				{
					camPrevForward = forward;
					camPrevPos = position;
					if (num4 > value)
					{
						num4 = value;
					}
					currSens += num4;
					float min = num * value * 0.75f;
					float max = num * (1f + value) * 0.5f;
					currSens = Mathf.Clamp(currSens, min, max);
				}
				else
				{
					currSens *= 0.75f;
				}
				num = Mathf.Clamp(num - currSens, 0f, num);
			}
			material.SetVector(ShaderConstants._SharpenParam1, new Vector4(num, m_Sharpen.sharpenDepthThreshold.value + 1E-06f, m_Sharpen.sharpenClamp.value, m_Sharpen.sharpenRelaxation.value));
		}
		else
		{
			material.SetVector(ShaderConstants._SharpenParam0, new Vector4(0f, 0f, 0f, 1f));
		}
	}

	private void SetupPurkinje(Material material)
	{
		if (m_PurkinjeShift.IsActive())
		{
			material.SetVector(value: new Vector4(1f, m_PurkinjeShift.purkinjeAmount.value, m_PurkinjeShift.purkinjeLuminanceThreshold.value, 1f), nameID: ShaderConstants._Purkinje);
			return;
		}
		material.SetVector(ShaderConstants._Purkinje, new Vector4(0f, 0f, 0f, 1f));
	}

	private void DoCrack(Camera camera, CommandBuffer cmd, int source, int destination, Rect pixelRect)
	{
		Material crack = m_Materials.crack;
		_ = (RenderTargetIdentifier)source;
		Texture value = ((m_Crack.normal.value == null) ? Texture2D.blackTexture : m_Crack.normal.value);
		crack.SetTexture(ShaderConstants._Crack_NormalMap, value);
		crack.SetVector(ShaderConstants._Crack_Strength_Threshold_Cutoff, new Vector4(m_Crack.strength.value, m_Crack.threshold.value, m_Crack.cutoff.value, 1f));
		cmd.Blit(source, BlitDstDiscardContent(cmd, destination), crack, 0);
	}

	private void SetupCloudShadow(CommandBuffer cmd, ref RenderingData renderData, Material material)
	{
		if (m_CloudShadow.IsActive() && material != null)
		{
			cmd.SetGlobalTexture(ShaderConstants._CloudTexture, m_CloudShadow.cloudTexture.value);
			material.SetFloat(ShaderConstants._CloudPower, m_CloudShadow.cloudPower.value);
			material.SetVector(ShaderConstants._CloudColor, m_CloudShadow.cloudColor.value);
			material.SetVector(ShaderConstants._CloudSpeedAndTilling, new Vector4(m_CloudShadow.cloudSpeed.value.x, m_CloudShadow.cloudSpeed.value.y, m_CloudShadow.cloudTiling.value.x, m_CloudShadow.cloudTiling.value.y));
			material.SetVector(ShaderConstants._CloudNoise, new Vector4(m_CloudShadow.cloudContrast.value, m_CloudShadow.uvEffect.value, m_CloudShadow.noiseDis.value, m_CloudShadow.noiseScale.value));
			bool flag = m_CloudShadow.enableCloudMask.value && m_CloudShadow.cloudMaskTex.value != null;
			material.SetTexture(ShaderConstants._CloudMaskTexture, m_CloudShadow.cloudMaskTex.value);
			material.SetFloat(ShaderConstants._EnableCloudMask, flag ? 1f : 0f);
			material.SetVector(value: new Vector4(m_CloudShadow.cloudMaskTiling.value.x, m_CloudShadow.cloudMaskTiling.value.y, m_CloudShadow.cloudMaskOffset.value.x, m_CloudShadow.cloudMaskOffset.value.y) * 0.01f, nameID: ShaderConstants._CloudMaskTillingOffset);
			Matrix4x4 worldToCameraMatrix = renderData.cameraData.camera.worldToCameraMatrix;
			Matrix4x4 matrix4x = GL.GetGPUProjectionMatrix(renderData.cameraData.camera.projectionMatrix, renderIntoTexture: true) * worldToCameraMatrix;
			material.SetMatrix(ShaderConstants._SceneCamInvViewProjMatrix, matrix4x.inverse);
		}
		else
		{
			material.SetFloat(ShaderConstants._CloudPower, 0f);
		}
	}

	private void SetupFullScreenBG(CommandBuffer cmd, ref RenderingData renderingData, Material material)
	{
		if (m_FullScreenBG.IsActive() && material != null)
		{
			cmd.SetGlobalTexture(ShaderConstants._FullScreenBgTex, m_FullScreenBG.maintexture.value);
			material.SetVector(ShaderConstants._FullScreenParams, new Vector4(m_FullScreenBG.depth.value, 0f, 0f, 0f));
			material.EnableKeyword(ShaderKeywordStrings.FullScreenBG);
		}
		else
		{
			material.DisableKeyword(ShaderKeywordStrings.FullScreenBG);
		}
	}

	private void SetupFadingEdge(Material material, bool isSceneViewCamera)
	{
		if (m_FadingEdge.IsActive() && material != null)
		{
			float x = 0f;
			float y = 0f;
			if (!isSceneViewCamera)
			{
				x = m_FadingEdge.maximumIntensity.value;
				y = m_FadingEdge.length.value;
			}
			float value = m_FadingEdge.curvation.value;
			Color value2 = m_FadingEdge.color.value;
			Vector4 value3 = new Vector4(x, y, value, 0f);
			Color value4 = value2;
			material.SetVector(ShaderConstants._FadingEdgeParams1, value3);
			material.SetColor(ShaderConstants._FadingEdgeParams2, value4);
		}
	}

	private void EnsureRenderTexture(ref RenderTexture rt, RenderTextureDescriptor descriptor, string RTName)
	{
		if (rt == null || rt.width != descriptor.width || rt.height != descriptor.height)
		{
			if (rt != null)
			{
				rt.Release();
			}
			RenderTextureDescriptor desc = descriptor;
			desc.depthBufferBits = 0;
			desc.msaaSamples = 1;
			rt = RenderTexture.GetTemporary(desc);
			rt.name = RTName;
			if (!rt.IsCreated())
			{
				rt.Create();
			}
		}
	}

	private void SetupTemporalAntiAliasing(CommandBuffer cmd, int source, int destination)
	{
		Material temporalAntiAliasing = m_Materials.temporalAntiAliasing;
		switch (m_TemporalAntiAliasing.TAAQuality.value)
		{
		case TAAQualityEnum.High:
			temporalAntiAliasing.EnableKeyword(ShaderKeywordStrings.TAAHighQuality);
			temporalAntiAliasing.DisableKeyword(ShaderKeywordStrings.TAAMediumQuality);
			break;
		case TAAQualityEnum.Medium:
			temporalAntiAliasing.EnableKeyword(ShaderKeywordStrings.TAAMediumQuality);
			temporalAntiAliasing.DisableKeyword(ShaderKeywordStrings.TAAHighQuality);
			break;
		default:
			temporalAntiAliasing.DisableKeyword(ShaderKeywordStrings.TAAHighQuality);
			temporalAntiAliasing.DisableKeyword(ShaderKeywordStrings.TAAMediumQuality);
			break;
		}
		RenderTextureDescriptor descriptor = m_Descriptor;
		descriptor.depthBufferBits = 0;
		descriptor.msaaSamples = 1;
		descriptor.graphicsFormat = GraphicsFormat.R16_SFloat;
		EnsureRenderTexture(ref m_HistoryBuffers[0], m_Descriptor, "HistoryBuffers0");
		EnsureRenderTexture(ref m_HistoryBuffers[1], m_Descriptor, "HistoryBuffers1");
		EnsureRenderTexture(ref m_HistoryBuffers[2], descriptor, "HistoryBuffers2");
		EnsureRenderTexture(ref m_HistoryBuffers[3], descriptor, "HistoryBuffers3");
		temporalAntiAliasing.SetVector(value: new Vector4(m_Descriptor.width, m_Descriptor.height, 1f / (float)m_Descriptor.width, 1f / (float)m_Descriptor.height), nameID: ShaderConstants._TAATextureSize);
		temporalAntiAliasing.SetFloat(ShaderConstants._TAASharpen, m_TemporalAntiAliasing.sharpen.value);
		if (m_SupportMotionVector)
		{
			cmd.EnableShaderKeyword(ShaderKeywordStrings.MotionVector);
		}
		else
		{
			cmd.DisableShaderKeyword(ShaderKeywordStrings.MotionVector);
		}
		if (m_TemporalAntiAliasing.enableAlpha.value)
		{
			temporalAntiAliasing.EnableKeyword(ShaderKeywordStrings.TAAEnableAlpha);
		}
		else
		{
			temporalAntiAliasing.DisableKeyword(ShaderKeywordStrings.TAAEnableAlpha);
		}
		RenderTexture tex = m_HistoryBuffers[1 - m_AccumIndex];
		RenderTexture renderTexture = m_HistoryBuffers[m_AccumIndex];
		RenderTexture tex2 = m_HistoryBuffers[3 - m_AccumIndex];
		RenderTexture renderTexture2 = m_HistoryBuffers[2 + m_AccumIndex];
		RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(tex);
		new RenderTargetIdentifier(renderTexture);
		RenderTargetIdentifier renderTargetIdentifier2 = new RenderTargetIdentifier(tex2);
		new RenderTargetIdentifier(renderTexture2);
		cmd.SetGlobalTexture(ShaderConstants._TAAHistoryBuffer, renderTexture);
		cmd.SetGlobalTexture(ShaderConstants._TAAHistoryLuminance, renderTexture2);
		RenderTextureDescriptor descriptor2 = m_Descriptor;
		descriptor2.depthBufferBits = 16;
		descriptor2.msaaSamples = 1;
		descriptor2.colorFormat = RenderTextureFormat.Depth;
		cmd.GetTemporaryRT(ShaderConstants._TempDepth, descriptor2);
		descriptor2.depthBufferBits = 0;
		descriptor2.graphicsFormat = GraphicsFormat.R16_SFloat;
		int nameID = Shader.PropertyToID("_HistoryDepthTexture");
		RenderTargetIdentifier dest = new RenderTargetIdentifier(nameID);
		cmd.GetTemporaryRT(nameID, descriptor2);
		cmd.SetRenderTarget(new RenderTargetIdentifier[2] { renderTargetIdentifier, renderTargetIdentifier2 }, new RenderTargetIdentifier(ShaderConstants._TempDepth));
		cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, temporalAntiAliasing, 0, 0);
		cmd.Blit(source, dest, temporalAntiAliasing, 1, 0);
		cmd.Blit(renderTargetIdentifier, destination);
		cmd.ReleaseTemporaryRT(ShaderConstants._TempDepth);
		cmd.ReleaseTemporaryRT(nameID);
		cmd.SetGlobalTexture(ShaderConstants._TAALuminanceTexture, renderTargetIdentifier2);
		m_AccumIndex = 1 - m_AccumIndex;
	}

	private void SetupScanLineEx(CommandBuffer cmd, int source, int dest)
	{
		Material scanLineEx = m_Materials.scanLineEx;
		cmd.SetRenderTarget(m_ScanLineEx.TempScanLineExRTIdentifier);
		cmd.SetGlobalTexture(ShaderConstants._BlitTex, source);
		if (m_ScanLineEx.mode == ScanLineExMode.Box)
		{
			scanLineEx.EnableKeyword(ShaderKeywordStrings.BOX_SCAN_LINE);
			scanLineEx.DisableKeyword(ShaderKeywordStrings.RADIAL_SCAN_LINE);
		}
		else if (m_ScanLineEx.mode == ScanLineExMode.Radial)
		{
			scanLineEx.DisableKeyword(ShaderKeywordStrings.BOX_SCAN_LINE);
			scanLineEx.EnableKeyword(ShaderKeywordStrings.RADIAL_SCAN_LINE);
		}
		scanLineEx.SetMatrix(ShaderConstants._WorldToScanLineExObjectMatrix, m_ScanLineEx.worldToScanLineExObjectMatrix.value);
		scanLineEx.SetFloat(ShaderConstants._ScanRange, m_ScanLineEx.scanRange.value);
		scanLineEx.SetColor(ShaderConstants._ScanLineColor, m_ScanLineEx.scanLineColor.value);
		scanLineEx.SetFloat(ShaderConstants._MaxScanRange, m_ScanLineEx.maxScanRange.value);
		scanLineEx.SetFloat(ShaderConstants._ScanFadeExponent, m_ScanLineEx.scanFadeExponent.value);
		scanLineEx.SetFloat(ShaderConstants._GroundLineSoftness, m_ScanLineEx.groundLineSoftness.value);
		scanLineEx.SetFloat(ShaderConstants._GroundLineTiling, m_ScanLineEx.groundLineTiling.value);
		scanLineEx.SetFloat(ShaderConstants._GroundLineFineness, m_ScanLineEx.groundLineFineness.value);
		scanLineEx.SetColor(ShaderConstants._GroundLineColor, m_ScanLineEx.groundLineColor.value);
		scanLineEx.SetVector(ShaderConstants._GroundLineOffset, m_ScanLineEx.groundLineOffset.value);
		scanLineEx.SetFloat(ShaderConstants._ChromaticIntensity, m_ScanLineEx.chromaticIntensity.value);
		scanLineEx.SetFloat(ShaderConstants._RadialScanLineWidth, m_ScanLineEx.radialScanLineWidth.value);
		cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, scanLineEx, 0, 0);
		cmd.Blit(m_ScanLineEx.TempScanLineExRTIdentifier, dest, m_Materials.scanLineEx, 1);
	}

	private void SetupFogOfWar(CommandBuffer cmd, Material uber)
	{
		bool renderSceneFogOfWar = m_FogOfWar.renderSceneFogOfWar;
		if ((m_FogOfWar.fowMaskTexture != null) & renderSceneFogOfWar)
		{
			uber.SetFloat(ShaderConstants._FOWEnabled, 1f);
			uber.SetColor(ShaderConstants._FOWFogColor, m_FogOfWar.fogColor);
			uber.SetVector(ShaderConstants._FOWMapParams, m_FogOfWar.mapParams);
		}
		else
		{
			uber.SetFloat(ShaderConstants._FOWEnabled, 0f);
		}
	}

	private Vector4 GetTextureSizeParams(Vector2Int size)
	{
		return new Vector4(size.x, size.y, 1f / (float)size.x, 1f / (float)size.y);
	}

	private void DoKawaseSample(CommandBuffer cmd, RenderTargetIdentifier sourceid, RenderTargetIdentifier targetid, Vector2Int targetSize, float offset, bool downSample, Material material)
	{
		if ((bool)material)
		{
			int pass = (downSample ? 2 : 3);
			cmd.SetGlobalVector(ShaderConstants._KawaseBlur_TargetSize, GetTextureSizeParams(targetSize));
			cmd.SetGlobalFloat(ShaderConstants._KawaseBlur_Offset, offset);
			cmd.SetGlobalFloat(ShaderConstants._KawaseBlur_ColorThreshold, m_SceneGaussianBlur.colorThreshold.value);
			cmd.Blit(sourceid, targetid, material, pass);
		}
	}

	private void DoKawaseLinear(CommandBuffer cmd, RenderTargetIdentifier sourceid, RenderTargetIdentifier originalid, RenderTargetIdentifier targetid, Vector2Int targetSize, float offset, Material material)
	{
		if ((bool)material)
		{
			int pass = 4;
			cmd.SetGlobalVector(ShaderConstants._KawaseBlur_TargetSize, GetTextureSizeParams(targetSize));
			cmd.SetGlobalFloat(ShaderConstants._KawaseBlur_Offset, offset);
			cmd.SetGlobalTexture(ShaderConstants._KawaseBlur_OriginalTex, originalid);
			cmd.Blit(sourceid, targetid, material, pass);
		}
	}

	private void DoSceneKawaseBlurConsole(CommandBuffer cmd, CameraData cameraData, int source, int destination)
	{
		Material sceneGaussianBlur = m_Materials.sceneGaussianBlur;
		List<int> list = new List<int>();
		List<Vector2Int> list2 = new List<Vector2Int>();
		RenderTextureDescriptor descriptor = m_Descriptor;
		descriptor.msaaSamples = 1;
		descriptor.depthBufferBits = 0;
		Vector2Int vector2Int = new Vector2Int(descriptor.width, descriptor.height);
		list.Add(destination);
		list2.Add(vector2Int);
		float num = Mathf.Log(m_SceneGaussianBlur.GetRadius() * cameraData.renderScale + 1f) / 0.6931472f;
		int num2 = Mathf.FloorToInt(num);
		float offset = num - (float)num2;
		Vector2Int vector2Int2 = vector2Int;
		int num3 = source;
		for (int i = 0; i <= num2; i++)
		{
			int num4 = Shader.PropertyToID("_KawaseRT" + i);
			Vector2Int vector2Int3 = new Vector2Int((vector2Int2.x + 1) / 2, (vector2Int2.y + 1) / 2);
			descriptor.width = vector2Int3.x;
			descriptor.height = vector2Int3.y;
			cmd.GetTemporaryRT(num4, descriptor);
			list.Add(num4);
			list2.Add(vector2Int3);
			DoKawaseSample(cmd, num3, num4, vector2Int3, 1f, downSample: true, sceneGaussianBlur);
			vector2Int2 = vector2Int3;
			num3 = num4;
		}
		if (num2 > 0)
		{
			int num5 = Shader.PropertyToID("_KawaseRT" + (num2 + 1));
			Vector2Int vector2Int4 = list2.get_Item(num2);
			descriptor.width = vector2Int4.x;
			descriptor.height = vector2Int4.y;
			cmd.GetTemporaryRT(num5, descriptor);
			for (int num6 = num2 + 1; num6 >= 1; num6--)
			{
				int num7 = list.get_Item(num6);
				list2.get_Item(num6);
				int num8 = ((num6 == num2 + 1) ? num5 : list.get_Item(num6 - 1));
				Vector2Int targetSize = list2.get_Item(num6 - 1);
				if (num6 == num2 + 1)
				{
					DoKawaseLinear(cmd, num7, list.get_Item(num6 - 1), num5, targetSize, offset, sceneGaussianBlur);
					int value = num5;
					num5 = list.get_Item(num6 - 1);
					list.set_Item(num6 - 1, value);
				}
				else
				{
					DoKawaseSample(cmd, num7, num8, targetSize, 1f, downSample: false, sceneGaussianBlur);
				}
				cmd.ReleaseTemporaryRT(num7);
			}
			cmd.ReleaseTemporaryRT(num5);
		}
		else
		{
			DoKawaseLinear(cmd, list.get_Item(num2 + 1), source, destination, vector2Int, offset, sceneGaussianBlur);
		}
	}

	private void SetupLightShaft(Camera camera, CommandBuffer cmd, int source)
	{
		if (!m_LightShaft.IsActive())
		{
			return;
		}
		Vector3 forward = RenderSettings.sun.transform.forward;
		Vector3 position = camera.transform.position + forward * 10000f;
		Vector3 vector = camera.WorldToViewportPoint(position);
		if ((double)vector.x < -0.5 || (double)vector.x > 1.5 || (double)vector.y < -0.5 || (double)vector.y > 1.5 || vector.z >= 0f)
		{
			return;
		}
		using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.LightShaftBloom)))
		{
			int width = m_Descriptor.width >> m_LightShaft.downscale.value;
			int height = m_Descriptor.height >> m_LightShaft.downscale.value;
			Vector4 value = new Vector4(vector.x, vector.y, vector.z, 1f);
			Vector4 value2 = new Vector4(m_LightShaft.tint.value.r, m_LightShaft.tint.value.g, m_LightShaft.tint.value.b, m_LightShaft.threshold.value);
			Vector4 value3 = new Vector4(m_LightShaft.depthrange.value, m_LightShaft.intensity.value, 1f, m_LightShaft.maxbrightness.value);
			Vector4 value4 = new Vector4(m_LightShaft.sampleCount.value, 0.5f, 0f, m_LightShaft.PassBase.value);
			Material lightShaft = m_Materials.lightShaft;
			lightShaft.SetVector(ShaderConstants._LightShaftParams1, value);
			lightShaft.SetVector(ShaderConstants._LightShaftParams2, value2);
			lightShaft.SetVector(ShaderConstants._LightShaftParams3, value3);
			RenderTextureDescriptor descriptor = m_Descriptor;
			descriptor.width = width;
			descriptor.height = height;
			descriptor.depthBufferBits = 0;
			descriptor.msaaSamples = 1;
			for (int i = 0; i < 2; i++)
			{
				cmd.GetTemporaryRT(ShaderConstants._LightShafts[i], descriptor, FilterMode.Bilinear);
			}
			cmd.Blit(source, ShaderConstants._LightShafts[0], lightShaft, 0);
			int j;
			for (j = 0; j < 3; j++)
			{
				value4.y = (float)j * m_LightShaft.PassDistance.value;
				value4.z = j;
				cmd.SetGlobalVector(ShaderConstants._LightShaftParams4, value4);
				cmd.Blit(ShaderConstants._LightShafts[j % 2], ShaderConstants._LightShafts[(j + 1) % 2], lightShaft, 1);
			}
			cmd.SetGlobalTexture(ShaderConstants._LightShaft_Texture, ShaderConstants._LightShafts[j % 2]);
			cmd.Blit(ShaderConstants._LightShafts[j % 2], source, lightShaft, 2);
		}
	}

	private void SetupRollback(Material material)
	{
		if (m_RollbackEffect.IsActive())
		{
			Vector3 vector = m_RollbackEffect.intensity.value.x * new Vector3(1f, m_RollbackEffect.intensity.value.y, m_RollbackEffect.intensity.value.z);
			material.SetVector(ShaderConstants._RollbackIntensity, vector);
			material.SetTexture(ShaderConstants._RollbackTexture, (m_RollbackEffect.texture.value == null) ? Texture2D.grayTexture : m_RollbackEffect.texture.value);
			material.SetVector(ShaderConstants._RollbackTexture_ST, m_RollbackEffect.textureTiling.value);
			material.SetVector(ShaderConstants._RollbackPanner, m_RollbackEffect.texturePanner.value);
		}
		else
		{
			material.SetVector(ShaderConstants._RollbackIntensity, Vector4.zero);
		}
	}

	private void SetupComicRadialLine(Material material)
	{
		material.SetVector(ShaderConstants._Desaturate_Params, new Vector4(m_ComicLine.DesaturateMin.value, m_ComicLine.DesaturateMax.value, 0f, m_ComicLine.DesaturateIntensity.value));
		material.SetVector(ShaderConstants._DesaturateColor1, m_ComicLine.color1.value);
		material.SetVector(ShaderConstants._DesaturateColor2, m_ComicLine.color2.value);
		material.SetVector(ShaderConstants._ComicRadialLineParams1, new Vector4(m_ComicLine.centerU.value, m_ComicLine.centerV.value, m_ComicLine.lineTilingU.value, m_ComicLine.lineTilingV.value));
		material.SetVector(ShaderConstants._ComicRadialLineParams2, new Vector4(m_ComicLine.lineColorScale.value, m_ComicLine.lineUVScale.value, m_ComicLine.lineFalloff.value, m_ComicLine.LineIntensity.value));
	}

	private void SetupCRTScanline(Material material)
	{
		material.SetVector(ShaderConstants._CRTEffectParams, new Vector4(m_CRTScanline.lineWidth.value, m_CRTScanline.aberration.value, 0f, m_CRTScanline.intensity.value));
	}

	private void SetupBarrelDistortion(Material material)
	{
		if (m_BarrelDistortion.IsActive())
		{
			material.EnableKeyword(ShaderKeywordStrings.BarrelDistortion);
			material.SetFloat(ShaderConstants._BarrelDistortion_Intensity, m_BarrelDistortion.intensity.value);
			material.SetVector(value: new Vector4(m_BarrelDistortion.k1.value, m_BarrelDistortion.k2.value, m_BarrelDistortion.k3.value, m_BarrelDistortion.keepWidth.value), nameID: ShaderConstants._BarrelDistortion_Params);
		}
		else
		{
			material.DisableKeyword(ShaderKeywordStrings.BarrelDistortion);
		}
	}

	private void SetupSplitScreen(Material material)
	{
		if (!m_SplitScreen.IsActive())
		{
			material.SetFloat(ShaderConstants._SplitScreenIntensity, 0f);
			return;
		}
		material.EnableKeyword(ShaderKeywordStrings.RARELY_USE_VARIENT);
		float num = Mathf.Clamp01(m_SplitScreen.intensity.value);
		material.SetFloat(ShaderConstants._SplitScreenIntensity, num);
		Vector2 vector = Vector2.Lerp(k_DefaultLeftCenter, m_SplitScreen.leftCenter.value, num);
		Vector2 vector2 = Vector2.Lerp(k_DefaultRightCenter, m_SplitScreen.rightCenter.value, num);
		float num2 = Mathf.Lerp(1f, Mathf.Max(1f, m_SplitScreen.leftZoom.value), num);
		float num3 = Mathf.Lerp(1f, Mathf.Max(1f, m_SplitScreen.rightZoom.value), num);
		material.SetVector(ShaderConstants._SplitScreenLeft, new Vector4(vector.x, vector.y, 1f / num2, 0f));
		material.SetVector(ShaderConstants._SplitScreenRight, new Vector4(vector2.x, vector2.y, 1f / num3, 0f));
		float f = Mathf.Clamp(m_SplitScreen.angle.value, -89f, 89f) * ((float)Math.PI / 180f);
		material.SetVector(ShaderConstants._SplitScreenLine, new Vector4(Mathf.Cos(f), Mathf.Sin(f), m_SplitScreen.splitPosition.value.x, m_SplitScreen.splitPosition.value.y));
		float num4 = Mathf.Max(0f, m_SplitScreen.lineWidth.value) * 0.5f * num;
		material.SetVector(ShaderConstants._SplitScreenEdge, new Vector4(num4, Mathf.Max(0f, m_SplitScreen.feather.value), 0f, 0f));
		Color linear = m_SplitScreen.lineColor.value.linear;
		linear.a = ((num4 > 0f) ? (linear.a * num) : 0f);
		material.SetColor(ShaderConstants._SplitScreenEdgeColor, linear);
	}

	private void RenderFinalPass(CommandBuffer cmd, ref RenderingData renderingData)
	{
		ref CameraData cameraData = ref renderingData.cameraData;
		bool isCaptureRequested = IsCaptureRequested;
		if (isCaptureRequested && (_PostProcessResultRT == null || _PostProcessResultRT.width != cameraData.pixelWidth || _PostProcessResultRT.height != cameraData.pixelHeight))
		{
			if (_PostProcessResultRT != null)
			{
				_PostProcessResultRT.Release();
			}
			_PostProcessResultRT = new RenderTexture(cameraData.pixelWidth, cameraData.pixelHeight, 0, RenderTextureFormat.Default, RenderTextureReadWrite.sRGB);
			_PostProcessResultRT.name = "_PostProcessResultTexture";
			_PostProcessResultRT.Create();
		}
		bool tempTargetUsed = false;
		bool tempTarget2Used = false;
		int source = m_ColorSource.id;
		int destination = -1;
		cmd.SetGlobalTexture(ShaderConstants._CameraColorTexture, m_ColorSource.Identifier());
		if (m_Crack.IsActive() && !cameraData.isSceneViewCamera)
		{
			using (new ProfilingScope(cmd, ProfilingSampler.Get(URPProfileId.Crack)))
			{
				DoCrack(cameraData.camera, cmd, GetSource(), GetDestination(), cameraData.pixelRect);
				Swap();
			}
		}
		Material finalPass = m_Materials.finalPass;
		finalPass.shaderKeywords = null;
		if (cameraData.antialiasing == AntialiasingMode.FastApproximateAntialiasing)
		{
			switch (cameraData.fxaaQuality)
			{
			case FXAAQuality.Low:
				finalPass.EnableKeyword(ShaderKeywordStrings.FxaaLQ);
				break;
			case FXAAQuality.Medium:
				finalPass.EnableKeyword(ShaderKeywordStrings.FxaaMQ);
				break;
			case FXAAQuality.High:
				finalPass.EnableKeyword(ShaderKeywordStrings.FxaaHQ);
				break;
			}
		}
		SetupGrain(in cameraData, finalPass);
		SetupDithering(in cameraData, finalPass);
		SetupBarrelDistortion(finalPass);
		SetupSplitScreen(finalPass);
		if (RequireSRGBConversionBlitToBackBuffer(cameraData) && m_EnableSRGBConversionIfNeeded)
		{
			finalPass.EnableKeyword(ShaderKeywordStrings.LinearToSRGBConversion);
		}
		cmd.SetGlobalTexture(ShaderConstants._BlitTex, GetSource());
		RenderBufferLoadAction colorLoadAction = (cameraData.isDefaultViewport ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load);
		if (m_FSR.IsActive())
		{
			if (cameraData.antialiasing == AntialiasingMode.FastApproximateAntialiasing)
			{
				cmd.SetRenderTarget(new RenderTargetIdentifier(GetDestination()), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
				cmd.ClearRenderTarget(clearDepth: true, clearColor: false, Color.black);
				cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, finalPass, 0, 2);
				Swap();
			}
			bool flag = m_FSR.mode == FSRQualityMode.High;
			bool flag2 = m_FSR.mode == FSRQualityMode.Medium;
			RenderTargetIdentifier renderTargetIdentifier = GetDestination();
			Vector4 vector = new Vector4(cameraData.cameraTargetDescriptor.width, cameraData.cameraTargetDescriptor.height, cameraData.cameraTargetDescriptor.width, cameraData.cameraTargetDescriptor.height);
			RenderTextureDescriptor descriptor = m_Descriptor;
			if (flag)
			{
				descriptor.msaaSamples = 1;
				descriptor.depthBufferBits = 0;
				descriptor.width = cameraData.pixelWidth;
				descriptor.height = cameraData.pixelHeight;
				cmd.GetTemporaryRT(ShaderConstants._UpscaledTexture, descriptor, FilterMode.Point);
				renderTargetIdentifier = ShaderConstants._UpscaledTexture;
				vector = new Vector4(cameraData.cameraTargetDescriptor.width, cameraData.cameraTargetDescriptor.height, cameraData.pixelWidth, cameraData.pixelHeight);
			}
			if (flag | flag2)
			{
				cmd.SetRenderTarget(renderTargetIdentifier, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
				cmd.ClearRenderTarget(clearDepth: true, clearColor: false, Color.black);
				cmd.SetGlobalVector(ShaderConstants._FsrEasuSourceSize, new Vector4(descriptor.width, descriptor.height, 1f / (float)descriptor.width, 1f / (float)descriptor.height));
				cmd.SetGlobalTexture(ShaderConstants._FsrEasuSourceTex, GetSource());
				Vector4 value = default;
				value.x = vector.x / vector.z;
				value.y = vector.y / vector.w;
				value.z = 0.5f * vector.x / vector.z - 0.5f;
				value.w = 0.5f * vector.y / vector.w - 0.5f;
				Vector4 value2 = default;
				value2.x = 1f / vector.x;
				value2.y = 1f / vector.y;
				value2.z = 1f / vector.x;
				value2.w = -1f / vector.y;
				Vector4 value3 = default;
				value3.x = -1f / vector.x;
				value3.y = 2f / vector.y;
				value3.z = 1f / vector.x;
				value3.w = 2f / vector.y;
				Vector4 value4 = default;
				value4.x = 0f / vector.x;
				value4.y = 4f / vector.y;
				value4.z = 0f;
				value4.w = 0f;
				cmd.SetGlobalVector(ShaderConstants._FsrEasuConstants0, value);
				cmd.SetGlobalVector(ShaderConstants._FsrEasuConstants1, value2);
				cmd.SetGlobalVector(ShaderConstants._FsrEasuConstants2, value3);
				cmd.SetGlobalVector(ShaderConstants._FsrEasuConstants3, value4);
				cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_Materials.easu, 0, 0);
				if (flag2)
				{
					Swap();
				}
			}
			RenderTargetIdentifier renderTargetIdentifier2 = ((cameraData.targetTexture != null) ? new RenderTargetIdentifier(cameraData.targetTexture) : m_DepthDestination.Identifier());
			RenderTargetIdentifier depth = ((cameraData.targetTexture != null) ? new RenderTargetIdentifier(cameraData.targetTexture) : m_DepthDestination.Identifier());
			RenderTargetIdentifier renderTargetIdentifier3 = (isCaptureRequested ? new RenderTargetIdentifier(_PostProcessResultRT) : renderTargetIdentifier2);
			float num = 0.75f;
			ushort num2 = Mathf.FloatToHalf(num);
			float y = BitConverter.ToSingle(BitConverter.GetBytes(num2 | (num2 << 16)), 0);
			Vector4 value5 = default;
			value5.x = num;
			value5.y = y;
			value5.z = 0f;
			value5.w = 0f;
			cmd.SetGlobalVector(ShaderConstants._FsrRcasConstants, value5);
			if (flag)
			{
				finalPass.EnableKeyword("_RCAS");
				if (isCaptureRequested)
				{
					cmd.SetRenderTarget(renderTargetIdentifier3, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
				}
				else
				{
					cmd.SetRenderTarget(renderTargetIdentifier3, colorLoadAction, RenderBufferStoreAction.Store, depth, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
				}
				cmd.SetGlobalTexture((renderer as ForwardRenderer).ColorTexture.id, renderTargetIdentifier);
				cmd.ClearRenderTarget(clearDepth: true, clearColor: false, Color.black);
				cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
				cmd.SetViewport(cameraData.pixelRect);
				if (!cameraData.requiresDepthTextureForSucceedingOperation)
				{
					cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, finalPass, 0, 0);
				}
				else
				{
					cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, finalPass, 0, 1);
				}
				if (isCaptureRequested)
				{
					cmd.Blit(_PostProcessResultRT, renderTargetIdentifier2);
				}
			}
			else
			{
				cmd.SetGlobalTexture((renderer as ForwardRenderer).ColorTexture.id, GetSource());
				cmd.SetRenderTarget(GetDestination(), colorLoadAction, RenderBufferStoreAction.Store, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
				cmd.ClearRenderTarget(clearDepth: true, clearColor: false, Color.black);
				cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, finalPass, 0, 3);
				Swap();
				cmd.SetGlobalTexture((renderer as ForwardRenderer).ColorTexture.id, GetSource());
				if (isCaptureRequested)
				{
					cmd.SetRenderTarget(renderTargetIdentifier3, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
				}
				else
				{
					cmd.SetRenderTarget(renderTargetIdentifier3, colorLoadAction, RenderBufferStoreAction.Store, depth, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
				}
				cmd.ClearRenderTarget(clearDepth: true, clearColor: false, Color.black);
				cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
				cmd.SetViewport(cameraData.pixelRect);
				if (!cameraData.requiresDepthTextureForSucceedingOperation)
				{
					cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, finalPass, 0, 0);
				}
				else
				{
					cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, finalPass, 0, 1);
				}
				if (isCaptureRequested)
				{
					cmd.Blit(_PostProcessResultRT, renderTargetIdentifier2);
				}
			}
			if (flag)
			{
				cmd.ReleaseTemporaryRT(ShaderConstants._UpscaledTexture);
			}
		}
		else
		{
			RenderTargetIdentifier renderTargetIdentifier4 = ((cameraData.targetTexture != null) ? new RenderTargetIdentifier(cameraData.targetTexture) : m_DepthDestination.Identifier());
			RenderTargetIdentifier depth2 = ((cameraData.targetTexture != null) ? new RenderTargetIdentifier(cameraData.targetTexture) : m_DepthDestination.Identifier());
			RenderTargetIdentifier renderTargetIdentifier5 = (isCaptureRequested ? new RenderTargetIdentifier(_PostProcessResultRT) : renderTargetIdentifier4);
			if (renderTargetIdentifier4 == RenderTargetHandle.VirtualColorCameraTarget.Identifier())
			{
				finalPass.EnableKeyword(ShaderKeywordStrings.ForGammaUILinearToSRGBConversion);
			}
			if (isCaptureRequested)
			{
				cmd.SetRenderTarget(renderTargetIdentifier5, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			}
			else
			{
				cmd.SetRenderTarget(renderTargetIdentifier5, colorLoadAction, RenderBufferStoreAction.Store, depth2, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
			}
			cmd.ClearRenderTarget(clearDepth: true, clearColor: false, Color.black);
			cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
			cmd.SetViewport(cameraData.pixelRect);
			if (!cameraData.requiresDepthTextureForSucceedingOperation)
			{
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, finalPass, 0, 0);
			}
			else
			{
				cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, finalPass, 0, 1);
			}
			if (isCaptureRequested)
			{
				cmd.Blit(_PostProcessResultRT, renderTargetIdentifier4);
			}
		}
		cmd.SetViewProjectionMatrices(cameraData.camera.worldToCameraMatrix, cameraData.camera.projectionMatrix);
		if (tempTargetUsed)
		{
			cmd.ReleaseTemporaryRT(ShaderConstants._TempTarget);
		}
		if (tempTarget2Used)
		{
			cmd.ReleaseTemporaryRT(ShaderConstants._TempTarget2);
		}
		int GetDestination()
		{
			if (destination == -1)
			{
				cmd.GetTemporaryRT(ShaderConstants._TempTarget, GetStereoCompatibleDescriptor(), FilterMode.Bilinear);
				destination = ShaderConstants._TempTarget;
				tempTargetUsed = true;
			}
			else if (destination == m_ColorSource.id && m_Descriptor.msaaSamples > 1)
			{
				cmd.GetTemporaryRT(ShaderConstants._TempTarget2, GetStereoCompatibleDescriptor(), FilterMode.Bilinear);
				destination = ShaderConstants._TempTarget2;
				tempTarget2Used = true;
			}
			return destination;
		}
		int GetSource()
		{
			return source;
		}
		void Swap()
		{
			CoreUtils.Swap(ref source, ref destination);
		}
	}
}
