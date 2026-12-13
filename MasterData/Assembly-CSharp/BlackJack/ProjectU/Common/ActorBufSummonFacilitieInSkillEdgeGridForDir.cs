using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitieInSkillEdgeGridForDir : ActorBufSummonFacilitieInSkillEdgeGridBase
{
	protected List<BattleGrid> m_centerGridList;

	public ActorBufSummonFacilitieInSkillEdgeGridForDir(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override List<BattleGrid> _0024FMC(List<BattleGrid> _1, BattleGrid _1)
	{
		ActorSkillBase actionInitiatorActiveSkill = m_owner._0024kgC().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		Grid2D? grid2D = actionInitiatorActiveSkill._0024NeA();
		if (!grid2D.HasValue)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		Grid2D grid2D2 = _1._0024DH();
		if (_0024gt())
		{
			foreach (BattleGrid item in _1)
			{
				Grid2D grid2D3 = Grid2D._0024Efb(item._0024DH(), grid2D2);
				if ((grid2D.Value.X == 0 && grid2D3.X == 0) || (grid2D.Value.Y == 0 && grid2D3.Y == 0))
				{
					list.Add(item);
				}
			}
		}
		else
		{
			int num = int.MaxValue;
			int num2 = 0;
			int num3 = int.MaxValue;
			int num4 = 0;
			foreach (BattleGrid item2 in _1)
			{
				Grid2D grid2D4 = item2._0024DH();
				num = Math.Min(num, grid2D4.m_x);
				num2 = Math.Max(num2, grid2D4.m_x);
				num3 = Math.Min(num3, grid2D4.m_y);
				num4 = Math.Max(num4, grid2D4.m_y);
			}
			m_centerGridList = new List<BattleGrid>();
			foreach (BattleGrid item3 in _1)
			{
				Grid2D grid2D5 = item3._0024DH();
				Grid2D grid2D6 = Grid2D._0024Efb(grid2D5, grid2D2);
				if ((grid2D.Value.X == 0 && grid2D6.X == 0) || (grid2D.Value.Y == 0 && grid2D6.Y == 0))
				{
					m_centerGridList.Add(item3);
				}
				else if (grid2D5.m_x == num || grid2D5.m_x == num2 || grid2D5.m_y == num3 || grid2D5.m_y == num4)
				{
					list.Add(item3);
				}
			}
		}
		return list;
	}

	protected override Grid2D _0024gMC(BattleGrid _1)
	{
		if (_0024ft() && !_0024gt() && m_centerGridList != null)
		{
			BattleGrid battleGrid = m_centerGridList.FirstOrDefault((BattleGrid battleGrid2) => battleGrid2._0024ueC() == _1._0024ueC() || battleGrid2._0024UeC() == _1._0024UeC());
			if (battleGrid != null)
			{
				return battleGrid._0024DH();
			}
		}
		return m_owner._0024lFC();
	}

	protected bool _0024gt()
	{
		return m_confInfo.FuncParams.get_Item(3) == 1;
	}
}
