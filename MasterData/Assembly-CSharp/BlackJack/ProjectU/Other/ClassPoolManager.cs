using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.ProjectU.Tick;

namespace BlackJack.ProjectU.Other;

public class ClassPoolManager : Singleton<ClassPoolManager>
{
	private Dictionary<Type, ClassPool> m_poolMap = new Dictionary<Type, ClassPool>();

	protected override void Init()
	{
		base.Init();
		Singleton<TickManager>.Instance.RegisterGlobalTick(OnTick);
	}

	protected override void UnInit()
	{
		base.UnInit();
		Singleton<TickManager>.Instance.UnregisterGlobalTick(OnTick);
	}

	public T Fetch<T>() where T : class
	{
		return GetPool(typeof(T)).Fetch() as T;
	}

	public object Fetch(Type p1)
	{
		return GetPool(p1).Fetch();
	}

	public void Release(object p1, bool p2)
	{
		GetPool(p1.GetType()).Release(p1, p2);
	}

	public void ReleaseCollection(IEnumerable p1, bool p2)
	{
		ClassPool classPool = null;
		foreach (object item in p1)
		{
			Type type = item.GetType();
			if (classPool == null || classPool.classType != type)
			{
				classPool = GetPool(item.GetType());
			}
			classPool.Release(item, p2);
		}
	}

	public void Clear()
	{
		foreach (KeyValuePair<Type, ClassPool> item in m_poolMap)
		{
			item.Value.ClearSpareList();
		}
	}

	public void SetCapacity(Type p1, int p2)
	{
		GetPool(p1).capacity = p2;
	}

	public void RegisterOnFetch(Type p1, ClassPool.DelegateObject p2)
	{
		GetPool(p1).actionOnFetch += p2;
	}

	public void UnregisterOnFetch(Type p1, ClassPool.DelegateObject p2)
	{
		GetPool(p1).actionOnFetch -= p2;
	}

	public void RegisterOnRelease(Type p1, ClassPool.DelegateObject p2)
	{
		GetPool(p1).actionOnRelease += p2;
	}

	public void UnregisterOnRelease(Type p1, ClassPool.DelegateObject p2)
	{
		GetPool(p1).actionOnRelease -= p2;
	}

	private ClassPool GetPool(Type p1)
	{
		ClassPool value = null;
		if (!m_poolMap.TryGetValue(p1, out value))
		{
			value = new ClassPool(p1);
			m_poolMap.Add(p1, value);
		}
		return value;
	}

	private void OnTick(float p1)
	{
		foreach (KeyValuePair<Type, ClassPool> item in m_poolMap)
		{
			item.Value.Tick();
		}
	}
}
