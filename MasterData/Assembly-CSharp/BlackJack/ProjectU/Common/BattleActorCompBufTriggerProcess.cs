using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompBufTriggerProcess(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompBufTriggerProcess, IBattleActorComp, ICommonActorComp, ILogicEventListener
{
	private Func<ActorBufBase, bool> _0024AN = (ActorBufBase actorBufBase) => actorBufBase is IActorBufRemoveCD actorBufRemoveCD && actorBufRemoveCD._0024OFC() >= 0;

	private Func<ActorBufBase, bool> _0024bN = (ActorBufBase actorBufBase) => actorBufBase is IActorBufRemoveCD actorBufRemoveCD && actorBufRemoveCD._0024OFC() < 0;

	private LogicEventCategory _0024BN = LogicEventCategory.LogicEventCategory_SkillAndBattle;

	private IBattleActorBufContainer _0024cN;

	private IBattleActorCompRider _0024CN;

	private readonly ListPool<IActorBufTriggerable> _0024dN = new ListPool<IActorBufTriggerable>();

	private static readonly List<BufFuncType> _0024DN = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_ChangeBufLifetimeWhenAttachBuf,
		BufFuncType.BufFuncType_RankUpBuf2OtherBufWhenAttachBuf,
		BufFuncType.BufFuncType_AttachBufOnBufAttach,
		BufFuncType.BufFuncType_FixBufOnBufAttach
	};

	private static readonly List<BufFuncType> _0024eN = new List<BufFuncType> { BufFuncType.BufFuncType_AttachBufOnBufDisperse };

	private static readonly List<BufFuncType> _0024EN = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_DivideMapAura,
		BufFuncType.BufFuncType_DivideMapAuraFixedDir
	};

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024cN = m_owner._0024WNC();
		_0024CN = ((IBattleActorCharCompOwner)m_owner)._0024tfC();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_owner._0024TNC()._0024vbC(this);
		return true;
	}

	public LogicEventCategory _0024ZkC()
	{
		return _0024BN;
	}

	public void _0024aKC(LogicEvent _1)
	{
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleTurnStart)
		{
			_0024nz();
			_0024cN._0024sBC();
			m_env._0024iZC();
			return;
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleTurnEnd)
		{
			_0024Nz();
			_0024cN._0024sBC();
			foreach (ActorBufBase item in _0024cN._0024uBC())
			{
				item._0024Ql();
			}
			m_env._0024iZC();
			return;
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_CampStart)
		{
			_0024oz();
			_0024cN._0024sBC();
			m_env._0024iZC();
			return;
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PreActionIncludeExtraMoveExec)
		{
			_0024CN._0024uMC();
			_0024qz();
			return;
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PreActionExec)
		{
			_0024Qz();
			return;
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_ActionExec)
		{
			_0024rz();
			return;
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PostActionExec)
		{
			_0024CN._0024tMC();
			_0024Rz();
			_0024cN._0024hcC(BufDetachPeriod.BufDetachPeriod_AfterActionExec);
			{
				foreach (ActorBufBase item2 in _0024cN._0024uBC())
				{
					item2._0024Rl();
				}
				return;
			}
		}
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd)
		{
			_0024pz();
			_0024cN._0024hcC(BufDetachPeriod.BufDetachPeriod_ActionEnd);
			m_env._0024bab();
			m_env._0024iZC();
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
					foreach (ActorBufBase item3 in _0024cN._0024uBC())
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
					_0024tz(buf2);
				}
			}
			else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufDetach)
			{
				if (_1 is LogicEventBufDetach { Buf: var buf3 })
				{
					_0024Uz(buf3);
				}
			}
			else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_OnEnterBattle)
			{
				_0024Oz();
				_0024cN._0024sBC();
				m_env._0024iZC();
			}
			else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_ActorLeaveBattle)
			{
				LogicEventActorLeaveBattle logicEventActorLeaveBattle = _1 as LogicEventActorLeaveBattle;
				_0024Vz(logicEventActorLeaveBattle.Actor);
				m_env._0024iZC();
			}
			else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleStart)
			{
				_0024wz();
				m_env._0024iZC();
			}
			else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PostActionExecBeforeExtraSkill)
			{
				_0024sz();
			}
		}
	}

	public void _0024jMC(BattleStageType _1, bool _1, int _1, BattleActorBase _1)
	{
		if (_1 || !(_1 is BattleActorFacilitie battleActorFacilitie) || !battleActorFacilitie.Config.DisableOtherSkillStageBufs)
		{
			switch (_1)
			{
			case BattleStageType.BattleStageType_BeforeCastSkill:
				_0024lz(_1, _1);
				break;
			case BattleStageType.BattleStageType_AfterCastSkill:
				_0024Lz(_1, _1);
				break;
			case BattleStageType.BattleStageType_AfterSkill:
				_0024Mz(_1, _1);
				break;
			}
		}
	}

	public bool _0024JMC(List<ActorBufBase> _1, BufFuncType _1, Func<ActorBufBase, bool> _1 = null)
	{
		if (_1.Count == 0)
		{
			return false;
		}
		bool flag = false;
		ListUsePool<IActorBufTriggerable> listUsePool = _0024dN._0024jf(1);
		foreach (ActorBufBase item2 in _1)
		{
			if (item2._0024VK() == _1 && item2 is IActorBufTriggerable item && (_1 == null || _1(item2)))
			{
				listUsePool.Add(item);
			}
		}
		foreach (IActorBufTriggerable item3 in listUsePool)
		{
			flag |= item3._0024WFC();
		}
		listUsePool._0024Hf();
		return flag;
	}

	private void _0024lz(bool _1, int _1)
	{
		int num = 3;
		List<ActorBufBase> list = _0024cN._0024ZBC(num);
		if (_1)
		{
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_ExtraActive2Other);
			_0024JMC(list, BufFuncType.BufFuncType_SummonFacilityBySelfBeforeCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_CostSelfHpBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DuplicateBufBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBufFromOpponentsBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DivertBufBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_SpreadBufBySelfBeforeCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_ReplaceBufBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfBeforeCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Damage4SelfBeforeCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufBySelfBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_HealBySelfBeforeCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfBeforeCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Damage2OpponentsBeforeCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfByShieldBeforeCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_TriggerBuffBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvertBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkillV2))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_RetreatOnTwoStage);
		}
		else
		{
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_ExtraActive2Other);
			_0024JMC(list, BufFuncType.BufFuncType_SummonFacilityBySelfBeforeCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DuplicateBufBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBufFromOpponentsBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DivertBufBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_SpreadBufBySelfBeforeCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_ReplaceBufBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfBeforeCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Damage4SelfBeforeCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufBySelfBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_Damage2OpponentsBeforeCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfByShieldBeforeCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_TriggerBuffBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvertBeforeCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkillV2))
			{
				list = _0024cN._0024ZBC(num, list);
			}
		}
	}

	public void _0024kMC()
	{
		int num = 4101;
		List<ActorBufBase> list = _0024cN._0024ZBC(num);
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkillAndBeforePosChange))
		{
			list = _0024cN._0024ZBC(num, list);
		}
	}

	private void _0024Lz(bool _1, int _1)
	{
		int num = 4101;
		List<ActorBufBase> list = _0024cN._0024ZBC(num);
		if (!_1)
		{
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_TriggerBuffAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Bloodsuck);
			_0024JMC(list, BufFuncType.BufFuncType_Rebound);
			_0024JMC(list, BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DuplicateBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DivertBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_SpreadBufByOpponentAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_SpreadBufBySelfAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_ReplaceBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage);
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Damage4SelfAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_HealBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonByTargetAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			_0024JMC(list, BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_PassiveMoveByTargetAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_PassiveMoveBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_RandomShiftSingleAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_TeleportToRandomTargetAfterOtherCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_TeleportOpponentsNearSelfAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_AddOtherSkillCDAfterCastSkill);
			return;
		}
		switch (_1)
		{
		case 1:
			if (_0024JMC(list, BufFuncType.BufFuncType_CostSelfHpAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_Bloodsuck);
			_0024JMC(list, BufFuncType.BufFuncType_BloodsuckBySelf);
			break;
		case 2:
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_TriggerBuffAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DuplicateBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DivertBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_SpreadBufByOpponentAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_SpreadBufBySelfAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_ReplaceBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024mz(list);
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Damage4SelfAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_HealBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufByTargetAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufByTargetAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_HealByTargetAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageByTargetAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfToTargetSummonsAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByKillTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonByTargetAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			_0024JMC(list, BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_CreateSPLandformAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_PassiveMoveAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_PassiveMoveFacilitieAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_RandomShiftSingleAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_PassiveMoveByTargetAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_PassiveMoveBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_PassiveMoveByMoveDistanceAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_ConPassiveMoveAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_TeleportToRandomTargetAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_TeleportOpponentsNearSelfAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_AddAnger4CurActiveSkillAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_AddOtherSkillCDAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySuccessiveSkillAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_ExtraMove);
			_0024JMC(list, BufFuncType.BufFuncType_ExtraAction);
			_0024JMC(list, BufFuncType.BufFuncType_ExtraSkill);
			_0024JMC(list, BufFuncType.BufFuncType_RetreatOnTwoStage);
			_0024JMC(list, BufFuncType.BufFuncType_DepriveSummonBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_RecordDirectionAfterCastSkill);
			break;
		}
	}

	private void _0024mz(List<ActorBufBase> _1)
	{
		int num = (int)(0u | (_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType, _0024AN) ? 1u : 0u) | (_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2, _0024AN) ? 1u : 0u) | (_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId, _0024AN) ? 1u : 0u) | (_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4CurActiveSkill, _0024AN) ? 1u : 0u) | (_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4CurActiveAOESkill, _0024AN) ? 1u : 0u) | (_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill, _0024AN) ? 1u : 0u)) | (_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage, _0024AN) ? 1 : 0);
		ActionProcessWait actionProcessWait = null;
		if (num != 0)
		{
			actionProcessWait = ProcessFactory._0024pZA<ActionProcessWait>(ProcessType.ProcessType_Wait);
			actionProcessWait.m_owner = m_owner as BattleActorBase;
			m_env._0024dZc(actionProcessWait);
		}
		bool flag = false;
		flag |= _0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType, _0024bN);
		flag |= _0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2, _0024bN);
		flag |= _0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId, _0024bN);
		flag |= _0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4CurActiveSkill, _0024bN);
		flag |= _0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4CurActiveAOESkill, _0024bN);
		flag |= _0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill, _0024bN);
		flag |= _0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage, _0024bN);
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			actionProcessWait.m_duration = 1f;
		}
	}

	public void _0024KMC()
	{
		List<ActorBufBase> list = _0024cN._0024uBC();
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillStage2))
		{
			list = _0024cN._0024uBC();
		}
		_0024JMC(list, BufFuncType.BufFuncType_ExtraMoveVersion2);
	}

	private void _0024Mz(bool _1, int _1)
	{
		int num = 4096;
		List<ActorBufBase> list = _0024cN._0024ZBC(num);
		if (!_1)
		{
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_TriggerBuffAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Bloodsuck);
			_0024JMC(list, BufFuncType.BufFuncType_Rebound);
			_0024JMC(list, BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DuplicateBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DivertBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_ReplaceBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage);
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Damage4SelfAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_HealBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonByTargetAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			_0024JMC(list, BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2);
			return;
		}
		switch (_1)
		{
		case 1:
			_0024JMC(list, BufFuncType.BufFuncType_Bloodsuck);
			_0024JMC(list, BufFuncType.BufFuncType_BloodsuckBySelf);
			break;
		case 2:
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_TriggerBuffAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DuplicateBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DivertBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_ReplaceBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4CurActiveSkill);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4CurActiveAOESkill);
			_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage);
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Damage4SelfAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_HealBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufByTargetAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufByTargetAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorAfterCastSkill))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_HealByTargetAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_DamageByTargetAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByKillTarget))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonByTargetAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			_0024JMC(list, BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill);
			if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2))
			{
				list = _0024cN._0024ZBC(num, list);
			}
			_0024JMC(list, BufFuncType.BufFuncType_AddAnger4CurActiveSkillAfterCastSkill);
			_0024JMC(list, BufFuncType.BufFuncType_ExtraMove);
			_0024JMC(list, BufFuncType.BufFuncType_ExtraAction);
			break;
		}
	}

	private void _0024nz()
	{
		_0024Pz(BattleStageType.BattleStageType_BattleTurnStart);
		foreach (ActorBufDamageByFixedLocationAfterOtherCastSkill item in _0024cN._0024wBC<ActorBufDamageByFixedLocationAfterOtherCastSkill>(BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill))
		{
			item._0024TM();
		}
	}

	private void _0024Nz()
	{
		_0024Pz(BattleStageType.BattleStageType_BattleTurnEnd);
	}

	private void _0024oz()
	{
		_0024Pz(BattleStageType.BattleStageType_CampStart);
	}

	private void _0024Oz()
	{
		_0024Pz(BattleStageType.BattleStageType_OnEnterBattle);
	}

	private void _0024pz()
	{
		List<ActorBufBase> list = _0024cN._0024ZBC(1024);
		if (_0024JMC(list, BufFuncType.BufFuncType_DivertBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(1024);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBuf4SelfOnStage))
		{
			list = _0024cN._0024ZBC(1024);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_DisperseSrcActorBufOnStage))
		{
			list = _0024cN._0024ZBC(1024);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024cN._0024ZBC(1024);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024cN._0024ZBC(1024);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024cN._0024ZBC(1024);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage))
		{
			list = _0024cN._0024ZBC(1024);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024cN._0024ZBC(1024);
		}
		_0024JMC(list, BufFuncType.BufFuncType_BanlanceHpOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealByTargetOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealBySpecialActorOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_Damage4SelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_KillMeOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(1024);
		}
		_0024JMC(list, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(1024);
		}
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024JMC(list, BufFuncType.BufFuncType_SpreadBufBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_DamageBySPLandOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfByMoveDistance);
		List<ActorBufBase> list2 = _0024cN._0024ZBC(1);
		_0024JMC(list2, BufFuncType.BufFuncType_RemainMovepointTransfer2MovepointMax);
		_0024JMC(list, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
		list = _0024cN._0024ZBC(1024);
		_0024JMC(list, BufFuncType.BufFuncType_SummonOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonFacilityOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			list = _0024cN._0024ZBC(1024);
		}
		_0024JMC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage);
	}

	private void _0024Pz(BattleStageType _1)
	{
		List<ActorBufBase> list = _0024cN._0024ZBC(1 << (int)_1);
		_0024JMC(list, BufFuncType.BufFuncType_FixedAttackDirOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_DivertBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(1 << (int)_1);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBuf4SelfOnStage))
		{
			list = _0024cN._0024ZBC(1 << (int)_1);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_DisperseSrcActorBufOnStage))
		{
			list = _0024cN._0024ZBC(1 << (int)_1);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024cN._0024ZBC(1 << (int)_1);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024cN._0024ZBC(1 << (int)_1);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024cN._0024ZBC(1 << (int)_1);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage))
		{
			list = _0024cN._0024ZBC(1 << (int)_1);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024cN._0024ZBC(1 << (int)_1);
		}
		_0024JMC(list, BufFuncType.BufFuncType_BanlanceHpOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealByTargetOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealBySpecialActorOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_Damage4SelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_KillMeOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(1 << (int)_1);
		}
		_0024JMC(list, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(1 << (int)_1);
		}
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024JMC(list, BufFuncType.BufFuncType_SpreadBufBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_DamageBySPLandOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
		list = _0024cN._0024ZBC(1 << (int)_1);
		_0024JMC(list, BufFuncType.BufFuncType_SummonOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonFacilityOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByPetsOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			list = _0024cN._0024ZBC(1 << (int)_1);
		}
		list = _0024cN._0024ZBC(1 << (int)_1);
		_0024JMC(list, BufFuncType.BufFuncType_ExtraSkillListActionEnd);
		_0024JMC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage);
	}

	private void _0024qz()
	{
		List<ActorBufBase> list = _0024cN._0024ZBC(16384);
		_0024JMC(list, BufFuncType.BufFuncType_CreateSPLandformByMove);
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024cN._0024ZBC(16384);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024cN._0024ZBC(16384);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024cN._0024ZBC(16384);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024cN._0024ZBC(16384);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(16384);
		}
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
	}

	private void _0024Qz()
	{
		List<ActorBufBase> list = _0024cN._0024ZBC(256);
		_0024JMC(list, BufFuncType.BufFuncType_CreateSPLandformByMove);
		if (_0024JMC(list, BufFuncType.BufFuncType_DivertBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(256);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBuf4SelfOnStage))
		{
			list = _0024cN._0024ZBC(256);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_DisperseSrcActorBufOnStage))
		{
			list = _0024cN._0024ZBC(256);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024cN._0024ZBC(256);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024cN._0024ZBC(256);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024cN._0024ZBC(256);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024cN._0024ZBC(256);
		}
		_0024JMC(list, BufFuncType.BufFuncType_BanlanceHpOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealByTargetOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealBySpecialActorOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_Damage4SelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_KillMeOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(256);
		}
		_0024JMC(list, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(256);
		}
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024JMC(list, BufFuncType.BufFuncType_SpreadBufBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_DamageBySPLandOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
		list = _0024cN._0024ZBC(256);
		_0024JMC(list, BufFuncType.BufFuncType_SummonOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonFacilityOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			list = _0024cN._0024ZBC(256);
		}
		_0024JMC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage);
	}

	private void _0024rz()
	{
		List<ActorBufBase> list = _0024cN._0024ZBC(8192);
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024cN._0024ZBC(8192, list);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024cN._0024ZBC(8192, list);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024cN._0024ZBC(8192, list);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024cN._0024ZBC(8192, list);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			list = _0024cN._0024ZBC(8192, list);
		}
		_0024JMC(list, BufFuncType.BufFuncType_ExtraMove);
		if (_0024JMC(list, BufFuncType.BufFuncType_ExtraSkill))
		{
			list = _0024cN._0024ZBC(8192, list);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_ExtraSkillListActionEnd))
		{
			list = _0024cN._0024ZBC(8192, list);
		}
		_0024JMC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
	}

	private void _0024Rz()
	{
		List<ActorBufBase> list = _0024cN._0024ZBC(512);
		if (_0024JMC(list, BufFuncType.BufFuncType_DivertBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(512, list);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBuf4SelfOnStage))
		{
			list = _0024cN._0024ZBC(512, list);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_DisperseSrcActorBufOnStage))
		{
			list = _0024cN._0024ZBC(512, list);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024cN._0024ZBC(512, list);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024cN._0024ZBC(512, list);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024cN._0024ZBC(512, list);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage))
		{
			list = _0024cN._0024ZBC(512, list);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024cN._0024ZBC(512, list);
		}
		_0024JMC(list, BufFuncType.BufFuncType_BanlanceHpOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealByTargetOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealBySpecialActorOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_Heal4SelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_Damage4SelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_KillMeOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_DisperseBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(512, list);
		}
		_0024JMC(list, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			list = _0024cN._0024ZBC(512, list);
		}
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024JMC(list, BufFuncType.BufFuncType_SpreadBufBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_DamageBySPLandOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_DamageBySelfByMoveDistance);
		_0024JMC(list, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
		list = _0024cN._0024ZBC(512, list);
		_0024JMC(list, BufFuncType.BufFuncType_SummonOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonFacilityOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_PassiveMoveBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_RandomShiftSingleBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_TeleportToRandomTargetOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
		if (_0024JMC(list, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			list = _0024cN._0024ZBC(512, list);
		}
		list = _0024cN._0024ZBC(512, list);
		_0024JMC(list, BufFuncType.BufFuncType_Bloodsuck);
		_0024Sz(list);
		_0024JMC(list, BufFuncType.BufFuncType_ExtraAction);
		list = _0024cN._0024ZBC(512);
		_0024JMC(list, BufFuncType.BufFuncType_ExtraSkillListActionEnd);
		_0024JMC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage);
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage);
	}

	private void _0024sz()
	{
		List<ActorBufBase> list = _0024cN._0024ZBC(524288);
		_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage);
	}

	private void _0024Sz(List<ActorBufBase> _1)
	{
		_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType, _0024AN);
		_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2, _0024AN);
		_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId, _0024AN);
		_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill, _0024AN);
		_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage, _0024AN);
		m_env._0024bab();
		_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType, _0024bN);
		_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2, _0024bN);
		_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId, _0024bN);
		_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill, _0024bN);
		_0024JMC(_1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage, _0024bN);
	}

	private void _0024tz(ActorBufBase _1)
	{
		_0024Tz(_1);
		_0024uz(_1);
	}

	private void _0024Tz(ActorBufBase _1)
	{
		if (m_owner._0024WNC()._0024lLC().HasValue && _1._0024vl(true))
		{
			m_owner._0024WNC()._0024mLC();
		}
	}

	private void _0024uz(ActorBufBase _1)
	{
		foreach (ActorBufBase item in _0024cN._0024yBC(_0024DN))
		{
			if (item is IActorBufTriggerableWhenAttachBuf actorBufTriggerableWhenAttachBuf)
			{
				actorBufTriggerableWhenAttachBuf._0024xFC(_1);
			}
		}
	}

	private void _0024Uz(ActorBufBase _1)
	{
		_0024vz(_1);
	}

	private void _0024vz(ActorBufBase _1)
	{
		foreach (ActorBufBase item in _0024cN._0024yBC(_0024eN))
		{
			if (item is IActorBufTriggerableWhenDetachBuf actorBufTriggerableWhenDetachBuf)
			{
				actorBufTriggerableWhenDetachBuf._0024yFC(_1);
			}
		}
	}

	private void _0024Vz(BattleActorBase _1)
	{
		foreach (ActorBufBase item in _0024cN._0024yBC(_0024EN))
		{
			if (item is ActorBufDivideMapAura actorBufDivideMapAura)
			{
				actorBufDivideMapAura._0024vo(_1);
			}
		}
		if (m_owner._0024uNC()._0024EbC() == _1._0024EbC())
		{
			_0024lMC(_1: false);
			m_env._0024JAd();
		}
	}

	private void _0024wz()
	{
		foreach (ActorBufDivideMapAuraFixedDir item in _0024cN._0024wBC<ActorBufDivideMapAuraFixedDir>(BufFuncType.BufFuncType_DivideMapAuraFixedDir))
		{
			item._0024Xo();
		}
	}

	public bool _0024lMC(bool _1)
	{
		int num = ((!_1) ? 262144 : 393217);
		List<ActorBufBase> list = _0024cN._0024ZBC(num);
		bool flag = false;
		if (list.Count > 0)
		{
			flag |= _0024JMC(list, BufFuncType.BufFuncType_DisperseBufBySelfOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_HealBySelfOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_DamageBySelfOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_DamageBySPLandOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_SummonOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_SummonFacilityOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
			if (_1)
			{
				flag |= _0024JMC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage);
				flag |= _0024JMC(list, BufFuncType.BufFuncType_AttachBuf2OpponentsOnDeath);
				flag |= _0024JMC(list, BufFuncType.BufFuncType_AttachBuf2MyKillerOnDeath);
			}
			flag |= _0024JMC(list, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			if (_1)
			{
				flag |= _0024JMC(list, BufFuncType.BufFuncType_SpreadBufBySelfOnDeath);
			}
			flag |= _0024JMC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
			flag |= _0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		}
		if (!_1)
		{
			_0024cN._0024ucC();
		}
		return flag;
	}

	public void _0024LMC()
	{
		int num = 15;
		List<ActorBufBase> list = _0024cN._0024ZBC(1 << num);
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024cN._0024ZBC(1 << num);
		}
		if (_0024JMC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024cN._0024ZBC(1 << num);
		}
		_0024JMC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage);
	}
}
