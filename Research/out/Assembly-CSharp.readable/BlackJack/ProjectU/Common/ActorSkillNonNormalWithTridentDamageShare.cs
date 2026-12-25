using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithTridentDamageShare(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillNonNormalAttackBase(p1, p2)
{
	private List<List<BattleActorBase>> _0024Gp = new List<List<BattleActorBase>>();

	private int _0024hp;

	protected override void _0024tTC()
	{
		base._0024tTC();
		_0024Gp = _0024FgA(m_skillPipeSelectGrid, m_skillPipeGridList, m_skillPipeTargetList);
	}

	public override void _0024zuC(AttackInfo p1)
	{
		int num = _0024hp;
		try
		{
			foreach (List<BattleActorBase> item in _0024Gp)
			{
				_0024hp = item.Count;
				_0024rFA(p1, item);
			}
			foreach (List<BattleActorBase> item2 in _0024Gp)
			{
				_0024hp = item2.Count;
				_0024RFA(p1, item2);
			}
		}
		finally
		{
			_0024hp = num;
		}
	}

	protected override int _0024pTC()
	{
		return _0024hp;
	}

	protected override void _0024vTC()
	{
		_0024reA(_0024geA(), EnumerableEmptyRefs.EmptyListInts, null, p4: false);
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_BufTriggerAnnounceGroupBegin);
		foreach (List<BattleActorBase> item in _0024Gp)
		{
			if (item.Count != 0)
			{
				List<int> list = new List<int>(_0024GeA());
				if (item.Count == 1 && m_conf.FuncParams.Count > 0 && m_conf.FuncParams.get_Item(0) > 0)
				{
					list.Add(m_conf.FuncParams.get_Item(0));
				}
				_0024reA(EnumerableEmptyRefs.EmptyListInts, list, item, p4: false);
			}
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_BufTriggerAnnounceGroupEnd);
	}

	public void _0024fgA(BattleActorBase p1, BattleGrid p2, List<BattleGrid> p3, List<BattleActorBase> p4, out int p5, out int p6)
	{
		p5 = 0;
		p6 = 0;
		List<List<BattleActorBase>> list = _0024FgA(p2, p3, p4);
		int num = _0024hp;
		try
		{
			foreach (List<BattleActorBase> item in list)
			{
				if (item.Contains(p1))
				{
					_0024hp = item.Count;
					_0024oFA(p1, out var p7, out var p8);
					p5 += p7;
					p6 += p8;
				}
			}
		}
		finally
		{
			_0024hp = num;
		}
	}

	private List<List<BattleActorBase>> _0024FgA(BattleGrid p1, List<BattleGrid> p2, List<BattleActorBase> p3)
	{
		List<List<BattleActorBase>> list = new List<List<BattleActorBase>>
		{
			new List<BattleActorBase>(),
			new List<BattleActorBase>(),
			new List<BattleActorBase>()
		};
		if (p1 == null)
		{
			return list;
		}
		Grid2D p4 = _0024luC(p1, null)._0024DH();
		BattleDir? battleDir = _0024UEA(_0024KuC(p1, null));
		Grid2D? grid2D = (battleDir.HasValue ? battleDir.Value._0024gf() : ((Grid2D?)null));
		if (!grid2D.HasValue)
		{
			return list;
		}
		foreach (BattleGrid item in p2)
		{
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar == null || !p3.Contains(battleActorChar))
			{
				continue;
			}
			Grid2D grid2D2 = Grid2D._0024KFb(item._0024DH(), p4);
			int num = grid2D2.X * grid2D.Value.X + grid2D2.Y * grid2D.Value.Y;
			int num2 = grid2D2.Y * grid2D.Value.X - grid2D2.X * grid2D.Value.Y;
			if (num > 0)
			{
				int num3 = ((num2 != 0) ? ((num2 == num) ? 1 : ((num2 == -num) ? 2 : (-1))) : 0);
				if (num3 >= 0 && !list.get_Item(num3).Contains(battleActorChar))
				{
					list.get_Item(num3).Add(battleActorChar);
				}
			}
		}
		return list;
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		_0024Gp.Clear();
		_0024hp = 0;
	}
}
