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

	public T this[int _1]
	{
		get
		{
			if (_1 < 0 || _1 >= _size)
			{
				throw new IndexOutOfRangeException();
			}
			return _collection[_1];
		}
		set
		{
			if (_1 < 0 || _1 >= _size)
			{
				throw new IndexOutOfRangeException();
			}
			_collection[_1] = value;
		}
	}

	public ArrayList()
		: this(0)
	{
	}

	public ArrayList(int _1)
	{
		if (_1 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_1 == 0)
		{
			_collection = _emptyArray;
		}
		else
		{
			_collection = new T[_1];
		}
		_size = 0;
	}

	private void _ensureCapacity(int _1)
	{
		if (_collection.Length < _1 && !IsMaximumCapacityReached)
		{
			int num = ((_collection.Length == 0) ? 8 : (_collection.Length * 2));
			int num2 = (DefaultMaxCapacityIsX64 ? 2146435071 : 134217728);
			if (num < _1)
			{
				num = _1;
			}
			if (num >= num2)
			{
				num = num2 - 1;
				IsMaximumCapacityReached = true;
			}
			_resizeCapacity(num);
		}
	}

	private void _resizeCapacity(int _1)
	{
		if (_1 == _collection.Length || _1 <= _size)
		{
			return;
		}
		try
		{
			Array.Resize(ref _collection, _1);
		}
		catch (OutOfMemoryException)
		{
			if (DefaultMaxCapacityIsX64)
			{
				DefaultMaxCapacityIsX64 = false;
				_ensureCapacity(_1);
			}
			throw;
		}
	}

	public void Add(T _1)
	{
		if (_size == _collection.Length)
		{
			_ensureCapacity(_size + 1);
		}
		_collection[_size++] = _1;
	}

	public void AddRange(IEnumerable<T> _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException();
		}
		if ((uint)_size + _1.Count() > 2146435071)
		{
			throw new OverflowException();
		}
		if (!_1.Any())
		{
			return;
		}
		_ensureCapacity(_size + _1.Count());
		foreach (T item in _1)
		{
			Add(item);
		}
	}

	public void AddRepeatedly(T _1, int _1)
	{
		if (_1 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if ((uint)_size + _1 > 2146435071)
		{
			throw new OverflowException();
		}
		if (_1 > 0)
		{
			_ensureCapacity(_size + _1);
			for (int i = 0; i < _1; i++)
			{
				Add(_1);
			}
		}
	}

	public void InsertAt(T _1, int _1)
	{
		if (_1 < 0 || _1 > _size)
		{
			throw new IndexOutOfRangeException("Please provide a valid index.");
		}
		if (_size == _collection.Length)
		{
			_ensureCapacity(_size + 1);
		}
		if (_1 < _size)
		{
			Array.Copy(_collection, _1, _collection, _1 + 1, _size - _1);
		}
		_collection[_1] = _1;
		_size++;
	}

	public bool Remove(T _1)
	{
		int num = IndexOf(_1);
		if (num >= 0)
		{
			RemoveAt(num);
			return true;
		}
		return false;
	}

	public void RemoveAt(int _1)
	{
		if (_1 < 0 || _1 >= _size)
		{
			throw new IndexOutOfRangeException("Please pass a valid index.");
		}
		_size--;
		if (_1 < _size)
		{
			Array.Copy(_collection, _1 + 1, _collection, _1, _size - _1);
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

	public void Resize(int _1)
	{
		Resize(_1, default);
	}

	public void Resize(int _1, T _1)
	{
		int count = Count;
		if (_1 < count)
		{
			_ensureCapacity(_1);
		}
		else if (_1 > count)
		{
			if (_1 > _collection.Length)
			{
				_ensureCapacity(_1 + 1);
			}
			AddRange(Enumerable.Repeat(_1, _1 - count));
		}
	}

	public void Reverse()
	{
		Reverse(0, _size);
	}

	public void Reverse(int _1, int _1)
	{
		if (_1 < 0 || _1 >= _size)
		{
			throw new IndexOutOfRangeException("Please pass a valid starting index.");
		}
		if (_1 < 0 || _1 > _size - _1)
		{
			throw new ArgumentOutOfRangeException();
		}
		Array.Reverse((Array)_collection, _1, _1);
	}

	public void ForEach(Action<T> _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException();
		}
		for (int i = 0; i < _size; i++)
		{
			_1(_collection[i]);
		}
	}

	public bool Contains(T _1)
	{
		if (_1 == null)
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
				if (equalityComparer.Equals(_collection[j], _1))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool Contains(T _1, IEqualityComparer<T> _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException();
		}
		if (_1 == null)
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
				if (_1.Equals(_collection[j], _1))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool Exists(Predicate<T> _1)
	{
		return FindIndex(_1) != -1;
	}

	public int FindIndex(Predicate<T> _1)
	{
		return FindIndex(0, _size, _1);
	}

	public int FindIndex(int _1, Predicate<T> _1)
	{
		return FindIndex(_1, _size - _1, _1);
	}

	public int FindIndex(int _1, int _1, Predicate<T> _1)
	{
		if (_1 < 0 || _1 > _size)
		{
			throw new IndexOutOfRangeException("Please pass a valid starting index.");
		}
		if (_1 < 0 || _1 > _size - _1)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_1 == null)
		{
			throw new ArgumentNullException();
		}
		int num = _1 + _1;
		for (int i = _1; i < num; i++)
		{
			if (_1(_collection[i]))
			{
				return i;
			}
		}
		return -1;
	}

	public int IndexOf(T _1)
	{
		return IndexOf(_1, 0, _size);
	}

	public int IndexOf(T _1, int _1)
	{
		return IndexOf(_1, _1, _size);
	}

	public int IndexOf(T _1, int _1, int _1)
	{
		if (_1 < 0 || (uint)_1 > (uint)_size)
		{
			throw new IndexOutOfRangeException("Please pass a valid starting index.");
		}
		if (_1 < 0 || _1 > _size - _1)
		{
			throw new ArgumentOutOfRangeException();
		}
		return Array.IndexOf(_collection, _1, _1, _1);
	}

	public T Find(Predicate<T> _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException();
		}
		for (int i = 0; i < _size; i++)
		{
			if (_1(_collection[i]))
			{
				return _collection[i];
			}
		}
		return default;
	}

	public ArrayList<T> FindAll(Predicate<T> _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException();
		}
		ArrayList<T> arrayList = new ArrayList<T>();
		for (int i = 0; i < _size; i++)
		{
			if (_1(_collection[i]))
			{
				arrayList.Add(_collection[i]);
			}
		}
		return arrayList;
	}

	public ArrayList<T> GetRange(int _1, int _1)
	{
		if (_1 < 0 || (uint)_1 > (uint)_size)
		{
			throw new IndexOutOfRangeException("Please provide a valid starting index.");
		}
		if (_1 < 0 || _1 > _size - _1)
		{
			throw new ArgumentOutOfRangeException();
		}
		ArrayList<T> arrayList = new ArrayList<T>(_1);
		Array.Copy(_collection, _1, arrayList._collection, 0, _1);
		arrayList._size = _1;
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

	public string ToHumanReadable(bool _1 = false)
	{
		int num = 0;
		string text = string.Empty;
		string text2 = ((!_1) ? "" : "\t");
		for (num = 0; num < Count; num++)
		{
			text = $"{text}{text2}[{num}] => {_collection[num]}\r\n";
		}
		if (_1)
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
