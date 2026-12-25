using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorSkillNonNormalWithLinerChange : ActorSkillNonNormalAttackBase
{
	public Dictionary<int, int> m_actorId2Mult = new Dictionary<int, int>();

	public ActorSkillNonNormalWithLinerChange(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024tTC()
	{
		base._0024tTC();
		if (_0024uCA())
		{
			_0024vFA(m_owner, m_skillPipeSelectGrid, m_skillPipeGridList, m_skillPipeTargetList);
		}
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		m_actorId2Mult.Clear();
	}

	public void _0024vFA(BattleActorBase p1, BattleGrid p2, List<BattleGrid> p3, List<BattleActorBase> p4)
	{
		if (!_0024uCA())
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		Grid2D grid2D = Grid2D._0024KFb(p2._0024DH(), p1._0024GGC());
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
			foreach (BattleGrid item in p3)
			{
				int y = item._0024DH().m_y;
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
			foreach (BattleGrid item2 in p3)
			{
				int x = item2._0024DH().m_x;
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
				item3.Value.Sort((BattleGrid battleGrid, BattleGrid battleGrid2) => battleGrid._0024DH().m_x - battleGrid2._0024DH().m_x);
				continue;
			case -1:
				item3.Value.Sort((BattleGrid battleGrid2, BattleGrid battleGrid) => battleGrid._0024DH().m_x - battleGrid2._0024DH().m_x);
				continue;
			}
			switch (num2)
			{
			case 1:
				item3.Value.Sort((BattleGrid battleGrid, BattleGrid battleGrid2) => battleGrid._0024DH().m_y - battleGrid2._0024DH().m_y);
				break;
			case -1:
				item3.Value.Sort((BattleGrid battleGrid2, BattleGrid battleGrid) => battleGrid._0024DH().m_y - battleGrid2._0024DH().m_y);
				break;
			}
		}
		foreach (KeyValuePair<int, List<BattleGrid>> item4 in dictionary)
		{
			int num3 = -1;
			List<int> list = new List<int>();
			foreach (BattleGrid item5 in item4.Value)
			{
				if (!p4.Contains(item5._0024JH()))
				{
					continue;
				}
				num3++;
				int num4 = item5._0024JH()._0024wgC();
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
