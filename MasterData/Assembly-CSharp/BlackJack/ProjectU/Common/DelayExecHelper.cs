using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class DelayExecHelper
{
	protected Queue<Action> m_actionQueue = new Queue<Action>();

	public bool _0024sRA()
	{
		if (m_actionQueue.Count <= 0)
		{
			return false;
		}
		m_actionQueue.Dequeue()();
		return true;
	}

	public void _0024SRA(Action _1)
	{
		m_actionQueue.Enqueue(_1);
	}

	public bool _0024tRA()
	{
		return m_actionQueue.Count > 0;
	}
}
