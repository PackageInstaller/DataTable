using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class SkillAnger
{
	private readonly Dictionary<int, int> _0024Sn = new Dictionary<int, int>();

	private List<int> _0024tn;

	private BattleActorChar _0024Tn;

	private bool _0024un;

	public SkillAnger(BattleActorChar p1)
	{
		_0024Tn = p1;
	}

	public void _0024CY(ISkill p1, LogicEvent p2)
	{
		if (!p1._0024aTC() || (p1._0024VtC() && !p1._0024bTC(out var _)))
		{
			return;
		}
		List<ConfigDataSkillAngerRaiseCondInfo> angerRaiseCondInfos = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(p1._0024ATC()).AngerRaiseCondInfos;
		switch (p2.m_eventId)
		{
		case LogicEventIDDefine.LogicEventIDDefine_PostActionExec:
		{
			foreach (ConfigDataSkillAngerRaiseCondInfo item in angerRaiseCondInfos)
			{
				if (item.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Wait || (item.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_NoDirectDamage && _0024Tn._0024ghC().ActiveSkillAttackInfo == null) || (item.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_AtSPLandform && _0024iY(item.Param1, 1)))
				{
					_0024DY(p1._0024ATC(), item.AngerPoint);
					break;
				}
			}
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_PostCastSkill:
			if ((p2 as LogicEventPostCastSkill).SkillId == p1._0024wtC())
			{
				_0024EY(p1._0024ATC());
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_KillTarget:
		{
			foreach (ConfigDataSkillAngerRaiseCondInfo item2 in angerRaiseCondInfos)
			{
				if (item2.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_KillTarget)
				{
					_0024DY(p1._0024ATC(), item2.AngerPoint);
					break;
				}
			}
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_Attack:
		{
			LogicEventAttack logicEventAttack = p2 as LogicEventAttack;
			AttackStage attackStage = logicEventAttack.AttackStage;
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item3 in angerRaiseCondInfos)
				{
					if ((item3.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_DoubleHit && attackStage == AttackStage.NormalAttackStage_Double) || (item3.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_AttackFast && attackStage == AttackStage.NormalAttackStage_AttackFast) || (item3.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_FightBack && attackStage == AttackStage.NormalAttackStage_Fightback) || (item3.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_ChasingStrike && (attackStage == AttackStage.NormalAttackStage_ChasingStrike || attackStage == AttackStage.NormalAttackStage_ChasingStrikeFast)))
					{
						_0024DY(p1._0024ATC(), item3.AngerPoint);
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
							if (logicEventAttack.TargetActor._0024WHC(category))
							{
								_0024DY(p1._0024ATC(), item3.AngerPoint);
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
			BattleActorChar actor = (p2 as LogicEventActorDead).Actor;
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item4 in angerRaiseCondInfos)
				{
					if (item4.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_ActorDead)
					{
						if (item4.Param1 == 0 || (item4.Param1 == 1 && BattleTeamTypeRelationship._0024bYA(actor, _0024Tn)) || (item4.Param1 == 2 && !BattleTeamTypeRelationship._0024bYA(actor, _0024Tn)))
						{
							_0024DY(p1._0024ATC(), item4.AngerPoint);
						}
						break;
					}
				}
				break;
			}
		}
		case LogicEventIDDefine.LogicEventIDDefine_Damage:
		{
			DamageInfo damageInfo2 = (p2 as LogicEventDamage).DamageInfo;
			if ((!damageInfo2.m_isFromActiveSkill && !damageInfo2.m_isFromGuardAttack) || damageInfo2.m_srcActor != _0024Tn || (damageInfo2.m_damageFlag & 0x20) == 0 || _0024dY(damageInfo2, angerRaiseCondInfos))
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item5 in angerRaiseCondInfos)
				{
					if (item5.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Damage)
					{
						_0024DY(p1._0024ATC(), item5.AngerPoint);
						if ((damageInfo2.m_damageFlag & 1) == 0)
						{
							break;
						}
						{
							foreach (ConfigDataSkillAngerRaiseCondInfo item6 in angerRaiseCondInfos)
							{
								if (item6.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Critical)
								{
									_0024DY(p1._0024ATC(), item6.AngerPoint);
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
						_0024DY(p1._0024ATC(), num);
						break;
					}
				}
				break;
			}
		}
		case LogicEventIDDefine.LogicEventIDDefine_OnHit:
		{
			DamageInfo damageInfo3 = (p2 as LogicEventOnHit).DamageInfo;
			if ((!damageInfo3.m_isFromActiveSkill && !damageInfo3.m_isFromGuardAttack) || damageInfo3.m_destActor != _0024Tn)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item7 in angerRaiseCondInfos)
				{
					if (item7.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Injured)
					{
						_0024DY(p1._0024ATC(), item7.AngerPoint);
						break;
					}
				}
				break;
			}
		}
		case LogicEventIDDefine.LogicEventIDDefine_Dodge:
		{
			DamageInfo damageInfo = (p2 as LogicEventDodge).DamageInfo;
			if ((!damageInfo.m_isFromActiveSkill && !damageInfo.m_isFromGuardAttack) || damageInfo.m_destActor != _0024Tn)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item8 in angerRaiseCondInfos)
				{
					if (item8.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Dodge)
					{
						_0024DY(p1._0024ATC(), item8.AngerPoint);
						break;
					}
				}
				break;
			}
		}
		case LogicEventIDDefine.LogicEventIDDefine_CastHeal:
			if (!(p2 as LogicEventCastHeal).m_isFromActiveSkill)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item9 in angerRaiseCondInfos)
				{
					if (item9.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Treat)
					{
						_0024DY(p1._0024ATC(), item9.AngerPoint);
						break;
					}
				}
				break;
			}
		case LogicEventIDDefine.LogicEventIDDefine_CooperateAttack:
			if ((p2 as LogicEventCooperateAttack).Actor != _0024Tn)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item10 in angerRaiseCondInfos)
				{
					if (item10.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_CooperateAttack)
					{
						_0024DY(p1._0024ATC(), item10.AngerPoint);
						break;
					}
				}
				break;
			}
		case LogicEventIDDefine.LogicEventIDDefine_CooperateDefend:
			if ((p2 as LogicEventCooperateDefend).Actor != _0024Tn)
			{
				break;
			}
			{
				foreach (ConfigDataSkillAngerRaiseCondInfo item11 in angerRaiseCondInfos)
				{
					if (item11.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_CooperateDefend)
					{
						_0024DY(p1._0024ATC(), item11.AngerPoint);
						break;
					}
				}
				break;
			}
		case LogicEventIDDefine.LogicEventIDDefine_BufIsTrigger:
			if (p2 is LogicEventBufIsTrigger logicEventBufIsTrigger && logicEventBufIsTrigger.Buf._0024al() == _0024Tn && logicEventBufIsTrigger.Buf.SrcType == BufSrcType.PassiveSkill)
			{
				ActorPassiveSkill actorPassiveSkill = logicEventBufIsTrigger.Buf._0024cl();
				if (actorPassiveSkill != null && actorPassiveSkill._0024aTC())
				{
					_0024EY(actorPassiveSkill._0024ATC());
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

	private bool _0024dY(DamageInfo p1, List<ConfigDataSkillAngerRaiseCondInfo> p2)
	{
		int num = 0;
		foreach (ConfigDataSkillAngerRaiseCondInfo item in p2)
		{
			if (item.CondType == SkillAngerRaiseCondType.SkillAngerRaiseCondType_Damage && item.Param1 > 0)
			{
				num |= item.Param1;
			}
		}
		if (num == 0)
		{
			return false;
		}
		ActorSkillBase currentContextSkill = _0024Tn._0024ghC().CurrentContextSkill;
		DamageSourceInfo sourceInfo = p1.m_sourceInfo;
		BattleActorBase battleActorBase = p1.m_directSrcActor ?? p1.m_srcActor;
		if (currentContextSkill == null || currentContextSkill._0024WtC() != battleActorBase || sourceInfo == null || (sourceInfo.m_srcType & DamageSourceType.Skill) == 0 || sourceInfo.m_srcParam1 != currentContextSkill._0024wtC())
		{
			return false;
		}
		return currentContextSkill._0024dDA(num);
	}

	public void _0024DY(int p1, int p2 = 1, bool p3 = false, bool p4 = false, bool p5 = false)
	{
		if ((p4 || !_0024Tn._0024xhC(FightLogicFlag.FightLogicFlag_BanAngerGain)) && (p5 || _0024GY(p1)))
		{
			if (_0024Sn.ContainsKey(p1))
			{
				_0024Sn.set_Item(p1, _0024Sn.get_Item(p1) + p2);
			}
			else
			{
				_0024Sn.set_Item(p1, p2);
			}
			ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(p1);
			if (_0024fY(p1) >= configDataSkillAngerSlotInfo.AngerMax && !p3)
			{
				_0024Sn.set_Item(p1, configDataSkillAngerSlotInfo.AngerMax);
			}
			_0024un = true;
		}
	}

	public void _0024eY(int p1, int p2, bool p3 = false)
	{
		if (p2 >= 0)
		{
			if (_0024Sn.ContainsKey(p1))
			{
				_0024Sn.set_Item(p1, (_0024Sn.get_Item(p1) - p2 > 0) ? (_0024Sn.get_Item(p1) - p2) : 0);
			}
			else
			{
				_0024Sn.set_Item(p1, 0);
			}
			_0024un = true;
		}
	}

	private void _0024EY(int p1)
	{
		ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(p1);
		int p2 = _0024fY(p1) - configDataSkillAngerSlotInfo.AngerMax;
		_0024Sn.set_Item(p1, MathUtility.Clamp(p2, 0, configDataSkillAngerSlotInfo.AngerMax));
		_0024HY(p1);
		_0024un = true;
	}

	public int _0024fY(int p1)
	{
		int value = 0;
		_0024Sn.TryGetValue(p1, out value);
		return value;
	}

	public void _0024FY(int p1, int p2)
	{
		ConfigDataSkillAngerSlotInfo configDataSkillAngerSlotInfo = ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(p1);
		_0024Sn.set_Item(p1, MathUtility.Clamp(p2, 0, configDataSkillAngerSlotInfo.AngerMax));
		_0024un = true;
	}

	public void _0024gY()
	{
		if (_0024tn != null)
		{
			_0024tn.Clear();
		}
	}

	private bool _0024GY(int p1)
	{
		if (_0024tn == null)
		{
			return true;
		}
		return !_0024tn.Contains(p1);
	}

	private void _0024hY(int p1)
	{
		if (_0024tn != null && _0024tn.Contains(p1))
		{
			_0024tn.Remove(p1);
		}
	}

	private void _0024HY(int p1)
	{
		if (_0024tn == null)
		{
			_0024tn = new List<int>();
		}
		if (!_0024tn.Contains(p1))
		{
			_0024tn.Add(p1);
		}
	}

	private bool _0024iY(int p1, int p2)
	{
		IBattleActorCompGridCtx battleActorCompGridCtx = ((IBattleActorCompOwner)_0024Tn)._0024QtC();
		if (battleActorCompGridCtx == null)
		{
			return false;
		}
		BattleGrid battleGrid = battleActorCompGridCtx._0024oGC();
		if (battleGrid == null)
		{
			return false;
		}
		BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024OH();
		if (battleActorGroundBuf == null)
		{
			return false;
		}
		if (battleActorGroundBuf.Config.ID != p1)
		{
			return false;
		}
		switch (p2)
		{
		case 0:
			return true;
		case 1:
			if (BattleTeamTypeRelationship._0024bYA(_0024Tn, battleActorGroundBuf))
			{
				return true;
			}
			break;
		}
		return false;
	}

	public void _0024IY(TurnBackTimeSkillInfoOld p1)
	{
		p1.m_angerSlotId2AngerOld = new Dictionary<int, int>(_0024Sn);
	}

	public void _0024jY(int p1)
	{
		_0024Sn.Remove(p1);
		if (_0024tn != null)
		{
			_0024tn.Remove(p1);
		}
		_0024un = true;
	}

	public void _0024JY(ActorSkillBase p1, ActorSkillBase p2)
	{
		_0024hY(p2._0024ATC());
		int p3 = _0024fY(p1._0024ATC());
		_0024DY(p2._0024ATC(), p3, p3: false, p4: true);
		_0024HY(p2._0024ATC());
		_0024jY(p1._0024ATC());
	}

	public bool _0024kY()
	{
		return _0024un;
	}

	public void _0024KY()
	{
		_0024un = false;
	}
}
