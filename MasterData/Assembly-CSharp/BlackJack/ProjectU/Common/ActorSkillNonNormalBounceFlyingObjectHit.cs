using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalBounceFlyingObjectHit : ActorSkillNonNormalAttackBase
{
	private readonly BounceFlyingObjectHit _0024rO;

	public ActorSkillNonNormalBounceFlyingObjectHit(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		_0024rO = new BounceFlyingObjectHit(m_conf.FuncParams, m_owner, m_conf.CastTargetFilterType, m_charOwner);
		_0024UdA(_0024rO);
	}

	public override bool _0024QSC(BattleActorBase _1)
	{
		if (!base._0024QSC(_1))
		{
			return false;
		}
		_0024rO._0024CGA(m_owner);
		return true;
	}

	protected override void _0024tSC()
	{
		base._0024tSC();
		_0024rO._0024dGA(this, m_skillPipeTargetList, _0024lFA(), true);
	}

	private bool _0024lFA()
	{
		if (m_conf.SkillDamageType != SkillDamageType.SkillDamageType_Heal)
		{
			return m_conf.SkillDamageType == SkillDamageType.SkillDamageType_ShieldHeal;
		}
		return true;
	}
}
