using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public class BinaryMinHeap<T> : IMinHeap<T> where T : IComparable<T>
{
	private Comparer<T> _heapComparer = Comparer<T>.Default;

	private ArrayList<T> _collection { get; set; }

	public int Count => _collection.Count;

	public bool IsEmpty => _collection.Count == 0;

	public T this[int _1]
	{
		get
		{
			if (_1 < 0 || _1 > Count || Count == 0)
			{
				throw new IndexOutOfRangeException();
			}
			return _collection[_1];
		}
		set
		{
			if (_1 < 0 || _1 >= Count)
			{
				throw new IndexOutOfRangeException();
			}
			_collection[_1] = value;
			if (_heapComparer.Compare(_collection[_1], _collection[0]) <= 0)
			{
				_collection.Swap(0, _1);
				_buildMinHeap();
			}
		}
	}

	public BinaryMinHeap()
		: this(0, (Comparer<T>)null)
	{
	}

	public BinaryMinHeap(Comparer<T> _1)
		: this(0, _1)
	{
	}

	public BinaryMinHeap(int _1, Comparer<T> _1)
	{
		_collection = new ArrayList<T>(_1);
		_heapComparer = _1 ?? Comparer<T>.Default;
	}

	private void _buildMinHeap()
	{
		int num = _collection.Count - 1;
		for (int num2 = num / 2; num2 >= 0; num2--)
		{
			_minHeapify(num2, num);
		}
	}

	private void _minHeapify(int _1, int _1)
	{
		int num = _1 * 2 + 1;
		int num2 = num + 1;
		int num3 = _1;
		if (num <= _1 && _heapComparer.Compare(_collection[num], _collection[_1]) < 0)
		{
			num3 = num;
		}
		if (num2 <= _1 && _heapComparer.Compare(_collection[num2], _collection[num3]) < 0)
		{
			num3 = num2;
		}
		if (num3 != _1)
		{
			_collection.Swap(_1, num3);
			_minHeapify(num3, _1);
		}
	}

	public void Initialize(IList<T> _1)
	{
		if (_1.Count > 0)
		{
			_collection = new ArrayList<T>(_1.Count);
			for (int i = 0; i < _1.Count; i++)
			{
				_collection.InsertAt(_1.get_Item(i), i);
			}
			_buildMinHeap();
		}
	}

	public void Add(T _1)
	{
		if (IsEmpty)
		{
			_collection.Add(_1);
			return;
		}
		_collection.Add(_1);
		_buildMinHeap();
	}

	public T Peek()
	{
		if (IsEmpty)
		{
			throw new Exception("Heap is empty.");
		}
		return _collection.First;
	}

	public void RemoveMin()
	{
		if (IsEmpty)
		{
			throw new Exception("Heap is empty.");
		}
		int num = 0;
		int num2 = _collection.Count - 1;
		_collection.Swap(num, num2);
		_collection.RemoveAt(num2);
		num2--;
		_minHeapify(0, num2);
	}

	public T ExtractMin()
	{
		T result = Peek();
		RemoveMin();
		return result;
	}

	public void Clear()
	{
		if (!IsEmpty)
		{
			_collection.Clear();
		}
	}

	public void RebuildHeap()
	{
		_buildMinHeap();
	}

	public T[] ToArray()
	{
		return _collection.ToArray();
	}

	public List<T> ToList()
	{
		return _collection.ToList();
	}

	public BinaryMinHeap<T> Union(ref BinaryMinHeap<T> _1, ref BinaryMinHeap<T> _1)
	{
		if (_1 == null || _1 == null)
		{
			throw new ArgumentNullException("Null heaps are not allowed.");
		}
		BinaryMinHeap<T> binaryMinHeap = new BinaryMinHeap<T>(_1.Count + _1.Count, Comparer<T>.Default);
		while (!_1.IsEmpty)
		{
			binaryMinHeap.Add(_1.ExtractMin());
		}
		while (!_1.IsEmpty)
		{
			binaryMinHeap.Add(_1.ExtractMin());
		}
		_1 = (_1 = null);
		return binaryMinHeap;
	}

	public IMaxHeap<T> ToMaxHeap()
	{
		BinaryMaxHeap<T> binaryMaxHeap = new BinaryMaxHeap<T>(Count, _heapComparer);
		binaryMaxHeap.Initialize(_collection.ToArray());
		return binaryMaxHeap;
	}
}
