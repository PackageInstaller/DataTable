using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public static class LinkedListExtensions
{
	public static LinkedListNode<T> Find<T>(this LinkedList<T> _1, Predicate<T> _1)
	{
		LinkedListNode<T> linkedListNode = _1.First;
		while (linkedListNode != null && !_1(linkedListNode.Value))
		{
			linkedListNode = linkedListNode.Next;
		}
		return linkedListNode;
	}

	public static LinkedListNode<T> AddAfterFromLast<T>(this LinkedList<T> _1, T _1, Predicate<T> _1)
	{
		return _1?.AddAfterFromSpecific(_1, _1.Last, _1);
	}

	public static LinkedListNode<T> AddAfterFromSpecific<T>(this LinkedList<T> _1, T _1, LinkedListNode<T> _1, Predicate<T> _1)
	{
		if (_1 == null)
		{
			return null;
		}
		for (LinkedListNode<T> linkedListNode = _1; linkedListNode != null; linkedListNode = linkedListNode.Previous)
		{
			if (_1(linkedListNode.Value))
			{
				return _1.AddAfter(linkedListNode, _1);
			}
		}
		return _1.AddFirst(_1);
	}

	public static void CorrectNode<T>(this LinkedList<T> _1, LinkedListNode<T> _1, Predicate<T> _1)
	{
		LinkedListNode<T> previous = _1.Previous;
		if (previous == null)
		{
			return;
		}
		while (previous != null)
		{
			if (_1(previous.Value))
			{
				if (_1.Previous != previous)
				{
					_1.Remove(_1);
					_1.AddAfter(previous, _1);
				}
				return;
			}
			previous = previous.Previous;
		}
		_1.Remove(_1);
		_1.AddFirst(_1);
	}
}
