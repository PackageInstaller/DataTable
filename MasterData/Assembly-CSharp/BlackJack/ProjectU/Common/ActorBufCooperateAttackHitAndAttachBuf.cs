using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCooperateAttackHitAndAttachBuf : ActorBufCooperateAttack
{
	public ActorBufCooperateAttackHitAndAttachBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024cLC()
	{
		foreach (AttackInfo activeSkillAttackInfo in m_owner._0024ghC().ActiveSkillAttackInfoList)
		{
			if (activeSkillAttackInfo.m_srcSkill != null && activeSkillAttackInfo.m_srcSkill._0024wtC() == SkillId)
			{
				base._0024cLC();
				break;
			}
		}
	}
}
