using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondDmgBySrcActor : ActorBufActiveCondBase
{
	public ActorBufActiveCondDmgBySrcActor(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondDmgBySrcActor: 1");
			return false;
		}
		if (p1._0024al() == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondDmgBySrcActor: 2 " + p1._0024wK());
			return false;
		}
		FightCtx fightCtx = p1._0024al()._0024ghC();
		if (fightCtx == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondDmgBySrcActor: 3 " + p1._0024wK());
			return false;
		}
		AttackInfo activeSkillAttackInfo = fightCtx.ActiveSkillAttackInfo;
		p1._0024al();
		BattleActorChar battleActorChar = p1._0024bl();
		if (battleActorChar == null)
		{
			return false;
		}
		if (activeSkillAttackInfo != null && activeSkillAttackInfo.m_srcSkill != null)
		{
			BattleActorBase battleActorBase = activeSkillAttackInfo.m_srcActor;
			if (activeSkillAttackInfo.m_srcSkill.SrcBufActor != null)
			{
				battleActorBase = activeSkillAttackInfo.m_srcSkill.SrcBufActor;
			}
			if (battleActorBase == battleActorChar)
			{
				foreach (AttackEffectInfo item in activeSkillAttackInfo._0024qYA())
				{
					if (item == null)
					{
						DebugUtility._0024WDb("ActorBufActiveCondDmgBySrcActor: 4 " + p1._0024wK());
						continue;
					}
					DamageInfo damageInfo = item.m_damageInfo;
					if (damageInfo == null || (damageInfo.m_damageFlag & 0x20) == 0)
					{
						continue;
					}
					return true;
				}
			}
		}
		if (fightCtx.MapPassiveSkillAttackInfos.TryGetValue(battleActorChar._0024wgC(), out var value) && value != null)
		{
			foreach (AttackEffectInfo item2 in value._0024qYA())
			{
				if (item2 == null)
				{
					DebugUtility._0024WDb("ActorBufActiveCondDmgBySrcActor: 5 " + p1._0024wK());
					continue;
				}
				DamageInfo damageInfo2 = item2.m_damageInfo;
				if (damageInfo2 == null || (damageInfo2.m_damageFlag & 0x20) == 0)
				{
					continue;
				}
				return true;
			}
		}
		return false;
	}
}
