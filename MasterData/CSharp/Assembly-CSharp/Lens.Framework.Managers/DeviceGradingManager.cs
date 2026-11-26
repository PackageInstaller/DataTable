using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Internal;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Framework.Managers;

public class DeviceGradingManager : Singleton<DeviceGradingManager>
{
	public enum EDeviceGrade
	{
		Low = 1,
		Medium,
		High,
		Ultra
	}

	public static int GraphicsQualityLevel;

	private const EDeviceGrade DefaultGrade = EDeviceGrade.Low;

	private const int CloudGameGradeLevel = 5;

	public const string g_QualityRenderConfigPath = "Scene/Common/ast_scene_render_quality.asset";

	private EDeviceGrade m_deviceGrade;

	private int m_deviceGradeLevel;

	private static DeviceQualityConfig _deviceQualityConfig;

	internal QualitySceneRenderHelper m_sceneRenderHelper;

	public static EDeviceGrade deviceGrade
	{
		get
		{
			return Singleton<DeviceGradingManager>.p_instance?.m_deviceGrade ?? EDeviceGrade.Low;
		}
		private set
		{
			if (Singleton<DeviceGradingManager>.p_instance != null)
			{
				Singleton<DeviceGradingManager>.p_instance.m_deviceGrade = value;
			}
		}
	}

	public static int deviceGradeLevel
	{
		get
		{
			return Singleton<DeviceGradingManager>.p_instance?.m_deviceGradeLevel ?? 0;
		}
		private set
		{
			if (Singleton<DeviceGradingManager>.p_instance != null)
			{
				Singleton<DeviceGradingManager>.p_instance.m_deviceGradeLevel = value;
			}
		}
	}

	public static float deviceScore { get; private set; }

	public static EQualityType PipelineQuality => deviceGrade switch
	{
		EDeviceGrade.Ultra => EQualityType.Perfect, 
		EDeviceGrade.High => EQualityType.High, 
		EDeviceGrade.Medium => EQualityType.Medium, 
		_ => EQualityType.Low, 
	};

	public static string ConfigPath => GetDeviceGradingConfigPath();

	public static string QualityConfigPath => GetDeviceQualityConfigPath();

	private static string GetDeviceGradingConfigPath()
	{
		if (AppConfigManager.IsPcPlatform)
		{
			return "Scene/Standalone/Quality/ast_device_grading.asset";
		}
		if (AppConfigManager.IsMobilePlatform)
		{
			return "Scene/Mobile/Quality/ast_device_grading.asset";
		}
		if (AppConfigManager.Platform == EAppPlatform.PS5)
		{
			return "Scene/Standalone/Quality/ast_device_grading.asset";
		}
		return "Scene/Mobile/Quality/ast_device_grading.asset";
	}

	private static string GetDeviceQualityConfigPath()
	{
		if (RuntimeConfigurationManager.IsCloudGame)
		{
			return "Scene/Standalone/Quality/ast_device_quality_cloud.asset";
		}
		if (AppConfigManager.IsPcPlatform)
		{
			return "Scene/Standalone/Quality/ast_device_quality.asset";
		}
		if (AppConfigManager.Platform == EAppPlatform.Harmony)
		{
			return "Scene/Mobile/Quality/ast_device_quality_harmony.asset";
		}
		if (AppConfigManager.IsMobilePlatform)
		{
			return "Scene/Mobile/Quality/ast_device_quality.asset";
		}
		if (AppConfigManager.Platform == EAppPlatform.PS5)
		{
			return "Scene/Standalone/Quality/ast_device_quality.asset";
		}
		return "Scene/Mobile/Quality/ast_device_quality.asset";
	}

	public override void Initialize(Options options = null)
	{
		AzurQualityIDs.InitQualityData();
		deviceGrade = EDeviceGrade.Low;
		DeviceGradeHelper.GradeInfo gradeInfo;
		if (RuntimeConfigurationManager.IsCloudGame)
		{
			gradeInfo = new DeviceGradeHelper.GradeInfo
			{
				Grade = DeviceGradeHelper.GradeLevelToCoarse(5),
				GradeLevel = 5,
				Score = 0f
			};
		}
		else
		{
			AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<DeviceGradingConfig>(ConfigPath, EAssetOperationModule.None);
			DeviceGradingConfig asset = assetOperation.GetAsset<DeviceGradingConfig>();
			if (asset == null)
			{
				MJLog.LogError("DeviceGrading: should specify config!", ELogModule.GameSetting);
				assetOperation.Dispose();
				return;
			}
			asset.Init();
			gradeInfo = DeviceGradeHelper.GetGrade(asset);
			assetOperation.Dispose();
		}
		deviceGrade = gradeInfo.Grade;
		deviceGradeLevel = gradeInfo.GradeLevel;
		deviceScore = gradeInfo.Score;
		AssetOperation assetOperation2 = AssetManager.Instance.LoadAssetSync<DeviceQualityConfig>(QualityConfigPath, EAssetOperationModule.None);
		_deviceQualityConfig = assetOperation2.GetAsset<DeviceQualityConfig>();
		if ((object)_deviceQualityConfig.qualityOverride != null)
		{
			AzurQuality.ApplyOverride(_deviceQualityConfig.qualityOverride);
		}
		m_sceneRenderHelper = new QualitySceneRenderHelper();
		m_sceneRenderHelper.Init("Scene/Common/ast_scene_render_quality.asset", deviceGrade);
		assetOperation2.Dispose();
		AzurQualityIDs.CharacterLod.Data.SetLodOffsetByGrade(deviceGrade);
		if (AppConfigManager.Platform == EAppPlatform.Harmony)
		{
			AzurQualityIDs.Azur?.Data.SuperSampling.SetEnumValue(UpScaleType.OHSU);
		}
	}

	private static void WriteMemorySetupConfig()
	{
		string text = Path.Combine(Application.persistentDataPath, "memorysetup.cfg");
		if (SystemInfo.systemMemorySize <= 11264)
		{
			if (File.Exists(text))
			{
				try
				{
					File.Delete(text);
					return;
				}
				catch (Exception arg)
				{
					MJLog.LogError("[MemorySetupConfigTest] 低内存设备删除配置失败 path={0}, memoryMb={1}, error={2}", text, SystemInfo.systemMemorySize, arg, ELogModule.Login);
					return;
				}
			}
			return;
		}
		try
		{
			if (!File.Exists(text) || !string.Equals(File.ReadAllText(text), "-memorysetup-main-allocator jemalloc -memorysetup-jemalloc-config background_thread:true,dirty_decay_ms:5000,muzzy_decay_ms:5000", StringComparison.Ordinal))
			{
				Directory.CreateDirectory(Application.persistentDataPath);
				File.WriteAllText(text, "-memorysetup-main-allocator jemalloc -memorysetup-jemalloc-config background_thread:true,dirty_decay_ms:5000,muzzy_decay_ms:5000");
			}
		}
		catch (Exception arg2)
		{
			MJLog.LogError("[MemorySetupConfigTest] 写入配置失败 path={0}, memoryMb={1}, error={2}", text, SystemInfo.systemMemorySize, arg2, ELogModule.Login);
		}
	}

	public static void SetQualityLevel(int grade)
	{
		GraphicsQualityLevel = grade;
		DeviceQualityValueHandler.SetAgentLevel(AzurQualityIDs.Azur, grade);
		if (AppConfigManager.IsMobilePlatform)
		{
			int systemMemorySize = SystemInfo.systemMemorySize;
			int num;
			if (systemMemorySize > 6144)
			{
				num = ((systemMemorySize <= 8192) ? 960 : 1080);
			}
			else
			{
				num = ((systemMemorySize <= 4096) ? 640 : 720);
			}
			int num2 = num;
			bool flag = DevicePerformanceSettings.IsPadDevice();
			int num3 = num2;
			QualityAgent<AzurCommonSettings> azur = AzurQualityIDs.Azur;
			if (azur != null)
			{
				num3 = azur.GetIntValue("ResolutionHeight");
				if (flag && azur.QualityPresets.TryGetValue(azur.Quality, out var value) && value.TryGetValue("PadResolutionHeight", out var value2) && value2 is QualityItemInt { Value: >=360 } qualityItemInt)
				{
					num3 = qualityItemInt.Value;
				}
			}
			int height = (flag ? num3 : Mathf.Min(num2, num3));
			AzurCommonSettings azurCommonSettings = AzurQualityIDs.Azur?.Data;
			if (azurCommonSettings != null)
			{
				float aspectRatio = (float)Screen.width / (float)Mathf.Max(Screen.height, 1);
				azurCommonSettings.ApplyResolution(height, aspectRatio);
			}
		}
		DeviceQualityValueHandler.SetAgentLevel(AzurQualityIDs.Water, grade);
		DeviceQualityValueHandler.SetAgentLevel(AzurQualityIDs.MotionRT, grade);
		DeviceQualityValueHandler.SetAgentLevel(AzurPipelineQualityIDs.PostProcess, grade);
	}

	public static bool IsRetileParamsAvailable(string sceneName)
	{
		return Singleton<DeviceGradingManager>.p_instance.m_sceneRenderHelper.IsRetileParamsAvailable(sceneName);
	}

	public static bool ApplyQualityRetileParams(string sceneName)
	{
		return Singleton<DeviceGradingManager>.p_instance.m_sceneRenderHelper.ApplyQualityRetileParams(sceneName);
	}

	public static void ApplyQualityRenderParams(string sceneName)
	{
		Singleton<DeviceGradingManager>.p_instance.m_sceneRenderHelper.ApplyQualityRenderParams(sceneName);
	}

	public static void RefreshQualityRender(string sceneName)
	{
		Singleton<DeviceGradingManager>.p_instance.m_sceneRenderHelper.RefreshQualityRender(sceneName);
	}

	public static string GetQualityValue(string key)
	{
		return DeviceQualityValueHandler.Get(key);
	}

	public static void SetQualityValue(string key, string value)
	{
		DeviceQualityValueHandler.Dispatch(key, value);
	}

	public static void SetLoadReference(Dictionary<string, string> settings)
	{
		DeviceLoadCalculator.SetReference(settings);
	}

	public static void SetLoadReference(string key, int level)
	{
		DeviceLoadCalculator.SetReferenceLevel(key, level);
	}

	public static float GetLoadRatio()
	{
		return DeviceLoadCalculator.CalculateLoadRatio();
	}

	public static float GetLoadRatio(Dictionary<string, string> settings)
	{
		return DeviceLoadCalculator.CalculateLoadRatio(settings);
	}

	public static float GetLoadLimit()
	{
		return 0.7f;
	}

	public static void UpdateSceneSpecificQuality()
	{
	}

	public static void ForceSetDeviceGradeLevel(int level)
	{
		if (Singleton<DeviceGradingManager>.p_instance != null)
		{
			Singleton<DeviceGradingManager>.p_instance.m_deviceGradeLevel = level;
			Singleton<DeviceGradingManager>.p_instance.m_deviceGrade = DeviceGradeHelper.GradeLevelToCoarse(level);
		}
	}

	public static void ForceSetDeviceGrade(EDeviceGrade grade)
	{
		if (Singleton<DeviceGradingManager>.p_instance != null)
		{
			Singleton<DeviceGradingManager>.p_instance.m_deviceGrade = grade;
			DeviceGradingManager deviceGradingManager = Singleton<DeviceGradingManager>.p_instance;
			deviceGradingManager.m_deviceGradeLevel = grade switch
			{
				EDeviceGrade.Ultra => 9, 
				EDeviceGrade.High => 7, 
				EDeviceGrade.Medium => 5, 
				_ => 1, 
			};
		}
	}

	public static void LogCurQualityInfo()
	{
		List<QualityAgent> allAgents = AzurQuality.GetAllAgents();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("名称,属性值");
		foreach (QualityAgent item in allAgents)
		{
			item.Refresh();
			foreach (KeyValuePair<string, QualityItem> qualityItem in item.QualityItems)
			{
				switch (qualityItem.Value.ItemType)
				{
				case QualityItemType.Toggle:
				{
					QualityItemBool qualityItemBool = qualityItem.Value as QualityItemBool;
					stringBuilder.AppendLine($"{qualityItem.Key},{qualityItemBool.Value}");
					break;
				}
				case QualityItemType.IntSlider:
				{
					QualityItemInt qualityItemInt = qualityItem.Value as QualityItemInt;
					stringBuilder.AppendLine($"{qualityItem.Key},{qualityItemInt.Value}");
					break;
				}
				case QualityItemType.EnumString:
				{
					IQualityItemEnum qualityItemEnum = qualityItem.Value as IQualityItemEnum;
					stringBuilder.AppendLine(qualityItem.Key + "," + qualityItemEnum.GetEnumStrings()[qualityItemEnum.GetIndex()]);
					break;
				}
				case QualityItemType.FloatSlider:
				{
					QualityItemFloat qualityItemFloat = qualityItem.Value as QualityItemFloat;
					stringBuilder.AppendLine($"{qualityItem.Key},{qualityItemFloat.Value}");
					break;
				}
				}
			}
		}
		stringBuilder.AppendLine($"RetileHlodDstLevel,{Singleton<DeviceGradingManager>.p_instance?.m_sceneRenderHelper?.DstQualityRenderLevel}");
		stringBuilder.AppendLine($"RetileHlodActiveLevel,{Singleton<DeviceGradingManager>.p_instance?.m_sceneRenderHelper?.ActiveQualityRenderLevel}");
		File.WriteAllText(Path.Combine(Application.persistentDataPath, "DeviceQualityInfo_" + InfoManager.AppVersion + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".csv"), stringBuilder.ToString());
	}
}
