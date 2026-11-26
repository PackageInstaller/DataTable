using System;
using System.Collections.Generic;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class SourceWrap<T> where T : UnityEngine.Object
{
	private List<KeyValuePair<WrapData<T>, string>> m_suspendList = new List<KeyValuePair<WrapData<T>, string>>();

	private Dictionary<int, WrapData<T>> m_dics = new Dictionary<int, WrapData<T>>();

	private Action<string, EPriority, Action<AssetHandle, AssetHandle>> m_loadHandle;

	private List<int> m_list = new List<int>();

	private const float m_waitTime = 60f;

	private WrapDataPool<T> m_pool;

	public void Initialize(Action<string, EPriority, Action<AssetHandle, AssetHandle>> loadHandle, int initialCapacity)
	{
		m_loadHandle = loadHandle;
		m_suspendList.Clear();
		m_pool = new WrapDataPool<T>(initialCapacity);
	}

	public void SetLoadReady()
	{
		foreach (KeyValuePair<WrapData<T>, string> suspend in m_suspendList)
		{
			suspend.Key.Init(suspend.Value, m_loadHandle);
		}
		m_suspendList.Clear();
	}

	public WrapData<T> Get(string filePath, int sourceId, EPriority priority = EPriority.DontCare)
	{
		if (m_dics.TryGetValue(sourceId, out var value))
		{
			return value;
		}
		value = m_pool.Get(priority);
		m_dics.Add(sourceId, value);
		if (WorldSource.isLoadReady || priority <= EPriority.BeforeLoaded)
		{
			value.Init(filePath, m_loadHandle);
		}
		else
		{
			m_suspendList.Add(new KeyValuePair<WrapData<T>, string>(value, filePath));
		}
		return value;
	}

	public bool TryGet(int sourceId, out WrapData<T> wrap)
	{
		if (m_dics.TryGetValue(sourceId, out wrap))
		{
			return true;
		}
		return false;
	}

	public void Update()
	{
		foreach (KeyValuePair<int, WrapData<T>> dic in m_dics)
		{
			if (dic.Value.CanDestroy())
			{
				m_list.Add(dic.Key);
			}
		}
		for (int i = 0; i < m_list.Count; i++)
		{
			int key = m_list.get_Item(i);
			WrapData<T> wrapData = m_dics.get_Item(key);
			wrapData.Destroy();
			m_dics.Remove(key);
			m_pool.Release(wrapData);
		}
		m_list.Clear();
	}

	public void Dispose()
	{
		foreach (KeyValuePair<int, WrapData<T>> dic in m_dics)
		{
			m_list.Add(dic.Key);
		}
		for (int i = 0; i < m_list.Count; i++)
		{
			int key = m_list.get_Item(i);
			WrapData<T> wrapData = m_dics.get_Item(key);
			wrapData.Destroy();
			m_pool.Release(wrapData);
		}
		m_list.Clear();
		m_dics.Clear();
		m_pool?.Dispose();
	}
}
