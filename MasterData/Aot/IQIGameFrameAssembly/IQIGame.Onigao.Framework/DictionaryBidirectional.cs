using System;
using System.Collections;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class DictionaryBidirectional<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
{
	private Dictionary<TKey, TValue> _key2Value;

	private Dictionary<TValue, TKey> _value2Key;

	public int Count => _key2Value.Count;

	public IEnumerable<TKey> Keys => _key2Value.Keys;

	public IEnumerable<TValue> Values => _key2Value.Values;

	public bool IsSynchronized => false;

	public object SyncRoot => ((ICollection)_key2Value).SyncRoot;

	public bool IsFixedSize => false;

	public bool IsReadOnly => false;

	ICollection IDictionary.Keys => _key2Value.Keys;

	ICollection IDictionary.Values => _key2Value.Values;

	ICollection<TKey> IDictionary<TKey, TValue>.Keys => _key2Value.Keys;

	ICollection<TValue> IDictionary<TKey, TValue>.Values => _key2Value.Values;

	TValue IDictionary<TKey, TValue>.this[TKey key]
	{
		get
		{
			return _key2Value[key];
		}
		set
		{
			SetValueForKey(key, value);
		}
	}

	public object this[object key]
	{
		get
		{
			return ((IDictionary)_key2Value)[key];
		}
		set
		{
			SetValueForKey((TKey)key, (TValue)value);
		}
	}

	public TValue this[TKey key]
	{
		get
		{
			return _key2Value[key];
		}
		set
		{
			SetValueForKey(key, value);
		}
	}

	public DictionaryBidirectional()
	{
		_key2Value = new Dictionary<TKey, TValue>();
		_value2Key = new Dictionary<TValue, TKey>();
	}

	public DictionaryBidirectional(int capacity)
	{
		_key2Value = new Dictionary<TKey, TValue>(capacity);
		_value2Key = new Dictionary<TValue, TKey>(capacity);
	}

	public void Add(TKey key, TValue value)
	{
		_key2Value.Add(key, value);
		try
		{
			_value2Key.Add(value, key);
		}
		catch
		{
			_key2Value.Remove(key);
			throw;
		}
	}

	public bool TryAdd(TKey key, TValue value)
	{
		if (_key2Value.TryAdd(key, value))
		{
			try
			{
				if (_value2Key.TryAdd(value, key))
				{
					return true;
				}
			}
			catch
			{
				_key2Value.Remove(key);
				throw;
			}
			_key2Value.Remove(key);
		}
		return false;
	}

	private void SetValueForKey(TKey key, TValue value)
	{
		if (_key2Value.TryGetValue(key, out var value2))
		{
			if (!EqualityComparer<TValue>.Default.Equals(value2, value))
			{
				if (_value2Key.TryGetValue(value, out var value3) && !EqualityComparer<TKey>.Default.Equals(value3, key))
				{
					throw new ArgumentException("An element with the same value already exists in the dictionary.");
				}
				_key2Value[key] = value;
				_value2Key.Remove(value2);
				_value2Key[value] = key;
			}
		}
		else
		{
			if (_value2Key.ContainsKey(value))
			{
				throw new ArgumentException("An element with the same value already exists in the dictionary.");
			}
			_key2Value[key] = value;
			_value2Key[value] = key;
		}
	}

	public bool Remove(TKey key)
	{
		if (_key2Value.TryGetValue(key, out var value))
		{
			_key2Value.Remove(key);
			_value2Key.Remove(value);
			return true;
		}
		return false;
	}

	public bool RemoveByValue(TValue value)
	{
		if (_value2Key.TryGetValue(value, out var value2))
		{
			_key2Value.Remove(value2);
			_value2Key.Remove(value);
			return true;
		}
		return false;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return _key2Value.TryGetValue(key, out value);
	}

	public bool TryGetKey(TValue value, out TKey key)
	{
		return _value2Key.TryGetValue(value, out key);
	}

	public bool ContainsKey(TKey key)
	{
		return _key2Value.ContainsKey(key);
	}

	public bool ContainsValue(TValue value)
	{
		return _value2Key.ContainsKey(value);
	}

	public void Clear()
	{
		_key2Value.Clear();
		_value2Key.Clear();
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return _key2Value.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _key2Value.GetEnumerator();
	}

	public void CopyTo(Array array, int index)
	{
		if (array is KeyValuePair<TKey, TValue>[] array2)
		{
			CopyTo(array2, index);
		}
		else
		{
			LogGame.LogError("不支持的类型：" + array.GetType().FullName);
		}
	}

	public void Add(object key, object value)
	{
		Add((TKey)key, (TValue)value);
	}

	public bool Contains(object key)
	{
		return ((IDictionary)_key2Value).Contains(key);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return _key2Value.GetEnumerator();
	}

	public void Remove(object key)
	{
		Remove((TKey)key);
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return ((ICollection<KeyValuePair<TKey, TValue>>)_key2Value).Contains(item);
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		((ICollection<KeyValuePair<TKey, TValue>>)_key2Value).CopyTo(array, arrayIndex);
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		if (Contains(item))
		{
			return Remove(item.Key);
		}
		return false;
	}
}
