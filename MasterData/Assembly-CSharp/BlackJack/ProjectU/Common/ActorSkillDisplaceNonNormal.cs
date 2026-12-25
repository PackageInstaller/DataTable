using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillDisplaceNonNormal : ActorSkillNonNormalAttackBase
{
	public ActorSkillDisplaceNonNormal(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	public override bool _0024bTC(out int p1, List<int> p2 = null)
	{
		if (!base._0024bTC(out p1, p2))
		{
			return false;
		}
		return !m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive);
	}

	protected override bool _0024nuC()
	{
		return false;
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (!base._0024fTC(p1))
		{
			return false;
		}
		return _0024ZfA(p1);
	}

	protected bool _0024ZfA(BattleGrid p1)
	{
		if (m_charOwner == null)
		{
			return false;
		}
		if (!m_conf.GridSelectCond.Contains(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_StandableSpace3by3) && !p1._0024FH(m_charOwner))
		{
			return false;
		}
		return true;
	}

	protected override void _0024tTC()
	{
		foreach (BattleGridInfo4Attack item in _0024gTC(m_skillPipeSelectGrid))
		{
			if (m_skillPipeSelectGrid == item.m_battleGrid && _0024SEA(m_owner._0024oGC(), m_conf.CastTargetFilterType))
			{
				m_skillPipeTargetList.Add(m_owner);
				break;
			}
		}
		base._0024tTC();
	}

	public override List<BattleActorChar> _0024muC(BattleGrid p1, BattleGrid p2, BattleGrid p3 = null)
	{
		if (!_0024ZfA(p2))
		{
			return EnumerableEmptyRefs.EmptyActorChars;
		}
		m_charOwner._0024yJC(p2._0024DH());
		List<BattleActorChar> result = base._0024muC(p1, p2, p3);
		m_charOwner._0024yJC(p1._0024DH(), p2: false);
		m_env._0024ERC()._0024egd();
		return result;
	}

	public override bool _0024MuC(BattleGrid p1, BattleGrid p2)
	{
		return true;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		m_owner._0024fAb(m_owner, m_skillPipeSelectGrid._0024DH(), p4: true, actionProcessAttackBase?.m_id ?? 0, 0);
		m_env._0024ERC()._0024hfd(m_owner as BattleActorChar, m_skillPipeSelectGrid._0024DH());
		_0024neA(m_owner);
		m_charOwner._0024EjC(m_owner as BattleActorChar);
		m_charOwner._0024fjC(m_owner._0024wgC());
		base._0024tTC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024Qab(skillPipeTarget._0024wgC());
		}
		base._0024eTC(p1, p2: true);
		_0024HDA();
		m_env._0024ERC()._0024Ngd();
	}
}
