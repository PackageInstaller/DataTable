using System;
using System.Collections.Generic;

namespace BlackJack.UtilityTools;

public static class LinkedListExtensions
{
	public static LinkedListNode<T> Find<T>(this LinkedList<T> p1, Predicate<T> p2)
	{
		LinkedListNode<T> linkedListNode = p1.First;
		while (linkedListNode != null && !p2(linkedListNode.Value))
		{
			linkedListNode = linkedListNode.Next;
		}
		return linkedListNode;
	}

	public static LinkedListNode<T> AddAfterFromLast<T>(this LinkedList<T> p1, T p2, Predicate<T> p3)
	{
		return p1?.AddAfterFromSpecific(p2, p1.Last, p3);
	}

	public static LinkedListNode<T> AddAfterFromSpecific<T>(this LinkedList<T> p1, T p2, LinkedListNode<T> p3, Predicate<T> p4)
	{
		if (p1 == null)
		{
			return null;
		}
		for (LinkedListNode<T> linkedListNode = p3; linkedListNode != null; linkedListNode = linkedListNode.Previous)
		{
			if (p4(linkedListNode.Value))
			{
				return p1.AddAfter(linkedListNode, p2);
			}
		}
		return p1.AddFirst(p2);
	}

	public static void CorrectNode<T>(this LinkedList<T> p1, LinkedListNode<T> p2, Predicate<T> p3)
	{
		LinkedListNode<T> previous = p2.Previous;
		if (previous == null)
		{
			return;
		}
		while (previous != null)
		{
			if (p3(previous.Value))
			{
				if (p2.Previous != previous)
				{
					p1.Remove(p2);
					p1.AddAfter(previous, p2);
				}
				return;
			}
			previous = previous.Previous;
		}
		p1.Remove(p2);
		p1.AddFirst(p2);
	}
}
