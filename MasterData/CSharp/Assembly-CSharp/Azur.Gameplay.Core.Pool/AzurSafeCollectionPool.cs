using System.Collections.Generic;
using UnityEngine.Pool;

namespace Azur.Gameplay.Core.Pool;

public class AzurSafeCollectionPool<TCollection, TItem> : AzurCollectionPoolBase<TCollection, TItem, AzurSafeCollectionPool<TCollection, TItem>> where TCollection : class, ICollection<TItem>, new()
{
	private readonly object _lock = new object();

	public static AzurSafeCollectionPool<TCollection, TItem> Instance
	{
		get
		{
			if (AzurCollectionPoolBase<TCollection, TItem, AzurSafeCollectionPool<TCollection, TItem>>.m_Instance == null)
			{
				lock (typeof(AzurSafeCollectionPool<TCollection, TItem>))
				{
					if (AzurCollectionPoolBase<TCollection, TItem, AzurSafeCollectionPool<TCollection, TItem>>.m_Instance == null)
					{
						AzurCollectionPoolBase<TCollection, TItem, AzurSafeCollectionPool<TCollection, TItem>>.m_Instance = new AzurSafeCollectionPool<TCollection, TItem>(default);
						PoolManager.Instance?.AddCommonPool(AzurCollectionPoolBase<TCollection, TItem, AzurSafeCollectionPool<TCollection, TItem>>.m_Instance);
					}
				}
			}
			return AzurCollectionPoolBase<TCollection, TItem, AzurSafeCollectionPool<TCollection, TItem>>.m_Instance;
		}
	}

	protected AzurSafeCollectionPool(PoolSetting setting)
		: base(setting)
	{
	}

	public static TCollection Get()
	{
		return Instance.InternalGet();
	}

	public static PooledObject<TCollection> Get(out TCollection value)
	{
		lock (Instance._lock)
		{
			return Instance.s_Pool.Get(out value);
		}
	}

	public static void Release(TCollection toRelease)
	{
		Instance.InternalRelease(toRelease);
	}

	protected TCollection InternalGet()
	{
		lock (_lock)
		{
			UpdateFrequency(add: true);
			return s_Pool.Get();
		}
	}

	protected void InternalRelease(TCollection toRelease)
	{
		if (toRelease == null)
		{
			return;
		}
		lock (_lock)
		{
			toRelease.Clear();
			s_Pool.Release(toRelease);
		}
	}

	protected override void OnSet2MinCount(float time)
	{
		lock (_lock)
		{
			int num = (HighFrequency ? m_Setting.minKeepCount : 0);
			while (s_Pool.CountInactive > num)
			{
				s_Pool.Get();
			}
		}
	}

	protected override void OnAutoCheck(float time)
	{
		if (time < m_NextCheckTime)
		{
			return;
		}
		lock (_lock)
		{
			m_NextCheckTime = time + m_Setting.releaseInternal;
			UpdateFrequency(add: false);
			if (s_Pool.CountInactive > 0)
			{
				s_Pool.Get();
			}
		}
	}

	protected override void OnReleaseAll()
	{
		lock (_lock)
		{
			s_Pool.Clear();
		}
	}
}
