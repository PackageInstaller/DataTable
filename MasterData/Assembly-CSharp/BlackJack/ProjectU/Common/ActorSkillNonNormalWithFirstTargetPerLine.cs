using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithFirstTargetPerLine : ActorSkillNonNormalAttackBase
{
	public ActorSkillNonNormalWithFirstTargetPerLine(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override BattleGrid _0024OOC(BattleGrid _1, BattleGrid _1)
	{
		return m_owner._0024WbC();
	}

	protected override void _0024woC(List<BattleGrid> _1, List<BattleActorBase> _1)
	{
		base._0024woC(_1, _1);
		List<BattleActorBase> collection = _0024oFA(_1, _1);
		_1.Clear();
		_1.AddRange(collection);
	}

	public override void _0024rOC(List<BattleGridInfo4Attack> _1, BattleGrid _1, BattleGrid _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGridInfo4Attack item in _1)
		{
			list.Add(item.m_battleGrid);
		}
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		_0024woC(list, list2);
		for (int i = 0; i < _1.Count; i++)
		{
			BattleGridInfo4Attack value = _1.get_Item(i);
			BattleActorBase battleActorBase = value.m_battleGrid._0024SH(m_conf.CanSelectFacilitie ? 2 : 0);
			value.m_attackable = battleActorBase != null && list2.Contains(battleActorBase);
			_1.set_Item(i, value);
		}
	}

	public override List<BattleActorChar> _0024POC(BattleGrid _1, BattleGrid _1, BattleGrid _1 = null)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleGridInfo4Attack item in _0024KoC(_1, _1: false, _1: false, _1))
		{
			BattleActorChar battleActorChar = item.m_battleGrid._0024jH();
			if (item.m_attackable && battleActorChar != null && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		return list;
	}

	private List<BattleActorBase> _0024oFA(List<BattleGrid> _1, List<BattleActorBase> _1)
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		Grid2D grid2D = m_owner._0024pbC();
		int num = ((m_charOwner == null || !m_charOwner._0024LI()) ? 1 : 2);
		for (int i = 0; i < 4; i++)
		{
			int num2 = i switch
			{
				1 => -1, 
				0 => 1, 
				_ => 0, 
			};
			int num3 = i switch
			{
				3 => -1, 
				2 => 1, 
				_ => 0, 
			};
			for (int j = -1; j <= 1; j++)
			{
				BattleActorBase battleActorBase = null;
				int num4 = int.MaxValue;
				foreach (BattleGrid item in _1)
				{
					Grid2D grid2D2 = Grid2D._0024dfb(item._0024dH(), grid2D);
					int num5 = grid2D2.X * num2 + grid2D2.Y * num3;
					if (grid2D2.Y * num2 - grid2D2.X * num3 == j && num5 >= num && num5 < num4)
					{
						BattleActorBase battleActorBase2 = item._0024SH(m_conf.CanSelectFacilitie ? 2 : 0);
						if (battleActorBase2 != null && battleActorBase2 != m_owner && _1.Contains(battleActorBase2))
						{
							battleActorBase = battleActorBase2;
							num4 = num5;
						}
					}
				}
				if (battleActorBase != null && !list.Contains(battleActorBase))
				{
					list.Add(battleActorBase);
				}
			}
		}
		return list;
	}
}
