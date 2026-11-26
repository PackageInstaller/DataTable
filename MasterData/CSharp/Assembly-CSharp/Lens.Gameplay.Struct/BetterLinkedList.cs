using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Lens.Gameplay.Struct;

public sealed class BetterLinkedList<T> : ICollection<T>, IEnumerable<T>, IEnumerable, ICollection
{
	[StructLayout(LayoutKind.Auto)]
	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private LinkedList<T>.Enumerator m_Enumerator;

		public T Current => m_Enumerator.Current;

		object IEnumerator.Current => m_Enumerator.Current;

		internal Enumerator(LinkedList<T> linkedList)
		{
			if (linkedList == null)
			{
				throw new Exception("Linked list is invalid.");
			}
			m_Enumerator = linkedList.GetEnumerator();
		}

		public void Dispose()
		{
			m_Enumerator.Dispose();
		}

		public bool MoveNext()
		{
			return m_Enumerator.MoveNext();
		}

		void IEnumerator.Reset()
		{
			((IEnumerator)m_Enumerator).Reset();
		}
	}

	private readonly LinkedList<T> linkedList;

	private readonly Queue<LinkedListNode<T>> cachedNodes;

	public int Count => linkedList.Count;

	public int CachedNodeCount => ((Queue<LinkedListNode<LinkedListNode<T>>>)(object)cachedNodes).Count;

	public LinkedListNode<T> First => linkedList.First;

	public LinkedListNode<T> Last => linkedList.Last;

	public bool IsReadOnly => ((ICollection<T>)linkedList).IsReadOnly;

	public object SyncRoot => ((ICollection)linkedList).SyncRoot;

	public bool IsSynchronized => ((ICollection)linkedList).IsSynchronized;

	public BetterLinkedList()
	{
		linkedList = new LinkedList<T>();
		cachedNodes = (Queue<LinkedListNode<T>>)(object)new Queue<LinkedListNode<LinkedListNode<T>>>();
	}

	public LinkedListNode<T> AddAfter(LinkedListNode<T> node, T value)
	{
		LinkedListNode<T> linkedListNode = AcquireNode(value);
		linkedList.AddAfter(node, linkedListNode);
		return linkedListNode;
	}

	public void AddAfter(LinkedListNode<T> node, LinkedListNode<T> newNode)
	{
		linkedList.AddAfter(node, newNode);
	}

	public LinkedListNode<T> AddBefore(LinkedListNode<T> node, T value)
	{
		LinkedListNode<T> linkedListNode = AcquireNode(value);
		linkedList.AddBefore(node, linkedListNode);
		return linkedListNode;
	}

	public void AddBefore(LinkedListNode<T> node, LinkedListNode<T> newNode)
	{
		linkedList.AddBefore(node, newNode);
	}

	public LinkedListNode<T> AddFirst(T value)
	{
		LinkedListNode<T> linkedListNode = AcquireNode(value);
		linkedList.AddFirst(linkedListNode);
		return linkedListNode;
	}

	public void AddFirst(LinkedListNode<T> node)
	{
		linkedList.AddFirst(node);
	}

	public LinkedListNode<T> AddLast(T value)
	{
		LinkedListNode<T> linkedListNode = AcquireNode(value);
		linkedList.AddLast(linkedListNode);
		return linkedListNode;
	}

	public void AddLast(LinkedListNode<T> node)
	{
		linkedList.AddLast(node);
	}

	public void Clear()
	{
		for (LinkedListNode<T> linkedListNode = linkedList.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			ReleaseNode(linkedListNode);
		}
		linkedList.Clear();
	}

	public void ClearCachedNodes()
	{
		((Queue<LinkedListNode<LinkedListNode<T>>>)(object)cachedNodes).Clear();
	}

	public bool Contains(T value)
	{
		return linkedList.Contains(value);
	}

	public void CopyTo(T[] array, int index)
	{
		linkedList.CopyTo(array, index);
	}

	public void CopyTo(Array array, int index)
	{
		((ICollection)linkedList).CopyTo(array, index);
	}

	public LinkedListNode<T> Find(T value)
	{
		return linkedList.Find(value);
	}

	public LinkedListNode<T> FindLast(T value)
	{
		return linkedList.FindLast(value);
	}

	public bool Remove(T value)
	{
		LinkedListNode<T> linkedListNode = linkedList.Find(value);
		if (linkedListNode != null)
		{
			linkedList.Remove(linkedListNode);
			ReleaseNode(linkedListNode);
			return true;
		}
		return false;
	}

	public void Remove(LinkedListNode<T> node)
	{
		linkedList.Remove(node);
		ReleaseNode(node);
	}

	public bool RemoveFirst()
	{
		LinkedListNode<T> first = linkedList.First;
		bool flag = first != null;
		if (flag)
		{
			linkedList.RemoveFirst();
			ReleaseNode(first);
		}
		return flag;
	}

	public bool RemoveLast()
	{
		LinkedListNode<T> last = linkedList.Last;
		bool flag = last != null;
		if (flag)
		{
			linkedList.RemoveLast();
			ReleaseNode(last);
		}
		return flag;
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(linkedList);
	}

	private LinkedListNode<T> AcquireNode(T value)
	{
		LinkedListNode<T> linkedListNode = null;
		if (((Queue<LinkedListNode<LinkedListNode<T>>>)(object)cachedNodes).Count > 0)
		{
			linkedListNode = (LinkedListNode<T>)(object)((Queue<LinkedListNode<LinkedListNode<T>>>)(object)cachedNodes).Dequeue();
			linkedListNode.Value = value;
		}
		else
		{
			linkedListNode = new LinkedListNode<T>(value);
		}
		return linkedListNode;
	}

	private void ReleaseNode(LinkedListNode<T> node)
	{
		node.Value = default;
		((Queue<LinkedListNode<LinkedListNode<T>>>)(object)cachedNodes).Enqueue((LinkedListNode<LinkedListNode<T>>)(object)node);
	}

	void ICollection<T>.Add(T value)
	{
		AddLast(value);
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
