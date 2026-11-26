using System;
using System.Text.RegularExpressions;
using Azur.Gameplay.Log;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class PCPerformanceChecker : BaseChecker
{
	[Serializable]
	private struct PCPerformanceConfig
	{
		public int windowsVersion;

		public int systemMemorySize;

		public int intelCoreType;

		public int amdRyzenType;

		public int processorCount;

		public int processorFrequency;

		public int nvidiaGeforceType;

		public int amdRadeonType;

		public int graphicsMemorySize;

		public int graphicsShaderLevel;

		public static PCPerformanceConfig GetDefault()
		{
			PCPerformanceConfig config = default;
			FillDefault(ref config);
			return config;
		}

		public static void FillDefault(ref PCPerformanceConfig config)
		{
			if (config.windowsVersion == 0)
			{
				config.windowsVersion = 10;
			}
			if (config.systemMemorySize == 0)
			{
				config.systemMemorySize = 16000;
			}
			if (config.intelCoreType == 0)
			{
				config.intelCoreType = 10700;
			}
			if (config.amdRyzenType == 0)
			{
				config.amdRyzenType = 5600;
			}
			if (config.processorCount == 0)
			{
				config.processorCount = 12;
			}
			if (config.processorFrequency == 0)
			{
				config.processorFrequency = 2400;
			}
			if (config.nvidiaGeforceType == 0)
			{
				config.nvidiaGeforceType = 2060;
			}
			if (config.amdRadeonType == 0)
			{
				config.amdRadeonType = 6400;
			}
			if (config.graphicsMemorySize == 0)
			{
				config.graphicsMemorySize = 6000;
			}
			if (config.graphicsShaderLevel == 0)
			{
				config.graphicsShaderLevel = 50;
			}
		}
	}

	private const string ASSET_PATH = "UI/StaticPages/PCPerfConfig.json";

	public override bool Check()
	{
		PCPerformanceConfig config;
		try
		{
			AssetHandle assetHandle = AzurAssets.LoadAssetSync<TextAsset>("UI/StaticPages/PCPerfConfig.json");
			if (assetHandle.AssetObject is TextAsset textAsset)
			{
				config = JsonUtility.FromJson<PCPerformanceConfig>(textAsset.text);
				PCPerformanceConfig.FillDefault(ref config);
			}
			else
			{
				config = PCPerformanceConfig.GetDefault();
			}
			assetHandle.Release();
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
			config = PCPerformanceConfig.GetDefault();
		}
		if (MatchRegex(SystemInfo.operatingSystem, "Windows (\\d+)", out var match) && (!int.TryParse(match.Groups.get_Item(1).Value, out var result) || result < config.windowsVersion))
		{
			return false;
		}
		if (SystemInfo.systemMemorySize > 0 && SystemInfo.systemMemorySize < config.systemMemorySize)
		{
			return false;
		}
		bool flag = true;
		Match match3;
		Match match4;
		if (MatchRegex(SystemInfo.processorType, "Core\\(TM\\) i[3579]-(\\d+)", out var match2))
		{
			if (int.TryParse(match2.Groups.get_Item(1).Value, out var result2) && result2 > 1000)
			{
				flag = result2 / 1000 < config.intelCoreType / 1000 || result2 % 1000 < config.intelCoreType % 1000;
			}
		}
		else if (MatchRegex(SystemInfo.processorType, "Core\\(TM\\) Ultra (\\d+)", out match3))
		{
			if (int.TryParse(match3.Groups.get_Item(1).Value, out var result3))
			{
				flag = result3 < config.intelCoreType % 1000 / 100;
			}
		}
		else if (MatchRegex(SystemInfo.processorType, "Ryzen [3579] (\\d+)([^\\s]*)", out match4))
		{
			string value = match4.Groups.get_Item(2).Value;
			if (value == null || value.Length != 0)
			{
				switch (value)
				{
				case "G":
				case "X":
				case "X3D":
					break;
				default:
					goto IL_0214;
				}
			}
			if (int.TryParse(match4.Groups.get_Item(1).Value, out var result4) && result4 > 1000)
			{
				flag = result4 / 1000 < config.amdRyzenType / 1000 || result4 % 1000 < config.amdRyzenType % 1000;
			}
		}
		goto IL_0214;
		IL_0214:
		if (flag)
		{
			if (SystemInfo.processorCount < config.processorCount)
			{
				return false;
			}
			if (SystemInfo.processorFrequency < config.processorFrequency)
			{
				return false;
			}
		}
		bool flag2 = true;
		Match match6;
		int result6;
		if (SystemInfo.graphicsDeviceVendorID == 4318)
		{
			if (MatchRegex(SystemInfo.graphicsDeviceName, "GeForce [GR]TX (\\d+)", out var match5) && int.TryParse(match5.Groups.get_Item(1).Value, out var result5) && result5 > 100)
			{
				flag2 = result5 / 100 < config.nvidiaGeforceType / 100 || result5 % 100 < config.nvidiaGeforceType % 100;
			}
		}
		else if (SystemInfo.graphicsDeviceVendorID == 4130 && MatchRegex(SystemInfo.graphicsDeviceName, "Radeon RX (\\d+)", out match6) && int.TryParse(match6.Groups.get_Item(1).Value, out result6) && result6 > 1000)
		{
			flag2 = result6 / 1000 < config.amdRadeonType / 1000 || result6 % 1000 < config.amdRadeonType % 1000;
		}
		if (flag2)
		{
			if (SystemInfo.graphicsMemorySize > 0 && SystemInfo.graphicsMemorySize < config.graphicsMemorySize)
			{
				return false;
			}
			if (SystemInfo.graphicsShaderLevel < config.graphicsShaderLevel)
			{
				return false;
			}
		}
		return true;
	}

	private bool MatchRegex(string input, string pattern, out Match match)
	{
		match = Regex.Match(input, pattern, RegexOptions.ECMAScript | RegexOptions.CultureInvariant);
		return match.Success;
	}
}
