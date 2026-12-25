using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompProcessQueue(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompProcessQueue, IBattleCompBase, IProcessQueue
{
	[CompilerGenerated]
	private Action<List<ActionProcess>> _0024OF;

	protected List<ActionProcess> m_playingProcessList = new List<ActionProcess>(64);

	protected List<ActionProcess> m_pendingProcessList = new List<ActionProcess>(64);

	public event Action<List<ActionProcess>> EventOnActorAction
	{
		[CompilerGenerated]
		add
		{
			Action<List<ActionProcess>> action = _0024OF;
			Action<List<ActionProcess>> action2;
			do
			{
				action2 = action;
				Action<List<ActionProcess>> value2 = (Action<List<ActionProcess>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OF, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<List<ActionProcess>> action = _0024OF;
			Action<List<ActionProcess>> action2;
			do
			{
				action2 = action;
				Action<List<ActionProcess>> value2 = (Action<List<ActionProcess>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OF, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void _0024rEC(List<ActionProcess> p1)
	{
		m_playingProcessList.AddRange(p1);
		if (_0024OF != null)
		{
			_0024OF(p1);
		}
	}

	public void _0024REC()
	{
		if (m_pendingProcessList.Count <= 0 || _0024OF == null)
		{
			return;
		}
		foreach (ActionProcess pendingProcess in m_pendingProcessList)
		{
			m_playingProcessList.Add(pendingProcess);
		}
		_0024OF(m_pendingProcessList);
		m_pendingProcessList.Clear();
	}

	public void _0024sEC()
	{
		if (m_playingProcessList.Count > 0 && _0024OF != null)
		{
			_0024OF(m_playingProcessList);
		}
	}

	public void _0024uEC(ActionProcess p1)
	{
		m_pendingProcessList.Add(p1);
		if (p1._0024mhd())
		{
			BattleBase battleBase = (BattleBase)m_owner;
			if (battleBase != null)
			{
				string p2 = $"ActionProcess:{p1.ToString()}";
				battleBase._0024RyA(p2);
			}
		}
	}

	public IReadOnlyList<ActionProcess> _0024tEC()
	{
		return m_playingProcessList;
	}

	public bool _0024SEC()
	{
		while (m_playingProcessList.Count > 0 && m_playingProcessList.get_Item(0).Type == ProcessType.ProcessType_BlockBar)
		{
			m_playingProcessList.RemoveAt(0);
		}
		return m_playingProcessList.Count != 0;
	}

	public void _0024TEC(ActionProcess p1)
	{
		m_playingProcessList.Remove(p1);
	}
}
