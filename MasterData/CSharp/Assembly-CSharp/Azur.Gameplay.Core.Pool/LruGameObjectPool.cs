using System;
using System.Collections.Generic;
using Azur.Perf;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.Core.Pool;

[Obsolete("直接使用PrefabManager.Instance.GetGOPool()")]
public class LruGameObjectPool : ILruPoolProfiler
{
	private GameObject m_Prefab;

	private Transform m_Parent;

	protected Stack<GameObject> m_CacheGameObjects = new Stack<GameObject>();

	protected List<GameObject> m_Using = new List<GameObject>();

	private PoolConst.LruStrategy m_Strategy;

	private PoolConst.ELruPoolUpdateMode m_UpdateMode;

	private float m_DelayTimer;

	private float m_Timer;

	private int m_RequestCount;

	private int m_NewCount;

	private int m_DestroyCount;

	public int ManagedCount => m_Using.Count + m_CacheGameObjects.Count;

	public void Init(GameObject prefab, Transform parent, PoolConst.LruStrategy strategy, PoolConst.ELruPoolUpdateMode updateMode = PoolConst.ELruPoolUpdateMode.Auto)
	{
		m_Prefab = prefab;
		m_Parent = parent;
		m_Strategy = strategy;
		m_UpdateMode = updateMode;
		if (m_UpdateMode == PoolConst.ELruPoolUpdateMode.Auto)
		{
			UpdateSource.AddUpdateEventHandler(UpdateAuto, m_Prefab.name + "对象池");
		}
	}

	public void Dispose()
	{
		ClearCached();
		m_Using.Clear();
		if (m_UpdateMode == PoolConst.ELruPoolUpdateMode.Auto)
		{
			UpdateSource.RemoveUpdateEventHandler(UpdateAuto);
		}
	}

	public void ClearCached()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<GameObject> enumerator = m_CacheGameObjects.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				GameObject current = enumerator.Current;
				using (new ProfilerScopeName("ReleaseUIBinding"))
				{
					BoundGameObject.Unbind(current);
				}
				UnityEngine.Object.Destroy(current);
				m_DestroyCount++;
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_CacheGameObjects.Clear();
		for (int num = m_Using.Count - 1; num >= 0; num--)
		{
			if (m_Using.get_Item(num) == null)
			{
				m_Using.RemoveAt(num);
			}
		}
	}

	public GameObject Get()
	{
		GameObject gameObject = null;
		if (m_CacheGameObjects.Count > 0)
		{
			m_DelayTimer = 0f;
			gameObject = m_CacheGameObjects.Pop();
			gameObject.SetActive(value: true);
		}
		else
		{
			gameObject = AzurAssets.Instantiate(m_Prefab, isAsync: false, m_Parent).Result;
			gameObject.SetActive(value: true);
			m_NewCount++;
		}
		m_RequestCount++;
		m_Using.Add(gameObject);
		return gameObject;
	}

	public void Free(GameObject go)
	{
		go.SetActive(value: false);
		go.transform.SetParent(m_Parent);
		m_CacheGameObjects.Push(go);
		m_Using.Remove(go);
	}

	private void UpdateAuto()
	{
		ManualUpdate(Time.deltaTime);
	}

	public void ManualUpdate(float dTime)
	{
		float num = m_Strategy.DelayTime;
		if (RuntimePerf.memoryLevel <= MemoryLevel.Low)
		{
			num = Math.Max(num / 4f, 10f);
		}
		m_DelayTimer += dTime;
		if (m_DelayTimer > num)
		{
			m_Timer += dTime;
			if (m_CacheGameObjects.Count > m_Strategy.DeadLineNum)
			{
				if (m_Timer > m_Strategy.Interval)
				{
					TryDestroy(m_Strategy.DestroyFixedNum);
					m_Timer = 0f;
				}
			}
			else if (m_Timer > m_Strategy.DeadLineInterval)
			{
				TryDestroy(m_Strategy.DeadLineDestroyNum);
				m_Timer = 0f;
			}
		}
		else
		{
			m_Timer = 0f;
		}
	}

	private void TryDestroy(int num)
	{
		for (int i = 0; i < num; i++)
		{
			if (m_CacheGameObjects.Count == 0)
			{
				break;
			}
			GameObject gameObject = m_CacheGameObjects.Pop();
			using (new ProfilerScopeName("ReleaseUIBinding"))
			{
				BoundGameObject.Unbind(gameObject);
			}
			UnityEngine.Object.Destroy(gameObject);
			m_DestroyCount++;
		}
	}

	public PoolConst.LruStrategy GetStrategy()
	{
		return m_Strategy;
	}

	public void SetStrategy(PoolConst.LruStrategy strategy)
	{
		m_Strategy = strategy;
	}

	public int GetCurrentCached()
	{
		return m_CacheGameObjects.Count;
	}

	public int GetRequestCount()
	{
		return m_RequestCount;
	}

	public int GetNewCount()
	{
		return m_NewCount;
	}

	public int GetDestroyCount()
	{
		return m_DestroyCount;
	}
}
[Obsolete("直接使用PrefabManager.Instance.GetGOPool()")]
public class LruGameObjectPool<T> : LruGameObjectPool where T : MonoBehaviour, ICacheAble
{
	public new T Get()
	{
		GameObject gameObject = base.Get();
		if (!gameObject)
		{
			return null;
		}
		T orAddComponent = gameObject.GetOrAddComponent<T>();
		orAddComponent.Reset2Cache();
		orAddComponent.cacheFlag = false;
		return orAddComponent;
	}

	public void Free(T component)
	{
		if ((bool)component && !component.cacheFlag)
		{
			component.Reset2Cache();
			component.cacheFlag = true;
			Free(component.gameObject);
		}
	}
}
