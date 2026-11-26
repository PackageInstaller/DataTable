using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class ResourceTogetherWrapper<T> : IDisposable where T : UnityEngine.Object
{
	public struct ResourceInfo(int index)
	{
		public int index = index;

		public int refCount = 0;
	}

	private string m_dataPath;

	private ResourceTogetherData m_data;

	private AssetOperation m_dataHandle;

	private Dictionary<string, ResourceInfo> m_resources;

	private Dictionary<T, string> m_resourceToKey;

	public ResourceTogetherWrapper(string dataPath)
	{
		if (string.IsNullOrEmpty(dataPath))
		{
			throw new ArgumentException("dataPath cannot be null or empty", "dataPath");
		}
		m_dataPath = dataPath;
		m_resources = new Dictionary<string, ResourceInfo>();
		m_resourceToKey = new Dictionary<T, string>();
	}

	private bool EnsureDataLoaded()
	{
		if (m_data != null)
		{
			return true;
		}
		try
		{
			m_dataHandle = AssetManager.Instance.LoadAssetSync<ResourceTogetherData>(m_dataPath, EAssetOperationModule.World);
			if (!m_dataHandle.Success)
			{
				MJLog.LogError("Failed to load ResourceTogetherData: {0}", m_dataPath);
				return false;
			}
			m_data = m_dataHandle.GetAsset<ResourceTogetherData>();
			BuildIndexCache();
			return true;
		}
		catch (Exception ex)
		{
			MJLog.LogError("Exception when loading ResourceTogetherData {0}: {1}", m_dataPath, ex.Message);
			m_dataHandle.Dispose();
			return false;
		}
	}

	private void BuildIndexCache()
	{
		if (m_data.keys != null && m_data.values != null)
		{
			int num = m_data.keys.Length;
			for (int i = 0; i < num; i++)
			{
				m_resources.set_Item(m_data.keys[i], new ResourceInfo(i));
			}
		}
	}

	public T Load(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return null;
		}
		if (!EnsureDataLoaded())
		{
			return null;
		}
		if (m_resources.TryGetValue(key, out var value))
		{
			T val = m_data.values[value.index] as T;
			if (val != null)
			{
				value.refCount++;
				m_resources.set_Item(key, value);
				m_resourceToKey.set_Item(val, key);
				return val;
			}
		}
		return null;
	}

	public void Unload(string key, bool autoRelease = true)
	{
		if (string.IsNullOrEmpty(key) || !m_resources.TryGetValue(key, out var value))
		{
			return;
		}
		value.refCount--;
		if (value.refCount <= 0)
		{
			m_resources.Remove(key);
			if (m_data != null && value.index < m_data.values.Length)
			{
				T val = m_data.values[value.index] as T;
				if (val != null)
				{
					m_resourceToKey.Remove(val);
				}
			}
		}
		else
		{
			m_resources.set_Item(key, value);
		}
		if (autoRelease && m_resources.Count == 0)
		{
			Dispose();
		}
	}

	public void Unload(T resource, bool autoRelease = true)
	{
		if (!(resource == null) && m_resourceToKey.TryGetValue(resource, out var value))
		{
			Unload(value, autoRelease);
		}
	}

	public bool ContainsResource(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		if (!EnsureDataLoaded())
		{
			return false;
		}
		return m_resources.ContainsKey(key);
	}

	public void Dispose()
	{
		m_resources?.Clear();
		m_resourceToKey?.Clear();
		m_data = null;
		ReleaseData();
	}

	private void ReleaseData()
	{
		m_dataHandle.Dispose();
	}
}
