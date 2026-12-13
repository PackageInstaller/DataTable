using System;
using System.Collections;
using System.Collections.Generic;

namespace BlackJack.Utils;

public class TinyCorutineHelper
{
	private readonly LinkedList<IEnumerator> m_corutineList = new LinkedList<IEnumerator>();

	private bool m_cancel;

	public void StartCorutine(Func<IEnumerator> _1)
	{
		m_corutineList.AddLast(_1());
	}

	public void StartCorutine(IEnumerator _1)
	{
		m_corutineList.AddLast(_1);
	}

	public void CancelAll()
	{
		m_cancel = true;
	}

	public int GetCount()
	{
		return m_corutineList.Count;
	}

	public bool Tick()
	{
		if (m_corutineList.Count == 0)
		{
			return false;
		}
		LinkedListNode<IEnumerator> linkedListNode = m_corutineList.First;
		while (linkedListNode != null && !m_cancel)
		{
			bool flag = MoveNext(linkedListNode.Value);
			LinkedListNode<IEnumerator> next = linkedListNode.Next;
			if (!flag && m_corutineList.Count > 0)
			{
				m_corutineList.Remove(linkedListNode);
			}
			linkedListNode = next;
		}
		if (m_cancel)
		{
			m_corutineList.Clear();
			m_cancel = false;
		}
		return true;
	}

	protected bool MoveNext(IEnumerator _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.Current != null)
		{
			IEnumerator enumerator = _1.Current as IEnumerator;
			if (MoveNext(enumerator))
			{
				return true;
			}
		}
		return _1.MoveNext();
	}
}
