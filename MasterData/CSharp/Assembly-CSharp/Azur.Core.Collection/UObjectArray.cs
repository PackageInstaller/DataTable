using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Core.Collection;

public struct UObjectArray<T>(ConfigArray<UObjectId> uidArray) : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T> where T : unmanaged, IAzurConfig
{
	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private UObjectArray<T> _array;

		private int _length;

		private int _index;

		private T _current;

		public T Current => _current;

		object IEnumerator.Current => _current;

		public Enumerator(UObjectArray<T> array)
		{
			_array = array;
			_length = _array.Length;
			_index = -1;
			_current = default;
		}

		public bool MoveNext()
		{
			if (++_index < _length)
			{
				_current = _array[_index];
				return true;
			}
			return false;
		}

		public void Reset()
		{
			_index = -1;
			_current = default;
		}

		public void Dispose()
		{
		}
	}

	private ConfigArray<UObjectId> uidArray = uidArray;

	public int Length => uidArray.Count;

	public int Count => uidArray.Count;

	public T this[int index] => ConfigUObjectTable.GetConfig<T>(uidArray[index]);

	public static bool operator ==(UObjectArray<T> a, UObjectArray<T> b)
	{
		return a.uidArray == b.uidArray;
	}

	public static bool operator !=(UObjectArray<T> a, UObjectArray<T> b)
	{
		return !(a == b);
	}

	public static bool operator ==(UObjectArray<T>? a, UObjectArray<T>? b)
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

	public static bool operator !=(UObjectArray<T>? a, UObjectArray<T>? b)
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
