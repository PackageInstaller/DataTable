using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitieInSkillEdgeGridForSquare : ActorBufSummonFacilitieInSkillEdgeGridBase
{
	public ActorBufSummonFacilitieInSkillEdgeGridForSquare(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override List<BattleGrid> _0024jiC(List<BattleGrid> _1, BattleGrid _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = int.MaxValue;
		int num2 = 0;
		int num3 = int.MaxValue;
		int num4 = 0;
		foreach (BattleGrid item in _1)
		{
			Grid2D grid2D = item._0024dH();
			num = Math.Min(num, grid2D.m_x);
			num2 = Math.Max(num2, grid2D.m_x);
			num3 = Math.Min(num3, grid2D.m_y);
			num4 = Math.Max(num4, grid2D.m_y);
		}
		foreach (BattleGrid item2 in _1)
		{
			Grid2D grid2D2 = item2._0024dH();
			if (grid2D2.m_x == num || grid2D2.m_x == num2 || grid2D2.m_y == num3 || grid2D2.m_y == num4)
			{
				list.Add(item2);
			}
		}
		m_centerGrid = _1._0024dH();
		return list;
	}
}
