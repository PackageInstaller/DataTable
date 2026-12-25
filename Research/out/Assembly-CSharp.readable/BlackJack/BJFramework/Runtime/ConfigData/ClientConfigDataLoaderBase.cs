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

	public ClientConfigDataLoaderBase(string p1)
	{
	}

	public virtual bool StartInitializeFromAsset(Action<bool> p1, out int p2)
	{
		Debug.Log("ClientConfigDataLoaderBase.StartInitializeFromAsset");
		m_gameClientSetting = GameManager.Instance.GameClientSetting;
		int p3 = ((!IsUseMulitThreadOnInitLoadFromAssetEnd()) ? 1 : m_gameClientSetting.ConfigDataSetting.InitThreadCount);
		int initloadCountForSingleYield = m_gameClientSetting.ConfigDataSetting.InitloadCountForSingleYield;
		InitConfigClassName2AssetNames();
		InitDeserializFunc4ConfigData();
		m_lazyLoadConfigDataAssetPathDict = GetAllLazyLoadConfigDataAssetPath();
		HashSet<string> allInitLoadConfigDataAssetPath = GetAllInitLoadConfigDataAssetPath();
		p2 = allInitLoadConfigDataAssetPath.Count;
		InitLoadDataCount = allInitLoadConfigDataAssetPath.Count;
		if (allInitLoadConfigDataAssetPath.Count == 0)
		{
			p1(obj: true);
			return true;
		}
		GameManager.Instance.StartCorutine(InitLoadConfigData(allInitLoadConfigDataAssetPath, p3, initloadCountForSingleYield, p1));
		return true;
	}

	protected abstract void InitDeserializFunc4ConfigData();

	protected virtual void InitConfigClassName2AssetNames()
	{
	}

	protected IEnumerator InitLoadConfigData(HashSet<string> p1, int p2, int p3, Action<bool> p4)
	{
		List<string> luaExtTypeList = new List<string>();
		int workerRet = 0;
		if (p2 > 1)
		{
			List<Thread> workers = new List<Thread>(p2);
			for (int i = 0; i < p2; i++)
			{
				int id = i;
				Thread thread = new Thread(() =>
				{
					IEnumerator enumerator = InitLoadConfigDataWorker(p2, id, p1, p3, (bool flag) =>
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
			yield return InitLoadConfigDataWorker(1, 0, p1, p3, (bool flag) =>
			{
				if (!flag)
				{
					Interlocked.Exchange(ref workerRet, -1);
				}
			}, luaExtTypeList);
		}
		yield return InitLoadConfigDataWorker(1, 0, p1, p3, (bool flag) =>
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
		p4?.Invoke(workerRet == 0);
	}

	protected IEnumerator InitLoadConfigDataWorker(int p1, int p2, HashSet<string> p3, int p4, Action<bool> p5, List<string> p6 = null, List<string> p7 = null)
	{
		int assetCount = 0;
		bool inThreading = p1 > 1;
		DateTime loadOutTime = DateTime.Now.AddSeconds(0.5);
		foreach (string item in p3)
		{
			assetCount++;
			if (assetCount % (p2 + 1) != 0)
			{
				continue;
			}
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item);
			if ((p6 == null || !p6.Contains(fileNameWithoutExtension)) && (p7 == null || p7.Contains(fileNameWithoutExtension)))
			{
				TextAsset p8 = ResourceManager.Instance.LoadAssetSync<TextAsset>(item);
				if (!OnLoadConfigDataAssetEnd(fileNameWithoutExtension, item, p8, inThreading))
				{
					p5?.Invoke(obj: false);
					yield break;
				}
				if (loadOutTime < DateTime.Now)
				{
					loadOutTime = DateTime.Now.AddSeconds(0.5);
					yield return null;
				}
			}
		}
		p5?.Invoke(obj: true);
	}

	public virtual bool OnLoadConfigDataAssetEnd(string p1, string p2, TextAsset p3, bool p4, bool p5 = true)
	{
		if (p3 == null || p3.bytes == null)
		{
			Debug.LogError($"ClientConfigDataLoader InitLoadConfigDataWorker fail {p2} = null");
			return ConfigDataAssetAllowNull;
		}
		_ = $"{Path.GetFileNameWithoutExtension(p2).ToLower()}.bin";
		string classNameByAssetName = GetClassNameByAssetName(p1);
		Action<byte[], bool> deserializFunc4ConfigData = GetDeserializFunc4ConfigData(classNameByAssetName);
		if (deserializFunc4ConfigData != null)
		{
			deserializFunc4ConfigData(p3.bytes, p4);
		}
		else
		{
			Debug.LogWarning($"ConfigData: {p1} has no DeserializFunc");
		}
		if ((ResourceManager.Instance != null) & p5)
		{
			ResourceManager.Instance.UnloadAsset(p3);
		}
		return true;
	}

	protected IEnumerator InitLoadConfigDataForLuaDummyType(Action<bool> p1)
	{
		List<string> allInitLoadConfigDataTypeNameForLuaDummy = GetAllInitLoadConfigDataTypeNameForLuaDummy();
		if (allInitLoadConfigDataTypeNameForLuaDummy == null)
		{
			p1?.Invoke(obj: true);
			yield break;
		}
		foreach (string typeName in allInitLoadConfigDataTypeNameForLuaDummy)
		{
			string path = $"{m_gameClientSetting.ConfigDataSetting.GetConfigDataAssetTargetPath()}/{typeName}.asset";
			TextAsset configDataAsset = null;
			yield return ResourceManager.Instance.LoadAsset(path, (string text, TextAsset textAsset) =>
			{
				configDataAsset = textAsset;
			}, p3: false, p4: true);
			if (configDataAsset == null)
			{
				Debug.LogError($"ClientConfigDataLoader InitLoadConfigDataForLuaDummyType fail {path} = null");
				if (!ConfigDataAssetAllowNull)
				{
					p1?.Invoke(obj: false);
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
		p1?.Invoke(obj: true);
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

	public virtual bool LoadLazyLoadConfigDataAsset(string p1, string p2)
	{
		LazyLoadConfigAssetInfo lazyLoadConfigAssetInfo = GetLazyLoadConfigAssetInfo(p1, p2);
		if (lazyLoadConfigAssetInfo == null)
		{
			Debug.LogError($"LoadLazyLoadConfigDataAsset error: can't find configData:{p1} fileName:{p2} AssetInfo!");
			return false;
		}
		if (lazyLoadConfigAssetInfo.m_state == LazyLoadConfigAsssetState.Loaded)
		{
			return true;
		}
		if (lazyLoadConfigAssetInfo.m_state == LazyLoadConfigAsssetState.Loadfailed)
		{
			Debug.LogError($"LoadLazyLoadConfigDataAsset error: configData:{p1} fileName:{p2} load failed");
			return false;
		}
		if (ResourceManager.Instance == null)
		{
			UnityEngine.Debug.LogError("ResourceManager.Instance==null");
		}
		TextAsset textAsset = ResourceManager.Instance.LoadAssetSync<TextAsset>(p2);
		if (textAsset != null && OnLoadConfigDataAssetEnd(p1, p2, textAsset, p4: false))
		{
			lazyLoadConfigAssetInfo.m_state = LazyLoadConfigAsssetState.Loaded;
			return true;
		}
		lazyLoadConfigAssetInfo.m_state = LazyLoadConfigAsssetState.Loadfailed;
		return false;
	}

	public virtual string GetLazyLoadConfigAssetNameByKey(string p1, string p2, int p3)
	{
		return "";
	}

	public virtual List<string> GetLazyLoadConfigAssetNameListByConfigDataName(string p1, string p2)
	{
		return new List<string>();
	}

	public string GetConfigDataPath()
	{
		return m_gameClientSetting.ConfigDataSetting.GetConfigDataAssetTargetPath();
	}

	protected Action<byte[], bool> GetDeserializFunc4ConfigData(string p1)
	{
		if (m_deserializFuncDict.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	protected virtual Dictionary<string, List<LazyLoadConfigAssetInfo>> GetAllLazyLoadConfigDataAssetPath()
	{
		return new Dictionary<string, List<LazyLoadConfigAssetInfo>>();
	}

	public LazyLoadConfigAssetInfo GetLazyLoadConfigAssetInfo(string p1, string p2)
	{
		if (!m_lazyLoadConfigDataAssetPathDict.TryGetValue(p1, out var value))
		{
			Debug.LogError($"GetLazyLoadConfigAssetInfo error: no configData with name: {p1}");
			return null;
		}
		foreach (LazyLoadConfigAssetInfo item in value)
		{
			if (p2 == item.m_configAssetName)
			{
				return item;
			}
		}
		LazyLoadConfigAssetInfo lazyLoadConfigAssetInfo = new LazyLoadConfigAssetInfo
		{
			m_configAssetName = p2,
			m_state = LazyLoadConfigAsssetState.Unload
		};
		value.Add(lazyLoadConfigAssetInfo);
		Debug.LogWarning($"GetLazyLoadConfigAssetInfo error: not find configAsset:{p2} for configData:{p1}");
		return lazyLoadConfigAssetInfo;
	}

	public List<string> GetAssetNamesByClassName(string p1)
	{
		if (m_className2AssetName.TryGetValue(p1, out var value))
		{
			return value;
		}
		return new List<string>();
	}

	public string GetClassNameByAssetName(string p1)
	{
		if (p1.Contains("_"))
		{
			string[] array = p1.Split('_');
			if (array.Length > 1 && int.TryParse(array.Last(), out var _))
			{
				int length = p1.LastIndexOf('_');
				return p1.Substring(0, length);
			}
		}
		return p1;
	}

	protected MemoryStream AllocStream4Deserialize(int p1)
	{
		throw new NotImplementedException();
	}
}
