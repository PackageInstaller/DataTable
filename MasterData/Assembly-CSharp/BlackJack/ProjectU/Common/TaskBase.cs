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

	private readonly LinkedList<DelayTimeExecItem> _0024cab = new LinkedList<DelayTimeExecItem>();

	public TaskBase(string _1)
		: base(_1)
	{
	}

	public TaskBase()
	{
	}

	protected override void OnTick()
	{
		_0024mub();
		if (m_corutineHelper != null)
		{
			m_corutineHelper.Tick();
		}
	}

	public void _0024lub(Func<IEnumerator> _1)
	{
		m_corutineHelper.StartCorutine(_1);
	}

	public void _0024Lub(IEnumerator _1)
	{
		m_corutineHelper.StartCorutine(_1);
	}

	private void _0024mub()
	{
		if (_0024cab == null || _0024cab.Count == 0)
		{
			return;
		}
		while (_0024cab.First != null)
		{
			DelayTimeExecItem value = _0024cab.First.Value;
			if (value.m_execTargetTime <= Timer.m_currTime)
			{
				value.m_action();
				_0024cab.RemoveFirst();
				continue;
			}
			break;
		}
	}

	public void _0024Mub(Action _1, float _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1 < 0f)
		{
			_1 = 0f;
		}
		DelayTimeExecItem delayTimeExecItem = new DelayTimeExecItem
		{
			m_execTargetTime = Timer.m_currTime.AddSeconds(_1),
			m_action = _1
		};
		if (_0024cab.Count == 0 || _0024cab.Last.Value.m_execTargetTime <= delayTimeExecItem.m_execTargetTime)
		{
			_0024cab.AddLast(delayTimeExecItem);
			return;
		}
		LinkedListNode<DelayTimeExecItem> linkedListNode = _0024cab.First;
		while (linkedListNode.Value.m_execTargetTime <= delayTimeExecItem.m_execTargetTime)
		{
			linkedListNode = linkedListNode.Next;
		}
		_0024cab.AddBefore(linkedListNode, delayTimeExecItem);
	}
}
