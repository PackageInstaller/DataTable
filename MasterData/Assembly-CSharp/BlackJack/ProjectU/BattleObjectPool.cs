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

		public Pool(Type _1)
		{
			ObjectType = _1;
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

		public void Return(object _1)
		{
			NumItems++;
			if (NumItems < 1000)
			{
				_items.Enqueue(_1);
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

	public struct BattleObjectPoolHandle(object _1) : IDisposable
	{
		public object m_data = _1;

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

	public object Fetch(Type _1, bool _1 = true)
	{
		if (!_1)
		{
			return Activator.CreateInstance(_1);
		}
		object obj = GetPool(_1).Get();
		if (obj is IPool pool)
		{
			pool.IsFromPool = true;
		}
		return obj;
	}

	public void Recycle(object _1)
	{
		if (_1 is IPool pool)
		{
			if (!pool.IsFromPool)
			{
				return;
			}
			pool.IsFromPool = false;
		}
		Type type = _1.GetType();
		GetPool(type).Return(_1);
	}

	public void ReleaseUnusedAll()
	{
		foreach (Pool value in m_objPools.Values)
		{
			value.ReleaseUnused();
		}
	}

	private Pool GetPool(Type _1)
	{
		if (m_objPools.TryGetValue(_1, out var value))
		{
			return value;
		}
		value = new Pool(_1);
		m_objPools.Add(_1, value);
		return value;
	}
}
