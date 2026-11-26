using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Framework.Core;

internal class DelegateList<T> where T : IDelegateAction, IEquatable<T>
{
	private Func<T, LinkedListNode<T>> m_acquireFunc;

	private Action<LinkedListNode<T>> m_releaseFunc;

	private LinkedList<T> m_callbacks;

	private bool m_invoking;

	public int Count
	{
		get
		{
			if (m_callbacks != null)
			{
				return m_callbacks.Count;
			}
			return 0;
		}
	}

	public DelegateList(Func<T, LinkedListNode<T>> acquireFunc, Action<LinkedListNode<T>> releaseFunc)
	{
		if (acquireFunc == null)
		{
			throw new ArgumentNullException("acquireFunc");
		}
		if (releaseFunc == null)
		{
			throw new ArgumentNullException("releaseFunc");
		}
		m_acquireFunc = acquireFunc;
		m_releaseFunc = releaseFunc;
	}

	public void Add(T action)
	{
		LinkedListNode<T> node = m_acquireFunc(action);
		if (m_callbacks == null)
		{
			m_callbacks = new LinkedList<T>();
		}
		m_callbacks.AddLast(node);
	}

	public void AddFirst(T action)
	{
		LinkedListNode<T> node = m_acquireFunc(action);
		if (m_callbacks == null)
		{
			m_callbacks = new LinkedList<T>();
		}
		m_callbacks.AddFirst(node);
	}

	public void Remove(T action)
	{
		if (m_callbacks == null)
		{
			return;
		}
		for (LinkedListNode<T> linkedListNode = m_callbacks.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			if (linkedListNode.Value.Equals(action))
			{
				if (m_invoking)
				{
					linkedListNode.Value = default;
					break;
				}
				m_callbacks.Remove(linkedListNode);
				m_releaseFunc(linkedListNode);
				break;
			}
		}
	}

	public void Invoke(int startIndex = 0, int updateCount = -1)
	{
		if (m_callbacks == null)
		{
			return;
		}
		m_invoking = true;
		LinkedListNode<T> linkedListNode = m_callbacks.First;
		int num = 0;
		int num2 = 0;
		while (linkedListNode != null)
		{
			if (num < startIndex)
			{
				num++;
				linkedListNode = linkedListNode.Next;
				continue;
			}
			if (updateCount >= 0 && num2 >= updateCount)
			{
				break;
			}
			if (linkedListNode.Value.IsValid())
			{
				try
				{
					if (string.IsNullOrEmpty(linkedListNode.Value.Remark))
					{
						linkedListNode.Value.Action?.Invoke();
					}
					else
					{
						linkedListNode.Value.Action?.Invoke();
					}
				}
				catch (Exception ex)
				{
					MJLog.LogError("delete update exception{0}", ex.ToString());
				}
			}
			num++;
			num2++;
			linkedListNode = linkedListNode.Next;
		}
		m_invoking = false;
		LinkedListNode<T> linkedListNode2 = m_callbacks.First;
		while (linkedListNode2 != null)
		{
			LinkedListNode<T> next = linkedListNode2.Next;
			if (!linkedListNode2.Value.IsValid())
			{
				m_callbacks.Remove(linkedListNode2);
				m_releaseFunc(linkedListNode2);
			}
			linkedListNode2 = next;
		}
	}

	public void Clear()
	{
		if (m_callbacks != null)
		{
			LinkedListNode<T> linkedListNode = m_callbacks.First;
			while (linkedListNode != null)
			{
				LinkedListNode<T> next = linkedListNode.Next;
				m_callbacks.Remove(linkedListNode);
				m_releaseFunc(linkedListNode);
				linkedListNode = next;
			}
		}
	}

	public static DelegateList<T> CreateWithGlobalCache()
	{
		if (!GlobalLinkedListNodeCache<T>.CacheExists)
		{
			GlobalLinkedListNodeCache<T>.SetCacheSize(32);
		}
		return new DelegateList<T>(GlobalLinkedListNodeCache<T>.Acquire, GlobalLinkedListNodeCache<T>.Release);
	}

	public void ForEach(Action<Action, string> visitor)
	{
		if (m_callbacks == null || visitor == null)
		{
			return;
		}
		for (LinkedListNode<T> linkedListNode = m_callbacks.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			if (linkedListNode.Value.IsValid())
			{
				visitor(linkedListNode.Value.Action, linkedListNode.Value.Remark);
			}
		}
	}
}
