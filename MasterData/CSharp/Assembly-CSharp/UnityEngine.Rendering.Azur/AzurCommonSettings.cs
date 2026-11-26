using System;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Utility;
using UnityEngine.Rendering.Azur.Internal;
using UnityEngine.Rendering.Azur.Quality;

namespace UnityEngine.Rendering.Azur;

public class AzurCommonSettings : AzurQualityBase
{
	public enum LevelType
	{
		Low,
		Medium,
		High
	}

	public QualityItemInt UnityQualityLevel = new QualityItemInt();

	public QualityItemEnum<WindowMode> WindowMode = new QualityItemEnum<WindowMode>();

	public QualityItemEnumString ResolutionPresetItem = new QualityItemEnumString(new string[11]
	{
		"1280x720", "1366x768", "1600x900", "1920x1080", "2560x1080", "2560x1440", "3440x1440", "3840x2160", "1280x800", "1920x1200",
		"自定义"
	});

	public QualityItemInt ResolutionHeight = new QualityItemInt();

	public QualityItemInt PadResolutionHeight = new QualityItemInt();

	public QualityItemEnum<AspectRatio> AspectRatioItem = new QualityItemEnum<AspectRatio>();

	public QualityItemBool VSync = new QualityItemBool();

	public QualityItemBool EnableLowDepth = new QualityItemBool();

	public QualityItemBool EnableHDR = new QualityItemBool();

	public QualityItemEnum<SkinWeights> SkinWeights = new QualityItemEnum<SkinWeights>();

	public QualityItemBool GPUSkinning = new QualityItemBool();

	public QualityItemFloat RenderScale = new QualityItemFloat();

	public QualityItemEnumString FrameRatePresetItem = new QualityItemEnumString(new string[10] { "不限制", "30 FPS", "45 FPS", "60 FPS", "72 FPS", "90 FPS", "120 FPS", "144 FPS", "240 FPS", "自定义" });

	public QualityItemInt FrameRate = new QualityItemInt();

	public QualityItemEnum<AzurAntiAliasingMethod> AntiAliasing = new QualityItemEnum<AzurAntiAliasingMethod>();

	public QualityItemBool UseMobileTAA = new QualityItemBool();

	public QualityItemBool EnablePreDepthTest = new QualityItemBool();

	public QualityItemEnum<UpScaleType> SuperSampling = new QualityItemEnum<UpScaleType>();

	public QualityItemBool EnableDlssFg = new QualityItemBool();

	private static readonly (int width, int height, AspectRatio ratio)[] _resolutionPresetData = new (int, int, AspectRatio)[10]
	{
		(1280, 720, AspectRatio.Ratio16_9),
		(1366, 768, AspectRatio.Ratio16_9),
		(1600, 900, AspectRatio.Ratio16_9),
		(1920, 1080, AspectRatio.Ratio16_9),
		(2560, 1080, AspectRatio.Ratio21_9),
		(2560, 1440, AspectRatio.Ratio16_9),
		(3440, 1440, AspectRatio.Ratio21_9),
		(3840, 2160, AspectRatio.Ratio16_9),
		(1280, 800, AspectRatio.Ratio16_10),
		(1920, 1200, AspectRatio.Ratio16_10)
	};

	private static readonly int[] _frameRatePresetValues = new int[9] { -1, 30, 45, 60, 72, 90, 120, 144, 240 };

	private static readonly string[] _superResolutionRatios = new string[6] { "默认", "超级质量", "质量", "平衡", "性能", "自定义" };

	public QualityItemEnumString SuperResolutionRatio = new QualityItemEnumString(_superResolutionRatios);

	private static readonly float[] _aspectRatios = new float[4] { 1.7777778f, 2.3333333f, 1.3333334f, 1.6f };

	public bool supportXess { get; private set; }

	public bool supportOhsu { get; private set; }

	public float CustomAspectRatio { get; set; } = 1.7777778f;

	public override void ConfigureDefaults(QualityAgent agent)
	{
		RefreshData();
	}

	private void RefreshData()
	{
		UnityQualityLevel.Value = QualitySettings.GetQualityLevel();
		EnableHDR.Value = UniversalRenderPipeline.supportsHDR;
		EnableLowDepth.Value = UniversalRenderPipeline.enableLowDepth;
		RenderScale.Value = UniversalRenderPipeline.renderScale;
		VSync.Value = QualitySettings.vSyncCount > 0;
		SkinWeights.Value = QualitySettings.skinWeights;
		AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
		if (currentRendererData != null)
		{
			AntiAliasing.Value = currentRendererData.antiAliasingSettings.antiAliasingMethod;
			AzurTaaSettings azurTaaSettings = currentRendererData.azurTaaSettings;
			UseMobileTAA.Value = azurTaaSettings.useMobileTaa;
			EnablePreDepthTest.Value = azurTaaSettings.mobileTaaSettings.enablePreDepthTest;
		}
		int realTargetFrameRate = GetRealTargetFrameRate();
		int num = Array.IndexOf(_frameRatePresetValues, realTargetFrameRate);
		FrameRatePresetItem.Index = ((num >= 0) ? num : _frameRatePresetValues.Length);
		FrameRate.Value = ((realTargetFrameRate > 0) ? realTargetFrameRate : 0);
		int width = Screen.width;
		int height = Screen.height;
		ResolutionPresetItem.Index = FindResolutionPresetIndex(width, height);
		ResolutionHeight.Value = height;
		float num2 = (float)width / (float)height;
		QualityItemEnum<AspectRatio> aspectRatioItem = AspectRatioItem;
		AspectRatio value;
		if (num2 >= 1.7f)
		{
			value = ((num2 >= 2.3f) ? AspectRatio.Ratio21_9 : AspectRatio.Ratio16_9);
		}
		else
		{
			value = ((!(num2 >= 1.5f)) ? AspectRatio.Ratio4_3 : AspectRatio.Ratio16_10);
		}
		aspectRatioItem.Value = value;
	}

	public override void RegisterItem(QualityAgent agent)
	{
		agent.RegisterEnumString(QualitySettings.names, UnityQualityLevel.Value, "UnityQualityLevel", (QualityItemEnumString x) =>
		{
			UnityQualityLevel.Value = x.Index;
			QualitySettings.SetQualityLevel(x.Index, applyExpensiveChanges: true);
		}, () => QualitySettings.GetQualityLevel());
		agent.RegisterEnum(WindowMode, "WindowMode", (QualityItemEnum<WindowMode> x) =>
		{
			ApplyResolution();
		});
		agent.RegisterEnumString(ResolutionPresetItem, "ResolutionPreset", (QualityItemEnumString x) =>
		{
			if (x.Index < _resolutionPresetData.Length)
			{
				(int, int, AspectRatio) tuple = _resolutionPresetData[x.Index];
				ResolutionHeight.Value = tuple.Item2;
				AspectRatioItem.Value = tuple.Item3;
				ApplyResolution();
			}
		}, () =>
		{
			int width = Screen.width;
			int height = Screen.height;
			return FindResolutionPresetIndex(width, height);
		}, "", displayOnly: true);
		agent.RegisterEnum(AspectRatioItem, "AspectRatio", (QualityItemEnum<AspectRatio> x) =>
		{
			float num = ((AspectRatioItem.Value == AspectRatio.Custom) ? CustomAspectRatio : _aspectRatios[(int)AspectRatioItem.Value]);
			ResolutionPresetItem.Index = FindResolutionPresetIndex((int)((float)ResolutionHeight.Value * num), ResolutionHeight.Value);
			ApplyResolution();
		});
		agent.RegisterInt(ResolutionHeight, 360, 4320, "ResolutionHeight", (QualityItemInt x) =>
		{
			float num = ((AspectRatioItem.Value == AspectRatio.Custom) ? CustomAspectRatio : _aspectRatios[(int)AspectRatioItem.Value]);
			ResolutionPresetItem.Index = FindResolutionPresetIndex((int)((float)(int)x * num), x);
			ApplyResolution();
		}, () => Screen.height);
		agent.RegisterInt(PadResolutionHeight, 360, 4320, "PadResolutionHeight");
		agent.RegisterEnum(AntiAliasing, "Antialiasing", (QualityItemEnum<AzurAntiAliasingMethod> x) =>
		{
			AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
			if (currentRendererData != null)
			{
				AzurTaaSettings azurTaaSettings = currentRendererData.azurTaaSettings;
				AzurAntiAliasingMethod value = x.Value;
				if (value == AzurAntiAliasingMethod.TAA || value == AzurAntiAliasingMethod.TAASMAA)
				{
					azurTaaSettings.useMobileTaa = currentRendererData.ismobilepipeline;
					azurTaaSettings.usePC_TAA = !currentRendererData.ismobilepipeline;
					azurTaaSettings.mobileTaaSettings.enablePreDepthTest = EnablePreDepthTest;
				}
				else
				{
					azurTaaSettings.useMobileTaa = false;
					azurTaaSettings.usePC_TAA = false;
				}
				value = x.Value;
				azurTaaSettings.useSMAA = value == AzurAntiAliasingMethod.SMAA || value == AzurAntiAliasingMethod.TAASMAA;
				currentRendererData.antiAliasingSettings.antiAliasingMethod = x;
			}
		}, () =>
		{
			AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
			return (currentRendererData != null) ? currentRendererData.antiAliasingSettings.antiAliasingMethod : AzurAntiAliasingMethod.None;
		});
		agent.RegisterToggle(UseMobileTAA, "UseMobileTAA", (QualityItemBool x) =>
		{
			AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
			if (currentRendererData != null)
			{
				currentRendererData.azurTaaSettings.useMobileTaa = x;
			}
		}, () =>
		{
			AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
			return currentRendererData != null && currentRendererData.azurTaaSettings.useMobileTaa;
		});
		agent.RegisterToggle(EnablePreDepthTest, "EnablePreDepthTest", (QualityItemBool x) =>
		{
			AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
			if (currentRendererData != null)
			{
				currentRendererData.azurTaaSettings.mobileTaaSettings.enablePreDepthTest = x;
			}
		}, () =>
		{
			AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
			return currentRendererData != null && currentRendererData.azurTaaSettings.mobileTaaSettings.enablePreDepthTest;
		});
		agent.RegisterToggle(VSync, "VSync", (QualityItemBool x) =>
		{
			QualitySettings.vSyncCount = (x ? 1 : 0);
		}, () => QualitySettings.vSyncCount != 0);
		agent.RegisterToggle(EnableLowDepth, "EnableLowDepth", (QualityItemBool x) =>
		{
			UniversalRenderPipeline.enableLowDepth = x;
		}, () => UniversalRenderPipeline.enableLowDepth);
		agent.RegisterToggle(EnableHDR, "EnableHDR", (QualityItemBool x) =>
		{
			UniversalRenderPipeline.supportsHDR = x;
		}, () => UniversalRenderPipeline.supportsHDR);
		agent.RegisterEnumString(SuperResolutionRatio, "SuperResolution Mode", (QualityItemEnumString x) =>
		{
			if (!AppConfigManager.IsCloudGame)
			{
				QualityItemFloat renderScale = RenderScale;
				renderScale.Value = x.Index switch
				{
					0 => 1f, 
					1 => 0.77f, 
					2 => 0.6667f, 
					3 => 0.59f, 
					4 => 0.5f, 
					_ => RenderScale, 
				};
				UniversalRenderPipeline.renderScale = RenderScale.Value;
			}
		}, () =>
		{
			float renderScale = UniversalRenderPipeline.renderScale;
			if (Mathf.Approximately(renderScale, 1f))
			{
				return 0;
			}
			if (Mathf.Approximately(renderScale, 0.77f))
			{
				return 1;
			}
			if (Mathf.Approximately(renderScale, 0.6667f))
			{
				return 2;
			}
			if (Mathf.Approximately(renderScale, 0.59f))
			{
				return 3;
			}
			return Mathf.Approximately(renderScale, 0.5f) ? 4 : 5;
		});
		agent.RegisterFloat(RenderScale, 0.25f, 2f, "RenderScale", (QualityItemFloat x) =>
		{
			SuperResolutionRatio.Index = 5;
			UniversalRenderPipeline.renderScale = x;
		}, () => UniversalRenderPipeline.renderScale);
		supportXess = SettingUtility.IsSupportXeSS();
		supportOhsu = SettingUtility.IsSupportOHSU();
		agent.RegisterEnum(SuperSampling, "SuperSampling", (QualityItemEnum<UpScaleType> x) =>
		{
			AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
			if ((UpScaleType)x == UpScaleType.DLSS && Singleton<LaunchArgManager>.Instance.GetValue(ELaunchArg.DisableDLSS, 0) == 1)
			{
				currentRendererData.upscaleSettings.upScaleType = UpScaleType.None;
			}
			else if (currentRendererData != null)
			{
				UpScalePass.UpscaleSettings upscaleSettings = currentRendererData.upscaleSettings;
				if (!supportXess && (UpScaleType)x == UpScaleType.XeSS)
				{
					MJLog.LogError("XESS不支持当前设备");
				}
				else if (!supportOhsu && (UpScaleType)x == UpScaleType.OHSU)
				{
					MJLog.LogError("OpenHarmony SpatialUpscale不支持当前设备");
				}
				else
				{
					upscaleSettings.upScaleType = x;
				}
			}
		}, () =>
		{
			AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
			return (currentRendererData != null) ? currentRendererData.upscaleSettings.upScaleType : UpScaleType.None;
		});
		agent.RegisterToggle(EnableDlssFg, "EnableDlssFg", (QualityItemBool x) =>
		{
			AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
			if (currentRendererData != null)
			{
				currentRendererData.upscaleSettings.dlssEnableFg = x;
			}
		}, () =>
		{
			AzurRendererData currentRendererData = AzurPipelineQualityIDs.CurrentRendererData;
			return currentRendererData != null && currentRendererData.upscaleSettings.dlssEnableFg;
		});
		agent.RegisterEnumString(FrameRatePresetItem, "TargetFrameRate Preset", (QualityItemEnumString x) =>
		{
			if (x.Index < _frameRatePresetValues.Length)
			{
				int num = _frameRatePresetValues[x.Index];
				FrameRate.Value = ((num > 0) ? num : 0);
				SingletonMono<FrameRateManager>.Instance?.SetTargetFrameRate(num);
			}
		}, () =>
		{
			int realTargetFrameRate = GetRealTargetFrameRate();
			int num = Array.IndexOf(_frameRatePresetValues, realTargetFrameRate);
			return (num < 0) ? _frameRatePresetValues.Length : num;
		}, "", displayOnly: true);
		agent.RegisterInt(FrameRate, 0, 360, "TargetFrameRate", (QualityItemInt x) =>
		{
			int num = Array.IndexOf(_frameRatePresetValues, x);
			FrameRatePresetItem.Index = ((num >= 0) ? num : _frameRatePresetValues.Length);
			SingletonMono<FrameRateManager>.Instance?.SetTargetFrameRate(x);
		}, () => GetRealTargetFrameRate());
		agent.RegisterEnum(SkinWeights, "SkinWeights", (QualityItemEnum<SkinWeights> x) =>
		{
			QualitySettings.skinWeights = x;
		}, () => QualitySettings.skinWeights);
	}

	public void SetAnisotropicFiltering(int value)
	{
		QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
		Texture.anisotropicFiltering = AnisotropicFiltering.Enable;
		Texture.SetGlobalAnisotropicFilteringLimits(1, value);
	}

	public static int GetRealTargetFrameRate()
	{
		if (SingletonMono<FrameRateManager>.Instance == null)
		{
			if (Application.targetFrameRate <= 0)
			{
				return 0;
			}
			return Application.targetFrameRate;
		}
		return SingletonMono<FrameRateManager>.Instance.TargetFrameRate;
	}

	public void ApplyResolution()
	{
		int value = ResolutionHeight.Value;
		float num = ((AspectRatioItem.Value == AspectRatio.Custom) ? CustomAspectRatio : _aspectRatios[(int)AspectRatioItem.Value]);
		int width = Mathf.RoundToInt((float)value * num);
		ApplyResolutionInternal(width, value);
	}

	public void ApplyResolution(int width, int height)
	{
		if (width > 0 && height > 0)
		{
			ResolutionHeight.Value = height;
			int num = FindResolutionPresetIndex(width, height);
			ResolutionPresetItem.Index = num;
			if (num < _resolutionPresetData.Length)
			{
				AspectRatioItem.Value = _resolutionPresetData[num].ratio;
			}
			else
			{
				AspectRatioItem.Value = AspectRatio.Custom;
				CustomAspectRatio = (float)width / (float)height;
			}
			ApplyResolutionInternal(width, height);
		}
	}

	public void ApplyResolution(int height, float aspectRatio)
	{
		if (height <= 0 || aspectRatio <= 0f)
		{
			return;
		}
		int width = Mathf.RoundToInt((float)height * aspectRatio);
		ResolutionHeight.Value = height;
		int num = FindResolutionPresetIndex(width, height);
		ResolutionPresetItem.Index = num;
		if (num < _resolutionPresetData.Length)
		{
			AspectRatioItem.Value = _resolutionPresetData[num].ratio;
		}
		else
		{
			AspectRatioItem.Value = ResolveAspectRatio(aspectRatio);
			if (AspectRatioItem.Value == AspectRatio.Custom)
			{
				CustomAspectRatio = aspectRatio;
			}
		}
		ApplyResolutionInternal(width, height);
	}

	private void ApplyResolutionInternal(int width, int height)
	{
		ResolutionUtility.SetResolution(width, height, (int)WindowMode.Value);
	}

	private static AspectRatio ResolveAspectRatio(float aspectRatio)
	{
		for (int i = 0; i < _aspectRatios.Length; i++)
		{
			if (Mathf.Abs(_aspectRatios[i] - aspectRatio) <= 0.01f)
			{
				return (AspectRatio)i;
			}
		}
		return AspectRatio.Custom;
	}

	private static int FindResolutionPresetIndex(int width, int height)
	{
		for (int i = 0; i < _resolutionPresetData.Length; i++)
		{
			if (_resolutionPresetData[i].width == width && _resolutionPresetData[i].height == height)
			{
				return i;
			}
		}
		return _resolutionPresetData.Length;
	}
}
