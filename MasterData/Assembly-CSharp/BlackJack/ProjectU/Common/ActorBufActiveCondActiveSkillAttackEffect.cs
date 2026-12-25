using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillAttackEffect : ActorBufActiveCondBase
{
	private readonly int _0024Jg;

	private readonly int _0024kg;

	private readonly int _0024Kg;

	private readonly int _0024lg;

	private readonly int _0024Lg;

	public ActorBufActiveCondActiveSkillAttackEffect(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Jg = p1.CondParam1;
		_0024kg = p1.CondParam2;
		_0024Kg = p1.CondParam3;
		_0024lg = p1.CondParam4;
		_0024Lg = p1.CondParam5;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024VDb("ActorBufActiveCondActiveSkillAttackEffect: 1");
			return false;
		}
		if (p1._0024al() == null)
		{
			DebugUtility._0024VDb("ActorBufActiveCondActiveSkillAttackEffect: 2 " + p1._0024wK());
			return false;
		}
		FightCtx fightCtx = p1._0024al()._0024ghC();
		if (fightCtx == null)
		{
			DebugUtility._0024VDb("ActorBufActiveCondActiveSkillAttackEffect: 3 " + p1._0024wK());
			return false;
		}
		if (fightCtx.CurStage != BattleActionStage.AfterCastSkill && fightCtx.CurStage != BattleActionStage.PostActionExec && fightCtx.CurStage != BattleActionStage.ActionEnd)
		{
			return false;
		}
		if (_0024lg == 0)
		{
			return _0024Pj(p1);
		}
		if (_0024lg == 1)
		{
			return _0024qj(p1);
		}
		if (!_0024qj(p1))
		{
			return _0024Pj(p1);
		}
		return true;
	}

	private bool _0024Pj(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		FightCtx fightCtx = battleActorChar._0024ghC();
		bool flag = false;
		int num = 0;
		if (fightCtx.ActiveSkill == null)
		{
			DebugUtility._0024VDb("ActorBufActiveCondActiveSkillAttackEffect: 4 " + p1._0024wK());
			return false;
		}
		List<AttackInfo> list = new List<AttackInfo>();
		if (fightCtx.ActiveSkill._0024WtC() == battleActorChar)
		{
			foreach (AttackInfo activeSkillAttackInfo in fightCtx.ActiveSkillAttackInfoList)
			{
				if (activeSkillAttackInfo != null && activeSkillAttackInfo.m_srcActor._0024wgC() == battleActorChar._0024wgC())
				{
					list.Add(activeSkillAttackInfo);
				}
			}
		}
		foreach (AttackInfo passiveSkillAttackInfo in fightCtx.PassiveSkillAttackInfoList)
		{
			if (passiveSkillAttackInfo != null && passiveSkillAttackInfo.m_srcActor._0024wgC() == battleActorChar._0024wgC())
			{
				list.Add(passiveSkillAttackInfo);
			}
		}
		if (_0024kg > 0)
		{
			foreach (AttackInfo item in list)
			{
				foreach (AttackEffectInfo item2 in item._0024qYA())
				{
					if (item2 == null)
					{
						DebugUtility._0024VDb("ActorBufActiveCondActiveSkillAttackEffect: 5 " + p1._0024wK());
						continue;
					}
					DamageInfo damageInfo = item2.m_damageInfo;
					if (damageInfo != null)
					{
						if (!_0024Sj(damageInfo))
						{
							DebugUtility._0024VDb("ActorBufActiveCondActiveSkillAttackEffect: 7 " + p1._0024wK());
						}
						else if ((damageInfo.m_damageFlag & _0024kg) != 0)
						{
							DebugUtility._0024VDb("ActorBufActiveCondActiveSkillAttackEffect.CheckPositive m_damageFlag:{0}, condNoDamageFlag:{1}", damageInfo.m_damageFlag, _0024kg);
							return false;
						}
					}
				}
			}
		}
		foreach (AttackInfo item3 in list)
		{
			foreach (AttackEffectInfo item4 in item3._0024qYA())
			{
				if (item4 == null)
				{
					DebugUtility._0024VDb("ActorBufActiveCondActiveSkillAttackEffect: 5 " + p1._0024wK());
					continue;
				}
				num += item4.m_dmgCount;
				if (!flag)
				{
					DamageInfo damageInfo2 = item4.m_damageInfo;
					if (damageInfo2 != null)
					{
						if (!_0024Sj(damageInfo2))
						{
							DebugUtility._0024VDb("ActorBufActiveCondActiveSkillAttackEffect: 7 " + p1._0024wK());
							continue;
						}
						if ((damageInfo2.m_damageFlag & _0024Jg) == _0024Jg)
						{
							flag = true;
						}
					}
				}
				if (!flag || num < _0024Kg)
				{
					continue;
				}
				return true;
			}
		}
		return false;
	}

	private bool _0024qj(ActorBufBase p1)
	{
		FightCtx fightCtx = p1._0024al()._0024ghC();
		List<AttackInfo> list = new List<AttackInfo>();
		AttackInfo activeSkillAttackInfo = fightCtx.ActiveSkillAttackInfo;
		_0024Qj(list, activeSkillAttackInfo);
		BattleActorChar actionInitiator = fightCtx.ActionInitiator;
		if (actionInitiator != null && !_0024rj(activeSkillAttackInfo, actionInitiator))
		{
			foreach (AttackInfo activeSkillAttackInfo2 in fightCtx.ActiveSkillAttackInfoList)
			{
				if (_0024rj(activeSkillAttackInfo2, actionInitiator))
				{
					_0024Qj(list, activeSkillAttackInfo2);
				}
			}
		}
		foreach (KeyValuePair<int, AttackInfo> mapPassiveSkillAttackInfo in fightCtx.MapPassiveSkillAttackInfos)
		{
			_0024Qj(list, mapPassiveSkillAttackInfo.Value);
		}
		if (_0024Rj(p1, list))
		{
			return false;
		}
		return _0024sj(p1, list);
	}

	private void _0024Qj(List<AttackInfo> p1, AttackInfo p2)
	{
		if (p2 != null && !p1.Contains(p2))
		{
			p1.Add(p2);
		}
	}

	private bool _0024rj(AttackInfo p1, BattleActorBase p2)
	{
		if (p1 == null || p1.m_srcActor == null || p2 == null)
		{
			return false;
		}
		return p1.m_srcActor._0024wgC() == p2._0024wgC();
	}

	private bool _0024Rj(ActorBufBase p1, List<AttackInfo> p2)
	{
		if (_0024kg <= 0 || p1 == null || p1._0024al() == null || p2 == null)
		{
			return false;
		}
		BattleActorChar p3 = p1._0024al();
		foreach (AttackInfo item in p2)
		{
			if (item == null)
			{
				continue;
			}
			AttackEffectInfo attackEffectInfo = item._0024QYA(p3);
			if (attackEffectInfo != null)
			{
				DamageInfo damageInfo = attackEffectInfo.m_damageInfo;
				if (damageInfo != null && _0024Sj(damageInfo) && (damageInfo.m_damageFlag & _0024kg) != 0)
				{
					DebugUtility._0024VDb("ActorBufActiveCondActiveSkillAttackEffect.CheckPassive m_damageFlag:{0}, condNoDamageFlag:{1}", damageInfo.m_damageFlag, _0024kg);
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024sj(ActorBufBase p1, List<AttackInfo> p2)
	{
		if (p1 == null || p1._0024al() == null || p2 == null)
		{
			return false;
		}
		BattleActorChar p3 = p1._0024al();
		bool flag = false;
		int num = 0;
		foreach (AttackInfo item in p2)
		{
			if (item == null)
			{
				continue;
			}
			AttackEffectInfo attackEffectInfo = item._0024QYA(p3);
			if (attackEffectInfo != null)
			{
				DamageInfo damageInfo = attackEffectInfo.m_damageInfo;
				num += attackEffectInfo.m_dmgCount;
				if (!flag && damageInfo != null && _0024Sj(damageInfo) && (damageInfo.m_damageFlag & _0024Jg) == _0024Jg)
				{
					flag = true;
				}
				if (flag && num >= _0024Kg)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024Sj(DamageInfo p1)
	{
		if (_0024Lg == 0)
		{
			return true;
		}
		if (_0024Lg == 1)
		{
			if (p1.m_isFromActiveSkill)
			{
				return true;
			}
			return false;
		}
		if (_0024Lg == 2)
		{
			if (p1.m_isFromActiveSkill)
			{
				return false;
			}
			return true;
		}
		return true;
	}
}
