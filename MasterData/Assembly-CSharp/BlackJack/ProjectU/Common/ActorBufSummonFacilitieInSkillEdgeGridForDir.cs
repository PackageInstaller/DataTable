using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitieInSkillEdgeGridForDir : ActorBufSummonFacilitieInSkillEdgeGridBase
{
	protected List<BattleGrid> m_centerGridList;

	public ActorBufSummonFacilitieInSkillEdgeGridForDir(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override List<BattleGrid> _0024dNC(List<BattleGrid> p1, BattleGrid p2)
	{
		ActorSkillBase actionInitiatorActiveSkill = m_owner._0024ghC().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		Grid2D? grid2D = actionInitiatorActiveSkill._0024seA();
		if (!grid2D.HasValue)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		List<BattleGrid> list = new List<BattleGrid>();
		Grid2D p3 = p2._0024DH();
		if (_0024ht())
		{
			foreach (BattleGrid item in p1)
			{
				Grid2D grid2D2 = Grid2D._0024KFb(item._0024DH(), p3);
				if ((grid2D.Value.X == 0 && grid2D2.X == 0) || (grid2D.Value.Y == 0 && grid2D2.Y == 0))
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
			foreach (BattleGrid item2 in p1)
			{
				Grid2D grid2D3 = item2._0024DH();
				num = Math.Min(num, grid2D3.m_x);
				num2 = Math.Max(num2, grid2D3.m_x);
				num3 = Math.Min(num3, grid2D3.m_y);
				num4 = Math.Max(num4, grid2D3.m_y);
			}
			m_centerGridList = new List<BattleGrid>();
			foreach (BattleGrid item3 in p1)
			{
				Grid2D p4 = item3._0024DH();
				Grid2D grid2D4 = Grid2D._0024KFb(p4, p3);
				if ((grid2D.Value.X == 0 && grid2D4.X == 0) || (grid2D.Value.Y == 0 && grid2D4.Y == 0))
				{
					m_centerGridList.Add(item3);
				}
				else if (p4.m_x == num || p4.m_x == num2 || p4.m_y == num3 || p4.m_y == num4)
				{
					list.Add(item3);
				}
			}
		}
		return list;
	}

	protected override Grid2D _0024DNC(BattleGrid p1)
	{
		if (_0024gt() && !_0024ht() && m_centerGridList != null)
		{
			BattleGrid battleGrid = m_centerGridList.FirstOrDefault((BattleGrid battleGrid2) => battleGrid2._0024PfC() == p1._0024PfC() || battleGrid2._0024qfC() == p1._0024qfC());
			if (battleGrid != null)
			{
				return battleGrid._0024DH();
			}
		}
		return m_owner._0024GGC();
	}

	protected bool _0024ht()
	{
		return m_confInfo.FuncParams.get_Item(3) == 1;
	}
}
