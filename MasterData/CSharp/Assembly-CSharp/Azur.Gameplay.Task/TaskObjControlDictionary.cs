using System.Collections;
using System.Collections.Generic;

namespace Azur.Gameplay.Task;

public class TaskObjControlDictionary<TValue> : IEnumerable<KeyValuePair<KeyBox, TValue>>, IEnumerable
{
	private readonly Dictionary<KeyBox, TValue> _dictionary = new Dictionary<KeyBox, TValue>();

	private readonly List<KeyBox> _keyCache = new List<KeyBox>();

	public TValue this[KeyBox key]
	{
		get
		{
			return Get(key);
		}
		set
		{
			AddOrUpdate(key, value);
		}
	}

	public int Count => _keyCache.Count;

	public bool ContainsKey(KeyBox key)
	{
		return _dictionary.ContainsKey(key);
	}

	public IReadOnlyList<KeyBox> GetAllKeys()
	{
		return _keyCache;
	}

	public IEnumerable<TValue> GetAllValues()
	{
		foreach (KeyBox item in _keyCache)
		{
			yield return Get(item);
		}
	}

	public void AddOrUpdate(KeyBox key, TValue value)
	{
		bool flag = !_dictionary.ContainsKey(key);
		_dictionary.set_Item(key, value);
		if (flag)
		{
			_keyCache.Add(key);
		}
	}

	public bool TryGetValue(KeyBox key, out TValue value)
	{
		if (_dictionary.TryGetValue(key, out value))
		{
			return true;
		}
		value = default;
		return false;
	}

	public TValue Get(KeyBox key)
	{
		if (TryGetValue(key, out var value))
		{
			return value;
		}
		return default;
	}

	public bool Remove(KeyBox key)
	{
		if (_dictionary.ContainsKey(key))
		{
			_dictionary.Remove(key);
			_keyCache.Remove(key);
			return true;
		}
		return false;
	}

	public void FillAllValues(List<TValue> valuesList)
	{
		if (valuesList == null)
		{
			return;
		}
		valuesList.Clear();
		foreach (KeyBox item in _keyCache)
		{
			if (TryGetValue(item, out var value))
			{
				valuesList.Add(value);
			}
		}
	}

	public void Clear()
	{
		_dictionary.Clear();
		_keyCache.Clear();
	}

	public void Dispose()
	{
		Clear();
	}

	public IEnumerator<KeyValuePair<KeyBox, TValue>> GetEnumerator()
	{
		foreach (KeyBox item in _keyCache)
		{
			if (TryGetValue(item, out var value))
			{
				yield return new KeyValuePair<KeyBox, TValue>(item, value);
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
