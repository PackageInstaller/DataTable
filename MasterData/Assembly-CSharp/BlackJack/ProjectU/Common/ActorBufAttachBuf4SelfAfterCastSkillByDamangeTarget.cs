using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfAfterCastSkillByDamangeTarget : ActorBufAttachBuf
{
	public ActorBufAttachBuf4SelfAfterCastSkillByDamangeTarget(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override bool _0024MFC()
	{
		return _0024RFC() >= 1;
	}

	protected override int _0024RFC()
	{
		FightCtx fightCtx = _0024El()._0024SYC();
		if (fightCtx.ActiveSkillAttackInfo == null || fightCtx.ActiveSkill == null)
		{
			return 0;
		}
		if (fightCtx.ActiveSkill._0024boC() != m_owner)
		{
			return 0;
		}
		int num = 0;
		foreach (AttackEffectInfo item in fightCtx.ActiveSkillAttackInfo._0024UyA())
		{
			if (item.m_damageInfo != null && item.m_damageInfo.AllDamage != 0)
			{
				num++;
			}
		}
		return num;
	}
}
