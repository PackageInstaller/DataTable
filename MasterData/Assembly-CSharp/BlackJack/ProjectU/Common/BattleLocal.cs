using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleLocal
{
	public DateTime m_saveDateTime;

	public BattleType m_battleType;

	public BattleRecord m_battleRecord;

	public BattlePVE4ArenaLocalParams m_arenaLocalParams;

	public static BattleLocal _0024jEb(BattleType p1, BattleRecord p2)
	{
		return new BattleLocal
		{
			m_saveDateTime = DateTime.Now,
			m_battleType = p1,
			m_battleRecord = p2
		};
	}
}
