using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillDisplaceNonNormal : ActorSkillNonNormalAttackBase
{
	public ActorSkillDisplaceNonNormal(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	public override bool _0024CSC(out int _1, List<int> _1 = null)
	{
		if (!base._0024CSC(out _1, _1))
		{
			return false;
		}
		return !m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportPostive);
	}

	protected override bool _0024ntC()
	{
		return false;
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (!base._0024GSC(_1))
		{
			return false;
		}
		return _0024UfA(_1);
	}

	protected bool _0024UfA(BattleGrid _1)
	{
		if (m_charOwner == null)
		{
			return false;
		}
		if (!m_conf.GridSelectCond.Contains(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_StandableSpace3by3) && !_1._0024FH(m_charOwner))
		{
			return false;
		}
		return true;
	}

	protected override void _0024tSC()
	{
		foreach (BattleGridInfo4Attack item in _0024HSC(m_skillPipeSelectGrid))
		{
			if (m_skillPipeSelectGrid == item.m_battleGrid && _0024NEA(m_owner._0024SFC(), m_conf.CastTargetFilterType))
			{
				m_skillPipeTargetList.Add(m_owner);
				break;
			}
		}
		base._0024tSC();
	}

	public override List<BattleActorChar> _0024mtC(BattleGrid _1, BattleGrid _1, BattleGrid _1 = null)
	{
		if (!_0024UfA(_1))
		{
			return EnumerableEmptyRefs.EmptyActorChars;
		}
		m_charOwner._0024cjC(_1._0024DH());
		List<BattleActorChar> result = base._0024mtC(_1, _1, _1);
		m_charOwner._0024cjC(_1._0024DH(), _1: false);
		m_env._0024gQC()._0024cfd();
		return result;
	}

	public override bool _0024MtC(BattleGrid _1, BattleGrid _1)
	{
		return true;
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
