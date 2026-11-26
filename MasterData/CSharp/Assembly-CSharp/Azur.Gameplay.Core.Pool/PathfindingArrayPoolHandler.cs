using System;
using System.Collections.Generic;
using Pathfinding.Pooling;

namespace Azur.Gameplay.Core.Pool;

public class PathfindingArrayPoolHandler<T> : IManagedPool
{
	private static object m_Lock = new object();

	private static PathfindingArrayPoolHandler<T> m_Instance;

	internal PoolSetting m_Setting;

	private readonly Type m_CacheType;

	private readonly int m_CacheTypeHash;

	private float m_NextCheckTime;

	public static PathfindingArrayPoolHandler<T> Instance
	{
		get
		{
			if (m_Instance != null)
			{
				return m_Instance;
			}
			lock (m_Lock)
			{
				if (m_Instance == null)
				{
					m_Instance = new PathfindingArrayPoolHandler<T>(default);
					PoolManager.Instance?.AddCommonPool(m_Instance);
				}
			}
			return m_Instance;
		}
	}

	private Stack<T[]>[] m_Pool => ArrayPool<T>.Pool;

	private Stack<T[]>[] m_ExactPool => ArrayPool<T>.ExactPool;

	private int[] m_PoolGetTimes => ArrayPool<T>.PoolGetTimes;

	private int[] m_ExactPoolGetTimes => ArrayPool<T>.ExactPoolGetTimes;

	protected PathfindingArrayPoolHandler(PoolSetting setting)
	{
		UpdateSetting(setting);
		m_CacheType = typeof(T[]);
		m_CacheTypeHash = m_CacheType.GetHashCode();
	}

	public void UpdateSetting(PoolSetting setting = default(PoolSetting))
	{
		if (setting.Equals(default(PoolSetting)))
		{
			setting.maxCacheCount = 50;
			setting.minKeepCount = 10;
			setting.releaseInternal = 30f;
		}
		m_Setting = setting;
	}

	public T[] Get(int minLength)
	{
		return ArrayPool<T>.ClaimWithExactLength(minLength);
	}

	public T[] GetWithExactLength(int length)
	{
		return ArrayPool<T>.ClaimWithExactLength(length);
	}

	public void Recycle(ref T[] array)
	{
		ArrayPool<T>.Release(ref array, allowNonPowerOfTwo: true);
	}

	void IManagedPool.AutoCheck(float time)
	{
		if (time < m_NextCheckTime)
		{
			return;
		}
		lock (m_Pool)
		{
			int maxCacheCount = m_Setting.maxCacheCount;
			for (int i = 0; i < m_Pool.Length; i++)
			{
				int poolGetTime = m_PoolGetTimes[i];
				m_PoolGetTimes[i] = 0;
				if (m_Pool[i] != null)
				{
					CacheHealth poolHealth = GetPoolHealth(m_Pool[i], poolGetTime, maxCacheCount);
					CheckSinglePool(m_Pool[i], poolHealth);
				}
			}
			for (int j = 0; j < m_ExactPool.Length; j++)
			{
				int poolGetTime2 = m_ExactPoolGetTimes[j];
				m_ExactPoolGetTimes[j] = 0;
				if (m_ExactPool[j] != null)
				{
					CacheHealth poolHealth2 = GetPoolHealth(m_ExactPool[j], poolGetTime2, maxCacheCount);
					CheckSinglePool(m_ExactPool[j], poolHealth2);
				}
			}
		}
		m_NextCheckTime = time + m_Setting.releaseInternal;
	}

	int IManagedPool.GetCacheTypeHash()
	{
		return m_CacheTypeHash;
	}

	void IManagedPool.ReleaseAll()
	{
		lock (m_Pool)
		{
			for (int i = 0; i < m_Pool.Length; i++)
			{
				((Stack<T[][]>)(object)m_Pool[i])?.Clear();
				m_PoolGetTimes[i] = 0;
			}
			for (int j = 0; j < m_ExactPool.Length; j++)
			{
				((Stack<T[][]>)(object)m_ExactPool[j])?.Clear();
				m_ExactPoolGetTimes[j] = 0;
			}
		}
	}

	void IManagedPool.Set2MinCount(float time)
	{
		for (int i = 0; i < m_Pool.Length; i++)
		{
			CheckSinglePool(m_Pool[i], CacheHealth.Bad);
			m_PoolGetTimes[i] = 0;
		}
		for (int j = 0; j < m_ExactPool.Length; j++)
		{
			CheckSinglePool(m_ExactPool[j], CacheHealth.Bad);
			m_ExactPoolGetTimes[j] = 0;
		}
		m_NextCheckTime = time + m_Setting.releaseInternal;
	}

	private CacheHealth GetPoolHealth(Stack<T[]> pool, int poolGetTime, int capacity)
	{
		int count = ((Stack<T[][]>)(object)pool).Count;
		if (((Stack<T[][]>)(object)pool).Count < poolGetTime)
		{
			return CacheHealth.Good;
		}
		if (count >= capacity / 2)
		{
			if (count >= capacity)
			{
				if (count >= capacity * 2)
				{
					return CacheHealth.Bad;
				}
				return CacheHealth.Critical;
			}
			return CacheHealth.Normal;
		}
		return CacheHealth.Good;
	}

	private void CheckSinglePool(Stack<T[]> pool, CacheHealth health)
	{
		if (pool == null || ((Stack<T[][]>)(object)pool).Count == 0)
		{
			return;
		}
		int num = health switch
		{
			CacheHealth.Bad => Math.Max(1, ((Stack<T[][]>)(object)pool).Count - m_Setting.minKeepCount), 
			CacheHealth.Critical => Math.Max(1, ((Stack<T[][]>)(object)pool).Count - m_Setting.maxCacheCount), 
			CacheHealth.Normal => Math.Min(((Stack<T[][]>)(object)pool).Count / 3, 50), 
			_ => Math.Min(((Stack<T[][]>)(object)pool).Count / 10, 10), 
		};
		for (int i = 0; i < num; i++)
		{
			if (((Stack<T[][]>)(object)pool).Count <= m_Setting.minKeepCount)
			{
				break;
			}
			((Stack<T[][]>)(object)pool).Pop();
		}
	}

	public void PrintPools()
	{
	}
}
