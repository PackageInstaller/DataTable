using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Lens.Framework.Managers;

public static class DeviceGradeHelper
{
	public enum LowMemoryMode
	{
		Device,
		ForceOn,
		ForceOff
	}

	public struct GradeInfo
	{
		public DeviceGradingManager.EDeviceGrade Grade;

		public int GradeLevel;

		public float Score;
	}

	public struct SocInfo
	{
		public string Hardware;

		public string Board;

		public string SocModel;

		public int AndroidApiLevel;
	}

	public enum TestPlatform
	{
		Windows,
		Android,
		IOS
	}

	private static readonly Regex s_trademarkRegex = new Regex("\\(tm\\)|\\(r\\)|®|™", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex s_multiSpaceRegex = new Regex("\\s+", RegexOptions.Compiled);

	private static readonly Regex s_codenameRegex = new Regex("^([a-z0-9 ]*\\d+)(?!.*\\d)", RegexOptions.Compiled);

	private static readonly Regex s_cpuNumberRegex = new Regex("(\\d+)", RegexOptions.Compiled);

	private static readonly Regex s_intelCoreRegex = new Regex("i(\\d).(\\d*)[a-z]*", RegexOptions.Compiled);

	private static readonly Regex s_intelUltraRegex = new Regex("ultra\\s+\\d+\\s+(\\d+[a-z]*)", RegexOptions.Compiled);

	public static LowMemoryMode LowMemoryModeFlag;

	private static SocInfo? _cachedSocInfo;

	private static readonly string[] s_xiaomiDowngradeModels = new string[4] { "2201123", "2206123S", "2211133", "23127PN0C" };

	public static SocInfo GetSocInfo()
	{
		if (_cachedSocInfo.HasValue)
		{
			return _cachedSocInfo.Value;
		}
		SocInfo socInfo = default;
		_cachedSocInfo = socInfo;
		return socInfo;
	}

	private static string NormalizeGpuName(string raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return string.Empty;
		}
		string input = raw.ToLower();
		input = s_trademarkRegex.Replace(input, "");
		input = input.Replace('-', ' ');
		return s_multiSpaceRegex.Replace(input, " ").Trim();
	}

	public static GradeInfo GetGrade(DeviceGradingConfig config)
	{
		if (CheckDeviceGradeByPlatform(config, out var grade))
		{
			Log("DeviceGrading: set quality from device grade, " + grade);
		}
		else if (CheckDeviceGradeByNormal(config, out grade))
		{
			Log("DeviceGrading: set quality from device hardware, " + grade);
		}
		else
		{
			grade.GradeLevel = 0;
			grade.Grade = GradeLevelToCoarse(0);
			Log("DeviceGrading: set quality from device default, " + grade);
		}
		if (AppConfigManager.IsMobilePlatform)
		{
			return ApplyMobileGradeRules(config, grade, SystemInfo.deviceModel, SystemInfo.operatingSystem);
		}
		return grade;
	}

	private static GradeInfo ApplyMobileGradeRules(DeviceGradingConfig config, GradeInfo grade, string deviceModel, string operatingSystem)
	{
		int maxGradeLevel = GetMaxGradeLevel(config);
		if (grade.GradeLevel > maxGradeLevel)
		{
			grade.GradeLevel = maxGradeLevel;
			grade.Grade = GradeLevelToCoarse(maxGradeLevel);
		}
		grade = ApplyBrandGradeLevelOffset(grade, deviceModel, operatingSystem);
		if (grade.GradeLevel > maxGradeLevel)
		{
			grade.GradeLevel = maxGradeLevel;
			grade.Grade = GradeLevelToCoarse(maxGradeLevel);
		}
		return grade;
	}

	public static DeviceGradingManager.EDeviceGrade GradeLevelToCoarse(int level)
	{
		if (level >= 7)
		{
			if (level >= 9)
			{
				return DeviceGradingManager.EDeviceGrade.Ultra;
			}
			return DeviceGradingManager.EDeviceGrade.High;
		}
		if (level >= 5)
		{
			return DeviceGradingManager.EDeviceGrade.Medium;
		}
		return DeviceGradingManager.EDeviceGrade.Low;
	}

	public static int GetBrandGradeLevelOffset(string deviceModel, string operatingSystem)
	{
		string text = deviceModel?.Trim();
		if (text != null && text.StartsWith("Xiaomi", StringComparison.OrdinalIgnoreCase) && IsXiaomiDowngradeModel(text))
		{
			return -1;
		}
		if (operatingSystem == null || !operatingSystem.Trim().StartsWith("OpenHarmony", StringComparison.OrdinalIgnoreCase))
		{
			return 0;
		}
		return 1;
	}

	private static bool IsXiaomiDowngradeModel(string model)
	{
		string text = model.Substring("Xiaomi".Length).Trim();
		if (text.Length == 0)
		{
			return false;
		}
		if (char.IsLetter(text.get_Chars(text.Length - 1)))
		{
			text = text.Substring(0, text.Length - 1);
		}
		string[] array = s_xiaomiDowngradeModels;
		foreach (string b in array)
		{
			if (string.Equals(text, b, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static GradeInfo ApplyBrandGradeLevelOffset(GradeInfo grade, string deviceModel, string operatingSystem)
	{
		int brandGradeLevelOffset = GetBrandGradeLevelOffset(deviceModel, operatingSystem);
		if (brandGradeLevelOffset == 0)
		{
			return grade;
		}
		grade.GradeLevel = Mathf.Clamp(grade.GradeLevel + brandGradeLevelOffset, 0, 9);
		grade.Grade = GradeLevelToCoarse(grade.GradeLevel);
		return grade;
	}

	private static int GetMaxGradeLevel(DeviceGradingConfig config)
	{
		int num = 0;
		DeviceGradingConfig.RankInfo[] rankSettings = config.m_rankSettings;
		foreach (DeviceGradingConfig.RankInfo rankInfo in rankSettings)
		{
			if (rankInfo.grade > num)
			{
				num = rankInfo.grade;
			}
		}
		return num;
	}

	private static void Log(string o)
	{
	}

	public static bool IsLowMemoryDevice()
	{
		switch (LowMemoryModeFlag)
		{
		case LowMemoryMode.ForceOn:
			return true;
		case LowMemoryMode.ForceOff:
			return false;
		case LowMemoryMode.Device:
			if (SystemInfo.systemMemorySize <= 0)
			{
				Debug.LogError("DeviceGrading get memory size error");
			}
			return SystemInfo.systemMemorySize <= 6144;
		default:
			return false;
		}
	}

	private static int FindGradeByCPURank(DeviceGradingConfig config, int rank)
	{
		int num = 0;
		DeviceGradingConfig.RankInfo[] rankSettingsDescByGrade = config.rankSettingsDescByGrade;
		foreach (DeviceGradingConfig.RankInfo rankInfo in rankSettingsDescByGrade)
		{
			if (rankInfo.CPURank > 0 && rank <= rankInfo.CPURank && rankInfo.grade > num)
			{
				num = rankInfo.grade;
			}
		}
		return num;
	}

	private static int FindGradeByGPURank(DeviceGradingConfig config, int rank)
	{
		int num = 0;
		DeviceGradingConfig.RankInfo[] rankSettingsDescByGrade = config.rankSettingsDescByGrade;
		foreach (DeviceGradingConfig.RankInfo rankInfo in rankSettingsDescByGrade)
		{
			if (rankInfo.pcGPURank > 0 && rank <= rankInfo.pcGPURank && rankInfo.grade > num)
			{
				num = rankInfo.grade;
			}
		}
		return num;
	}

	private static int FindGradeByMemory(DeviceGradingConfig config, int memorySize)
	{
		int num = 0;
		DeviceGradingConfig.RankInfo[] rankSettingsDescByGrade = config.rankSettingsDescByGrade;
		foreach (DeviceGradingConfig.RankInfo rankInfo in rankSettingsDescByGrade)
		{
			if (rankInfo.memorySize > 0 && memorySize >= rankInfo.memorySize && rankInfo.grade > num)
			{
				num = rankInfo.grade;
			}
		}
		return num;
	}

	private static bool CheckDeviceGradeByRankAndroid(DeviceGradingConfig config, out GradeInfo grade)
	{
		grade = default;
		string codename;
		try
		{
			codename = GetDeviceFromJni().ToLower();
		}
		catch (Exception)
		{
			codename = string.Empty;
			Log("DeviceGrading GetDeviceFromJni failed, will try GPU reverse lookup");
		}
		return CheckDeviceGradeByRankAndroidCore(config, codename, SystemInfo.graphicsDeviceName, ref grade);
	}

	private static bool CheckDeviceGradeByRankAndroidCore(DeviceGradingConfig config, string codename, string gpuName, ref GradeInfo grade)
	{
		int num = -1;
		if (!string.IsNullOrEmpty(codename))
		{
			if (TryResolveMarketName(config, codename, out var marketName, out var score))
			{
				Log("DeviceGrading codename '" + codename + "' resolved to market name: '" + marketName + "'");
				foreach (DeviceGradingConfig.VendorInfo item in config.m_listCPUInfo)
				{
					if (string.Equals(item.m_strName, marketName, StringComparison.OrdinalIgnoreCase))
					{
						num = item.m_nRank;
						grade.Score = item.m_perfRating;
						break;
					}
				}
				if (num == -1)
				{
					Log("DeviceGrading market name '" + marketName + "' not found in CPUInfo list, trying GPU reverse lookup");
				}
				if (num == -1 && score > 0f)
				{
					grade.Score = score;
				}
			}
			else
			{
				Log("DeviceGrading can't find cpu codename '" + codename + "', trying GPU reverse lookup");
			}
		}
		if (num == -1)
		{
			num = TryGetCpuRankByGpuReverseLookup(config, gpuName, ref grade);
		}
		Log("DeviceGrading cpu rank: " + num);
		if (num != -1)
		{
			grade.GradeLevel = FindGradeByCPURank(config, num);
			grade.Grade = GradeLevelToCoarse(grade.GradeLevel);
			return true;
		}
		grade.GradeLevel = 0;
		grade.Grade = DeviceGradingManager.EDeviceGrade.Low;
		Log("DeviceGrading failed to decide cpu grade");
		return false;
	}

	private static bool TryResolveMarketName(DeviceGradingConfig config, string codename, out string marketName, out float score)
	{
		marketName = null;
		score = 0f;
		if (config.mobileSocRemapDict.TryGetValue(codename, out marketName))
		{
			return true;
		}
		string text = codename;
		Match match = s_codenameRegex.Match(codename);
		if (match.Success)
		{
			text = match.Groups.get_Item(1).Value;
		}
		if (text != codename && config.mobileSocRemapDict.TryGetValue(text, out marketName))
		{
			return true;
		}
		int num = -1;
		foreach (KeyValuePair<string, string> item in config.mobileSocRemapDict)
		{
			if (!item.Key.StartsWith(text))
			{
				continue;
			}
			foreach (DeviceGradingConfig.VendorInfo item2 in config.m_listCPUInfo)
			{
				if (string.Equals(item2.m_strName, item.Value, StringComparison.OrdinalIgnoreCase))
				{
					if (item2.m_nRank > num)
					{
						num = item2.m_nRank;
						marketName = item.Value;
						score = item2.m_perfRating;
					}
					break;
				}
			}
		}
		return num != -1;
	}

	private static int TryGetCpuRankByGpuReverseLookup(DeviceGradingConfig config, string rawGpuName, ref GradeInfo grade)
	{
		string text = NormalizeGpuName(rawGpuName);
		if (string.IsNullOrEmpty(text))
		{
			Log("DeviceGrading GPU reverse lookup: gpuName is empty");
			return -1;
		}
		Log("DeviceGrading GPU reverse lookup: trying gpuName='" + text + "' (raw='" + rawGpuName + "')");
		int num = -1;
		float score = 0f;
		string text2 = null;
		string text3 = null;
		if (config.gpuToSocDict.TryGetValue(text, out var value))
		{
			text2 = "exact";
			foreach (string item in value)
			{
				foreach (DeviceGradingConfig.VendorInfo item2 in config.m_listCPUInfo)
				{
					if (string.Equals(item2.m_strName, item, StringComparison.OrdinalIgnoreCase))
					{
						if (num == -1 || item2.m_nRank > num)
						{
							num = item2.m_nRank;
							score = item2.m_perfRating;
							text3 = $"'{text}' → '{item}', rank={item2.m_nRank}";
						}
						break;
					}
				}
			}
		}
		if (num == -1)
		{
			foreach (KeyValuePair<string, List<string>> item3 in config.gpuToSocDict)
			{
				if (!text.Contains(item3.Key) && !item3.Key.Contains(text))
				{
					continue;
				}
				text2 = "fuzzy";
				foreach (string item4 in item3.Value)
				{
					foreach (DeviceGradingConfig.VendorInfo item5 in config.m_listCPUInfo)
					{
						if (string.Equals(item5.m_strName, item4, StringComparison.OrdinalIgnoreCase))
						{
							if (num == -1 || item5.m_nRank > num)
							{
								num = item5.m_nRank;
								score = item5.m_perfRating;
								text3 = $"'{text}' ≈ '{item3.Key}' → '{item4}', rank={item5.m_nRank}";
							}
							break;
						}
					}
				}
			}
		}
		if (num != -1)
		{
			Log("DeviceGrading GPU reverse lookup: " + text2 + " match " + text3);
			grade.Score = score;
			return num;
		}
		Log("DeviceGrading GPU reverse lookup: no match found for '" + text + "'");
		return -1;
	}

	private static bool CheckDeviceGradeByRankIOS(DeviceGradingConfig config, out GradeInfo grade)
	{
		grade = default;
		string text = SystemInfo.deviceModel.ToLower();
		Log("DeviceGrading ios CheckDeviceGradeByRank processorModel: " + text);
		if (config.appleCpuMatcher.TryGetCpuInfo(text, out var deviceCpuRule))
		{
			int rank = deviceCpuRule.Rank;
			grade.GradeLevel = FindGradeByCPURank(config, rank);
			grade.Grade = GradeLevelToCoarse(grade.GradeLevel);
			grade.Score = deviceCpuRule.Score;
			Log("DeviceGrading ios CheckDeviceGradeByRank from cpu info: " + grade);
			return true;
		}
		Log("DeviceGrading ios CheckDeviceGradeByRank failed to decide cpu grade");
		return false;
	}

	private static void CheckDeviceGradeByRankWindows(DeviceGradingConfig config, out GradeInfo grade)
	{
		CheckDeviceGradeByRankWindowsCore(config, SystemInfo.processorType, SystemInfo.graphicsDeviceName, out grade);
	}

	private static void CheckDeviceGradeByRankWindowsCore(DeviceGradingConfig config, string cpuName, string gpuName, out GradeInfo grade)
	{
		grade = default;
		Log("DeviceGrading cpu info: " + cpuName + " (skipped, gpu only)");
		string text = (gpuName ?? "").ToLower();
		Log("DeviceGrading gpu info: " + text);
		int num = int.MaxValue;
		float score = 0f;
		Match match = s_cpuNumberRegex.Match(text);
		string text2 = ((match != null && match.Success) ? match.Groups.get_Item(0).Value : null);
		bool flag = false;
		if (text2 != null)
		{
			int num2 = text.IndexOf(text2);
			if (num2 >= 0 && num2 + text2.Length < text.Length && text.get_Chars(num2 + text2.Length) == 'm')
			{
				flag = true;
			}
		}
		if (text.Contains("amd"))
		{
			if (!config.venderGPUDict.ContainsKey("amd"))
			{
				Log("DeviceGrading venderGPUDict missing key: amd");
			}
			else
			{
				foreach (DeviceGradingConfig.VendorInfo item in config.venderGPUDict.get_Item("amd"))
				{
					if (text2 == null || !item.m_strName.Contains(text2))
					{
						continue;
					}
					int num3 = item.m_strName.IndexOf(text2);
					if (num3 >= 0 && num3 + text2.Length < item.m_strName.Length && char.IsDigit(item.m_strName.get_Chars(num3 + text2.Length)))
					{
						continue;
					}
					bool flag2 = num3 >= 0 && num3 + text2.Length < item.m_strName.Length && item.m_strName.get_Chars(num3 + text2.Length) == 'm';
					if (flag != flag2)
					{
						continue;
					}
					if (text.Contains("xt"))
					{
						if (!item.m_strName.Contains("xt"))
						{
							continue;
						}
					}
					else if (item.m_strName.Contains("xt"))
					{
						continue;
					}
					num = item.m_nRank;
					score = item.m_perfRating;
					Log($"DeviceGrading gpu hit amd rank:{num} name:{item.m_strName}");
				}
			}
		}
		else if (text.Contains("nvidia"))
		{
			if (!config.venderGPUDict.ContainsKey("nvidia"))
			{
				Log("DeviceGrading venderGPUDict missing key: nvidia");
			}
			else
			{
				foreach (DeviceGradingConfig.VendorInfo item2 in config.venderGPUDict.get_Item("nvidia"))
				{
					if (text2 == null || !item2.m_strName.Contains(text2))
					{
						continue;
					}
					int num4 = item2.m_strName.IndexOf(text2);
					if (num4 >= 0 && num4 + text2.Length < item2.m_strName.Length && char.IsDigit(item2.m_strName.get_Chars(num4 + text2.Length)))
					{
						continue;
					}
					if (text.Contains("ti"))
					{
						if (!item2.m_strName.Contains("ti"))
						{
							continue;
						}
					}
					else if (item2.m_strName.Contains("ti"))
					{
						continue;
					}
					num = item2.m_nRank;
					score = item2.m_perfRating;
					Log($"DeviceGrading gpu hit nvidia rank:{num} name:{item2.m_strName}");
				}
			}
		}
		else if (text.Contains("intel"))
		{
			if (!config.venderGPUDict.ContainsKey("intel"))
			{
				Log("DeviceGrading venderGPUDict missing key: intel");
			}
			else
			{
				foreach (DeviceGradingConfig.VendorInfo item3 in config.venderGPUDict.get_Item("intel"))
				{
					if (text2 != null && item3.m_strName.Contains(text2))
					{
						int num5 = item3.m_strName.IndexOf(text2);
						if (num5 < 0 || num5 + text2.Length >= item3.m_strName.Length || !char.IsDigit(item3.m_strName.get_Chars(num5 + text2.Length)))
						{
							num = item3.m_nRank;
							score = item3.m_perfRating;
							Log($"DeviceGrading gpu hit intel rank:{num} name:{item3.m_strName}");
						}
					}
				}
			}
		}
		Log("DeviceGrading gpu rank: " + num);
		int num6 = ((num != int.MaxValue) ? FindGradeByGPURank(config, num) : 0);
		DeviceGradingManager.EDeviceGrade grade2 = GradeLevelToCoarse(num6);
		Log("DeviceGrading gpu grade: " + grade2.ToString() + " level: " + num6);
		grade.GradeLevel = num6;
		grade.Grade = grade2;
		grade.Score = score;
		Log("DeviceGrading all grade: " + grade.ToString() + " (gpu only)");
	}

	private static bool CheckDeviceGradeByNormal(DeviceGradingConfig config, out GradeInfo grade)
	{
		return CheckDeviceGradeByNormal(config, SystemInfo.systemMemorySize, out grade);
	}

	private static bool CheckDeviceGradeByNormal(DeviceGradingConfig config, int memorySize, out GradeInfo grade)
	{
		int num = FindGradeByMemory(config, memorySize);
		grade = new GradeInfo
		{
			GradeLevel = num,
			Grade = GradeLevelToCoarse(num)
		};
		return num > 0;
	}

	private static int GetAndroidApiLevel()
	{
		IntPtr intPtr = AndroidJNI.FindClass("android/os/Build$VERSION");
		IntPtr fieldID = AndroidJNIHelper.GetFieldID<int>(intPtr, "SDK_INT", isStatic: true);
		return AndroidJNI.GetStaticIntField(intPtr, fieldID);
	}

	private static string GetDeviceFromJni()
	{
		IntPtr clazz = AndroidJNI.FindClass("android/os/Build");
		string staticStringSafe = GetStaticStringSafe(clazz, "HARDWARE");
		string staticStringSafe2 = GetStaticStringSafe(clazz, "BOARD");
		string text = string.Empty;
		if (GetAndroidApiLevel() >= 31)
		{
			text = GetStaticStringSafe(clazz, "SOC_MODEL");
		}
		if (!string.IsNullOrEmpty(text) && s_cpuNumberRegex.IsMatch(text))
		{
			return NormalizeAndroidCodename(text);
		}
		if (!string.IsNullOrEmpty(staticStringSafe) && s_cpuNumberRegex.IsMatch(staticStringSafe))
		{
			return NormalizeAndroidCodename(staticStringSafe);
		}
		if (!string.IsNullOrEmpty(staticStringSafe2) && s_cpuNumberRegex.IsMatch(staticStringSafe2))
		{
			return NormalizeAndroidCodename(staticStringSafe2);
		}
		string codename;
		if (string.IsNullOrEmpty(text))
		{
			codename = ((!string.IsNullOrEmpty(staticStringSafe)) ? staticStringSafe : staticStringSafe2);
		}
		else
		{
			codename = text;
		}
		return NormalizeAndroidCodename(codename);
	}

	private static string NormalizeAndroidCodename(string codename)
	{
		if (string.IsNullOrEmpty(codename))
		{
			return string.Empty;
		}
		codename = codename.ToLower().Trim();
		if (!codename.StartsWith("kirin") || codename.Length <= 5 || !char.IsDigit(codename.get_Chars(5)))
		{
			return codename;
		}
		return "kirin " + codename.Substring(5);
	}

	private static string GetStaticStringSafe(IntPtr clazz, string fieldName)
	{
		try
		{
			IntPtr fieldID = AndroidJNIHelper.GetFieldID<string>(clazz, fieldName, isStatic: true);
			return AndroidJNI.GetStaticStringField(clazz, fieldID);
		}
		catch
		{
			return string.Empty;
		}
	}

	private static bool CheckDeviceGradeByPlatform(DeviceGradingConfig config, out GradeInfo grade)
	{
		switch (AppConfigManager.Platform)
		{
		case EAppPlatform.Android:
		case EAppPlatform.Harmony:
			if (CheckDeviceGradeByRankAndroid(config, out grade))
			{
				Log("DeviceGrading CheckDeviceGrade By java: (" + grade.ToString() + ")");
				return true;
			}
			break;
		case EAppPlatform.IOS:
			if (CheckDeviceGradeByRankIOS(config, out grade))
			{
				Log("DeviceGrading CheckDeviceGrade By deviceModel: (" + grade.ToString() + ")");
				return true;
			}
			break;
		case EAppPlatform.Standalone:
			CheckDeviceGradeByRankWindows(config, out grade);
			return true;
		case EAppPlatform.PS5:
			grade = new GradeInfo
			{
				GradeLevel = 7,
				Grade = DeviceGradingManager.EDeviceGrade.High
			};
			return true;
		default:
			if (AppConfigManager.IsEditor)
			{
				CheckDeviceGradeByRankWindows(config, out grade);
				return true;
			}
			break;
		}
		grade = new GradeInfo
		{
			GradeLevel = 0,
			Grade = DeviceGradingManager.EDeviceGrade.Low
		};
		return false;
	}

	public static GradeInfo GetGradeForTest(DeviceGradingConfig config, TestPlatform platform, string customCpuName, string customGpuName, string customSocCodename, string customDeviceModel)
	{
		CheckDeviceGradeByPlatformForTest(config, platform, customCpuName, customGpuName, customSocCodename, customDeviceModel, out var grade);
		return grade;
	}

	public static GradeInfo GetGradeForSimulation(DeviceGradingConfig config, TestPlatform platform, string customCpuName, string customGpuName, string customSocCodename, string customDeviceModel, int customMemorySize, string customOperatingSystem, out bool usedMemoryFallback)
	{
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (customMemorySize < 0)
		{
			throw new ArgumentOutOfRangeException("customMemorySize");
		}
		config.Init();
		usedMemoryFallback = !CheckDeviceGradeByPlatformForTest(config, platform, customCpuName, customGpuName, customSocCodename, customDeviceModel, out var grade);
		if (usedMemoryFallback)
		{
			CheckDeviceGradeByNormal(config, customMemorySize, out grade);
		}
		if (platform == TestPlatform.Android || platform == TestPlatform.IOS)
		{
			return ApplyMobileGradeRules(config, grade, customDeviceModel, customOperatingSystem);
		}
		return grade;
	}

	private static bool CheckDeviceGradeByPlatformForTest(DeviceGradingConfig config, TestPlatform platform, string cpuName, string gpuName, string socCodename, string deviceModel, out GradeInfo grade)
	{
		switch (platform)
		{
		case TestPlatform.Android:
			return CheckDeviceGradeByRankAndroidForTest(config, socCodename, gpuName, out grade);
		case TestPlatform.IOS:
			return CheckDeviceGradeByRankIOSForTest(config, deviceModel, out grade);
		default:
			CheckDeviceGradeByRankWindowsForTest(config, cpuName, gpuName, out grade);
			return true;
		}
	}

	private static void CheckDeviceGradeByRankWindowsForTest(DeviceGradingConfig config, string cpuName, string gpuName, out GradeInfo grade)
	{
		Log("DeviceGrading[Test] cpu info: " + cpuName);
		Log("DeviceGrading[Test] gpu info: " + gpuName);
		CheckDeviceGradeByRankWindowsCore(config, cpuName, gpuName, out grade);
	}

	private static bool CheckDeviceGradeByRankAndroidForTest(DeviceGradingConfig config, string socCodename, string customGpuName, out GradeInfo grade)
	{
		grade = default;
		string text = NormalizeAndroidCodename(socCodename);
		Log("DeviceGrading[Test] android soc codename: " + text);
		return CheckDeviceGradeByRankAndroidCore(config, text, customGpuName, ref grade);
	}

	private static bool CheckDeviceGradeByRankIOSForTest(DeviceGradingConfig config, string deviceModel, out GradeInfo grade)
	{
		grade = default;
		string text = (deviceModel ?? "").ToLower().Trim();
		Log("DeviceGrading[Test] ios deviceModel: " + text);
		if (string.IsNullOrEmpty(text))
		{
			grade.GradeLevel = 0;
			grade.Grade = DeviceGradingManager.EDeviceGrade.Low;
			Log("DeviceGrading[Test] ios empty deviceModel");
			return false;
		}
		if (config.appleCpuMatcher.TryGetCpuInfo(text, out var deviceCpuRule))
		{
			int rank = deviceCpuRule.Rank;
			grade.GradeLevel = FindGradeByCPURank(config, rank);
			grade.Grade = GradeLevelToCoarse(grade.GradeLevel);
			grade.Score = deviceCpuRule.Score;
			Log("DeviceGrading[Test] ios from cpu info: " + grade);
			return true;
		}
		Log("DeviceGrading[Test] ios failed to decide cpu grade");
		grade.GradeLevel = 0;
		grade.Grade = DeviceGradingManager.EDeviceGrade.Low;
		return false;
	}
}
