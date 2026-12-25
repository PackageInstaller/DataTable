using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitieInSkillEdgeGridForSquare : ActorBufSummonFacilitieInSkillEdgeGridBase
{
	public ActorBufSummonFacilitieInSkillEdgeGridForSquare(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override List<BattleGrid> _0024dNC(List<BattleGrid> p1, BattleGrid p2)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		int num = int.MaxValue;
		int num2 = 0;
		int num3 = int.MaxValue;
		int num4 = 0;
		foreach (BattleGrid item in p1)
		{
			Grid2D grid2D = item._0024DH();
			num = Math.Min(num, grid2D.m_x);
			num2 = Math.Max(num2, grid2D.m_x);
			num3 = Math.Min(num3, grid2D.m_y);
			num4 = Math.Max(num4, grid2D.m_y);
		}
		foreach (BattleGrid item2 in p1)
		{
			Grid2D grid2D2 = item2._0024DH();
			if (grid2D2.m_x == num || grid2D2.m_x == num2 || grid2D2.m_y == num3 || grid2D2.m_y == num4)
			{
				list.Add(item2);
			}
		}
		m_centerGrid = p2._0024DH();
		return list;
	}
}
