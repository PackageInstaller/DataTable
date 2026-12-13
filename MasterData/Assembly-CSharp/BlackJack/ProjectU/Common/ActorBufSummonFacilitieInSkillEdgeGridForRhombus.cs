using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitieInSkillEdgeGridForRhombus : ActorBufSummonFacilitieInSkillEdgeGridBase
{
	public ActorBufSummonFacilitieInSkillEdgeGridForRhombus(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override List<BattleGrid> _0024jiC(List<BattleGrid> _1, BattleGrid _1)
	{
		int num = 0;
		List<BattleGrid> list = new List<BattleGrid>();
		if (_1 != null)
		{
			m_centerGrid = _1._0024dH();
		}
		else
		{
			m_centerGrid = m_owner._0024pbC();
		}
		foreach (BattleGrid item in _1)
		{
			int num2 = item._0024dH()._0024Bf(m_centerGrid);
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
