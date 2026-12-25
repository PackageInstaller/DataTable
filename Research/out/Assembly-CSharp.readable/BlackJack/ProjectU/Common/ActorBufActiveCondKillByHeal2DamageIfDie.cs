using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondKillByHeal2DamageIfDie : ActorBufActiveCondBase
{
	public ActorBufActiveCondKillByHeal2DamageIfDie(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondKillByHeal2DamageIfDie: 1");
			return false;
		}
		if (p1._0024al() == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondKillByHeal2DamageIfDie: 2 " + p1._0024wK());
			return false;
		}
		if (p1._0024al()._0024iGC())
		{
			FightCtx fightCtx = p1._0024al()._0024ghC();
			if (fightCtx == null)
			{
				DebugUtility._0024WDb("ActorBufActiveCondKillByHeal2DamageIfDie: 3 " + p1._0024wK());
				return false;
			}
			if (fightCtx.CurStage != BattleActionStage.AfterCastSkill && fightCtx.CurStage != BattleActionStage.PostActionExec && fightCtx.CurStage != BattleActionStage.ActionEnd)
			{
				return false;
			}
			if (!_0024AJ(p1))
			{
				return _0024aJ(p1);
			}
			return true;
		}
		return true;
	}

	private bool _0024aJ(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		FightCtx fightCtx = battleActorChar._0024ghC();
		bool flag = false;
		bool flag2 = false;
		AttackInfo activeSkillAttackInfo = fightCtx.ActiveSkillAttackInfo;
		if (fightCtx.ActiveSkill == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondKillByHeal2DamageIfDie: 4 " + p1._0024wK());
			return false;
		}
		if (fightCtx.ActiveSkill._0024WtC() == battleActorChar && activeSkillAttackInfo != null)
		{
			foreach (AttackEffectInfo item in activeSkillAttackInfo._0024qYA())
			{
				if (item == null)
				{
					DebugUtility._0024WDb("ActorBufActiveCondKillByHeal2DamageIfDie: 5 " + p1._0024wK());
					continue;
				}
				DamageInfo damageInfo = item.m_damageInfo;
				if (damageInfo != null && (damageInfo.m_damageFlag & 0x10) == 16 && damageInfo.m_destActor == battleActorChar)
				{
					flag = true;
				}
				if (item.m_healInfo == null)
				{
					continue;
				}
				foreach (DamageInfo item2 in item.m_healInfo.m_reverseHealInfo)
				{
					if (item2.m_destActor == battleActorChar)
					{
						flag2 = true;
					}
				}
			}
			if (flag & flag2)
			{
				return true;
			}
		}
		flag = false;
		flag2 = false;
		if (fightCtx.MapPassiveSkillAttackInfos.TryGetValue(battleActorChar._0024wgC(), out var value) && value != null)
		{
			foreach (AttackEffectInfo item3 in value._0024qYA())
			{
				if (item3 == null)
				{
					DebugUtility._0024WDb("ActorBufActiveCondKillByHeal2DamageIfDie: 6 " + p1._0024wK());
					continue;
				}
				DamageInfo damageInfo2 = item3.m_damageInfo;
				if (damageInfo2 != null && (damageInfo2.m_damageFlag & 0x10) == 16 && damageInfo2.m_destActor == battleActorChar)
				{
					flag = true;
				}
				if (item3.m_healInfo == null)
				{
					continue;
				}
				foreach (DamageInfo item4 in item3.m_healInfo.m_reverseHealInfo)
				{
					if (item4.m_destActor == battleActorChar)
					{
						flag2 = true;
					}
				}
			}
			if (flag & flag2)
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024AJ(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		FightCtx fightCtx = battleActorChar._0024ghC();
		bool flag = false;
		bool flag2 = false;
		AttackInfo activeSkillAttackInfo = fightCtx.ActiveSkillAttackInfo;
		if (activeSkillAttackInfo != null)
		{
			foreach (AttackEffectInfo item in activeSkillAttackInfo._0024qYA())
			{
				if (item == null)
				{
					continue;
				}
				DamageInfo damageInfo = item.m_damageInfo;
				if (damageInfo != null && (damageInfo.m_damageFlag & 0x10) == 16 && damageInfo.m_destActor == battleActorChar)
				{
					flag = true;
				}
				if (item.m_healInfo == null)
				{
					continue;
				}
				foreach (DamageInfo item2 in item.m_healInfo.m_reverseHealInfo)
				{
					if (item2.m_destActor == battleActorChar)
					{
						flag2 = true;
					}
				}
			}
			if (flag & flag2)
			{
				return true;
			}
		}
		flag = false;
		flag2 = false;
		foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
		{
			foreach (AttackEffectInfo item3 in mapPassiveSkillAttackInfo.Value._0024qYA())
			{
				if (item3 == null)
				{
					continue;
				}
				DamageInfo damageInfo2 = item3.m_damageInfo;
				if (damageInfo2 != null && (damageInfo2.m_damageFlag & 0x10) == 16 && damageInfo2.m_destActor == battleActorChar)
				{
					flag = true;
				}
				if (item3.m_healInfo == null)
				{
					continue;
				}
				foreach (DamageInfo item4 in item3.m_healInfo.m_reverseHealInfo)
				{
					if (item4.m_destActor == battleActorChar)
					{
						flag2 = true;
					}
				}
			}
			if (flag & flag2)
			{
				return true;
			}
		}
		return false;
	}
}
