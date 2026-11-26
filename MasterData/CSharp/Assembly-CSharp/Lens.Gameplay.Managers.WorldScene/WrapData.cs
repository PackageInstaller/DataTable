using System;
using Lens.Framework.Tools.Stats;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class WrapData<T> where T : UnityEngine.Object
{
	private int m_refCount;

	private T m_value;

	private AssetHandle m_resourceHandle;

	public float lastFreeTime = -1f;

	public EPriority priority;

	public uint version;

	public WrapData(EPriority _priority)
	{
		priority = _priority;
	}

	public void Init(string filePath, Action<string, EPriority, Action<AssetHandle, AssetHandle>> callback)
	{
		uint startLoadVersion = version;
		callback?.Invoke(filePath, priority, (AssetHandle h, AssetHandle o) =>
		{
			OnResourceLoaded(h, o, startLoadVersion);
		});
	}

	private void OnResourceLoaded(AssetHandle h, AssetHandle o, uint startLoadVersion)
	{
		if (startLoadVersion != version)
		{
			h?.Release();
			return;
		}
		m_value = o.GetAssetObject<T>();
		m_resourceHandle = h;
		if (m_value != null && StatsManager.Enable)
		{
			StatsManager.Collect(m_value);
		}
	}

	public void AddRef()
	{
		m_refCount++;
		lastFreeTime = -1f;
	}

	public void RemoveRef()
	{
		m_refCount--;
		if (m_refCount <= 0)
		{
			lastFreeTime = Time.time;
		}
	}

	public T GetValue()
	{
		return m_value;
	}

	public R GetValue<R>() where R : T
	{
		return m_value as R;
	}

	public bool IsNull()
	{
		return m_value == null;
	}

	public bool CanDestroy()
	{
		return m_refCount <= 0;
	}

	public void Destroy()
	{
		if (m_value != null)
		{
			StatsManager.UnRegister(m_value);
			m_value = null;
			m_resourceHandle?.Release();
		}
	}

	public void Reset()
	{
		m_refCount = 0;
		m_value = null;
		m_resourceHandle = null;
		lastFreeTime = -1f;
		priority = EPriority.DontCare;
		version++;
	}
}
