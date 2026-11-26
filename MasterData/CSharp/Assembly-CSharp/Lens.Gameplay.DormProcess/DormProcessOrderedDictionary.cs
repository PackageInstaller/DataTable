using System.Collections;
using System.Collections.Generic;

namespace Lens.Gameplay.DormProcess;

public class DormProcessOrderedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private readonly Dictionary<TKey, TValue> _dictionary = new Dictionary<TKey, TValue>();

	private readonly List<TKey> _keys = new List<TKey>();

	public TValue this[TKey key]
	{
		get
		{
			return _dictionary.get_Item(key);
		}
		set
		{
			if (!_dictionary.ContainsKey(key))
			{
				_keys.Add(key);
			}
			_dictionary.set_Item(key, value);
		}
	}

	public int Count => _dictionary.Count;

	public bool IsReadOnly => false;

	public ICollection<TKey> Keys => _keys.AsReadOnly();

	public ICollection<TValue> Values
	{
		get
		{
			List<TValue> list = new List<TValue>();
			foreach (TKey key in _keys)
			{
				list.Add(_dictionary.get_Item(key));
			}
			return list;
		}
	}

	public TValue GetAt(int index)
	{
		return _dictionary.get_Item(_keys.get_Item(index));
	}

	public void Add(TKey key, TValue value)
	{
		_dictionary.Add(key, value);
		_keys.Add(key);
	}

	public bool Remove(TKey key)
	{
		if (_dictionary.Remove(key))
		{
			_keys.Remove(key);
			return true;
		}
		return false;
	}

	public void Clear()
	{
		_dictionary.Clear();
		_keys.Clear();
	}

	public bool ContainsKey(TKey key)
	{
		return _dictionary.ContainsKey(key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return _dictionary.TryGetValue(key, out value);
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		foreach (TKey key in _keys)
		{
			yield return new KeyValuePair<TKey, TValue>(key, _dictionary.get_Item(key));
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		for (int i = 0; i < _keys.Count; i++)
		{
			array[arrayIndex + i] = new KeyValuePair<TKey, TValue>(_keys.get_Item(i), _dictionary.get_Item(_keys.get_Item(i)));
		}
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return _dictionary.ContainsKey(item.Key);
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		return Remove(item.Key);
	}
}
