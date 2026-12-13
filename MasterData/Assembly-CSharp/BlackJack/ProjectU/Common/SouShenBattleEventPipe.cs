using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class SouShenBattleEventPipe
{
	protected List<ISouShenBattleEventListener> m_listenerList = new List<ISouShenBattleEventListener>();

	public void _0024BmA(ISouShenBattleEventListener _1)
	{
		m_listenerList.Add(_1);
	}

	public void _0024cmA(ISouShenBattleEventListener _1)
	{
		m_listenerList.Remove(_1);
	}

	public void _0024CmA(BattleEvent _1)
	{
		foreach (ISouShenBattleEventListener item in new List<ISouShenBattleEventListener>(m_listenerList))
		{
			item._0024bwC(_1);
		}
	}
}
