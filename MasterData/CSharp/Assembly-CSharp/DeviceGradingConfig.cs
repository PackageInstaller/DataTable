using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class DeviceGradingConfig : ScriptableObject
{
	[Serializable]
	public class VendorInfo
	{
		public int m_nRank;

		public string m_strVendor;

		public string m_strName;

		public float m_perfRating;

		public VendorInfo()
		{
			m_nRank = 0;
			m_strVendor = string.Empty;
			m_strName = string.Empty;
			m_perfRating = 0f;
		}

		public VendorInfo(int _rank, string _vendor, string _name, float _perfRating)
		{
			m_nRank = _rank;
			m_strVendor = _vendor;
			m_strName = _name;
			m_perfRating = _perfRating;
		}
	}

	[Serializable]
	public class RankInfo
	{
		public int grade;

		public int CPURank;

		public int pcGPURank;

		public int memorySize;

		public RankInfo()
		{
			grade = 0;
			CPURank = 0;
			pcGPURank = 0;
			memorySize = 0;
		}

		public RankInfo(int _grade, int _cpuRank, int _gpuRank, int _mem)
		{
			grade = _grade;
			CPURank = _cpuRank;
			pcGPURank = _gpuRank;
			memorySize = _mem;
		}
	}

	[Serializable]
	public struct StringPair
	{
		public string codename;

		public string marketName;
	}

	[Serializable]
	public struct MobileSocRemapEntry
	{
		public string codename;

		public string marketName;

		public string gpuName;
	}

	[SerializeField]
	[NonReorderable]
	public RankInfo[] m_rankSettings = new RankInfo[10]
	{
		new RankInfo(0, 80, 0, 2048),
		new RankInfo(1, 70, 0, 3072),
		new RankInfo(2, 60, 0, 4096),
		new RankInfo(3, 50, 0, 5120),
		new RankInfo(4, 40, 0, 6144),
		new RankInfo(5, 30, 0, 8192),
		new RankInfo(6, 25, 0, 10240),
		new RankInfo(7, 15, 0, 12288),
		new RankInfo(8, 10, 0, 16384),
		new RankInfo(9, 5, 0, 24576)
	};

	[SerializeField]
	[NonReorderable]
	public List<VendorInfo> m_listCPUInfo = new List<VendorInfo>();

	[SerializeField]
	[NonReorderable]
	public List<VendorInfo> m_listGPUInfo = new List<VendorInfo>();

	[NonSerialized]
	public Dictionary<string, List<VendorInfo>> venderCPUDict;

	[NonSerialized]
	public Dictionary<string, List<VendorInfo>> venderGPUDict;

	[SerializeField]
	[NonReorderable]
	public List<StringPair> appleSocRemap;

	[SerializeField]
	[NonReorderable]
	public List<MobileSocRemapEntry> mobileSocRemap;

	[NonSerialized]
	public Dictionary<string, string> mobileSocRemapDict;

	[NonSerialized]
	public Dictionary<string, List<string>> gpuToSocDict;

	[NonSerialized]
	public AppleDeviceCpuMatcher appleCpuMatcher;

	[NonSerialized]
	public RankInfo[] rankSettingsDescByGrade;

	public void Init()
	{
		venderCPUDict = new Dictionary<string, List<VendorInfo>>();
		foreach (VendorInfo item in m_listCPUInfo)
		{
			if (!venderCPUDict.TryGetValue(item.m_strVendor, out var value))
			{
				venderCPUDict.set_Item(item.m_strVendor, value = new List<VendorInfo>());
			}
			value.Add(item);
		}
		venderGPUDict = new Dictionary<string, List<VendorInfo>>();
		foreach (VendorInfo item2 in m_listGPUInfo)
		{
			if (!venderGPUDict.TryGetValue(item2.m_strVendor, out var value2))
			{
				venderGPUDict.set_Item(item2.m_strVendor, value2 = new List<VendorInfo>());
			}
			value2.Add(item2);
		}
		mobileSocRemapDict = new Dictionary<string, string>();
		gpuToSocDict = new Dictionary<string, List<string>>();
		if (mobileSocRemap == null)
		{
			mobileSocRemap = new List<MobileSocRemapEntry>();
		}
		foreach (MobileSocRemapEntry item3 in mobileSocRemap)
		{
			mobileSocRemapDict.TryAdd(item3.codename.ToLower().Trim(), item3.marketName.Trim());
			if (!string.IsNullOrEmpty(item3.gpuName))
			{
				string input = item3.gpuName.ToLower().Replace('-', ' ');
				input = Regex.Replace(input, "\\s+", " ").Trim();
				if (!gpuToSocDict.TryGetValue(input, out var value3))
				{
					value3 = new List<string>();
					gpuToSocDict.set_Item(input, value3);
				}
				value3.Add(item3.marketName.Trim());
			}
		}
		if (appleSocRemap == null)
		{
			appleSocRemap = new List<StringPair>();
		}
		appleCpuMatcher = new AppleDeviceCpuMatcher(appleSocRemap);
		appleCpuMatcher.UpdateRankLevel(m_listCPUInfo);
		rankSettingsDescByGrade = (RankInfo[])m_rankSettings.Clone();
		Array.Sort(rankSettingsDescByGrade, (RankInfo a, RankInfo b) => b.grade.CompareTo(a.grade));
	}
}
