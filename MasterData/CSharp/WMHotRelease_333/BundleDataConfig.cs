using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BundleDataConfig
{
	private string _abPlatform;

	private Dictionary<string, BundleData> _bundleDatas = new Dictionary<string, BundleData>();

	public string abPlatform
	{
		[CompilerGenerated]
		get
		{
			return _abPlatform;
		}
	}

	public Dictionary<string, BundleData> BundleDatas => _bundleDatas;

	public BundleData GetBundleDataByName(string bundleName)
	{
		if (_bundleDatas.ContainsKey(bundleName))
		{
			return _bundleDatas.get_Item(bundleName);
		}
		return null;
	}

	public static List<BundleData> GetModified(Dictionary<string, BundleData> originBundleDatas, Dictionary<string, BundleData> targetBundleDatas)
	{
		List<BundleData> list = new List<BundleData>();
		foreach (KeyValuePair<string, BundleData> targetBundleData in targetBundleDatas)
		{
			string key = targetBundleData.Key;
			string bundleHash = targetBundleData.Value.bundleHash;
			long bundleSize = targetBundleData.Value.bundleSize;
			if (!originBundleDatas.ContainsKey(key) || originBundleDatas.get_Item(key).bundleHash != bundleHash || originBundleDatas.get_Item(key).bundleSize != bundleSize)
			{
				list.Add(targetBundleData.Value);
			}
		}
		return list;
	}

	public static BundleDataConfig FromJson(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return null;
		}
		try
		{
			BundleDataConfig bundleDataConfig = new BundleDataConfig();
			bundleDataConfig.LoadFromJson(json);
			return bundleDataConfig;
		}
		catch (Exception ex)
		{
			Debug.LogError("BundleDataConfig解析失败，返回null。 错误：" + ex.ToString());
			return null;
		}
	}

	private void LoadFromJson(string json)
	{
		_bundleDatas.Clear();
		if (!(WMJson.Deserialize(json) is Dictionary<string, object> dictionary))
		{
			throw new FormatException("JSON解析失败：" + json);
		}
		try
		{
			_abPlatform = dictionary.get_Item("platform").ToString();
			Dictionary<string, object> dictionary2 = dictionary.get_Item("bundles") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item in dictionary2)
			{
				string key = item.Key;
				List<object> list = item.Value as List<object>;
				BundleData bundleData = new BundleData();
				bundleData.bundleName = key;
				bundleData.bundleHash = list.get_Item(0).ToString();
				bundleData.bundleSize = long.Parse(list.get_Item(1).ToString());
				bundleData.dependencies = new List<string>();
				for (int i = 2; i < list.Count; i++)
				{
					bundleData.dependencies.Add(list.get_Item(i).ToString());
				}
				_bundleDatas.set_Item(key, bundleData);
			}
		}
		catch (Exception ex)
		{
			throw new FormatException("ABCONFIG解析失败，配置内容：" + json + "\n\n错误信息：" + ex.ToString());
		}
	}

	public List<BundleData> ToList()
	{
		List<BundleData> list = new List<BundleData>();
		foreach (KeyValuePair<string, BundleData> bundleData in _bundleDatas)
		{
			list.Add(bundleData.Value);
		}
		return list;
	}

	public static string MergeFromStreamToLocal(string configJsonToMerge)
	{
		string fullLocalPath = WMUtilPath.BundleStreamDirWWW + "/bundle_config.json";
		string text = WMUtilFile.WWWReadText(fullLocalPath, needDecrypt: false, logError: false);
		if (text == null)
		{
			return configJsonToMerge;
		}
		if (configJsonToMerge == null)
		{
			return text;
		}
		Dictionary<string, object> dictionary = WMJson.Deserialize(text) as Dictionary<string, object>;
		Dictionary<string, object> dictionary2 = dictionary.get_Item("bundles") as Dictionary<string, object>;
		Dictionary<string, object> dictionary3 = WMJson.Deserialize(configJsonToMerge) as Dictionary<string, object>;
		Dictionary<string, object> dictionary4 = dictionary3.get_Item("bundles") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary4)
		{
			dictionary2.set_Item(item.Key, item.Value);
		}
		return WMJson.Serialize(dictionary);
	}

	public static Dictionary<string, long> GetDiffToStream(string configJson)
	{
		BundleDataConfig bundleDataConfig = FromJson(configJson);
		string fullLocalPath = WMUtilPath.BundleStreamDirWWW + "/bundle_config.json";
		string text = WMUtilFile.WWWReadText(fullLocalPath, needDecrypt: false, logError: false);
		BundleDataConfig bundleDataConfig2 = null;
		if (text != null)
		{
			bundleDataConfig2 = FromJson(text);
		}
		Dictionary<string, long> dictionary = new Dictionary<string, long>();
		foreach (KeyValuePair<string, BundleData> bundleData in bundleDataConfig.BundleDatas)
		{
			string key = bundleData.Key;
			BundleData value = bundleData.Value;
			if (bundleDataConfig2 == null)
			{
				dictionary.set_Item(bundleData.Key, value.bundleSize);
				continue;
			}
			BundleData bundleDataByName = bundleDataConfig2.GetBundleDataByName(key);
			if (bundleDataByName == null)
			{
				dictionary.set_Item(bundleData.Key, value.bundleSize);
			}
			else if (bundleData.Value.bundleHash != bundleDataByName.bundleHash)
			{
				dictionary.set_Item(bundleData.Key, value.bundleSize);
			}
		}
		return dictionary;
	}
}
