using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillDisplaceToFacilitie : ActorSkillNonNormalAttackBase
{
	private BattleGrid _0024OO;

	public ActorSkillDisplaceToFacilitie(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024KSC(BattleGrid _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _0024ISC(_1);
	}

	protected override Grid2D _0024atC()
	{
		if (m_skillPipeSelectGrid2 == null || m_skillPipeSelectGrid == null)
		{
			return base._0024atC();
		}
		return Grid2D._0024Efb(m_skillPipeSelectGrid2._0024DH(), m_skillPipeSelectGrid._0024DH());
	}

	protected override BattleDir _0024KtC(BattleGrid _1, BattleGrid _1)
	{
		if (_1 == null)
		{
			return base._0024KtC(_1, null);
		}
		return _1._0024DH()._0024ifb(_1._0024DH());
	}

	protected override bool _0024ISC(BattleGrid _1)
	{
		if (m_conf.GridSelectCond2.Count == 0)
		{
			return false;
		}
		if (!m_conf.GridSelectCond2.Contains(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir))
		{
			return false;
		}
		return _0024iSC(_1, null);
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (!base._0024GSC(_1))
		{
			return false;
		}
		return _0024vfA(_1._0024oH());
	}

	public override bool _0024qtC(BattleGrid _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (!base._0024qtC(_1, _1, _1, out _1))
		{
			return false;
		}
		if (_0024mEA(_1, _1))
		{
			_1 = 0;
			return true;
		}
		_1 = 1032;
		return false;
	}

	protected override BattleGrid _0024ltC(BattleGrid _1, BattleGrid _1)
	{
		return _1;
	}

	protected override bool _0024iSC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		if (_1 == null)
		{
			return base._0024iSC(_1, _1);
		}
		foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond2)
		{
			if (item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir && !_0024LEA(_1, _1._0024DH()))
			{
				return false;
			}
		}
		return true;
	}

	protected override Grid2D _0024PtC(Grid2D? _1 = null)
	{
		if (_1.HasValue)
		{
			return _1.Value;
		}
		if (m_skillPipeSelectGrid != null)
		{
			return m_skillPipeSelectGrid._0024DH();
		}
		return m_owner._0024lFC();
	}

	public override void _0024NtC(List<BattleGridInfo4Attack> _1, BattleGrid _1, BattleGrid _1)
	{
		_0024OO = null;
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		BattleActorFacilitie battleActorFacilitie = _1._0024oH();
		if (battleActorFacilitie == null)
		{
			return;
		}
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024rdA())._0024QCd();
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>();
		for (int i = 0; i < _1.Count; i++)
		{
			BattleGridInfo4Attack item = _1.get_Item(i);
			BattleGrid battleGrid = item.m_battleGrid;
			if (battleGrid == null)
			{
				continue;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			BattleActorFacilitie battleActorFacilitie2 = battleGrid._0024oH();
			if (battleActorChar != null)
			{
				if (!BattleTeamTypeRelationship._0024hyA(m_owner, battleActorChar))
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
			if (!BattleCompActorContainer._0024ejA(BattleDir.BattleDir_Up, battleGrid._0024DH(), battleActorFacilitie.Config, null, battleCompMap, null, battleActorFacilitie._0024ZfC(), battleActorFacilitie.Master))
			{
				break;
			}
			_0024OO = battleGrid;
			list.Add(item);
		}
		_1.Clear();
		_1.AddRange(list);
	}

	protected override void _0024wSC(bool _1)
	{
		if (_0024OO != null && m_skillPipeSelectGrid != null)
		{
			BattleActorFacilitie battleActorFacilitie = m_skillPipeSelectGrid._0024oH();
			if (battleActorFacilitie != null)
			{
				BattleGrid battleGrid = _0024OO;
				((IBattleCompOwner)_0024rdA())._0024QCd()._0024heC(battleActorFacilitie, battleGrid._0024DH(), null, true, false);
				battleActorFacilitie._0024oBA(battleGrid);
				battleActorFacilitie._0024XZA(battleActorFacilitie, battleGrid._0024DH(), _1: true, 0, 0);
				battleActorFacilitie._0024IiC(battleActorFacilitie);
			}
		}
	}

	private bool _0024vfA(BattleActorFacilitie _1)
	{
		if (_1 == null || _1._0024VBA())
		{
			return false;
		}
		BattleTeamType battleTeamType = _1._0024gFC();
		if (!battleTeamType._0024iyA())
		{
			return battleTeamType._0024IyA();
		}
		return true;
	}
}
