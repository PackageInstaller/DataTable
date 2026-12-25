using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class DelayExecHelper
{
	protected Queue<Action> m_actionQueue = new Queue<Action>();

	public bool _0024NsA()
	{
		if (m_actionQueue.Count <= 0)
		{
			return false;
		}
		m_actionQueue.Dequeue()();
		return true;
	}

	public void _0024osA(Action p1)
	{
		m_actionQueue.Enqueue(p1);
	}

	public bool _0024OsA()
	{
		return m_actionQueue.Count > 0;
	}
}
