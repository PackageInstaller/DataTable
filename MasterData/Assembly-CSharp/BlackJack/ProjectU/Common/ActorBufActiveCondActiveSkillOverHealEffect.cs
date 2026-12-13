using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillOverHealEffect : ActorBufActiveCondBase
{
	public ActorBufActiveCondActiveSkillOverHealEffect(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1 == null || _1._0024al() == null)
		{
			return false;
		}
		FightCtx fightCtx = _1._0024al()._0024kgC();
		if (fightCtx == null)
		{
			return false;
		}
		if (fightCtx.ActiveSkill == null)
		{
			return false;
		}
		if (!(fightCtx.ActiveSkill is ActorSkillNormalAttackBase actorSkillNormalAttackBase) || actorSkillNormalAttackBase._0024LuC() != SkillDamageType.SkillDamageType_Heal || !actorSkillNormalAttackBase._0024WsC())
		{
			return false;
		}
		if (m_conf.CondParam1 == 0)
		{
			if (_1._0024al() != actorSkillNormalAttackBase._0024ysC())
			{
				return false;
			}
			foreach (AttackInfo activeSkillAttackInfo in fightCtx.ActiveSkillAttackInfoList)
			{
				if (activeSkillAttackInfo.m_srcSkill != actorSkillNormalAttackBase)
				{
					continue;
				}
				foreach (AttackEffectInfo item in activeSkillAttackInfo._0024wyA())
				{
					if (item.m_healInfo != null && item.m_healInfo.m_isFromActiveSkill && item.m_healInfo._0024lyA())
					{
						return true;
					}
				}
			}
			return false;
		}
		if (m_conf.CondParam1 == 1)
		{
			if (!actorSkillNormalAttackBase._0024XeA().Contains(_1._0024al()))
			{
				return false;
			}
			foreach (AttackInfo activeSkillAttackInfo2 in fightCtx.ActiveSkillAttackInfoList)
			{
				if (activeSkillAttackInfo2.m_srcSkill != actorSkillNormalAttackBase)
				{
					continue;
				}
				foreach (AttackEffectInfo item2 in activeSkillAttackInfo2._0024wyA())
				{
					if (item2.m_healInfo != null && item2.m_healInfo.m_isFromActiveSkill && item2.m_destActor == _1._0024al() && item2.m_healInfo._0024lyA())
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
