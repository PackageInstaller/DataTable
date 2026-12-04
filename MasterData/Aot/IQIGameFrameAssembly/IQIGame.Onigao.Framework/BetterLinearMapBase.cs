using System;
using System.Collections;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public abstract class BetterLinearMapBase<T> : IEnumerable<T>, IEnumerable, IReadOnlyCollection<T> where T : class
{
	[Serializable]
	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private readonly T[] _array;

		private readonly int _count;

		private int _index;

		private readonly int _version;

		private readonly BetterLinearMapBase<T> _parent;

		private T current;

		public T Current => current;

		object IEnumerator.Current => Current;

		internal Enumerator(BetterLinearMapBase<T> parent)
		{
			_array = parent._arrayData;
			_count = parent.IndexCount;
			_version = parent._version;
			_parent = parent;
			_index = -1;
			current = null;
		}

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			if (_parent._version != _version)
			{
				throw new InvalidOperationException("BetterLinearIdMap Collection was modified; enumeration operation may not execute.");
			}
			while (++_index < _count)
			{
				T val = _array[_index];
				if (val != null)
				{
					current = val;
					return true;
				}
			}
			return false;
		}

		void IEnumerator.Reset()
		{
			_index = -1;
			current = null;
		}
	}

	protected int _version;

	protected T[] _arrayData;

	protected Dictionary<uint, int> _indexMaping;

	protected int _lastRemoveIndex;

	public int Capacity { get; protected set; }

	public int IndexCount { get; protected set; }

	public int Count => _indexMaping.Count;

	public BetterLinearMapBase(int cap)
	{
		Capacity = cap;
		_arrayData = new T[cap];
		_lastRemoveIndex = -1;
		_indexMaping = new Dictionary<uint, int>(cap);
	}

	public bool ContainId(uint id)
	{
		return _indexMaping.ContainsKey(id);
	}

	public T GetValue(uint id)
	{
		if (_indexMaping.TryGetValue(id, out var value))
		{
			return _arrayData[value];
		}
		return null;
	}

	public T GetValueByIndex(int index)
	{
		return _arrayData[index];
	}

	protected uint AddInternal(uint id, T value)
	{
		if (_indexMaping.ContainsKey(id))
		{
			throw new ArgumentException("An element with the same ID already exists.", "id");
		}
		_version++;
		if (_lastRemoveIndex >= 0)
		{
			_arrayData[_lastRemoveIndex] = value;
			_indexMaping[id] = _lastRemoveIndex;
			_lastRemoveIndex = -1;
		}
		else
		{
			if (IndexCount > Count)
			{
				for (int i = 0; i < IndexCount; i++)
				{
					if (_arrayData[i] == null)
					{
						_arrayData[i] = value;
						_indexMaping[id] = i;
						return id;
					}
				}
			}
			else if (IndexCount >= Capacity)
			{
				ExpandCapacity();
			}
			_arrayData[IndexCount] = value;
			_indexMaping[id] = IndexCount;
			IndexCount++;
		}
		return id;
	}

	public T Remove(uint id)
	{
		if (_indexMaping.TryGetValue(id, out var value))
		{
			_version++;
			if (value == IndexCount - 1 && IndexCount > Count)
			{
				int num = value;
				while (num > 0 && _arrayData[num - 1] == null)
				{
					num--;
					IndexCount--;
				}
				_lastRemoveIndex = num;
			}
			else
			{
				_lastRemoveIndex = value;
			}
			T result = _arrayData[value];
			_arrayData[value] = null;
			_indexMaping.Remove(id);
			return result;
		}
		return null;
	}

	public virtual void Clear()
	{
		if (_indexMaping.Count > 0 || IndexCount > 0)
		{
			Array.Clear(_arrayData, 0, _arrayData.Length);
			_indexMaping.Clear();
			IndexCount = 0;
			_lastRemoveIndex = -1;
			_version++;
		}
	}

	protected void ExpandCapacity()
	{
		int num = Capacity << 1;
		T[] array = new T[num];
		_arrayData.CopyTo(array, 0);
		_arrayData = array;
		Capacity = num;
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
