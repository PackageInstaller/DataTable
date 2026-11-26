using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Core.Collection;

public struct ConfigArray<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T> where T : unmanaged
{
	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private ConfigArray<T> _array;

		private int _length;

		private int _index;

		private int _pointer;

		private T _current;

		public T Current => _current;

		object IEnumerator.Current => _current;

		public Enumerator(ConfigArray<T> array)
		{
			_array = array;
			_length = _array.Length;
			_index = -1;
			_pointer = _array._pointer + 4;
			_current = default;
		}

		public unsafe bool MoveNext()
		{
			if (++_index < _length)
			{
				_current = AzurConfigReadHelper.Read<T>(_pointer);
				_pointer += sizeof(T);
				return true;
			}
			return false;
		}

		public void Reset()
		{
			_index = -1;
			_pointer = _array._pointer + 4;
			_current = default;
		}

		public void Dispose()
		{
		}
	}

	private int _pointer;

	public int pointerOffset => _pointer;

	public int Length
	{
		get
		{
			if (_pointer <= 0)
			{
				return 0;
			}
			return AzurConfigReadHelper.ReadInt32(_pointer);
		}
	}

	public int Count
	{
		get
		{
			if (_pointer <= 0)
			{
				return 0;
			}
			return AzurConfigReadHelper.ReadInt32(_pointer);
		}
	}

	public unsafe T this[int index]
	{
		get
		{
			if (index < 0 || index >= Length)
			{
				throw new IndexOutOfRangeException($"{index} is out of range [0, {Length})!");
			}
			return AzurConfigReadHelper.Read<T>(_pointer + 4 + index * sizeof(T));
		}
	}

	public ConfigArray(int arrayPosition)
	{
		_pointer = arrayPosition;
	}

	public static bool operator ==(ConfigArray<T> a, ConfigArray<T> b)
	{
		return a._pointer == b._pointer;
	}

	public static bool operator !=(ConfigArray<T> a, ConfigArray<T> b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigArray<T>? a, ConfigArray<T>? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return b.Value._pointer == 0;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return a.Value._pointer == 0;
		}
		return a.Value._pointer == b.Value._pointer;
	}

	public static bool operator !=(ConfigArray<T>? a, ConfigArray<T>? b)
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
