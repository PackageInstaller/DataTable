using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RotaryHeart.Lib.SerializableDictionary;

[Serializable]
public class SerializableDictionaryBase<TKey, TValue> : DrawableDictionary, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, ISerializationCallbackReceiver
{
	private Dictionary<TKey, TValue> _dict;

	private static readonly Dictionary<TKey, TValue> _staticEmptyDict = new Dictionary<TKey, TValue>(0);

	[SerializeField]
	private List<TKey> _keyValues;

	[SerializeField]
	private TKey[] _keys;

	[SerializeField]
	private TValue[] _values;

	public TValue this[TKey _1]
	{
		get
		{
			if (_dict == null)
			{
				throw new KeyNotFoundException();
			}
			return _dict.get_Item(_1);
		}
		set
		{
			if (_dict == null)
			{
				_dict = new Dictionary<TKey, TValue>();
			}
			_dict.set_Item(_1, value);
		}
	}

	public ICollection<TKey> Keys
	{
		get
		{
			if (_dict == null)
			{
				_dict = new Dictionary<TKey, TValue>();
			}
			return _dict.Keys;
		}
	}

	public ICollection<TValue> Values
	{
		get
		{
			if (_dict == null)
			{
				_dict = new Dictionary<TKey, TValue>();
			}
			return _dict.Values;
		}
	}

	public int Count
	{
		get
		{
			if (_dict == null)
			{
				return 0;
			}
			return _dict.Count;
		}
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

	public void CopyFrom(IDictionary<TKey, TValue> _1)
	{
		foreach (KeyValuePair<TKey, TValue> item in _1)
		{
			if (ContainsKey(item.Key))
			{
				this[item.Key] = item.Value;
			}
			else
			{
				Add(item.Key, item.Value);
			}
		}
	}

	public void CopyFrom(object _1)
	{
		if (_1 is Dictionary<TKey, TValue> dictionary)
		{
			CopyFrom(dictionary);
		}
	}

	public void CopyTo(IDictionary<TKey, TValue> _1)
	{
		using Dictionary<TKey, TValue>.Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<TKey, TValue> current = enumerator.Current;
			if (_1.ContainsKey(current.Key))
			{
				_1.set_Item(current.Key, current.Value);
			}
			else
			{
				_1.Add(current.Key, current.Value);
			}
		}
	}

	public Dictionary<TKey, TValue> Clone()
	{
		Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>(Count);
		using Dictionary<TKey, TValue>.Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<TKey, TValue> current = enumerator.Current;
			dictionary.Add(current.Key, current.Value);
		}
		return dictionary;
	}

	public bool ContainsValue(TValue _1)
	{
		if (_dict == null)
		{
			return false;
		}
		return _dict.ContainsValue(_1);
	}

	public void Add(TKey _1, TValue _1)
	{
		if (_dict == null)
		{
			_dict = new Dictionary<TKey, TValue>();
		}
		if (_keyValues == null)
		{
			_keyValues = new List<TKey>();
		}
		_keyValues.Add(_1);
		_dict.Add(_1, _1);
	}

	public void Clear()
	{
		if (_dict != null)
		{
			_dict.Clear();
		}
	}

	public bool ContainsKey(TKey _1)
	{
		if (_dict == null)
		{
			return false;
		}
		return _dict.ContainsKey(_1);
	}

	public bool Remove(TKey _1)
	{
		if (_dict == null)
		{
			return false;
		}
		return _dict.Remove(_1);
	}

	public bool TryGetValue(TKey _1, out TValue _1)
	{
		if (_dict == null)
		{
			_1 = default;
			return false;
		}
		return _dict.TryGetValue(_1, out _1);
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> _1)
	{
		if (_dict == null)
		{
			_dict = new Dictionary<TKey, TValue>();
		}
		((ICollection<KeyValuePair<TKey, TValue>>)_dict).Add(_1);
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> _1)
	{
		if (_dict == null)
		{
			return false;
		}
		return ((ICollection<KeyValuePair<TKey, TValue>>)_dict).Contains(_1);
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] _1, int _1)
	{
		if (_dict != null)
		{
			((ICollection<KeyValuePair<TKey, TValue>>)_dict).CopyTo(_1, _1);
		}
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> _1)
	{
		if (_dict == null)
		{
			return false;
		}
		return ((ICollection<KeyValuePair<TKey, TValue>>)_dict).Remove(_1);
	}

	public Dictionary<TKey, TValue>.Enumerator GetEnumerator()
	{
		if (_dict == null)
		{
			return _staticEmptyDict.GetEnumerator();
		}
		return _dict.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
	{
		return GetEnumerator();
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		if (_keys != null && _values != null)
		{
			if (_dict == null)
			{
				_dict = new Dictionary<TKey, TValue>(_keys.Length);
			}
			else
			{
				_dict.Clear();
			}
			for (int i = 0; i < _keys.Length; i++)
			{
				if (_keys[i] == null)
				{
					if (typeof(UnityEngine.Object).IsAssignableFrom(typeof(TKey)))
					{
						string text = typeof(TKey).ToString();
						if (reqReferences == null)
						{
							UnityEngine.Debug.LogError("A key of type: " + text + " requires to have a valid RequiredReferences reference");
							continue;
						}
						FieldInfo[] fields = typeof(RequiredReferences).GetFields(BindingFlags.Instance | BindingFlags.NonPublic);
						foreach (FieldInfo fieldInfo in fields)
						{
							if (fieldInfo.FieldType.ToString().Equals(text))
							{
								_keys[i] = (TKey)fieldInfo.GetValue(reqReferences);
								break;
							}
						}
						if (_keys[i] == null)
						{
							UnityEngine.Debug.LogError("Couldn't find " + text + " reference.");
							continue;
						}
					}
					else
					{
						_keys[i] = Activator.CreateInstance<TKey>();
					}
				}
				if (i < _values.Length)
				{
					_dict.set_Item(_keys[i], _values[i]);
				}
				else
				{
					_dict.set_Item(_keys[i], default(TValue));
				}
			}
		}
		_keys = null;
		_values = null;
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		if (_dict == null || _dict.Count == 0)
		{
			_keys = null;
			_values = null;
			return;
		}
		int count = _dict.Count;
		_keys = new TKey[count];
		_values = new TValue[count];
		int num = 0;
		Dictionary<TKey, TValue>.Enumerator enumerator = _dict.GetEnumerator();
		while (enumerator.MoveNext())
		{
			_keys[num] = enumerator.Current.Key;
			_values[num] = enumerator.Current.Value;
			num++;
		}
	}
}
