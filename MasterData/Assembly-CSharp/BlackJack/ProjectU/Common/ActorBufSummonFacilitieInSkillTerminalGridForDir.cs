using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitieInSkillTerminalGridForDir(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufSummonFacilitieInSkillEdgeGridBase(_1, _1, _1, _1)
{
	protected Grid2D m_faceOuterLocation = Grid2D.Null;

	protected override List<BattleGrid> _0024jiC(List<BattleGrid> _1, BattleGrid _1)
	{
		ActorSkillBase actionInitiatorActiveSkill = m_owner._0024OBC().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		Grid2D? grid2D = actionInitiatorActiveSkill._0024PeA();
		if (!grid2D.HasValue)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		Grid2D grid2D2 = m_owner._0024pbC();
		BattleGrid battleGrid = null;
		int num = 0;
		bool flag = _0024it();
		foreach (BattleGrid item in _1)
		{
			if (!Grid2D._0024cfb(grid2D2, item._0024dH(), grid2D.Value))
			{
				continue;
			}
			if (battleGrid == null)
			{
				battleGrid = item;
				num = Grid2D._0024YEb(item._0024dH(), grid2D2);
				continue;
			}
			int num2 = Grid2D._0024YEb(item._0024dH(), grid2D2);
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
		m_faceOuterLocation = Grid2D._0024Cfb(battleGrid._0024dH(), grid2D.Value);
		List<BattleGrid> list = new List<BattleGrid>();
		bool flag2 = grid2D.Value.m_x == 0;
		foreach (BattleGrid item2 in _1)
		{
			if (flag2)
			{
				if (item2._0024zZc() == battleGrid._0024zZc())
				{
					list.Add(item2);
				}
			}
			else if (item2._0024YZc() == battleGrid._0024YZc())
			{
				list.Add(item2);
			}
		}
		return list;
	}

	protected override Grid2D _0024JiC(BattleGrid _1)
	{
		if (!_0024Ht() && Grid2D._0024afb(m_faceOuterLocation, Grid2D.Null))
		{
			return m_faceOuterLocation;
		}
		return m_owner._0024pbC();
	}

	protected bool _0024Ht()
	{
		return m_confInfo.FuncParams.get_Item(1) == 1;
	}

	protected bool _0024it()
	{
		return m_confInfo.FuncParams.get_Item(3) == 0;
	}
}
