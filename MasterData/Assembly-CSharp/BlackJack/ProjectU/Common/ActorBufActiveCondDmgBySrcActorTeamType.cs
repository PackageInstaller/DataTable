using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondDmgBySrcActorTeamType : ActorBufActiveCondBase
{
	public ActorBufActiveCondDmgBySrcActorTeamType(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondDmgBySrcActorTeamType: 1");
			return false;
		}
		if (p1._0024al() == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondDmgBySrcActorTeamType: 2 " + p1._0024wK());
			return false;
		}
		FightCtx fightCtx = p1._0024al()._0024ghC();
		if (fightCtx == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondDmgBySrcActorTeamType: 3 " + p1._0024wK());
			return false;
		}
		AttackInfo activeSkillAttackInfo = fightCtx.ActiveSkillAttackInfo;
		p1._0024al();
		BattleActorChar battleActorChar = p1._0024bl();
		if (battleActorChar == null)
		{
			return false;
		}
		if (activeSkillAttackInfo != null && activeSkillAttackInfo.m_srcSkill != null && activeSkillAttackInfo.m_srcSkill.SrcBufActor != null)
		{
			BattleActorBase battleActorBase = activeSkillAttackInfo.m_srcActor;
			if (activeSkillAttackInfo.m_srcSkill.SrcBufActor != null)
			{
				battleActorBase = activeSkillAttackInfo.m_srcSkill.SrcBufActor;
			}
			if (battleActorBase != null && battleActorBase._0024BGC() == battleActorChar._0024BGC())
			{
				foreach (AttackEffectInfo item in activeSkillAttackInfo._0024qYA())
				{
					if (item == null)
					{
						DebugUtility._0024WDb("ActorBufActiveCondDmgBySrcActorTeamType: 4 " + p1._0024wK());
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
		foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
		{
			AttackInfo value = mapPassiveSkillAttackInfo.Value;
			if (value == null || value.m_srcActor == null || value.m_srcActor._0024BGC() != battleActorChar._0024BGC())
			{
				continue;
			}
			foreach (AttackEffectInfo item2 in value._0024qYA())
			{
				if (item2 == null)
				{
					DebugUtility._0024WDb("ActorBufActiveCondDmgBySrcActorTeamType: 5 " + p1._0024wK());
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
