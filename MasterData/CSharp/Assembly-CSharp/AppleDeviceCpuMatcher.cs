using System;
using System.Collections.Generic;
using System.Linq;

public class AppleDeviceCpuMatcher
{
	public struct DeviceCpuRule
	{
		public string Family;

		public int Major;

		public int MinorMin;

		public int MinorMax;

		public string CpuName;

		public int Rank;

		public float Score;

		public static bool TryParse(string key, string cpu, out DeviceCpuRule rule)
		{
			int num = key.IndexOfAny("0123456789".ToCharArray());
			if (num < 0)
			{
				rule = default;
				return false;
			}
			string family = key.Substring(0, num);
			int num2 = num;
			string[] array = key.Substring(num2, key.Length - num2).Split(',');
			if (!int.TryParse(array[0], out var result))
			{
				rule = default;
				return false;
			}
			if (!ParseMinorRange(string.Join(",", array.Skip(1)), out var minorMin, out var minorMax))
			{
				rule = default;
				return false;
			}
			rule = new DeviceCpuRule
			{
				Family = family,
				Major = result,
				MinorMin = minorMin,
				MinorMax = minorMax,
				CpuName = cpu,
				Rank = 0,
				Score = 0f
			};
			return true;
		}

		private static bool ParseMinorRange(string text, out int minorMin, out int minorMax)
		{
			minorMin = 0;
			minorMax = 100;
			if (text == "x")
			{
				return true;
			}
			if (text.Contains('-'))
			{
				string[] array = text.Split('-');
				if (array.Length != 2)
				{
					return false;
				}
				if (int.TryParse(array[0], out minorMin))
				{
					return int.TryParse(array[1], out minorMax);
				}
				return false;
			}
			if (!int.TryParse(text, out var result))
			{
				return false;
			}
			minorMin = (minorMax = result);
			return true;
		}
	}

	public List<DeviceCpuRule> Rules = new List<DeviceCpuRule>();

	public AppleDeviceCpuMatcher(Dictionary<string, string> ruleDict)
	{
		foreach (KeyValuePair<string, string> item in ruleDict)
		{
			List<DeviceCpuRule> collection = ParseRule(item.Key, item.Value);
			Rules.AddRange(collection);
		}
	}

	public AppleDeviceCpuMatcher(List<DeviceGradingConfig.StringPair> ruleDict)
	{
		foreach (DeviceGradingConfig.StringPair item in ruleDict)
		{
			List<DeviceCpuRule> collection = ParseRule(item.codename, item.marketName);
			Rules.AddRange(collection);
		}
	}

	public void UpdateRankLevel(List<DeviceGradingConfig.VendorInfo> appleCpuInfos)
	{
		for (int i = 0; i < Rules.Count; i++)
		{
			DeviceCpuRule deviceCpuRule = Rules.get_Item(i);
			foreach (DeviceGradingConfig.VendorInfo appleCpuInfo in appleCpuInfos)
			{
				if (string.Equals(appleCpuInfo.m_strName, deviceCpuRule.CpuName, StringComparison.OrdinalIgnoreCase))
				{
					DeviceCpuRule value = deviceCpuRule;
					value.Rank = appleCpuInfo.m_nRank;
					value.Score = appleCpuInfo.m_perfRating;
					Rules.set_Item(i, value);
					break;
				}
			}
		}
	}

	public static List<DeviceCpuRule> ParseRule(string key, string cpu)
	{
		string[] array = key.Split(';');
		List<DeviceCpuRule> list = new List<DeviceCpuRule>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (DeviceCpuRule.TryParse(array2[i].Trim(), cpu.Trim(), out var rule))
			{
				list.Add(rule);
			}
		}
		return list;
	}

	private static bool TryParseDeviceModel(string model, out string family, out int major, out int minor)
	{
		family = null;
		major = (minor = 0);
		int num = model.IndexOfAny("0123456789".ToCharArray());
		if (num < 0)
		{
			return false;
		}
		family = model.Substring(0, num);
		int num2 = num;
		string[] array = model.Substring(num2, model.Length - num2).Split(',');
		if (array.Length != 2)
		{
			return false;
		}
		major = int.Parse(array[0]);
		minor = int.Parse(array[1]);
		return true;
	}

	public bool TryGetCpuInfo(string deviceModel, out DeviceCpuRule deviceCpuRule)
	{
		deviceCpuRule = default;
		if (!TryParseDeviceModel(deviceModel, out var family, out var major, out var minor))
		{
			return false;
		}
		deviceCpuRule.Rank = int.MaxValue;
		foreach (DeviceCpuRule rule in Rules)
		{
			if (!string.Equals(rule.Family, family, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (rule.Major != major)
			{
				if (rule.Major < major && rule.Rank < deviceCpuRule.Rank)
				{
					deviceCpuRule.Rank = rule.Rank;
					deviceCpuRule.Score = rule.Score;
				}
				continue;
			}
			if (rule.MinorMin <= minor && minor <= rule.MinorMax)
			{
				deviceCpuRule = rule;
				return true;
			}
			if (rule.Rank < deviceCpuRule.Rank)
			{
				deviceCpuRule.Rank = rule.Rank;
				deviceCpuRule.Score = rule.Score;
			}
		}
		deviceCpuRule.CpuName = "Unknown";
		deviceCpuRule.Family = family;
		deviceCpuRule.Major = major;
		deviceCpuRule.MinorMin = (deviceCpuRule.MinorMax = minor);
		return deviceCpuRule.Rank > 0;
	}
}
