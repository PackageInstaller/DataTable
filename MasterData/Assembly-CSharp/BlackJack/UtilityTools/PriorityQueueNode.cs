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

	public PriorityQueueNode(TKey p1, TPriority p2)
	{
		Key = p1;
		Priority = p2;
	}

	public int CompareTo(PriorityQueueNode<TKey, TPriority> p1)
	{
		if (p1 == null)
		{
			return -1;
		}
		return Priority.CompareTo(p1.Priority);
	}
}
