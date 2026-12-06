using System;
using System.Collections.Generic;
using Framework.Helper;
using UnityEngine;
using UnityEngine.Device;
using UnityEngine.Rendering.Universal;

public class RenderMgr : MonoBehaviour
{
	public class OverrideSetting
	{
		public float renderTargetScaleRatio;

		public bool disableMSAA;
	}

	[SerializeField]
	private GraphicProfile profile;

	private RenderTextureFormat _mainRTFormat;

	private Dictionary<string, RenderTexture> _rtDict = new Dictionary<string, RenderTexture>();

	private bool _supportHDRFormat;

	private int _supportMSAA;

	private GraphicProfile.QualityLevel _recommendGraphicLevel;

	private List<Camera> _bindCameras = new List<Camera>();

	private RenderTexture _mainRT;

	private RenderTexture _mainBlit;

	private GraphicProfile.QualityLevel _currentQualityLevel;

	private float _renderTargetScale = 1f;

	public int WidthMainRT { get; private set; }

	public int HeightMainRT { get; private set; }

	public GraphicProfile.QualityLevel RecommendGraphicLevel => _recommendGraphicLevel;

	public RenderTexture CreateRenderTexture(string rtName, int width, int height, bool hdr, int aa = 1)
	{
		width = ((width != 0) ? ((int)((float)width * _renderTargetScale)) : WidthMainRT);
		height = ((height != 0) ? ((int)((float)height * _renderTargetScale)) : HeightMainRT);
		RenderTextureFormat rTFormat = GetRTFormat(hdr);
		int num = ((aa == 0) ? GetProperMSAASampleCount(hdr) : aa);
		if (!_rtDict.TryGetValue(rtName, out var value) || value.width != width || value.height != height || value.format != rTFormat || value.antiAliasing != num)
		{
			value = new RenderTexture(width, height, 24, rTFormat)
			{
				autoGenerateMips = false,
				antiAliasing = num
			};
			value.Create();
			value.name = rtName;
			_rtDict.set_Item(rtName, value);
		}
		return value;
	}

	public void DestroyRenderTexture(string rtName)
	{
		if (_rtDict.TryGetValue(rtName, out var value))
		{
			_rtDict.Remove(rtName);
			value.Release();
			UnityEngine.Object.Destroy(value);
		}
	}

	public bool GetCurrentPAASetting()
	{
		return profile.GetSetting(_currentQualityLevel)?.paa ?? false;
	}

	public GraphicProfile.QualitySetting GetDefinedQualitySetting(GraphicProfile.QualityLevel level)
	{
		if (level == GraphicProfile.QualityLevel.Unknown || level == GraphicProfile.QualityLevel.Custom)
		{
			return null;
		}
		return new GraphicProfile.QualitySetting(profile.GetSetting(level));
	}

	public GraphicProfile.QualitySetting GetCustomQualitySetting()
	{
		return profile.GetSetting(GraphicProfile.QualityLevel.Custom);
	}

	public void OverrideGraphicSetting(OverrideSetting overrideSetting)
	{
		ApplyGraphicSetting(_currentQualityLevel, overrideSetting);
	}

	public void ApplyGraphicSetting(GraphicProfile.QualityLevel level, OverrideSetting overrideSetting = null)
	{
		_currentQualityLevel = level;
		GraphicProfile.QualitySetting setting = profile.GetSetting(_currentQualityLevel);
		QualitySettings.SetQualityLevel(setting.qualityIndex);
		switch (setting.resolution)
		{
		case GraphicProfile.CommonLevel.Low:
			_renderTargetScale = Mathf.Min(0.6f, 648f / (float)Screen.width);
			break;
		case GraphicProfile.CommonLevel.Middle:
			_renderTargetScale = Mathf.Min(0.8f, 864f / (float)Screen.width);
			break;
		case GraphicProfile.CommonLevel.High:
			_renderTargetScale = Mathf.Min(1f, 1080f / (float)Screen.width);
			break;
		}
		if (overrideSetting != null)
		{
			_renderTargetScale *= overrideSetting.renderTargetScaleRatio;
		}
		_renderTargetScale = (float)Math.Round(_renderTargetScale, 2);
		WidthMainRT = (int)((float)Screen.width * _renderTargetScale);
		HeightMainRT = (int)((float)Screen.height * _renderTargetScale);
		UniversalRenderPipelineAsset universalRenderPipelineAsset = (UniversalRenderPipelineAsset)QualitySettings.renderPipeline;
		universalRenderPipelineAsset.renderScale = 1f;
		universalRenderPipelineAsset.upscalingFilter = UpscalingFilterSelection.Auto;
		int num = GetMSAASampleCountByLevel(setting.msaa);
		if (overrideSetting != null && overrideSetting.disableMSAA)
		{
			num = 1;
		}
		if (universalRenderPipelineAsset.msaaSampleCount != num)
		{
			universalRenderPipelineAsset.msaaSampleCount = num;
		}
		universalRenderPipelineAsset.supportsHDR = setting.hdr;
		for (int i = 0; i < _bindCameras.Count; i++)
		{
			if (_bindCameras.get_Item(i) != null)
			{
				_bindCameras.get_Item(i).targetTexture = null;
			}
		}
		_bindCameras.Clear();
		CreateMainRT();
		ApplyHighFrameRate();
	}

	public void SetupCamera(Camera cam)
	{
		if (!_bindCameras.Contains(cam) && cam != null)
		{
			if (_mainRT != null && cam.targetTexture != _mainRT)
			{
				cam.targetTexture = _mainRT;
			}
			ApplySettingToCamera(cam);
			_bindCameras.Add(cam);
		}
	}

	public void FrameEnd()
	{
		for (int num = _bindCameras.Count - 1; num >= 0; num--)
		{
			if (_bindCameras.get_Item(num) == null)
			{
				_bindCameras.RemoveAt(num);
			}
		}
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
		if (_mainRT != null)
		{
			_mainRT.Release();
			UnityEngine.Object.Destroy(_mainRT);
			_mainRT = null;
		}
		if (_mainBlit != null)
		{
			_mainBlit.Release();
			UnityEngine.Object.Destroy(_mainBlit);
			_mainBlit = null;
		}
	}

	private RenderTextureFormat GetRTFormat(bool hdr)
	{
		if (!hdr)
		{
			return _mainRTFormat;
		}
		return RenderTextureFormat.RGB111110Float;
	}

	private void CreateMainRT()
	{
		bool hdr = profile.GetSetting(_currentQualityLevel).hdr && _supportHDRFormat;
		RenderTextureFormat rTFormat = GetRTFormat(hdr);
		int properMSAASampleCount = GetProperMSAASampleCount(hdr);
		if (_mainRT == null || _mainRT.width != WidthMainRT || _mainRT.height != HeightMainRT || _mainRT.format != rTFormat || _mainRT.antiAliasing != properMSAASampleCount)
		{
			if (_mainRT != null)
			{
				_mainRT.Release();
				UnityEngine.Object.Destroy(_mainRT);
			}
			_mainRT = new RenderTexture(WidthMainRT, HeightMainRT, 0, rTFormat)
			{
				autoGenerateMips = false,
				antiAliasing = properMSAASampleCount,
				name = "_MainRT"
			};
			_mainRT.Create();
			_mainRT.SetGlobalShaderProperty(_mainRT.name);
		}
		if (_mainBlit == null || _mainBlit.width != WidthMainRT || _mainBlit.height != HeightMainRT || _mainBlit.format != rTFormat)
		{
			if (_mainBlit != null)
			{
				_mainBlit.Release();
				UnityEngine.Object.Destroy(_mainBlit);
			}
			_mainBlit = new RenderTexture(WidthMainRT, HeightMainRT, 0, rTFormat)
			{
				autoGenerateMips = false,
				antiAliasing = 1,
				name = "_MainBlit"
			};
			_mainBlit.Create();
			_mainBlit.SetGlobalShaderProperty(_mainBlit.name);
		}
	}

	public void ApplyHighFrameRate()
	{
		GraphicProfile.QualitySetting setting = profile.GetSetting(_currentQualityLevel);
		if (setting != null)
		{
			Application.targetFrameRate = (setting.highFrameRate ? 60 : 30);
		}
	}

	private void ApplySettingToCamera(Camera cam)
	{
		if (cam != null)
		{
			GraphicProfile.QualitySetting setting = profile.GetSetting(_currentQualityLevel);
			UniversalAdditionalCameraData component = cam.gameObject.GetComponent<UniversalAdditionalCameraData>();
			if (component != null)
			{
				component.renderPostProcessing = true;
				component.antialiasing = (setting.paa ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.None);
			}
		}
	}

	private int GetMSAASampleCountByLevel(GraphicProfile.CommonLevel level)
	{
		int result = 1;
		switch (level)
		{
		case GraphicProfile.CommonLevel.Low:
			result = 1;
			break;
		case GraphicProfile.CommonLevel.Middle:
			result = 2;
			break;
		case GraphicProfile.CommonLevel.High:
			result = 4;
			break;
		}
		return result;
	}

	private int GetProperMSAASampleCount(bool hdr)
	{
		switch (((UniversalRenderPipelineAsset)QualitySettings.renderPipeline).msaaSampleCount)
		{
		case 4:
			if ((_supportMSAA & (hdr ? 64 : 4)) != 0)
			{
				return 4;
			}
			if ((_supportMSAA & (hdr ? 32 : 2)) != 0)
			{
				return 2;
			}
			break;
		case 2:
			if ((_supportMSAA & (hdr ? 32 : 2)) != 0)
			{
				return 2;
			}
			break;
		}
		return 1;
	}

	public void InitGraphic()
	{
		TestDeviceCap();
		TestGraphicLevel();
		profile.bloomSetting.Apply();
		profile.fadeSetting.Apply();
	}

	private void TestDeviceCap()
	{
		RenderTexture renderTexture = new RenderTexture(1, 1, 0, RenderTextureFormat.Default);
		renderTexture.Create();
		_mainRTFormat = renderTexture.format;
		renderTexture.Release();
		UnityEngine.Object.Destroy(renderTexture);
		_supportMSAA = 0;
		renderTexture = new RenderTexture(1, 1, 0, _mainRTFormat);
		renderTexture.antiAliasing = 2;
		renderTexture.Create();
		int renderTextureSupportedMSAASampleCount = UnityEngine.Device.SystemInfo.GetRenderTextureSupportedMSAASampleCount(renderTexture.descriptor);
		_supportMSAA += renderTextureSupportedMSAASampleCount;
		renderTexture.Release();
		UnityEngine.Object.Destroy(renderTexture);
		renderTexture = new RenderTexture(1, 1, 0, _mainRTFormat);
		renderTexture.antiAliasing = 4;
		renderTexture.Create();
		renderTextureSupportedMSAASampleCount = UnityEngine.Device.SystemInfo.GetRenderTextureSupportedMSAASampleCount(renderTexture.descriptor);
		_supportMSAA += renderTextureSupportedMSAASampleCount;
		renderTexture.Release();
		UnityEngine.Object.Destroy(renderTexture);
		RenderTextureFormat format = RenderTextureFormat.RGB111110Float;
		_supportHDRFormat = UnityEngine.Device.SystemInfo.SupportsRenderTextureFormat(format);
		if (_supportHDRFormat)
		{
			renderTexture = new RenderTexture(1, 1, 0, format);
			renderTexture.antiAliasing = 2;
			renderTexture.Create();
			renderTextureSupportedMSAASampleCount = UnityEngine.Device.SystemInfo.GetRenderTextureSupportedMSAASampleCount(renderTexture.descriptor);
			_supportMSAA += renderTextureSupportedMSAASampleCount << 4;
			renderTexture.Release();
			UnityEngine.Object.Destroy(renderTexture);
			renderTexture = new RenderTexture(1, 1, 0, format);
			renderTexture.antiAliasing = 4;
			renderTexture.Create();
			renderTextureSupportedMSAASampleCount = UnityEngine.Device.SystemInfo.GetRenderTextureSupportedMSAASampleCount(renderTexture.descriptor);
			_supportMSAA += renderTextureSupportedMSAASampleCount << 4;
			renderTexture.Release();
			UnityEngine.Object.Destroy(renderTexture);
		}
	}

	private void TestGraphicLevel()
	{
		_recommendGraphicLevel = GraphicProfile.QualityLevel.Unknown;
		if (MonoSingleton<VGMain>.Valid())
		{
			_recommendGraphicLevel = profile.GetLevelByGPUName(MonoSingleton<VGMain>.Get().gpuName);
		}
	}
}
