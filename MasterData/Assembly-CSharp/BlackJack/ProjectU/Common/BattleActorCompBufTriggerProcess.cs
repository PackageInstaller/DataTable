using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompBufTriggerProcess(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompBufTriggerProcess, IBattleActorComp, ICommonActorComp, ILogicEventListener
{
	private Func<ActorBufBase, bool> _0024wn = (ActorBufBase actorBufBase) => actorBufBase is IActorBufRemoveCD actorBufRemoveCD && actorBufRemoveCD._0024lkC() >= 0;

	private Func<ActorBufBase, bool> _0024Wn = (ActorBufBase actorBufBase) => actorBufBase is IActorBufRemoveCD actorBufRemoveCD && actorBufRemoveCD._0024lkC() < 0;

	private LogicEventCategory _0024xn = LogicEventCategory.LogicEventCategory_SkillAndBattle;

	private IBattleActorBufContainer _0024Xn;

	private IBattleActorCompRider _0024yn;

	private readonly ListPool<IActorBufTriggerable> _0024Yn = new ListPool<IActorBufTriggerable>();

	private static readonly List<BufFuncType> _0024zn = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_ChangeBufLifetimeWhenAttachBuf,
		BufFuncType.BufFuncType_RankUpBuf2OtherBufWhenAttachBuf,
		BufFuncType.BufFuncType_AttachBufOnBufAttach,
		BufFuncType.BufFuncType_FixBufOnBufAttach
	};

	private static readonly List<BufFuncType> _0024Zn = new List<BufFuncType> { BufFuncType.BufFuncType_AttachBufOnBufDisperse };

	private static readonly List<BufFuncType> _0024aN = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_DivideMapAura,
		BufFuncType.BufFuncType_DivideMapAuraFixedDir
	};

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024Xn = m_owner._0024TsC();
		_0024yn = ((IBattleActorCharCompOwner)m_owner)._0024PJC();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024QsC()._0024rFC(this);
		return true;
	}

	public LogicEventCategory _0024wOC()
	{
		return _0024xn;
	}

	public void _0024WOC(LogicEvent _1)
	{
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleTurnStart)
		{
			_0024Lz();
			_0024Xn._0024NgC();
			m_env._0024ked();
			return;
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleTurnEnd)
		{
			_0024mz();
			_0024Xn._0024NgC();
			foreach (ActorBufBase item in _0024Xn._0024PgC())
			{
				item._0024Ql();
			}
			m_env._0024ked();
			return;
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_CampStart)
		{
			_0024Mz();
			_0024Xn._0024NgC();
			m_env._0024ked();
			return;
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PreActionIncludeExtraMoveExec)
		{
			_0024yn._0024QrC();
			_0024Oz();
			return;
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PreActionExec)
		{
			_0024pz();
			return;
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_ActionExec)
		{
			_0024Pz();
			return;
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PostActionExec)
		{
			_0024yn._0024PrC();
			_0024qz();
			_0024Xn._0024CGC(BufDetachPeriod.BufDetachPeriod_AfterActionExec);
			{
				foreach (ActorBufBase item2 in _0024Xn._0024PgC())
				{
					item2._0024Rl();
				}
				return;
			}
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd)
		{
			_0024Nz();
			_0024Xn._0024CGC(BufDetachPeriod.BufDetachPeriod_ActionEnd);
			m_env._0024Cab();
			m_env._0024ked();
		}
		else
		{
			if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufIsTrigger)
			{
				if (!(_1 is LogicEventBufIsTrigger { Buf: { } buf }) || (buf.SrcType != BufSrcType.PassiveSkill && buf.SrcType != BufSrcType.TalentPassiveSkill) || buf.Config.TrigerCD <= 0)
				{
					return;
				}
				{
					foreach (ActorBufBase item3 in _0024Xn._0024PgC())
					{
						if (item3.Config.TrigerCD > 0 && buf._0024WK() != item3._0024WK() && buf._0024cl() == item3._0024cl())
						{
							item3._0024Ll();
						}
					}
					return;
				}
			}
			if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufAttach)
			{
				if (_1 is LogicEventBufAttach { Buf: var buf2 })
				{
					_0024Rz(buf2);
				}
			}
			else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufDetach)
			{
				if (_1 is LogicEventBufDetach { Buf: var buf3 })
				{
					_0024tz(buf3);
				}
			}
			else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_OnEnterBattle)
			{
				_0024nz();
				_0024Xn._0024NgC();
				m_env._0024ked();
			}
			else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_ActorLeaveBattle)
			{
				LogicEventActorLeaveBattle logicEventActorLeaveBattle = _1 as LogicEventActorLeaveBattle;
				_0024uz(logicEventActorLeaveBattle.Actor);
				m_env._0024ked();
			}
			else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleStart)
			{
				_0024Uz();
				m_env._0024ked();
			}
			else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PostActionExecBeforeExtraSkill)
			{
				_0024Qz();
			}
		}
	}

	public void _0024FrC(BattleStageType _1, bool _1, int _1, BattleActorBase _1)
	{
		if (_1 || !(_1 is BattleActorFacilitie battleActorFacilitie) || !battleActorFacilitie.Config.DisableOtherSkillStageBufs)
		{
			switch (_1)
			{
			case BattleStageType.BattleStageType_BeforeCastSkill:
				_0024Jz(_1, _1);
				break;
			case BattleStageType.BattleStageType_AfterCastSkill:
				_0024kz(_1, _1);
				break;
			case BattleStageType.BattleStageType_AfterSkill:
				_0024lz(_1, _1);
				break;
			}
		}
	}

	public bool _0024grC(List<ActorBufBase> _1, BufFuncType _1, Func<ActorBufBase, bool> _1 = null)
	{
		if (_1.Count == 0)
		{
			return false;
		}
		bool flag = false;
		ListUsePool<IActorBufTriggerable> listUsePool = _0024Yn._0024Jf(1);
		foreach (ActorBufBase item2 in _1)
		{
			if (item2._0024VK() == _1 && item2 is IActorBufTriggerable item && (_1 == null || _1(item2)))
			{
				listUsePool.Add(item);
			}
		}
		foreach (IActorBufTriggerable item3 in listUsePool)
		{
			flag |= item3._0024tkC();
		}
		listUsePool._0024if();
		return flag;
	}

	private void _0024Jz(bool _1, int _1)
	{
		int num = 3;
		List<ActorBufBase> list = _0024Xn._0024vgC(num);
		if (_1)
		{
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_ExtraActive2Other);
			_0024grC(list, BufFuncType.BufFuncType_SummonFacilityBySelfBeforeCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_CostSelfHpBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DuplicateBufBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBufFromOpponentsBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DivertBufBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_SpreadBufBySelfBeforeCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_ReplaceBufBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfBeforeCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Damage4SelfBeforeCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufBySelfBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_HealBySelfBeforeCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfBeforeCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Damage2OpponentsBeforeCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfByShieldBeforeCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_TriggerBuffBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvertBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkillV2))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_RetreatOnTwoStage);
		}
		else
		{
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_ExtraActive2Other);
			_0024grC(list, BufFuncType.BufFuncType_SummonFacilityBySelfBeforeCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DuplicateBufBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBufFromOpponentsBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DivertBufBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_SpreadBufBySelfBeforeCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_ReplaceBufBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfBeforeCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Damage4SelfBeforeCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufBySelfBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_Damage2OpponentsBeforeCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfByShieldBeforeCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_TriggerBuffBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvertBeforeCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkillV2))
			{
				list = _0024Xn._0024vgC(num, list);
			}
		}
	}

	public void _0024GrC()
	{
		int num = 4101;
		List<ActorBufBase> list = _0024Xn._0024vgC(num);
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkillAndBeforePosChange))
		{
			list = _0024Xn._0024vgC(num, list);
		}
	}

	private void _0024kz(bool _1, int _1)
	{
		int num = 4101;
		List<ActorBufBase> list = _0024Xn._0024vgC(num);
		if (!_1)
		{
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_TriggerBuffAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Bloodsuck);
			_0024grC(list, BufFuncType.BufFuncType_Rebound);
			_0024grC(list, BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DuplicateBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DivertBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_SpreadBufByOpponentAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_SpreadBufBySelfAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_ReplaceBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage);
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Damage4SelfAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_HealBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonByTargetAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			_0024grC(list, BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_PassiveMoveByTargetAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_PassiveMoveBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_RandomShiftSingleAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_TeleportToRandomTargetAfterOtherCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_TeleportOpponentsNearSelfAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_AddOtherSkillCDAfterCastSkill);
			return;
		}
		switch (_1)
		{
		case 1:
			if (_0024grC(list, BufFuncType.BufFuncType_CostSelfHpAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_Bloodsuck);
			_0024grC(list, BufFuncType.BufFuncType_BloodsuckBySelf);
			break;
		case 2:
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_TriggerBuffAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DuplicateBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DivertBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_SpreadBufByOpponentAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_SpreadBufBySelfAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_ReplaceBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024Kz(list);
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Damage4SelfAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_HealBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufByTargetAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufByTargetAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_HealByTargetAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageByTargetAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfToTargetSummonsAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByKillTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonByTargetAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			_0024grC(list, BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_CreateSPLandformAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_PassiveMoveAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_PassiveMoveFacilitieAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_RandomShiftSingleAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_PassiveMoveByTargetAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_PassiveMoveBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_PassiveMoveByMoveDistanceAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_ConPassiveMoveAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_TeleportToRandomTargetAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_TeleportOpponentsNearSelfAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_AddAnger4CurActiveSkillAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_AddOtherSkillCDAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_AttachBufBySuccessiveSkillAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_ExtraMove);
			_0024grC(list, BufFuncType.BufFuncType_ExtraAction);
			_0024grC(list, BufFuncType.BufFuncType_ExtraSkill);
			_0024grC(list, BufFuncType.BufFuncType_RetreatOnTwoStage);
			_0024grC(list, BufFuncType.BufFuncType_DepriveSummonBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_RecordDirectionAfterCastSkill);
			break;
		}
	}

	private void _0024Kz(List<ActorBufBase> _1)
	{
		int num = (int)(0u | (_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType, _0024wn) ? 1u : 0u) | (_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2, _0024wn) ? 1u : 0u) | (_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId, _0024wn) ? 1u : 0u) | (_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4CurActiveSkill, _0024wn) ? 1u : 0u) | (_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4CurActiveAOESkill, _0024wn) ? 1u : 0u) | (_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill, _0024wn) ? 1u : 0u)) | (_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage, _0024wn) ? 1 : 0);
		ActionProcessWait actionProcessWait = null;
		if (num != 0)
		{
			actionProcessWait = ProcessFactory._0024QZA<ActionProcessWait>(ProcessType.ProcessType_Wait);
			actionProcessWait.m_owner = m_owner as BattleActorBase;
			m_env._0024YDC(actionProcessWait);
		}
		bool flag = false;
		flag |= _0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType, _0024Wn);
		flag |= _0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2, _0024Wn);
		flag |= _0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId, _0024Wn);
		flag |= _0024grC(_1, BufFuncType.BufFuncType_RemoveCD4CurActiveSkill, _0024Wn);
		flag |= _0024grC(_1, BufFuncType.BufFuncType_RemoveCD4CurActiveAOESkill, _0024Wn);
		flag |= _0024grC(_1, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill, _0024Wn);
		flag |= _0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage, _0024Wn);
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			actionProcessWait.m_duration = 1f;
		}
	}

	public void _0024hrC()
	{
		List<ActorBufBase> list = _0024Xn._0024PgC();
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillStage2))
		{
			list = _0024Xn._0024PgC();
		}
		_0024grC(list, BufFuncType.BufFuncType_ExtraMoveVersion2);
	}

	private void _0024lz(bool _1, int _1)
	{
		int num = 4096;
		List<ActorBufBase> list = _0024Xn._0024vgC(num);
		if (!_1)
		{
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_TriggerBuffAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Bloodsuck);
			_0024grC(list, BufFuncType.BufFuncType_Rebound);
			_0024grC(list, BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DuplicateBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DivertBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_ReplaceBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage);
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Damage4SelfAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_HealBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonByTargetAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			_0024grC(list, BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2);
			return;
		}
		switch (_1)
		{
		case 1:
			_0024grC(list, BufFuncType.BufFuncType_Bloodsuck);
			_0024grC(list, BufFuncType.BufFuncType_BloodsuckBySelf);
			break;
		case 2:
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_TriggerBuffAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DuplicateBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DivertBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_ReplaceBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4CurActiveSkill);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4CurActiveAOESkill);
			_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage);
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Damage4SelfAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_HealBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufByTargetAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufByTargetAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorAfterCastSkill))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_HealByTargetAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_DamageByTargetAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByKillTarget))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonByTargetAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			_0024grC(list, BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill);
			if (_0024grC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2))
			{
				list = _0024Xn._0024vgC(num, list);
			}
			_0024grC(list, BufFuncType.BufFuncType_AddAnger4CurActiveSkillAfterCastSkill);
			_0024grC(list, BufFuncType.BufFuncType_ExtraMove);
			_0024grC(list, BufFuncType.BufFuncType_ExtraAction);
			break;
		}
	}

	private void _0024Lz()
	{
		_0024oz(BattleStageType.BattleStageType_BattleTurnStart);
		foreach (ActorBufDamageByFixedLocationAfterOtherCastSkill item in _0024Xn._0024RgC<ActorBufDamageByFixedLocationAfterOtherCastSkill>(BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill))
		{
			item._0024TM();
		}
	}

	private void _0024mz()
	{
		_0024oz(BattleStageType.BattleStageType_BattleTurnEnd);
	}

	private void _0024Mz()
	{
		_0024oz(BattleStageType.BattleStageType_CampStart);
	}

	private void _0024nz()
	{
		_0024oz(BattleStageType.BattleStageType_OnEnterBattle);
	}

	private void _0024Nz()
	{
		List<ActorBufBase> list = _0024Xn._0024vgC(1024);
		if (_0024grC(list, BufFuncType.BufFuncType_DivertBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(1024);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_DisperseBuf4SelfOnStage))
		{
			list = _0024Xn._0024vgC(1024);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_DisperseSrcActorBufOnStage))
		{
			list = _0024Xn._0024vgC(1024);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024Xn._0024vgC(1024);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024Xn._0024vgC(1024);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024Xn._0024vgC(1024);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage))
		{
			list = _0024Xn._0024vgC(1024);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024Xn._0024vgC(1024);
		}
		_0024grC(list, BufFuncType.BufFuncType_BanlanceHpOnStage);
		_0024grC(list, BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealByTargetOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealBySpecialActorOnStage);
		_0024grC(list, BufFuncType.BufFuncType_Heal4SelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_Damage4SelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_KillMeOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(1024);
		}
		_0024grC(list, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(1024);
		}
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024grC(list, BufFuncType.BufFuncType_SpreadBufBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
		_0024grC(list, BufFuncType.BufFuncType_DamageBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_DamageBySPLandOnStage);
		_0024grC(list, BufFuncType.BufFuncType_DamageBySelfByMoveDistance);
		List<ActorBufBase> list2 = _0024Xn._0024vgC(1);
		_0024grC(list2, BufFuncType.BufFuncType_RemainMovepointTransfer2MovepointMax);
		_0024grC(list, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
		list = _0024Xn._0024vgC(1024);
		_0024grC(list, BufFuncType.BufFuncType_SummonOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonFacilityOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			list = _0024Xn._0024vgC(1024);
		}
		_0024grC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		_0024grC(list, BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage);
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage);
	}

	private void _0024oz(BattleStageType _1)
	{
		List<ActorBufBase> list = _0024Xn._0024vgC(1 << (int)_1);
		_0024grC(list, BufFuncType.BufFuncType_FixedAttackDirOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_DivertBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(1 << (int)_1);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_DisperseBuf4SelfOnStage))
		{
			list = _0024Xn._0024vgC(1 << (int)_1);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_DisperseSrcActorBufOnStage))
		{
			list = _0024Xn._0024vgC(1 << (int)_1);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024Xn._0024vgC(1 << (int)_1);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024Xn._0024vgC(1 << (int)_1);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024Xn._0024vgC(1 << (int)_1);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage))
		{
			list = _0024Xn._0024vgC(1 << (int)_1);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024Xn._0024vgC(1 << (int)_1);
		}
		_0024grC(list, BufFuncType.BufFuncType_BanlanceHpOnStage);
		_0024grC(list, BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealByTargetOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealBySpecialActorOnStage);
		_0024grC(list, BufFuncType.BufFuncType_Heal4SelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_Damage4SelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_KillMeOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(1 << (int)_1);
		}
		_0024grC(list, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(1 << (int)_1);
		}
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024grC(list, BufFuncType.BufFuncType_SpreadBufBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
		_0024grC(list, BufFuncType.BufFuncType_DamageBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_DamageBySPLandOnStage);
		_0024grC(list, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
		list = _0024Xn._0024vgC(1 << (int)_1);
		_0024grC(list, BufFuncType.BufFuncType_SummonOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonFacilityOnStage);
		_0024grC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByPetsOnStage);
		_0024grC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			list = _0024Xn._0024vgC(1 << (int)_1);
		}
		list = _0024Xn._0024vgC(1 << (int)_1);
		_0024grC(list, BufFuncType.BufFuncType_ExtraSkillListActionEnd);
		_0024grC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		_0024grC(list, BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage);
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage);
	}

	private void _0024Oz()
	{
		List<ActorBufBase> list = _0024Xn._0024vgC(16384);
		_0024grC(list, BufFuncType.BufFuncType_CreateSPLandformByMove);
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024Xn._0024vgC(16384);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024Xn._0024vgC(16384);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024Xn._0024vgC(16384);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024Xn._0024vgC(16384);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(16384);
		}
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
	}

	private void _0024pz()
	{
		List<ActorBufBase> list = _0024Xn._0024vgC(256);
		_0024grC(list, BufFuncType.BufFuncType_CreateSPLandformByMove);
		if (_0024grC(list, BufFuncType.BufFuncType_DivertBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(256);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_DisperseBuf4SelfOnStage))
		{
			list = _0024Xn._0024vgC(256);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_DisperseSrcActorBufOnStage))
		{
			list = _0024Xn._0024vgC(256);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024Xn._0024vgC(256);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024Xn._0024vgC(256);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024Xn._0024vgC(256);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024Xn._0024vgC(256);
		}
		_0024grC(list, BufFuncType.BufFuncType_BanlanceHpOnStage);
		_0024grC(list, BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealByTargetOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealBySpecialActorOnStage);
		_0024grC(list, BufFuncType.BufFuncType_Heal4SelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_Damage4SelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_KillMeOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(256);
		}
		_0024grC(list, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(256);
		}
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024grC(list, BufFuncType.BufFuncType_SpreadBufBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_DamageBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_DamageBySPLandOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
		_0024grC(list, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
		list = _0024Xn._0024vgC(256);
		_0024grC(list, BufFuncType.BufFuncType_SummonOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonFacilityOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			list = _0024Xn._0024vgC(256);
		}
		_0024grC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		_0024grC(list, BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage);
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage);
	}

	private void _0024Pz()
	{
		List<ActorBufBase> list = _0024Xn._0024vgC(8192);
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024Xn._0024vgC(8192, list);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024Xn._0024vgC(8192, list);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024Xn._0024vgC(8192, list);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024Xn._0024vgC(8192, list);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			list = _0024Xn._0024vgC(8192, list);
		}
		_0024grC(list, BufFuncType.BufFuncType_ExtraMove);
		if (_0024grC(list, BufFuncType.BufFuncType_ExtraSkill))
		{
			list = _0024Xn._0024vgC(8192, list);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_ExtraSkillListActionEnd))
		{
			list = _0024Xn._0024vgC(8192, list);
		}
		_0024grC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
	}

	private void _0024qz()
	{
		List<ActorBufBase> list = _0024Xn._0024vgC(512);
		if (_0024grC(list, BufFuncType.BufFuncType_DivertBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(512, list);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_DisperseBuf4SelfOnStage))
		{
			list = _0024Xn._0024vgC(512, list);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_DisperseSrcActorBufOnStage))
		{
			list = _0024Xn._0024vgC(512, list);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024Xn._0024vgC(512, list);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024Xn._0024vgC(512, list);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024Xn._0024vgC(512, list);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage))
		{
			list = _0024Xn._0024vgC(512, list);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024Xn._0024vgC(512, list);
		}
		_0024grC(list, BufFuncType.BufFuncType_BanlanceHpOnStage);
		_0024grC(list, BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealByTargetOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealBySpecialActorOnStage);
		_0024grC(list, BufFuncType.BufFuncType_Heal4SelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_Damage4SelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_KillMeOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_DisperseBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(512, list);
		}
		_0024grC(list, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			list = _0024Xn._0024vgC(512, list);
		}
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024grC(list, BufFuncType.BufFuncType_SpreadBufBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
		_0024grC(list, BufFuncType.BufFuncType_DamageBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_DamageBySPLandOnStage);
		_0024grC(list, BufFuncType.BufFuncType_DamageBySelfByMoveDistance);
		_0024grC(list, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
		list = _0024Xn._0024vgC(512, list);
		_0024grC(list, BufFuncType.BufFuncType_SummonOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonFacilityOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_PassiveMoveBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_RandomShiftSingleBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_TeleportToRandomTargetOnStage);
		_0024grC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
		_0024grC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
		if (_0024grC(list, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			list = _0024Xn._0024vgC(512, list);
		}
		list = _0024Xn._0024vgC(512, list);
		_0024grC(list, BufFuncType.BufFuncType_Bloodsuck);
		_0024rz(list);
		_0024grC(list, BufFuncType.BufFuncType_ExtraAction);
		list = _0024Xn._0024vgC(512);
		_0024grC(list, BufFuncType.BufFuncType_ExtraSkillListActionEnd);
		_0024grC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024grC(list, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		_0024grC(list, BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage);
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage);
	}

	private void _0024Qz()
	{
		List<ActorBufBase> list = _0024Xn._0024vgC(524288);
		_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage);
	}

	private void _0024rz(List<ActorBufBase> _1)
	{
		_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType, _0024wn);
		_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2, _0024wn);
		_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId, _0024wn);
		_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill, _0024wn);
		_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage, _0024wn);
		m_env._0024Cab();
		_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType, _0024Wn);
		_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2, _0024Wn);
		_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId, _0024Wn);
		_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill, _0024Wn);
		_0024grC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage, _0024Wn);
	}

	private void _0024Rz(ActorBufBase _1)
	{
		_0024sz(_1);
		_0024Sz(_1);
	}

	private void _0024sz(ActorBufBase _1)
	{
		if (m_owner._0024TsC()._0024HqC().HasValue && _1._0024vl(true))
		{
			m_owner._0024TsC()._0024IqC();
		}
	}

	private void _0024Sz(ActorBufBase _1)
	{
		foreach (ActorBufBase item in _0024Xn._0024TgC(_0024zn))
		{
			if (item is IActorBufTriggerableWhenAttachBuf actorBufTriggerableWhenAttachBuf)
			{
				actorBufTriggerableWhenAttachBuf._0024TkC(_1);
			}
		}
	}

	private void _0024tz(ActorBufBase _1)
	{
		_0024Tz(_1);
	}

	private void _0024Tz(ActorBufBase _1)
	{
		foreach (ActorBufBase item in _0024Xn._0024TgC(_0024Zn))
		{
			if (item is IActorBufTriggerableWhenDetachBuf actorBufTriggerableWhenDetachBuf)
			{
				actorBufTriggerableWhenDetachBuf._0024UkC(_1);
			}
		}
	}

	private void _0024uz(BattleActorBase _1)
	{
		foreach (ActorBufBase item in _0024Xn._0024TgC(_0024aN))
		{
			if (item is ActorBufDivideMapAura actorBufDivideMapAura)
			{
				actorBufDivideMapAura._0024vo(_1);
			}
		}
		if (m_owner._0024rsC()._0024AFC() == _1._0024AFC())
		{
			_0024HrC(_1: false);
			m_env._0024Lfd();
		}
	}

	private void _0024Uz()
	{
		foreach (ActorBufDivideMapAuraFixedDir item in _0024Xn._0024RgC<ActorBufDivideMapAuraFixedDir>(BufFuncType.BufFuncType_DivideMapAuraFixedDir))
		{
			item._0024Xo();
		}
	}

	public bool _0024HrC(bool _1)
	{
		int num = ((!_1) ? 262144 : 393217);
		List<ActorBufBase> list = _0024Xn._0024vgC(num);
		bool flag = false;
		if (list.Count > 0)
		{
			flag |= _0024grC(list, BufFuncType.BufFuncType_DisperseBufBySelfOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
			flag |= _0024grC(list, BufFuncType.BufFuncType_HealBySelfOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_DamageBySelfOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_DamageBySPLandOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_SummonOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_SummonFacilityOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
			if (_1)
			{
				flag |= _0024grC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage);
				flag |= _0024grC(list, BufFuncType.BufFuncType_AttachBuf2OpponentsOnDeath);
				flag |= _0024grC(list, BufFuncType.BufFuncType_AttachBuf2MyKillerOnDeath);
			}
			flag |= _0024grC(list, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			if (_1)
			{
				flag |= _0024grC(list, BufFuncType.BufFuncType_SpreadBufBySelfOnDeath);
			}
			flag |= _0024grC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
			flag |= _0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		}
		if (!_1)
		{
			_0024Xn._0024PGC();
		}
		return flag;
	}

	public void _0024irC()
	{
		int num = 15;
		List<ActorBufBase> list = _0024Xn._0024vgC(1 << num);
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024Xn._0024vgC(1 << num);
		}
		if (_0024grC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024Xn._0024vgC(1 << num);
		}
		_0024grC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage);
	}
}
