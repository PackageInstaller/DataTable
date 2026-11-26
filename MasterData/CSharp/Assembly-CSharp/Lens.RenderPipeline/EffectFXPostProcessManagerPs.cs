using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline;

[ExecuteInEditMode]
public class EffectFXPostProcessManagerPs : SubEffectBase
{
	public enum FXPostProcessMode
	{
		RadialBlur,
		RadialScanBlur,
		RadialWhiteBlackBlur,
		FullScreenDarken,
		ScreenOverlay,
		RippleRing,
		FishEye
	}

	[Serializable]
	public class FXRadialBlurParam
	{
		public bool isEnable;

		public bool useScreen;

		[Range(0f, 16f)]
		public int samples = 8;

		[Range(0f, 1f)]
		public float effectAmount_y = 0.2f;

		public float effectRatio;

		[Range(-1f, 1f)]
		public float innerRange;

		[Range(0f, 2f)]
		public float innerRangeFallOff;

		[Range(0f, 2f)]
		public float OuterRange = 1f;

		[Range(0f, 2f)]
		public float OuterRangeFallOff = 1f;

		[Range(0f, 1f)]
		public float maskScale = 1f;

		public bool useDirection;

		public float directionX;

		public float directionY;

		public bool useDarken;
	}

	[Serializable]
	public class FXRadialScanBlurParam
	{
		public bool isEnable;

		[Range(0f, 1f)]
		public float offsetU = 0.5f;

		[Range(0f, 1f)]
		public float offsetV = 0.5f;

		public bool useParticlePosition;

		[Tooltip("径向模糊跟随的世界坐标节点；未指定时使用当前粒子系统节点，不共享其他特效的中心。")]
		public Transform centerTarget;

		[Range(0.01f, 0.5f)]
		[Tooltip("中心接近屏幕边缘时的淡出宽度（屏幕 UV），离屏或位于相机后方时不显示。")]
		public float centerEdgeFade = 0.1f;

		[Range(0f, 2f)]
		public float outerRange = 1f;

		public float outerRangeFallOff = 1f;

		[Range(0f, 1f)]
		public float innerRange;

		[Range(0f, 1f)]
		public float innerRangeFallOff;

		public float blurSize;

		public float rotBlur;

		public int ssamples = 4;

		[Range(0f, 1f)]
		public float useSplite;

		[Range(0f, 1f)]
		public float ScanRatio = 0.5f;

		public bool intensityUseDisFallOff;

		public Vector4 intensityFallOffDis = new Vector4(0f, 0f, 1f, 0.1f);

		public Texture noiseMap;

		public Vector4 noiseTilingOffset = new Vector4(1f, 1f, 0f, 0f);

		public float noiseMapIntensity;

		public Texture maskMap;

		public Vector4 maskTilingOffset = new Vector4(1f, 1f, 0f, 0f);

		public float maskScale = 1f;

		public float Contrast = 1f;

		public float Hue;

		public float Saturation;

		public float Value = 1f;
	}

	[Serializable]
	public class FXRadialWhiteBlackBlurParam
	{
		public bool isEnable;

		[Range(0f, 1f)]
		public float offsetU = 0.5f;

		[Range(0f, 1f)]
		public float offsetV = 0.5f;

		public bool useParticlePosition;

		[Range(0f, 16f)]
		public int ssamples = 8;

		public float Blur_x = 1f;

		public Texture noiseMap;

		public Vector4 noiseTilingOffset = new Vector4(1f, 1f, 0f, 0f);

		public float noiseMapIntensity;

		public float Brightness_y = 1f;

		[Range(-1f, 1f)]
		public float Saturation_z;

		public float Contrast_w = 1f;

		[Range(-1f, 1f)]
		public float HueShift;

		public bool Reverse;

		public bool scanOn;

		public Vector4 scanParam = new Vector4(-0.2f, 2f, 5f, 10f);

		public Texture maskMap;

		public Vector4 maskTilingOffset = new Vector4(1f, 1f, 0f, 0f);

		[Range(0f, 1f)]
		public float _maskScale = 1f;
	}

	[Serializable]
	public class FullScreenDarkenParam
	{
		public bool isEnable;

		[Range(0f, 1f)]
		public float darkenIntensity = 1f;

		public bool useInParticleSystem;

		public Color darkenColor;

		public bool colorUseInParticleSystem;

		[Range(-1f, 1f)]
		public float innerRange;

		[Range(0f, 2f)]
		public float innerRangeFallOff;

		[Range(-2f, 2f)]
		public float outerRange = 1f;

		[Range(0f, 2f)]
		public float outerRangeFallOff = 1f;

		[Range(0f, 1f)]
		public float maskScale = 1f;

		public int stencilRef = 1;

		public int stencilComp = 6;

		public int stencilRead = 1;

		public bool useEffectDarken;
	}

	[Serializable]
	public class ScreenOverlayParam
	{
		public bool isEnable;

		public AnimationCurve overlayIntensityCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		public Color mainColor = Color.white;

		[Range(0f, 5f)]
		public float mainColorScale = 1f;

		public Texture2D mainTex;

		public Vector4 mainTexPanner = new Vector4(0f, 0f, 1f, 0f);

		public bool usePolarUV;

		[Range(0f, 1f)]
		public float centerX = 0.5f;

		[Range(0f, 1f)]
		public float centerY = 0.5f;

		public bool disturbOn;

		public Texture2D disturbTex;

		[Range(0f, 1f)]
		public float disturbStr;

		public Vector2 disturbDir = Vector2.one;

		public Vector3 disturbPanner = new Vector3(0f, 0f, 1f);

		public bool disturbUsePolarUV;

		[Range(0f, 1f)]
		public float disturbCustomZ = 1f;

		public bool contorlDisturbOn;

		public Texture2D fadeTex;

		public Vector3 fadeTexPanner = new Vector3(0f, 0f, 1f);

		public bool disturbFadeTex;

		public bool fadeUsePolarUV;

		public Texture2D maskTex;

		public Vector3 maskTexPanner = new Vector3(0f, 0f, 1f);

		public bool maskUsePolarUV;

		public Texture2D rampTex;

		[Range(0f, 1f)]
		public float rampDisStr;

		public bool disturbRamp;

		public bool dissolutionOn;

		public Texture2D dissolutionTex;

		[Range(0f, 1f)]
		public float dissolution = 0.15f;

		[Range(0f, 0.999f)]
		public float hardness;

		public Vector3 dissolutionTexPanner = new Vector3(0f, 0f, 1f);

		public bool invers;

		public bool dissolutionUsePolarUV;

		[Range(0f, 1f)]
		public float dissolutionCustomW = 0.15f;

		public bool cus1XContorlDisOn;
	}

	[Serializable]
	public class RippleRingParam
	{
		public bool isEnable;

		public bool manualMode;

		public bool loop = true;

		[Range(0f, 2f)]
		public float intensity = 0.5f;

		[Range(0.1f, 5f)]
		public float speed = 1f;

		[Range(0.1f, 3f)]
		public float scale = 1f;

		public AnimationCurve scaleCurve = AnimationCurve.Linear(0.1f, 0.1f, 3f, 3f);

		[Range(0.02f, 0.3f)]
		public float ringThickness = 0.1f;

		[Range(1f, 30f)]
		public float waveSharpness = 10f;

		[Range(0.1f, 1.5f)]
		public float waveFalloff = 0.8f;

		[Range(0.5f, 20f)]
		public float frequency = 1f;

		public float duration = 0.5f;

		[Range(0f, 1f)]
		public float progress = 0.5f;

		public AnimationCurve rippleCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public Color rippleColor = Color.white;

		public Vector2 rippleCenter = new Vector2(0.5f, 0.5f);
	}

	[Serializable]
	public class FishEyeParam
	{
		public bool isEnable;

		public float duration = 1f;

		public AnimationCurve progressCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		[Range(0f, 1f)]
		public float progress;

		[Range(0f, 10f)]
		public float strength = 0.3f;

		public AnimationCurve strengthCurve = AnimationCurve.Constant(0f, 1f, 1f);

		[Range(0.02f, 1f)]
		public float width = 0.35f;

		[Range(0.1f, 8f)]
		public float falloff = 2f;

		[Range(0f, 1f)]
		public float chromatic;

		public Vector2 center = new Vector2(0.5f, 0.5f);

		[Range(0f, 1f)]
		public float edgeStretch = 0.25f;

		[Range(0f, 4f)]
		public float concave;

		public bool useBlack;

		public AnimationCurve blackProgressCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		public AnimationCurve blackAlphaCurve = AnimationCurve.Constant(0f, 1f, 1f);

		public float blackDuration = 1f;

		[Range(0.001f, 0.5f)]
		public float blackEdge = 0.15f;

		[Range(0f, 0.6f)]
		public float blackIrregular = 0.1f;

		[Range(0.5f, 3f)]
		public float blackAspect = 1.4f;
	}

	[Serializable]
	public class FXDesaturateParam
	{
		public bool useDesaturate = true;

		public AnimationCurve desaturateCurve = AnimationCurve.Linear(0f, 0f, 0f, 0f);
	}

	[Serializable]
	public class FxBlurParam
	{
		public bool useBlur;

		public AnimationCurve blurCurve = AnimationCurve.Linear(0f, 0f, 0f, 0f);

		public AnimationCurve IntensityCurve = AnimationCurve.Linear(0f, 0f, 0f, 0f);
	}

	public ParticleSystem particleSystem;

	public VolumeProfile FxPostVolumeProfile;

	[NonSerialized]
	public VolumeProfile runtimeFxPostVolumeProfile;

	private List<VolumeComponent> _runtimeComponents = new List<VolumeComponent>();

	public int priorityOffset;

	private int priorityOffsetEditor = 100;

	private int m_ProfileHandleId;

	public float palybackTime;

	private float startPalybackTime;

	public float palybackSpeed;

	public bool alwaysOpening;

	public bool isTimelineAlwaysOpening;

	private ParticleSystem.Particle[] _particlesCache;

	private ParticleSystem.CustomDataModule customData;

	private ParticleSystem.ColorOverLifetimeModule _colorOverLifetime;

	private ParticleSystemRenderer psRender;

	private Dictionary<uint, float> particleLifeTimes = new Dictionary<uint, float>();

	private List<uint> deadParticles = new List<uint>();

	private List<uint> keysToRemove = new List<uint>();

	private HashSet<uint> activeParticleSeeds = new HashSet<uint>();

	private FxPostProcess _fxPostProcess;

	private FxPostRadialBlur _fxPostRadialBlur;

	private FxPostRadialScanBlur _fxPostRadialScanBlur;

	private FxBlur _fxBlur;

	private OpaqueDarken _opaqueDarken;

	private ScreenFX _screenFX;

	private bool fadeControl;

	private Vector4 custom1 = Vector4.zero;

	private Vector4 custom2 = Vector4.zero;

	private Gradient defaultColor = new Gradient();

	private ParticleSystem.MinMaxCurve[] _customCurves = new ParticleSystem.MinMaxCurve[8];

	private ParticleSystem.MinMaxGradient _cachedColorGradient;

	private Vector4 customDarken = Vector4.zero;

	private bool _rippleRingFading;

	private float _rippleRingFadeTimer;

	private const float _rippleRingFadeDuration = 0.1f;

	private float _rippleRingFadeMultiplier = 1f;

	private uint _rippleRingOldParticleSeed;

	public FXPostProcessMode FXPostMode;

	public FXRadialBlurParam RadialBlur = new FXRadialBlurParam();

	public FXRadialScanBlurParam RadialScanBlur = new FXRadialScanBlurParam();

	public FXRadialWhiteBlackBlurParam RadialWhiteBlackBlur = new FXRadialWhiteBlackBlurParam();

	public FullScreenDarkenParam FullScreenDarken = new FullScreenDarkenParam();

	public ScreenOverlayParam ScreenOverlay = new ScreenOverlayParam();

	[SerializeField]
	public RippleRingParam RippleRing = new RippleRingParam();

	public bool RippleRingAnim = true;

	[SerializeField]
	public FishEyeParam FishEye = new FishEyeParam();

	public bool FishEyeAnim = true;

	public FXDesaturateParam Desaturate = new FXDesaturateParam();

	public FxBlurParam Blur = new FxBlurParam();

	private bool OpaqueDarkenEnable;

	private FxPostPCPass _fxPostPCPass;

	private void Start()
	{
		SetLayerToDefault();
		InitializeParticleCache();
	}

	private void Awake()
	{
		if (RadialScanBlur.noiseMap == null)
		{
			RadialScanBlur.noiseMap = Texture2D.blackTexture;
		}
		if (RadialScanBlur.maskMap == null)
		{
			RadialScanBlur.maskMap = Texture2D.whiteTexture;
		}
		if (RadialWhiteBlackBlur.noiseMap == null)
		{
			RadialWhiteBlackBlur.noiseMap = Texture2D.blackTexture;
		}
		if ((bool)RadialWhiteBlackBlur.maskMap)
		{
			RadialWhiteBlackBlur.maskMap = Texture2D.whiteTexture;
		}
	}

	private new void OnEnable()
	{
		EnsureRuntimeProfileCreated();
		if (runtimeFxPostVolumeProfile != null && m_ProfileHandleId == 0)
		{
			m_ProfileHandleId = VolumeProfileManager.Add(runtimeFxPostVolumeProfile, EPriorityType.Effect, priorityOffset);
		}
		_rippleRingFading = false;
		_rippleRingFadeTimer = 0f;
		_rippleRingFadeMultiplier = 1f;
		_rippleRingOldParticleSeed = 0u;
		if (FXPostMode == FXPostProcessMode.RippleRing && _screenFX != null)
		{
			_screenFX.rippleRingEnabled.value = false;
			_screenFX.ringIntensity.value = 0f;
			_screenFX.progress.value = 0f;
		}
		if (Application.isPlaying)
		{
			InitializeParticleCache();
			FxPostProcessParam();
		}
	}

	private void OnDisable()
	{
		if ((bool)_fxPostProcess)
		{
			_fxPostProcess.isEnabled.value = false;
		}
		if ((bool)_fxPostRadialBlur)
		{
			_fxPostRadialBlur.isEnabled.value = false;
		}
		if ((bool)_fxPostRadialScanBlur)
		{
			_fxPostRadialScanBlur.isEnabled.value = false;
			_fxPostRadialScanBlur.rsbWorldCenter.value = Vector4.zero;
		}
		if ((bool)_fxBlur)
		{
			_fxBlur.isEnabled.value = false;
		}
		if ((bool)_opaqueDarken)
		{
			_opaqueDarken.isEnabled.value = false;
		}
		if ((bool)_screenFX)
		{
			_screenFX.isEnabled.value = false;
			_screenFX.rippleRingEnabled.value = false;
			_screenFX.fishEyeEnabled.value = false;
			_screenFX.ringIntensity.value = 0f;
			_screenFX.progress.value = 0f;
		}
		FullScreenDarken.isEnable = false;
		_rippleRingFading = false;
		_rippleRingFadeTimer = 0f;
		_rippleRingFadeMultiplier = 1f;
		_rippleRingOldParticleSeed = 0u;
		if (m_ProfileHandleId != 0)
		{
			VolumeProfileManager.Remove(m_ProfileHandleId);
			m_ProfileHandleId = 0;
		}
	}

	private void OnDestroy()
	{
		if (m_ProfileHandleId != 0)
		{
			VolumeProfileManager.Remove(m_ProfileHandleId);
			m_ProfileHandleId = 0;
		}
		DestroyRuntimeVolumeProfile();
	}

	private void DestroyRuntimeVolumeProfile()
	{
		for (int i = 0; i < _runtimeComponents.Count; i++)
		{
			VolumeComponent volumeComponent = _runtimeComponents.get_Item(i);
			if (volumeComponent != null)
			{
				AssetManager.Instance.DestroyInstantiatedObj(volumeComponent);
			}
		}
		_runtimeComponents.Clear();
		if (runtimeFxPostVolumeProfile != null)
		{
			runtimeFxPostVolumeProfile.components.Clear();
			AssetManager.Instance.DestroyInstantiatedObj(runtimeFxPostVolumeProfile);
			runtimeFxPostVolumeProfile = null;
		}
		_fxPostProcess = null;
		_fxPostRadialBlur = null;
		_fxPostRadialScanBlur = null;
		_fxBlur = null;
		_opaqueDarken = null;
		_screenFX = null;
	}

	private void InitializeParticleCache()
	{
		if (particleSystem == null)
		{
			TryGetComponent<ParticleSystem>(out particleSystem);
		}
		int maxParticles = particleSystem.main.maxParticles;
		if (_particlesCache == null || _particlesCache.Length < maxParticles)
		{
			_particlesCache = new ParticleSystem.Particle[maxParticles];
		}
		customData = particleSystem.customData;
		_colorOverLifetime = particleSystem.colorOverLifetime;
		InitializeCurves();
		FxPostProcessParam();
	}

	private void EnsureRuntimeProfileCreated()
	{
		if (runtimeFxPostVolumeProfile != null || FxPostVolumeProfile == null)
		{
			return;
		}
		runtimeFxPostVolumeProfile = AssetManager.Instance.Instantiate("EffectFXPostProcessManagerPs", FxPostVolumeProfile);
		if (runtimeFxPostVolumeProfile == null)
		{
			return;
		}
		runtimeFxPostVolumeProfile.components.Clear();
		_runtimeComponents.Clear();
		List<VolumeComponent> components = FxPostVolumeProfile.components;
		for (int i = 0; i < components.Count; i++)
		{
			VolumeComponent volumeComponent = components.get_Item(i);
			if (!(volumeComponent == null))
			{
				VolumeComponent volumeComponent2 = AssetManager.Instance.Instantiate("EffectFXPostProcessManagerPs", volumeComponent);
				if (!(volumeComponent2 == null))
				{
					volumeComponent2.hideFlags = HideFlags.HideAndDontSave;
					runtimeFxPostVolumeProfile.components.Add(volumeComponent2);
					_runtimeComponents.Add(volumeComponent2);
				}
			}
		}
		runtimeFxPostVolumeProfile.TryGet<FxPostProcess>(out _fxPostProcess);
		runtimeFxPostVolumeProfile.TryGet<FxBlur>(out _fxBlur);
		runtimeFxPostVolumeProfile.TryGet<OpaqueDarken>(out _opaqueDarken);
		runtimeFxPostVolumeProfile.TryGet<FxPostRadialScanBlur>(out _fxPostRadialScanBlur);
		runtimeFxPostVolumeProfile.TryGet<FxPostRadialBlur>(out _fxPostRadialBlur);
		runtimeFxPostVolumeProfile.TryGet<ScreenFX>(out _screenFX);
		if (FXPostMode == FXPostProcessMode.RippleRing && _screenFX != null)
		{
			_screenFX.rippleRingEnabled.value = false;
			_screenFX.ringIntensity.value = 0f;
			_screenFX.progress.value = 0f;
		}
		if (FXPostMode == FXPostProcessMode.FishEye && (bool)_screenFX)
		{
			_screenFX.fishEyeEnabled.overrideState = true;
			_screenFX.fishEyeProgress.overrideState = true;
			_screenFX.fishEyeStrength.overrideState = true;
			_screenFX.fishEyeBlackProgress.overrideState = true;
			_screenFX.fishEyeBlackAlpha.overrideState = true;
			_screenFX.fishEyeEnabled.value = false;
			_screenFX.fishEyeProgress.value = 0f;
			_screenFX.fishEyeStrength.value = 0f;
			_screenFX.fishEyeBlackProgress.value = 0f;
			_screenFX.fishEyeBlackAlpha.value = 0f;
		}
	}

	private void AddFxPostProcessVolumeProfile()
	{
		EnsureRuntimeProfileCreated();
		if (runtimeFxPostVolumeProfile != null && m_ProfileHandleId == 0)
		{
			m_ProfileHandleId = VolumeProfileManager.Add(runtimeFxPostVolumeProfile, EPriorityType.Effect, priorityOffset);
		}
	}

	private VolumeProfile CopyVolume(VolumeProfile source)
	{
		return AssetManager.Instance.Instantiate("EffectFXPostProcessManagerPs", source);
	}

	private void InitializeCurves()
	{
		for (int i = 0; i < 4; i++)
		{
			_customCurves[i] = customData.GetVector(ParticleSystemCustomData.Custom1, i);
			_customCurves[i + 4] = customData.GetVector(ParticleSystemCustomData.Custom2, i);
		}
		_cachedColorGradient = particleSystem.colorOverLifetime.color;
	}

	public void Update()
	{
		ExecuteUpdateTick(Time.deltaTime);
	}

	public void OnLogicUpdate(float deltaTime)
	{
	}

	private void OnLateUpdate(float dt)
	{
	}

	private void LateUpdate()
	{
		if (FXPostMode == FXPostProcessMode.RadialScanBlur && (bool)_fxPostRadialScanBlur && _fxPostRadialScanBlur.isEnabled.value)
		{
			RadialScanBlur_UpdateCenter();
		}
	}

	private void ExecuteUpdateTick(float deltaTime)
	{
		if (gameObject.layer == 13)
		{
			ForceHideAllEffects();
		}
		else
		{
			if (particleSystem == null)
			{
				return;
			}
			int particleCount = particleSystem.particleCount;
			particleCount = ((_particlesCache != null && particleCount > 0) ? particleSystem.GetParticles(_particlesCache, particleCount) : 0);
			if (particleCount <= 0 || particleSystem.main.cullingMode != ParticleSystemCullingMode.Pause || particleSystem.isPlaying || particleSystem.isPaused)
			{
				if (FXPostMode == FXPostProcessMode.RippleRing && particleCount > 1 && !_rippleRingFading)
				{
					_rippleRingFading = true;
					_rippleRingFadeTimer = 0f;
					float num = float.MaxValue;
					for (int i = 0; i < particleCount; i++)
					{
						float num2 = _particlesCache[i].remainingLifetime / _particlesCache[i].startLifetime;
						if (num2 < num)
						{
							num = num2;
							_rippleRingOldParticleSeed = _particlesCache[i].randomSeed;
						}
					}
				}
				if (FXPostMode == FXPostProcessMode.RippleRing && _rippleRingFading)
				{
					bool flag = false;
					for (int j = 0; j < particleCount; j++)
					{
						if (_particlesCache[j].randomSeed == _rippleRingOldParticleSeed)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						_rippleRingFading = false;
						_rippleRingFadeMultiplier = 1f;
					}
					else
					{
						_rippleRingFadeTimer += deltaTime;
						float num3 = Mathf.Clamp01(_rippleRingFadeTimer / 0.1f);
						if (num3 >= 1f)
						{
							_rippleRingFading = false;
							_rippleRingFadeMultiplier = 1f;
							int num4 = 0;
							float num5 = 0f;
							for (int k = 0; k < particleCount; k++)
							{
								float num6 = _particlesCache[k].remainingLifetime / _particlesCache[k].startLifetime;
								if (num6 > num5)
								{
									num5 = num6;
									num4 = k;
								}
							}
							for (int l = 0; l < particleCount; l++)
							{
								if (l != num4)
								{
									_particlesCache[l].remainingLifetime = -1f;
								}
							}
							particleSystem.SetParticles(_particlesCache, particleCount);
							particleCount = particleSystem.GetParticles(_particlesCache, _particlesCache.Length);
						}
						else
						{
							_rippleRingFadeMultiplier = 1f - num3;
						}
					}
				}
				palybackSpeed = particleSystem.main.simulationSpeed;
				palybackTime = particleSystem.time;
				if ((bool)_fxBlur)
				{
					_fxBlur.isEnabled.value = Blur.useBlur;
				}
				for (int m = 0; m < particleCount; m++)
				{
					uint randomSeed = _particlesCache[m].randomSeed;
					if (!particleLifeTimes.TryGetValue(randomSeed, out var _))
					{
						particleLifeTimes.set_Item(randomSeed, 0f);
					}
					ParticleSystemCullingMode cullingMode = particleSystem.main.cullingMode;
					bool flag2 = true;
					if (cullingMode == ParticleSystemCullingMode.Pause && !particleSystem.isPlaying)
					{
						flag2 = false;
					}
					else if (cullingMode == ParticleSystemCullingMode.Automatic || cullingMode == ParticleSystemCullingMode.PauseAndCatchup)
					{
						flag2 = particleSystem.isPlaying;
					}
					if (flag2)
					{
						particleLifeTimes.get_Item(randomSeed) += deltaTime;
					}
					float num7 = _particlesCache[m].remainingLifetime / _particlesCache[m].startLifetime;
					float num8 = 1f - num7;
					for (int n = 0; n < 4; n++)
					{
						custom1.set_Item(n, _customCurves[n].Evaluate(num8));
						custom2.set_Item(n, _customCurves[n + 4].Evaluate(num8));
					}
					if (FXPostMode != FXPostProcessMode.RippleRing || !_rippleRingFading || _particlesCache[m].randomSeed == _rippleRingOldParticleSeed)
					{
						ApplyPerEffectParticleUpdate(num8, custom1, custom2);
					}
					if ((bool)_fxBlur && Blur.useBlur)
					{
						FxBlurCurveControl(num8);
					}
				}
				deadParticles.Clear();
				activeParticleSeeds.Clear();
				for (int num9 = 0; num9 < particleCount; num9++)
				{
					activeParticleSeeds.Add(_particlesCache[num9].randomSeed);
				}
				foreach (KeyValuePair<uint, float> particleLifeTime in particleLifeTimes)
				{
					if (!activeParticleSeeds.Contains(particleLifeTime.Key))
					{
						deadParticles.Add(particleLifeTime.Key);
					}
				}
				if (deadParticles.Count > 0 && particleCount == 0)
				{
					OnParticleDeath();
				}
				{
					foreach (uint deadParticle in deadParticles)
					{
						particleLifeTimes.Remove(deadParticle);
					}
					return;
				}
			}
			OnParticleDeath();
		}
	}

	private void ApplyPerEffectParticleUpdate(float psTime, Vector4 custom1, Vector4 custom2)
	{
		switch (FXPostMode)
		{
		case FXPostProcessMode.RadialBlur:
			if ((bool)_fxPostRadialBlur)
			{
				RadialBlur_UpdatePerParticle(psTime, custom1, custom2);
			}
			break;
		case FXPostProcessMode.RadialScanBlur:
			if ((bool)_fxPostRadialScanBlur)
			{
				RadialScanBlur_UpdatePerParticle(custom1, custom2);
			}
			break;
		case FXPostProcessMode.RadialWhiteBlackBlur:
			if ((bool)_fxPostProcess)
			{
				RadialWhiteBlackBlur_UpdatePerParticle(custom1, custom2);
			}
			break;
		case FXPostProcessMode.FullScreenDarken:
			if ((bool)_opaqueDarken)
			{
				FullScreenDarken_UpdatePerParticle(psTime, custom1);
			}
			break;
		case FXPostProcessMode.ScreenOverlay:
			if ((bool)_screenFX)
			{
				ScreenOverlay_UpdatePerParticle(psTime, custom1, custom2);
			}
			break;
		case FXPostProcessMode.RippleRing:
			if ((bool)_screenFX)
			{
				RippleRing_UpdatePerParticle(psTime);
			}
			break;
		case FXPostProcessMode.FishEye:
			if ((bool)_screenFX)
			{
				FishEye_UpdatePerParticle(psTime);
			}
			break;
		}
	}

	private void OnParticleDeath()
	{
		try
		{
			palybackTime = 0f;
			if ((bool)_fxPostProcess)
			{
				RadialWhiteBlackBlur_OnCleanup();
			}
			if ((bool)_fxPostRadialBlur)
			{
				RadialBlur_OnCleanup();
			}
			if ((bool)_fxPostRadialScanBlur)
			{
				RadialScanBlur_OnCleanup();
			}
			if ((bool)_opaqueDarken)
			{
				FullScreenDarken_OnCleanup();
			}
			if ((bool)_screenFX)
			{
				ScreenOverlay_OnCleanup();
			}
			if ((bool)_screenFX)
			{
				FishEye_OnCleanup();
			}
			if ((bool)_fxBlur)
			{
				_fxBlur.isEnabled.value = false;
				_fxBlur.Intensity.value = 0f;
				_fxBlur.BlurScale.value = 0f;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[OnParticleDeath] Error: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void ForceHideAllEffects()
	{
		OnParticleDeath();
		particleLifeTimes.Clear();
		deadParticles.Clear();
		activeParticleSeeds.Clear();
		palybackTime = 0f;
		_rippleRingFading = false;
		_rippleRingFadeMultiplier = 1f;
	}

	private void FxPostProcessParam()
	{
		switch (FXPostMode)
		{
		case FXPostProcessMode.RadialBlur:
			RadialBlur_ApplyStaticParams();
			break;
		case FXPostProcessMode.RadialScanBlur:
			RadialScanBlur_ApplyStaticParams();
			break;
		case FXPostProcessMode.RadialWhiteBlackBlur:
			RadialWhiteBlackBlur_ApplyStaticParams();
			break;
		case FXPostProcessMode.FullScreenDarken:
			FullScreenDarken_ApplyStaticParams();
			break;
		case FXPostProcessMode.ScreenOverlay:
			ScreenOverlay_ApplyStaticParams();
			break;
		case FXPostProcessMode.RippleRing:
			RippleRing_ApplyStaticParams();
			break;
		case FXPostProcessMode.FishEye:
			FishEye_ApplyStaticParams();
			break;
		}
	}

	private void DesaturateCurve(float pstime)
	{
		_fxPostProcess.UseDesaturate.value = Desaturate.useDesaturate;
		_fxPostProcess.Desaturate.value = Desaturate.desaturateCurve.Evaluate(pstime);
	}

	private void FxBlurCurveControl(float psTime)
	{
		if ((bool)_fxBlur)
		{
			_fxBlur.Intensity.value = Blur.IntensityCurve.Evaluate(psTime);
			_fxBlur.BlurScale.value = Blur.blurCurve.Evaluate(psTime);
		}
	}

	private void FxFullDarken(float psTime)
	{
		if ((bool)_opaqueDarken)
		{
			_fxBlur.Intensity.value = Blur.IntensityCurve.Evaluate(psTime);
			_fxBlur.BlurScale.value = Blur.blurCurve.Evaluate(psTime);
		}
	}

	private void SetLayerToDefault()
	{
		gameObject.layer = LayerMask.NameToLayer("Default");
	}

	private void FishEye_UpdatePerParticle(float psTime)
	{
		_screenFX.isEnabled.value = false;
		_screenFX.rippleRingEnabled.value = false;
		_screenFX.fishEyeEnabled.value = true;
		FishEye_MarkOverride();
		if (FishEyeAnim)
		{
			_screenFX.fishEyeProgress.value = FishEye.progressCurve.Evaluate(psTime * FishEye.duration);
			_screenFX.fishEyeStrength.value = FishEye.strength * FishEye.strengthCurve.Evaluate(psTime);
		}
		else
		{
			_screenFX.fishEyeProgress.value = FishEye.progress;
			_screenFX.fishEyeStrength.value = FishEye.strength;
		}
		_screenFX.fishEyeWidth.value = FishEye.width;
		_screenFX.fishEyeFalloff.value = FishEye.falloff;
		_screenFX.fishEyeChromatic.value = FishEye.chromatic;
		_screenFX.fishEyeCenter.value = FishEye.center;
		_screenFX.fishEyeEdgeStretch.value = FishEye.edgeStretch;
		_screenFX.fishEyeConcave.value = FishEye.concave;
		if (FishEye.useBlack)
		{
			float time = psTime * FishEye.blackDuration;
			_screenFX.fishEyeBlackProgress.value = FishEye.blackProgressCurve.Evaluate(time);
			_screenFX.fishEyeBlackAlpha.value = ((FishEye.blackAlphaCurve != null && FishEye.blackAlphaCurve.length > 0) ? FishEye.blackAlphaCurve.Evaluate(psTime) : 1f);
		}
		else
		{
			_screenFX.fishEyeBlackProgress.value = 0f;
			_screenFX.fishEyeBlackAlpha.value = 0f;
		}
		_screenFX.fishEyeBlackEdge.value = FishEye.blackEdge;
		_screenFX.fishEyeBlackIrregular.value = FishEye.blackIrregular;
		_screenFX.fishEyeBlackAspect.value = FishEye.blackAspect;
	}

	private void FishEye_MarkOverride()
	{
		_screenFX.fishEyeEnabled.overrideState = true;
		_screenFX.fishEyeProgress.overrideState = true;
		_screenFX.fishEyeStrength.overrideState = true;
		_screenFX.fishEyeWidth.overrideState = true;
		_screenFX.fishEyeFalloff.overrideState = true;
		_screenFX.fishEyeChromatic.overrideState = true;
		_screenFX.fishEyeCenter.overrideState = true;
		_screenFX.fishEyeEdgeStretch.overrideState = true;
		_screenFX.fishEyeConcave.overrideState = true;
		_screenFX.fishEyeBlackProgress.overrideState = true;
		_screenFX.fishEyeBlackEdge.overrideState = true;
		_screenFX.fishEyeBlackIrregular.overrideState = true;
		_screenFX.fishEyeBlackAspect.overrideState = true;
		_screenFX.fishEyeBlackAlpha.overrideState = true;
	}

	private void FishEye_ApplyStaticParams()
	{
		if ((bool)_screenFX)
		{
			_screenFX.isEnabled.value = false;
			FishEye_MarkOverride();
			_screenFX.fishEyeWidth.value = FishEye.width;
			_screenFX.fishEyeFalloff.value = FishEye.falloff;
			_screenFX.fishEyeChromatic.value = FishEye.chromatic;
			_screenFX.fishEyeCenter.value = FishEye.center;
			_screenFX.fishEyeEdgeStretch.value = FishEye.edgeStretch;
			_screenFX.fishEyeConcave.value = FishEye.concave;
			_screenFX.fishEyeBlackEdge.value = FishEye.blackEdge;
			_screenFX.fishEyeBlackIrregular.value = FishEye.blackIrregular;
			_screenFX.fishEyeBlackAspect.value = FishEye.blackAspect;
		}
	}

	private void FishEye_OnCleanup()
	{
		if ((bool)_screenFX)
		{
			_screenFX.fishEyeEnabled.overrideState = true;
			_screenFX.fishEyeEnabled.value = false;
			_screenFX.fishEyeProgress.value = 0f;
			_screenFX.fishEyeStrength.value = 0f;
			_screenFX.fishEyeBlackProgress.value = 0f;
			_screenFX.fishEyeBlackAlpha.value = 0f;
		}
		FishEye.isEnable = false;
	}

	private void FullScreenDarken_UpdatePerParticle(float psTime, Vector4 custom1)
	{
		FullScreenDarken.isEnable = true;
		_opaqueDarken.isEnabled.value = true;
		_opaqueDarken.isEnabled.value = FullScreenDarken.isEnable;
		OpaqueDarkenEnable = true;
		if (FullScreenDarken.colorUseInParticleSystem && _colorOverLifetime.enabled)
		{
			_opaqueDarken.particleColor.value = _cachedColorGradient.Evaluate(psTime);
		}
		else
		{
			_opaqueDarken.darkenColor.value = FullScreenDarken.darkenColor;
		}
		if (FullScreenDarken.useInParticleSystem)
		{
			_opaqueDarken.custom1.value = custom1;
		}
		else
		{
			_opaqueDarken.darkenIntensity.value = FullScreenDarken.darkenIntensity;
		}
	}

	private void FullScreenDarken_ApplyStaticParams()
	{
		if ((bool)_opaqueDarken)
		{
			_opaqueDarken.darkenColor.value = FullScreenDarken.darkenColor;
			_opaqueDarken.darkenIntensity.value = FullScreenDarken.darkenIntensity;
			_opaqueDarken.isEnabled.value = FullScreenDarken.isEnable;
			_opaqueDarken.colorUseInParticleSystem.value = FullScreenDarken.colorUseInParticleSystem;
			_opaqueDarken.useInParticleSystem.value = FullScreenDarken.useInParticleSystem;
			_opaqueDarken.range1.value = FullScreenDarken.innerRange;
			_opaqueDarken.range1Falloff.value = FullScreenDarken.innerRangeFallOff;
			_opaqueDarken.range2.value = FullScreenDarken.outerRange;
			_opaqueDarken.range2Falloff.value = FullScreenDarken.outerRangeFallOff;
			_opaqueDarken.maskScale.value = FullScreenDarken.maskScale;
			_opaqueDarken.stencilRef.value = FullScreenDarken.stencilRef;
			_opaqueDarken.stencilComp.value = FullScreenDarken.stencilComp;
			_opaqueDarken.stencilReadMask.value = FullScreenDarken.stencilRead;
		}
	}

	private void FullScreenDarken_OnCleanup()
	{
		_opaqueDarken.custom1.value = customDarken;
		_opaqueDarken.darkenColor.value = defaultColor.Evaluate(0f);
		_opaqueDarken.particleColor.value = defaultColor.Evaluate(0f);
		_opaqueDarken.isEnabled.value = false;
		FullScreenDarken.isEnable = false;
	}

	private void RadialBlur_UpdatePerParticle(float psTime, Vector4 custom1, Vector4 custom2)
	{
		FxPostRadialBlur fxPostRadialBlur = _fxPostRadialBlur;
		FXRadialBlurParam radialBlur = RadialBlur;
		fxPostRadialBlur.isEnabled.value = true;
		fxPostRadialBlur.isEnabled.value = radialBlur.isEnable;
		radialBlur.isEnable = true;
		if (radialBlur.useDarken)
		{
			fxPostRadialBlur.DarkColor.value = _cachedColorGradient.Evaluate(psTime);
			fxPostRadialBlur.UseDark.value = true;
		}
		fxPostRadialBlur.Custom1x.value = custom1.x;
		fxPostRadialBlur.Custom1y.value = custom1.y;
		fxPostRadialBlur.Custom1z.value = custom1.z;
		fxPostRadialBlur.Custom1w.value = custom1.w;
		fxPostRadialBlur.Custom2x.value = custom2.x;
		fxPostRadialBlur.Custom2y.value = custom2.y;
		fxPostRadialBlur.Custom2z.value = custom2.z;
		fxPostRadialBlur.Custom2w.value = custom2.w;
	}

	private void RadialBlur_ApplyStaticParams()
	{
		FxPostRadialBlur fxPostRadialBlur = _fxPostRadialBlur;
		FXRadialBlurParam radialBlur = RadialBlur;
		if ((bool)fxPostRadialBlur)
		{
			fxPostRadialBlur.isEnabled.value = radialBlur.isEnable;
			fxPostRadialBlur.UseScreen.value = radialBlur.useScreen;
			fxPostRadialBlur.rbSmaples.value = radialBlur.samples;
			fxPostRadialBlur.rbEffectAmount.value = radialBlur.effectAmount_y;
			fxPostRadialBlur.rbEffectRatio.value = radialBlur.effectRatio;
			fxPostRadialBlur.rbRange1.value = radialBlur.innerRange;
			fxPostRadialBlur.rbRange1FallOff.value = radialBlur.innerRangeFallOff;
			fxPostRadialBlur.rbRange2.value = radialBlur.OuterRange;
			fxPostRadialBlur.rbRange2FallOff.value = radialBlur.OuterRangeFallOff;
			fxPostRadialBlur.rbRangeIntensity.value = radialBlur.maskScale;
			fxPostRadialBlur.useDirectionRadialBlur.value = radialBlur.useDirection;
			fxPostRadialBlur.DirectionX.value = radialBlur.directionX;
			fxPostRadialBlur.DirectionY.value = radialBlur.directionY;
			fxPostRadialBlur.UseDark.value = radialBlur.useDarken;
		}
	}

	private void RadialBlur_OnCleanup()
	{
		RadialBlur.isEnable = false;
		_fxPostRadialBlur.isEnabled.value = false;
		_fxPostRadialBlur.UseDark.value = false;
		_fxPostRadialBlur.DarkColor.value = defaultColor.Evaluate(0f);
		_fxPostRadialBlur.Custom1x.value = 0f;
		_fxPostRadialBlur.Custom1y.value = 0f;
		_fxPostRadialBlur.Custom1z.value = 0f;
		_fxPostRadialBlur.Custom1w.value = 0f;
		_fxPostRadialBlur.Custom2x.value = 0f;
		_fxPostRadialBlur.Custom2y.value = 0f;
		_fxPostRadialBlur.Custom2z.value = 0f;
		_fxPostRadialBlur.Custom2w.value = 0f;
	}

	private void RadialScanBlur_UpdatePerParticle(Vector4 custom1, Vector4 custom2)
	{
		FxPostRadialScanBlur fxPostRadialScanBlur = _fxPostRadialScanBlur;
		FXRadialScanBlurParam radialScanBlur = RadialScanBlur;
		fxPostRadialScanBlur.isEnabled.value = true;
		fxPostRadialScanBlur.isEnabled.value = radialScanBlur.isEnable;
		radialScanBlur.isEnable = true;
		fxPostRadialScanBlur.Custom1x.value = custom1.x;
		fxPostRadialScanBlur.Custom1y.value = custom1.y;
		fxPostRadialScanBlur.Custom1z.value = custom1.z;
		fxPostRadialScanBlur.Custom1w.value = custom1.w;
		fxPostRadialScanBlur.Custom2x.value = custom2.x;
		fxPostRadialScanBlur.Custom2y.value = custom2.y;
		fxPostRadialScanBlur.Custom2z.value = custom2.z;
		fxPostRadialScanBlur.Custom2w.value = custom2.w;
	}

	private void RadialScanBlur_UpdateCenter()
	{
		FxPostRadialScanBlur fxPostRadialScanBlur = _fxPostRadialScanBlur;
		fxPostRadialScanBlur.rsbUsePerEffectCenter.value = RadialScanBlur.useParticlePosition;
		if (!RadialScanBlur.useParticlePosition)
		{
			fxPostRadialScanBlur.rsbWorldCenter.value = Vector4.zero;
			return;
		}
		fxPostRadialScanBlur.rsbCenterEdgeFade.value = RadialScanBlur.centerEdgeFade;
		Transform transform;
		if ((bool)RadialScanBlur.centerTarget)
		{
			transform = RadialScanBlur.centerTarget;
		}
		else
		{
			transform = (particleSystem ? particleSystem.transform : base.transform);
		}
		Vector3 position = transform.position;
		fxPostRadialScanBlur.rsbWorldCenter.value = new Vector4(position.x, position.y, position.z, 1f);
	}

	private void RadialScanBlur_ApplyStaticParams()
	{
		FxPostRadialScanBlur fxPostRadialScanBlur = _fxPostRadialScanBlur;
		FXRadialScanBlurParam radialScanBlur = RadialScanBlur;
		if ((bool)fxPostRadialScanBlur)
		{
			fxPostRadialScanBlur.isEnabled.value = radialScanBlur.isEnable;
			fxPostRadialScanBlur.rsbUDirOffset.value = radialScanBlur.offsetU;
			fxPostRadialScanBlur.rsbVDirOffset.value = radialScanBlur.offsetV;
			fxPostRadialScanBlur.rsbUseParticlePosition.value = radialScanBlur.useParticlePosition;
			fxPostRadialScanBlur.rsbUsePerEffectCenter.overrideState = true;
			fxPostRadialScanBlur.rsbWorldCenter.overrideState = true;
			fxPostRadialScanBlur.rsbCenterEdgeFade.overrideState = true;
			fxPostRadialScanBlur.rsbUsePerEffectCenter.value = radialScanBlur.useParticlePosition;
			fxPostRadialScanBlur.rsbCenterEdgeFade.value = radialScanBlur.centerEdgeFade;
			fxPostRadialScanBlur.rsbRange1.value = radialScanBlur.outerRange;
			fxPostRadialScanBlur.rsbRange1FallOff.value = radialScanBlur.outerRangeFallOff;
			fxPostRadialScanBlur.rsbRange2.value = radialScanBlur.innerRange;
			fxPostRadialScanBlur.rsbRange2FallOff.value = radialScanBlur.innerRangeFallOff;
			fxPostRadialScanBlur.rsbBlurSize.value = radialScanBlur.blurSize;
			fxPostRadialScanBlur.RotBlur.value = radialScanBlur.rotBlur;
			fxPostRadialScanBlur.rsbSmaples.value = radialScanBlur.ssamples;
			fxPostRadialScanBlur.ScanRatio.value = radialScanBlur.ScanRatio;
			fxPostRadialScanBlur.UseSplite.value = radialScanBlur.useSplite;
			fxPostRadialScanBlur.IntensityUseDisFallOff.value = radialScanBlur.intensityUseDisFallOff;
			fxPostRadialScanBlur.IntensityFallOffDis.value = radialScanBlur.intensityFallOffDis;
			fxPostRadialScanBlur.rsbNoiseMap.value = radialScanBlur.noiseMap;
			fxPostRadialScanBlur.rsbNoiseTilingOffset.value = radialScanBlur.noiseTilingOffset;
			fxPostRadialScanBlur.rsbNoiseIntensity.value = radialScanBlur.noiseMapIntensity;
			fxPostRadialScanBlur.rsbMaskTilingOffset.value = radialScanBlur.maskTilingOffset;
			fxPostRadialScanBlur.rsbMaskMap.value = radialScanBlur.maskMap;
			fxPostRadialScanBlur.rsbMaskScale.value = radialScanBlur.maskScale;
			fxPostRadialScanBlur.rsbContrast.value = radialScanBlur.Contrast;
			fxPostRadialScanBlur.rsbHueShift.value = radialScanBlur.Hue;
			fxPostRadialScanBlur.rsbSaturation.value = radialScanBlur.Saturation;
			fxPostRadialScanBlur.rsbBrightness.value = radialScanBlur.Value;
		}
	}

	private void RadialScanBlur_OnCleanup()
	{
		RadialScanBlur.isEnable = false;
		_fxPostRadialScanBlur.isEnabled.value = false;
		_fxPostRadialScanBlur.rsbWorldCenter.value = Vector4.zero;
		_fxPostRadialScanBlur.Custom1x.value = 0f;
		_fxPostRadialScanBlur.Custom1y.value = 0f;
		_fxPostRadialScanBlur.Custom1z.value = 0f;
		_fxPostRadialScanBlur.Custom1w.value = 0f;
		_fxPostRadialScanBlur.Custom2x.value = 0f;
		_fxPostRadialScanBlur.Custom2y.value = 0f;
		_fxPostRadialScanBlur.Custom2z.value = 0f;
		_fxPostRadialScanBlur.Custom2w.value = 0f;
	}

	private void RadialWhiteBlackBlur_UpdatePerParticle(Vector4 custom1, Vector4 custom2)
	{
		FxPostProcess fxPostProcess = _fxPostProcess;
		FXRadialWhiteBlackBlurParam radialWhiteBlackBlur = RadialWhiteBlackBlur;
		radialWhiteBlackBlur.isEnable = true;
		fxPostProcess.isEnabled.value = radialWhiteBlackBlur.isEnable;
		fxPostProcess.Custom1x.value = custom1.x;
		fxPostProcess.Custom1y.value = custom1.y;
		fxPostProcess.Custom1z.value = custom1.z;
		fxPostProcess.Custom1w.value = custom1.w;
		fxPostProcess.Custom2x.value = custom2.x;
		fxPostProcess.Custom2y.value = custom2.y;
		fxPostProcess.Custom2z.value = custom2.z;
		fxPostProcess.Custom2w.value = custom2.w;
	}

	private void RadialWhiteBlackBlur_ApplyStaticParams()
	{
		if ((bool)_fxPostProcess)
		{
			_fxPostProcess.isEnabled.value = RadialWhiteBlackBlur.isEnable;
			_fxPostProcess.bwfUDirOffset.value = RadialWhiteBlackBlur.offsetU;
			_fxPostProcess.bwfVDirOffset.value = RadialWhiteBlackBlur.offsetV;
			_fxPostProcess.bwfUseParticlePosition.value = RadialWhiteBlackBlur.useParticlePosition;
			_fxPostProcess.bwfSmaples.value = RadialWhiteBlackBlur.ssamples;
			_fxPostProcess.bwfBlurSize.value = RadialWhiteBlackBlur.Blur_x;
			_fxPostProcess.bwfNoiseMap.value = RadialWhiteBlackBlur.noiseMap;
			_fxPostProcess.bwfNoiseTilingOffset.value = RadialWhiteBlackBlur.noiseTilingOffset;
			_fxPostProcess.bwfNoiseIntensity.value = RadialWhiteBlackBlur.noiseMapIntensity;
			_fxPostProcess.bwfBrightness.value = RadialWhiteBlackBlur.Brightness_y;
			_fxPostProcess.bwfSaturation.value = RadialWhiteBlackBlur.Saturation_z;
			_fxPostProcess.bwfContrast.value = RadialWhiteBlackBlur.Contrast_w;
			_fxPostProcess.bwfHueShift.value = RadialWhiteBlackBlur.HueShift;
			_fxPostProcess.bwfReverse.value = RadialWhiteBlackBlur.Reverse;
			_fxPostProcess.ScanOn.value = RadialWhiteBlackBlur.scanOn;
			_fxPostProcess.ScanParam.value = RadialWhiteBlackBlur.scanParam;
			_fxPostProcess.bwfMaskMap.value = RadialWhiteBlackBlur.maskMap;
			_fxPostProcess.bwfMaskTilingOffset.value = RadialWhiteBlackBlur.maskTilingOffset;
			_fxPostProcess.bwfMaskScale.value = RadialWhiteBlackBlur._maskScale;
		}
	}

	private void RadialWhiteBlackBlur_OnCleanup()
	{
		RadialWhiteBlackBlur.isEnable = false;
		_fxPostProcess.isEnabled.value = false;
		_fxPostProcess.Custom1x.value = 0f;
		_fxPostProcess.Custom1y.value = 0f;
		_fxPostProcess.Custom1z.value = 0f;
		_fxPostProcess.Custom1w.value = 0f;
		_fxPostProcess.Custom2x.value = 0f;
		_fxPostProcess.Custom2y.value = 0f;
		_fxPostProcess.Custom2z.value = 0f;
		_fxPostProcess.Custom2w.value = 0f;
		_fxPostProcess.UseDesaturate.value = false;
		_fxPostProcess.Desaturate.value = 0f;
	}

	private void RippleRing_UpdatePerParticle(float psTime)
	{
		_screenFX.isEnabled.value = false;
		_screenFX.rippleRingEnabled.value = true;
		if (RippleRingAnim)
		{
			_screenFX.ringIntensity.value = RippleRing.scaleCurve.Evaluate(psTime * RippleRing.intensity) * _rippleRingFadeMultiplier;
			_screenFX.progress.value = RippleRing.rippleCurve.Evaluate(psTime * RippleRing.duration);
		}
		else
		{
			_screenFX.progress.value = RippleRing.progress;
			_screenFX.ringScale.value = RippleRing.scale;
			_screenFX.ringThickness.value = RippleRing.ringThickness;
			_screenFX.ringIntensity.value = RippleRing.intensity * _rippleRingFadeMultiplier;
		}
		_screenFX.manualMode.value = RippleRingAnim;
		_screenFX.loop.value = RippleRing.loop;
		_screenFX.ringSpeed.value = RippleRing.speed;
		_screenFX.ringScale.value = RippleRing.scale;
		_screenFX.ringThickness.value = RippleRing.ringThickness;
		_screenFX.waveSharpness.value = RippleRing.waveSharpness;
		_screenFX.waveFalloff.value = RippleRing.waveFalloff;
		_screenFX.frequency.value = RippleRing.frequency;
		_screenFX.rippleColor.value = RippleRing.rippleColor;
		_screenFX.rippleCenter.value = RippleRing.rippleCenter;
	}

	private void RippleRing_ApplyStaticParams()
	{
		if ((bool)_screenFX)
		{
			_screenFX.isEnabled.value = false;
			_screenFX.manualMode.value = RippleRingAnim;
			_screenFX.loop.value = RippleRing.loop;
			_screenFX.ringSpeed.value = RippleRing.speed;
			_screenFX.ringScale.value = RippleRing.scale;
			_screenFX.ringThickness.value = RippleRing.ringThickness;
			_screenFX.waveSharpness.value = RippleRing.waveSharpness;
			_screenFX.waveFalloff.value = RippleRing.waveFalloff;
			_screenFX.frequency.value = RippleRing.frequency;
			_screenFX.rippleColor.value = RippleRing.rippleColor;
			_screenFX.rippleCenter.value = RippleRing.rippleCenter;
		}
	}

	private void ScreenOverlay_UpdatePerParticle(float psTime, Vector4 custom1, Vector4 custom2)
	{
		_screenFX.isEnabled.value = true;
		_screenFX.isEnabled.value = ScreenOverlay.isEnable;
		_screenFX.rippleRingEnabled.value = false;
		ScreenOverlay.isEnable = true;
		_screenFX.mainColorScale.value = ScreenOverlay.overlayIntensityCurve.Evaluate(psTime);
		_screenFX.ringIntensity.value = custom1.x;
		_screenFX.ringSpeed.value = custom1.y;
		_screenFX.ringScale.value = custom1.z;
		_screenFX.rippleCenter.value = new Vector2(0.5f + custom2.x * 0.5f, 0.5f + custom2.y * 0.5f);
	}

	private void ScreenOverlay_ApplyStaticParams()
	{
		if ((bool)_screenFX)
		{
			_screenFX.isEnabled.value = ScreenOverlay.isEnable;
			_screenFX.rippleRingEnabled.value = false;
			_screenFX.mainColor.value = ScreenOverlay.mainColor;
			_screenFX.mainColorScale.value = ScreenOverlay.mainColorScale;
			_screenFX.mainTex.value = ScreenOverlay.mainTex;
			_screenFX.mainTexPanner.value = ScreenOverlay.mainTexPanner;
			_screenFX.usePolarUV.value = ScreenOverlay.usePolarUV;
			_screenFX.centerX.value = ScreenOverlay.centerX;
			_screenFX.centerY.value = ScreenOverlay.centerY;
			_screenFX.disturbOn.value = ScreenOverlay.disturbOn;
			_screenFX.disturbTex.value = ScreenOverlay.disturbTex;
			_screenFX.disturbStr.value = ScreenOverlay.disturbStr;
			_screenFX.disturbDir.value = ScreenOverlay.disturbDir;
			_screenFX.disturbPanner.value = ScreenOverlay.disturbPanner;
			_screenFX.disturbUsePolarUV.value = ScreenOverlay.disturbUsePolarUV;
			_screenFX.disturbCustomZ.value = ScreenOverlay.disturbCustomZ;
			_screenFX.contorlDisturbOn.value = ScreenOverlay.contorlDisturbOn;
			_screenFX.fadeTex.value = ScreenOverlay.fadeTex;
			_screenFX.fadeTexPanner.value = ScreenOverlay.fadeTexPanner;
			_screenFX.disturbFadeTex.value = ScreenOverlay.disturbFadeTex;
			_screenFX.fadeUsePolarUV.value = ScreenOverlay.fadeUsePolarUV;
			_screenFX.maskTex.value = ScreenOverlay.maskTex;
			_screenFX.maskTexPanner.value = ScreenOverlay.maskTexPanner;
			_screenFX.maskUsePolarUV.value = ScreenOverlay.maskUsePolarUV;
			_screenFX.rampTex.value = ScreenOverlay.rampTex;
			_screenFX.rampDisStr.value = ScreenOverlay.rampDisStr;
			_screenFX.disturbRamp.value = ScreenOverlay.disturbRamp;
			_screenFX.dissolutionOn.value = ScreenOverlay.dissolutionOn;
			_screenFX.dissolutionTex.value = ScreenOverlay.dissolutionTex;
			_screenFX.dissolution.value = ScreenOverlay.dissolution;
			_screenFX.hardness.value = ScreenOverlay.hardness;
			_screenFX.dissolutionTexPanner.value = ScreenOverlay.dissolutionTexPanner;
			_screenFX.invers.value = ScreenOverlay.invers;
			_screenFX.dissolutionUsePolarUV.value = ScreenOverlay.dissolutionUsePolarUV;
			_screenFX.dissolutionCustomW.value = ScreenOverlay.dissolutionCustomW;
			_screenFX.cus1XContorlDisOn.value = ScreenOverlay.cus1XContorlDisOn;
		}
	}

	private void ScreenOverlay_OnCleanup()
	{
		_screenFX.isEnabled.value = false;
		_screenFX.rippleRingEnabled.value = false;
		ScreenOverlay.isEnable = false;
		RippleRing.isEnable = false;
	}
}
