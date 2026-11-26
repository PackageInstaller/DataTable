using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.UI;

public sealed class ObservableDictionary<TKey, TValue> : ObservableBase<Dictionary<TKey, TValue>>
{
	public int Count => _value?.Count ?? 0;

	public TValue this[TKey key]
	{
		get
		{
			if (_value == null)
			{
				throw new InvalidOperationException("ObservableDictionary is null");
			}
			return _value.get_Item(key);
		}
		set
		{
			if (CheckValid())
			{
				_value.set_Item(key, value);
				Notify(_value, _value);
			}
		}
	}

	public ObservableDictionary()
		: base((Dictionary<TKey, TValue>)null)
	{
		_value = AzurCollectionPool<Dictionary<TKey, TValue>, KeyValuePair<TKey, TValue>>.Get();
	}

	public override void ReleaseValue()
	{
		if (_value != null)
		{
			AzurCollectionPool<Dictionary<TKey, TValue>, KeyValuePair<TKey, TValue>>.Release(_value);
			_value = null;
		}
	}

	public override void ResetValue()
	{
		Clear();
	}

	private bool CheckValid()
	{
		if (_value == null)
		{
			MJLog.LogError("ObservableDictionary has not been initialized!!");
			return false;
		}
		return true;
	}

	public void Add(TKey key, TValue value)
	{
		if (CheckValid())
		{
			_value.Add(key, value);
			Notify(_value, _value);
		}
	}

	public void AddRange(IEnumerable<KeyValuePair<TKey, TValue>> pairs)
	{
		if (!CheckValid() || pairs == null)
		{
			return;
		}
		bool flag = false;
		foreach (KeyValuePair<TKey, TValue> pair in pairs)
		{
			_value.set_Item(pair.Key, pair.Value);
			flag = true;
		}
		if (flag)
		{
			Notify(_value, _value);
		}
	}

	public bool Remove(TKey key)
	{
		if (_value == null)
		{
			return false;
		}
		bool flag = _value.Remove(key);
		if (flag)
		{
			Notify(_value, _value);
		}
		return flag;
	}

	public int RemoveAll(Predicate<KeyValuePair<TKey, TValue>> match)
	{
		if (!CheckValid())
		{
			return 0;
		}
		if (match == null)
		{
			return 0;
		}
		int num = 0;
		List<TKey> list = new List<TKey>();
		foreach (KeyValuePair<TKey, TValue> item in _value)
		{
			if (match(item))
			{
				list.Add(item.Key);
			}
		}
		foreach (TKey item2 in list)
		{
			_value.Remove(item2);
			num++;
		}
		if (num > 0)
		{
			Notify(_value, _value);
		}
		return num;
	}

	public void Clear()
	{
		if (_value != null && _value.Count != 0)
		{
			_value.Clear();
			Notify(_value, _value);
		}
	}

	public void Replace(Dictionary<TKey, TValue> newDict)
	{
		_value = newDict;
		Notify(_value, _value);
	}

	public bool ContainsKey(TKey key)
	{
		if (_value != null)
		{
			return _value.ContainsKey(key);
		}
		return false;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		if (_value == null)
		{
			value = default;
			return false;
		}
		return _value.TryGetValue(key, out value);
	}
}
