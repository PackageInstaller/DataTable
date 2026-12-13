using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTeleportAndCastDirSkill : ActorSkillNonNormalAttackBase
{
	public ActorSkillTeleportAndCastDirSkill(ConfigDataSkillInfo _1, ISkillEnv _1)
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

	public override bool _0024CSC(out int _1, List<int> _1 = null)
	{
		if (!base._0024CSC(out _1, _1))
		{
			return false;
		}
		return !m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportPostive);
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
			return base._0024KtC(_1, _1);
		}
		return _1._0024DH()._0024ifb(_1._0024DH());
	}

	protected override BattleGrid _0024ltC(BattleGrid _1, BattleGrid _1)
	{
		return _1;
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (!base._0024GSC(_1))
		{
			return false;
		}
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return false;
		}
		if (!_1._0024FH(battleActorChar))
		{
			return false;
		}
		return true;
	}

	protected override bool _0024iSC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		if (_1 == null)
		{
			return base._0024iSC(_1, _1, _1);
		}
		foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond2)
		{
			if (item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Dir && !_0024mEA(_1._0024DH(), _1._0024DH()))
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

	protected override bool _0024ISC(BattleGrid _1)
	{
		BattleActorBase owner = m_owner;
		if (!_0024iSC(_1, owner))
		{
			return false;
		}
		BattleDir value = _0024KtC(m_skillPipeSelectGrid, _1);
		ListUsePool<BattleGrid> listUsePool = _0024HEA(m_skillPipeSelectGrid, _0024EEA(), value);
		bool result = listUsePool.Contains(_1);
		listUsePool._0024if();
		return result;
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

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		m_owner._0024Aab(m_owner, m_skillPipeSelectGrid._0024DH(), _1: true, actionProcessAttackBase?.m_id ?? 0, 0);
		m_env._0024gQC()._0024fed(m_owner as BattleActorChar, m_skillPipeSelectGrid._0024DH());
		_0024IeA(m_owner);
		m_charOwner._0024IiC(m_owner as BattleActorChar);
		m_charOwner._0024jiC(m_owner._0024AFC());
		base._0024tSC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024mZA(skillPipeTarget._0024AFC());
		}
		base._0024FSC(_1, true);
		_0024CDA();
		m_env._0024gQC()._0024Lfd();
	}
}
