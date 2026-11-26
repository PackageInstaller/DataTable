using System.Collections.Generic;
using UnityEngine.Pool;

namespace Azur.Gameplay.Core.Pool;

public class AzurCollectionPool<TCollection, TItem> : AzurCollectionPoolBase<TCollection, TItem, AzurCollectionPool<TCollection, TItem>> where TCollection : class, ICollection<TItem>, new()
{
	public static AzurCollectionPool<TCollection, TItem> Instance
	{
		get
		{
			if (AzurCollectionPoolBase<TCollection, TItem, AzurCollectionPool<TCollection, TItem>>.m_Instance == null)
			{
				AzurCollectionPoolBase<TCollection, TItem, AzurCollectionPool<TCollection, TItem>>.m_Instance = new AzurCollectionPool<TCollection, TItem>(default);
				PoolManager.Instance?.AddCommonPool(AzurCollectionPoolBase<TCollection, TItem, AzurCollectionPool<TCollection, TItem>>.m_Instance);
			}
			return AzurCollectionPoolBase<TCollection, TItem, AzurCollectionPool<TCollection, TItem>>.m_Instance;
		}
	}

	protected AzurCollectionPool(PoolSetting setting)
		: base(setting)
	{
	}

	public static TCollection Get()
	{
		return Instance.InternalGet();
	}

	public static PooledObject<TCollection> Get(out TCollection value)
	{
		return Instance.s_Pool.Get(out value);
	}

	public static void Release(TCollection toRelease)
	{
		Instance.InternalRelease(toRelease);
	}

	protected TCollection InternalGet()
	{
		UpdateFrequency(add: true);
		return s_Pool.Get();
	}

	protected void InternalRelease(TCollection toRelease)
	{
		toRelease?.Clear();
		s_Pool.Release(toRelease);
	}

	protected override void OnSet2MinCount(float time)
	{
		int num = (HighFrequency ? m_Setting.minKeepCount : 0);
		while (s_Pool.CountInactive > num)
		{
			s_Pool.Get();
		}
	}

	protected override void OnAutoCheck(float time)
	{
		if (!(time < m_NextCheckTime))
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
		s_Pool.Clear();
	}
}
