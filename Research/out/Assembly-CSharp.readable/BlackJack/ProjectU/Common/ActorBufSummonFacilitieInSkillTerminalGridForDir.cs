using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitieInSkillTerminalGridForDir(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufSummonFacilitieInSkillEdgeGridBase(p1, p2, p3, p4)
{
	protected Grid2D m_faceOuterLocation = Grid2D.Null;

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
		Grid2D grid2D2 = m_owner._0024GGC();
		BattleGrid battleGrid = null;
		int num = 0;
		bool flag = _0024It();
		foreach (BattleGrid item in p1)
		{
			if (!Grid2D._0024JFb(grid2D2, item._0024DH(), grid2D.Value))
			{
				continue;
			}
			if (battleGrid == null)
			{
				battleGrid = item;
				num = Grid2D._0024gFb(item._0024DH(), grid2D2);
				continue;
			}
			int num2 = Grid2D._0024gFb(item._0024DH(), grid2D2);
			if (flag)
			{
				if (num2 < num)
				{
					battleGrid = item;
					num = num2;
				}
			}
			else if (num2 > num)
			{
				battleGrid = item;
				num = num2;
			}
		}
		if (battleGrid == null)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		m_faceOuterLocation = Grid2D._0024kFb(battleGrid._0024DH(), grid2D.Value);
		List<BattleGrid> list = new List<BattleGrid>();
		bool flag2 = grid2D.Value.m_x == 0;
		foreach (BattleGrid item2 in p1)
		{
			if (flag2)
			{
				if (item2._0024qfC() == battleGrid._0024qfC())
				{
					list.Add(item2);
				}
			}
			else if (item2._0024PfC() == battleGrid._0024PfC())
			{
				list.Add(item2);
			}
		}
		return list;
	}

	protected override Grid2D _0024DNC(BattleGrid p1)
	{
		if (!_0024it() && Grid2D._0024HFb(m_faceOuterLocation, Grid2D.Null))
		{
			return m_faceOuterLocation;
		}
		return m_owner._0024GGC();
	}

	protected bool _0024it()
	{
		return m_confInfo.FuncParams.get_Item(1) == 1;
	}

	protected bool _0024It()
	{
		return m_confInfo.FuncParams.get_Item(3) == 0;
	}
}
