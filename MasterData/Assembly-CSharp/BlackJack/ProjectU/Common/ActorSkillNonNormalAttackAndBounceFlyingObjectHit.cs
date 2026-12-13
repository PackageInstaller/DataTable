using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalAttackAndBounceFlyingObjectHit : ActorSkillNonNormalAttackBase
{
	private readonly AttackAndBounceFlyingObjectHit _0024qO;

	public ActorSkillNonNormalAttackAndBounceFlyingObjectHit(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		_0024qO = new AttackAndBounceFlyingObjectHit(m_conf.FuncParams, m_owner);
		_0024UdA(_0024qO);
	}

	protected override void _0024tSC()
	{
		base._0024tSC();
		_0024qO._0024XgA(this, m_skillPipeTargetList, _1: true);
	}
}
