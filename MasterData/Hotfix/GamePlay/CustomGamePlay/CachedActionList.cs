using System;
using System.Collections.Generic;
using UnityEngine;

namespace CustomGamePlay;

internal class CachedActionList<T>
{
	internal static class GlobalLinkedNodeManager<T>
	{
		private static LinkedListNodeCache<T> m_globalCache;

		public static LinkedListNode<T> Acquire(T val)
		{
			if (m_globalCache == null)
			{
				m_globalCache = new LinkedListNodeCache<T>();
			}
			return m_globalCache.Acquire(val);
		}

		public static void Release(LinkedListNode<T> node)
		{
			if (m_globalCache == null)
			{
				m_globalCache = new LinkedListNodeCache<T>();
			}
			m_globalCache.Release(node);
		}
	}

	public class LinkedListNodeCache<T>
	{
		private int m_NodesCreated;

		private LinkedList<T> m_NodeCache;

		internal int CreatedNodeCount => m_NodesCreated;

		internal int CachedNodeCount
		{
			get
			{
				if (m_NodeCache != null)
				{
					return m_NodeCache.Count;
				}
				return 0;
			}
		}

		public LinkedListNode<T> Acquire(T val)
		{
			if (m_NodeCache != null)
			{
				LinkedListNode<T> first = m_NodeCache.First;
				if (first != null)
				{
					m_NodeCache.RemoveFirst();
					first.Value = val;
					return first;
				}
			}
			m_NodesCreated++;
			return new LinkedListNode<T>(val);
		}

		public void Release(LinkedListNode<T> node)
		{
			if (m_NodeCache == null)
			{
				m_NodeCache = new LinkedList<T>();
			}
			node.Value = default;
			m_NodeCache.AddLast(node);
		}
	}

	private Func<Action<T>, LinkedListNode<Action<T>>> m_acquireFunc;

	private Action<LinkedListNode<Action<T>>> m_releaseFunc;

	private LinkedList<Action<T>> m_callbacks;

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

	public CachedActionList(Func<Action<T>, LinkedListNode<Action<T>>> acquireFunc, Action<LinkedListNode<Action<T>>> releaseFunc)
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

	public void Add(Action<T> action)
	{
		LinkedListNode<Action<T>> node = m_acquireFunc(action);
		if (m_callbacks == null)
		{
			m_callbacks = new LinkedList<Action<T>>();
		}
		m_callbacks.AddLast(node);
	}

	public void Remove(Action<T> action)
	{
		if (m_callbacks == null)
		{
			return;
		}
		for (LinkedListNode<Action<T>> linkedListNode = m_callbacks.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			if ((Delegate?)linkedListNode.Value == (Delegate?)action)
			{
				if (m_invoking)
				{
					linkedListNode.Value = null;
					break;
				}
				m_callbacks.Remove(linkedListNode);
				m_releaseFunc(linkedListNode);
				break;
			}
		}
	}

	public void Invoke(T res)
	{
		if (m_callbacks == null)
		{
			return;
		}
		m_invoking = true;
		for (LinkedListNode<Action<T>> linkedListNode = m_callbacks.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			if (linkedListNode.Value != null)
			{
				try
				{
					linkedListNode.Value(res);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
		}
		m_invoking = false;
		LinkedListNode<Action<T>> linkedListNode2 = m_callbacks.First;
		while (linkedListNode2 != null)
		{
			LinkedListNode<Action<T>>? next = linkedListNode2.Next;
			if (linkedListNode2.Value == null)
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
			LinkedListNode<Action<T>> linkedListNode = m_callbacks.First;
			while (linkedListNode != null)
			{
				LinkedListNode<Action<T>>? next = linkedListNode.Next;
				m_callbacks.Remove(linkedListNode);
				m_releaseFunc(linkedListNode);
				linkedListNode = next;
			}
		}
	}

	public static CachedActionList<T> CreateWithGlobalCache()
	{
		return new CachedActionList<T>(GlobalLinkedNodeManager<Action<T>>.Acquire, GlobalLinkedNodeManager<Action<T>>.Release);
	}
}
