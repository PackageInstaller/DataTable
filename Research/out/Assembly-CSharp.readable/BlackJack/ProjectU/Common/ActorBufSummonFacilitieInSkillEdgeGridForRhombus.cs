using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitieInSkillEdgeGridForRhombus : ActorBufSummonFacilitieInSkillEdgeGridBase
{
	public ActorBufSummonFacilitieInSkillEdgeGridForRhombus(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override List<BattleGrid> _0024dNC(List<BattleGrid> p1, BattleGrid p2)
	{
		int num = 0;
		List<BattleGrid> list = new List<BattleGrid>();
		if (p2 != null)
		{
			m_centerGrid = p2._0024DH();
		}
		else
		{
			m_centerGrid = m_owner._0024GGC();
		}
		foreach (BattleGrid item in p1)
		{
			int num2 = item._0024DH()._0024cf(m_centerGrid);
			if (num2 > num)
			{
				num = num2;
				list.Clear();
			}
			if (num2 == num)
			{
				list.Add(item);
			}
		}
		return list;
	}
}
