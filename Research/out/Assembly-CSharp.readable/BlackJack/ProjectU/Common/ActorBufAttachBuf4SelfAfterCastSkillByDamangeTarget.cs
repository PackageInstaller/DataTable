using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfAfterCastSkillByDamangeTarget : ActorBufAttachBuf
{
	public ActorBufAttachBuf4SelfAfterCastSkillByDamangeTarget(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override bool _0024GlC()
	{
		return _0024LlC() >= 1;
	}

	protected override int _0024LlC()
	{
		FightCtx fightCtx = _0024El()._0024Wed();
		if (fightCtx.ActiveSkillAttackInfo == null || fightCtx.ActiveSkill == null)
		{
			return 0;
		}
		if (fightCtx.ActiveSkill._0024WtC() != m_owner)
		{
			return 0;
		}
		int num = 0;
		foreach (AttackEffectInfo item in fightCtx.ActiveSkillAttackInfo._0024qYA())
		{
			if (item.m_damageInfo != null && item.m_damageInfo.AllDamage != 0)
			{
				num++;
			}
		}
		return num;
	}
}
