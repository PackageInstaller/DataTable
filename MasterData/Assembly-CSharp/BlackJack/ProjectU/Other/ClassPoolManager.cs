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

	public object Fetch(Type _1)
	{
		return GetPool(_1).Fetch();
	}

	public void Release(object _1, bool _1)
	{
		GetPool(_1.GetType()).Release(_1, _1);
	}

	public void ReleaseCollection(IEnumerable _1, bool _1)
	{
		ClassPool classPool = null;
		foreach (object item in _1)
		{
			Type type = item.GetType();
			if (classPool == null || classPool.classType != type)
			{
				classPool = GetPool(item.GetType());
			}
			classPool.Release(item, _1);
		}
	}

	public void Clear()
	{
		foreach (KeyValuePair<Type, ClassPool> item in m_poolMap)
		{
			item.Value.ClearSpareList();
		}
	}

	public void SetCapacity(Type _1, int _1)
	{
		GetPool(_1).capacity = _1;
	}

	public void RegisterOnFetch(Type _1, ClassPool.DelegateObject _1)
	{
		GetPool(_1).actionOnFetch += _1;
	}

	public void UnregisterOnFetch(Type _1, ClassPool.DelegateObject _1)
	{
		GetPool(_1).actionOnFetch -= _1;
	}

	public void RegisterOnRelease(Type _1, ClassPool.DelegateObject _1)
	{
		GetPool(_1).actionOnRelease += _1;
	}

	public void UnregisterOnRelease(Type _1, ClassPool.DelegateObject _1)
	{
		GetPool(_1).actionOnRelease -= _1;
	}

	private ClassPool GetPool(Type _1)
	{
		ClassPool value = null;
		if (!m_poolMap.TryGetValue(_1, out value))
		{
			value = new ClassPool(_1);
			m_poolMap.Add(_1, value);
		}
		return value;
	}

	private void OnTick(float _1)
	{
		foreach (KeyValuePair<Type, ClassPool> item in m_poolMap)
		{
			item.Value.Tick();
		}
	}
}
