using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalAttackAndBounceFlyingObjectHit : ActorSkillNonNormalAttackBase
{
	private readonly AttackAndBounceFlyingObjectHit _0024YO;

	public ActorSkillNonNormalAttackAndBounceFlyingObjectHit(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
		_0024YO = new AttackAndBounceFlyingObjectHit(m_conf.FuncParams, m_owner);
		_0024ZdA(_0024YO);
	}

	protected override void _0024tTC()
	{
		base._0024tTC();
		_0024YO._0024mGA(this, m_skillPipeTargetList, p3: true);
	}
}
