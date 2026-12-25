using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillOverHealEffect : ActorBufActiveCondBase
{
	public ActorBufActiveCondActiveSkillOverHealEffect(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1 == null || p1._0024al() == null)
		{
			return false;
		}
		FightCtx fightCtx = p1._0024al()._0024ghC();
		if (fightCtx == null)
		{
			return false;
		}
		if (fightCtx.ActiveSkill == null)
		{
			return false;
		}
		if (!(fightCtx.ActiveSkill is ActorSkillNormalAttackBase actorSkillNormalAttackBase) || actorSkillNormalAttackBase._0024mvC() != SkillDamageType.SkillDamageType_Heal || !actorSkillNormalAttackBase._0024vtC())
		{
			return false;
		}
		if (m_conf.CondParam1 == 0)
		{
			if (p1._0024al() != actorSkillNormalAttackBase._0024WtC())
			{
				return false;
			}
			foreach (AttackInfo activeSkillAttackInfo in fightCtx.ActiveSkillAttackInfoList)
			{
				if (activeSkillAttackInfo.m_srcSkill != actorSkillNormalAttackBase)
				{
					continue;
				}
				foreach (AttackEffectInfo item in activeSkillAttackInfo._0024qYA())
				{
					if (item.m_healInfo != null && item.m_healInfo.m_isFromActiveSkill && item.m_healInfo._0024fYA())
					{
						return true;
					}
				}
			}
			return false;
		}
		if (m_conf.CondParam1 == 1)
		{
			if (!actorSkillNormalAttackBase._0024cEA().Contains(p1._0024al()))
			{
				return false;
			}
			foreach (AttackInfo activeSkillAttackInfo2 in fightCtx.ActiveSkillAttackInfoList)
			{
				if (activeSkillAttackInfo2.m_srcSkill != actorSkillNormalAttackBase)
				{
					continue;
				}
				foreach (AttackEffectInfo item2 in activeSkillAttackInfo2._0024qYA())
				{
					if (item2.m_healInfo != null && item2.m_healInfo.m_isFromActiveSkill && item2.m_destActor == p1._0024al() && item2.m_healInfo._0024fYA())
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}
}
