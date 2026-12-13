using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithTridentDamageShare(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	private List<List<BattleActorBase>> _0024Dp = new List<List<BattleActorBase>>();

	private int _0024ep;

	protected override void _0024WoC()
	{
		base._0024WoC();
		_0024Dp = _0024wFA(m_skillPipeSelectGrid, m_skillPipeGridList, m_skillPipeTargetList);
	}

	public override void _0024CpC(AttackInfo _1)
	{
		int num = _0024ep;
		try
		{
			foreach (List<BattleActorBase> item in _0024Dp)
			{
				_0024ep = item.Count;
				_0024KFA(_1, item);
			}
			foreach (List<BattleActorBase> item2 in _0024Dp)
			{
				_0024ep = item2.Count;
				_0024lFA(_1, item2);
			}
		}
		finally
		{
			_0024ep = num;
		}
	}

	protected override int _0024SoC()
	{
		return _0024ep;
	}

	protected override void _0024YoC()
	{
		_0024OeA(_0024DeA(), EnumerableEmptyRefs.EmptyListInts);
		foreach (List<BattleActorBase> item in _0024Dp)
		{
			if (item.Count != 0)
			{
				List<int> list = new List<int>(_0024eeA());
				if (item.Count == 1 && m_conf.FuncParams.Count > 0 && m_conf.FuncParams.get_Item(0) > 0)
				{
					list.Add(m_conf.FuncParams.get_Item(0));
				}
				_0024OeA(EnumerableEmptyRefs.EmptyListInts, list, item);
			}
		}
	}

	public void _0024VFA(BattleActorBase _1, BattleGrid _1, List<BattleGrid> _1, List<BattleActorBase> _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		List<List<BattleActorBase>> list = _0024wFA(_1, _1, _1);
		int num = _0024ep;
		try
		{
			foreach (List<BattleActorBase> item in list)
			{
				if (item.Contains(_1))
				{
					_0024ep = item.Count;
					_0024HFA(_1, out var _2, out var _3);
					_1 += _2;
					_1 += _3;
				}
			}
		}
		finally
		{
			_0024ep = num;
		}
	}

	private List<List<BattleActorBase>> _0024wFA(BattleGrid _1, List<BattleGrid> _1, List<BattleActorBase> _1)
	{
		List<List<BattleActorBase>> list = new List<List<BattleActorBase>>
		{
			new List<BattleActorBase>(),
			new List<BattleActorBase>(),
			new List<BattleActorBase>()
		};
		if (_1 == null)
		{
			return list;
		}
		Grid2D grid2D = _0024OOC(_1, null)._0024dH();
		BattleDir? battleDir = _0024REA(_0024oOC(_1, null));
		Grid2D? grid2D2 = (battleDir.HasValue ? battleDir.Value._0024Ff() : ((Grid2D?)null));
		if (!grid2D2.HasValue)
		{
			return list;
		}
		foreach (BattleGrid item in _1)
		{
			BattleActorChar battleActorChar = item._0024jH();
			if (battleActorChar == null || !_1.Contains(battleActorChar))
			{
				continue;
			}
			Grid2D grid2D3 = Grid2D._0024dfb(item._0024dH(), grid2D);
			int num = grid2D3.X * grid2D2.Value.X + grid2D3.Y * grid2D2.Value.Y;
			int num2 = grid2D3.Y * grid2D2.Value.X - grid2D3.X * grid2D2.Value.Y;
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

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		_0024Dp.Clear();
		_0024ep = 0;
	}
}
