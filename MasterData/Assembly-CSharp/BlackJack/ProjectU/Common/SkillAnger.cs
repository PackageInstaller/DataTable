using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class SkillAnger
{
	private readonly Dictionary<int, int> _0024sn = new Dictionary<int, int>();

	private List<int> _0024Sn;

	private BattleActorChar _0024tn;

	private bool _0024Tn;

	public SkillAnger(BattleActorChar _1)
	{
		_0024tn = _1;
	}

	public void _0024AY(ISkill _1, LogicEvent _1)
	{
		if (!_1._0024EoC() || (_1._0024aoC() && !_1._0024FoC(out var _)))
		{
			return;
		}
		List<ConfigDataSkillAngerRaiseCondInfo> angerRaiseCondInfos = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1._0024foC()).AngerRaiseCondInfos;
		switch (_1.m_eventId)
		{
		case LogicEventIDDefine.LogicEventIDDefine_PostActionExec:
		{
			foreach (ConfigDataSkillAngerRaiseCondInfo item in angerRaiseCondInfos)
			{
				if (item.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Wait || (item.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_NoDirectDamage && _0024tn._0024OBC().ActiveSkillAttackInfo == null) || (item.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_AtSPLandform && _0024FY(item.Param1, 1)))
				{
					_0024bY(_1._0024foC(), item.AngerPoint);
					break;
				}
			}
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_PostCastSkill:
			if ((_1 as LogicEventPostCastSkill).SkillId == _1._0024AoC())
			{
				_0024cY(_1._0024foC());
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_KillTarget:
		{
			foreach (ConfigDataSkillAngerRaiseCondInfo item2 in angerRaiseCondInfos)
			{
				if (item2.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_KillTarget)
				{
					_0024bY(_1._0024foC(), item2.AngerPoint);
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
						_0024bY(_1._0024foC(), item3.AngerPoint);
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
							if (logicEventAttack.TargetActor._0024fCC(category))
							{
								_0024bY(_1._0024foC(), item3.AngerPoint);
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
						if (item4.Param1 == 0 || (item4.Param1 == 1 && BattleTeamTypeRelationship._0024FyA(actor, _0024tn)) || (item4.Param1 == 2 && !BattleTeamTypeRelationship._0024FyA(actor, _0024tn)))
						{
							_0024bY(_1._0024foC(), item4.AngerPoint);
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
			if ((!damageInfo2.m_isFromActiveSkill && !damageInfo2.m_isFromGuardAttack) || damageInfo2.m_srcActor != _0024tn || (damageInfo2.m_damageFlag & 0x20) == 0)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item5 in angerRaiseCondInfos)
				{
					if (item5.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Damage)
					{
						_0024bY(_1._0024foC(), item5.AngerPoint);
						if ((damageInfo2.m_damageFlag & 1) == 0)
						{
							break;
						}
						{
							foreach (ConfigDataSkillAngerRaiseCondInfo item6 in angerRaiseCondInfos)
							{
								if (item6.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Critical)
								{
									_0024bY(_1._0024foC(), item6.AngerPoint);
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
						_0024bY(_1._0024foC(), num);
						break;
					}
				}
				break;
			}
		}
		case LogicEventIDDefine.LogicEventIDDefine_OnHit:
		{
			DamageInfo damageInfo3 = (_1 as LogicEventOnHit).DamageInfo;
			if ((!damageInfo3.m_isFromActiveSkill && !damageInfo3.m_isFromGuardAttack) || damageInfo3.m_destActor != _0024tn)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item7 in angerRaiseCondInfos)
				{
					if (item7.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Injured)
					{
						_0024bY(_1._0024foC(), item7.AngerPoint);
						break;
					}
				}
				break;
			}
		}
		case LogicEventIDDefine.LogicEventIDDefine_Dodge:
		{
			DamageInfo damageInfo = (_1 as LogicEventDodge).DamageInfo;
			if ((!damageInfo.m_isFromActiveSkill && !damageInfo.m_isFromGuardAttack) || damageInfo.m_destActor != _0024tn)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item8 in angerRaiseCondInfos)
				{
					if (item8.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Dodge)
					{
						_0024bY(_1._0024foC(), item8.AngerPoint);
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
						_0024bY(_1._0024foC(), item9.AngerPoint);
						break;
					}
				}
				break;
			}
		case LogicEventIDDefine.LogicEventIDDefine_CooperateAttack:
			if ((_1 as LogicEventCooperateAttack).Actor != _0024tn)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item10 in angerRaiseCondInfos)
				{
					if (item10.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_CooperateAttack)
					{
						_0024bY(_1._0024foC(), item10.AngerPoint);
						break;
					}
				}
				break;
			}
		case LogicEventIDDefine.LogicEventIDDefine_CooperateDefend:
			if ((_1 as LogicEventCooperateDefend).Actor != _0024tn)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item11 in angerRaiseCondInfos)
				{
					if (item11.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_CooperateDefend)
					{
						_0024bY(_1._0024foC(), item11.AngerPoint);
						break;
					}
				}
				break;
			}
		case LogicEventIDDefine.LogicEventIDDefine_BufIsTrigger:
			if (_1 is LogicEventBufIsTrigger logicEventBufIsTrigger && logicEventBufIsTrigger.Buf._0024al() == _0024tn && logicEventBufIsTrigger.Buf.SrcType == BufSrcType.PassiveSkill)
			{
				ActorPassiveSkill actorPassiveSkill = logicEventBufIsTrigger.Buf._0024cl();
				if (actorPassiveSkill != null && actorPassiveSkill._0024EoC())
				{
					_0024cY(actorPassiveSkill._0024foC());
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

	public void _0024bY(int _1, int _1 = 1, bool _1 = false, bool _1 = false, bool _1 = false)
	{
		if ((_1 || !_0024tn._0024FcC(FightLogicFlag.FightLogicFlag_BanAngerGain)) && (_1 || _0024eY(_1)))
		{
			if (_0024sn.ContainsKey(_1))
			{
				_0024sn.set_Item(_1, _0024sn.get_Item(_1) + _1);
			}
			else
			{
				_0024sn.set_Item(_1, _1);
			}
			ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1);
			if (_0024CY(_1) >= configDataSkillAngerSlotInfo.AngerMax && !_1)
			{
				_0024sn.set_Item(_1, configDataSkillAngerSlotInfo.AngerMax);
			}
			_0024Tn = true;
		}
	}

	public void _0024BY(int _1, int _1, bool _1 = false)
	{
		if (_1 >= 0)
		{
			if (_0024sn.ContainsKey(_1))
			{
				_0024sn.set_Item(_1, (_0024sn.get_Item(_1) - _1 > 0) ? (_0024sn.get_Item(_1) - _1) : 0);
			}
			else
			{
				_0024sn.set_Item(_1, 0);
			}
			_0024Tn = true;
		}
	}

	private void _0024cY(int _1)
	{
		ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1);
		int num = _0024CY(_1) - configDataSkillAngerSlotInfo.AngerMax;
		_0024sn.set_Item(_1, MathUtility.Clamp(num, 0, configDataSkillAngerSlotInfo.AngerMax));
		_0024fY(_1);
		_0024Tn = true;
	}

	public int _0024CY(int _1)
	{
		int value = 0;
		_0024sn.TryGetValue(_1, out value);
		return value;
	}

	public void _0024dY(int _1, int _1)
	{
		ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1);
		_0024sn.set_Item(_1, MathUtility.Clamp(_1, 0, configDataSkillAngerSlotInfo.AngerMax));
		_0024Tn = true;
	}

	public void _0024DY()
	{
		if (_0024Sn != null)
		{
			_0024Sn.Clear();
		}
	}

	private bool _0024eY(int _1)
	{
		if (_0024Sn == null)
		{
			return true;
		}
		return !_0024Sn.Contains(_1);
	}

	private void _0024EY(int _1)
	{
		if (_0024Sn != null && _0024Sn.Contains(_1))
		{
			_0024Sn.Remove(_1);
		}
	}

	private void _0024fY(int _1)
	{
		if (_0024Sn == null)
		{
			_0024Sn = new List<int>();
		}
		if (!_0024Sn.Contains(_1))
		{
			_0024Sn.Add(_1);
		}
	}

	private bool _0024FY(int _1, int _1)
	{
		IBattleActorCompGridCtx battleActorCompGridCtx = ((IBattleActorCompOwner)_0024tn)._0024vNC();
		if (battleActorCompGridCtx == null)
		{
			return false;
		}
		BattleGrid battleGrid = battleActorCompGridCtx._0024WbC();
		if (battleGrid == null)
		{
			return false;
		}
		BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024oH();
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
			if (BattleTeamTypeRelationship._0024FyA(_0024tn, battleActorGroundBuf))
			{
				return true;
			}
			break;
		}
		return false;
	}

	public void _0024gY(TurnBackTimeSkillInfoOld _1)
	{
		_1.m_angerSlotId2AngerOld = new Dictionary<int, int>(_0024sn);
	}

	public void _0024GY(int _1)
	{
		_0024sn.Remove(_1);
		_0024Sn.Remove(_1);
		_0024Tn = true;
	}

	public void _0024hY(ActorSkillBase _1, ActorSkillBase _1)
	{
		_0024EY(_1._0024foC());
		int num = _0024CY(_1._0024foC());
		_0024bY(_1._0024foC(), num, false, true);
		_0024fY(_1._0024foC());
		_0024GY(_1._0024foC());
	}

	public bool _0024HY()
	{
		return _0024Tn;
	}

	public void _0024iY()
	{
		_0024Tn = false;
	}
}
