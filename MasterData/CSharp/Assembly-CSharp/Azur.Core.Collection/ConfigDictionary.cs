using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Core.Collection;

public struct ConfigDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable where TKey : unmanaged where TValue : unmanaged
{
	public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
	{
		private KeyValuePair<TKey, TValue> _current;

		private ConfigDictionary<TKey, TValue> _dictionary;

		private ConfigArray<TKey> _keys;

		private ConfigArray<TValue> _values;

		private int _index;

		private int _count;

		public KeyValuePair<TKey, TValue> Current => _current;

		object IEnumerator.Current => _current;

		public Enumerator(ConfigDictionary<TKey, TValue> dictionary)
		{
			_dictionary = dictionary;
			_count = _dictionary.Count;
			_index = 0;
			_current = default;
			if (_count > 0)
			{
				_keys = _dictionary._keys;
				_values = _dictionary._values;
			}
			else
			{
				_keys = default;
				_values = default;
			}
		}

		public bool MoveNext()
		{
			if (_index >= _count)
			{
				return false;
			}
			_current = new KeyValuePair<TKey, TValue>(_keys[_index], _values[_index]);
			_index++;
			return true;
		}

		public void Reset()
		{
			_index = 0;
			_current = default;
		}

		public void Dispose()
		{
		}
	}

	private int _pointer;

	public int Count => AzurConfigReadHelper.ReadInt32(_pointer);

	private ConfigArray<uint> buckets => new ConfigArray<uint>(_pointer + 4);

	private ConfigArray<TKey> _keys => new ConfigArray<TKey>(_pointer + 8 + buckets.Length * 4);

	private unsafe ConfigArray<TValue> _values => new ConfigArray<TValue>(_pointer + 12 + buckets.Length * 4 + Count * sizeof(TKey));

	public ConfigArray<TKey> Keys
	{
		get
		{
			if (Count <= 0)
			{
				return default;
			}
			return new ConfigArray<TKey>(_pointer + 8 + buckets.Length * 4);
		}
	}

	public unsafe ConfigArray<TValue> Values
	{
		get
		{
			if (Count <= 0)
			{
				return default;
			}
			return new ConfigArray<TValue>(_pointer + 12 + buckets.Length * 4 + Count * sizeof(TKey));
		}
	}

	public TValue this[TKey key]
	{
		get
		{
			if (TryGetValue(key, out var value))
			{
				return value;
			}
			throw new KeyNotFoundException(key.ToString());
		}
	}

	public ConfigDictionary(int position)
	{
		_pointer = position;
	}

	public bool ContainsKey(TKey key)
	{
		return FindEntry(key) != -1;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		int num = FindEntry(key);
		if (num == -1)
		{
			value = default;
			return false;
		}
		value = _values[num];
		return true;
	}

	private int FindEntry(TKey key)
	{
		if (Count <= 0)
		{
			return -1;
		}
		ConfigArray<uint> configArray = buckets;
		int length = configArray.Length;
		EqualityComparer<TKey> equalityComparer = GlobalEqualityComparer<TKey>.Default;
		int index = (equalityComparer.GetHashCode(key) & 0x7FFFFFFF) % length;
		DictionaryHelper.FromBucketValue(configArray[index], out var startIndex, out var count);
		if (count > 0 && startIndex >= 0)
		{
			ConfigArray<TKey> keys = _keys;
			for (int i = 0; i < count; i++)
			{
				if (equalityComparer.Equals(key, keys[startIndex]))
				{
					return startIndex;
				}
				startIndex++;
			}
		}
		return -1;
	}

	public void Clear()
	{
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(this);
	}
}
