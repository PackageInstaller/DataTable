using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class MyDictionary<T, U> : ILogicCollection, ISerializable
{
	public List<T> keys;

	public List<U> values;

	public int Count => keys.Count;

	public U this[T key]
	{
		get
		{
			int num = keys.IndexOf(key);
			if (num != -1)
			{
				return values.get_Item(num);
			}
			return default;
		}
		set
		{
			int num = keys.IndexOf(key);
			if (num != -1)
			{
				values.set_Item(num, value);
			}
			else
			{
				Add(key, value);
			}
		}
	}

	public MyDictionary(SerializationInfo info, StreamingContext ctxt)
	{
		SerializationInfoEnumerator enumerator = info.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Name == "keys")
			{
				keys = enumerator.Value as List<T>;
			}
			else if (enumerator.Name == "values")
			{
				values = enumerator.Value as List<U>;
			}
		}
		if (keys == null)
		{
			keys = new List<T>();
		}
		if (values == null)
		{
			values = new List<U>();
		}
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("keys", keys);
		info.AddValue("values", values);
	}

	public MyDictionary()
	{
		if (typeof(T) != typeof(int) && typeof(T) != typeof(long) && typeof(T) != typeof(string) && typeof(T) != typeof(MyFloat))
		{
			Debug.LogError("不允许创建key为：" + typeof(T)?.ToString() + "类型的key");
			return;
		}
		keys = new List<T>();
		values = new List<U>();
	}

	public MyDictionary(int capacity)
	{
		keys = new List<T>(capacity);
		values = new List<U>(capacity);
	}

	public void Add(T key, U value)
	{
		keys.Add(key);
		values.Add(value);
	}

	public void Set(T key, U value)
	{
		int num = keys.IndexOf(key);
		if (num != -1)
		{
			values.set_Item(num, value);
		}
		else
		{
			Add(key, value);
		}
	}

	public void ForEach(Action<T, U> action)
	{
		for (int i = 0; i < keys.Count; i++)
		{
			action(keys.get_Item(i), values.get_Item(i));
		}
	}

	public bool ForEach(Func<T, U, bool> action)
	{
		for (int i = 0; i < keys.Count; i++)
		{
			if (!action(keys.get_Item(i), values.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	public void Remove(T key)
	{
		int num = keys.IndexOf(key);
		if (num != -1)
		{
			keys.Remove(key);
			values.RemoveAt(num);
		}
	}

	public bool TryGetValue(T key, ref U value)
	{
		int num = keys.IndexOf(key);
		if (num != -1)
		{
			value = values.get_Item(num);
			return true;
		}
		return false;
	}

	public bool TryGetValueNoRef(T key, out U value)
	{
		int num = keys.IndexOf(key);
		if (num != -1)
		{
			value = values.get_Item(num);
			return true;
		}
		value = default;
		return false;
	}

	public bool ContainsKey(T key)
	{
		return keys.Contains(key);
	}

	public void Clear()
	{
		keys.Clear();
		values.Clear();
	}
}
