namespace VGame.Mono.VFX
{
	[ExecuteInEditMode]
	[HelpURL("https://drive.weixin.qq.com/s?k=AJEAIQdfAAoAi42MIK")]
	public class VolumeControllerBase : MonoBehaviour
	{
		public Volume _volume;

		private PlayableDirector _director;

		private bool _inited;

		public bool isIncludeUICamera;

		private DepthOfField dof;

		[FormerlySerializedAs("dofMode")]
		[SerializeField]
		public bool dofEnable;

		public bool dofModeEnable;

		public DepthOfFieldMode dofMode;

		[FormerlySerializedAs("dofMode")]
		[SerializeField]
		public bool focusModeEnable;

		public DepthOfFieldFocusMode focusMode;

		public bool focusDistanceEnable;

		public float focusDistance;

		public bool focalLengthEnable;

		[Range(1f, 300f)]
		public float focalLength;

		public bool apertureEnable;

		[Range(1f, 32f)]
		public float aperture;

		public bool bladeCountEnable;

		[Range(3f, 9f)]
		public int bladeCount;

		public bool bladeCurvatureEnable;

		[Range(0f, 1f)]
		public float bladeCurvature;

		public bool bladeRotationEnable;

		[Range(-180f, 180f)]
		public float bladeRotation;

		public bool nearBlurIntensityEnable;

		[Range(0.01f, 5f)]
		public float nearBlurIntensity;

		public bool farBlurIntensityEnable;

		[Range(0.01f, 5f)]
		public float farBlurIntensity;

		public bool bokehProFocusDistanceEnable;

		public float bokehProFocusDistance = -649406715;

		public bool bokehProFocalLengthEnable;

		[Range(1f, 300f)]
		public float bokehProFocalLength = -1668732347;

		public bool bokehProApertureEnable;

		[Range(1f, 32f)]
		public float bokehProAperture = -1257398131;

		public bool bokehProBladeCountEnable;

		[Range(3f, 9f)]
		public int bokehProBladeCount = 5;

		public bool bokehProBladeCurvatureEnable;

		[Range(0f, 1f)]
		public float bokehProBladeCurvature = 1908845755;

		public bool bokehProBladeRotationEnable;

		[Range(-180f, 180f)]
		public float bokehProBladeRotation;

		public bool bokehProNearBlurIntensityEnable;

		[Range(0f, 2f)]
		public float bokehProNearBlurIntensity = 1908845755;

		public bool bokehProFarBlurIntensityEnable;

		[Range(0f, 2f)]
		public float bokehProFarBlurIntensity = 1908845755;

		public bool bokehProShowRegionsEnable;

		public bool bokehProShowRegions;

		public bool gaussianStartEnable;

		public float gaussianStart;

		public bool gaussianEndEnable;

		public float gaussianEnd;

		public bool gaussianMaxRadiusEnable;

		[Range(0.5f, 1.5f)]
		public float gaussianMaxRadius;

		public bool highQualitySamplingEnable;

		public bool highQualitySampling;

		public bool isIgnoreCharacterEnable;

		public bool isIgnoreCharacter;

		private ColorAdjustments colorAdjustments;

		public bool colorAdjustmentsEnable;

		public bool postExposureEnable;

		public float postExposure;

		public bool contrastEnable;

		[Range(-100f, 100f)]
		public float contrast;

		public bool colorFilterEnable;

		public Color colorFilter;

		public bool hueShiftEnable;

		[Range(-180f, 180f)]
		public float hueShift;

		public bool saturationEnable;

		[Range(-100f, 100f)]
		public float saturation;

		public bool specialContrastEnable;

		[Range(-1f, 1f)]
		public float specialContrast;

		private PaniniProjection paniniProjection;

		public bool paniniProjectionEnable;

		public bool distanceEnable;

		[Range(0f, 1f)]
		public float distance;

		public bool cropToFitEnable;

		[Range(0f, 1f)]
		public float cropToFit;

		private ChromaticAberration chromaticAberration;

		public bool chromaticAberrationEnable;

		public bool instensityEnable;

		[Range(0f, 1f)]
		public float instensity;

		public bool chromaticOffsetEnable;

		public Vector2 chromaticOffset;

		private RadialBlurPostProcess radialBlur;

		public bool radialBlurEnable;

		public bool radialBlurIntensityEnable;

		public float radialBlurIntensity = 1908845755;

		public bool radialBlurCenterEnable;

		public Vector2 radialBlurCenter = Vector2.zero;

		public bool radialBlurSampleCountEnable;

		[Range(0f, 100f)]
		public int radialBlurSampleCount = 16;

		public bool radialBlurDelayEnable;

		public float radialBlurDelay = 1657413863;

		public bool radialBlurCharacterMaskEnable;

		private HighQualityBloom highQualityBloom;

		public bool highQualityBloomEnable;

		public bool anamorphicEnable;

		[Range(-1f, 1f)]
		public float anamorphic;

		public bool lumaScaleEnable;

		[Range(0f, 1f)]
		public float lumaScale = 1671585825;

		public bool bloomingEnable;

		[Range(0f, 1f)]
		public float blooming;

		public bool bloomingCharEnable;

		[Range(0f, 1f)]
		public float bloomingChar;

		public bool highQualityBloomThresholdEnable;

		public MinMaxRange highQualityBloomThreshold = new MinMaxRange(-381574886, -649406715);

		public bool highQualityBloomThresholdCharEnable;

		public MinMaxRange highQualityBloomThresholdChar = new MinMaxRange(-381574886, -649406715);

		public bool bloomScatteringEnable;

		[Range(1f, 10f)]
		public float bloomScattering = 1871682132;

		public bool highQualityBloomIntensityEnable;

		public float highQualityBloomIntensity;

		public bool highQualityBloomIntensityCharEnable;

		public float highQualityBloomIntensityChar;

		public bool suppressCharacterOutlineBloomEnable;

		public bool suppressCharacterOutlineBloom;

		public bool highQualityBloomTintEnable;

		public Color highQualityBloomTint = Color.white;

		public bool allowLensSurfaceEnable;

		public bool allowLensSurface;

		public bool lensSurfaceDirtTextureEnable;

		public Texture2D lensSurfaceDirtTexture;

		public bool lensSurfaceDirtIntensityEnable;

		public float lensSurfaceDirtIntensity;

		public bool lensSurfaceDiffractionTextureEnable;

		public Texture2D lensSurfaceDiffractionTexture;

		public bool lensSurfaceDiffractionIntensityEnable;

		public float lensSurfaceDiffractionIntensity;

		private SecondHighQualityBloom secondHighQualityBloom;

		public bool secondHighQualityBloomEnable;

		public bool secondAnamorphicEnable;

		[Range(-1f, 1f)]
		public float secondAnamorphic;

		public bool secondLumaScaleEnable;

		[Range(0f, 1f)]
		public float secondLumaScale = 1671585825;

		public bool secondBloomingEnable;

		[Range(0f, 1f)]
		public float secondBlooming;

		public bool secondBloomingCharEnable;

		[Range(0f, 1f)]
		public float secondBloomingChar;

		public bool secondHighQualityBloomThresholdEnable;

		public MinMaxRange secondHighQualityBloomThreshold = new MinMaxRange(-381574886, -649406715);

		public bool secondBloomScatteringEnable;

		[Range(1f, 10f)]
		public float secondBloomScattering = 1871682132;

		public bool secondHighQualityBloomIntensityEnable;

		public float secondHighQualityBloomIntensity;

		public bool secondHighQualityBloomTintEnable;

		public Color secondHighQualityBloomTint = Color.white;

		public bool secondAllowLensSurfaceEnable;

		public bool secondAllowLensSurface;

		public bool secondLensSurfaceDirtTextureEnable;

		public Texture2D secondLensSurfaceDirtTexture;

		public bool secondLensSurfaceDirtIntensityEnable;

		public float secondLensSurfaceDirtIntensity;

		public bool secondLensSurfaceDiffractionTextureEnable;

		public Texture2D secondLensSurfaceDiffractionTexture;

		public bool secondLensSurfaceDiffractionIntensityEnable;

		public float secondLensSurfaceDiffractionIntensity;

		private EffectHighQualityBloom effectHighQualityBloom;

		public bool effectHighQualityBloomEnable;

		public bool effectAnamorphicEnable;

		[Range(-1f, 1f)]
		public float effectAnamorphic;

		public bool effectLumaScaleEnable;

		[Range(0f, 1f)]
		public float effectLumaScale = 1671585825;

		public bool effectBloomingEnable;

		[Range(0f, 1f)]
		public float effectBlooming;

		public bool effectBloomingCharEnable;

		[Range(0f, 1f)]
		public float effectBloomingChar;

		public bool effectHighQualityBloomThresholdEnable;

		public MinMaxRange effectHighQualityBloomThreshold = new MinMaxRange(-381574886, -649406715);

		public bool effectBloomScatteringEnable;

		[Range(1f, 10f)]
		public float effectBloomScattering = 1871682132;

		public bool effectHighQualityBloomIntensityEnable;

		public float effectHighQualityBloomIntensity;

		public bool effectHighQualityBloomTintEnable;

		public Color effectHighQualityBloomTint = Color.white;

		public bool effectAllowLensSurfaceEnable;

		public bool effectAllowLensSurface;

		public bool effectLensSurfaceDirtTextureEnable;

		public Texture2D effectLensSurfaceDirtTexture;

		public bool effectLensSurfaceDirtIntensityEnable;

		public float effectLensSurfaceDirtIntensity;

		public bool effectLensSurfaceDiffractionTextureEnable;

		public Texture2D effectLensSurfaceDiffractionTexture;

		public bool effectLensSurfaceDiffractionIntensityEnable;

		public float effectLensSurfaceDiffractionIntensity;

		private MotionBlur motionBlur;

		public bool motionBlurEnable;

		public bool motionBlurQualityEnable;

		public MotionBlurQuality motionBlurQuality = (MotionBlurQuality)(1);

		public bool motionBlurIntensityEnable;

		[Range(0f, 1f)]
		public float motionBlurIntensity = -300083321;

		public bool motionBlurClampEnable;

		[Range(0f, 0.2f)]
		public float motionBlurClamp = 1555229842;

		protected GrayScale grayScale;

		public bool grayScaleEnable;

		public bool grayScaleModeEnable;

		public GrayScaleMode grayScaleMode = (GrayScaleMode)(1);

		public bool grayScaleColorEnable;

		public Color grayScaleColor1 = Color.white;

		public Color grayScaleColor2 = Color.black;

		public bool grayScaleRemapMinEnable;

		[Range(0f, 1f)]
		public float grayScaleRemapMin = 1908845755;

		public bool grayScaleRemapMaxEnable;

		[Range(0f, 1f)]
		public float grayScaleRemapMax;

		public bool grayScaleScreenColourEnable;

		[Range(0f, 1f)]
		public float grayScaleScreenColour;

		public bool grayScaleReverseColorEnable;

		[Range(0f, 1f)]
		public float grayScaleReverseColor;

		private RGBSplitGlitch rgbSplitGlitch;

		public bool rgbSplitGlitchEnable;

		public bool rgbSplitMaxDisplaceEnable;

		[Range(0f, 5f)]
		public float rgbSplitMaxDisplace = 1908845755;

		public bool rgbSplitSpeedEnable;

		[Range(0f, 1f)]
		public float rgbSplitSpeed = -950000248;

		public bool rgbBlockScopeEnable;

		[Range(0f, 1f)]
		public float rgbBlockScope = 1908845755;

		public bool rgbSplitDensityEnable;

		[Range(0f, 5f)]
		public float rgbSplitDensity = -2146324607;

		public bool lineSpeedEnable;

		[Range(-3f, 3f)]
		public float lineGlitchSpeed = -1719887780;

		public bool lineWidthEnable;

		[Range(0f, 10f)]
		public float lineGlitchWidth = -875652431;

		public bool lineDistanceEnable;

		[Range(0f, 1f)]
		public float lineGlitchDistance = 1555229842;

		public bool lineScopeEnable;

		[Range(-0.01f, 1f)]
		public float lineGlitchScope = 1908845755;

		public bool maskScopeEnable;

		[Range(0f, 0.5f)]
		public float lineMaskScope = 1671585825;

		public bool minWidthEnable;

		[Range(0f, 0.5f)]
		public float lineMinWidth = 755033775;

		private Glitch glitch;

		public bool glitchEnable;

		public bool glitchJitterIntensityEnable;

		[Range(0f, 1f)]
		public float glitchJitterIntensity = 1657413863;

		public bool glitchJitterFrequencyEnable;

		[Range(0f, 25f)]
		public float glitchJitterFrequency = 1908845755;

		public bool glitchJitterAmountEnable;

		[Range(0f, 0.01f)]
		public float glitchJitterAmount = -690702318;

		private Twitch twitch;

		public bool twitchEnable;

		public bool twitchVFreqEnable;

		[Range(-1f, 1f)]
		public float twitchVFreq;

		private DistortCustom distortCustom;

		public bool distortCustomEnable;

		public bool uvAddOffsetXEnable;

		[Range(-0.2f, 0.2f)]
		public float uvAddOffsetX;

		public bool uvAddOffsetYEnable;

		[Range(-0.2f, 0.2f)]
		public float uvAddOffsetY;

		public bool warpTexEnable;

		public Texture warpTex;

		public bool warpTexTillingOffsetEnable;

		public Vector4 warpTexTillingOffset = new Vector4(1908845755, 1908845755, 1913848805, 1913848805);

		public bool warpMaskEnable;

		public Texture warpMask;

		public bool warpIntensityEnable;

		[Range(0f, 3f)]
		public float warpIntensity;

		public bool warpVelocityFlowEnable;

		public Vector2 warpVelocityFlow = new Vector2(1908845755, 1908845755);

		private AutoExposureOverride autoExposureOverride;

		public bool autoExposureOverrideEnable;

		public bool modeEnable;

		public AutoExposureMode mode;

		public bool evMinEnable;

		public float evMin;

		public bool evMaxEnable;

		public float evMax = 1270270880;

		public bool evCompensationEnable;

		public float evCompensation;

		public bool compensationCurveParameterEnable;

		public TextureCurve compensationCurveParameter;

		public bool adaptationModeEnable;

		public AutoExposureAdaptationMode adaptationMode;

		public bool darkToLightSpeedEnable;

		public float darkToLightSpeed;

		public bool lightToDarkSpeedEnable;

		public float lightToDarkSpeed;

		public bool meteringMaskModeEnable;

		public AutoExposureMeteringMaskMode meteringMaskMode;

		public bool meteringProceduralFalloffEnable;

		public float meteringProceduralFalloff;

		public bool meteringMaskTextureEnable;

		public Texture meteringMaskTexture;

		public bool sampleCountEnable;

		public int sampleCount;

		public bool animateSamplePositionsEnable;

		public bool animateSamplePositions;

		public bool responseEnable;

		public float response;

		public bool clampingEnabledEnable;

		public bool clampingEnabled;

		public bool clampingBracketEnable;

		public float clampingBracket;

		private GTAO gtao;

		public bool gtaoEnable;

		public bool deferredHintEnable;

		public GroundTruthAmbientOcclusionSettings.RenderPath deferredHint;

		public bool intensityEnable;

		[Range(0f, 1f)]
		public float intensity;

		public bool directLightingStrengthEnable;

		[Range(0f, 1f)]
		public float directLightingStrength;

		public bool powExponentEnable;

		[Range(0.1f, 10f)]
		public float powExponent;

		public bool biasEnable;

		[Range(0.05f, 0.99f)]
		public float bias;

		public bool viewRadiusEnable;

		[Range(0.01f, 1f)]
		public float viewRadius;

		public bool radiusTotalMultipleEnable;

		[Range(0.01f, 5f)]
		public float radiusTotalMultiple;

		public bool thicknessEnable;

		[Range(0f, 1f)]
		public float thickness;

		public bool fadeStartEnable;

		[Range(0f, 200f)]
		public float fadeStart;

		public bool fadeLengthEnable;

		[Range(1f, 200f)]
		public float fadeLength;

		public bool useTemporalFilterEnable;

		public bool useTemporalFilter;

		public bool sourceEnable;

		public GroundTruthAmbientOcclusionSettings.DepthSource source;

		public bool normalQualityEnable;

		public GroundTruthAmbientOcclusionSettings.NormalQuality normalQuality;

		public bool downsampleEnable;

		public bool downsample;

		public bool qualityEnable;

		public GroundTruthAmbientOcclusionSettings.QualityLevel quality;

		private CapsuleAO capsuleAO;

		public bool capsuleAOEnable;

		public bool LuminanceBlendEnale;

		[Range(0f, 1f)]
		public float LuminanceBlend;

		public bool AOScaleEnale;

		[Range(0.01f, 4f)]
		public float AOScale;

		public bool ShadowIntensityEnale;

		[Range(0f, 1f)]
		public float ShadowIntensity;

		public bool ShadowSharpnessEnale;

		[Range(0f, 40f)]
		public float ShadowSharpness;

		public bool AOIntensityEnale;

		[Range(0f, 1f)]
		public float AOIntensity;

		public bool GlobalCapsuleRadiusEnale;

		[Range(0.01f, 2f)]
		public float GlobalCapsuleRadius;

		private AOFusionVolume aoFusionVolume;

		public bool aoFusionVolumeEnable;

		public bool gtaoIntensityEnable;

		[Range(0f, 1f)]
		public float gtaoIntensity;

		public bool gtaoDirectLightingStrengthEnable;

		[Range(0f, 1f)]
		public float gtaoDirectLightingStrength;

		public bool gtaoPowExponentEnable;

		[Range(0.1f, 10f)]
		public float gtaoPowExponent;

		public bool gtaoBiasEnable;

		[Range(0.05f, 0.99f)]
		public float gtaoBias;

		public bool gtaoViewRadiusEnable;

		[Range(0.01f, 1f)]
		public float gtaoViewRadius;

		public bool gtaoRadiusTotalMultipleEnable;

		[Range(0.01f, 5f)]
		public float gtaoRadiusTotalMultiple;

		public bool gtaoThicknessEnable;

		[Range(0f, 1f)]
		public float gtaoThickness;

		public bool caoAOScaleEnable;

		[Range(0.01f, 4f)]
		public float caoAOScale;

		public bool caoAOIntensityEnable;

		[Range(0f, 1f)]
		public float caoAOIntensity;

		public bool caoGlobalCapsuleRadiusEnable;

		[Range(0.01f, 2f)]
		public float caoGlobalCapsuleRadius;

		private PerObjectShadowVolume perObjectShadowVolume;

		public bool perObjectShadowVolumeEnable;

		public bool specialControlEnable;

		public bool specialControl;

		public bool shadowIntensityEnable;

		[Range(0f, 1f)]
		public float shadowIntensity;

		public bool depthBiasEnable;

		[Range(-10f, 100f)]
		public float depthBias;

		public bool normalBiasEnable;

		[Range(-4f, 4f)]
		public float normalBias;

		private ExponentialHeightFogVolume exponentialHeightFog;

		public bool exponentialHeightFogEnable;

		public bool fogDensityEnable;

		[Range(0f, 10f)]
		public float fogDensity;

		public bool fogHeightFalloffEnable;

		[Range(0.001f, 2f)]
		public float fogHeightFalloff;

		public bool fogHeightOffsetEnable;

		[Range(-10000f, 10000f)]
		public float fogHeightOffset;

		public bool fogInscatteringColorEnable;

		public Color fogInscatteringColor;

		public bool skyAtmosphereAmbientContributionColorScaleEnable;

		public Color skyAtmosphereAmbientContributionColorScale;

		public bool distanceMaxEnable;

		public float distanceMax;

		public bool fogMaxOpacityEnable;

		[Range(0f, 1f)]
		public float fogMaxOpacity;

		public bool startDistanceEnable;

		[Range(0f, 2000f)]
		public float startDistance;

		public bool endDistanceEnable;

		[Range(0f, 2000f)]
		public float endDistance;

		public bool fogCutoffDistanceEnable;

		[Range(0f, 2000f)]
		public float fogCutoffDistance;

		public bool secondFogDensityEnable;

		[Range(0f, 10f)]
		public float secondFogDensity;

		public bool secondFogHeightFalloffEnable;

		[Range(0.001f, 2f)]
		public float secondFogHeightFalloff;

		public bool secondFogHeightOffsetEnable;

		[Range(-10000f, 10000f)]
		public float secondFogHeightOffset;

		public bool secondFogInscatteringColorEnable;

		public Color secondFogInscatteringColor;

		public bool secondFogMaxOpacityEnable;

		[Range(0f, 1f)]
		public float secondFogMaxOpacity;

		public bool secondFogStartDistanceEnable;

		[Range(0f, 2000f)]
		public float secondFogStartDistance;

		public bool secondFogEndDistanceEnable;

		[Range(0f, 2000f)]
		public float secondFogEndDistance;

		public bool secondFogCutoffDistanceEnable;

		[Range(0f, 2000f)]
		public float secondFogCutoffDistance;

		public bool directionalInscatteringExponentEnable;

		[Range(1f, 64f)]
		public float directionalInscatteringExponent;

		public bool directionalInscatteringStartDistanceEnable;

		[Range(0f, 2000f)]
		public float directionalInscatteringStartDistance;

		public bool directionalInscatteringColorEnable;

		public Color directionalInscatteringColor;

		public (bool, T) GetVolumeParam<T>(VolumeParameter<T> param) where T : struct
		{
			if (param == null)
			{
				throw new System.ArgumentNullException("param");
			}
			return (((VolumeParameter)(param)).overrideState, param.value);
		}

		private void Start()
		{
			((VolumeControllerBase)(this)).DoInitBefore();
			((VolumeControllerBase)(this)).DoInit();
		}

		private void Update()
		{
			((VolumeControllerBase)(this)).TryGetAllVolume();
			((VolumeControllerBase)(this)).DoUpdate();
		}

		public virtual void DoInitBefore()
		{
			_ = _inited;
		}

		public virtual void DoInit()
		{
						goto __obf_state_211_default;
			__obf_state_211_0:
				if (!(UnityEngine.Object)(_volume) == (UnityEngine.Object)(null))
				{
					goto __obf_state_211_3;
				}
				return;
			__obf_state_211_4:
				_inited = (byte)(1) != 0;
				if ((UnityEngine.Object)(_volume) == (UnityEngine.Object)(null))
				{
					goto __obf_state_211_1;
				}
				goto IL_00a8;
			__obf_state_211_1:
				_volume = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponent<Volume>();
				goto IL_00a8;
			__obf_state_211_default:
				if (_inited)
				{
					return;
				}
				goto __obf_state_211_4;
			__obf_state_211_3:
				{
					((VolumeControllerBase)(this)).InitDOF();
					((VolumeControllerBase)(this)).InitColorAdjustments();
					((VolumeControllerBase)(this)).InitPaniniProjection();
					((VolumeControllerBase)(this)).InitChromaticAberration();
					((VolumeControllerBase)(this)).InitRadialBlur();
					((VolumeControllerBase)(this)).InitHighQualityBloom();
					((VolumeControllerBase)(this)).InitSecondHighQualityBloom();
					((VolumeControllerBase)(this)).InitEffectHighQualityBloom();
					((VolumeControllerBase)(this)).InitMotionBlur();
					((VolumeControllerBase)(this)).InitGrayScale();
					((VolumeControllerBase)(this)).InitRGBSplitGlicth();
					((VolumeControllerBase)(this)).InitGlitch();
					((VolumeControllerBase)(this)).InitTwitch();
					((VolumeControllerBase)(this)).InitDistortCustom();
					((VolumeControllerBase)(this)).InitAutoExposure();
					((VolumeControllerBase)(this)).InitGTAO();
					((VolumeControllerBase)(this)).InitCapsuleAO();
					((VolumeControllerBase)(this)).InitAOFusion();
					((VolumeControllerBase)(this)).InitPerObjectShadowVolume();
					((VolumeControllerBase)(this)).InitExponentialHeightFog();
					return;
				}
			IL_00a8:
				goto __obf_state_211_0;


		}

		public virtual void DoUpdate()
		{
						goto __obf_state_212_default;
			__obf_state_212_2:
				if ((UnityEngine.Object)(((Volume)(_volume)).profile) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_212_1;
			__obf_state_212_default:
				if (!(UnityEngine.Object)(_volume) == (UnityEngine.Object)(null))
				{
					goto __obf_state_212_2;
				}
				return;
			__obf_state_212_1:
				((VolumeControllerBase)(this)).UpdateDOF();
				((VolumeControllerBase)(this)).UpdateColorAdjustments();
				((VolumeControllerBase)(this)).UpdatePaniniProjection();
				((VolumeControllerBase)(this)).UpdateChromaticAberration();
				((VolumeControllerBase)(this)).UpdateRadialBlur();
				((VolumeControllerBase)(this)).UpdateHighQualityBloom();
				((VolumeControllerBase)(this)).UpdateSecondHighQualityBloom();
				((VolumeControllerBase)(this)).UpdateEffectHighQualityBloom();
				((VolumeControllerBase)(this)).UpdateMotionBlur();
				((VolumeControllerBase)(this)).UpdateGrayScale();
				((VolumeControllerBase)(this)).UpdateRGBSplitGlicth();
				((VolumeControllerBase)(this)).UpdateGlitch();
				((VolumeControllerBase)(this)).UpdateTwitch();
				((VolumeControllerBase)(this)).UpdateDistortCustom();
				((VolumeControllerBase)(this)).UpdateAutoExposure();
				((VolumeControllerBase)(this)).UpdateGTAO();
				((VolumeControllerBase)(this)).UpdateCapsuleAO();
				((VolumeControllerBase)(this)).UpdateAOFusion();
				((VolumeControllerBase)(this)).UpdatePerObjectShadowVolume();
				((VolumeControllerBase)(this)).UpdateExponentialHeightFog();
				return;


		}

		private unsafe void DoEditorUpdate()
		{
			Bloom bloom = default;
						goto __obf_state_213_default;
			__obf_state_213_default:
				if ((UnityEngine.Object)(_volume) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_213_2;
			__obf_state_213_2:
				if ((UnityEngine.Object)(((Volume)(_volume)).profile) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_213_0;
			__obf_state_213_3:
				((VolumeProfile)(((Volume)(_volume)).profile)).Remove<Bloom>();
				return;
			__obf_state_213_0:
				((VolumeProfile)(((Volume)(_volume)).profile)).TryGet((Type)(typeof(Bloom)), out *(Bloom*)((UIntPtr)(&bloom)));
				if ((UnityEngine.Object)(bloom) != (UnityEngine.Object)(null))
				{
					goto __obf_state_213_3;
				}
				return;


		}

		public void TryAddOrGet<T>(Type type, out T component, bool onlyGet = false) where T : VolumeComponent
		{
			component = null;
			if (!(UnityEngine.Object)(_volume) == (UnityEngine.Object)(null) && !(UnityEngine.Object)(((Volume)(_volume)).profile) == (UnityEngine.Object)(null))
			{
				if (Application.isPlaying || !onlyGet)
				{
					((Volume)(_volume)).profile.TryAddOrGet<T>(type, out component);
				}
				else
				{
					((Volume)(_volume)).profile.TryGet<T>(type, out component);
				}
			}
		}

		private unsafe void TryGetDOF(bool onlyGet = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(dof) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(DepthOfField)), out dof, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void InitDOF()
		{
						goto __obf_state_214_default;
			__obf_state_214_1:
				dofEnable = dof.active;
				dofMode = ((VolumeParameter<DepthOfFieldMode>)(dof.mode)).value;
				dofModeEnable = ((VolumeParameter)(dof.mode)).overrideState;
				focusMode = ((VolumeParameter<DepthOfFieldFocusMode>)(dof.focusMode)).value;
				focusModeEnable = ((VolumeParameter)(dof.focusMode)).overrideState;
				focusDistance = ((VolumeParameter<float>)(dof.focusDistance)).value;
				focusDistanceEnable = ((VolumeParameter)(dof.focusDistance)).overrideState;
				focalLength = ((VolumeParameter<float>)(dof.focalLength)).value;
				focalLengthEnable = ((VolumeParameter)(dof.focalLength)).overrideState;
				aperture = ((VolumeParameter<float>)(dof.aperture)).value;
				apertureEnable = ((VolumeParameter)(dof.aperture)).overrideState;
				bladeCount = ((VolumeParameter<int>)(dof.bladeCount)).value;
				bladeCountEnable = ((VolumeParameter)(dof.bladeCount)).overrideState;
				bladeCurvature = ((VolumeParameter<float>)(dof.bladeCurvature)).value;
				bladeCurvatureEnable = ((VolumeParameter)(dof.bladeCurvature)).overrideState;
				bladeRotation = ((VolumeParameter<float>)(dof.bladeRotation)).value;
				bladeRotationEnable = ((VolumeParameter)(dof.bladeRotation)).overrideState;
				nearBlurIntensity = ((VolumeParameter<float>)(dof.nearBlurIntensity)).value;
				nearBlurIntensityEnable = ((VolumeParameter)(dof.nearBlurIntensity)).overrideState;
				farBlurIntensity = ((VolumeParameter<float>)(dof.farBlurIntensity)).value;
				farBlurIntensityEnable = ((VolumeParameter)(dof.farBlurIntensity)).overrideState;
				bokehProFocusDistance = ((VolumeParameter<float>)(dof.bokehProFocusDistance)).value;
				bokehProFocusDistanceEnable = ((VolumeParameter)(dof.bokehProFocusDistance)).overrideState;
				bokehProFocalLength = ((VolumeParameter<float>)(dof.bokehProFocalLength)).value;
				bokehProFocalLengthEnable = ((VolumeParameter)(dof.bokehProFocalLength)).overrideState;
				bokehProAperture = ((VolumeParameter<float>)(dof.bokehProAperture)).value;
				bokehProApertureEnable = ((VolumeParameter)(dof.bokehProAperture)).overrideState;
				bokehProBladeCount = ((VolumeParameter<int>)(dof.bokehProBladeCount)).value;
				bokehProBladeCountEnable = ((VolumeParameter)(dof.bokehProBladeCount)).overrideState;
				bokehProBladeCurvature = ((VolumeParameter<float>)(dof.bokehProBladeCurvature)).value;
				bokehProBladeCurvatureEnable = ((VolumeParameter)(dof.bokehProBladeCurvature)).overrideState;
				bokehProBladeRotation = ((VolumeParameter<float>)(dof.bokehProBladeRotation)).value;
				bokehProBladeRotationEnable = ((VolumeParameter)(dof.bokehProBladeRotation)).overrideState;
				bokehProNearBlurIntensity = ((VolumeParameter<float>)(dof.bokehProNearBlurIntensity)).value;
				bokehProNearBlurIntensityEnable = ((VolumeParameter)(dof.bokehProNearBlurIntensity)).overrideState;
				bokehProFarBlurIntensity = ((VolumeParameter<float>)(dof.bokehProFarBlurIntensity)).value;
				bokehProFarBlurIntensityEnable = ((VolumeParameter)(dof.bokehProFarBlurIntensity)).overrideState;
				bokehProShowRegions = ((VolumeParameter<bool>)(dof.bokehProShowRegions)).value;
				bokehProShowRegionsEnable = ((VolumeParameter)(dof.bokehProShowRegions)).overrideState;
				gaussianStart = ((VolumeParameter<float>)(dof.gaussianStart)).value;
				gaussianStartEnable = ((VolumeParameter)(dof.gaussianStart)).overrideState;
				gaussianEnd = ((VolumeParameter<float>)(dof.gaussianEnd)).value;
				gaussianEndEnable = ((VolumeParameter)(dof.gaussianEnd)).overrideState;
				gaussianMaxRadius = ((VolumeParameter<float>)(dof.gaussianMaxRadius)).value;
				gaussianMaxRadiusEnable = ((VolumeParameter)(dof.gaussianMaxRadius)).overrideState;
				highQualitySampling = ((VolumeParameter<bool>)(dof.highQualitySampling)).value;
				isIgnoreCharacter = ((VolumeParameter<bool>)(dof.isIgnoreCharacter)).value;
				isIgnoreCharacterEnable = ((VolumeParameter)(dof.isIgnoreCharacter)).overrideState;
				return;
			__obf_state_214_default:
				((VolumeControllerBase)(this)).TryGetDOF((((byte)(1))) != 0);
				if ((UnityEngine.Object)(dof) != (UnityEngine.Object)(null))
				{
					goto __obf_state_214_1;
				}
				return;


		}

		private void UpdateDOF()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (dof.active != dofEnable)
					{
						num = 8;
						break;
					}
					goto IL_0308;
				case 14:
					if (dofMode == (DepthOfFieldMode)(1))
					{
						num = 6;
						break;
					}
					goto IL_0078;
				case 10:
					((VolumeParameter<float>)(dof.focusDistance)).UpdateParam((focusDistance), ((focusDistanceEnable ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0313;
				case 11:
					num = ((focusMode == DepthOfFieldFocusMode.FocusDistance) ? 10 : 3);
					break;
				case 2:
					num = ((dofMode == (DepthOfFieldMode)3) ? 7 : 14);
					break;
				case 3:
					_ = focusMode;
					_ = 1;
					goto IL_0313;
				default:
					if (!(UnityEngine.Object)(dof) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					return;
				case 7:
					if (focusMode == DepthOfFieldFocusMode.FocusDistance)
					{
						num = 0;
						break;
					}
					goto IL_01ee;
				case 6:
					((VolumeParameter<float>)(dof.gaussianStart)).UpdateParam((gaussianStart), ((gaussianStartEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(dof.gaussianEnd)).UpdateParam((gaussianEnd), ((gaussianEndEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(dof.gaussianMaxRadius)).UpdateParam((gaussianMaxRadius), ((gaussianMaxRadiusEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<bool>)(dof.highQualitySampling)).UpdateParam(((highQualitySampling ? ((byte)1) : ((byte)0))) != 0, ((highQualitySamplingEnable ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0078;
				case 0:
					((VolumeParameter<float>)(dof.bokehProFocusDistance)).UpdateParam((bokehProFocusDistance), ((bokehProFocusDistanceEnable ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01ee;
				case 13:
					((VolumeParameter<float>)(dof.focalLength)).UpdateParam((focalLength), ((focalLengthEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(dof.aperture)).UpdateParam((aperture), ((apertureEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<int>)(dof.bladeCount)).UpdateParam((bladeCount), ((bladeCountEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(dof.bladeCurvature)).UpdateParam((bladeCurvature), ((bladeCurvatureEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(dof.bladeRotation)).UpdateParam((bladeRotation), ((bladeRotationEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(dof.nearBlurIntensity)).UpdateParam((nearBlurIntensity), ((nearBlurIntensityEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(dof.farBlurIntensity)).UpdateParam((farBlurIntensity), ((farBlurIntensityEnable ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0078;
				case 9:
					((VolumeParameter<float>)(dof.bokehProFocalLength)).UpdateParam((bokehProFocalLength), ((bokehProFocalLengthEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(dof.bokehProAperture)).UpdateParam((bokehProAperture), ((bokehProApertureEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<int>)(dof.bokehProBladeCount)).UpdateParam((bokehProBladeCount), ((bokehProBladeCountEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(dof.bokehProBladeCurvature)).UpdateParam((bokehProBladeCurvature), ((bokehProBladeCurvatureEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(dof.bokehProBladeRotation)).UpdateParam((bokehProBladeRotation), ((bokehProBladeRotationEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(dof.bokehProNearBlurIntensity)).UpdateParam((bokehProNearBlurIntensity), ((bokehProNearBlurIntensityEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(dof.bokehProFarBlurIntensity)).UpdateParam((bokehProFarBlurIntensity), ((bokehProFarBlurIntensityEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<bool>)(dof.bokehProShowRegions)).UpdateParam(((bokehProShowRegions ? ((byte)1) : ((byte)0))) != 0, ((bokehProShowRegionsEnable ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0078;
				case 8:
					dof.active = dofEnable;
					goto IL_0308;
				case 4:
					((VolumeParameter<DepthOfFieldMode>)(dof.mode)).UpdateParam((DepthOfFieldMode)((int)dofMode), ((dofModeEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<DepthOfFieldFocusMode>)(dof.focusMode)).UpdateParam((DepthOfFieldFocusMode)((int)focusMode), ((focusModeEnable ? ((byte)1) : ((byte)0))) != 0);
					num = ((dofMode != (DepthOfFieldMode)2) ? 2 : 11);
					break;
				case 1:
					{
						((VolumeParameter<bool>)(dof.isIgnoreCharacter)).UpdateParam(((isIgnoreCharacter ? ((byte)1) : ((byte)0))) != 0, ((isIgnoreCharacterEnable ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0078:
					num = 1;
					break;
					IL_01ee:
					num = 9;
					break;
					IL_0313:
					num = 13;
					break;
					IL_0308:
					num = 4;
					break;
				}
			}
		}

		private void InitColorAdjustments()
		{
						goto __obf_state_215_default;
			__obf_state_215_default:
				((VolumeControllerBase)(this)).TryGetColorAdjustment((((byte)(1))) != 0);
				if ((UnityEngine.Object)(colorAdjustments) != (UnityEngine.Object)(null))
				{
					goto __obf_state_215_0;
				}
				goto IL_006c;
			__obf_state_215_0:
				colorAdjustmentsEnable = colorAdjustments.active;
				goto IL_006c;
			__obf_state_215_2:
				(postExposureEnable, postExposure) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(colorAdjustments.postExposure));
				(contrastEnable, contrast) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(colorAdjustments.contrast));
				(colorFilterEnable, colorFilter) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<Color>)(colorAdjustments.colorFilter));
				(hueShiftEnable, hueShift) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(colorAdjustments.hueShift));
				(saturationEnable, saturation) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(colorAdjustments.saturation));
				(specialContrastEnable, specialContrast) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(colorAdjustments.specialContrast));
				return;
			__obf_state_215_3:
				{
					if ((UnityEngine.Object)(colorAdjustments) != (UnityEngine.Object)(null))
					{
						goto __obf_state_215_2;
					}
					return;
				}
			IL_006c:
				goto __obf_state_215_3;


		}

		private unsafe void TryGetColorAdjustment(bool onlyGet = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(ColorAdjustments)), out colorAdjustments, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(colorAdjustments) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void UpdateColorAdjustments()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (colorAdjustments.active != colorAdjustmentsEnable)
					{
						num = 5;
						break;
					}
					goto IL_013b;
				case 3:
					((VolumeParameter<float>)(colorAdjustments.postExposure)).UpdateParam((postExposure), ((postExposureEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(colorAdjustments.contrast)).UpdateParam((contrast), ((contrastEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<Color>)(colorAdjustments.colorFilter)).UpdateParam((colorFilter), ((colorFilterEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(colorAdjustments.hueShift)).UpdateParam((hueShift), ((hueShiftEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(colorAdjustments.saturation)).UpdateParam((saturation), ((saturationEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(colorAdjustments.specialContrast)).UpdateParam((specialContrast), ((specialContrastEnable ? ((byte)1) : ((byte)0))) != 0);
					num = (specialContrastEnable ? 4 : 2);
					break;
				case 2:
					Shader.DisableKeyword((string)("_ENABLE_COLORADJUSTMENTS_MASK"));
					return;
				case 4:
					Shader.EnableKeyword((string)("_ENABLE_COLORADJUSTMENTS_MASK"));
					return;
				case 5:
					colorAdjustments.active = colorAdjustmentsEnable;
					goto IL_013b;
				default:
					{
						if ((UnityEngine.Object)(colorAdjustments) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						return;
					}
					IL_013b:
					num = 3;
					break;
				}
			}
		}

		private void InitPaniniProjection()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((VolumeControllerBase)(this)).TryGetPaniniProjection((((byte)(1))) != 0);
					if ((UnityEngine.Object)(paniniProjection) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					paniniProjectionEnable = paniniProjection.active;
					(distanceEnable, distance) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(paniniProjection.distance));
					(cropToFitEnable, cropToFit) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(paniniProjection.cropToFit));
					return;
				}
				num = 0;
			}
		}

		private unsafe void TryGetPaniniProjection(bool onlyGet = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(paniniProjection) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(PaniniProjection)), out paniniProjection, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void UpdatePaniniProjection()
		{
						goto __obf_state_216_default;
			__obf_state_216_0:
				if (paniniProjection.active != paniniProjectionEnable)
				{
					goto __obf_state_216_2;
				}
				goto IL_001e;
			__obf_state_216_2:
				paniniProjection.active = paniniProjectionEnable;
				goto IL_001e;
			__obf_state_216_default:
				if ((UnityEngine.Object)(paniniProjection) != (UnityEngine.Object)(null))
				{
					goto __obf_state_216_0;
				}
				return;
			__obf_state_216_1:
				{
					((VolumeParameter<float>)(paniniProjection.distance)).UpdateParam((distance), ((distanceEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(paniniProjection.cropToFit)).UpdateParam((cropToFit), ((cropToFitEnable ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_001e:
				goto __obf_state_216_1;


		}

		private void InitChromaticAberration()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((VolumeControllerBase)(this)).TryGetChromaticAberration((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if ((UnityEngine.Object)(chromaticAberration) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					chromaticAberrationEnable = chromaticAberration.active;
					(instensityEnable, instensity) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(chromaticAberration.intensity));
					(chromaticOffsetEnable, chromaticOffset) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<Vector2>)(chromaticAberration.offset));
					return;
				}
				num = 1;
			}
		}

		private unsafe void TryGetChromaticAberration(bool onlyGet = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(chromaticAberration) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(ChromaticAberration)), out chromaticAberration, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void UpdateChromaticAberration()
		{
						goto __obf_state_217_default;
			__obf_state_217_default:
				if ((UnityEngine.Object)(chromaticAberration) != (UnityEngine.Object)(null))
				{
					goto __obf_state_217_1;
				}
				return;
			__obf_state_217_1:
				if (chromaticAberration.active != chromaticAberrationEnable)
				{
					goto __obf_state_217_0;
				}
				goto IL_0026;
			__obf_state_217_3:
				((VolumeParameter<float>)(chromaticAberration.intensity)).UpdateParam((instensity), ((instensityEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<Vector2>)(chromaticAberration.offset)).UpdateParam((chromaticOffset), ((chromaticOffsetEnable ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_217_0:
				{
					chromaticAberration.active = chromaticAberrationEnable;
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_217_3;


		}

		private void InitRadialBlur()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((VolumeControllerBase)(this)).TryGetRadialBlur((((byte)(1))) != 0);
					if ((UnityEngine.Object)(radialBlur) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					radialBlurEnable = radialBlur.active;
					(radialBlurIntensityEnable, radialBlurIntensity) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(radialBlur.intensity));
					(radialBlurCenterEnable, radialBlurCenter) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<Vector2>)(radialBlur.center));
					(radialBlurSampleCountEnable, radialBlurSampleCount) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<int>)(radialBlur.numberOfSamples));
					(radialBlurDelayEnable, radialBlurDelay) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(radialBlur.delay));
					return;
				}
				num = 0;
			}
		}

		private unsafe void TryGetRadialBlur(bool onlyGet = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(RadialBlurPostProcess)), out radialBlur, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(radialBlur) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void UpdateRadialBlur()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(radialBlur) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 1:
					Shader.EnableKeyword((string)("_ENABLE_RADIALBLUR_CHARACTER_MASK"));
					return;
				case 0:
					Shader.DisableKeyword((string)("_ENABLE_RADIALBLUR_CHARACTER_MASK"));
					return;
				case 2:
					((VolumeParameter<float>)(radialBlur.intensity)).UpdateParam((radialBlurIntensity), ((radialBlurIntensityEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<Vector2>)(radialBlur.center)).UpdateParam((radialBlurCenter), ((radialBlurCenterEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<int>)(radialBlur.numberOfSamples)).UpdateParam((radialBlurSampleCount), ((radialBlurSampleCountEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(radialBlur.delay)).UpdateParam((radialBlurDelay), ((radialBlurDelayEnable ? ((byte)1) : ((byte)0))) != 0);
					num = (radialBlurCharacterMaskEnable ? 1 : 0);
					break;
				case 5:
					if (!radialBlur.active.Equals(radialBlurEnable))
					{
						num = 4;
						break;
					}
					goto IL_0046;
				case 4:
					{
						radialBlur.active = radialBlurEnable;
						goto IL_0046;
					}
					IL_0046:
					num = 2;
					break;
				}
			}
		}

		private unsafe void TryGetHighQualityBloom(bool onlyGet = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(highQualityBloom) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(HighQualityBloom)), out highQualityBloom, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void InitHighQualityBloom()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((VolumeControllerBase)(this)).TryGetHighQualityBloom((((byte)(1))) != 0);
					if ((UnityEngine.Object)(highQualityBloom) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					highQualityBloomEnable = highQualityBloom.active;
					anamorphicEnable = ((VolumeParameter)(highQualityBloom.anamorphicRatio)).overrideState;
					anamorphic = ((VolumeParameter<float>)(highQualityBloom.anamorphicRatio)).value;
					lumaScaleEnable = ((VolumeParameter)(highQualityBloom.lumaScale)).overrideState;
					lumaScale = ((VolumeParameter<float>)(highQualityBloom.lumaScale)).value;
					bloomingEnable = ((VolumeParameter)(highQualityBloom.blooming)).overrideState;
					blooming = ((VolumeParameter<float>)(highQualityBloom.blooming)).value;
					bloomingCharEnable = ((VolumeParameter)(highQualityBloom.bloomingChar)).overrideState;
					bloomingChar = ((VolumeParameter<float>)(highQualityBloom.bloomingChar)).value;
					highQualityBloomThresholdEnable = ((VolumeParameter)(highQualityBloom.bloomThreshold)).overrideState;
					highQualityBloomThreshold = ((VolumeParameter<MinMaxRange>)(highQualityBloom.bloomThreshold)).value;
					highQualityBloomThresholdCharEnable = ((VolumeParameter)(highQualityBloom.bloomThresholdChar)).overrideState;
					highQualityBloomThresholdChar = ((VolumeParameter<MinMaxRange>)(highQualityBloom.bloomThresholdChar)).value;
					bloomScatteringEnable = ((VolumeParameter)(highQualityBloom.bloomScattering)).overrideState;
					bloomScattering = ((VolumeParameter<float>)(highQualityBloom.bloomScattering)).value;
					highQualityBloomIntensityEnable = ((VolumeParameter)(highQualityBloom.bloomIntensity)).overrideState;
					highQualityBloomIntensity = ((VolumeParameter<float>)(highQualityBloom.bloomIntensity)).value;
					highQualityBloomIntensityCharEnable = ((VolumeParameter)(highQualityBloom.bloomIntensityChar)).overrideState;
					highQualityBloomIntensityChar = ((VolumeParameter<float>)(highQualityBloom.bloomIntensityChar)).value;
					suppressCharacterOutlineBloomEnable = ((VolumeParameter)(highQualityBloom.suppressCharacterOutlineBloom)).overrideState;
					suppressCharacterOutlineBloom = ((VolumeParameter<bool>)(highQualityBloom.suppressCharacterOutlineBloom)).value;
					highQualityBloomTintEnable = ((VolumeParameter)(highQualityBloom.bloomTint)).overrideState;
					highQualityBloomTint = ((VolumeParameter<Color>)(highQualityBloom.bloomTint)).value;
					allowLensSurfaceEnable = ((VolumeParameter)(highQualityBloom.allowLensSurface)).overrideState;
					allowLensSurface = ((VolumeParameter<bool>)(highQualityBloom.allowLensSurface)).value;
					lensSurfaceDirtTextureEnable = ((VolumeParameter)(highQualityBloom.lensSurfaceDirtTexture)).overrideState;
					lensSurfaceDirtTexture = ((VolumeParameter<Texture2D>)(highQualityBloom.lensSurfaceDirtTexture)).value;
					lensSurfaceDirtIntensityEnable = ((VolumeParameter)(highQualityBloom.lensSurfaceDirtIntensity)).overrideState;
					lensSurfaceDirtIntensity = ((VolumeParameter<float>)(highQualityBloom.lensSurfaceDirtIntensity)).value;
					lensSurfaceDiffractionTextureEnable = ((VolumeParameter)(highQualityBloom.lensSurfaceDiffractionTexture)).overrideState;
					lensSurfaceDiffractionTexture = ((VolumeParameter<Texture2D>)(highQualityBloom.lensSurfaceDiffractionTexture)).value;
					lensSurfaceDiffractionIntensityEnable = ((VolumeParameter)(highQualityBloom.lensSurfaceDiffractionIntensity)).overrideState;
					lensSurfaceDiffractionIntensity = ((VolumeParameter<float>)(highQualityBloom.lensSurfaceDiffractionIntensity)).value;
					return;
				}
				num = 0;
			}
		}

		private void UpdateHighQualityBloom()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(highQualityBloom) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					highQualityBloom.active = highQualityBloomEnable;
					((VolumeParameter)(highQualityBloom.anamorphicRatio)).overrideState = ((anamorphicEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(highQualityBloom.anamorphicRatio)).value = (anamorphic);
					((VolumeParameter)(highQualityBloom.lumaScale)).overrideState = ((lumaScaleEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(highQualityBloom.lumaScale)).value = (lumaScale);
					((VolumeParameter)(highQualityBloom.blooming)).overrideState = ((bloomingEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(highQualityBloom.blooming)).value = (blooming);
					((VolumeParameter)(highQualityBloom.bloomingChar)).overrideState = ((bloomingCharEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(highQualityBloom.bloomingChar)).value = (bloomingChar);
					((VolumeParameter)(highQualityBloom.bloomThreshold)).overrideState = ((highQualityBloomThresholdEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<MinMaxRange>)(highQualityBloom.bloomThreshold)).value = (highQualityBloomThreshold);
					((VolumeParameter)(highQualityBloom.bloomThresholdChar)).overrideState = ((highQualityBloomThresholdCharEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<MinMaxRange>)(highQualityBloom.bloomThresholdChar)).value = (highQualityBloomThresholdChar);
					((VolumeParameter)(highQualityBloom.bloomScattering)).overrideState = ((bloomScatteringEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(highQualityBloom.bloomScattering)).value = (bloomScattering);
					((VolumeParameter)(highQualityBloom.bloomIntensity)).overrideState = ((highQualityBloomIntensityEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(highQualityBloom.bloomIntensity)).value = (highQualityBloomIntensity);
					((VolumeParameter)(highQualityBloom.bloomIntensityChar)).overrideState = ((highQualityBloomIntensityCharEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(highQualityBloom.bloomIntensityChar)).value = (highQualityBloomIntensityChar);
					((VolumeParameter)(highQualityBloom.suppressCharacterOutlineBloom)).overrideState = ((suppressCharacterOutlineBloomEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<bool>)(highQualityBloom.suppressCharacterOutlineBloom)).value = ((suppressCharacterOutlineBloom ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter)(highQualityBloom.bloomTint)).overrideState = ((highQualityBloomTintEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<Color>)(highQualityBloom.bloomTint)).value = (highQualityBloomTint);
					((VolumeParameter)(highQualityBloom.allowLensSurface)).overrideState = ((allowLensSurfaceEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<bool>)(highQualityBloom.allowLensSurface)).value = ((allowLensSurface ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter)(highQualityBloom.lensSurfaceDirtTexture)).overrideState = ((lensSurfaceDirtTextureEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<Texture2D>)(highQualityBloom.lensSurfaceDirtTexture)).value = (Texture2D)(lensSurfaceDirtTexture);
					((VolumeParameter)(highQualityBloom.lensSurfaceDirtIntensity)).overrideState = ((lensSurfaceDirtIntensityEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(highQualityBloom.lensSurfaceDirtIntensity)).value = (lensSurfaceDirtIntensity);
					((VolumeParameter)(highQualityBloom.lensSurfaceDiffractionTexture)).overrideState = ((lensSurfaceDiffractionTextureEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<Texture2D>)(highQualityBloom.lensSurfaceDiffractionTexture)).value = (Texture2D)(lensSurfaceDiffractionTexture);
					((VolumeParameter)(highQualityBloom.lensSurfaceDiffractionIntensity)).overrideState = ((lensSurfaceDiffractionIntensityEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(highQualityBloom.lensSurfaceDiffractionIntensity)).value = (lensSurfaceDiffractionIntensity);
					return;
				}
				num = 1;
			}
		}

		private unsafe void TryGetSecondHighQualityBloom(bool onlyGet = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(secondHighQualityBloom) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(SecondHighQualityBloom)), out secondHighQualityBloom, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void InitSecondHighQualityBloom()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((VolumeControllerBase)(this)).TryGetSecondHighQualityBloom((((byte)(1))) != 0);
					if ((UnityEngine.Object)(secondHighQualityBloom) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					secondHighQualityBloomEnable = secondHighQualityBloom.active;
					secondAnamorphicEnable = ((VolumeParameter)(secondHighQualityBloom.anamorphicRatio)).overrideState;
					secondAnamorphic = ((VolumeParameter<float>)(secondHighQualityBloom.anamorphicRatio)).value;
					secondLumaScaleEnable = ((VolumeParameter)(secondHighQualityBloom.lumaScale)).overrideState;
					secondLumaScale = ((VolumeParameter<float>)(secondHighQualityBloom.lumaScale)).value;
					secondBloomingEnable = ((VolumeParameter)(secondHighQualityBloom.blooming)).overrideState;
					secondBlooming = ((VolumeParameter<float>)(secondHighQualityBloom.blooming)).value;
					secondBloomingCharEnable = ((VolumeParameter)(secondHighQualityBloom.bloomingChar)).overrideState;
					secondBloomingChar = ((VolumeParameter<float>)(secondHighQualityBloom.bloomingChar)).value;
					secondHighQualityBloomThresholdEnable = ((VolumeParameter)(secondHighQualityBloom.bloomThreshold)).overrideState;
					secondHighQualityBloomThreshold = ((VolumeParameter<MinMaxRange>)(secondHighQualityBloom.bloomThreshold)).value;
					secondBloomScatteringEnable = ((VolumeParameter)(secondHighQualityBloom.bloomScattering)).overrideState;
					secondBloomScattering = ((VolumeParameter<float>)(secondHighQualityBloom.bloomScattering)).value;
					secondHighQualityBloomIntensityEnable = ((VolumeParameter)(secondHighQualityBloom.bloomIntensity)).overrideState;
					secondHighQualityBloomIntensity = ((VolumeParameter<float>)(secondHighQualityBloom.bloomIntensity)).value;
					secondHighQualityBloomTintEnable = ((VolumeParameter)(secondHighQualityBloom.bloomTint)).overrideState;
					secondHighQualityBloomTint = ((VolumeParameter<Color>)(secondHighQualityBloom.bloomTint)).value;
					secondAllowLensSurfaceEnable = ((VolumeParameter)(secondHighQualityBloom.allowLensSurface)).overrideState;
					secondAllowLensSurface = ((VolumeParameter<bool>)(secondHighQualityBloom.allowLensSurface)).value;
					secondLensSurfaceDirtTextureEnable = ((VolumeParameter)(secondHighQualityBloom.lensSurfaceDirtTexture)).overrideState;
					secondLensSurfaceDirtTexture = ((VolumeParameter<Texture2D>)(secondHighQualityBloom.lensSurfaceDirtTexture)).value;
					secondLensSurfaceDirtIntensityEnable = ((VolumeParameter)(secondHighQualityBloom.lensSurfaceDirtIntensity)).overrideState;
					secondLensSurfaceDirtIntensity = ((VolumeParameter<float>)(secondHighQualityBloom.lensSurfaceDirtIntensity)).value;
					secondLensSurfaceDiffractionTextureEnable = ((VolumeParameter)(secondHighQualityBloom.lensSurfaceDiffractionTexture)).overrideState;
					secondLensSurfaceDiffractionTexture = ((VolumeParameter<Texture2D>)(secondHighQualityBloom.lensSurfaceDiffractionTexture)).value;
					secondLensSurfaceDiffractionIntensityEnable = ((VolumeParameter)(secondHighQualityBloom.lensSurfaceDiffractionIntensity)).overrideState;
					secondLensSurfaceDiffractionIntensity = ((VolumeParameter<float>)(secondHighQualityBloom.lensSurfaceDiffractionIntensity)).value;
					return;
				}
				num = 0;
			}
		}

		private void UpdateSecondHighQualityBloom()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(secondHighQualityBloom) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					secondHighQualityBloom.active = secondHighQualityBloomEnable;
					((VolumeParameter)(secondHighQualityBloom.anamorphicRatio)).overrideState = ((secondAnamorphicEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(secondHighQualityBloom.anamorphicRatio)).value = (secondAnamorphic);
					((VolumeParameter)(secondHighQualityBloom.lumaScale)).overrideState = ((secondLumaScaleEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(secondHighQualityBloom.lumaScale)).value = (secondLumaScale);
					((VolumeParameter)(secondHighQualityBloom.blooming)).overrideState = ((secondBloomingEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(secondHighQualityBloom.blooming)).value = (secondBlooming);
					((VolumeParameter)(secondHighQualityBloom.bloomingChar)).overrideState = ((secondBloomingCharEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(secondHighQualityBloom.bloomingChar)).value = (secondBloomingChar);
					((VolumeParameter)(secondHighQualityBloom.bloomThreshold)).overrideState = ((secondHighQualityBloomThresholdEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<MinMaxRange>)(secondHighQualityBloom.bloomThreshold)).value = (secondHighQualityBloomThreshold);
					((VolumeParameter)(secondHighQualityBloom.bloomScattering)).overrideState = ((secondBloomScatteringEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(secondHighQualityBloom.bloomScattering)).value = (secondBloomScattering);
					((VolumeParameter)(secondHighQualityBloom.bloomIntensity)).overrideState = ((secondHighQualityBloomIntensityEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(secondHighQualityBloom.bloomIntensity)).value = (secondHighQualityBloomIntensity);
					((VolumeParameter)(secondHighQualityBloom.bloomTint)).overrideState = ((secondHighQualityBloomTintEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<Color>)(secondHighQualityBloom.bloomTint)).value = (secondHighQualityBloomTint);
					((VolumeParameter)(secondHighQualityBloom.allowLensSurface)).overrideState = ((secondAllowLensSurfaceEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<bool>)(secondHighQualityBloom.allowLensSurface)).value = ((secondAllowLensSurface ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter)(secondHighQualityBloom.lensSurfaceDirtTexture)).overrideState = ((secondLensSurfaceDirtTextureEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<Texture2D>)(secondHighQualityBloom.lensSurfaceDirtTexture)).value = (Texture2D)(secondLensSurfaceDirtTexture);
					((VolumeParameter)(secondHighQualityBloom.lensSurfaceDirtIntensity)).overrideState = ((secondLensSurfaceDirtIntensityEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(secondHighQualityBloom.lensSurfaceDirtIntensity)).value = (secondLensSurfaceDirtIntensity);
					((VolumeParameter)(secondHighQualityBloom.lensSurfaceDiffractionTexture)).overrideState = ((secondLensSurfaceDiffractionTextureEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<Texture2D>)(secondHighQualityBloom.lensSurfaceDiffractionTexture)).value = (Texture2D)(secondLensSurfaceDiffractionTexture);
					((VolumeParameter)(secondHighQualityBloom.lensSurfaceDiffractionIntensity)).overrideState = ((secondLensSurfaceDiffractionIntensityEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(secondHighQualityBloom.lensSurfaceDiffractionIntensity)).value = (secondLensSurfaceDiffractionIntensity);
					return;
				}
				num = 1;
			}
		}

		private unsafe void TryGetEffectHighQualityBloom(bool onlyGet = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(effectHighQualityBloom) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(EffectHighQualityBloom)), out effectHighQualityBloom, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void InitEffectHighQualityBloom()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((VolumeControllerBase)(this)).TryGetEffectHighQualityBloom((((byte)(1))) != 0);
					if ((UnityEngine.Object)(effectHighQualityBloom) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					effectHighQualityBloomEnable = effectHighQualityBloom.active;
					effectAnamorphicEnable = ((VolumeParameter)(effectHighQualityBloom.anamorphicRatio)).overrideState;
					effectAnamorphic = ((VolumeParameter<float>)(effectHighQualityBloom.anamorphicRatio)).value;
					effectLumaScaleEnable = ((VolumeParameter)(effectHighQualityBloom.lumaScale)).overrideState;
					effectLumaScale = ((VolumeParameter<float>)(effectHighQualityBloom.lumaScale)).value;
					effectBloomingEnable = ((VolumeParameter)(effectHighQualityBloom.blooming)).overrideState;
					effectBlooming = ((VolumeParameter<float>)(effectHighQualityBloom.blooming)).value;
					effectBloomingCharEnable = ((VolumeParameter)(effectHighQualityBloom.bloomingChar)).overrideState;
					effectBloomingChar = ((VolumeParameter<float>)(effectHighQualityBloom.bloomingChar)).value;
					effectHighQualityBloomThresholdEnable = ((VolumeParameter)(effectHighQualityBloom.bloomThreshold)).overrideState;
					effectHighQualityBloomThreshold = ((VolumeParameter<MinMaxRange>)(effectHighQualityBloom.bloomThreshold)).value;
					effectBloomScatteringEnable = ((VolumeParameter)(effectHighQualityBloom.bloomScattering)).overrideState;
					effectBloomScattering = ((VolumeParameter<float>)(effectHighQualityBloom.bloomScattering)).value;
					effectHighQualityBloomIntensityEnable = ((VolumeParameter)(effectHighQualityBloom.bloomIntensity)).overrideState;
					effectHighQualityBloomIntensity = ((VolumeParameter<float>)(effectHighQualityBloom.bloomIntensity)).value;
					effectHighQualityBloomTintEnable = ((VolumeParameter)(effectHighQualityBloom.bloomTint)).overrideState;
					effectHighQualityBloomTint = ((VolumeParameter<Color>)(effectHighQualityBloom.bloomTint)).value;
					effectAllowLensSurfaceEnable = ((VolumeParameter)(effectHighQualityBloom.allowLensSurface)).overrideState;
					effectAllowLensSurface = ((VolumeParameter<bool>)(effectHighQualityBloom.allowLensSurface)).value;
					effectLensSurfaceDirtTextureEnable = ((VolumeParameter)(effectHighQualityBloom.lensSurfaceDirtTexture)).overrideState;
					effectLensSurfaceDirtTexture = ((VolumeParameter<Texture2D>)(effectHighQualityBloom.lensSurfaceDirtTexture)).value;
					effectLensSurfaceDirtIntensityEnable = ((VolumeParameter)(effectHighQualityBloom.lensSurfaceDirtIntensity)).overrideState;
					effectLensSurfaceDirtIntensity = ((VolumeParameter<float>)(effectHighQualityBloom.lensSurfaceDirtIntensity)).value;
					effectLensSurfaceDiffractionTextureEnable = ((VolumeParameter)(effectHighQualityBloom.lensSurfaceDiffractionTexture)).overrideState;
					effectLensSurfaceDiffractionTexture = ((VolumeParameter<Texture2D>)(effectHighQualityBloom.lensSurfaceDiffractionTexture)).value;
					effectLensSurfaceDiffractionIntensityEnable = ((VolumeParameter)(effectHighQualityBloom.lensSurfaceDiffractionIntensity)).overrideState;
					effectLensSurfaceDiffractionIntensity = ((VolumeParameter<float>)(effectHighQualityBloom.lensSurfaceDiffractionIntensity)).value;
					return;
				}
				num = 1;
			}
		}

		private void UpdateEffectHighQualityBloom()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(effectHighQualityBloom) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					effectHighQualityBloom.active = effectHighQualityBloomEnable;
					((VolumeParameter)(effectHighQualityBloom.anamorphicRatio)).overrideState = ((effectAnamorphicEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(effectHighQualityBloom.anamorphicRatio)).value = (effectAnamorphic);
					((VolumeParameter)(effectHighQualityBloom.lumaScale)).overrideState = ((effectLumaScaleEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(effectHighQualityBloom.lumaScale)).value = (effectLumaScale);
					((VolumeParameter)(effectHighQualityBloom.blooming)).overrideState = ((effectBloomingEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(effectHighQualityBloom.blooming)).value = (effectBlooming);
					((VolumeParameter)(effectHighQualityBloom.bloomingChar)).overrideState = ((effectBloomingCharEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(effectHighQualityBloom.bloomingChar)).value = (effectBloomingChar);
					((VolumeParameter)(effectHighQualityBloom.bloomThreshold)).overrideState = ((effectHighQualityBloomThresholdEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<MinMaxRange>)(effectHighQualityBloom.bloomThreshold)).value = (effectHighQualityBloomThreshold);
					((VolumeParameter)(effectHighQualityBloom.bloomScattering)).overrideState = ((effectBloomScatteringEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(effectHighQualityBloom.bloomScattering)).value = (effectBloomScattering);
					((VolumeParameter)(effectHighQualityBloom.bloomIntensity)).overrideState = ((effectHighQualityBloomIntensityEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(effectHighQualityBloom.bloomIntensity)).value = (effectHighQualityBloomIntensity);
					((VolumeParameter)(effectHighQualityBloom.bloomTint)).overrideState = ((effectHighQualityBloomTintEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<Color>)(effectHighQualityBloom.bloomTint)).value = (effectHighQualityBloomTint);
					((VolumeParameter)(effectHighQualityBloom.allowLensSurface)).overrideState = ((effectAllowLensSurfaceEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<bool>)(effectHighQualityBloom.allowLensSurface)).value = ((effectAllowLensSurface ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter)(effectHighQualityBloom.lensSurfaceDirtTexture)).overrideState = ((effectLensSurfaceDirtTextureEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<Texture2D>)(effectHighQualityBloom.lensSurfaceDirtTexture)).value = (Texture2D)(effectLensSurfaceDirtTexture);
					((VolumeParameter)(effectHighQualityBloom.lensSurfaceDirtIntensity)).overrideState = ((effectLensSurfaceDirtIntensityEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(effectHighQualityBloom.lensSurfaceDirtIntensity)).value = (effectLensSurfaceDirtIntensity);
					((VolumeParameter)(effectHighQualityBloom.lensSurfaceDiffractionTexture)).overrideState = ((effectLensSurfaceDiffractionTextureEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<Texture2D>)(effectHighQualityBloom.lensSurfaceDiffractionTexture)).value = (Texture2D)(effectLensSurfaceDiffractionTexture);
					((VolumeParameter)(effectHighQualityBloom.lensSurfaceDiffractionIntensity)).overrideState = ((effectLensSurfaceDiffractionIntensityEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(effectHighQualityBloom.lensSurfaceDiffractionIntensity)).value = (effectLensSurfaceDiffractionIntensity);
					return;
				}
				num = 0;
			}
		}

		private unsafe void TryGetMotionBlur(bool onlyGet = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(MotionBlur)), out motionBlur, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(motionBlur) == (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void InitMotionBlur()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((VolumeControllerBase)(this)).TryGetMotionBlur((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if ((UnityEngine.Object)(motionBlur) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					motionBlurEnable = motionBlur.active;
					(motionBlurQualityEnable, motionBlurQuality) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<MotionBlurQuality>)(motionBlur.quality));
					(motionBlurIntensityEnable, motionBlurIntensity) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(motionBlur.intensity));
					(motionBlurClampEnable, motionBlurClamp) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(motionBlur.clamp));
					return;
				}
				num = 1;
			}
		}

		private void UpdateMotionBlur()
		{
						goto __obf_state_218_default;
			__obf_state_218_default:
				if ((UnityEngine.Object)(motionBlur) != (UnityEngine.Object)(null))
				{
					goto __obf_state_218_2;
				}
				return;
			__obf_state_218_3:
				((VolumeParameter<MotionBlurQuality>)(motionBlur.quality)).UpdateParam((MotionBlurQuality)((int)motionBlurQuality), ((motionBlurQualityEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(motionBlur.intensity)).UpdateParam((motionBlurIntensity), ((motionBlurIntensityEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(motionBlur.clamp)).UpdateParam((motionBlurClamp), ((motionBlurClampEnable ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_218_1:
				motionBlur.active = motionBlurEnable;
				goto IL_00d3;
			__obf_state_218_2:
				{
					if (!motionBlur.active.Equals(motionBlurEnable))
					{
						goto __obf_state_218_1;
					}
					goto IL_00d3;
				}
			IL_00d3:
				goto __obf_state_218_3;


		}

		private unsafe void TryGetGrayScale(bool onlyGet = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(grayScale) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(GrayScale)), out grayScale, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void InitGrayScale()
		{
						goto __obf_state_219_default;
			__obf_state_219_1:
				grayScaleEnable = grayScale.active;
				(grayScaleModeEnable, grayScaleMode) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<GrayScaleMode>)(grayScale.mode));
				(grayScaleRemapMinEnable, grayScaleRemapMin) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(grayScale.ramapMin));
				(grayScaleRemapMaxEnable, grayScaleRemapMax) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(grayScale.ramapMax));
				(grayScaleScreenColourEnable, grayScaleScreenColour) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(grayScale.screenColour));
				(grayScaleReverseColorEnable, grayScaleReverseColor) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(grayScale.reverseColor));
				(grayScaleColorEnable, grayScaleColor1) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<Color>)(grayScale.grayScaleColor1));
				(grayScaleColorEnable, grayScaleColor2) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<Color>)(grayScale.grayScaleColor2));
				return;
			__obf_state_219_default:
				((VolumeControllerBase)(this)).TryGetGrayScale((((byte)(1))) != 0);
				if ((UnityEngine.Object)(grayScale) != (UnityEngine.Object)(null))
				{
					goto __obf_state_219_1;
				}
				return;


		}

		private void UpdateGrayScale()
		{
						goto __obf_state_220_default;
			__obf_state_220_1:
				((VolumeParameter<GrayScaleMode>)(grayScale.mode)).UpdateParam((GrayScaleMode)((int)grayScaleMode), ((grayScaleModeEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(grayScale.ramapMin)).UpdateParam((grayScaleRemapMin), ((grayScaleRemapMinEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(grayScale.ramapMax)).UpdateParam((grayScaleRemapMax), ((grayScaleRemapMaxEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(grayScale.screenColour)).UpdateParam((grayScaleScreenColour), ((grayScaleScreenColourEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(grayScale.reverseColor)).UpdateParam((grayScaleReverseColor), ((grayScaleReverseColorEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<Color>)(grayScale.grayScaleColor1)).UpdateParam((grayScaleColor1), ((grayScaleColorEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<Color>)(grayScale.grayScaleColor2)).UpdateParam((grayScaleColor2), ((grayScaleColorEnable ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_220_3:
				if (!grayScale.active.Equals(grayScaleEnable))
				{
					goto __obf_state_220_0;
				}
				goto IL_0021;
			__obf_state_220_default:
				if ((UnityEngine.Object)(grayScale) != (UnityEngine.Object)(null))
				{
					goto __obf_state_220_3;
				}
				return;
			__obf_state_220_0:
				{
					grayScale.active = grayScaleEnable;
					goto IL_0021;
				}
			IL_0021:
				goto __obf_state_220_1;


		}

		private unsafe void TryGetRGBSplitGlitch(bool onlyGet = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(rgbSplitGlitch) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(RGBSplitGlitch)), out rgbSplitGlitch, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void InitRGBSplitGlicth()
		{
						goto __obf_state_221_default;
			__obf_state_221_0:
				rgbSplitGlitchEnable = rgbSplitGlitch.active;
				(rgbSplitMaxDisplaceEnable, rgbSplitMaxDisplace) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(rgbSplitGlitch.maxDisplace));
				(rgbSplitSpeedEnable, rgbSplitSpeed) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(rgbSplitGlitch.speed));
				(rgbBlockScopeEnable, rgbBlockScope) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(rgbSplitGlitch.scope));
				(rgbSplitDensityEnable, rgbSplitDensity) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(rgbSplitGlitch.density));
				(lineSpeedEnable, lineGlitchSpeed) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(rgbSplitGlitch.lineSpeed));
				(lineWidthEnable, lineGlitchWidth) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(rgbSplitGlitch.lineWidth));
				(lineDistanceEnable, lineGlitchDistance) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(rgbSplitGlitch.lineDistance));
				(lineScopeEnable, lineGlitchScope) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(rgbSplitGlitch.lineScope));
				(maskScopeEnable, lineMaskScope) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(rgbSplitGlitch.maskScope));
				(minWidthEnable, lineMinWidth) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(rgbSplitGlitch.minWidth));
				return;
			__obf_state_221_default:
				((VolumeControllerBase)(this)).TryGetRGBSplitGlitch((((byte)(1))) != 0);
				if ((UnityEngine.Object)(rgbSplitGlitch) != (UnityEngine.Object)(null))
				{
					goto __obf_state_221_0;
				}
				return;


		}

		private void UpdateRGBSplitGlicth()
		{
						goto __obf_state_222_default;
			__obf_state_222_0:
				if (!rgbSplitGlitch.active.Equals(rgbSplitGlitchEnable))
				{
					goto __obf_state_222_2;
				}
				goto IL_001e;
			__obf_state_222_default:
				if ((UnityEngine.Object)(rgbSplitGlitch) != (UnityEngine.Object)(null))
				{
					goto __obf_state_222_0;
				}
				return;
			__obf_state_222_2:
				rgbSplitGlitch.active = rgbSplitGlitchEnable;
				goto IL_001e;
			__obf_state_222_1:
				{
					((VolumeParameter<float>)(rgbSplitGlitch.maxDisplace)).UpdateParam((rgbSplitMaxDisplace), ((rgbSplitMaxDisplaceEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(rgbSplitGlitch.speed)).UpdateParam((rgbSplitSpeed), ((rgbSplitSpeedEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(rgbSplitGlitch.scope)).UpdateParam((rgbBlockScope), ((rgbBlockScopeEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(rgbSplitGlitch.density)).UpdateParam((rgbSplitDensity), ((rgbSplitDensityEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(rgbSplitGlitch.lineSpeed)).UpdateParam((lineGlitchSpeed), ((lineSpeedEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(rgbSplitGlitch.lineWidth)).UpdateParam((lineGlitchWidth), ((lineWidthEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(rgbSplitGlitch.lineDistance)).UpdateParam((lineGlitchDistance), ((lineDistanceEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(rgbSplitGlitch.lineScope)).UpdateParam((lineGlitchScope), ((lineScopeEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(rgbSplitGlitch.maskScope)).UpdateParam((lineMaskScope), ((maskScopeEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(rgbSplitGlitch.minWidth)).UpdateParam((lineMinWidth), ((minWidthEnable ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_001e:
				goto __obf_state_222_1;


		}

		private unsafe void TryGetGlitch(bool onlyGet = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(glitch) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(Glitch)), out glitch, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void InitGlitch()
		{
						goto __obf_state_223_default;
			__obf_state_223_1:
				glitchEnable = glitch.active;
				(glitchJitterIntensityEnable, glitchJitterIntensity) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(glitch.jitterIntensity));
				(glitchJitterFrequencyEnable, glitchJitterFrequency) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(glitch.jitterFrequency));
				(glitchJitterAmountEnable, glitchJitterAmount) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(glitch.jitterAmount));
				return;
			__obf_state_223_default:
				((VolumeControllerBase)(this)).TryGetGlitch((((byte)(1))) != 0);
				if ((UnityEngine.Object)(glitch) != (UnityEngine.Object)(null))
				{
					goto __obf_state_223_1;
				}
				return;


		}

		private void UpdateGlitch()
		{
						goto __obf_state_224_default;
			__obf_state_224_2:
				((VolumeParameter<float>)(glitch.jitterIntensity)).UpdateParam((glitchJitterIntensity), ((glitchJitterIntensityEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(glitch.jitterFrequency)).UpdateParam((glitchJitterFrequency), ((glitchJitterFrequencyEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(glitch.jitterAmount)).UpdateParam((glitchJitterAmount), ((glitchJitterAmountEnable ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_224_3:
				if (!glitch.active.Equals(glitchEnable))
				{
					goto __obf_state_224_1;
				}
				goto IL_0086;
			__obf_state_224_default:
				if ((UnityEngine.Object)(glitch) != (UnityEngine.Object)(null))
				{
					goto __obf_state_224_3;
				}
				return;
			__obf_state_224_1:
				{
					glitch.active = glitchEnable;
					goto IL_0086;
				}
			IL_0086:
				goto __obf_state_224_2;


		}

		private unsafe void TryGetTwitch(bool onlyGet = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(Twitch)), out twitch, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(twitch) == (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void InitTwitch()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					twitchEnable = twitch.active;
					(twitchVFreqEnable, twitchVFreq) = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(twitch.twitchVFreq));
					return;
				}
				((VolumeControllerBase)(this)).TryGetTwitch((((byte)(1))) != 0);
				if ((UnityEngine.Object)(twitch) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void UpdateTwitch()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((VolumeParameter<float>)(twitch.twitchVFreq)).UpdateParam((twitchVFreq), ((twitchVFreqEnable ? ((byte)1) : ((byte)0))) != 0);
					return;
				default:
					if ((UnityEngine.Object)(twitch) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (!twitch.active.Equals(twitchEnable))
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					twitch.active = twitchEnable;
					break;
				}
				num = 3;
			}
		}

		private unsafe void TryGetDistortCustom(bool onlyGet = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(distortCustom) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(DistortCustom)), out distortCustom, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void InitDistortCustom()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((VolumeControllerBase)(this)).TryGetDistortCustom((((byte)(1))) != 0);
					if ((UnityEngine.Object)(distortCustom) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
				{
					distortCustomEnable = distortCustom.active;
					(bool, float) tuple = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(distortCustom.uvAddOffsetX));
					uvAddOffsetXEnable = tuple.Item1;
					uvAddOffsetX = tuple.Item2;
					tuple = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(distortCustom.uvAddOffsetY));
					uvAddOffsetYEnable = tuple.Item1;
					uvAddOffsetY = tuple.Item2;
					tuple = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<float>)(distortCustom.warpIntensity));
					warpIntensityEnable = tuple.Item1;
					warpIntensity = tuple.Item2;
					(bool, Vector2) tuple2 = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<Vector2>)(distortCustom.warpVelocityFlow));
					warpVelocityFlowEnable = tuple2.Item1;
					warpVelocityFlow = tuple2.Item2;
					(bool, Vector4) tuple3 = ((VolumeControllerBase)(this)).GetVolumeParam((VolumeParameter<Vector4>)(distortCustom.warpTexTillingOffset));
					warpTexTillingOffsetEnable = tuple3.Item1;
					warpTexTillingOffset = tuple3.Item2;
					warpTexEnable = ((VolumeParameter)(distortCustom.warpTex)).overrideState;
					warpTex = ((VolumeParameter<Texture>)(distortCustom.warpTex)).value;
					warpMaskEnable = ((VolumeParameter)(distortCustom.warpMask)).overrideState;
					warpMask = ((VolumeParameter<Texture>)(distortCustom.warpMask)).value;
					return;
				}
				}
				num = 0;
			}
		}

		private void UpdateDistortCustom()
		{
						goto __obf_state_225_default;
			__obf_state_225_8:
				((VolumeParameter<float>)(distortCustom.uvAddOffsetX)).UpdateParam((uvAddOffsetX), ((uvAddOffsetXEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(distortCustom.uvAddOffsetY)).UpdateParam((uvAddOffsetY), ((uvAddOffsetYEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(distortCustom.warpIntensity)).UpdateParam((warpIntensity), ((warpIntensityEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<Vector2>)(distortCustom.warpVelocityFlow)).UpdateParam((warpVelocityFlow), ((warpVelocityFlowEnable ? ((byte)1) : ((byte)0))) != 0);
				if ((VolumeParameter<Texture>)(distortCustom.warpTex) != (Texture)(null))
				{
					goto __obf_state_225_10;
				}
				return;
			__obf_state_225_6:
				if (((VolumeParameter)(distortCustom.warpTex)).overrideState == warpTexEnable)
				{
					goto __obf_state_225_1;
				}
				goto IL_004d;
			__obf_state_225_1:
				if (!((VolumeParameter<Texture>)(distortCustom.warpTex)).value.Equals(warpTex))
				{
					goto IL_004d;
				}
				goto IL_0322;
			__obf_state_225_12:
				distortCustom.active = distortCustomEnable;
				goto IL_02bd;
			__obf_state_225_2:
				((VolumeParameter<Vector4>)(distortCustom.warpTexTillingOffset)).UpdateParam((warpTexTillingOffset), ((warpTexTillingOffsetEnable ? ((byte)1) : ((byte)0))) != 0);
				if (((VolumeParameter)(distortCustom.warpMask)).overrideState == warpMaskEnable)
				{
					goto __obf_state_225_3;
				}
				goto IL_0045;
			__obf_state_225_7:
				if ((UnityEngine.Object)(((VolumeParameter<Texture>)(distortCustom.warpMask)).value) != (UnityEngine.Object)(null))
				{
					goto __obf_state_225_6;
				}
				return;
			__obf_state_225_3:
				if (!((VolumeParameter<Texture>)(distortCustom.warpMask)).value.Equals(warpMask))
				{
					goto IL_0045;
				}
				return;
			__obf_state_225_4:
				((VolumeParameter)(distortCustom.warpTex)).overrideState = ((warpTexEnable ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<Texture>)(distortCustom.warpTex)).value = (Texture)(warpTex);
				goto IL_0322;
			__obf_state_225_9:
				((VolumeParameter)(distortCustom.warpMask)).overrideState = ((warpMaskEnable ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<Texture>)(distortCustom.warpMask)).value = (Texture)(warpMask);
				return;
			__obf_state_225_5:
				if ((VolumeParameter<Texture>)(distortCustom.warpMask) != (Texture)(null))
				{
					goto __obf_state_225_7;
				}
				return;
			__obf_state_225_default:
				if ((UnityEngine.Object)(distortCustom) != (UnityEngine.Object)(null))
				{
					goto __obf_state_225_11;
				}
				return;
			__obf_state_225_11:
				if (!distortCustom.active.Equals(distortCustomEnable))
				{
					goto __obf_state_225_12;
				}
				goto IL_02bd;
			__obf_state_225_10:
				{
					if ((VolumeParameter<Texture>)(distortCustom.warpTex) != (Texture)(null))
					{
						goto __obf_state_225_5;
					}
					return;
				}
			IL_02bd:
				goto __obf_state_225_8;
			IL_0322:
				goto __obf_state_225_2;
			IL_004d:
				goto __obf_state_225_4;
			IL_0045:
				goto __obf_state_225_9;


		}

		private unsafe void TryGetAutoExposure(bool onlyGet = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(autoExposureOverride) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(AutoExposureOverride)), out autoExposureOverride, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void InitAutoExposure()
		{
			int num = 5;
			VolumeControllerBase volumeControllerBase4 = default;
			VolumeControllerBase volumeControllerBase6 = default;
			int num5 = default;
			VolumeControllerBase volumeControllerBase2 = default;
			VolumeControllerBase volumeControllerBase5 = default;
			int num4 = default;
			while (true)
			{
				VolumeControllerBase volumeControllerBase3;
				int num3;
				VolumeControllerBase volumeControllerBase;
				int num2;
				switch (num)
				{
				case 0:
					volumeControllerBase3 = volumeControllerBase4;
					num3 = 0;
					goto IL_04a6;
				case 6:
					volumeControllerBase6.animateSamplePositions = (byte)num5 != 0;
					responseEnable = ((VolumeParameter)(autoExposureOverride.response)).overrideState;
					response = ((VolumeParameter<float>)(autoExposureOverride.response)).value;
					clampingEnabledEnable = ((VolumeParameter)(autoExposureOverride.clampingEnabled)).overrideState;
					if (((VolumeParameter<AutoExposureMode>)(autoExposureOverride.clampingEnabled)).value != (AutoExposureMode)(1))
					{
						volumeControllerBase4 = this;
						num = 0;
					}
					else
					{
						volumeControllerBase4 = this;
						num = 4;
					}
					break;
				default:
					((VolumeControllerBase)(this)).TryGetAutoExposure((((byte)(1))) != 0);
					if ((UnityEngine.Object)(autoExposureOverride) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 3:
					volumeControllerBase = volumeControllerBase2;
					num2 = 1;
					goto IL_047f;
				case 1:
					autoExposureOverrideEnable = autoExposureOverride.active;
					modeEnable = ((VolumeParameter)(autoExposureOverride.mode)).overrideState;
					mode = ((VolumeParameter<AutoExposureMode>)(autoExposureOverride.mode)).value;
					evMinEnable = ((VolumeParameter)(autoExposureOverride.evMin)).overrideState;
					evMin = ((VolumeParameter<float>)(autoExposureOverride.evMin)).value;
					evMaxEnable = ((VolumeParameter)(autoExposureOverride.evMax)).overrideState;
					evMax = ((VolumeParameter<float>)(autoExposureOverride.evMax)).value;
					evCompensationEnable = ((VolumeParameter)(autoExposureOverride.evCompensation)).overrideState;
					evCompensation = ((VolumeParameter<float>)(autoExposureOverride.evCompensation)).value;
					compensationCurveParameterEnable = ((VolumeParameter)(autoExposureOverride.compensationCurveParameter)).overrideState;
					compensationCurveParameter = ((VolumeParameter<TextureCurve>)(autoExposureOverride.compensationCurveParameter)).value;
					adaptationModeEnable = ((VolumeParameter)(autoExposureOverride.adaptationMode)).overrideState;
					adaptationMode = ((VolumeParameter<AutoExposureAdaptationMode>)(autoExposureOverride.adaptationMode)).value;
					darkToLightSpeedEnable = ((VolumeParameter)(autoExposureOverride.darkToLightSpeed)).overrideState;
					darkToLightSpeed = ((VolumeParameter<float>)(autoExposureOverride.darkToLightSpeed)).value;
					lightToDarkSpeedEnable = ((VolumeParameter)(autoExposureOverride.lightToDarkSpeed)).overrideState;
					lightToDarkSpeed = ((VolumeParameter<float>)(autoExposureOverride.lightToDarkSpeed)).value;
					meteringMaskModeEnable = ((VolumeParameter)(autoExposureOverride.meteringMaskMode)).overrideState;
					meteringMaskMode = ((VolumeParameter<AutoExposureMeteringMaskMode>)(autoExposureOverride.meteringMaskMode)).value;
					meteringMaskTextureEnable = ((VolumeParameter)(autoExposureOverride.meteringMaskTexture)).overrideState;
					meteringMaskTexture = ((VolumeParameter<Texture>)(autoExposureOverride.meteringMaskTexture)).value;
					meteringProceduralFalloffEnable = ((VolumeParameter)(autoExposureOverride.meteringProceduralFalloff)).overrideState;
					meteringProceduralFalloff = ((VolumeParameter<float>)(autoExposureOverride.meteringProceduralFalloff)).value;
					sampleCountEnable = ((VolumeParameter)(autoExposureOverride.sampleCount)).overrideState;
					sampleCount = ((VolumeParameter<int>)(autoExposureOverride.sampleCount)).value;
					animateSamplePositionsEnable = ((VolumeParameter)(autoExposureOverride.animateSamplePositions)).overrideState;
					if (((VolumeParameter<AutoExposureMode>)(autoExposureOverride.animateSamplePositions)).value != (AutoExposureMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						volumeControllerBase2 = this;
						num = 2;
					}
					else
					{
						volumeControllerBase2 = this;
						num = 3;
					}
					break;
				case 7:
					volumeControllerBase5.clampingEnabled = (byte)num4 != 0;
					clampingBracketEnable = ((VolumeParameter)(autoExposureOverride.clampingBracket)).overrideState;
					clampingBracket = ((VolumeParameter<float>)(autoExposureOverride.clampingBracket)).value;
					return;
				case 4:
					volumeControllerBase3 = volumeControllerBase4;
					num3 = 1;
					goto IL_04a6;
				case 2:
					{
						volumeControllerBase = volumeControllerBase2;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_047f;
					}
					IL_047f:
					num5 = num2;
					volumeControllerBase6 = volumeControllerBase;
					num = 6;
					break;
					IL_04a6:
					num4 = num3;
					volumeControllerBase5 = volumeControllerBase3;
					num = 7;
					break;
				}
			}
		}

		private void UpdateAutoExposure()
		{
			int num = 1;
			AutoExposureModeParameter autoExposureModeParameter5 = default;
			AutoExposureModeParameter autoExposureModeParameter2 = default;
			AutoExposureModeParameter autoExposureModeParameter6 = default;
			int num5 = default;
			AutoExposureModeParameter autoExposureModeParameter3 = default;
			int num3 = default;
			while (true)
			{
				AutoExposureModeParameter autoExposureModeParameter4;
				int num4;
				AutoExposureModeParameter autoExposureModeParameter;
				int num2;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(autoExposureOverride) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					return;
				case 8:
					autoExposureModeParameter4 = autoExposureModeParameter5;
					num4 = 0;
					break;
				case 0:
					autoExposureModeParameter = autoExposureModeParameter2;
					num2 = 1;
					goto IL_048a;
				case 4:
				{
					((VolumeParameter)(autoExposureOverride.mode)).overrideState = ((modeEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<AutoExposureMode>)(autoExposureOverride.mode)).value = (AutoExposureMode)((int)mode);
					((VolumeParameter)(autoExposureOverride.evMin)).overrideState = ((evMinEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(autoExposureOverride.evMin)).value = (evMin);
					((VolumeParameter)(autoExposureOverride.evMax)).overrideState = ((evMaxEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(autoExposureOverride.evMax)).value = (evMax);
					((VolumeParameter)(autoExposureOverride.evCompensation)).overrideState = ((evCompensationEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(autoExposureOverride.evCompensation)).value = (evCompensation);
					((VolumeParameter)(autoExposureOverride.compensationCurveParameter)).overrideState = ((compensationCurveParameterEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<TextureCurve>)(autoExposureOverride.compensationCurveParameter)).value = (TextureCurve)(compensationCurveParameter);
					((VolumeParameter)(autoExposureOverride.adaptationMode)).overrideState = ((adaptationModeEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<AutoExposureAdaptationMode>)(autoExposureOverride.adaptationMode)).value = (AutoExposureAdaptationMode)((int)adaptationMode);
					((VolumeParameter)(autoExposureOverride.darkToLightSpeed)).overrideState = ((darkToLightSpeedEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(autoExposureOverride.darkToLightSpeed)).value = (darkToLightSpeed);
					((VolumeParameter)(autoExposureOverride.lightToDarkSpeed)).overrideState = ((lightToDarkSpeedEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(autoExposureOverride.lightToDarkSpeed)).value = (lightToDarkSpeed);
					((VolumeParameter)(autoExposureOverride.meteringMaskMode)).overrideState = ((meteringMaskModeEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<AutoExposureMeteringMaskMode>)(autoExposureOverride.meteringMaskMode)).value = (AutoExposureMeteringMaskMode)((int)meteringMaskMode);
					((VolumeParameter)(autoExposureOverride.meteringMaskTexture)).overrideState = ((meteringMaskTextureEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<Texture>)(autoExposureOverride.meteringMaskTexture)).value = (Texture)(meteringMaskTexture);
					((VolumeParameter)(autoExposureOverride.meteringProceduralFalloff)).overrideState = ((meteringProceduralFalloffEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(autoExposureOverride.meteringProceduralFalloff)).value = (meteringProceduralFalloff);
					((VolumeParameter)(autoExposureOverride.sampleCount)).overrideState = ((sampleCountEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<int>)(autoExposureOverride.sampleCount)).value = (sampleCount);
					((VolumeParameter)(autoExposureOverride.animateSamplePositions)).overrideState = ((animateSamplePositionsEnable ? ((byte)1) : ((byte)0))) != 0;
					AutoExposureModeParameter autoExposureModeParameter8 = autoExposureOverride.animateSamplePositions;
					if (!animateSamplePositions)
					{
						autoExposureModeParameter2 = autoExposureModeParameter8;
						num = 2;
					}
					else
					{
						autoExposureModeParameter2 = autoExposureModeParameter8;
						num = 0;
					}
					continue;
				}
				case 7:
					autoExposureOverride.active = autoExposureOverrideEnable;
					goto IL_0355;
				case 9:
				{
					((VolumeParameter<AutoExposureMode>)(autoExposureModeParameter6)).value = (AutoExposureMode)(num5);
					((VolumeParameter)(autoExposureOverride.response)).overrideState = ((responseEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(autoExposureOverride.response)).value = (response);
					((VolumeParameter)(autoExposureOverride.clampingEnabled)).overrideState = ((clampingEnabledEnable ? ((byte)1) : ((byte)0))) != 0;
					AutoExposureModeParameter autoExposureModeParameter7 = autoExposureOverride.clampingEnabled;
					if (!clampingEnabled)
					{
						autoExposureModeParameter5 = autoExposureModeParameter7;
						num = 8;
					}
					else
					{
						autoExposureModeParameter5 = autoExposureModeParameter7;
						num = 3;
					}
					continue;
				}
				case 3:
					autoExposureModeParameter4 = autoExposureModeParameter5;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 5:
					((VolumeParameter<AutoExposureMode>)(autoExposureModeParameter3)).value = (AutoExposureMode)(num3);
					((VolumeParameter)(autoExposureOverride.clampingBracket)).overrideState = ((clampingBracketEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(autoExposureOverride.clampingBracket)).value = (clampingBracket);
					return;
				case 2:
					autoExposureModeParameter = autoExposureModeParameter2;
					num2 = 0;
					goto IL_048a;
				case 6:
					{
						if (!autoExposureOverride.active.Equals(autoExposureOverrideEnable))
						{
							num = 7;
							continue;
						}
						goto IL_0355;
					}
					IL_048a:
					num5 = num2;
					autoExposureModeParameter6 = autoExposureModeParameter;
					num = 9;
					continue;
					IL_0355:
					num = 4;
					continue;
				}
				num3 = num4;
				autoExposureModeParameter3 = autoExposureModeParameter4;
				num = 5;
			}
		}

		private unsafe void TryGetGTAO(bool onlyGet = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(gtao) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(GTAO)), out gtao, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void InitGTAO()
		{
						goto __obf_state_226_default;
			__obf_state_226_1:
				gtaoEnable = gtao.active;
				deferredHintEnable = ((VolumeParameter)(gtao.DeferredHint)).overrideState;
				deferredHint = ((VolumeParameter<GroundTruthAmbientOcclusionSettings.RenderPath>)(gtao.DeferredHint)).value;
				intensityEnable = ((VolumeParameter)(gtao.Intensity)).overrideState;
				intensity = ((VolumeParameter<float>)(gtao.Intensity)).value;
				directLightingStrengthEnable = ((VolumeParameter)(gtao.DirectLightingStrength)).overrideState;
				directLightingStrength = ((VolumeParameter<float>)(gtao.DirectLightingStrength)).value;
				powExponentEnable = ((VolumeParameter)(gtao.PowExponent)).overrideState;
				powExponent = ((VolumeParameter<float>)(gtao.PowExponent)).value;
				biasEnable = ((VolumeParameter)(gtao.Bias)).overrideState;
				bias = ((VolumeParameter<float>)(gtao.Bias)).value;
				viewRadiusEnable = ((VolumeParameter)(gtao.ViewRadius)).overrideState;
				viewRadius = ((VolumeParameter<float>)(gtao.ViewRadius)).value;
				radiusTotalMultipleEnable = ((VolumeParameter)(gtao.RadiusTotalMultiple)).overrideState;
				radiusTotalMultiple = ((VolumeParameter<float>)(gtao.RadiusTotalMultiple)).value;
				thicknessEnable = ((VolumeParameter)(gtao.Thickness)).overrideState;
				thickness = ((VolumeParameter<float>)(gtao.Thickness)).value;
				fadeStartEnable = ((VolumeParameter)(gtao.FadeStart)).overrideState;
				fadeStart = ((VolumeParameter<float>)(gtao.FadeStart)).value;
				fadeLengthEnable = ((VolumeParameter)(gtao.FadeLength)).overrideState;
				fadeLength = ((VolumeParameter<float>)(gtao.FadeLength)).value;
				useTemporalFilterEnable = ((VolumeParameter)(gtao.UseTemporalFilter)).overrideState;
				useTemporalFilter = ((VolumeParameter<bool>)(gtao.UseTemporalFilter)).value;
				sourceEnable = ((VolumeParameter)(gtao.Source)).overrideState;
				source = ((VolumeParameter<GroundTruthAmbientOcclusionSettings.DepthSource>)(gtao.Source)).value;
				normalQualityEnable = ((VolumeParameter)(gtao.NormalSamples)).overrideState;
				normalQuality = ((VolumeParameter<GroundTruthAmbientOcclusionSettings.NormalQuality>)(gtao.NormalSamples)).value;
				downsampleEnable = ((VolumeParameter)(gtao.Downsample)).overrideState;
				downsample = ((VolumeParameter<bool>)(gtao.Downsample)).value;
				qualityEnable = ((VolumeParameter)(gtao.Quality)).overrideState;
				quality = ((VolumeParameter<GroundTruthAmbientOcclusionSettings.QualityLevel>)(gtao.Quality)).value;
				return;
			__obf_state_226_default:
				((VolumeControllerBase)(this)).TryGetGTAO((((byte)(1))) != 0);
				if ((UnityEngine.Object)(gtao) != (UnityEngine.Object)(null))
				{
					goto __obf_state_226_1;
				}
				return;


		}

		private void UpdateGTAO()
		{
						goto __obf_state_227_default;
			__obf_state_227_2:
				gtao.active = gtaoEnable;
				((VolumeParameter)(gtao.enable)).overrideState = ((gtaoEnable ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<bool>)(gtao.enable)).value = ((gtaoEnable ? ((byte)1) : ((byte)0))) != 0;
				goto IL_03ef;
			__obf_state_227_default:
				if ((UnityEngine.Object)(gtao) != (UnityEngine.Object)(null))
				{
					goto __obf_state_227_1;
				}
				return;
			__obf_state_227_1:
				if (!gtao.active.Equals(gtaoEnable))
				{
					goto __obf_state_227_2;
				}
				goto IL_03ef;
			__obf_state_227_3:
				{
					((VolumeParameter)(gtao.DeferredHint)).overrideState = ((deferredHintEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<GroundTruthAmbientOcclusionSettings.RenderPath>)(gtao.DeferredHint)).value = (GroundTruthAmbientOcclusionSettings.RenderPath)((int)deferredHint);
					((VolumeParameter)(gtao.Intensity)).overrideState = ((intensityEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(gtao.Intensity)).value = (intensity);
					((VolumeParameter)(gtao.DirectLightingStrength)).overrideState = ((directLightingStrengthEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(gtao.DirectLightingStrength)).value = (directLightingStrength);
					((VolumeParameter)(gtao.PowExponent)).overrideState = ((powExponentEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(gtao.PowExponent)).value = (powExponent);
					((VolumeParameter)(gtao.Bias)).overrideState = ((biasEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(gtao.Bias)).value = (bias);
					((VolumeParameter)(gtao.ViewRadius)).overrideState = ((viewRadiusEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(gtao.ViewRadius)).value = (viewRadius);
					((VolumeParameter)(gtao.RadiusTotalMultiple)).overrideState = ((radiusTotalMultipleEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(gtao.RadiusTotalMultiple)).value = (radiusTotalMultiple);
					((VolumeParameter)(gtao.Thickness)).overrideState = ((thicknessEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(gtao.Thickness)).value = (thickness);
					((VolumeParameter)(gtao.FadeStart)).overrideState = ((fadeStartEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(gtao.FadeStart)).value = (fadeStart);
					((VolumeParameter)(gtao.FadeLength)).overrideState = ((fadeLengthEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<float>)(gtao.FadeLength)).value = (fadeLength);
					((VolumeParameter)(gtao.UseTemporalFilter)).overrideState = ((useTemporalFilterEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<bool>)(gtao.UseTemporalFilter)).value = ((useTemporalFilter ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter)(gtao.Source)).overrideState = ((sourceEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<GroundTruthAmbientOcclusionSettings.DepthSource>)(gtao.Source)).value = (GroundTruthAmbientOcclusionSettings.DepthSource)((int)source);
					((VolumeParameter)(gtao.NormalSamples)).overrideState = ((normalQualityEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<GroundTruthAmbientOcclusionSettings.NormalQuality>)(gtao.NormalSamples)).value = (GroundTruthAmbientOcclusionSettings.NormalQuality)((int)normalQuality);
					((VolumeParameter)(gtao.Downsample)).overrideState = ((downsampleEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<bool>)(gtao.Downsample)).value = ((downsample ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter)(gtao.Quality)).overrideState = ((qualityEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<GroundTruthAmbientOcclusionSettings.QualityLevel>)(gtao.Quality)).value = (GroundTruthAmbientOcclusionSettings.QualityLevel)((int)quality);
					return;
				}
			IL_03ef:
				goto __obf_state_227_3;


		}

		private unsafe void TryGetCapsuleAO(bool onlyGet = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(capsuleAO) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(CapsuleAO)), out capsuleAO, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void InitCapsuleAO()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((VolumeControllerBase)(this)).TryGetCapsuleAO((((byte)(1))) != 0);
					if ((UnityEngine.Object)(capsuleAO) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					capsuleAOEnable = capsuleAO.active;
					LuminanceBlendEnale = ((VolumeParameter)(capsuleAO.LuminanceBlend)).overrideState;
					LuminanceBlend = ((VolumeParameter<float>)(capsuleAO.LuminanceBlend)).value;
					AOScaleEnale = ((VolumeParameter)(capsuleAO.AOScale)).overrideState;
					AOScale = ((VolumeParameter<float>)(capsuleAO.AOScale)).value;
					ShadowIntensityEnale = ((VolumeParameter)(capsuleAO.ShadowIntensity)).overrideState;
					ShadowIntensity = ((VolumeParameter<float>)(capsuleAO.ShadowIntensity)).value;
					ShadowSharpnessEnale = ((VolumeParameter)(capsuleAO.ShadowSharpness)).overrideState;
					ShadowSharpness = ((VolumeParameter<float>)(capsuleAO.ShadowSharpness)).value;
					AOIntensityEnale = ((VolumeParameter)(capsuleAO.AOIntensity)).overrideState;
					AOIntensity = ((VolumeParameter<float>)(capsuleAO.AOIntensity)).value;
					GlobalCapsuleRadiusEnale = ((VolumeParameter)(capsuleAO.GlobalCapsuleRadius)).overrideState;
					GlobalCapsuleRadius = ((VolumeParameter<float>)(capsuleAO.GlobalCapsuleRadius)).value;
					return;
				}
				num = 1;
			}
		}

		private void UpdateCapsuleAO()
		{
						goto __obf_state_228_default;
			__obf_state_228_3:
				if (!capsuleAO.active.Equals(capsuleAOEnable))
				{
					goto __obf_state_228_0;
				}
				goto IL_018f;
			__obf_state_228_1:
				((VolumeParameter)(capsuleAO.LuminanceBlend)).overrideState = ((LuminanceBlendEnale ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<float>)(capsuleAO.LuminanceBlend)).value = (LuminanceBlend);
				((VolumeParameter)(capsuleAO.AOScale)).overrideState = ((AOScaleEnale ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<float>)(capsuleAO.AOScale)).value = (AOScale);
				((VolumeParameter)(capsuleAO.ShadowIntensity)).overrideState = ((ShadowIntensityEnale ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<float>)(capsuleAO.ShadowIntensity)).value = (ShadowIntensity);
				((VolumeParameter)(capsuleAO.ShadowSharpness)).overrideState = ((ShadowSharpnessEnale ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<float>)(capsuleAO.ShadowSharpness)).value = (ShadowSharpness);
				((VolumeParameter)(capsuleAO.AOIntensity)).overrideState = ((AOIntensityEnale ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<float>)(capsuleAO.AOIntensity)).value = (AOIntensity);
				((VolumeParameter)(capsuleAO.GlobalCapsuleRadius)).overrideState = ((GlobalCapsuleRadiusEnale ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<float>)(capsuleAO.GlobalCapsuleRadius)).value = (GlobalCapsuleRadius);
				return;
			__obf_state_228_0:
				capsuleAO.active = capsuleAOEnable;
				((VolumeParameter)(capsuleAO.enable)).overrideState = ((capsuleAOEnable ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<bool>)(capsuleAO.enable)).value = ((capsuleAOEnable ? ((byte)1) : ((byte)0))) != 0;
				goto IL_018f;
			__obf_state_228_default:
				{
					if ((UnityEngine.Object)(capsuleAO) != (UnityEngine.Object)(null))
					{
						goto __obf_state_228_3;
					}
					return;
				}
			IL_018f:
				goto __obf_state_228_1;


		}

		private unsafe void TryGetAOFusion(bool onlyGet = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(AOFusionVolume)), out aoFusionVolume, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(aoFusionVolume) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void InitAOFusion()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((VolumeControllerBase)(this)).TryGetAOFusion((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if ((UnityEngine.Object)(aoFusionVolume) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					aoFusionVolumeEnable = aoFusionVolume.active;
					caoAOScaleEnable = ((VolumeParameter)(aoFusionVolume.caoAOScale)).overrideState;
					caoAOScale = ((VolumeParameter<float>)(aoFusionVolume.caoAOScale)).value;
					caoAOIntensityEnable = ((VolumeParameter)(aoFusionVolume.caoAOIntensity)).overrideState;
					caoAOIntensity = ((VolumeParameter<float>)(aoFusionVolume.caoAOIntensity)).value;
					caoGlobalCapsuleRadiusEnable = ((VolumeParameter)(aoFusionVolume.caoGlobalCapsuleRadius)).overrideState;
					caoGlobalCapsuleRadius = ((VolumeParameter<float>)(aoFusionVolume.caoGlobalCapsuleRadius)).value;
					return;
				}
				num = 0;
			}
		}

		private void UpdateAOFusion()
		{
						goto __obf_state_229_default;
			__obf_state_229_default:
				if ((UnityEngine.Object)(aoFusionVolume) != (UnityEngine.Object)(null))
				{
					goto __obf_state_229_0;
				}
				return;
			__obf_state_229_0:
				if (aoFusionVolume.active.Equals(aoFusionVolumeEnable))
				{
					goto __obf_state_229_2;
				}
				goto IL_0064;
			__obf_state_229_4:
				((VolumeParameter)(aoFusionVolume.caoAOScale)).overrideState = ((caoAOScaleEnable ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<float>)(aoFusionVolume.caoAOScale)).value = (caoAOScale);
				((VolumeParameter)(aoFusionVolume.caoAOIntensity)).overrideState = ((caoAOIntensityEnable ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<float>)(aoFusionVolume.caoAOIntensity)).value = (caoAOIntensity);
				((VolumeParameter)(aoFusionVolume.caoGlobalCapsuleRadius)).overrideState = ((caoGlobalCapsuleRadiusEnable ? ((byte)1) : ((byte)0))) != 0;
				((VolumeParameter<float>)(aoFusionVolume.caoGlobalCapsuleRadius)).value = (caoGlobalCapsuleRadius);
				return;
			__obf_state_229_2:
				if (!((VolumeParameter<bool>)(aoFusionVolume.enable)).value.Equals(aoFusionVolumeEnable))
				{
					goto IL_0064;
				}
				goto IL_006c;
			__obf_state_229_1:
				{
					aoFusionVolume.active = aoFusionVolumeEnable;
					((VolumeParameter)(aoFusionVolume.enable)).overrideState = ((aoFusionVolumeEnable ? ((byte)1) : ((byte)0))) != 0;
					((VolumeParameter<bool>)(aoFusionVolume.enable)).value = ((aoFusionVolumeEnable ? ((byte)1) : ((byte)0))) != 0;
					goto IL_006c;
				}
			IL_006c:
				goto __obf_state_229_4;
			IL_0064:
				goto __obf_state_229_1;


		}

		private unsafe void TryGetPerObjectShadowVolume(bool onlyGet = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(perObjectShadowVolume) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(PerObjectShadowVolume)), out perObjectShadowVolume, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void InitPerObjectShadowVolume()
		{
						goto __obf_state_230_default;
			__obf_state_230_0:
				perObjectShadowVolumeEnable = perObjectShadowVolume.active;
				specialControlEnable = ((VolumeParameter)(perObjectShadowVolume.specialControl)).overrideState;
				specialControl = ((VolumeParameter<bool>)(perObjectShadowVolume.specialControl)).value;
				shadowIntensityEnable = ((VolumeParameter)(perObjectShadowVolume.shadowIntensity)).overrideState;
				shadowIntensity = ((VolumeParameter<float>)(perObjectShadowVolume.shadowIntensity)).value;
				depthBiasEnable = ((VolumeParameter)(perObjectShadowVolume.depthBias)).overrideState;
				depthBias = ((VolumeParameter<float>)(perObjectShadowVolume.depthBias)).value;
				normalBiasEnable = ((VolumeParameter)(perObjectShadowVolume.normalBias)).overrideState;
				normalBias = ((VolumeParameter<float>)(perObjectShadowVolume.normalBias)).value;
				return;
			__obf_state_230_default:
				((VolumeControllerBase)(this)).TryGetPerObjectShadowVolume((((byte)(1))) != 0);
				if ((UnityEngine.Object)(perObjectShadowVolume) != (UnityEngine.Object)(null))
				{
					goto __obf_state_230_0;
				}
				return;


		}

		private void UpdatePerObjectShadowVolume()
		{
						goto __obf_state_231_default;
			__obf_state_231_1:
				perObjectShadowVolume.active = perObjectShadowVolumeEnable;
				goto IL_002e;
			__obf_state_231_0:
				if (!perObjectShadowVolume.active.Equals(perObjectShadowVolumeEnable))
				{
					goto __obf_state_231_1;
				}
				goto IL_002e;
			__obf_state_231_default:
				if ((UnityEngine.Object)(perObjectShadowVolume) != (UnityEngine.Object)(null))
				{
					goto __obf_state_231_0;
				}
				return;
			__obf_state_231_2:
				{
					((VolumeParameter<bool>)(perObjectShadowVolume.specialControl)).UpdateParam(((specialControl ? ((byte)1) : ((byte)0))) != 0, ((specialControlEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(perObjectShadowVolume.shadowIntensity)).UpdateParam((shadowIntensity), ((shadowIntensityEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(perObjectShadowVolume.depthBias)).UpdateParam((depthBias), ((depthBiasEnable ? ((byte)1) : ((byte)0))) != 0);
					((VolumeParameter<float>)(perObjectShadowVolume.normalBias)).UpdateParam((normalBias), ((normalBiasEnable ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_002e:
				goto __obf_state_231_2;


		}

		private unsafe void TryGetExponentialHeightFog(bool onlyGet = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VolumeControllerBase)(this)).TryAddOrGet((Type)(typeof(ExponentialHeightFogVolume)), out exponentialHeightFog, ((onlyGet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(exponentialHeightFog) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void InitExponentialHeightFog()
		{
						goto __obf_state_232_default;
			__obf_state_232_0:
				exponentialHeightFogEnable = exponentialHeightFog.active;
				fogDensityEnable = ((VolumeParameter)(exponentialHeightFog.fogDensity)).overrideState;
				fogDensity = ((VolumeParameter<float>)(exponentialHeightFog.fogDensity)).value;
				fogHeightFalloffEnable = ((VolumeParameter)(exponentialHeightFog.fogHeightFalloff)).overrideState;
				fogHeightFalloff = ((VolumeParameter<float>)(exponentialHeightFog.fogHeightFalloff)).value;
				fogHeightOffsetEnable = ((VolumeParameter)(exponentialHeightFog.fogHeightOffset)).overrideState;
				fogHeightOffset = ((VolumeParameter<float>)(exponentialHeightFog.fogHeightOffset)).value;
				fogInscatteringColorEnable = ((VolumeParameter)(exponentialHeightFog.fogInscatteringColor)).overrideState;
				fogInscatteringColor = ((VolumeParameter<Color>)(exponentialHeightFog.fogInscatteringColor)).value;
				skyAtmosphereAmbientContributionColorScaleEnable = ((VolumeParameter)(exponentialHeightFog.skyAtmosphereAmbientContributionColorScale)).overrideState;
				skyAtmosphereAmbientContributionColorScale = ((VolumeParameter<Color>)(exponentialHeightFog.skyAtmosphereAmbientContributionColorScale)).value;
				distanceMaxEnable = ((VolumeParameter)(exponentialHeightFog.distanceMax)).overrideState;
				distanceMax = ((VolumeParameter<float>)(exponentialHeightFog.distanceMax)).value;
				fogMaxOpacityEnable = ((VolumeParameter)(exponentialHeightFog.fogMaxOpacity)).overrideState;
				fogMaxOpacity = ((VolumeParameter<float>)(exponentialHeightFog.fogMaxOpacity)).value;
				startDistanceEnable = ((VolumeParameter)(exponentialHeightFog.startDistance)).overrideState;
				startDistance = ((VolumeParameter<float>)(exponentialHeightFog.startDistance)).value;
				endDistanceEnable = ((VolumeParameter)(exponentialHeightFog.endDistance)).overrideState;
				endDistance = ((VolumeParameter<float>)(exponentialHeightFog.endDistance)).value;
				fogCutoffDistanceEnable = ((VolumeParameter)(exponentialHeightFog.fogCutoffDistance)).overrideState;
				fogCutoffDistance = ((VolumeParameter<float>)(exponentialHeightFog.fogCutoffDistance)).value;
				secondFogDensityEnable = ((VolumeParameter)(exponentialHeightFog.secondFogDensity)).overrideState;
				secondFogDensity = ((VolumeParameter<float>)(exponentialHeightFog.secondFogDensity)).value;
				secondFogHeightFalloffEnable = ((VolumeParameter)(exponentialHeightFog.secondFogHeightFalloff)).overrideState;
				secondFogHeightFalloff = ((VolumeParameter<float>)(exponentialHeightFog.secondFogHeightFalloff)).value;
				secondFogHeightOffsetEnable = ((VolumeParameter)(exponentialHeightFog.secondFogHeightOffset)).overrideState;
				secondFogHeightOffset = ((VolumeParameter<float>)(exponentialHeightFog.secondFogHeightOffset)).value;
				secondFogInscatteringColorEnable = ((VolumeParameter)(exponentialHeightFog.secondFogInscatteringColor)).overrideState;
				secondFogInscatteringColor = ((VolumeParameter<Color>)(exponentialHeightFog.secondFogInscatteringColor)).value;
				secondFogMaxOpacityEnable = ((VolumeParameter)(exponentialHeightFog.secondFogMaxOpacity)).overrideState;
				secondFogMaxOpacity = ((VolumeParameter<float>)(exponentialHeightFog.secondFogMaxOpacity)).value;
				secondFogStartDistanceEnable = ((VolumeParameter)(exponentialHeightFog.secondFogStartDistance)).overrideState;
				secondFogStartDistance = ((VolumeParameter<float>)(exponentialHeightFog.secondFogStartDistance)).value;
				secondFogEndDistanceEnable = ((VolumeParameter)(exponentialHeightFog.secondFogEndDistance)).overrideState;
				secondFogEndDistance = ((VolumeParameter<float>)(exponentialHeightFog.secondFogEndDistance)).value;
				secondFogCutoffDistanceEnable = ((VolumeParameter)(exponentialHeightFog.secondFogCutoffDistance)).overrideState;
				secondFogCutoffDistance = ((VolumeParameter<float>)(exponentialHeightFog.secondFogCutoffDistance)).value;
				directionalInscatteringExponentEnable = ((VolumeParameter)(exponentialHeightFog.directionalInscatteringExponent)).overrideState;
				directionalInscatteringExponent = ((VolumeParameter<float>)(exponentialHeightFog.directionalInscatteringExponent)).value;
				directionalInscatteringStartDistanceEnable = ((VolumeParameter)(exponentialHeightFog.directionalInscatteringStartDistance)).overrideState;
				directionalInscatteringStartDistance = ((VolumeParameter<float>)(exponentialHeightFog.directionalInscatteringStartDistance)).value;
				directionalInscatteringColorEnable = ((VolumeParameter)(exponentialHeightFog.directionalInscatteringColor)).overrideState;
				directionalInscatteringColor = ((VolumeParameter<Color>)(exponentialHeightFog.directionalInscatteringColor)).value;
				return;
			__obf_state_232_default:
				((VolumeControllerBase)(this)).TryGetExponentialHeightFog((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				if ((UnityEngine.Object)(exponentialHeightFog) != (UnityEngine.Object)(null))
				{
					goto __obf_state_232_0;
				}
				return;


		}

		private void UpdateExponentialHeightFog()
		{
						goto __obf_state_233_default;
			__obf_state_233_2:
				exponentialHeightFog.active = exponentialHeightFogEnable;
				goto IL_0371;
			__obf_state_233_3:
				{
					float max = Mathf.Max((1913848805), (distanceMax));
					exponentialHeightFog.startDistance.max = max;
					exponentialHeightFog.endDistance.max = max;
					goto IL_0047;
				}
			__obf_state_233_1:
				((VolumeParameter<float>)(exponentialHeightFog.fogDensity)).UpdateParam((fogDensity), ((fogDensityEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.fogHeightFalloff)).UpdateParam((fogHeightFalloff), ((fogHeightFalloffEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.fogHeightOffset)).UpdateParam((fogHeightOffset), ((fogHeightOffsetEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<Color>)(exponentialHeightFog.fogInscatteringColor)).UpdateParam((fogInscatteringColor), ((fogInscatteringColorEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<Color>)(exponentialHeightFog.skyAtmosphereAmbientContributionColorScale)).UpdateParam((skyAtmosphereAmbientContributionColorScale), ((skyAtmosphereAmbientContributionColorScaleEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.distanceMax)).UpdateParam((distanceMax), ((distanceMaxEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.fogMaxOpacity)).UpdateParam((fogMaxOpacity), ((fogMaxOpacityEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.startDistance)).UpdateParam((startDistance), ((startDistanceEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.endDistance)).UpdateParam((endDistance), ((endDistanceEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.fogCutoffDistance)).UpdateParam((fogCutoffDistance), ((fogCutoffDistanceEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.secondFogDensity)).UpdateParam((secondFogDensity), ((secondFogDensityEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.secondFogHeightFalloff)).UpdateParam((secondFogHeightFalloff), ((secondFogHeightFalloffEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.secondFogHeightOffset)).UpdateParam((secondFogHeightOffset), ((secondFogHeightOffsetEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<Color>)(exponentialHeightFog.secondFogInscatteringColor)).UpdateParam((secondFogInscatteringColor), ((secondFogInscatteringColorEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.secondFogMaxOpacity)).UpdateParam((secondFogMaxOpacity), ((secondFogMaxOpacityEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.secondFogStartDistance)).UpdateParam((secondFogStartDistance), ((secondFogStartDistanceEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.secondFogEndDistance)).UpdateParam((secondFogEndDistance), ((secondFogEndDistanceEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.secondFogCutoffDistance)).UpdateParam((secondFogCutoffDistance), ((secondFogCutoffDistanceEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.directionalInscatteringExponent)).UpdateParam((directionalInscatteringExponent), ((directionalInscatteringExponentEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<float>)(exponentialHeightFog.directionalInscatteringStartDistance)).UpdateParam((directionalInscatteringStartDistance), ((directionalInscatteringStartDistanceEnable ? ((byte)1) : ((byte)0))) != 0);
				((VolumeParameter<Color>)(exponentialHeightFog.directionalInscatteringColor)).UpdateParam((directionalInscatteringColor), ((directionalInscatteringColorEnable ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_233_5:
				((VolumeParameter<bool>)(exponentialHeightFog.enable)).UpdateParam(((exponentialHeightFogEnable ? ((byte)1) : ((byte)0))) != 0, ((exponentialHeightFogEnable ? ((byte)1) : ((byte)0))) != 0);
				if (distanceMaxEnable)
				{
					goto __obf_state_233_3;
				}
				goto IL_0047;
			__obf_state_233_0:
				if (!exponentialHeightFog.active.Equals(exponentialHeightFogEnable))
				{
					goto __obf_state_233_2;
				}
				goto IL_0371;
			__obf_state_233_default:
				{
					if ((UnityEngine.Object)(exponentialHeightFog) != (UnityEngine.Object)(null))
					{
						goto __obf_state_233_0;
					}
					return;
				}
			IL_0047:
				goto __obf_state_233_1;
			IL_0371:
				goto __obf_state_233_5;


		}

		protected void OnEnable()
		{
			int num = 0;
			UnityEngine.Rendering.Universal.RenderManager renderManager2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((UnityEngine.Rendering.Universal.RenderManager)(renderManager2)).AddUIPostProcessing((VolumeControllerBase)(this));
					return;
				default:
					if (isIncludeUICamera)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					UnityEngine.Rendering.Universal.RenderManager renderManager = UnityEngine.Rendering.Universal.RenderManager.Instance;
					if ((object)renderManager == null)
					{
						renderManager2 = renderManager;
						num = 2;
					}
					else
					{
						renderManager2 = renderManager;
						num = 3;
					}
					break;
				}
				case 2:
					return;
				}
			}
		}

		protected void OnDisable()
		{
			int num = 3;
			UnityEngine.Rendering.Universal.RenderManager renderManager = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (isIncludeUICamera)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					return;
				case 0:
				{
					UnityEngine.Rendering.Universal.RenderManager renderManager2 = UnityEngine.Rendering.Universal.RenderManager.Instance;
					if ((object)renderManager2 == null)
					{
						renderManager = renderManager2;
						num = 2;
					}
					else
					{
						renderManager = renderManager2;
						num = 1;
					}
					break;
				}
				case 1:
					((UnityEngine.Rendering.Universal.RenderManager)(renderManager)).RemoveUIPostProcessing((VolumeControllerBase)(this));
					return;
				}
			}
		}

		public void PlayTimeline(TimelineAsset timelineAsset)
		{
						goto __obf_state_234_default;
			__obf_state_234_4:
				((PlayableDirector)(_director)).playableAsset = (PlayableAsset)(timelineAsset);
				goto IL_0032;
			__obf_state_234_3:
				if ((UnityEngine.Object)(_director) != (UnityEngine.Object)(null))
				{
					goto __obf_state_234_4;
				}
				goto IL_0032;
			__obf_state_234_1:
				_director = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponent<PlayableDirector>();
				goto IL_0022;
			__obf_state_234_default:
				if ((UnityEngine.Object)(_director) == (UnityEngine.Object)(null))
				{
					goto __obf_state_234_1;
				}
				goto IL_0022;
			__obf_state_234_2:
				{
					((PlayableDirector)(_director)).Play();
					return;
				}
			IL_0022:
				goto __obf_state_234_3;
			IL_0032:
				goto __obf_state_234_2;


		}

		private void TryGetAllVolume()
		{
						goto __obf_state_235_default;
			__obf_state_235_23:
				if (grayScaleEnable)
				{
					goto __obf_state_235_4;
				}
				goto IL_02a0;
			__obf_state_235_17:
				if (highQualityBloomEnable)
				{
					goto __obf_state_235_21;
				}
				goto IL_052d;
			__obf_state_235_7:
				if (capsuleAOEnable)
				{
					goto __obf_state_235_40;
				}
				goto IL_055e;
			__obf_state_235_32:
				if ((UnityEngine.Object)(_volume) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_235_28;
			__obf_state_235_6:
				if (rgbSplitGlitchEnable)
				{
					goto __obf_state_235_11;
				}
				goto IL_0517;
			__obf_state_235_40:
				((VolumeControllerBase)(this)).TryGetCapsuleAO((((byte)(0))) != 0);
				goto IL_055e;
			__obf_state_235_39:
				if (paniniProjectionEnable)
				{
					goto __obf_state_235_30;
				}
				goto IL_01ac;
			__obf_state_235_35:
				((VolumeControllerBase)(this)).TryGetTwitch((((byte)(0))) != 0);
				goto IL_0522;
			__obf_state_235_12:
				if (chromaticAberrationEnable)
				{
					goto __obf_state_235_36;
				}
				goto IL_011c;
			__obf_state_235_2:
				((VolumeControllerBase)(this)).TryGetSecondHighQualityBloom((((byte)(0))) != 0);
				goto IL_04cf;
			__obf_state_235_16:
				if (gtaoEnable)
				{
					goto __obf_state_235_14;
				}
				goto IL_023b;
			__obf_state_235_29:
				if (perObjectShadowVolumeEnable)
				{
					goto __obf_state_235_15;
				}
				goto IL_0295;
			__obf_state_235_42:
				((VolumeControllerBase)(this)).TryGetRadialBlur((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_04da;
			__obf_state_235_31:
				((VolumeControllerBase)(this)).TryGetAutoExposure((((byte)(0))) != 0);
				goto IL_04c4;
			__obf_state_235_30:
				((VolumeControllerBase)(this)).TryGetPaniniProjection((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_01ac;
			__obf_state_235_3:
				if (effectHighQualityBloomEnable)
				{
					goto __obf_state_235_13;
				}
				goto IL_0493;
			__obf_state_235_1:
				if (motionBlurEnable)
				{
					goto __obf_state_235_10;
				}
				goto IL_047d;
			__obf_state_235_19:
				((VolumeControllerBase)(this)).TryGetDistortCustom((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0158;
			__obf_state_235_14:
				((VolumeControllerBase)(this)).TryGetGTAO((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_023b;
			__obf_state_235_13:
				((VolumeControllerBase)(this)).TryGetEffectHighQualityBloom((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0493;
			__obf_state_235_11:
				((VolumeControllerBase)(this)).TryGetRGBSplitGlitch((((byte)(0))) != 0);
				goto IL_0517;
			__obf_state_235_9:
				((VolumeControllerBase)(this)).TryGetGlitch((((byte)(0))) != 0);
				goto IL_0612;
			__obf_state_235_24:
				if (secondHighQualityBloomEnable)
				{
					goto __obf_state_235_2;
				}
				goto IL_04cf;
			__obf_state_235_28:
				if ((UnityEngine.Object)(((Volume)(_volume)).profile) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_235_25;
			__obf_state_235_25:
				if (dofEnable)
				{
					goto __obf_state_235_0;
				}
				goto IL_0322;
			__obf_state_235_41:
				if (twitchEnable)
				{
					goto __obf_state_235_35;
				}
				goto IL_0522;
			__obf_state_235_20:
				if (aoFusionVolumeEnable)
				{
					goto __obf_state_235_18;
				}
				goto IL_05fc;
			__obf_state_235_10:
				((VolumeControllerBase)(this)).TryGetMotionBlur((((byte)(0))) != 0);
				goto IL_047d;
			__obf_state_235_38:
				if (distortCustomEnable)
				{
					goto __obf_state_235_19;
				}
				goto IL_0158;
			__obf_state_235_26:
				((VolumeControllerBase)(this)).TryGetColorAdjustment((((byte)(0))) != 0);
				goto IL_041c;
			__obf_state_235_default:
				if ((UnityEngine.Object)(_volume) == (UnityEngine.Object)(null))
				{
					goto __obf_state_235_8;
				}
				goto IL_0246;
			__obf_state_235_27:
				if (glitchEnable)
				{
					goto __obf_state_235_9;
				}
				goto IL_0612;
			__obf_state_235_22:
				if (exponentialHeightFogEnable)
				{
					goto __obf_state_235_33;
				}
				return;
			__obf_state_235_36:
				((VolumeControllerBase)(this)).TryGetChromaticAberration((((byte)(0))) != 0);
				goto IL_011c;
			__obf_state_235_4:
				((VolumeControllerBase)(this)).TryGetGrayScale((((byte)(0))) != 0);
				goto IL_02a0;
			__obf_state_235_37:
				if (colorAdjustmentsEnable)
				{
					goto __obf_state_235_26;
				}
				goto IL_041c;
			__obf_state_235_33:
				((VolumeControllerBase)(this)).TryGetExponentialHeightFog((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_235_18:
				((VolumeControllerBase)(this)).TryGetAOFusion((((byte)(0))) != 0);
				goto IL_05fc;
			__obf_state_235_43:
				if (autoExposureOverrideEnable)
				{
					goto __obf_state_235_31;
				}
				goto IL_04c4;
			__obf_state_235_8:
				_volume = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponent<Volume>();
				goto IL_0246;
			__obf_state_235_34:
				if (radialBlurEnable)
				{
					goto __obf_state_235_42;
				}
				goto IL_04da;
			__obf_state_235_21:
				((VolumeControllerBase)(this)).TryGetHighQualityBloom((((byte)(0))) != 0);
				goto IL_052d;
			__obf_state_235_0:
				((VolumeControllerBase)(this)).TryGetDOF((((byte)(0))) != 0);
				goto IL_0322;
			__obf_state_235_15:
				{
					((VolumeControllerBase)(this)).TryGetPerObjectShadowVolume((((byte)(0))) != 0);
					goto IL_0295;
				}
			IL_055e:
				goto __obf_state_235_20;
			IL_011c:
				goto __obf_state_235_34;
			IL_0522:
				goto __obf_state_235_38;
			IL_0246:
				goto __obf_state_235_32;
			IL_041c:
				goto __obf_state_235_39;
			IL_01ac:
				goto __obf_state_235_12;
			IL_05fc:
				goto __obf_state_235_29;
			IL_0322:
				goto __obf_state_235_37;
			IL_02a0:
				goto __obf_state_235_6;
			IL_0517:
				goto __obf_state_235_27;
			IL_0612:
				goto __obf_state_235_41;
			IL_0158:
				goto __obf_state_235_43;
			IL_047d:
				goto __obf_state_235_23;
			IL_052d:
				goto __obf_state_235_24;
			IL_0493:
				goto __obf_state_235_16;
			IL_04c4:
				goto __obf_state_235_17;
			IL_04da:
				goto __obf_state_235_1;
			IL_0295:
				goto __obf_state_235_22;
			IL_023b:
				goto __obf_state_235_7;
			IL_04cf:
				goto __obf_state_235_3;


		}

		private void OnValidate()
		{
			((VolumeControllerBase)(this)).TryGetAllVolume();
		}

		public VolumeControllerBase()
		{
			Keyframe[] array = new Keyframe[2];
			array[0] = new Keyframe(1913848805, 1913848805);
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = new Keyframe(1908845755, 1913848805);
			compensationCurveParameter = new TextureCurve(array, 1913848805, (byte)(0) != 0, new Vector2(1913848805, 1908845755));
			darkToLightSpeed = -875652431;
			lightToDarkSpeed = 1908845755;
			meteringProceduralFalloff = 1908845755;
			sampleCount = ExprUtility.Xor((-2097817526), (-2097817525));
			response = 1908845755;
			clampingBracket = -1492999995;
			directLightingStrength = 1671585825;
			powExponent = 1908845755;
			bias = 1555229842;
			viewRadius = -300083321;
			radiusTotalMultiple = 1908845755;
			thickness = 1671585825;
			fadeStart = -1148162845;
			fadeLength = -1148162845;
			source = (GroundTruthAmbientOcclusionSettings.DepthSource)(1);
			normalQuality = (GroundTruthAmbientOcclusionSettings.NormalQuality)2;
			quality = (GroundTruthAmbientOcclusionSettings.QualityLevel)2;
			AOScale = 1908845755;
			ShadowSharpness = -1492999995;
			AOIntensity = 1908845755;
			GlobalCapsuleRadius = 1908845755;
			gtaoDirectLightingStrength = 1671585825;
			gtaoPowExponent = 1908845755;
			gtaoBias = 1555229842;
			gtaoViewRadius = -300083321;
			gtaoRadiusTotalMultiple = 1908845755;
			gtaoThickness = 1671585825;
			caoAOScale = 1908845755;
			caoAOIntensity = 1908845755;
			caoGlobalCapsuleRadius = 1908845755;
			shadowIntensity = 1908845755;
			depthBias = 128890694;
			normalBias = 943836882;
			fogDensity = 365246041;
			fogHeightFalloff = -300083321;
			fogHeightOffset = -299268898;
			fogInscatteringColor = Color.black;
			skyAtmosphereAmbientContributionColorScale = Color.white;
			distanceMax = -237151512;
			fogMaxOpacity = 1908845755;
			secondFogHeightFalloff = -300083321;
			secondFogInscatteringColor = Color.black;
			secondFogMaxOpacity = 1908845755;
			directionalInscatteringExponent = 454113491;
			directionalInscatteringStartDistance = -237151512;
			directionalInscatteringColor = Color.white;
			base..ctor();
		}
	}
}
