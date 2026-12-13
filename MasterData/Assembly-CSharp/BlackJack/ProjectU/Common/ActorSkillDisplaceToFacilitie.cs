using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillDisplaceToFacilitie : ActorSkillNonNormalAttackBase
{
	private BattleGrid _0024uO;

	public ActorSkillDisplaceToFacilitie(ConfigDataSkillInfo _1, ISkillEnv _1)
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

	protected override Grid2D _0024DOC()
	{
		if (m_skillPipeSelectGrid2 == null || m_skillPipeSelectGrid == null)
		{
			return base._0024DOC();
		}
		return Grid2D._0024dfb(m_skillPipeSelectGrid2._0024dH(), m_skillPipeSelectGrid._0024dH());
	}

	protected override BattleDir _0024oOC(BattleGrid _1, BattleGrid _1)
	{
		if (_1 == null)
		{
			return base._0024oOC(_1, null);
		}
		return _1._0024dH()._0024Gfb(_1._0024dH());
	}

	protected override bool _0024LoC(BattleGrid _1)
	{
		if (m_conf.GridSelectCond2.Count == 0)
		{
			return false;
		}
		if (!m_conf.GridSelectCond2.Contains(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir))
		{
			return false;
		}
		return _0024loC(_1, null);
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (!base._0024JoC(_1))
		{
			return false;
		}
		return _0024xfA(_1._0024NH());
	}

	public override bool _0024TOC(BattleGrid _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (!base._0024TOC(_1, _1, _1, out _1))
		{
			return false;
		}
		if (_0024oEA(_1, _1))
		{
			_1 = 0;
			return true;
		}
		_1 = 1032;
		return false;
	}

	protected override BattleGrid _0024OOC(BattleGrid _1, BattleGrid _1)
	{
		return _1;
	}

	protected override bool _0024loC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		if (_1 == null)
		{
			return base._0024loC(_1, _1);
		}
		foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond2)
		{
			if (item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir && !_0024NEA(_1, _1._0024dH()))
			{
				return false;
			}
		}
		return true;
	}

	protected override Grid2D _0024tOC(Grid2D? _1 = null)
	{
		if (_1.HasValue)
		{
			return _1.Value;
		}
		if (m_skillPipeSelectGrid != null)
		{
			return m_skillPipeSelectGrid._0024dH();
		}
		return m_owner._0024pbC();
	}

	public override void _0024rOC(List<BattleGridInfo4Attack> _1, BattleGrid _1, BattleGrid _1)
	{
		_0024uO = null;
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		BattleActorFacilitie battleActorFacilitie = _1._0024NH();
		if (battleActorFacilitie == null)
		{
			return;
		}
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024TdA())._0024OyC();
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>();
		for (int i = 0; i < _1.Count; i++)
		{
			BattleGridInfo4Attack item = _1.get_Item(i);
			BattleGrid battleGrid = item.m_battleGrid;
			if (battleGrid == null)
			{
				continue;
			}
			BattleActorChar battleActorChar = battleGrid._0024jH();
			BattleActorFacilitie battleActorFacilitie2 = battleGrid._0024NH();
			if (battleActorChar != null)
			{
				if (!BattleTeamTypeRelationship._0024FyA(m_owner, battleActorChar))
				{
					item.m_attackable = true;
				}
				if (battleGrid != _1)
				{
					list.Add(item);
				}
				break;
			}
			if (battleActorFacilitie2 != null)
			{
				if (battleGrid != _1)
				{
					list.Add(item);
				}
				break;
			}
			if (!BattleCompActorContainer._0024ZIA(BattleDir.BattleDir_Up, battleGrid._0024dH(), battleActorFacilitie.Config, null, battleCompMap, null, battleActorFacilitie._0024DbC(), battleActorFacilitie.Master))
			{
				break;
			}
			_0024uO = battleGrid;
			list.Add(item);
		}
		_1.Clear();
		_1.AddRange(list);
	}

	protected override void _0024ZoC(bool _1)
	{
		if (_0024uO != null && m_skillPipeSelectGrid != null)
		{
			BattleActorFacilitie battleActorFacilitie = m_skillPipeSelectGrid._0024NH();
			if (battleActorFacilitie != null)
			{
				BattleGrid battleGrid = _0024uO;
				((IBattleCompOwner)_0024TdA())._0024OyC()._0024LZc(battleActorFacilitie, battleGrid._0024dH(), null, true, false);
				battleActorFacilitie._0024QBA(battleGrid);
				battleActorFacilitie._0024wZA(battleActorFacilitie, battleGrid._0024dH(), _1: true, 0, 0);
				battleActorFacilitie._0024nDC(battleActorFacilitie);
			}
		}
	}

	private bool _0024xfA(BattleActorFacilitie _1)
	{
		if (_1 == null || _1._0024yBA())
		{
			return false;
		}
		BattleTeamType battleTeamType = _1._0024kbC();
		if (!battleTeamType._0024GyA())
		{
			return battleTeamType._0024hyA();
		}
		return true;
	}
}
