using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU;

public class BattleObjectPool : Singleton<BattleObjectPool>
{
	public interface IPool
	{
		bool IsFromPool { get; set; }
	}

	private class Pool
	{
		private readonly Type ObjectType;

		private int NumItems;

		private readonly Queue<object> _items = new Queue<object>();

		public Pool(Type p1)
		{
			ObjectType = p1;
		}

		public object Get()
		{
			if (_items.Count == 0)
			{
				return Activator.CreateInstance(ObjectType);
			}
			NumItems--;
			return _items.Dequeue();
		}

		public void Return(object p1)
		{
			NumItems++;
			if (NumItems < 1000)
			{
				_items.Enqueue(p1);
			}
			else
			{
				NumItems--;
			}
		}

		public void ReleaseUnused()
		{
			_items.Clear();
			NumItems = 0;
		}
	}

	public struct BattleObjectPoolHandle(object p1) : IDisposable
	{
		public object m_data = p1;

		public void Dispose()
		{
			Singleton<BattleObjectPool>.Instance.Recycle(m_data);
		}
	}

	private Dictionary<Type, Pool> m_objPools = new Dictionary<Type, Pool>();

	private const int MaxCapacity = 1000;

	public T Fetch<T>() where T : class
	{
		return Fetch(typeof(T)) as T;
	}

	public BattleObjectPoolHandle FetchWithHandle<T>() where T : class
	{
		return new BattleObjectPoolHandle(Fetch(typeof(T)) as T);
	}

	public object Fetch(Type p1, bool p2 = true)
	{
		if (!p2)
		{
			return Activator.CreateInstance(p1);
		}
		object obj = GetPool(p1).Get();
		if (obj is IPool pool)
		{
			pool.IsFromPool = true;
		}
		return obj;
	}

	public void Recycle(object p1)
	{
		if (p1 is IPool pool)
		{
			if (!pool.IsFromPool)
			{
				return;
			}
			pool.IsFromPool = false;
		}
		Type type = p1.GetType();
		GetPool(type).Return(p1);
	}

	public void ReleaseUnusedAll()
	{
		foreach (Pool value in m_objPools.Values)
		{
			value.ReleaseUnused();
		}
	}

	private Pool GetPool(Type p1)
	{
		if (m_objPools.TryGetValue(p1, out var value))
		{
			return value;
		}
		value = new Pool(p1);
		m_objPools.Add(p1, value);
		return value;
	}
}
