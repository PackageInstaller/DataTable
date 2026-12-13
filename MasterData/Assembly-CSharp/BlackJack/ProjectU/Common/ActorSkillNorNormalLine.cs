using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNorNormalLine : ActorSkillNonNormalAttackBase
{
	public ActorSkillNorNormalLine(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024NoC(BattleGrid _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _0024LoC(_1);
	}

	protected override BattleGrid _0024koC(BattleGrid _1)
	{
		return _1;
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (!base._0024JoC(_1))
		{
			return false;
		}
		return _0024WFA(_1);
	}

	protected override bool _0024loC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		if (_1 == null || _1 == null || _1 == _1)
		{
			return false;
		}
		if (!Grid2D._0024Afb(_1._0024dH(), _1._0024dH()))
		{
			return false;
		}
		if (!base._0024loC(_1, _1, _1))
		{
			return false;
		}
		return _0024WFA(_1);
	}

	protected override bool _0024LoC(BattleGrid _1)
	{
		return _0024loC(_1, null, m_skillPipeSelectGrid);
	}

	public override bool _0024TOC(BattleGrid _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (Grid2D._0024ZEb(_1, Grid2D.Null))
		{
			_1 = 1032;
			return false;
		}
		if (!base._0024TOC(_1, _1, _1, out _1))
		{
			return false;
		}
		BattleGrid battleGrid = m_env._0024CPC(_1);
		BattleGrid battleGrid2 = m_env._0024CPC(_1);
		if (battleGrid == null || battleGrid2 == null || !_0024loC(battleGrid2, null, battleGrid))
		{
			_1 = 1032;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024WFA(BattleGrid _1)
	{
		if (m_conf.FacilitieID <= 0)
		{
			return true;
		}
		if (_1 == null)
		{
			return false;
		}
		if (!_0024xFA(out var _2, out var _3))
		{
			return false;
		}
		if (!(m_owner is IBattleActorCharCompOwner battleActorCharCompOwner))
		{
			return false;
		}
		if (!(battleActorCharCompOwner._0024tNC() is IBattleCompOwner battleCompOwner))
		{
			return false;
		}
		IBattleCompMap battleCompMap = battleCompOwner._0024OyC();
		return BattleCompActorContainer._0024ZIA(BattleDir.BattleDir_Up, _1._0024dH(), _2, _3, battleCompMap, null, BattleActorSourceType.Summon, m_owner);
	}

	private bool _0024xFA(out ConfigDataFacilitieInfo _1, out ConfigDataFacilitieStateInfo _1)
	{
		_1 = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(m_conf.FacilitieID);
		_1 = null;
		if (_1 == null || _1.States.Count == 0)
		{
			return false;
		}
		_1 = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(_1.States.get_Item(0));
		return _1 != null;
	}

	public override List<BattleGridInfo4Attack> _0024KoC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null, SkillFormType? _1 = null)
	{
		if (_1 == null || _1 == null)
		{
			return base._0024KoC(_1, _1, _1, _1, _1);
		}
		Grid2D grid2D = _1._0024dH();
		Grid2D grid2D2 = _1._0024dH();
		if (!Grid2D._0024Afb(grid2D, grid2D2))
		{
			return base._0024KoC(_1, _1, _1, _1, _1);
		}
		List<Grid2D> list = Grid2D._0024bfb(grid2D, grid2D2);
		list.Add(grid2D);
		list.Add(grid2D2);
		List<BattleGridInfo4Attack> list2 = new List<BattleGridInfo4Attack>();
		foreach (Grid2D item in list)
		{
			BattleGrid battleGrid = m_env._0024dPC(item.X, item.Y);
			if (battleGrid != null && (battleGrid._0024BH() != GridType.GridType_Invalid || !_0024NOC()))
			{
				list2.Add(new BattleGridInfo4Attack
				{
					m_battleGrid = battleGrid
				});
			}
		}
		_0024lEA(list2);
		ActorSkillBase._0024zeA(list2, _1);
		return list2;
	}
}
