using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompProcessQueue(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompProcessQueue, IBattleCompBase, IProcessQueue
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

	public void _0024wDC(List<ActionProcess> _1)
	{
		m_playingProcessList.AddRange(_1);
		if (_0024OF != null)
		{
			_0024OF(_1);
		}
	}

	public void _0024WDC()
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

	public void _0024xDC()
	{
		if (m_playingProcessList.Count > 0 && _0024OF != null)
		{
			_0024OF(m_playingProcessList);
		}
	}

	public void _0024YDC(ActionProcess _1)
	{
		m_pendingProcessList.Add(_1);
		if (_1._0024kgd())
		{
			BattleBase battleBase = (BattleBase)m_owner;
			if (battleBase != null)
			{
				string text = $"ActionProcess:{_1.ToString()}";
				battleBase._0024XXA(text);
			}
		}
	}

	public IReadOnlyList<ActionProcess> _0024LhB()
	{
		return m_playingProcessList;
	}

	public bool _0024XDC()
	{
		while (m_playingProcessList.Count > 0 && m_playingProcessList.get_Item(0).Type == ProcessType.ProcessType_BlockBar)
		{
			m_playingProcessList.RemoveAt(0);
		}
		return m_playingProcessList.Count != 0;
	}

	public void _0024yDC(ActionProcess _1)
	{
		m_playingProcessList.Remove(_1);
	}
}
