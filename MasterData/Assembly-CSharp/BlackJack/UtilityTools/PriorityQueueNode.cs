using System;

namespace BlackJack.UtilityTools;

public class PriorityQueueNode<TKey, TPriority> : IComparable<PriorityQueueNode<TKey, TPriority>> where TKey : IComparable<TKey> where TPriority : IComparable<TPriority>
{
	public TKey Key { get; set; }

	public TPriority Priority { get; set; }

	public PriorityQueueNode()
		: this(default(TKey), default(TPriority))
	{
	}

	public PriorityQueueNode(TKey _1, TPriority _1)
	{
		Key = _1;
		Priority = _1;
	}

	public int CompareTo(PriorityQueueNode<TKey, TPriority> _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		return Priority.CompareTo(_1.Priority);
	}
}
