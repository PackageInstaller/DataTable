using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BlackJack.BJFramework.Runtime.ConfigData;
using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;

namespace BlackJack.ConfigData;

public class ConfigDataBattleMapLoader : ClientConfigDataLoaderBase
{
	private readonly string m_loadPath;

	private Dictionary<int, ConfigDataBattleMapInfo> m_logicMapDatas = new Dictionary<int, ConfigDataBattleMapInfo>();

	public static ConfigDataBattleMapLoader Instance { get; private set; }

	public static void Init(string _1)
	{
		Instance = new ConfigDataBattleMapLoader(_1);
	}

	private ConfigDataBattleMapLoader(string _1)
		: base(null)
	{
		m_loadPath = _1;
	}

	protected override Dictionary<string, List<LazyLoadConfigAssetInfo>> GetAllLazyLoadConfigDataAssetPath()
	{
		Dictionary<string, List<LazyLoadConfigAssetInfo>> dictionary = new Dictionary<string, List<LazyLoadConfigAssetInfo>>();
		List<LazyLoadConfigAssetInfo> list = new List<LazyLoadConfigAssetInfo>();
		foreach (KeyValuePair<int, ConfigDataBattleSceneInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattleSceneInfo())
		{
			if (item.Value.BattleMapId != 0)
			{
				LazyLoadConfigAssetInfo lazyLoadConfigAssetInfo = new LazyLoadConfigAssetInfo();
				lazyLoadConfigAssetInfo.m_configAssetName = $"{m_gameClientSetting.ConfigDataSetting.GetConfigDataAssetTargetPath()}/MapData_{item.Value.BattleMapId}.asset";
				lazyLoadConfigAssetInfo.m_state = LazyLoadConfigAsssetState.Unload;
				list.Add(lazyLoadConfigAssetInfo);
			}
		}
		dictionary.Add("ConfigDataBattleMapInfo", list);
		return dictionary;
	}

	protected override HashSet<string> GetAllInitLoadConfigDataAssetPath()
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<int, ConfigDataBattleSceneInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataBattleSceneInfo())
		{
			if (item2.Value.BattleMapId != 0)
			{
				string item = $"{m_gameClientSetting.ConfigDataSetting.GetConfigDataAssetTargetPath()}/MapData_{item2.Value.BattleMapId}.asset";
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	protected override void InitDeserializFunc4ConfigData()
	{
		m_deserializFuncDict.set_Item("ConfigDataBattleMapInfo", (Action<byte[], bool>)DeserializFunc4ConfigDataBattleMapInfo);
	}

	private void DeserializFunc4ConfigDataBattleMapInfo(byte[] _1, bool _1)
	{
		ConfigDataBattleMapInfo configDataBattleMapInfo = ConfigDataBattleMapInfo.Parser.ParseFrom(_1);
		if (configDataBattleMapInfo != null)
		{
			m_logicMapDatas.set_Item(configDataBattleMapInfo.ID, configDataBattleMapInfo);
			Debug.Log($"ClientConfigDataLoader InitConfigDataMap ok ConfigDataBattleMapInfo ID: {configDataBattleMapInfo.ID.ToString()}");
		}
	}

	protected override List<string> GetAllInitLoadConfigDataTypeNameForLuaDummy()
	{
		return new List<string>();
	}

	public IEnumerator LoadConfigDataBattleMapInfoAsync(int _1, Action<ConfigDataBattleMapInfo> _1)
	{
		string text = $"{m_loadPath}/MapData_{_1.ToString()}.bytes";
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError($"ConfigDataBattleMapInfo error: ConfigDataBattleMapInfo has not data with key:{_1.ToString()}");
			_1?.Invoke(null);
			yield break;
		}
		LazyLoadConfigAssetInfo lazyLoadConfigAssetInfo = GetLazyLoadConfigAssetInfo("ConfigDataBattleMapInfo", text);
		if (lazyLoadConfigAssetInfo == null)
		{
			Debug.LogError($"ConfigDataBattleMapInfo error: configAsset with name: {text} not exist");
			_1?.Invoke(null);
			yield break;
		}
		bool? ret = null;
		switch (lazyLoadConfigAssetInfo.m_state)
		{
		case LazyLoadConfigAsssetState.Loaded:
			ret = true;
			break;
		case LazyLoadConfigAsssetState.Loadfailed:
			Debug.LogError("ConfigDataBattleMapInfo error: LazyLoadConfigAsssetState.Loadfailed");
			ret = false;
			break;
		case LazyLoadConfigAsssetState.Unload:
			LoadLazyLoadConfigDataAsset("ConfigDataBattleMapInfo", text);
			break;
		}
		while (!ret.HasValue)
		{
			yield return null;
		}
		if (ret == true)
		{
			ConfigDataBattleMapInfo configDataBattleMapInfo = GetConfigDataBattleMapInfo(_1);
			_1?.Invoke(configDataBattleMapInfo);
		}
		else
		{
			_1?.Invoke(null);
		}
	}

	public void LoadConfigDataBattleMapInfoSync(int _1)
	{
		string text = $"{m_loadPath}/MapData_{_1.ToString()}.bytes";
		TextAsset textAsset = ResourceManager.Instance.LoadAssetSync<TextAsset>(text);
		if (!(textAsset != null))
		{
			return;
		}
		TextAsset textAsset2 = textAsset;
		if (textAsset2 != null)
		{
			byte[] bytes = textAsset2.bytes;
			if (bytes == null)
			{
				Debug.LogError($"ClientConfigDataLoader InitLoadConfigDataWorker fail {text} = null");
			}
			DeserializFunc4ConfigDataBattleMapInfo(bytes, _1: false);
			if (ResourceManager.Instance != null)
			{
				ResourceManager.Instance.UnloadAsset(textAsset2);
			}
		}
		ResourceManager.Instance.UnloadAsset(textAsset);
	}

	public override bool OnLoadConfigDataAssetEnd(string _1, string _1, TextAsset _1, bool _1, bool _1 = true)
	{
		if (_1 == null || _1.bytes == null)
		{
			Debug.LogError($"ClientConfigDataLoader InitLoadConfigDataWorker fail {_1} = null");
			return ConfigDataAssetAllowNull;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(_1);
		Action<byte[], bool> deserializFunc4ConfigData = GetDeserializFunc4ConfigData("ConfigDataBattleMapInfo");
		if (deserializFunc4ConfigData != null)
		{
			deserializFunc4ConfigData(_1.bytes, _1);
		}
		else
		{
			Debug.LogWarning($"ConfigData: {fileNameWithoutExtension} has no DeserializFunc");
		}
		if (ResourceManager.Instance != null)
		{
			ResourceManager.Instance.UnloadAsset(_1);
		}
		return true;
	}

	public ConfigDataBattleMapInfo GetConfigDataBattleMapInfo(int _1)
	{
		if (!m_logicMapDatas.TryGetValue(_1, out var value))
		{
			LoadConfigDataBattleMapInfoSync(_1);
			if (m_logicMapDatas.ContainsKey(_1))
			{
				return m_logicMapDatas.get_Item(_1);
			}
			Debug.LogError("地图逻辑数据加载失败，ID: " + _1);
		}
		return value;
	}
}
