using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public class MinPriorityQueue<TKey, TPriority> where TKey : IComparable<TKey> where TPriority : IComparable<TPriority>
{
	private Dictionary<TKey, long> _keys { get; set; }

	private BinaryMinHeap<PriorityQueueNode<TKey, TPriority>> _heap { get; set; }

	private Comparer<PriorityQueueNode<TKey, TPriority>> _priorityComparer { get; set; }

	public int Count => _heap.Count;

	public bool IsEmpty => _heap.IsEmpty;

	public TPriority DefaultMaxPriority
	{
		get
		{
			object obj = default(TPriority);
			switch (Type.GetTypeCode(typeof(TPriority)))
			{
			case TypeCode.Byte:
				obj = byte.MaxValue;
				break;
			case TypeCode.Char:
				obj = '\uffff';
				break;
			case TypeCode.DateTime:
				obj = DateTime.MaxValue;
				break;
			case TypeCode.Decimal:
				obj = decimal.MaxValue;
				break;
			case TypeCode.Double:
				obj = decimal.MaxValue;
				break;
			case TypeCode.Int16:
				obj = short.MaxValue;
				break;
			case TypeCode.Int32:
				obj = int.MaxValue;
				break;
			case TypeCode.Int64:
				obj = long.MaxValue;
				break;
			case TypeCode.SByte:
				obj = sbyte.MaxValue;
				break;
			case TypeCode.Single:
				obj = float.MaxValue;
				break;
			case TypeCode.UInt16:
				obj = ushort.MaxValue;
				break;
			case TypeCode.UInt32:
				obj = uint.MaxValue;
				break;
			case TypeCode.UInt64:
				obj = ulong.MaxValue;
				break;
			}
			return (TPriority)obj;
		}
	}

	public MinPriorityQueue()
		: this(0u, (Comparer<PriorityQueueNode<TKey, TPriority>>)null)
	{
	}

	public MinPriorityQueue(uint _1)
		: this(_1, (Comparer<PriorityQueueNode<TKey, TPriority>>)null)
	{
	}

	public MinPriorityQueue(uint _1, Comparer<PriorityQueueNode<TKey, TPriority>> _1)
	{
		if (!_validPriorityType())
		{
			throw new NotSupportedException("The priority type is not supported.");
		}
		if (_1 == null)
		{
			_priorityComparer = Comparer<PriorityQueueNode<TKey, TPriority>>.Default;
		}
		else
		{
			_priorityComparer = _1;
		}
		_keys = new Dictionary<TKey, long>();
		_heap = new BinaryMinHeap<PriorityQueueNode<TKey, TPriority>>((int)_1, _priorityComparer);
	}

	private bool _validPriorityType()
	{
		bool flag = false;
		TypeCode typeCode = Type.GetTypeCode(typeof(TPriority));
		if ((uint)(typeCode - 4) <= 11u)
		{
			return true;
		}
		return false;
	}

	public TKey PeekAtMinPriority()
	{
		if (_heap.IsEmpty)
		{
			throw new ArgumentOutOfRangeException("Queue is empty.");
		}
		return _heap.Peek().Key;
	}

	public bool Contains(TKey _1)
	{
		return _keys.ContainsKey(_1);
	}

	public void Enqueue(TKey _1)
	{
		Enqueue(_1, DefaultMaxPriority);
	}

	public void Enqueue(TKey _1, TPriority _1)
	{
		PriorityQueueNode<TKey, TPriority> priorityQueueNode = new PriorityQueueNode<TKey, TPriority>(_1, _1);
		_heap.Add(priorityQueueNode);
		if (_keys.ContainsKey(_1))
		{
			_keys.get_Item(_1)++;
		}
		else
		{
			_keys.Add(_1, 1L);
		}
	}

	public TKey DequeueMin()
	{
		if (_heap.IsEmpty)
		{
			return default;
		}
		TKey key = _heap.ExtractMin().Key;
		_keys.set_Item(key, _keys.get_Item(key) - 1);
		if (_keys.get_Item(key) == 0L)
		{
			_keys.Remove(key);
		}
		return key;
	}

	public void UpdatePriority(TKey _1, TPriority _1)
	{
		if (_heap.IsEmpty)
		{
			throw new ArgumentOutOfRangeException("Queue is empty.");
		}
		if (!_keys.ContainsKey(_1))
		{
			throw new KeyNotFoundException();
		}
		int i;
		for (i = 0; i < _heap.Count && !_heap[i].Key.Equals(_1); i++)
		{
		}
		_heap[i].Priority = _1;
	}

	public void Clear()
	{
		_heap.Clear();
		_keys.Clear();
	}

	public void RebuildHeap()
	{
		_heap.RebuildHeap();
	}
}
