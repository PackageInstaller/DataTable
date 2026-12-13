using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillDisplaceNonNormal : ActorSkillNonNormalAttackBase
{
	public ActorSkillDisplaceNonNormal(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	public override bool _0024FoC(out int _1, List<int> _1 = null)
	{
		if (!base._0024FoC(out _1, _1))
		{
			return false;
		}
		return !m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportPostive);
	}

	protected override bool _0024QOC()
	{
		return false;
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (!base._0024JoC(_1))
		{
			return false;
		}
		return _0024WfA(_1);
	}

	protected bool _0024WfA(BattleGrid _1)
	{
		if (m_charOwner == null)
		{
			return false;
		}
		if (!m_conf.GridSelectCond.Contains(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_StandableSpace3by3) && !_1._0024fH(m_charOwner))
		{
			return false;
		}
		return true;
	}

	protected override void _0024WoC()
	{
		foreach (BattleGridInfo4Attack item in _0024KoC(m_skillPipeSelectGrid))
		{
			if (m_skillPipeSelectGrid == item.m_battleGrid && _0024PEA(m_owner._0024WbC(), m_conf.CastTargetFilterType))
			{
				m_skillPipeTargetList.Add(m_owner);
				break;
			}
		}
		base._0024WoC();
	}

	public override List<BattleActorChar> _0024POC(BattleGrid _1, BattleGrid _1, BattleGrid _1 = null)
	{
		if (!_0024WfA(_1))
		{
			return EnumerableEmptyRefs.EmptyActorChars;
		}
		m_charOwner._0024gEC(_1._0024dH());
		List<BattleActorChar> result = base._0024POC(_1, _1, _1);
		m_charOwner._0024gEC(_1._0024dH(), _1: false);
		m_env._0024JmC()._0024aAd();
		return result;
	}

	public override bool _0024qOC(BattleGrid _1, BattleGrid _1)
	{
		return true;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		m_owner._0024zZA(m_owner, m_skillPipeSelectGrid._0024dH(), _1: true, actionProcessAttackBase?.m_id ?? 0, 0);
		m_env._0024JmC()._0024dZC(m_owner as BattleActorChar, m_skillPipeSelectGrid._0024dH());
		_0024KeA(m_owner);
		m_charOwner._0024nDC(m_owner as BattleActorChar);
		m_charOwner._0024NDC(m_owner._0024EbC());
		base._0024WoC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			actionProcessAttackBase._0024KZA(skillPipeTarget._0024EbC());
		}
		base._0024IoC(_1, true);
		_0024fDA();
		m_env._0024JmC()._0024JAd();
	}
}
