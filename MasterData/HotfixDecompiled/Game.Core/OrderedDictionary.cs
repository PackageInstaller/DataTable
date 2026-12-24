public class OrderedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private Dictionary<TKey, TValue> _dictionary;

	private List<TKey> _keys;

	private List<TValue> _values;

	public int Count => _dictionary.Count;

	public ICollection<TKey> Keys => _keys.AsReadOnly();

	public TValue this[TKey key]
	{
		get
		{
			return _dictionary[key];
		}
		set
		{
			RemoveFromLists(key);
			_dictionary[key] = value;
			_keys.Add(key);
			_values.Add(value);
		}
	}

	public ICollection<TValue> Values => _values.AsReadOnly();

	bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).IsReadOnly;

	public OrderedDictionary()
		: this(0)
	{
	}

	public OrderedDictionary(int capacity)
	{
		_dictionary = new Dictionary<TKey, TValue>(capacity);
		_keys = new List<TKey>(capacity);
		_values = new List<TValue>(capacity);
	}

	public void Add(TKey key, TValue value)
	{
		_dictionary.Add(key, value);
		_keys.Add(key);
		_values.Add(value);
	}

	public void Clear()
	{
		_dictionary.Clear();
		_keys.Clear();
		_values.Clear();
	}

	public bool ContainsKey(TKey key)
	{
		return _dictionary.ContainsKey(key);
	}

	public bool ContainsValue(TValue value)
	{
		return _dictionary.ContainsValue(value);
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		int i = 0;
		foreach (TKey key in _keys)
		{
			yield return new KeyValuePair<TKey, TValue>(key, _values[i]);
			i++;
		}
	}

	private void RemoveFromLists(TKey key)
	{
		int num = _keys.IndexOf(key);
		if (num != -1)
		{
			_keys.RemoveAt(num);
			_values.RemoveAt(num);
		}
	}

	public bool Remove(TKey key)
	{
		RemoveFromLists(key);
		return _dictionary.Remove(key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return _dictionary.TryGetValue(key, out value);
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
	{
		return ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).Contains(item);
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).CopyTo(array, arrayIndex);
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
	{
		bool flag = ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).Remove(item);
		if (flag)
		{
			RemoveFromLists(item.Key);
		}
		return flag;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
