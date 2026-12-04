using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

public sealed class GameRenderLOD
{
	private struct FullScreenUICameraState
	{
		public Camera camera;

		public int cullingMask;

		public CameraClearFlags clearFlags;

		public Color backgroundColor;

		public bool useOcclusionCulling;

		public bool allowHDR;

		public bool allowMSAA;

		public DepthTextureMode depthTextureMode;

		public bool hasUniversalCameraData;

		public bool renderShadows;

		public CameraOverrideOption requiresDepthOption;

		public CameraOverrideOption requiresColorOption;

		public bool renderPostProcessing;

		public AntialiasingMode antialiasing;

		public AntialiasingQuality antialiasingQuality;

		public bool stopNaN;

		public bool dithering;

		public bool allowXRRendering;
	}

	private int adaptiveAdditionalLightLimit;

	private static GameRenderLOD instance;

	private static readonly string LODPrfsStr = "GameRenderLODLevel";

	private static readonly int EidtorMaxAddLightCount = 32;

	private static readonly int EidtorMaxVegetationAddLightCount = 4;

	private Dictionary<GameRender.FeatureStateType, bool> featureStateMap = new Dictionary<GameRender.FeatureStateType, bool>();

	private LODSetting currentSetting;

	private int addLightCount;

	private int vegetationAddLightCount;

	private UniversalRenderPipelineAsset shadowDistanceAsset;

	private float baseShadowDistance;

	private bool hasBaseShadowDistance;

	private readonly AdaptiveShadowDistance adaptiveShadowDistance = new AdaptiveShadowDistance();

	private bool forcelyVegetationCulling = true;

	private bool forcelyCloseToneShape;

	private FullScreenUICameraState fullScreenUICameraState;

	private bool hasFullScreenUICameraState;

	private const int DynamicFrameRateMin = 24;

	private const int DynamicFrameRateMax = 60;

	private const int DynamicFrameRateMaxCandidateCount = 8;

	private const int DynamicFrameRateLargeGap = 24;

	private const int DynamicFrameRateRoundStep = 5;

	private const float DynamicFrameRateStableRatio = 0.9f;

	private readonly int[] dynamicFrameRateCandidates = new int[8];

	internal bool CanLimitAdaptiveAdditionalLights
	{
		get
		{
			if (addLightCount > 2)
			{
				return GameRender.Instance.AddLightCount > 2;
			}
			return false;
		}
	}

	public int AdaptiveBaseRevision { get; private set; }

	public float AdaptiveRenderScaleMultiplier { get; private set; } = 1f;

	public float AdaptiveBaseRenderScale { get; private set; } = 1f;

	public static GameRenderLOD Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new GameRenderLOD();
			}
			return instance;
		}
	}

	public GameRender.ShadowType ShadowType { get; private set; }

	public GameRender.LODLevel Quality { get; private set; }

	public int QualityInt => (int)Quality;

	private UniversalRenderPipelineAsset renderPipelineAsset => GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

	public bool SupportInstancing { get; }

	public bool SupportComputeBuffer { get; }

	public bool FXAAEnabled { get; private set; }

	public int VegetationFieldLength { get; private set; }

	public int VegetationFieldTolerance { get; private set; }

	public bool VegetationCulling
	{
		get
		{
			if (forcelyVegetationCulling)
			{
				return VegetationFieldLength > 0;
			}
			return false;
		}
	}

	public static bool IsFullScreenUIEnabled { get; private set; }

	public event Action LODLevelChanged;

	internal void SetAdaptiveAdditionalLightLimit(int limit)
	{
		limit = Mathf.Max(0, limit);
		if (adaptiveAdditionalLightLimit != limit)
		{
			adaptiveAdditionalLightLimit = limit;
			SetAddtionalLightKeywords(GameRender.Instance.AddLightCount < 1);
		}
	}

	public void SetAdaptiveRenderScale(float multiplier, float baseRenderScale = 1f)
	{
		AdaptiveRenderScaleMultiplier = ((float.IsNaN(multiplier) || float.IsInfinity(multiplier) || multiplier <= 0f) ? 1f : multiplier);
		AdaptiveBaseRenderScale = ((float.IsNaN(baseRenderScale) || float.IsInfinity(baseRenderScale) || baseRenderScale <= 0f) ? 1f : baseRenderScale);
	}

	private GameRenderLOD()
	{
		SupportInstancing = SystemInfo.supportsInstancing;
		SupportComputeBuffer = SupportInstancing && SystemInfo.supportsComputeShaders && SystemInfo.maxComputeBufferInputsVertex >= 3;
		GameRender.SetKeyward(GameRender.ToneInstanced, !SupportComputeBuffer);
		GameRender.SetKeyward(GameRender.ToneIndirect, SupportComputeBuffer);
		Application.quitting -= OnApplicationQuitting;
		Application.quitting += OnApplicationQuitting;
	}

	private void SetEditorDefaultSetting()
	{
		SetState(GameRender.FeatureStateType.Vegetation, state: true);
		SetState(GameRender.FeatureStateType.CelAddLight, state: true);
		SetState(GameRender.FeatureStateType.Volume, state: true);
		SetState(GameRender.FeatureStateType.Weather, state: true);
		SetState(GameRender.FeatureStateType.PrePass, state: true);
		SetState(GameRender.FeatureStateType.SortingPass, state: true);
		SetState(GameRender.FeatureStateType.ToneShape, state: true);
		SetState(GameRender.FeatureStateType.PlanarShadow, state: true);
		SetState(GameRender.FeatureStateType.ProceduralSkyBox, state: true);
		Shader.SetGlobalInt(GameRender.MaxAddLightCount, EidtorMaxAddLightCount);
		Shader.SetGlobalInt(GameRender.MaxVegetationAddLightCount, EidtorMaxVegetationAddLightCount);
		addLightCount = EidtorMaxAddLightCount;
		vegetationAddLightCount = EidtorMaxAddLightCount;
		Shader.EnableKeyword(GameRender.AddtionalLightEnabled);
		VegetationFieldLength = 60;
		VegetationFieldTolerance = 4;
	}

	public int? GetSavedLODLevel()
	{
		if (!PlayerPrefs.HasKey(LODPrfsStr))
		{
			return null;
		}
		return PlayerPrefs.GetInt(LODPrfsStr);
	}

	public void SetLODSetting(GameRender.LODLevel level, LODSetting lod, bool saveLevel = true)
	{
		bool flag = Quality != level;
		Quality = level;
		ApplyLODSetting(lod);
		GameRender.SetKeyward(GameRender.ShaderLODLow, level == GameRender.LODLevel.Low);
		GameRender.SetKeyward(GameRender.ShaderLODMedium, level == GameRender.LODLevel.Medium);
		GameRender.SetKeyward(GameRender.ShadowMapEnabled, ShadowType == GameRender.ShadowType.HardShadows);
		if (saveLevel)
		{
			PlayerPrefs.SetInt(LODPrfsStr, QualityInt);
		}
		if (flag)
		{
			RenderPipelineManager.beginFrameRendering -= OnLODRenderFrameStarted;
			RenderPipelineManager.beginFrameRendering += OnLODRenderFrameStarted;
		}
	}

	private void OnLODRenderFrameStarted(ScriptableRenderContext context, Camera[] cameras)
	{
		RenderPipelineManager.beginFrameRendering -= OnLODRenderFrameStarted;
		LODLevelChanged?.Invoke();
	}

	private void ApplyLODSetting(LODSetting setting)
	{
		currentSetting = setting;
		int unityQuality = setting.unityQuality;
		if (unityQuality != QualitySettings.GetQualityLevel())
		{
			QualitySettings.SetQualityLevel(unityQuality);
		}
		ApplyLighting(setting);
		ApplyFeatureStates(setting);
		SetHDREnable(setting.useHDR);
		SetAntiAliasing(setting.antiAliasingMode);
		VegetationFieldLength = setting.VegetationFieldLength;
		VegetationFieldTolerance = setting.VegetationFieldTolerance;
		adaptiveShadowDistance.SetSetting(setting);
		AdaptiveBaseRevision++;
	}

	private void ApplyLighting(LODSetting setting)
	{
		addLightCount = setting.AddtionalLightCount;
		vegetationAddLightCount = setting.VegetationAddtionalLightCount;
		SetAddtionalLightKeywords(GameRender.Instance.AddLightCount < 1);
		ShadowType = setting.shadow;
	}

	private void ApplyFeatureStates(LODSetting setting)
	{
		SetState(GameRender.FeatureStateType.Vegetation, setting.VegetationEnable);
		SetState(GameRender.FeatureStateType.CelAddLight, setting.CelLightEnable);
		SetState(GameRender.FeatureStateType.Volume, setting.VolumeEnable);
		SetState(GameRender.FeatureStateType.Weather, setting.WeatherEnable);
		SetState(GameRender.FeatureStateType.PrePass, setting.PrepassEnable);
		SetState(GameRender.FeatureStateType.SortingPass, setting.SortingPassEnable);
		ApplyToneShapeState(setting);
		SetState(GameRender.FeatureStateType.PlanarShadow, setting.shadow == GameRender.ShadowType.PlanarShadow);
		SetState(GameRender.FeatureStateType.ProceduralSkyBox, setting.ProceduralSkyBox);
	}

	public void SetAddtionalLightKeywords(bool forcelyClose)
	{
		if (forcelyClose)
		{
			Shader.DisableKeyword(GameRender.AddtionalLightEnabled);
			return;
		}
		int num = addLightCount;
		int num2 = vegetationAddLightCount;
		if (adaptiveAdditionalLightLimit > 0)
		{
			num = Mathf.Min(num, adaptiveAdditionalLightLimit);
			num2 = Mathf.Min(num2, adaptiveAdditionalLightLimit);
		}
		if (num > 0)
		{
			Shader.SetGlobalInt(GameRender.MaxAddLightCount, num);
			Shader.EnableKeyword(GameRender.AddtionalLightEnabled);
		}
		else
		{
			Shader.DisableKeyword(GameRender.AddtionalLightEnabled);
		}
		if (num2 > 0)
		{
			Shader.SetGlobalInt(GameRender.MaxVegetationAddLightCount, num2);
		}
	}

	public bool GetState(GameRender.FeatureStateType t)
	{
		if (featureStateMap.TryGetValue(t, out var value))
		{
			return value;
		}
		return false;
	}

	public void SetState(GameRender.FeatureStateType t, bool state)
	{
		featureStateMap.set_Item(t, state);
	}

	public void SaveStateByPrefs(GameRender.FeatureStateType t, bool state)
	{
		string key = t.ToString();
		int value = (state ? 1 : 0);
		PlayerPrefs.SetInt(key, value);
		featureStateMap.set_Item(t, state);
	}

	public bool GetStateByPrefs(GameRender.FeatureStateType t)
	{
		bool flag = PlayerPrefs.GetInt(t.ToString()) != 0;
		featureStateMap.set_Item(t, flag);
		return flag;
	}

	public bool LODEnabled(GameRender.LODLevel level)
	{
		return QualityInt >= (int)level;
	}

	public static void LockFrame(int frame)
	{
		Application.targetFrameRate = frame;
	}

	public static void SetResolution(int height)
	{
		int width = Screen.width;
		int height2 = Screen.height;
		float num = (float)width / (float)height2;
		Screen.SetResolution((int)((float)height * num), height, fullscreen: true);
	}

	private void SetHDREnable(bool enable)
	{
		if (!(renderPipelineAsset == null))
		{
			renderPipelineAsset.supportsHDR = enable;
			renderPipelineAsset.colorGradingMode = (enable ? ColorGradingMode.HighDynamicRange : ColorGradingMode.LowDynamicRange);
		}
	}

	public bool SetShadowDistance(float distance)
	{
		if (!Application.isPlaying)
		{
			return false;
		}
		UniversalRenderPipelineAsset universalRenderPipelineAsset = renderPipelineAsset;
		if (universalRenderPipelineAsset == null)
		{
			return false;
		}
		CacheBaseShadowDistance(universalRenderPipelineAsset);
		universalRenderPipelineAsset.shadowDistance = distance;
		return true;
	}

	public void UpdateAdaptiveShadowDistance(Vector3 worldCenter)
	{
		if (Application.isPlaying && adaptiveShadowDistance.TryEvaluate(worldCenter, out var shadowDistance))
		{
			SetShadowDistance(shadowDistance);
		}
	}

	private void CacheBaseShadowDistance(UniversalRenderPipelineAsset asset)
	{
		if (!hasBaseShadowDistance || !(shadowDistanceAsset == asset))
		{
			RestoreBaseShadowDistance();
			shadowDistanceAsset = asset;
			baseShadowDistance = asset.shadowDistance;
			hasBaseShadowDistance = true;
		}
	}

	private void RestoreBaseShadowDistance()
	{
		if (hasBaseShadowDistance && !(shadowDistanceAsset == null))
		{
			shadowDistanceAsset.shadowDistance = baseShadowDistance;
			shadowDistanceAsset = null;
			hasBaseShadowDistance = false;
		}
	}

	private void OnApplicationQuitting()
	{
		RenderPipelineManager.beginFrameRendering -= OnLODRenderFrameStarted;
		SetAdaptiveRenderScale(1f);
		RestoreMainCameraAfterFullScreenUI();
		RestoreBaseShadowDistance();
	}

	private void SetAntiAliasing(GameRender.AntiAliasing mode)
	{
		if (!(renderPipelineAsset == null))
		{
			FXAAEnabled = mode == GameRender.AntiAliasing.FXAA;
			if (mode == GameRender.AntiAliasing._2xMSAA || mode == GameRender.AntiAliasing._4xMSAA || mode == GameRender.AntiAliasing._8xMSAA)
			{
				renderPipelineAsset.msaaSampleCount = (int)mode;
			}
			else
			{
				renderPipelineAsset.msaaSampleCount = 1;
			}
		}
	}

	public void SetVegetationCulling(bool culling)
	{
		forcelyVegetationCulling = culling;
	}

	private void ApplyToneShapeState(LODSetting setting)
	{
		SetState(GameRender.FeatureStateType.ToneShape, !forcelyCloseToneShape && setting.ToneShapeEnable);
	}

	public void SetSceneToneShapeEnable(bool enable)
	{
		forcelyCloseToneShape = !enable;
		ApplyToneShapeState(currentSetting);
	}

	public void RestoreLastSceneToneShapeState()
	{
		ApplyToneShapeState(currentSetting);
	}

	public void OnFullScreenUIEnabled(bool enable)
	{
		IsFullScreenUIEnabled = enable;
		if (enable)
		{
			CacheAndOptimizeMainCameraForFullScreenUI();
			featureStateMap.set_Item(GameRender.FeatureStateType.Vegetation, false);
			featureStateMap.set_Item(GameRender.FeatureStateType.CelAddLight, false);
			featureStateMap.set_Item(GameRender.FeatureStateType.Weather, false);
			featureStateMap.set_Item(GameRender.FeatureStateType.PrePass, false);
			featureStateMap.set_Item(GameRender.FeatureStateType.SortingPass, false);
			featureStateMap.set_Item(GameRender.FeatureStateType.PlanarShadow, false);
		}
		else
		{
			RestoreMainCameraAfterFullScreenUI();
			if (currentSetting != null)
			{
				ApplyFeatureStates(currentSetting);
			}
		}
	}

	private void CacheAndOptimizeMainCameraForFullScreenUI()
	{
		if (hasFullScreenUICameraState)
		{
			return;
		}
		Camera main = Camera.main;
		if (!(main == null))
		{
			FullScreenUICameraState fullScreenUICameraState = new FullScreenUICameraState
			{
				camera = main,
				cullingMask = main.cullingMask,
				clearFlags = main.clearFlags,
				backgroundColor = main.backgroundColor,
				useOcclusionCulling = main.useOcclusionCulling,
				allowHDR = main.allowHDR,
				allowMSAA = main.allowMSAA,
				depthTextureMode = main.depthTextureMode
			};
			if (main.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				fullScreenUICameraState.hasUniversalCameraData = true;
				fullScreenUICameraState.renderShadows = component.renderShadows;
				fullScreenUICameraState.requiresDepthOption = component.requiresDepthOption;
				fullScreenUICameraState.requiresColorOption = component.requiresColorOption;
				fullScreenUICameraState.renderPostProcessing = component.renderPostProcessing;
				fullScreenUICameraState.antialiasing = component.antialiasing;
				fullScreenUICameraState.antialiasingQuality = component.antialiasingQuality;
				fullScreenUICameraState.stopNaN = component.stopNaN;
				fullScreenUICameraState.dithering = component.dithering;
				fullScreenUICameraState.allowXRRendering = component.allowXRRendering;
			}
			this.fullScreenUICameraState = fullScreenUICameraState;
			hasFullScreenUICameraState = true;
			ApplyMainCameraFullScreenUIOptimization(main, fullScreenUICameraState.hasUniversalCameraData ? component : null);
		}
	}

	private void ApplyMainCameraFullScreenUIOptimization(Camera camera, UniversalAdditionalCameraData cameraData)
	{
		camera.cullingMask = 0;
		camera.clearFlags = CameraClearFlags.Nothing;
		camera.backgroundColor = Color.clear;
		camera.useOcclusionCulling = false;
		camera.allowHDR = false;
		camera.allowMSAA = false;
		camera.depthTextureMode = DepthTextureMode.None;
		if (!(cameraData == null))
		{
			cameraData.renderShadows = false;
			cameraData.requiresDepthOption = CameraOverrideOption.Off;
			cameraData.requiresColorOption = CameraOverrideOption.Off;
			cameraData.renderPostProcessing = false;
			cameraData.antialiasing = AntialiasingMode.None;
			cameraData.stopNaN = false;
			cameraData.dithering = false;
			cameraData.allowXRRendering = false;
		}
	}

	private void RestoreMainCameraAfterFullScreenUI()
	{
		if (!hasFullScreenUICameraState)
		{
			return;
		}
		FullScreenUICameraState fullScreenUICameraState = this.fullScreenUICameraState;
		Camera camera = fullScreenUICameraState.camera;
		if (camera != null)
		{
			camera.cullingMask = fullScreenUICameraState.cullingMask;
			camera.clearFlags = fullScreenUICameraState.clearFlags;
			camera.backgroundColor = fullScreenUICameraState.backgroundColor;
			camera.useOcclusionCulling = fullScreenUICameraState.useOcclusionCulling;
			camera.allowHDR = fullScreenUICameraState.allowHDR;
			camera.allowMSAA = fullScreenUICameraState.allowMSAA;
			camera.depthTextureMode = fullScreenUICameraState.depthTextureMode;
			if (fullScreenUICameraState.hasUniversalCameraData && camera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				component.renderShadows = fullScreenUICameraState.renderShadows;
				component.requiresDepthOption = fullScreenUICameraState.requiresDepthOption;
				component.requiresColorOption = fullScreenUICameraState.requiresColorOption;
				component.renderPostProcessing = fullScreenUICameraState.renderPostProcessing;
				component.antialiasing = fullScreenUICameraState.antialiasing;
				component.antialiasingQuality = fullScreenUICameraState.antialiasingQuality;
				component.stopNaN = fullScreenUICameraState.stopNaN;
				component.dithering = fullScreenUICameraState.dithering;
				component.allowXRRendering = fullScreenUICameraState.allowXRRendering;
			}
		}
		this.fullScreenUICameraState = default;
		hasFullScreenUICameraState = false;
	}

	public int CalculateDynamicFrameRate(int userFrameRate, float currentFrameRate)
	{
		int currentRefreshRate = GetCurrentRefreshRate();
		return SelectDynamicFrameRate(userFrameRate, currentFrameRate, currentRefreshRate);
	}

	private int NormalizeRefreshRate(int refreshRate)
	{
		if (refreshRate <= 0)
		{
			return 60;
		}
		return refreshRate;
	}

	private int SelectDynamicFrameRate(int userFrameRate, float currentFrameRate, int refreshRate)
	{
		int num = ClampDynamicFrameRate(userFrameRate);
		int count = 0;
		count = AddDynamicFrameRateCandidate(dynamicFrameRateCandidates, count, num, num);
		int num2 = refreshRate / 24;
		for (int i = 1; i <= num2; i++)
		{
			if (refreshRate % i == 0)
			{
				int frameRate = refreshRate / i;
				count = AddDynamicFrameRateCandidate(dynamicFrameRateCandidates, count, frameRate, num);
			}
		}
		SortDynamicFrameRateCandidates(dynamicFrameRateCandidates, count);
		count = AddLargeGapDynamicFrameRateCandidates(dynamicFrameRateCandidates, count, num);
		SortDynamicFrameRateCandidates(dynamicFrameRateCandidates, count);
		for (int j = 0; j < count; j++)
		{
			int num3 = dynamicFrameRateCandidates[j];
			if (CanReachDynamicFrameRate(num3, currentFrameRate))
			{
				return num3;
			}
		}
		return 24;
	}

	private int ClampDynamicFrameRate(int frameRate)
	{
		return Mathf.Clamp(frameRate, 24, 60);
	}

	private int AddDynamicFrameRateCandidate(int[] candidates, int count, int frameRate, int maxFrameRate)
	{
		if (frameRate < 24 || frameRate > maxFrameRate)
		{
			return count;
		}
		for (int i = 0; i < count; i++)
		{
			if (candidates[i] == frameRate)
			{
				return count;
			}
		}
		if (count >= candidates.Length)
		{
			return count;
		}
		candidates[count] = frameRate;
		return count + 1;
	}

	private int AddLargeGapDynamicFrameRateCandidates(int[] candidates, int count, int maxFrameRate)
	{
		int num = count;
		for (int i = 0; i < num - 1; i++)
		{
			int num2 = candidates[i];
			int num3 = candidates[i + 1];
			if (num2 - num3 >= 24)
			{
				int frameRate = RoundDynamicFrameRate((num2 + num3) / 2);
				count = AddDynamicFrameRateCandidate(candidates, count, frameRate, maxFrameRate);
			}
		}
		return count;
	}

	private int RoundDynamicFrameRate(int frameRate)
	{
		int num = 2;
		return (frameRate + num) / 5 * 5;
	}

	private void SortDynamicFrameRateCandidates(int[] candidates, int count)
	{
		for (int i = 0; i < count - 1; i++)
		{
			for (int j = i + 1; j < count; j++)
			{
				if (candidates[i] < candidates[j])
				{
					int num = candidates[i];
					candidates[i] = candidates[j];
					candidates[j] = num;
				}
			}
		}
	}

	private bool CanReachDynamicFrameRate(int frameRate, float currentFrameRate)
	{
		if (currentFrameRate <= 0f)
		{
			return true;
		}
		return currentFrameRate >= (float)frameRate * 0.9f;
	}

	private int GetCurrentRefreshRate()
	{
		int refreshRate = Screen.currentResolution.refreshRate;
		return NormalizeRefreshRate(refreshRate);
	}
}
