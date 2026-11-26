using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Home;

public class HomeModule_Pool : BaseHomeModule
{
	private Dictionary<string, HomeResPoolData> m_ResPools = new Dictionary<string, HomeResPoolData>();

	private Dictionary<int, string> m_InstanceToPath = new Dictionary<int, string>();

	private Dictionary<uint, string> m_AsyncLoadingRecords = new Dictionary<uint, string>();

	protected override string MODULE_NAME => "Pool";

	protected override void OnInitialize()
	{
	}

	protected override void OnInitHomeScene()
	{
	}

	protected override void OnEnterHomeScene()
	{
	}

	protected override void OnExitHomeScene()
	{
		OnDispose();
	}

	protected override void OnUpdate(float deltaTime)
	{
		_ = InHomeScene;
	}

	protected override void OnDispose()
	{
		ClearAllPools();
	}

	public void GetResFromPool(string resPath, Transform parent, Action<GameObject> onComplete, LoadPriority priority = LoadPriority.Low)
	{
		if (string.IsNullOrEmpty(resPath))
		{
			onComplete?.Invoke(null);
			return;
		}
		if (!m_ResPools.TryGetValue(resPath, out var poolData))
		{
			poolData = new HomeResPoolData(resPath);
			m_ResPools.set_Item(resPath, poolData);
		}
		if (poolData.AvailablePool.Count > 0)
		{
			GameObject gameObject = poolData.AvailablePool.Dequeue();
			if (gameObject != null)
			{
				gameObject.transform.SetParent(parent, worldPositionStays: false);
				gameObject.transform.Reset();
				gameObject.SetActive(value: true);
				poolData.InUseSet.Add(gameObject);
				onComplete?.Invoke(gameObject);
				return;
			}
		}
		uint key = PrefabManager.Instance.InstantiateAsync(resPath, EAssetOperationModule.Home, (uint id, GameObject obj) =>
		{
			if (!m_AsyncLoadingRecords.ContainsKey(id))
			{
				PrefabManager.Instance.Destroy(id);
			}
			else
			{
				m_AsyncLoadingRecords.Remove(id);
				if (obj == null)
				{
					MJLog.LogError("HomeModule_Pool: 加载资源失败 {0}", resPath, ELogModule.Home);
					onComplete?.Invoke(null);
				}
				else
				{
					obj.transform.SetParent(parent, worldPositionStays: false);
					obj.transform.Reset();
					obj.SetActive(value: true);
					poolData.InUseSet.Add(obj);
					int instanceID = obj.GetInstanceID();
					m_InstanceToPath.set_Item(instanceID, resPath);
					onComplete?.Invoke(obj);
				}
			}
		}, parent, priority);
		m_AsyncLoadingRecords.set_Item(key, resPath);
	}

	public void ReturnResToPool(GameObject resObj)
	{
		if (resObj == null)
		{
			return;
		}
		int instanceID = resObj.GetInstanceID();
		if (!m_InstanceToPath.TryGetValue(instanceID, out var value))
		{
			PrefabManager.Instance.Destroy(resObj);
			return;
		}
		if (!m_ResPools.TryGetValue(value, out var value2))
		{
			m_InstanceToPath.Remove(instanceID);
			PrefabManager.Instance.Destroy(resObj);
			return;
		}
		value2.InUseSet.Remove(resObj);
		if (value2.AvailablePool.Count >= value2.MaxPoolSize)
		{
			m_InstanceToPath.Remove(instanceID);
			PrefabManager.Instance.Destroy(resObj);
		}
		else
		{
			resObj.transform.SetParent(AzurWorld.HomeMgr.PoolNode, worldPositionStays: false);
			value2.AvailablePool.Enqueue(resObj);
		}
	}

	public void DestroyRes(GameObject resObj)
	{
		if (!(resObj == null))
		{
			int instanceID = resObj.GetInstanceID();
			if (m_InstanceToPath.Remove(instanceID, out var value) && m_ResPools.TryGetValue(value, out var value2))
			{
				value2.InUseSet.Remove(resObj);
			}
			PrefabManager.Instance.Destroy(resObj);
		}
	}

	public void ClearPool(string resPath)
	{
		if (!m_ResPools.TryGetValue(resPath, out var value))
		{
			return;
		}
		while (value.AvailablePool.Count > 0)
		{
			GameObject gameObject = value.AvailablePool.Dequeue();
			if (!(gameObject == null))
			{
				int instanceID = gameObject.GetInstanceID();
				m_InstanceToPath.Remove(instanceID);
				PrefabManager.Instance.Destroy(gameObject);
			}
		}
		foreach (GameObject item in value.InUseSet)
		{
			if (!(item == null))
			{
				int instanceID2 = item.GetInstanceID();
				m_InstanceToPath.Remove(instanceID2);
				PrefabManager.Instance.Destroy(item);
			}
		}
		value.InUseSet.Clear();
		m_ResPools.Remove(resPath);
	}

	public void ClearAllPools()
	{
		foreach (KeyValuePair<uint, string> asyncLoadingRecord in m_AsyncLoadingRecords)
		{
			PrefabManager.Instance.Destroy(asyncLoadingRecord.Key);
		}
		m_AsyncLoadingRecords.Clear();
		foreach (KeyValuePair<string, HomeResPoolData> resPool in m_ResPools)
		{
			HomeResPoolData value = resPool.Value;
			while (value.AvailablePool.Count > 0)
			{
				GameObject gameObject = value.AvailablePool.Dequeue();
				if (gameObject != null)
				{
					PrefabManager.Instance.Destroy(gameObject);
				}
			}
			foreach (GameObject item in value.InUseSet)
			{
				if (item != null)
				{
					PrefabManager.Instance.Destroy(item);
				}
			}
			value.InUseSet.Clear();
		}
		m_ResPools.Clear();
		m_InstanceToPath.Clear();
	}

	public string GetPoolStats()
	{
		string text = "HomeModule_Pool 对象池统计:\n";
		foreach (KeyValuePair<string, HomeResPoolData> resPool in m_ResPools)
		{
			HomeResPoolData value = resPool.Value;
			text = text + "  路径: " + resPool.Key + "\n";
			text += $"    可用: {value.AvailablePool.Count}, 使用中: {value.InUseSet.Count}, 容量上限: {value.MaxPoolSize}\n";
		}
		return text;
	}
}
