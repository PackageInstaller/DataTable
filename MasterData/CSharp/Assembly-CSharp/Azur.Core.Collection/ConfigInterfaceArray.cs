using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Core.Collection;

public struct ConfigInterfaceArray<T>(ConfigArray<UObjectId> uidArray) : IEnumerable<T>, IEnumerable where T : IAzurConfig
{
	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private ConfigInterfaceArray<T> _array;

		private int _length;

		private int _index;

		private T _current;

		private ConfigInterfaceHandle _handle;

		public T Current => _current;

		object IEnumerator.Current => _current;

		public Enumerator(ConfigInterfaceArray<T> array)
		{
			_array = array;
			_length = _array.Length;
			_index = -1;
			_current = default;
			_handle = default;
		}

		public bool MoveNext()
		{
			_handle.Dispose();
			if (++_index < _length)
			{
				_handle = _array.GetByIndex(_index, out _current);
				return true;
			}
			return false;
		}

		public void Reset()
		{
			_index = -1;
			_current = default;
			_handle.Dispose();
		}

		public void Dispose()
		{
			Reset();
		}
	}

	private ConfigArray<UObjectId> uidArray = uidArray;

	public int Length => uidArray.Count;

	public int Count => uidArray.Count;

	public ConfigInterfaceHandle GetByIndex(int index, out T interfaceValue)
	{
		return uidArray[index].ReadAsInterface<T>(out interfaceValue);
	}

	public static bool operator ==(ConfigInterfaceArray<T> a, ConfigInterfaceArray<T> b)
	{
		return a.uidArray == b.uidArray;
	}

	public static bool operator !=(ConfigInterfaceArray<T> a, ConfigInterfaceArray<T> b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigInterfaceArray<T>? a, ConfigInterfaceArray<T>? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return b.Value.uidArray == null;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return a.Value.uidArray == null;
		}
		return a.Value.uidArray == b.Value.uidArray;
	}

	public static bool operator !=(ConfigInterfaceArray<T>? a, ConfigInterfaceArray<T>? b)
	{
		return !(a == b);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(this);
	}
}
