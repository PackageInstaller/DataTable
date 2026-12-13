using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondDmgBySrcActorTeamType : ActorBufActiveCondBase
{
	public ActorBufActiveCondDmgBySrcActorTeamType(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondDmgBySrcActorTeamType: 1");
			return false;
		}
		if (_1._0024al() == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondDmgBySrcActorTeamType: 2 " + _1._0024wK());
			return false;
		}
		FightCtx fightCtx = _1._0024al()._0024kgC();
		if (fightCtx == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondDmgBySrcActorTeamType: 3 " + _1._0024wK());
			return false;
		}
		AttackInfo activeSkillAttackInfo = fightCtx.ActiveSkillAttackInfo;
		_1._0024al();
		BattleActorChar battleActorChar = _1._0024bl();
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
			if (battleActorBase != null && battleActorBase._0024gFC() == battleActorChar._0024gFC())
			{
				foreach (AttackEffectInfo item in activeSkillAttackInfo._0024wyA())
				{
					if (item == null)
					{
						DebugUtility._0024rdb("ActorBufActiveCondDmgBySrcActorTeamType: 4 " + _1._0024wK());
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
			if (value == null || value.m_srcActor == null || value.m_srcActor._0024gFC() != battleActorChar._0024gFC())
			{
				continue;
			}
			foreach (AttackEffectInfo item2 in value._0024wyA())
			{
				if (item2 == null)
				{
					DebugUtility._0024rdb("ActorBufActiveCondDmgBySrcActorTeamType: 5 " + _1._0024wK());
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
