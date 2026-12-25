using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithFirstTargetPerLine : ActorSkillNonNormalAttackBase
{
	public ActorSkillNonNormalWithFirstTargetPerLine(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override BattleGrid _0024luC(BattleGrid p1, BattleGrid p2)
	{
		return m_owner._0024oGC();
	}

	protected override void _0024STC(List<BattleGrid> p1, List<BattleActorBase> p2)
	{
		base._0024STC(p1, p2);
		List<BattleActorBase> collection = _0024UFA(p1, p2);
		p2.Clear();
		p2.AddRange(collection);
	}

	public override void _0024NuC(List<BattleGridInfo4Attack> p1, BattleGrid p2, BattleGrid p3)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		foreach (BattleGridInfo4Attack item in p1)
		{
			list.Add(item.m_battleGrid);
		}
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		_0024STC(list, list2);
		for (int i = 0; i < p1.Count; i++)
		{
			BattleGridInfo4Attack value = p1.get_Item(i);
			BattleActorBase battleActorBase = value.m_battleGrid._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
			value.m_attackable = battleActorBase != null && list2.Contains(battleActorBase);
			p1.set_Item(i, value);
		}
	}

	public override List<BattleActorChar> _0024muC(BattleGrid p1, BattleGrid p2, BattleGrid p3 = null)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleGridInfo4Attack item in _0024gTC(p2, p2: false, p3: false, p3))
		{
			BattleActorChar battleActorChar = item.m_battleGrid._0024JH();
			if (item.m_attackable && battleActorChar != null && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		return list;
	}

	private List<BattleActorBase> _0024UFA(List<BattleGrid> p1, List<BattleActorBase> p2)
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		Grid2D p3 = m_owner._0024GGC();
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
				foreach (BattleGrid item in p1)
				{
					Grid2D grid2D = Grid2D._0024KFb(item._0024DH(), p3);
					int num5 = grid2D.X * num2 + grid2D.Y * num3;
					if (grid2D.Y * num2 - grid2D.X * num3 == j && num5 >= num && num5 < num4)
					{
						BattleActorBase battleActorBase2 = item._0024tH(m_conf.CanSelectFacilitie ? 2 : 0);
						if (battleActorBase2 != null && battleActorBase2 != m_owner && p2.Contains(battleActorBase2))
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
