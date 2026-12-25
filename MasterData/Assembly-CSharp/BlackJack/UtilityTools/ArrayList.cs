using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace BlackJack.UtilityTools;

public class ArrayList<T> : IEnumerable<T>, IEnumerable
{
	private bool DefaultMaxCapacityIsX64 = true;

	private bool IsMaximumCapacityReached;

	public const int MAXIMUM_ARRAY_LENGTH_x64 = 2146435071;

	public const int MAXIMUM_ARRAY_LENGTH_x86 = 134217728;

	private readonly T[] _emptyArray = new T[0];

	private const int _defaultCapacity = 8;

	private T[] _collection;

	private int _size { get; set; }

	public int Count => _size;

	public int Capacity => _collection.Length;

	public bool IsEmpty => Count == 0;

	public T First
	{
		get
		{
			if (Count == 0)
			{
				throw new IndexOutOfRangeException("List is empty.");
			}
			return _collection[0];
		}
	}

	public T Last
	{
		get
		{
			if (IsEmpty)
			{
				throw new IndexOutOfRangeException("List is empty.");
			}
			return _collection[Count - 1];
		}
	}

	public T this[int p1]
	{
		get
		{
			if (p1 < 0 || p1 >= _size)
			{
				throw new IndexOutOfRangeException();
			}
			return _collection[p1];
		}
		set
		{
			if (p1 < 0 || p1 >= _size)
			{
				throw new IndexOutOfRangeException();
			}
			_collection[p1] = value;
		}
	}

	public ArrayList()
		: this(0)
	{
	}

	public ArrayList(int p1)
	{
		if (p1 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (p1 == 0)
		{
			_collection = _emptyArray;
		}
		else
		{
			_collection = new T[p1];
		}
		_size = 0;
	}

	private void _ensureCapacity(int p1)
	{
		if (_collection.Length < p1 && !IsMaximumCapacityReached)
		{
			int num = ((_collection.Length == 0) ? 8 : (_collection.Length * 2));
			int num2 = (DefaultMaxCapacityIsX64 ? 2146435071 : 134217728);
			if (num < p1)
			{
				num = p1;
			}
			if (num >= num2)
			{
				num = num2 - 1;
				IsMaximumCapacityReached = true;
			}
			_resizeCapacity(num);
		}
	}

	private void _resizeCapacity(int p1)
	{
		if (p1 == _collection.Length || p1 <= _size)
		{
			return;
		}
		try
		{
			Array.Resize(ref _collection, p1);
		}
		catch (OutOfMemoryException)
		{
			if (DefaultMaxCapacityIsX64)
			{
				DefaultMaxCapacityIsX64 = false;
				_ensureCapacity(p1);
			}
			throw;
		}
	}

	public void Add(T p1)
	{
		if (_size == _collection.Length)
		{
			_ensureCapacity(_size + 1);
		}
		_collection[_size++] = p1;
	}

	public void AddRange(IEnumerable<T> p1)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException();
		}
		if ((uint)_size + p1.Count() > 2146435071)
		{
			throw new OverflowException();
		}
		if (!p1.Any())
		{
			return;
		}
		_ensureCapacity(_size + p1.Count());
		foreach (T item in p1)
		{
			Add(item);
		}
	}

	public void AddRepeatedly(T p1, int p2)
	{
		if (p2 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if ((uint)_size + p2 > 2146435071)
		{
			throw new OverflowException();
		}
		if (p2 > 0)
		{
			_ensureCapacity(_size + p2);
			for (int i = 0; i < p2; i++)
			{
				Add(p1);
			}
		}
	}

	public void InsertAt(T p1, int p2)
	{
		if (p2 < 0 || p2 > _size)
		{
			throw new IndexOutOfRangeException("Please provide a valid index.");
		}
		if (_size == _collection.Length)
		{
			_ensureCapacity(_size + 1);
		}
		if (p2 < _size)
		{
			Array.Copy(_collection, p2, _collection, p2 + 1, _size - p2);
		}
		_collection[p2] = p1;
		_size++;
	}

	public bool Remove(T p1)
	{
		int num = IndexOf(p1);
		if (num >= 0)
		{
			RemoveAt(num);
			return true;
		}
		return false;
	}

	public void RemoveAt(int p1)
	{
		if (p1 < 0 || p1 >= _size)
		{
			throw new IndexOutOfRangeException("Please pass a valid index.");
		}
		_size--;
		if (p1 < _size)
		{
			Array.Copy(_collection, p1 + 1, _collection, p1, _size - p1);
		}
		_collection[_size] = default;
	}

	public void Clear()
	{
		if (_size > 0)
		{
			_size = 0;
			Array.Clear(_collection, 0, _size);
			_collection = _emptyArray;
		}
	}

	public void Resize(int p1)
	{
		Resize(p1, default);
	}

	public void Resize(int p1, T p2)
	{
		int count = Count;
		if (p1 < count)
		{
			_ensureCapacity(p1);
		}
		else if (p1 > count)
		{
			if (p1 > _collection.Length)
			{
				_ensureCapacity(p1 + 1);
			}
			AddRange(Enumerable.Repeat(p2, p1 - count));
		}
	}

	public void Reverse()
	{
		Reverse(0, _size);
	}

	public void Reverse(int p1, int p2)
	{
		if (p1 < 0 || p1 >= _size)
		{
			throw new IndexOutOfRangeException("Please pass a valid starting index.");
		}
		if (p2 < 0 || p1 > _size - p2)
		{
			throw new ArgumentOutOfRangeException();
		}
		Array.Reverse((Array)_collection, p1, p2);
	}

	public void ForEach(Action<T> p1)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException();
		}
		for (int i = 0; i < _size; i++)
		{
			p1(_collection[i]);
		}
	}

	public bool Contains(T p1)
	{
		if (p1 == null)
		{
			for (int i = 0; i < _size; i++)
			{
				if (_collection[i] == null)
				{
					return true;
				}
			}
		}
		else
		{
			EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
			for (int j = 0; j < _size; j++)
			{
				if (equalityComparer.Equals(_collection[j], p1))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool Contains(T p1, IEqualityComparer<T> p2)
	{
		if (p2 == null)
		{
			throw new ArgumentNullException();
		}
		if (p1 == null)
		{
			for (int i = 0; i < _size; i++)
			{
				if (_collection[i] == null)
				{
					return true;
				}
			}
		}
		else
		{
			for (int j = 0; j < _size; j++)
			{
				if (p2.Equals(_collection[j], p1))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool Exists(Predicate<T> p1)
	{
		return FindIndex(p1) != -1;
	}

	public int FindIndex(Predicate<T> p1)
	{
		return FindIndex(0, _size, p1);
	}

	public int FindIndex(int p1, Predicate<T> p2)
	{
		return FindIndex(p1, _size - p1, p2);
	}

	public int FindIndex(int p1, int p2, Predicate<T> p3)
	{
		if (p1 < 0 || p1 > _size)
		{
			throw new IndexOutOfRangeException("Please pass a valid starting index.");
		}
		if (p2 < 0 || p1 > _size - p2)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (p3 == null)
		{
			throw new ArgumentNullException();
		}
		int num = p1 + p2;
		for (int i = p1; i < num; i++)
		{
			if (p3(_collection[i]))
			{
				return i;
			}
		}
		return -1;
	}

	public int IndexOf(T p1)
	{
		return IndexOf(p1, 0, _size);
	}

	public int IndexOf(T p1, int p2)
	{
		return IndexOf(p1, p2, _size);
	}

	public int IndexOf(T p1, int p2, int p3)
	{
		if (p2 < 0 || (uint)p2 > (uint)_size)
		{
			throw new IndexOutOfRangeException("Please pass a valid starting index.");
		}
		if (p3 < 0 || p2 > _size - p3)
		{
			throw new ArgumentOutOfRangeException();
		}
		return Array.IndexOf(_collection, p1, p2, p3);
	}

	public T Find(Predicate<T> p1)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException();
		}
		for (int i = 0; i < _size; i++)
		{
			if (p1(_collection[i]))
			{
				return _collection[i];
			}
		}
		return default;
	}

	public ArrayList<T> FindAll(Predicate<T> p1)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException();
		}
		ArrayList<T> arrayList = new ArrayList<T>();
		for (int i = 0; i < _size; i++)
		{
			if (p1(_collection[i]))
			{
				arrayList.Add(_collection[i]);
			}
		}
		return arrayList;
	}

	public ArrayList<T> GetRange(int p1, int p2)
	{
		if (p1 < 0 || (uint)p1 > (uint)_size)
		{
			throw new IndexOutOfRangeException("Please provide a valid starting index.");
		}
		if (p2 < 0 || p1 > _size - p2)
		{
			throw new ArgumentOutOfRangeException();
		}
		ArrayList<T> arrayList = new ArrayList<T>(p2);
		Array.Copy(_collection, p1, arrayList._collection, 0, p2);
		arrayList._size = p2;
		return arrayList;
	}

	public T[] ToArray()
	{
		T[] array = new T[Count];
		if (Count > 0)
		{
			Array.Copy(_collection, 0, array, 0, Count);
		}
		return array;
	}

	public List<T> ToList()
	{
		List<T> list = new List<T>(Count);
		if (Count > 0)
		{
			for (int i = 0; i < Count; i++)
			{
				list.Add(_collection[i]);
			}
		}
		return list;
	}

	public string ToHumanReadable(bool p1 = false)
	{
		int num = 0;
		string text = string.Empty;
		string text2 = ((!p1) ? "" : "\t");
		for (num = 0; num < Count; num++)
		{
			text = $"{text}{text2}[{num}] => {_collection[num]}\r\n";
		}
		if (p1)
		{
			text = $"ArrayList of count: {Count}.\r\n(\r\n{text})";
		}
		return text;
	}

	public IEnumerator<T> GetEnumerator()
	{
		for (int i = 0; i < Count; i++)
		{
			yield return _collection[i];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
