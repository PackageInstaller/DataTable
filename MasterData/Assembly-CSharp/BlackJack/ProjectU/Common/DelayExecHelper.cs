using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class DelayExecHelper
{
	protected Queue<Action> m_actionQueue = new Queue<Action>();

	public bool _0024URA()
	{
		if (m_actionQueue.Count <= 0)
		{
			return false;
		}
		m_actionQueue.Dequeue()();
		return true;
	}

	public void _0024vRA(Action _1)
	{
		m_actionQueue.Enqueue(_1);
	}

	public bool _0024VRA()
	{
		return m_actionQueue.Count > 0;
	}
}
