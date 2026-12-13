using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.ConfigData;

public abstract class ClientConfigDataLoaderBase
{
	public enum LazyLoadConfigAsssetState
	{
		Unload,
		Loading,
		Loaded,
		Loadfailed
	}

	public class LazyLoadConfigAssetInfo
	{
		public string m_configAssetName;

		public LazyLoadConfigAsssetState m_state;
	}

	protected GameClientSetting m_gameClientSetting;

	protected Dictionary<string, Action<byte[], bool>> m_deserializFuncDict = new Dictionary<string, Action<byte[], bool>>();

	protected Dictionary<string, string> m_assetMD5Dict = new Dictionary<string, string>();

	private Dictionary<string, List<LazyLoadConfigAssetInfo>> m_lazyLoadConfigDataAssetPathDict;

	protected Dictionary<string, List<string>> m_className2AssetName = new Dictionary<string, List<string>>();

	protected const float LoadAssetSizeLimitBeforeGC = 2097152f;

	public bool ConfigDataAssetAllowNull { get; set; }

	public Dictionary<string, string> ConfigDataMD5Dict => m_assetMD5Dict;

	public int InitLoadDataCount { get; private set; }

	public int CurrLoadedDataCount { get; private set; }

	public ClientConfigDataLoaderBase(string _1)
	{
	}

	public virtual bool StartInitializeFromAsset(Action<bool> _1, out int _1)
	{
		Debug.Log("ClientConfigDataLoaderBase.StartInitializeFromAsset");
		m_gameClientSetting = GameManager.Instance.GameClientSetting;
		int num = ((!IsUseMulitThreadOnInitLoadFromAssetEnd()) ? 1 : m_gameClientSetting.ConfigDataSetting.InitThreadCount);
		int initloadCountForSingleYield = m_gameClientSetting.ConfigDataSetting.InitloadCountForSingleYield;
		InitConfigClassName2AssetNames();
		InitDeserializFunc4ConfigData();
		m_lazyLoadConfigDataAssetPathDict = GetAllLazyLoadConfigDataAssetPath();
		HashSet<string> allInitLoadConfigDataAssetPath = GetAllInitLoadConfigDataAssetPath();
		_1 = allInitLoadConfigDataAssetPath.Count;
		InitLoadDataCount = allInitLoadConfigDataAssetPath.Count;
		if (allInitLoadConfigDataAssetPath.Count == 0)
		{
			_1(obj: true);
			return true;
		}
		GameManager.Instance.StartCorutine(InitLoadConfigData(allInitLoadConfigDataAssetPath, num, initloadCountForSingleYield, _1));
		return true;
	}

	protected abstract void InitDeserializFunc4ConfigData();

	protected virtual void InitConfigClassName2AssetNames()
	{
	}

	protected IEnumerator InitLoadConfigData(HashSet<string> _1, int _1, int _1, Action<bool> _1)
	{
		List<string> luaExtTypeList = new List<string>();
		int workerRet = 0;
		if (_1 > 1)
		{
			List<Thread> workers = new List<Thread>(_1);
			for (int i = 0; i < _1; i++)
			{
				int id = i;
				Thread thread = new Thread(() =>
				{
					IEnumerator enumerator = InitLoadConfigDataWorker(_1, id, _1, _1, (bool flag) =>
					{
						if (!flag)
						{
							Interlocked.Exchange(ref workerRet, -1);
						}
					}, luaExtTypeList);
					while (enumerator.MoveNext())
					{
					}
				});
				workers.Add(thread);
				thread.Start();
			}
			while (workers.Find((Thread thread2) => thread2.IsAlive) != null)
			{
				yield return null;
			}
		}
		else
		{
			yield return InitLoadConfigDataWorker(1, 0, _1, _1, (bool flag) =>
			{
				if (!flag)
				{
					Interlocked.Exchange(ref workerRet, -1);
				}
			}, luaExtTypeList);
		}
		yield return InitLoadConfigDataWorker(1, 0, _1, _1, (bool flag) =>
		{
			if (!flag)
			{
				Interlocked.Exchange(ref workerRet, -1);
			}
		}, null, luaExtTypeList);
		yield return InitLoadConfigDataForLuaDummyType((bool flag) =>
		{
			if (!flag)
			{
				Interlocked.Exchange(ref workerRet, -1);
			}
		});
		_1?.Invoke(workerRet == 0);
	}

	protected IEnumerator InitLoadConfigDataWorker(int _1, int _1, HashSet<string> _1, int _1, Action<bool> _1, List<string> _1 = null, List<string> _1 = null)
	{
		int assetCount = 0;
		bool inThreading = _1 > 1;
		DateTime loadOutTime = DateTime.Now.AddSeconds(0.5);
		foreach (string item in _1)
		{
			assetCount++;
			if (assetCount % (_1 + 1) != 0)
			{
				continue;
			}
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item);
			if ((_1 == null || !_1.Contains(fileNameWithoutExtension)) && (_1 == null || _1.Contains(fileNameWithoutExtension)))
			{
				TextAsset textAsset = ResourceManager.Instance.LoadAssetSync<TextAsset>(item);
				if (!OnLoadConfigDataAssetEnd(fileNameWithoutExtension, item, textAsset, inThreading))
				{
					_1?.Invoke(obj: false);
					yield break;
				}
				if (loadOutTime < DateTime.Now)
				{
					loadOutTime = DateTime.Now.AddSeconds(0.5);
					yield return null;
				}
			}
		}
		_1?.Invoke(obj: true);
	}

	public virtual bool OnLoadConfigDataAssetEnd(string _1, string _1, TextAsset _1, bool _1, bool _1 = true)
	{
		if (_1 == null || _1.bytes == null)
		{
			Debug.LogError($"ClientConfigDataLoader InitLoadConfigDataWorker fail {_1} = null");
			return ConfigDataAssetAllowNull;
		}
		_ = $"{Path.GetFileNameWithoutExtension(_1).ToLower()}.bin";
		string classNameByAssetName = GetClassNameByAssetName(_1);
		Action<byte[], bool> deserializFunc4ConfigData = GetDeserializFunc4ConfigData(classNameByAssetName);
		if (deserializFunc4ConfigData != null)
		{
			deserializFunc4ConfigData(_1.bytes, _1);
		}
		else
		{
			Debug.LogWarning($"ConfigData: {_1} has no DeserializFunc");
		}
		if ((ResourceManager.Instance != null) & _1)
		{
			ResourceManager.Instance.UnloadAsset(_1);
		}
		return true;
	}

	protected IEnumerator InitLoadConfigDataForLuaDummyType(Action<bool> _1)
	{
		List<string> allInitLoadConfigDataTypeNameForLuaDummy = GetAllInitLoadConfigDataTypeNameForLuaDummy();
		if (allInitLoadConfigDataTypeNameForLuaDummy == null)
		{
			_1?.Invoke(obj: true);
			yield break;
		}
		foreach (string typeName in allInitLoadConfigDataTypeNameForLuaDummy)
		{
			string path = $"{m_gameClientSetting.ConfigDataSetting.GetConfigDataAssetTargetPath()}/{typeName}.asset";
			TextAsset configDataAsset = null;
			yield return ResourceManager.Instance.LoadAsset(path, (string text, TextAsset textAsset) =>
			{
				configDataAsset = textAsset;
			}, false, true);
			if (configDataAsset == null)
			{
				Debug.LogError($"ClientConfigDataLoader InitLoadConfigDataForLuaDummyType fail {path} = null");
				if (!ConfigDataAssetAllowNull)
				{
					_1?.Invoke(obj: false);
					yield break;
				}
			}
			else if (configDataAsset.bytes == null)
			{
				Debug.LogError("InitLoadConfigDataForLuaDummyType fail {0}, asset file has no data", typeName);
			}
			else
			{
				ResourceManager.Instance.UnloadAsset(configDataAsset);
			}
		}
		_1?.Invoke(obj: true);
	}

	protected virtual List<string> GetAllInitLoadConfigDataTypeNameForLuaDummy()
	{
		return null;
	}

	protected bool IsUseMulitThreadOnInitLoadFromAssetEnd()
	{
		if (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.WindowsEditor)
		{
			return Application.platform == RuntimePlatform.WindowsPlayer;
		}
		return true;
	}

	protected abstract HashSet<string> GetAllInitLoadConfigDataAssetPath();

	public virtual bool LoadLazyLoadConfigDataAsset(string _1, string _1)
	{
		LazyLoadConfigAssetInfo lazyLoadConfigAssetInfo = GetLazyLoadConfigAssetInfo(_1, _1);
		if (lazyLoadConfigAssetInfo == null)
		{
			Debug.LogError($"LoadLazyLoadConfigDataAsset error: can't find configData:{_1} fileName:{_1} AssetInfo!");
			return false;
		}
		if (lazyLoadConfigAssetInfo.m_state == LazyLoadConfigAsssetState.Loaded)
		{
			return true;
		}
		if (lazyLoadConfigAssetInfo.m_state == LazyLoadConfigAsssetState.Loadfailed)
		{
			Debug.LogError($"LoadLazyLoadConfigDataAsset error: configData:{_1} fileName:{_1} load failed");
			return false;
		}
		if (ResourceManager.Instance == null)
		{
			UnityEngine.Debug.LogError("ResourceManager.Instance==null");
		}
		TextAsset textAsset = ResourceManager.Instance.LoadAssetSync<TextAsset>(_1);
		if (textAsset != null && OnLoadConfigDataAssetEnd(_1, _1, textAsset, false, true))
		{
			lazyLoadConfigAssetInfo.m_state = LazyLoadConfigAsssetState.Loaded;
			return true;
		}
		lazyLoadConfigAssetInfo.m_state = LazyLoadConfigAsssetState.Loadfailed;
		return false;
	}

	public virtual string GetLazyLoadConfigAssetNameByKey(string _1, string _1, int _1)
	{
		return "";
	}

	public virtual List<string> GetLazyLoadConfigAssetNameListByConfigDataName(string _1, string _1)
	{
		return new List<string>();
	}

	public string GetConfigDataPath()
	{
		return m_gameClientSetting.ConfigDataSetting.GetConfigDataAssetTargetPath();
	}

	protected Action<byte[], bool> GetDeserializFunc4ConfigData(string _1)
	{
		if (m_deserializFuncDict.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	protected virtual Dictionary<string, List<LazyLoadConfigAssetInfo>> GetAllLazyLoadConfigDataAssetPath()
	{
		return new Dictionary<string, List<LazyLoadConfigAssetInfo>>();
	}

	public LazyLoadConfigAssetInfo GetLazyLoadConfigAssetInfo(string _1, string _1)
	{
		if (!m_lazyLoadConfigDataAssetPathDict.TryGetValue(_1, out var value))
		{
			Debug.LogError($"GetLazyLoadConfigAssetInfo error: no configData with name: {_1}");
			return null;
		}
		foreach (LazyLoadConfigAssetInfo item in value)
		{
			if (_1 == item.m_configAssetName)
			{
				return item;
			}
		}
		LazyLoadConfigAssetInfo lazyLoadConfigAssetInfo = new LazyLoadConfigAssetInfo
		{
			m_configAssetName = _1,
			m_state = LazyLoadConfigAsssetState.Unload
		};
		value.Add(lazyLoadConfigAssetInfo);
		Debug.LogWarning($"GetLazyLoadConfigAssetInfo error: not find configAsset:{_1} for configData:{_1}");
		return lazyLoadConfigAssetInfo;
	}

	public List<string> GetAssetNamesByClassName(string _1)
	{
		if (m_className2AssetName.TryGetValue(_1, out var value))
		{
			return value;
		}
		return new List<string>();
	}

	public string GetClassNameByAssetName(string _1)
	{
		if (_1.Contains("_"))
		{
			string[] array = _1.Split('_');
			if (array.Length > 1 && int.TryParse(array.Last(), out var _))
			{
				int length = _1.LastIndexOf('_');
				return _1.Substring(0, length);
			}
		}
		return _1;
	}

	protected MemoryStream AllocStream4Deserialize(int _1)
	{
		throw new NotImplementedException();
	}
}
