using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public class BinaryMaxHeap<T> : IMaxHeap<T> where T : IComparable<T>
{
	private Comparer<T> _heapComparer = Comparer<T>.Default;

	private ArrayList<T> _collection { get; set; }

	public int Count => _collection.Count;

	public bool IsEmpty => _collection.Count == 0;

	public T this[int p1]
	{
		get
		{
			if (p1 < 0 || p1 > Count || Count == 0)
			{
				throw new IndexOutOfRangeException();
			}
			return _collection[p1];
		}
		set
		{
			if (p1 < 0 || p1 >= Count)
			{
				throw new IndexOutOfRangeException();
			}
			_collection[p1] = value;
			if (_heapComparer.Compare(_collection[p1], _collection[0]) >= 0)
			{
				_collection.Swap(0, p1);
				_buildMaxHeap();
			}
		}
	}

	public BinaryMaxHeap()
		: this(0, (Comparer<T>)null)
	{
	}

	public BinaryMaxHeap(Comparer<T> p1)
		: this(0, p1)
	{
	}

	public BinaryMaxHeap(int p1, Comparer<T> p2)
	{
		_collection = new ArrayList<T>(p1);
		_heapComparer = p2 ?? Comparer<T>.Default;
	}

	private void _buildMaxHeap()
	{
		int num = _collection.Count - 1;
		for (int num2 = num / 2; num2 >= 0; num2--)
		{
			_maxHeapify(num2, num);
		}
	}

	private void _maxHeapify(int p1, int p2)
	{
		int num = p1 * 2 + 1;
		int num2 = num + 1;
		int num3 = p1;
		if (num <= p2 && _heapComparer.Compare(_collection[num], _collection[p1]) > 0)
		{
			num3 = num;
		}
		if (num2 <= p2 && _heapComparer.Compare(_collection[num2], _collection[num3]) > 0)
		{
			num3 = num2;
		}
		if (num3 != p1)
		{
			_collection.Swap(p1, num3);
			_maxHeapify(num3, p2);
		}
	}

	public void Initialize(IList<T> p1)
	{
		if (p1.Count > 0)
		{
			_collection = new ArrayList<T>(p1.Count);
			for (int i = 0; i < p1.Count; i++)
			{
				_collection.InsertAt(p1.get_Item(i), i);
			}
			_buildMaxHeap();
		}
	}

	public void Add(T p1)
	{
		if (IsEmpty)
		{
			_collection.Add(p1);
			return;
		}
		_collection.Add(p1);
		_buildMaxHeap();
	}

	public T Peek()
	{
		if (IsEmpty)
		{
			throw new Exception("Heap is empty.");
		}
		return _collection.First;
	}

	public void RemoveMax()
	{
		if (IsEmpty)
		{
			throw new Exception("Heap is empty.");
		}
		int p = 0;
		int num = _collection.Count - 1;
		_collection.Swap(p, num);
		_collection.RemoveAt(num);
		num--;
		_maxHeapify(0, num);
	}

	public T ExtractMax()
	{
		T result = Peek();
		RemoveMax();
		return result;
	}

	public void Clear()
	{
		if (IsEmpty)
		{
			throw new Exception("Heap is empty.");
		}
		_collection.Clear();
	}

	public void RebuildHeap()
	{
		_buildMaxHeap();
	}

	public T[] ToArray()
	{
		return _collection.ToArray();
	}

	public List<T> ToList()
	{
		return _collection.ToList();
	}

	public BinaryMaxHeap<T> Union(ref BinaryMaxHeap<T> p1, ref BinaryMaxHeap<T> p2)
	{
		if (p1 == null || p2 == null)
		{
			throw new ArgumentNullException("Null heaps are not allowed.");
		}
		BinaryMaxHeap<T> binaryMaxHeap = new BinaryMaxHeap<T>(p1.Count + p2.Count, Comparer<T>.Default);
		while (!p1.IsEmpty)
		{
			binaryMaxHeap.Add(p1.ExtractMax());
		}
		while (!p2.IsEmpty)
		{
			binaryMaxHeap.Add(p2.ExtractMax());
		}
		p1 = (p2 = null);
		return binaryMaxHeap;
	}

	public IMinHeap<T> ToMinHeap()
	{
		BinaryMinHeap<T> binaryMinHeap = new BinaryMinHeap<T>(Count, _heapComparer);
		binaryMinHeap.Initialize(_collection.ToArray());
		return binaryMinHeap;
	}
}
