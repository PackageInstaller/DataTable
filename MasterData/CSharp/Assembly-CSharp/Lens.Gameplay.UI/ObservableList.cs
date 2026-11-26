using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.UI;

public sealed class ObservableList<T> : ObservableBase<List<T>>
{
	public int Count => _value?.Count ?? 0;

	public T this[int index]
	{
		get
		{
			if (_value == null)
			{
				throw new InvalidOperationException("ObservableList is null");
			}
			return _value.get_Item(index);
		}
		set
		{
			if (CheckValid() && !EqualityComparer<T>.Default.Equals(_value.get_Item(index), value))
			{
				_value.set_Item(index, value);
				Notify(_value, _value);
			}
		}
	}

	public ObservableList()
		: base((List<T>)null)
	{
		_value = AzurCollectionPool<List<T>, T>.Get();
	}

	public override void ReleaseValue()
	{
		if (_value != null)
		{
			AzurCollectionPool<List<T>, T>.Release(_value);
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
			MJLog.LogError("ObservableList has not been initialized!!");
			return false;
		}
		return true;
	}

	public void Add(T item)
	{
		if (CheckValid())
		{
			_value.Add(item);
			Notify(_value, _value);
		}
	}

	public void AddRange(IEnumerable<T> items)
	{
		if (CheckValid() && items != null)
		{
			_value.AddRange(items);
			Notify(_value, _value);
		}
	}

	public void Insert(int index, T item)
	{
		if (CheckValid())
		{
			_value.Insert(index, item);
			Notify(_value, _value);
		}
	}

	public bool Remove(T item)
	{
		if (_value == null)
		{
			return false;
		}
		bool flag = _value.Remove(item);
		if (flag)
		{
			Notify(_value, _value);
		}
		return flag;
	}

	public void RemoveAt(int index)
	{
		if (CheckValid())
		{
			_value.RemoveAt(index);
			Notify(_value, _value);
		}
	}

	public int RemoveAll(Predicate<T> match)
	{
		if (!CheckValid())
		{
			return 0;
		}
		if (match == null)
		{
			return 0;
		}
		int num = _value.RemoveAll(match);
		if (num > 0)
		{
			Notify(_value, _value);
		}
		return num;
	}

	public void Clear(bool withNotify = true)
	{
		if (_value != null && _value.Count != 0)
		{
			_value.Clear();
			Notify(_value, _value);
		}
	}

	public void Replace(List<T> newList)
	{
		_value = newList;
		Notify(_value, _value);
	}

	public bool Contains(T item)
	{
		if (_value != null)
		{
			return _value.Contains(item);
		}
		return false;
	}

	public int IndexOf(T item)
	{
		return _value?.IndexOf(item) ?? (-1);
	}
}
