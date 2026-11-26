using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.UI;

public sealed class ObservableArray<T> : ObservableBase<T[]>
{
	public int Length => _value?.Length ?? 0;

	public T this[int index]
	{
		get
		{
			if (_value == null)
			{
				throw new InvalidOperationException("ObservableArray is null");
			}
			return _value[index];
		}
		set
		{
			if (CheckValid() && !EqualityComparer<T>.Default.Equals(_value[index], value))
			{
				_value[index] = value;
				Notify(_value, _value);
			}
		}
	}

	public ObservableArray(int capacity)
		: base((T[])null)
	{
		_value = AzurArrayPool<T>.GetWithExactLength(capacity);
		Clear();
	}

	public override void ReleaseValue()
	{
		if (_value != null)
		{
			AzurArrayPool<T>.Instance.Release(ref _value);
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
			MJLog.LogError("ObservableArray has not been initialized!!");
			return false;
		}
		return true;
	}

	public void Replace(T[] newArray)
	{
		_value = newArray;
		Notify(_value, _value);
	}

	public void Resize(int newLength)
	{
		if (CheckValid())
		{
			if (newLength < 0)
			{
				throw new ArgumentOutOfRangeException("newLength");
			}
			if (_value.Length != newLength)
			{
				T[] array = new T[newLength];
				Array.Copy(_value, array, Math.Min(_value.Length, newLength));
				_value = array;
				Notify(_value, _value);
			}
		}
	}

	public void SetRange(int startIndex, T[] source)
	{
		if (CheckValid() && source != null && source.Length != 0)
		{
			if (startIndex < 0 || startIndex + source.Length > _value.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			Array.Copy(source, 0, _value, startIndex, source.Length);
			Notify(_value, _value);
		}
	}

	public int IndexOf(T item)
	{
		if (_value == null)
		{
			return -1;
		}
		return Array.IndexOf(_value, item);
	}

	public bool Contains(T item)
	{
		return IndexOf(item) >= 0;
	}

	public void Clear()
	{
		if (_value != null && _value.Length != 0)
		{
			Array.Clear(_value, 0, _value.Length);
			Notify(_value, _value);
		}
	}
}
