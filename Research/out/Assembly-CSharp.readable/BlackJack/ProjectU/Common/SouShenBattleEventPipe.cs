using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class SouShenBattleEventPipe
{
	protected List<ISouShenBattleEventListener> m_listenerList = new List<ISouShenBattleEventListener>();

	public void _0024RmA(ISouShenBattleEventListener p1)
	{
		m_listenerList.Add(p1);
	}

	public void _0024smA(ISouShenBattleEventListener p1)
	{
		m_listenerList.Remove(p1);
	}

	public void _0024SmA(BattleEvent p1)
	{
		foreach (ISouShenBattleEventListener item in new List<ISouShenBattleEventListener>(m_listenerList))
		{
			item._0024BxC(p1);
		}
	}
}
