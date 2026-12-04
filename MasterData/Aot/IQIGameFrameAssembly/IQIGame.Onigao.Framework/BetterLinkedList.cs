using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class BetterLinkedList<T>
{
	private BetterLinkedListNode<T> head;

	private BetterLinkedListNode<T> tail;

	public T First
	{
		get
		{
			if (head == null)
			{
				throw new InvalidOperationException("List is empty.");
			}
			return head.value;
		}
	}

	public T Last
	{
		get
		{
			if (tail == null)
			{
				throw new InvalidOperationException("List is empty.");
			}
			return tail.value;
		}
	}

	public BetterLinkedListNode<T> FirstNode => head;

	public BetterLinkedListNode<T> LastNode => tail;

	public int Count { get; private set; }

	public BetterLinkedListNode<T> AddAfter(BetterLinkedListNode<T> node, T value)
	{
		if (node == null)
		{
			return AddFirst(value);
		}
		BetterLinkedListNode<T> betterLinkedListNode = ClassPool.Get<BetterLinkedListNode<T>>();
		betterLinkedListNode.value = value;
		betterLinkedListNode.prev = node;
		betterLinkedListNode.next = node.next;
		if (node.next != null)
		{
			node.next.prev = betterLinkedListNode;
		}
		else
		{
			tail = betterLinkedListNode;
		}
		node.next = betterLinkedListNode;
		Count++;
		return betterLinkedListNode;
	}

	public BetterLinkedListNode<T> AddBefore(BetterLinkedListNode<T> node, T value)
	{
		if (node == null)
		{
			return AddLast(value);
		}
		BetterLinkedListNode<T> betterLinkedListNode = ClassPool.Get<BetterLinkedListNode<T>>();
		betterLinkedListNode.value = value;
		betterLinkedListNode.prev = node.prev;
		betterLinkedListNode.next = node;
		if (node.prev != null)
		{
			node.prev.next = betterLinkedListNode;
		}
		else
		{
			head = betterLinkedListNode;
		}
		node.prev = betterLinkedListNode;
		Count++;
		return betterLinkedListNode;
	}

	public BetterLinkedListNode<T> AddFirst(T value)
	{
		BetterLinkedListNode<T> betterLinkedListNode = ClassPool.Get<BetterLinkedListNode<T>>();
		betterLinkedListNode.value = value;
		if (head == null)
		{
			head = betterLinkedListNode;
			tail = betterLinkedListNode;
		}
		else
		{
			head.prev = betterLinkedListNode;
			betterLinkedListNode.next = head;
			head = betterLinkedListNode;
		}
		Count++;
		return betterLinkedListNode;
	}

	public BetterLinkedListNode<T> AddLast(T value)
	{
		BetterLinkedListNode<T> betterLinkedListNode = ClassPool.Get<BetterLinkedListNode<T>>();
		betterLinkedListNode.value = value;
		if (head == null)
		{
			head = betterLinkedListNode;
			tail = betterLinkedListNode;
		}
		else
		{
			tail.next = betterLinkedListNode;
			betterLinkedListNode.prev = tail;
			tail = betterLinkedListNode;
		}
		Count++;
		return betterLinkedListNode;
	}

	public void RemoveNode(BetterLinkedListNode<T> node)
	{
		if (node.prev != null)
		{
			node.prev.next = node.next;
		}
		else
		{
			head = node.next;
		}
		if (node.next != null)
		{
			node.next.prev = node.prev;
		}
		else
		{
			tail = node.prev;
		}
		ClassPool.Put(node);
		Count--;
	}

	public bool Remove(T value)
	{
		BetterLinkedListNode<T> betterLinkedListNode = Find(value);
		if (betterLinkedListNode != null)
		{
			RemoveNode(betterLinkedListNode);
			return true;
		}
		return false;
	}

	public BetterLinkedListNode<T> Find(T value)
	{
		if (head == null)
		{
			return null;
		}
		BetterLinkedListNode<T> next = head;
		EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
		do
		{
			if (equalityComparer.Equals(next.value, value))
			{
				return next;
			}
			next = next.next;
		}
		while (next != null);
		return null;
	}

	public void RemoveAllAfter(BetterLinkedListNode<T> node)
	{
		if (node != null)
		{
			while (node.next != null)
			{
				RemoveNode(node.next);
			}
		}
	}

	public void Clear()
	{
		BetterLinkedListNode<T> next = head;
		while (next != null)
		{
			BetterLinkedListNode<T> data = next;
			next = next.next;
			ClassPool.Put(data);
		}
		head = null;
		tail = null;
		Count = 0;
	}
}
