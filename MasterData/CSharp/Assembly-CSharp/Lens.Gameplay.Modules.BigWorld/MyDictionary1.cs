using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class MyDictionary1<T, U>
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

	public MyDictionary1()
	{
		keys = new List<T>();
		values = new List<U>();
	}

	public MyDictionary1(int capacity)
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
