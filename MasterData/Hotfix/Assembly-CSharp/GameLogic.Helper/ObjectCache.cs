using System;
using System.Collections.Generic;

namespace GameLogic.Helper;

public class ObjectCache<T> : IDisposable where T : class
{
	private static ObjectCache<T> _singleton;

	private string _prefix = typeof(T).FullName;

	private Dictionary<string, List<T>> _poolCache = new Dictionary<string, List<T>>();

	public static T Get(string name = "")
	{
		if (_singleton == null)
		{
			_singleton = new ObjectCache<T>();
		}
		string typeName = _singleton._prefix + name;
		List<T> pool = _singleton.GetPool(typeName);
		if (pool.Count != 0)
		{
			int index = pool.Count - 1;
			T result = pool.get_Item(index);
			pool.RemoveAt(index);
			return result;
		}
		return New(typeName);
	}

	public static void Recycle(T instance)
	{
		if (instance != null && _singleton != null)
		{
			List<T> pool = _singleton.GetPool(instance.GetType().FullName);
			if (!pool.Contains(instance))
			{
				pool.Add(instance);
			}
		}
	}

	public static void Clear()
	{
		_singleton?._poolCache.Clear();
	}

	void IDisposable.Dispose()
	{
		_poolCache.Clear();
	}

	private static T New(string typeName)
	{
		try
		{
			Type type = Type.GetType(typeName);
			if (type != null)
			{
				return Activator.CreateInstance(type) as T;
			}
		}
		catch (Exception)
		{
			return null;
		}
		return null;
	}

	private List<T> GetPool(string typeName)
	{
		if (!_poolCache.TryGetValue(typeName, out var value))
		{
			value = new List<T>();
			_poolCache.set_Item(typeName, value);
		}
		return value;
	}
}
