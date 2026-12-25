using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalBounceFlyingObjectHit : ActorSkillNonNormalAttackBase
{
	private readonly BounceFlyingObjectHit _0024ZO;

	public ActorSkillNonNormalBounceFlyingObjectHit(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
		_0024ZO = new BounceFlyingObjectHit(m_conf.FuncParams, m_owner, m_conf.CastTargetFilterType, m_charOwner);
		_0024ZdA(_0024ZO);
	}

	public override bool _0024qTC(BattleActorBase p1)
	{
		if (!base._0024qTC(p1))
		{
			return false;
		}
		_0024ZO._0024rGA(m_owner);
		return true;
	}

	protected override void _0024tTC()
	{
		base._0024tTC();
		_0024ZO._0024RGA(this, m_skillPipeTargetList, _0024TFA(), p4: true);
	}

	private bool _0024TFA()
	{
		if (m_conf.SkillDamageType != SkillDamageType.SkillDamageType_Heal)
		{
			return m_conf.SkillDamageType == SkillDamageType.SkillDamageType_ShieldHeal;
		}
		return true;
	}
}
