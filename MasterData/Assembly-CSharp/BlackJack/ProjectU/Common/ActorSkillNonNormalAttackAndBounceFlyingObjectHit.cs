using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillNonNormalAttackAndBounceFlyingObjectHit : ActorSkillNonNormalAttackBase
{
	private readonly AttackAndBounceFlyingObjectHit _0024VO;

	public ActorSkillNonNormalAttackAndBounceFlyingObjectHit(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
		_0024VO = new AttackAndBounceFlyingObjectHit(m_conf.FuncParams, m_owner);
		_0024xdA(_0024VO);
	}

	protected override void _0024WoC()
	{
		base._0024WoC();
		_0024VO._0024AGA(this, m_skillPipeTargetList, _1: true);
	}
}
