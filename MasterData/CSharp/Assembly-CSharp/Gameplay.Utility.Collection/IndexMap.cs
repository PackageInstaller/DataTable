using System.Collections;
using System.Collections.Generic;

namespace Gameplay.Utility.Collection;

public class IndexMap<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private List<TValue> _values = new List<TValue>();

	private Dictionary<TKey, int> _indexMap = new Dictionary<TKey, int>();

	public int Count => _values.Count;

	public TValue this[TKey key]
	{
		get
		{
			return Get(key);
		}
		set
		{
			if (_indexMap.TryGetValue(key, out var value2))
			{
				_values.set_Item(value2, value);
			}
			else
			{
				Add(key, value);
			}
		}
	}

	public bool TryAdd(TKey key, TValue value)
	{
		if (!_indexMap.ContainsKey(key))
		{
			_indexMap.set_Item(key, _values.Count);
			_values.Add(value);
			return true;
		}
		return false;
	}

	public void Add(TKey key, TValue value)
	{
		TryAdd(key, value);
	}

	public void AddOrReplace(TKey key, TValue value)
	{
		if (_indexMap.TryGetValue(key, out var value2))
		{
			_values.set_Item(value2, value);
			return;
		}
		_indexMap.set_Item(key, _values.Count);
		_values.Add(value);
	}

	public bool TryGet(TKey key, out TValue outValue)
	{
		if (_indexMap.TryGetValue(key, out var value))
		{
			outValue = _values.get_Item(value);
			return true;
		}
		outValue = default;
		return false;
	}

	public TValue Get(TKey key)
	{
		if (!_indexMap.TryGetValue(key, out var value))
		{
			return default;
		}
		return _values.get_Item(value);
	}

	public bool ContainsKey(TKey key)
	{
		return _indexMap.ContainsKey(key);
	}

	public void Remove(TKey key)
	{
		if (!_indexMap.TryGetValue(key, out var value))
		{
			return;
		}
		if (_values.Count == 1)
		{
			_values.RemoveAt(value);
			_indexMap.Remove(key);
			return;
		}
		int num = _values.Count - 1;
		TValue value2 = _values.get_Item(num);
		_values.set_Item(value, value2);
		_values.RemoveAt(num);
		_indexMap.Remove(key);
		foreach (KeyValuePair<TKey, int> item in _indexMap)
		{
			if (item.Value == num)
			{
				_indexMap.set_Item(item.Key, value);
				break;
			}
		}
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		foreach (KeyValuePair<TKey, int> item in _indexMap)
		{
			yield return new KeyValuePair<TKey, TValue>(item.Key, _values.get_Item(item.Value));
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
