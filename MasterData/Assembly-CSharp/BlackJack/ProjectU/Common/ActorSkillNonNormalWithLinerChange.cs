using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorSkillNonNormalWithLinerChange : ActorSkillNonNormalAttackBase
{
	public Dictionary<int, int> m_actorId2Mult = new Dictionary<int, int>();

	public ActorSkillNonNormalWithLinerChange(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024WoC()
	{
		base._0024WoC();
		if (_0024RCA())
		{
			_0024OFA(m_owner, m_skillPipeSelectGrid, m_skillPipeGridList, m_skillPipeTargetList);
		}
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		m_actorId2Mult.Clear();
	}

	public void _0024OFA(BattleActorBase _1, BattleGrid _1, List<BattleGrid> _1, List<BattleActorBase> _1)
	{
		if (!_0024RCA())
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		Grid2D grid2D = Grid2D._0024dfb(_1._0024dH(), _1._0024pbC());
		if (grid2D.m_x == 0)
		{
			if (grid2D.m_y > 0)
			{
				num2 = 1;
			}
			else
			{
				if (grid2D.m_y >= 0)
				{
					return;
				}
				num2 = -1;
			}
		}
		else
		{
			if (grid2D.m_y != 0)
			{
				return;
			}
			if (grid2D.m_x > 0)
			{
				num = 1;
			}
			else
			{
				if (grid2D.m_x >= 0)
				{
					return;
				}
				num = -1;
			}
		}
		Dictionary<int, List<BattleGrid>> dictionary = new Dictionary<int, List<BattleGrid>>();
		if (num != 0)
		{
			foreach (BattleGrid item in _1)
			{
				int y = item._0024dH().m_y;
				if (!dictionary.TryGetValue(y, out var value))
				{
					value = new List<BattleGrid>();
					value.Add(item);
					dictionary.set_Item(y, value);
				}
				else
				{
					value.Add(item);
				}
			}
		}
		else if (num2 != 0)
		{
			foreach (BattleGrid item2 in _1)
			{
				int x = item2._0024dH().m_x;
				if (!dictionary.TryGetValue(x, out var value2))
				{
					value2 = new List<BattleGrid>();
					value2.Add(item2);
					dictionary.set_Item(x, value2);
				}
				else
				{
					value2.Add(item2);
				}
			}
		}
		foreach (KeyValuePair<int, List<BattleGrid>> item3 in dictionary)
		{
			switch (num)
			{
			case 1:
				item3.Value.Sort((BattleGrid battleGrid, BattleGrid battleGrid2) => battleGrid._0024dH().m_x - battleGrid2._0024dH().m_x);
				continue;
			case -1:
				item3.Value.Sort((BattleGrid battleGrid2, BattleGrid battleGrid) => battleGrid._0024dH().m_x - battleGrid2._0024dH().m_x);
				continue;
			}
			switch (num2)
			{
			case 1:
				item3.Value.Sort((BattleGrid battleGrid, BattleGrid battleGrid2) => battleGrid._0024dH().m_y - battleGrid2._0024dH().m_y);
				break;
			case -1:
				item3.Value.Sort((BattleGrid battleGrid2, BattleGrid battleGrid) => battleGrid._0024dH().m_y - battleGrid2._0024dH().m_y);
				break;
			}
		}
		foreach (KeyValuePair<int, List<BattleGrid>> item4 in dictionary)
		{
			int num3 = -1;
			List<int> list = new List<int>();
			foreach (BattleGrid item5 in item4.Value)
			{
				if (!_1.Contains(item5._0024jH()))
				{
					continue;
				}
				num3++;
				int num4 = item5._0024jH()._0024EbC();
				if (!list.Contains(num4))
				{
					list.Add(num4);
					if (!m_actorId2Mult.TryGetValue(num4, out var value3))
					{
						m_actorId2Mult.set_Item(num4, num3);
					}
					else if (value3 < num3)
					{
						m_actorId2Mult.set_Item(num4, num3);
					}
				}
			}
		}
	}
}
