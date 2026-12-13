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

	public ActorBufActiveCondActiveSkillAttackEffect(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Jg = _1.CondParam1;
		_0024kg = _1.CondParam2;
		_0024Kg = _1.CondParam3;
		_0024lg = _1.CondParam4;
		_0024Lg = _1.CondParam5;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Odb("ActorBufActiveCondActiveSkillAttackEffect: 1");
			return false;
		}
		if (_1._0024al() == null)
		{
			DebugUtility._0024Odb("ActorBufActiveCondActiveSkillAttackEffect: 2 " + _1._0024wK());
			return false;
		}
		FightCtx fightCtx = _1._0024al()._0024OBC();
		if (fightCtx == null)
		{
			DebugUtility._0024Odb("ActorBufActiveCondActiveSkillAttackEffect: 3 " + _1._0024wK());
			return false;
		}
		if (fightCtx.CurStage != BattleActionStage.AfterCastSkill && fightCtx.CurStage != BattleActionStage.PostActionExec && fightCtx.CurStage != BattleActionStage.ActionEnd)
		{
			return false;
		}
		if (_0024lg == 0)
		{
			return _0024Pj(_1);
		}
		if (_0024lg == 1)
		{
			return _0024qj(_1);
		}
		if (!_0024qj(_1))
		{
			return _0024Pj(_1);
		}
		return true;
	}

	private bool _0024Pj(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		FightCtx fightCtx = battleActorChar._0024OBC();
		bool flag = false;
		int num = 0;
		if (fightCtx.ActiveSkill == null)
		{
			DebugUtility._0024Odb("ActorBufActiveCondActiveSkillAttackEffect: 4 " + _1._0024wK());
			return false;
		}
		List<AttackInfo> list = new List<AttackInfo>();
		if (fightCtx.ActiveSkill._0024boC() == battleActorChar)
		{
			foreach (AttackInfo activeSkillAttackInfo in fightCtx.ActiveSkillAttackInfoList)
			{
				if (activeSkillAttackInfo != null && activeSkillAttackInfo.m_srcActor._0024EbC() == battleActorChar._0024EbC())
				{
					list.Add(activeSkillAttackInfo);
				}
			}
		}
		foreach (AttackInfo passiveSkillAttackInfo in fightCtx.PassiveSkillAttackInfoList)
		{
			if (passiveSkillAttackInfo != null && passiveSkillAttackInfo.m_srcActor._0024EbC() == battleActorChar._0024EbC())
			{
				list.Add(passiveSkillAttackInfo);
			}
		}
		if (_0024kg > 0)
		{
			foreach (AttackInfo item in list)
			{
				foreach (AttackEffectInfo item2 in item._0024UyA())
				{
					if (item2 == null)
					{
						DebugUtility._0024Odb("ActorBufActiveCondActiveSkillAttackEffect: 5 " + _1._0024wK());
						continue;
					}
					DamageInfo damageInfo = item2.m_damageInfo;
					if (damageInfo != null)
					{
						if (!_0024Sj(damageInfo))
						{
							DebugUtility._0024Odb("ActorBufActiveCondActiveSkillAttackEffect: 7 " + _1._0024wK());
						}
						else if ((damageInfo.m_damageFlag & _0024kg) != 0)
						{
							DebugUtility._0024Odb("ActorBufActiveCondActiveSkillAttackEffect.CheckPositive m_damageFlag:{0}, condNoDamageFlag:{1}", damageInfo.m_damageFlag, _0024kg);
							return false;
						}
					}
				}
			}
		}
		foreach (AttackInfo item3 in list)
		{
			foreach (AttackEffectInfo item4 in item3._0024UyA())
			{
				if (item4 == null)
				{
					DebugUtility._0024Odb("ActorBufActiveCondActiveSkillAttackEffect: 5 " + _1._0024wK());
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
							DebugUtility._0024Odb("ActorBufActiveCondActiveSkillAttackEffect: 7 " + _1._0024wK());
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

	private bool _0024qj(ActorBufBase _1)
	{
		FightCtx fightCtx = _1._0024al()._0024OBC();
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
		if (_0024Rj(_1, list))
		{
			return false;
		}
		return _0024sj(_1, list);
	}

	private void _0024Qj(List<AttackInfo> _1, AttackInfo _1)
	{
		if (_1 != null && !_1.Contains(_1))
		{
			_1.Add(_1);
		}
	}

	private bool _0024rj(AttackInfo _1, BattleActorBase _1)
	{
		if (_1 == null || _1.m_srcActor == null || _1 == null)
		{
			return false;
		}
		return _1.m_srcActor._0024EbC() == _1._0024EbC();
	}

	private bool _0024Rj(ActorBufBase _1, List<AttackInfo> _1)
	{
		if (_0024kg <= 0 || _1 == null || _1._0024al() == null || _1 == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = _1._0024al();
		foreach (AttackInfo item in _1)
		{
			if (item == null)
			{
				continue;
			}
			AttackEffectInfo attackEffectInfo = item._0024vyA(battleActorChar);
			if (attackEffectInfo != null)
			{
				DamageInfo damageInfo = attackEffectInfo.m_damageInfo;
				if (damageInfo != null && _0024Sj(damageInfo) && (damageInfo.m_damageFlag & _0024kg) != 0)
				{
					DebugUtility._0024Odb("ActorBufActiveCondActiveSkillAttackEffect.CheckPassive m_damageFlag:{0}, condNoDamageFlag:{1}", damageInfo.m_damageFlag, _0024kg);
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024sj(ActorBufBase _1, List<AttackInfo> _1)
	{
		if (_1 == null || _1._0024al() == null || _1 == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = _1._0024al();
		bool flag = false;
		int num = 0;
		foreach (AttackInfo item in _1)
		{
			if (item == null)
			{
				continue;
			}
			AttackEffectInfo attackEffectInfo = item._0024vyA(battleActorChar);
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

	private bool _0024Sj(DamageInfo _1)
	{
		if (_0024Lg == 0)
		{
			return true;
		}
		if (_0024Lg == 1)
		{
			if (_1.m_isFromActiveSkill)
			{
				return true;
			}
			return false;
		}
		if (_0024Lg == 2)
		{
			if (_1.m_isFromActiveSkill)
			{
				return false;
			}
			return true;
		}
		return true;
	}
}
