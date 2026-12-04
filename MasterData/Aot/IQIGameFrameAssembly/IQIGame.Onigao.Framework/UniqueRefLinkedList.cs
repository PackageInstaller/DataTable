using System;
using System.Collections;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class UniqueRefLinkedList<T> : IEnumerable<T>, IEnumerable where T : class, ILinkedListNode
{
	private struct Enumerator(UniqueRefLinkedList<T> list) : IEnumerator<T>, IEnumerator, IDisposable
	{
		private UniqueRefLinkedList<T> list = list;

		private T current = null;

		private bool started = false;

		public T Current => current;

		object IEnumerator.Current => current;

		public bool MoveNext()
		{
			if (!started)
			{
				started = true;
				current = list.head;
			}
			else if (current != null)
			{
				current = (T)current.Next;
			}
			return current != null;
		}

		public void Reset()
		{
			current = null;
			started = false;
		}

		public void Dispose()
		{
			current = null;
			list = null;
		}
	}

	private int _count;

	public T head { get; private set; }

	public T tail { get; private set; }

	public int Count => _count;

	public void AddFirst(T node)
	{
		if (node == null)
		{
			throw new Exception("添加节点失败，节点为空。");
		}
		if (node.Previous != null || node.Next != null || node == head)
		{
			throw new Exception("该节点已经被放入链表，不能被再次放入。");
		}
		if (head == null)
		{
			head = node;
			tail = node;
		}
		else
		{
			head.Previous = node;
			node.Next = head;
			head = node;
		}
		_count++;
	}

	public void AddLast(T node)
	{
		if (node == null)
		{
			throw new Exception("添加节点失败，节点为空。");
		}
		if (node.Previous != null || node.Next != null || node == head)
		{
			throw new Exception("该节点已经被放入链表，不能被再次放入。");
		}
		if (head == null)
		{
			head = node;
			tail = node;
		}
		else
		{
			tail.Next = node;
			node.Previous = tail;
			tail = node;
		}
		_count++;
	}

	public void Remove(T node)
	{
		if (node == null)
		{
			throw new Exception("移除节点失败，节点为空。");
		}
		if ((node.Previous != null || node.Next != null || node == head) && (head != null || tail != null))
		{
			if (node == head)
			{
				head = (T)node.Next;
			}
			else
			{
				node.Previous.Next = node.Next;
			}
			if (node == tail)
			{
				tail = (T)node.Previous;
			}
			else
			{
				node.Next.Previous = node.Previous;
			}
			node.Next = null;
			node.Previous = null;
			_count--;
		}
	}

	public T RemoveFirst()
	{
		if (head == null)
		{
			return null;
		}
		T val = head;
		head = (T)head.Next;
		if (head != null)
		{
			head.Previous = null;
		}
		else
		{
			tail = null;
		}
		val.Next = null;
		_count--;
		return val;
	}

	public T RemoveLast()
	{
		if (tail == null)
		{
			return null;
		}
		T val = tail;
		tail = (T)tail.Previous;
		if (tail != null)
		{
			tail.Next = null;
		}
		else
		{
			head = null;
		}
		val.Previous = null;
		_count--;
		return val;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(this);
	}
}
