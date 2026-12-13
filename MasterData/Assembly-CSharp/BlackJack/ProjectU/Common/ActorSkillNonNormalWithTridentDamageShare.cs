using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalWithTridentDamageShare(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	private List<List<BattleActorBase>> _0024yO = new List<List<BattleActorBase>>();

	private int _0024YO;

	protected override void _0024tSC()
	{
		base._0024tSC();
		_0024yO = _0024TFA(m_skillPipeSelectGrid, m_skillPipeGridList, m_skillPipeTargetList);
	}

	public override void _0024ztC(AttackInfo _1)
	{
		int num = _0024YO;
		try
		{
			foreach (List<BattleActorBase> item in _0024yO)
			{
				_0024YO = item.Count;
				_0024IFA(_1, item);
			}
			foreach (List<BattleActorBase> item2 in _0024yO)
			{
				_0024YO = item2.Count;
				_0024jFA(_1, item2);
			}
		}
		finally
		{
			_0024YO = num;
		}
	}

	protected override int _0024PSC()
	{
		return _0024YO;
	}

	protected override void _0024vSC()
	{
		_0024qEA(_0024BeA(), EnumerableEmptyRefs.EmptyListInts);
		foreach (List<BattleActorBase> item in _0024yO)
		{
			if (item.Count != 0)
			{
				List<int> list = new List<int>(_0024ceA());
				if (item.Count == 1 && m_conf.FuncParams.Count > 0 && m_conf.FuncParams.get_Item(0) > 0)
				{
					list.Add(m_conf.FuncParams.get_Item(0));
				}
				_0024qEA(EnumerableEmptyRefs.EmptyListInts, list, item);
			}
		}
	}

	public void _0024tFA(BattleActorBase _1, BattleGrid _1, List<BattleGrid> _1, List<BattleActorBase> _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		List<List<BattleActorBase>> list = _0024TFA(_1, _1, _1);
		int num = _0024YO;
		try
		{
			foreach (List<BattleActorBase> item in list)
			{
				if (item.Contains(_1))
				{
					_0024YO = item.Count;
					_0024FFA(_1, out var _2, out var _3);
					_1 += _2;
					_1 += _3;
				}
			}
		}
		finally
		{
			_0024YO = num;
		}
	}

	private List<List<BattleActorBase>> _0024TFA(BattleGrid _1, List<BattleGrid> _1, List<BattleActorBase> _1)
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
		Grid2D grid2D = _0024ltC(_1, null)._0024DH();
		BattleDir? battleDir = _0024PEA(_0024KtC(_1, null));
		Grid2D? grid2D2 = (battleDir.HasValue ? battleDir.Value._0024gf() : ((Grid2D?)null));
		if (!grid2D2.HasValue)
		{
			return list;
		}
		foreach (BattleGrid item in _1)
		{
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar == null || !_1.Contains(battleActorChar))
			{
				continue;
			}
			Grid2D grid2D3 = Grid2D._0024Efb(item._0024DH(), grid2D);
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

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		_0024yO.Clear();
		_0024YO = 0;
	}
}
