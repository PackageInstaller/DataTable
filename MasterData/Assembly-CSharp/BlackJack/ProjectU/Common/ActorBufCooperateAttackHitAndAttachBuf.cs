using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCooperateAttackHitAndAttachBuf : ActorBufCooperateAttack
{
	public ActorBufCooperateAttackHitAndAttachBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024EKC()
	{
		foreach (AttackInfo activeSkillAttackInfo in m_owner._0024kgC().ActiveSkillAttackInfoList)
		{
			if (activeSkillAttackInfo.m_srcSkill != null && activeSkillAttackInfo.m_srcSkill._0024XsC() == SkillId)
			{
				base._0024EKC();
				break;
			}
		}
	}
}
