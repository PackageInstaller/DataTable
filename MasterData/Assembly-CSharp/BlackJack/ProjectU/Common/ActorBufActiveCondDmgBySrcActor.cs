using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondDmgBySrcActor : ActorBufActiveCondBase
{
	public ActorBufActiveCondDmgBySrcActor(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondDmgBySrcActor: 1");
			return false;
		}
		if (_1._0024al() == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondDmgBySrcActor: 2 " + _1._0024wK());
			return false;
		}
		FightCtx fightCtx = _1._0024al()._0024kgC();
		if (fightCtx == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondDmgBySrcActor: 3 " + _1._0024wK());
			return false;
		}
		AttackInfo activeSkillAttackInfo = fightCtx.ActiveSkillAttackInfo;
		_1._0024al();
		BattleActorChar battleActorChar = _1._0024bl();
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
				foreach (AttackEffectInfo item in activeSkillAttackInfo._0024wyA())
				{
					if (item == null)
					{
						DebugUtility._0024rdb("ActorBufActiveCondDmgBySrcActor: 4 " + _1._0024wK());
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
		if (fightCtx.MapPassiveSkillAttackInfos.TryGetValue(battleActorChar._0024AFC(), out var value) && value != null)
		{
			foreach (AttackEffectInfo item2 in value._0024wyA())
			{
				if (item2 == null)
				{
					DebugUtility._0024rdb("ActorBufActiveCondDmgBySrcActor: 5 " + _1._0024wK());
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
