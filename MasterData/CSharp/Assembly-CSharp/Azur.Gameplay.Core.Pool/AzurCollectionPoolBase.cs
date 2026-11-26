using System;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace Azur.Gameplay.Core.Pool;

public abstract class AzurCollectionPoolBase<TCollection, TItem, TDerived> : IManagedPool where TCollection : class, ICollection<TItem>, new() where TDerived : AzurCollectionPoolBase<TCollection, TItem, TDerived>
{
	protected static TDerived m_Instance;

	private static readonly object _initLock = new object();

	internal readonly ObjectPool<TCollection> s_Pool;

	internal PoolSetting m_Setting;

	protected readonly Type m_CacheType;

	protected readonly int m_CacheTypeHash;

	protected float m_NextCheckTime;

	protected int m_Frequency;

	public int Count => s_Pool.CountInactive;

	internal bool HighFrequency => m_Frequency >= 10;

	protected AzurCollectionPoolBase(PoolSetting setting)
	{
		UpdateSetting(setting);
		s_Pool = new ObjectPool<TCollection>(() => new TCollection(), null, (TCollection l) =>
		{
			l?.Clear();
		});
		m_CacheType = GetType();
		m_CacheTypeHash = m_CacheType.GetHashCode();
	}

	public void UpdateSetting(PoolSetting setting = default(PoolSetting))
	{
		if (setting.Equals(default(PoolSetting)))
		{
			setting.maxCacheCount = 20;
			setting.minKeepCount = 10;
			setting.releaseInternal = 30f;
		}
		m_Setting = setting;
	}

	protected abstract void OnReleaseAll();

	protected abstract void OnAutoCheck(float time);

	protected abstract void OnSet2MinCount(float time);

	void IManagedPool.AutoCheck(float time)
	{
		OnAutoCheck(time);
	}

	void IManagedPool.Set2MinCount(float time)
	{
		OnSet2MinCount(time);
	}

	void IManagedPool.ReleaseAll()
	{
		OnReleaseAll();
	}

	int IManagedPool.GetCacheTypeHash()
	{
		return m_CacheTypeHash;
	}

	protected void UpdateFrequency(bool add)
	{
		bool highFrequency = HighFrequency;
		if (add)
		{
			m_Frequency++;
			if (!highFrequency)
			{
				_ = HighFrequency;
			}
			return;
		}
		m_Frequency--;
		if (highFrequency)
		{
			_ = HighFrequency;
		}
		if (m_Frequency < 0)
		{
			m_Frequency = 0;
		}
	}
}
