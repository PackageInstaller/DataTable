using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.Utils;

namespace BlackJack.ProjectU.Common;

public class TaskBase : Task
{
	public class DelayTimeExecItem
	{
		public DateTime m_execTargetTime;

		public Action m_action;
	}

	protected TinyCorutineHelper m_corutineHelper = new TinyCorutineHelper();

	private readonly LinkedList<DelayTimeExecItem> _0024vcb = new LinkedList<DelayTimeExecItem>();

	public TaskBase(string p1)
		: base(p1)
	{
	}

	public TaskBase()
	{
	}

	protected override void OnTick()
	{
		_0024yUb();
		if (m_corutineHelper != null)
		{
			m_corutineHelper.Tick();
		}
	}

	public void _0024xUb(Func<IEnumerator> p1)
	{
		m_corutineHelper.StartCorutine(p1);
	}

	public void _0024XUb(IEnumerator p1)
	{
		m_corutineHelper.StartCorutine(p1);
	}

	private void _0024yUb()
	{
		if (_0024vcb == null || _0024vcb.Count == 0)
		{
			return;
		}
		while (_0024vcb.First != null)
		{
			DelayTimeExecItem value = _0024vcb.First.Value;
			if (value.m_execTargetTime <= Timer.m_currTime)
			{
				value.m_action();
				_0024vcb.RemoveFirst();
				continue;
			}
			break;
		}
	}

	public void _0024YUb(Action p1, float p2)
	{
		if (p1 == null)
		{
			return;
		}
		if (p2 < 0f)
		{
			p2 = 0f;
		}
		DelayTimeExecItem delayTimeExecItem = new DelayTimeExecItem
		{
			m_execTargetTime = Timer.m_currTime.AddSeconds(p2),
			m_action = p1
		};
		if (_0024vcb.Count == 0 || _0024vcb.Last.Value.m_execTargetTime <= delayTimeExecItem.m_execTargetTime)
		{
			_0024vcb.AddLast(delayTimeExecItem);
			return;
		}
		LinkedListNode<DelayTimeExecItem> linkedListNode = _0024vcb.First;
		while (linkedListNode.Value.m_execTargetTime <= delayTimeExecItem.m_execTargetTime)
		{
			linkedListNode = linkedListNode.Next;
		}
		_0024vcb.AddBefore(linkedListNode, delayTimeExecItem);
	}
}
