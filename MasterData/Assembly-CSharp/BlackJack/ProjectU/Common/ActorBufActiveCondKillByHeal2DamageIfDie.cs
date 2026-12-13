using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondKillByHeal2DamageIfDie : ActorBufActiveCondBase
{
	public ActorBufActiveCondKillByHeal2DamageIfDie(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondKillByHeal2DamageIfDie: 1");
			return false;
		}
		if (_1._0024al() == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondKillByHeal2DamageIfDie: 2 " + _1._0024wK());
			return false;
		}
		if (_1._0024al()._0024MFC())
		{
			FightCtx fightCtx = _1._0024al()._0024kgC();
			if (fightCtx == null)
			{
				DebugUtility._0024rdb("ActorBufActiveCondKillByHeal2DamageIfDie: 3 " + _1._0024wK());
				return false;
			}
			if (fightCtx.CurStage != BattleActionStage.AfterCastSkill && fightCtx.CurStage != BattleActionStage.PostActionExec && fightCtx.CurStage != BattleActionStage.ActionEnd)
			{
				return false;
			}
			if (!_0024AJ(_1))
			{
				return _0024aJ(_1);
			}
			return true;
		}
		return true;
	}

	private bool _0024aJ(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		FightCtx fightCtx = battleActorChar._0024kgC();
		bool flag = false;
		bool flag2 = false;
		AttackInfo activeSkillAttackInfo = fightCtx.ActiveSkillAttackInfo;
		if (fightCtx.ActiveSkill == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondKillByHeal2DamageIfDie: 4 " + _1._0024wK());
			return false;
		}
		if (fightCtx.ActiveSkill._0024ysC() == battleActorChar && activeSkillAttackInfo != null)
		{
			foreach (AttackEffectInfo item in activeSkillAttackInfo._0024wyA())
			{
				if (item == null)
				{
					DebugUtility._0024rdb("ActorBufActiveCondKillByHeal2DamageIfDie: 5 " + _1._0024wK());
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
		if (fightCtx.MapPassiveSkillAttackInfos.TryGetValue(battleActorChar._0024AFC(), out var value) && value != null)
		{
			foreach (AttackEffectInfo item3 in value._0024wyA())
			{
				if (item3 == null)
				{
					DebugUtility._0024rdb("ActorBufActiveCondKillByHeal2DamageIfDie: 6 " + _1._0024wK());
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

	private bool _0024AJ(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		FightCtx fightCtx = battleActorChar._0024kgC();
		bool flag = false;
		bool flag2 = false;
		AttackInfo activeSkillAttackInfo = fightCtx.ActiveSkillAttackInfo;
		if (activeSkillAttackInfo != null)
		{
			foreach (AttackEffectInfo item in activeSkillAttackInfo._0024wyA())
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
			foreach (AttackEffectInfo item3 in mapPassiveSkillAttackInfo.Value._0024wyA())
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
