using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Core.Pool;

public class AzurArrayPool<T> : IManagedPool
{
	private static AzurArrayPool<T> m_Instance;

	private const int MaxPowerOfTwoArrayLength = 30;

	private const int MaxExactArrayLength = 256;

	private readonly Stack<T[]>[] m_Pool;

	private readonly Stack<T[]>[] m_ExactPool;

	internal PoolSetting m_Setting;

	private readonly Type m_CacheType;

	private readonly int m_CacheTypeHash;

	protected int[] m_PoolGetTimes;

	protected int[] m_ExactPoolGetTimes;

	private float m_NextCheckTime;

	public static AzurArrayPool<T> Instance
	{
		get
		{
			if (m_Instance != null)
			{
				return m_Instance;
			}
			m_Instance = new AzurArrayPool<T>(default);
			PoolManager.Instance?.AddCommonPool(m_Instance);
			return m_Instance;
		}
	}

	protected AzurArrayPool(PoolSetting setting)
	{
		UpdateSetting(setting);
		m_Pool = new Stack<T[]>[31];
		m_PoolGetTimes = new int[31];
		m_ExactPool = new Stack<T[]>[257];
		m_ExactPoolGetTimes = new int[257];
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

	public static T[] Get(int minLength)
	{
		return Instance.InternalGet(minLength);
	}

	public static T[] GetWithExactLength(int length)
	{
		return Instance.InternalGetWithExactLength(length);
	}

	public void Release(ref T[] array)
	{
		InternalRelease(ref array);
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

	protected T[] InternalGet(int minLength)
	{
		if (minLength <= 0)
		{
			return GetWithExactLength(0);
		}
		int i;
		for (i = 0; 1 << i < minLength && i < 30; i++)
		{
		}
		if (i == 30)
		{
			throw new ArgumentException("Too high minimum length");
		}
		lock (m_Pool)
		{
			m_PoolGetTimes[i]++;
			if (m_Pool[i] == null)
			{
				m_Pool[i] = (Stack<T[]>)(object)new Stack<T[][]>();
			}
			if (((Stack<T[][]>)(object)m_Pool[i]).Count > 0)
			{
				return (T[])(object)((Stack<T[][]>)(object)m_Pool[i]).Pop();
			}
		}
		return new T[1 << i];
	}

	private T[] InternalGetWithExactLength(int length)
	{
		if (length != 0 && (length & (length - 1)) == 0)
		{
			return Get(length);
		}
		if (length <= 256)
		{
			lock (m_Pool)
			{
				m_ExactPoolGetTimes[length]++;
				Stack<T[]> val = m_ExactPool[length];
				if (val != null && ((Stack<T[][]>)(object)val).Count > 0)
				{
					return (T[])(object)((Stack<T[][]>)(object)val).Pop();
				}
			}
		}
		return new T[length];
	}

	protected void InternalRelease(ref T[] array)
	{
		if (array == null)
		{
			return;
		}
		if (array.GetType() != m_CacheType)
		{
			throw new ArgumentException("Expected array type " + m_CacheType.Name + " but found " + array.GetType().Name + "\nAre you using the correct generic class?\n");
		}
		bool flag = array.Length != 0 && (array.Length & (array.Length - 1)) == 0;
		lock (m_Pool)
		{
			if (flag)
			{
				int i;
				for (i = 0; 1 << i < array.Length && i < 30; i++)
				{
				}
				if (m_Pool[i] == null)
				{
					m_Pool[i] = (Stack<T[]>)(object)new Stack<T[][]>();
				}
				((Stack<T[][]>)(object)m_Pool[i]).Push((T[][])(object)array);
			}
			else if (array.Length <= 256)
			{
				Stack<T[]> val = m_ExactPool[array.Length];
				if (val == null)
				{
					val = (m_ExactPool[array.Length] = (Stack<T[]>)(object)new Stack<T[][]>());
				}
				((Stack<T[][]>)(object)val).Push((T[][])(object)array);
			}
		}
		array = null;
	}

	public void PrintPools()
	{
	}
}
