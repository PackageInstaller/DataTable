using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalBounceFlyingObjectHit : ActorSkillNonNormalAttackBase
{
	private readonly BounceFlyingObjectHit _0024WO;

	public ActorSkillNonNormalBounceFlyingObjectHit(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		_0024WO = new BounceFlyingObjectHit(m_conf.FuncParams, m_owner, m_conf.CastTargetFilterType, m_charOwner);
		_0024xdA(_0024WO);
	}

	public override bool _0024ToC(BattleActorBase _1)
	{
		if (!base._0024ToC(_1))
		{
			return false;
		}
		_0024WO._0024FGA(m_owner);
		return true;
	}

	protected override void _0024WoC()
	{
		base._0024WoC();
		_0024WO._0024gGA(this, m_skillPipeTargetList, _0024nFA(), true);
	}

	private bool _0024nFA()
	{
		if (m_conf.SkillDamageType != SkillDamageType.SkillDamageType_Heal)
		{
			return m_conf.SkillDamageType == SkillDamageType.SkillDamageType_ShieldHeal;
		}
		return true;
	}
}
