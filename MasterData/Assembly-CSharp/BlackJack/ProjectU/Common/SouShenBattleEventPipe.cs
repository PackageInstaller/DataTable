using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class SouShenBattleEventPipe
{
	protected List<ISouShenBattleEventListener> m_listenerList = new List<ISouShenBattleEventListener>();

	public void _0024xLA(ISouShenBattleEventListener _1)
	{
		m_listenerList.Add(_1);
	}

	public void _0024XLA(ISouShenBattleEventListener _1)
	{
		m_listenerList.Remove(_1);
	}

	public void _0024yLA(BattleEvent _1)
	{
		foreach (ISouShenBattleEventListener item in new List<ISouShenBattleEventListener>(m_listenerList))
		{
			item._0024YrC(_1);
		}
	}
}
