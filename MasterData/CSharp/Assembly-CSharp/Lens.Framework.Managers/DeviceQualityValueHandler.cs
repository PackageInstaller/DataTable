using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Framework.Managers;

internal static class DeviceQualityValueHandler
{
	private const float CloudDefaultTextureStreamingMemoryBudget = 1500f;

	private static Dictionary<string, Action<string>> s_handlers;

	private static Dictionary<string, Func<string>> s_getters;

	private static readonly int[][] s_mobileFrameRateOptions = new int[10][]
	{
		new int[2] { 25, 30 },
		new int[2] { 25, 30 },
		new int[2] { 25, 30 },
		new int[2] { 25, 30 },
		new int[2] { 25, 30 },
		new int[3] { 25, 30, 45 },
		new int[3] { 25, 30, 45 },
		new int[3] { 30, 45, 60 },
		new int[3] { 30, 45, 60 },
		new int[3] { 30, 45, 60 }
	};

	private static readonly int[] s_pcFrameRateOptions = new int[5] { 30, 60, 90, 120, -1 };

	public static string Get(string key)
	{
		if (AzurQualityIDs.Azur == null)
		{
			MJLog.LogError("Quality agent is not initialized.");
			return null;
		}
		EnsureGetters();
		if (!s_getters.TryGetValue(key, out var value))
		{
			return null;
		}
		return value();
	}

	public static void Dispatch(string key, string value)
	{
		EnsureHandlers();
		if (s_handlers.TryGetValue(key, out var value2))
		{
			value2(value);
		}
		DeviceLoadCalculator.UpdateLevel(key, value);
	}

	private static void EnsureGetters()
	{
		if (s_getters == null)
		{
			s_getters = new Dictionary<string, Func<string>>
			{
				["RenderScale"] = () => AzurQualityIDs.Azur.Data.RenderScale.ToString(),
				["VSync"] = () => AzurQualityIDs.Azur.Data.VSync.ToString(),
				["SuperSampling"] = () => AzurQualityIDs.Azur.Data.SuperSampling.ToString(),
				["UnityQualityLevel"] = () => AzurQualityIDs.Azur.Data.UnityQualityLevel.ToString(),
				["TargetFrameRate"] = () =>
				{
					QualityItemInt frameRate = AzurQualityIDs.Azur.Data.FrameRate;
					return ((int)frameRate > 0) ? frameRate.ToString() : "-1";
				},
				["TextureQuality"] = () => ((int)AzurQualityIDs.Texture.Quality).ToString(),
				["RetileHLOD"] = () => AzurQualityIDs.HLOD.Data.RetileHlodLevel.Value.ToString()
			};
		}
	}

	private static void EnsureHandlers()
	{
		if (s_handlers == null)
		{
			s_handlers = new Dictionary<string, Action<string>>
			{
				["RenderScale"] = HandleRenderScale,
				["VSync"] = (string v) =>
				{
					SetAgentValue(AzurQualityIDs.Azur, "VSync", v);
				},
				["Antialiasing"] = (string v) =>
				{
					SetAgentValue(AzurQualityIDs.Azur, "Antialiasing", v);
				},
				["SuperSampling"] = (string v) =>
				{
					SetAgentValue(AzurQualityIDs.Azur, "SuperSampling", v);
				},
				["SuperResolution Mode"] = HandleSuperResolutionMode,
				["UnityQualityLevel"] = (string v) =>
				{
					SetAgentValue(AzurQualityIDs.Azur, "UnityQualityLevel", v);
				},
				["TargetFrameRate"] = HandleTargetFrameRate,
				["TextureQuality"] = HandleTextureQuality,
				["CharacterShadow"] = HandleCharacterShadow,
				["AO"] = (string v) =>
				{
					SetAgentLevel(AzurPipelineQualityIDs.Gtao, v);
				},
				["AOI"] = (string v) =>
				{
					HandleAOI(v);
				},
				["Reflection"] = (string v) =>
				{
					SetAgentLevel(AzurPipelineQualityIDs.SSR, v);
				},
				["GI"] = (string v) =>
				{
					SetAgentLevel(AzurPipelineQualityIDs.GI, v);
				},
				["Bloom"] = HandleBloom,
				["DepthOfField"] = (string v) =>
				{
					SetAgentValue(AzurPipelineQualityIDs.PostProcess, "DOF/Enabled", v);
				},
				["LightShaft"] = (string v) =>
				{
					SetAgentValue(AzurPipelineQualityIDs.PostProcess, "LightShaft/Enabled", v);
				},
				["LensFlare"] = (string v) =>
				{
					SetAgentValue(AzurPipelineQualityIDs.PostProcess, "Lens Flare/Enabled", v);
				},
				["Para"] = (string v) =>
				{
					SetAgentValue(AzurPipelineQualityIDs.PostProcess, "Para/Enabled", v);
				},
				["UVDistort"] = (string v) =>
				{
					SetAgentValue(AzurPipelineQualityIDs.PostProcess, "UVDistort/Enabled", v);
				},
				["ModelQuality"] = HandleModelQuality,
				["GrassQuality"] = (string v) =>
				{
					SetAgentLevel(AzurPipelineQualityIDs.GpuPlant, v);
				},
				["ShadowQuality"] = HandleShadowQuality,
				["RetileHLOD"] = HandleRetileHlod,
				["Others"] = (string _) =>
				{
				}
			};
		}
	}

	private static void HandleRenderScale(string value)
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			return;
		}
		if (AppConfigManager.IsCloudGame)
		{
			QualityAgent<AzurCommonSettings> azur = AzurQualityIDs.Azur;
			if (azur != null && azur.QualityPresets.TryGetValue(azur.Quality, out var value2) && value2.TryGetValue("RenderScale", out var value3) && value3 is QualityItemFloat qualityItemFloat)
			{
				azur.Data.RenderScale.SetValue(qualityItemFloat.Value);
			}
		}
		else
		{
			float value4 = (float.TryParse(value, out var result) ? result : 1f);
			AzurQualityIDs.Azur?.Data.RenderScale.SetValue(value4);
		}
	}

	private static void HandleSuperResolutionMode(string value)
	{
		if (!AppConfigManager.IsMobilePlatform)
		{
			SetAgentValue(AzurQualityIDs.Azur, "SuperResolution Mode", value switch
			{
				"1" => "性能", 
				"2" => "平衡", 
				"3" => "质量", 
				_ => value, 
			});
		}
	}

	private static void HandleTargetFrameRate(string value)
	{
		if (!int.TryParse(value, out var result) || result < 1)
		{
			LogInvalidValue("TargetFrameRate", value);
			return;
		}
		int value2;
		if (AppConfigManager.IsMobilePlatform)
		{
			int deviceGradeLevel = DeviceGradingManager.deviceGradeLevel;
			if (deviceGradeLevel < 0 || deviceGradeLevel >= s_mobileFrameRateOptions.Length)
			{
				LogInvalidValue("TargetFrameRate", value);
				return;
			}
			int[] array = s_mobileFrameRateOptions[deviceGradeLevel];
			int num = Mathf.Clamp(result - 1, 0, array.Length - 1);
			value2 = array[num];
		}
		else
		{
			int num2 = Mathf.Clamp(result - 1, 0, s_pcFrameRateOptions.Length - 1);
			value2 = s_pcFrameRateOptions[num2];
		}
		AzurQualityIDs.Azur?.Data.FrameRate.SetValue(value2);
	}

	private static void HandleTextureQuality(string value)
	{
		if (!int.TryParse(value, out var result))
		{
			LogInvalidValue("TextureQuality", value);
			return;
		}
		bool isCloudGame = AppConfigManager.IsCloudGame;
		float value2 = (isCloudGame ? QualitySettings.streamingMipmapsMemoryBudget : 0f);
		SetAgentLevel(AzurQualityIDs.Texture, result);
		if (AppConfigManager.IsMobilePlatform)
		{
			UpdateMobileTextureSetting();
		}
		else if (!AppConfigManager.IsCloudGame)
		{
			UpdatePcTextureStreamingSetting();
		}
		if (isCloudGame)
		{
			SetAgentValue(AzurQualityIDs.Texture, "TextureStreaming/MemoryBudget", value2);
		}
	}

	internal static void ApplyCloudDefaultTextureStreamingBudget()
	{
		if (AppConfigManager.IsCloudGame)
		{
			SetAgentValue(AzurQualityIDs.Texture, "TextureStreaming/MemoryBudget", 1500f);
		}
	}

	private static void HandleAOI(string value)
	{
		if (!int.TryParse(value, out var result))
		{
			LogInvalidValue("AOI", value);
			return;
		}
		if (AppConfigManager.IsMobilePlatform)
		{
			int systemMemorySize = SystemInfo.systemMemorySize;
			int num;
			if (systemMemorySize > 6144)
			{
				num = ((systemMemorySize <= 8192) ? 2 : 3);
			}
			else
			{
				num = ((systemMemorySize <= 4096) ? 1 : 1);
			}
			int b = num;
			result = Mathf.Min(result, b);
		}
		SetAgentLevel(AzurQualityIDs.AOI, result);
	}

	private static void HandleCharacterShadow(string value)
	{
		if (!int.TryParse(value, out var result))
		{
			LogInvalidValue("CharacterShadow", value);
		}
		else
		{
			SetAgentLevel(AzurPipelineQualityIDs.CharacterShadowCaster, result);
		}
	}

	private static void HandleBloom(string value)
	{
		if (!int.TryParse(value, out var result))
		{
			LogInvalidValue("Bloom", value);
		}
		else if (result > 1)
		{
			SetAgentValue(AzurPipelineQualityIDs.PostProcess, "Bloom/Enabled", value: true);
			SetAgentLevelNoMap(AzurQualityIDs.WeatherBloom, result);
		}
		else
		{
			SetAgentValue(AzurPipelineQualityIDs.PostProcess, "Bloom/Enabled", value: false);
		}
	}

	private static void HandleModelQuality(string value)
	{
		if (!int.TryParse(value, out var result))
		{
			LogInvalidValue("ModelQuality", value);
			return;
		}
		SetAgentLevel(AzurQualityIDs.Lod, result);
		SetAgentLevel(AzurQualityIDs.CharacterLod, result);
	}

	private static void HandleShadowQuality(string value)
	{
		SetAgentLevel(AzurPipelineQualityIDs.ASM, value);
		SetAgentLevel(AzurPipelineQualityIDs.ShadowCasterSetting, value);
	}

	private static void HandleRetileHlod(string value)
	{
		SetAgentLevel(AzurQualityIDs.HLOD, value);
	}

	public static int MapLegacyLevel(int level)
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			return MapMobileLevel(level);
		}
		return MapPcLevel(level);
	}

	private static int MapMobileLevel(int level)
	{
		int deviceGradeLevel = DeviceGradingManager.deviceGradeLevel;
		return level switch
		{
			1 => MapMobileLow(deviceGradeLevel), 
			2 => MapMobileMedium(deviceGradeLevel), 
			3 => MapMobileHigh(deviceGradeLevel), 
			4 => 9, 
			_ => level, 
		};
	}

	private static int MapMobileLow(int dgl)
	{
		if (dgl <= 6)
		{
			if (dgl > 3)
			{
				if (dgl == 4)
				{
					return 3;
				}
				return 4;
			}
			return 0;
		}
		if (dgl > 8)
		{
			if (dgl == 9)
			{
				return 7;
			}
			return dgl;
		}
		return 5;
	}

	private static int MapMobileMedium(int dgl)
	{
		return dgl switch
		{
			0 => 1, 
			9 => 8, 
			_ => dgl, 
		};
	}

	private static int MapMobileHigh(int dgl)
	{
		if (dgl <= 3)
		{
			if (dgl == 0)
			{
				return 3;
			}
			return 4;
		}
		if (dgl <= 6)
		{
			if (dgl == 4)
			{
				return 5;
			}
			return 7;
		}
		return 9;
	}

	private static int MapPcLevel(int level)
	{
		int deviceGradeLevel = DeviceGradingManager.deviceGradeLevel;
		return level switch
		{
			1 => MapPcPerformance(deviceGradeLevel), 
			2 => MapPcBalanced(deviceGradeLevel), 
			3 => MapPcUltra(deviceGradeLevel), 
			4 => MapPcOriginal(deviceGradeLevel), 
			_ => level, 
		};
	}

	private static int MapPcPerformance(int dgl)
	{
		if (dgl == 0)
		{
			return 0;
		}
		return 1;
	}

	private static int MapPcBalanced(int dgl)
	{
		if (dgl == 0)
		{
			return 1;
		}
		return 5;
	}

	private static int MapPcUltra(int dgl)
	{
		if (dgl == 0)
		{
			return 5;
		}
		return 7;
	}

	private static int MapPcOriginal(int dgl)
	{
		if (dgl <= 5)
		{
			if (dgl == 0)
			{
				return 5;
			}
			return 7;
		}
		return 9;
	}

	internal static void SetAgentLevel(QualityAgent agent, int level, bool force = true)
	{
		int level2 = MapLegacyLevel(level);
		SetAgentLevelNoMap(agent, level2, force);
	}

	internal static void SetAgentLevel(QualityAgent agent, string level)
	{
		if (!int.TryParse(level, out var result))
		{
			LogInvalidValue("Quality Level", level);
			return;
		}
		int level2 = MapLegacyLevel(result);
		SetAgentLevelNoMap(agent, level2);
	}

	internal static void SetAgentLevelNoMap(QualityAgent agent, int level, bool force = true)
	{
		agent?.ChangeQuality((EAzurQuality)level, applyChange: true, force);
	}

	internal static void SetAgentLevelNoMap(QualityAgent agent, string level)
	{
		if (agent != null && int.TryParse(level, out var result))
		{
			agent.ChangeQuality((EAzurQuality)result, applyChange: true, force: true);
		}
	}

	internal static void SetAgentValue<T>(QualityAgent agent, string valueName, T value)
	{
		agent?.OverrideValue(valueName, value, triggerCallback: true, force: true);
	}

	private static void UpdateMobileTextureSetting()
	{
		bool flag = AppConfigManager.Platform == EAppPlatform.IOS;
		int systemMemorySize = SystemInfo.systemMemorySize;
		int num;
		if (systemMemorySize > 6144)
		{
			num = ((systemMemorySize <= 8192) ? 512 : 1024);
		}
		else if (systemMemorySize <= 4096)
		{
			num = 128;
		}
		else
		{
			num = (flag ? 128 : 256);
		}
		int b;
		int a = (b = num);
		if (AzurQualityIDs.Texture != null)
		{
			b = Mathf.RoundToInt(AzurQualityIDs.Texture.GetFloatValue("TextureStreaming/MemoryBudget"));
		}
		int num2 = Mathf.Min(a, b);
		if (num2 >= 512)
		{
			systemMemorySize = ((num2 < 1024) ? 1 : 1);
		}
		else
		{
			systemMemorySize = ((num2 < 256) ? 3 : 2);
		}
		int value = systemMemorySize;
		SetAgentValue((QualityAgent)AzurQualityIDs.Texture, "TextureStreaming/MemoryBudget", (float)num2);
		SetAgentValue(AzurQualityIDs.Texture, "TextureStreaming/MaxLevelReduction", value);
	}

	private static void UpdatePcTextureStreamingSetting()
	{
		int graphicsMemorySize = SystemInfo.graphicsMemorySize;
		int num;
		if (graphicsMemorySize >= 9000)
		{
			num = ((graphicsMemorySize < 13000) ? 8192 : 10240);
		}
		else
		{
			num = ((graphicsMemorySize < 7000) ? 2048 : 4096);
		}
		int num2 = num;
		if (graphicsMemorySize <= 16384)
		{
			SetAgentValue(AzurQualityIDs.Texture, "TextureStreaming/Enable", value: true);
		}
		SetAgentValue((QualityAgent)AzurQualityIDs.Texture, "TextureStreaming/MemoryBudget", (float)num2);
	}

	private static void LogInvalidValue(string key, string value)
	{
	}
}
