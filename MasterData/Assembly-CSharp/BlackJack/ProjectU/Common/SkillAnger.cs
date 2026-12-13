using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class SkillAnger
{
	private readonly Dictionary<int, int> _0024Nn = new Dictionary<int, int>();

	private List<int> _0024on;

	private BattleActorChar _0024On;

	private bool _0024pn;

	public SkillAnger(BattleActorChar _1)
	{
		_0024On = _1;
	}

	public void _0024zy(ISkill _1, LogicEvent _1)
	{
		if (!_1._0024BSC() || (_1._0024xsC() && !_1._0024CSC(out var _)))
		{
			return;
		}
		List<ConfigDataSkillAngerRaiseCondInfo> angerRaiseCondInfos = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1._0024cSC()).AngerRaiseCondInfos;
		switch (_1.m_eventId)
		{
		case LogicEventIDDefine.LogicEventIDDefine_PostActionExec:
		{
			foreach (ConfigDataSkillAngerRaiseCondInfo item in angerRaiseCondInfos)
			{
				if (item.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Wait || (item.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_NoDirectDamage && _0024On._0024kgC().ActiveSkillAttackInfo == null) || (item.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_AtSPLandform && _0024eY(item.Param1, 1)))
				{
					_0024Zy(_1._0024cSC(), item.AngerPoint);
					break;
				}
			}
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_PostCastSkill:
			if ((_1 as LogicEventPostCastSkill).SkillId == _1._0024XsC())
			{
				_0024AY(_1._0024cSC());
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_KillTarget:
		{
			foreach (ConfigDataSkillAngerRaiseCondInfo item2 in angerRaiseCondInfos)
			{
				if (item2.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_KillTarget)
				{
					_0024Zy(_1._0024cSC(), item2.AngerPoint);
					break;
				}
			}
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_Attack:
		{
			LogicEventAttack logicEventAttack = _1 as LogicEventAttack;
			AttackStage attackStage = logicEventAttack.AttackStage;
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item3 in angerRaiseCondInfos)
				{
					if ((item3.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_DoubleHit && attackStage == AttackStage.NormalAttackStage_Double) || (item3.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_AttackFast && attackStage == AttackStage.NormalAttackStage_AttackFast) || (item3.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_FightBack && attackStage == AttackStage.NormalAttackStage_Fightback) || (item3.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_ChasingStrike && (attackStage == AttackStage.NormalAttackStage_ChasingStrike || attackStage == AttackStage.NormalAttackStage_ChasingStrikeFast)))
					{
						_0024Zy(_1._0024cSC(), item3.AngerPoint);
						break;
					}
					if (item3.CondType != SkillAngerRaiseCondType.SkillAngerRaiseCondType_CombatWithTargetHasSpecialBuff || (attackStage != AttackStage.NormalAttackStage_First && attackStage != AttackStage.NormalAttackStage_Fightback))
					{
						continue;
					}
					ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(item3.Param1);
					if (configDataBufCategorySetInfo == null)
					{
						break;
					}
					{
						foreach (BufCategory category in configDataBufCategorySetInfo.Categories)
						{
							if (logicEventAttack.TargetActor._0024AhC(category))
							{
								_0024Zy(_1._0024cSC(), item3.AngerPoint);
								break;
							}
						}
						break;
					}
				}
				break;
			}
		}
		case LogicEventIDDefine.LogicEventIDDefine_ActorDead:
		{
			BattleActorChar actor = (_1 as LogicEventActorDead).Actor;
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item4 in angerRaiseCondInfos)
				{
					if (item4.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_ActorDead)
					{
						if (item4.Param1 == 0 || (item4.Param1 == 1 && BattleTeamTypeRelationship._0024hyA(actor, _0024On)) || (item4.Param1 == 2 && !BattleTeamTypeRelationship._0024hyA(actor, _0024On)))
						{
							_0024Zy(_1._0024cSC(), item4.AngerPoint);
						}
						break;
					}
				}
				break;
			}
		}
		case LogicEventIDDefine.LogicEventIDDefine_Damage:
		{
			DamageInfo damageInfo2 = (_1 as LogicEventDamage).DamageInfo;
			if ((!damageInfo2.m_isFromActiveSkill && !damageInfo2.m_isFromGuardAttack) || damageInfo2.m_srcActor != _0024On || (damageInfo2.m_damageFlag & 0x20) == 0)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item5 in angerRaiseCondInfos)
				{
					if (item5.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Damage)
					{
						_0024Zy(_1._0024cSC(), item5.AngerPoint);
						if ((damageInfo2.m_damageFlag & 1) == 0)
						{
							break;
						}
						{
							foreach (ConfigDataSkillAngerRaiseCondInfo item6 in angerRaiseCondInfos)
							{
								if (item6.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Critical)
								{
									_0024Zy(_1._0024cSC(), item6.AngerPoint);
									break;
								}
							}
							break;
						}
					}
					if (item5.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Critical && (damageInfo2.m_damageFlag & 1) != 0)
					{
						int num = item5.AngerPoint;
						if (num <= 0)
						{
							num = 1;
						}
						_0024Zy(_1._0024cSC(), num);
						break;
					}
				}
				break;
			}
		}
		case LogicEventIDDefine.LogicEventIDDefine_OnHit:
		{
			DamageInfo damageInfo3 = (_1 as LogicEventOnHit).DamageInfo;
			if ((!damageInfo3.m_isFromActiveSkill && !damageInfo3.m_isFromGuardAttack) || damageInfo3.m_destActor != _0024On)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item7 in angerRaiseCondInfos)
				{
					if (item7.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Injured)
					{
						_0024Zy(_1._0024cSC(), item7.AngerPoint);
						break;
					}
				}
				break;
			}
		}
		case LogicEventIDDefine.LogicEventIDDefine_Dodge:
		{
			DamageInfo damageInfo = (_1 as LogicEventDodge).DamageInfo;
			if ((!damageInfo.m_isFromActiveSkill && !damageInfo.m_isFromGuardAttack) || damageInfo.m_destActor != _0024On)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item8 in angerRaiseCondInfos)
				{
					if (item8.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Dodge)
					{
						_0024Zy(_1._0024cSC(), item8.AngerPoint);
						break;
					}
				}
				break;
			}
		}
		case LogicEventIDDefine.LogicEventIDDefine_CastHeal:
			if (!(_1 as LogicEventCastHeal).m_isFromActiveSkill)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item9 in angerRaiseCondInfos)
				{
					if (item9.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Treat)
					{
						_0024Zy(_1._0024cSC(), item9.AngerPoint);
						break;
					}
				}
				break;
			}
		case LogicEventIDDefine.LogicEventIDDefine_CooperateAttack:
			if ((_1 as LogicEventCooperateAttack).Actor != _0024On)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item10 in angerRaiseCondInfos)
				{
					if (item10.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_CooperateAttack)
					{
						_0024Zy(_1._0024cSC(), item10.AngerPoint);
						break;
					}
				}
				break;
			}
		case LogicEventIDDefine.LogicEventIDDefine_CooperateDefend:
			if ((_1 as LogicEventCooperateDefend).Actor != _0024On)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item11 in angerRaiseCondInfos)
				{
					if (item11.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_CooperateDefend)
					{
						_0024Zy(_1._0024cSC(), item11.AngerPoint);
						break;
					}
				}
				break;
			}
		case LogicEventIDDefine.LogicEventIDDefine_BufIsTrigger:
			if (_1 is LogicEventBufIsTrigger logicEventBufIsTrigger && logicEventBufIsTrigger.Buf._0024al() == _0024On && logicEventBufIsTrigger.Buf.SrcType == BufSrcType.PassiveSkill)
			{
				ActorPassiveSkill actorPassiveSkill = logicEventBufIsTrigger.Buf._0024cl();
				if (actorPassiveSkill != null && actorPassiveSkill._0024BSC())
				{
					_0024AY(actorPassiveSkill._0024cSC());
				}
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_NearDeath:
		case LogicEventIDDefine.LogicEventIDDefine_DeadProtected:
		case LogicEventIDDefine.LogicEventIDDefine_CampStart:
		case LogicEventIDDefine.LogicEventIDDefine_PreActionExec:
		case LogicEventIDDefine.LogicEventIDDefine_BufAttach:
		case LogicEventIDDefine.LogicEventIDDefine_BufDetach:
		case LogicEventIDDefine.LogicEventIDDefine_Heal:
		case LogicEventIDDefine.LogicEventIDDefine_HomologySyncBrotherSkillCd:
		case LogicEventIDDefine.LogicEventIDDefine_ActionExec:
		case LogicEventIDDefine.LogicEventIDDefine_PreActionIncludeExtraMoveExec:
			break;
		}
	}

	public void _0024Zy(int _1, int _1 = 1, bool _1 = false, bool _1 = false, bool _1 = false)
	{
		if ((_1 || !_0024On._0024bGC(FightLogicFlag.FightLogicFlag_BanAngerGain)) && (_1 || _0024CY(_1)))
		{
			if (_0024Nn.ContainsKey(_1))
			{
				_0024Nn.set_Item(_1, _0024Nn.get_Item(_1) + _1);
			}
			else
			{
				_0024Nn.set_Item(_1, _1);
			}
			ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1);
			if (_0024bY(_1) >= configDataSkillAngerSlotInfo.AngerMax && !_1)
			{
				_0024Nn.set_Item(_1, configDataSkillAngerSlotInfo.AngerMax);
			}
			_0024pn = true;
		}
	}

	public void _0024aY(int _1, int _1, bool _1 = false)
	{
		if (_1 >= 0)
		{
			if (_0024Nn.ContainsKey(_1))
			{
				_0024Nn.set_Item(_1, (_0024Nn.get_Item(_1) - _1 > 0) ? (_0024Nn.get_Item(_1) - _1) : 0);
			}
			else
			{
				_0024Nn.set_Item(_1, 0);
			}
			_0024pn = true;
		}
	}

	private void _0024AY(int _1)
	{
		ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1);
		int num = _0024bY(_1) - configDataSkillAngerSlotInfo.AngerMax;
		_0024Nn.set_Item(_1, MathUtility.Clamp(num, 0, configDataSkillAngerSlotInfo.AngerMax));
		_0024DY(_1);
		_0024pn = true;
	}

	public int _0024bY(int _1)
	{
		int value = 0;
		_0024Nn.TryGetValue(_1, out value);
		return value;
	}

	public void _0024BY(int _1, int _1)
	{
		ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1);
		_0024Nn.set_Item(_1, MathUtility.Clamp(_1, 0, configDataSkillAngerSlotInfo.AngerMax));
		_0024pn = true;
	}

	public void _0024cY()
	{
		if (_0024on != null)
		{
			_0024on.Clear();
		}
	}

	private bool _0024CY(int _1)
	{
		if (_0024on == null)
		{
			return true;
		}
		return !_0024on.Contains(_1);
	}

	private void _0024dY(int _1)
	{
		if (_0024on != null && _0024on.Contains(_1))
		{
			_0024on.Remove(_1);
		}
	}

	private void _0024DY(int _1)
	{
		if (_0024on == null)
		{
			_0024on = new List<int>();
		}
		if (!_0024on.Contains(_1))
		{
			_0024on.Add(_1);
		}
	}

	private bool _0024eY(int _1, int _1)
	{
		IBattleActorCompGridCtx battleActorCompGridCtx = ((IBattleActorCompOwner)_0024On)._0024ssC();
		if (battleActorCompGridCtx == null)
		{
			return false;
		}
		BattleGrid battleGrid = battleActorCompGridCtx._0024SFC();
		if (battleGrid == null)
		{
			return false;
		}
		BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024OH();
		if (battleActorGroundBuf == null)
		{
			return false;
		}
		if (battleActorGroundBuf.Config.ID != _1)
		{
			return false;
		}
		switch (_1)
		{
		case 0:
			return true;
		case 1:
			if (BattleTeamTypeRelationship._0024hyA(_0024On, battleActorGroundBuf))
			{
				return true;
			}
			break;
		}
		return false;
	}

	public void _0024EY(TurnBackTimeSkillInfoOld _1)
	{
		_1.m_angerSlotId2AngerOld = new Dictionary<int, int>(_0024Nn);
	}

	public void _0024fY(int _1)
	{
		_0024Nn.Remove(_1);
		_0024on.Remove(_1);
		_0024pn = true;
	}

	public void _0024FY(ActorSkillBase _1, ActorSkillBase _1)
	{
		_0024dY(_1._0024cSC());
		int num = _0024bY(_1._0024cSC());
		_0024Zy(_1._0024cSC(), num, false, true);
		_0024DY(_1._0024cSC());
		_0024fY(_1._0024cSC());
	}

	public bool _0024gY()
	{
		return _0024pn;
	}

	public void _0024GY()
	{
		_0024pn = false;
	}
}
