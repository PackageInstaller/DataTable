using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompBufTriggerProcess(IBattleActorCompOwner p1) : BattleActorCompBase(p1), IBattleActorCompBufTriggerProcess, IBattleActorComp, ICommonActorComp, ILogicEventListener
{
	private Func<ActorBufBase, bool> _0024BN = (ActorBufBase actorBufBase) => actorBufBase is IActorBufRemoveCD actorBufRemoveCD && actorBufRemoveCD._0024IlC() >= 0;

	private Func<ActorBufBase, bool> _0024cN = (ActorBufBase actorBufBase) => actorBufBase is IActorBufRemoveCD actorBufRemoveCD && actorBufRemoveCD._0024IlC() < 0;

	private LogicEventCategory _0024CN = LogicEventCategory.LogicEventCategory_SkillAndBattle;

	private IBattleActorBufContainer _0024dN;

	private IBattleActorCompRider _0024DN;

	private readonly ListPool<IActorBufTriggerable> _0024eN = new ListPool<IActorBufTriggerable>();

	private static readonly List<BufFuncType> _0024EN = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_ChangeBufLifetimeWhenAttachBuf,
		BufFuncType.BufFuncType_RankUpBuf2OtherBufWhenAttachBuf,
		BufFuncType.BufFuncType_AttachBufOnBufAttach,
		BufFuncType.BufFuncType_FixBufOnBufAttach
	};

	private static readonly List<BufFuncType> _0024fN = new List<BufFuncType> { BufFuncType.BufFuncType_AttachBufOnBufDisperse };

	private static readonly List<BufFuncType> _0024FN = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_DivideMapAura,
		BufFuncType.BufFuncType_DivideMapAuraFixedDir
	};

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024dN = m_owner._0024stC();
		_0024DN = ((IBattleActorCharCompOwner)m_owner)._0024nKC();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024ptC()._0024MGC(this);
		return true;
	}

	public LogicEventCategory _0024UPC()
	{
		return _0024CN;
	}

	public void _0024vPC(LogicEvent p1)
	{
		if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleTurnStart)
		{
			_0024Pz();
			_0024dN._0024JhC();
			m_env._0024mfd();
			return;
		}
		if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleTurnEnd)
		{
			_0024qz();
			_0024dN._0024JhC();
			foreach (ActorBufBase item in _0024dN._0024LhC())
			{
				item._0024Ql();
			}
			m_env._0024mfd();
			return;
		}
		if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_CampStart)
		{
			_0024Qz();
			_0024dN._0024JhC();
			m_env._0024mfd();
			return;
		}
		if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PreActionIncludeExtraMoveExec)
		{
			_0024DN._0024psC();
			_0024Sz();
			return;
		}
		if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PreActionExec)
		{
			_0024tz();
			return;
		}
		if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_ActionExec)
		{
			_0024Tz();
			return;
		}
		if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PostActionExec)
		{
			_0024DN._0024osC();
			_0024uz();
			_0024dN._0024YhC(BufDetachPeriod.BufDetachPeriod_AfterActionExec);
			{
				foreach (ActorBufBase item2 in _0024dN._0024LhC())
				{
					item2._0024Rl();
				}
				return;
			}
		}
		if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd)
		{
			_0024Rz();
			_0024dN._0024YhC(BufDetachPeriod.BufDetachPeriod_ActionEnd);
			m_env._0024hAb();
			m_env._0024mfd();
		}
		else
		{
			if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufIsTrigger)
			{
				if (!(p1 is LogicEventBufIsTrigger { Buf: { } buf }) || (buf.SrcType != BufSrcType.PassiveSkill && buf.SrcType != BufSrcType.TalentPassiveSkill) || buf.Config.TrigerCD <= 0)
				{
					return;
				}
				{
					foreach (ActorBufBase item3 in _0024dN._0024LhC())
					{
						if (item3.Config.TrigerCD > 0 && buf._0024WK() != item3._0024WK() && buf._0024cl() == item3._0024cl())
						{
							item3._0024Ll();
						}
					}
					return;
				}
			}
			if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufAttach)
			{
				if (p1 is LogicEventBufAttach { Buf: var buf2 })
				{
					_0024Vz(buf2);
				}
			}
			else if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BufDetach)
			{
				if (p1 is LogicEventBufDetach { Buf: var buf3 })
				{
					_0024xz(buf3);
				}
			}
			else if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_OnEnterBattle)
			{
				_0024rz();
				_0024dN._0024JhC();
				m_env._0024mfd();
			}
			else if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_ActorLeaveBattle)
			{
				LogicEventActorLeaveBattle logicEventActorLeaveBattle = p1 as LogicEventActorLeaveBattle;
				_0024yz(logicEventActorLeaveBattle.Actor);
				m_env._0024mfd();
			}
			else if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleStart)
			{
				_0024Yz();
				m_env._0024mfd();
			}
			else if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PostActionExecBeforeExtraSkill)
			{
				_0024Uz();
			}
		}
	}

	public void _0024esC(BattleStageType p1, bool p2, int p3, BattleActorBase p4)
	{
		if (p2 || !(p4 is BattleActorFacilitie battleActorFacilitie) || !battleActorFacilitie.Config.DisableOtherSkillStageBufs)
		{
			switch (p1)
			{
			case BattleStageType.BattleStageType_BeforeCastSkill:
				_0024Nz(p2, p3);
				break;
			case BattleStageType.BattleStageType_AfterCastSkill:
				_0024oz(p2, p3);
				break;
			case BattleStageType.BattleStageType_AfterSkill:
				_0024pz(p2, p3);
				break;
			}
		}
	}

	public bool _0024EsC(List<ActorBufBase> p1, BufFuncType p2, Func<ActorBufBase, bool> p3 = null)
	{
		if (p1.Count == 0)
		{
			return false;
		}
		bool flag = false;
		ListUsePool<IActorBufTriggerable> listUsePool = _0024eN._0024Jf(1);
		foreach (ActorBufBase item2 in p1)
		{
			if (item2._0024VK() == p2 && item2 is IActorBufTriggerable item && (p3 == null || p3(item2)))
			{
				listUsePool.Add(item);
			}
		}
		foreach (IActorBufTriggerable item3 in listUsePool)
		{
			flag |= item3._0024QlC();
		}
		listUsePool._0024if();
		return flag;
	}

	private void _0024Nz(bool p1, int p2)
	{
		int p3 = 3;
		List<ActorBufBase> list = _0024dN._0024rhC(p3);
		if (p1)
		{
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_ExtraActive2Other);
			_0024EsC(list, BufFuncType.BufFuncType_SummonFacilityBySelfBeforeCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_CostSelfHpBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DuplicateBufBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBufFromOpponentsBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DivertBufBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_SpreadBufBySelfBeforeCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_ReplaceBufBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfBeforeCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Damage4SelfBeforeCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufBySelfBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_HealBySelfBeforeCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfBeforeCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Damage2OpponentsBeforeCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfByShieldBeforeCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_TriggerBuffBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvertBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkillV2))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_RetreatOnTwoStage);
		}
		else
		{
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_ExtraActive2Other);
			_0024EsC(list, BufFuncType.BufFuncType_SummonFacilityBySelfBeforeCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DuplicateBufBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBufFromOpponentsBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DivertBufBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_SpreadBufBySelfBeforeCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_ReplaceBufBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfBeforeCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Damage4SelfBeforeCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufBySelfBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_Damage2OpponentsBeforeCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfByShieldBeforeCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_TriggerBuffBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvertBeforeCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBeforeDamageBuffBeforeCastSkillV2))
			{
				list = _0024dN._0024rhC(p3, list);
			}
		}
	}

	public void _0024fsC()
	{
		int p = 4101;
		List<ActorBufBase> list = _0024dN._0024rhC(p);
		if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkillAndBeforePosChange))
		{
			list = _0024dN._0024rhC(p, list);
		}
	}

	private void _0024oz(bool p1, int p2)
	{
		int p3 = 4101;
		List<ActorBufBase> list = _0024dN._0024rhC(p3);
		if (!p1)
		{
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_TriggerBuffAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Bloodsuck);
			_0024EsC(list, BufFuncType.BufFuncType_Rebound);
			_0024EsC(list, BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DuplicateBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DivertBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_SpreadBufByOpponentAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_SpreadBufBySelfAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_ReplaceBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage);
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Damage4SelfAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_HealBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonByTargetAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			_0024EsC(list, BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_PassiveMoveByTargetAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_PassiveMoveBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_RandomShiftSingleAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_TeleportToRandomTargetAfterOtherCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_TeleportOpponentsNearSelfAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_AddOtherSkillCDAfterCastSkill);
			return;
		}
		switch (p2)
		{
		case 1:
			if (_0024EsC(list, BufFuncType.BufFuncType_CostSelfHpAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_Bloodsuck);
			_0024EsC(list, BufFuncType.BufFuncType_BloodsuckBySelf);
			break;
		case 2:
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_TriggerBuffAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DuplicateBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DivertBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_SpreadBufByOpponentAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_SpreadBufBySelfAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_ReplaceBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024Oz(list);
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Damage4SelfAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_HealBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufByTargetAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufByTargetAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_HealByTargetAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageByTargetAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfToTargetSummonsAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByKillTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonByTargetAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			_0024EsC(list, BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_CreateSPLandformAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_PassiveMoveAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_PassiveMoveFacilitieAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_RandomShiftSingleAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_PassiveMoveByTargetAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_PassiveMoveBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_PassiveMoveByMoveDistanceAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_ConPassiveMoveAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_TeleportToRandomTargetAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_TeleportOpponentsNearSelfAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_AddAnger4CurActiveSkillAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_AddOtherSkillCDAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySuccessiveSkillAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_ExtraMove);
			_0024EsC(list, BufFuncType.BufFuncType_ExtraAction);
			_0024EsC(list, BufFuncType.BufFuncType_ExtraSkill);
			_0024EsC(list, BufFuncType.BufFuncType_RetreatOnTwoStage);
			_0024EsC(list, BufFuncType.BufFuncType_DepriveSummonBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_RecordDirectionAfterCastSkill);
			break;
		}
	}

	private void _0024Oz(List<ActorBufBase> p1)
	{
		int num = (int)(0u | (_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType, _0024BN) ? 1u : 0u) | (_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2, _0024BN) ? 1u : 0u) | (_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId, _0024BN) ? 1u : 0u) | (_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4CurActiveSkill, _0024BN) ? 1u : 0u) | (_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4CurActiveAOESkill, _0024BN) ? 1u : 0u) | (_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill, _0024BN) ? 1u : 0u)) | (_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage, _0024BN) ? 1 : 0);
		ActionProcessWait actionProcessWait = null;
		if (num != 0)
		{
			actionProcessWait = ProcessFactory._0024vab<ActionProcessWait>(ProcessType.ProcessType_Wait);
			actionProcessWait.m_owner = m_owner as BattleActorBase;
			m_env._0024uEC(actionProcessWait);
		}
		bool flag = false;
		flag |= _0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType, _0024cN);
		flag |= _0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2, _0024cN);
		flag |= _0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId, _0024cN);
		flag |= _0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4CurActiveSkill, _0024cN);
		flag |= _0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4CurActiveAOESkill, _0024cN);
		flag |= _0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill, _0024cN);
		flag |= _0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage, _0024cN);
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			actionProcessWait.m_duration = 1f;
		}
	}

	public void _0024FsC()
	{
		List<ActorBufBase> p = _0024dN._0024LhC();
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufAfterCastSkillStage2))
		{
			p = _0024dN._0024LhC();
		}
		_0024EsC(p, BufFuncType.BufFuncType_ExtraMoveVersion2);
	}

	private void _0024pz(bool p1, int p2)
	{
		int p3 = 4096;
		List<ActorBufBase> list = _0024dN._0024rhC(p3);
		if (!p1)
		{
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_TriggerBuffAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Bloodsuck);
			_0024EsC(list, BufFuncType.BufFuncType_Rebound);
			_0024EsC(list, BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DuplicateBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DivertBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_ReplaceBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage);
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Damage4SelfAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_HealBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonByTargetAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			_0024EsC(list, BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2);
			return;
		}
		switch (p2)
		{
		case 1:
			_0024EsC(list, BufFuncType.BufFuncType_Bloodsuck);
			_0024EsC(list, BufFuncType.BufFuncType_BloodsuckBySelf);
			break;
		case 2:
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfHurtAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageShareByOtherAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_TriggerBuffAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DuplicateBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DuplicateBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBufFromOpponentsAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DivertBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DivertBuf2SrcActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_ReplaceBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_ReplaceBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_ReduceBufLvlAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillByDamange))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByDamangeTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf4SelfAfterCastSkillByDamangeTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf4SelfByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBuffAfterCastSkillByDamangeTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_StealBuffByTeleportToFarPassThroughAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf4SelfFromAccumulatedMovement))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvertAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvert2SrcActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkill2Probability))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4CurActiveSkill);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4CurActiveAOESkill);
			_0024EsC(list, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage);
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfBySrcActorAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseSrcActorBufAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfByHitNumberAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageSrcActorAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Damage4SelfAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_HealBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_HealSpecialActorByHurtAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySpecialActorAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfByShieldAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfToDirectionAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Heal2OpponentsAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_Damage2OpponentsAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufByTargetAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufByTargetAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorAfterCastSkill))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_HealByTargetAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_DamageByTargetAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfAfterCastSkillByKillTarget))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_AttachBufToTeleportToFarPassThroughAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonByTargetAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			_0024EsC(list, BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill);
			if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufAfterCastSkillVersion2))
			{
				list = _0024dN._0024rhC(p3, list);
			}
			_0024EsC(list, BufFuncType.BufFuncType_AddAnger4CurActiveSkillAfterCastSkill);
			_0024EsC(list, BufFuncType.BufFuncType_ExtraMove);
			_0024EsC(list, BufFuncType.BufFuncType_ExtraAction);
			break;
		}
	}

	private void _0024Pz()
	{
		_0024sz(BattleStageType.BattleStageType_BattleTurnStart);
		foreach (ActorBufDamageByFixedLocationAfterOtherCastSkill item in _0024dN._0024NhC<ActorBufDamageByFixedLocationAfterOtherCastSkill>(BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill))
		{
			item._0024TM();
		}
	}

	private void _0024qz()
	{
		_0024sz(BattleStageType.BattleStageType_BattleTurnEnd);
	}

	private void _0024Qz()
	{
		_0024sz(BattleStageType.BattleStageType_CampStart);
	}

	private void _0024rz()
	{
		_0024sz(BattleStageType.BattleStageType_OnEnterBattle);
	}

	private void _0024Rz()
	{
		List<ActorBufBase> p = _0024dN._0024rhC(1024);
		if (_0024EsC(p, BufFuncType.BufFuncType_DivertBufBySelfOnStage))
		{
			p = _0024dN._0024rhC(1024);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_DisperseBuf4SelfOnStage))
		{
			p = _0024dN._0024rhC(1024);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_DisperseSrcActorBufOnStage))
		{
			p = _0024dN._0024rhC(1024);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			p = _0024dN._0024rhC(1024);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			p = _0024dN._0024rhC(1024);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			p = _0024dN._0024rhC(1024);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage))
		{
			p = _0024dN._0024rhC(1024);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			p = _0024dN._0024rhC(1024);
		}
		_0024EsC(p, BufFuncType.BufFuncType_BanlanceHpOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_HealByTargetOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_HealBySpecialActorOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_Heal4SelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_Damage4SelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_KillMeOnStage);
		if (_0024EsC(p, BufFuncType.BufFuncType_DisperseBufBySelfOnStage))
		{
			p = _0024dN._0024rhC(1024);
		}
		_0024EsC(p, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			p = _0024dN._0024rhC(1024);
		}
		_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024EsC(p, BufFuncType.BufFuncType_SpreadBufBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_HealBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_DamageBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_DamageBySPLandOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_DamageBySelfByMoveDistance);
		List<ActorBufBase> p2 = _0024dN._0024rhC(1);
		_0024EsC(p2, BufFuncType.BufFuncType_RemainMovepointTransfer2MovepointMax);
		_0024EsC(p, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
		p = _0024dN._0024rhC(1024);
		_0024EsC(p, BufFuncType.BufFuncType_SummonOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_SummonFacilityOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
		if (_0024EsC(p, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			p = _0024dN._0024rhC(1024);
		}
		_0024EsC(p, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage);
	}

	private void _0024sz(BattleStageType p1)
	{
		List<ActorBufBase> p2 = _0024dN._0024rhC(1 << (int)p1);
		_0024EsC(p2, BufFuncType.BufFuncType_FixedAttackDirOnStage);
		if (_0024EsC(p2, BufFuncType.BufFuncType_DivertBufBySelfOnStage))
		{
			p2 = _0024dN._0024rhC(1 << (int)p1);
		}
		if (_0024EsC(p2, BufFuncType.BufFuncType_DisperseBuf4SelfOnStage))
		{
			p2 = _0024dN._0024rhC(1 << (int)p1);
		}
		if (_0024EsC(p2, BufFuncType.BufFuncType_DisperseSrcActorBufOnStage))
		{
			p2 = _0024dN._0024rhC(1 << (int)p1);
		}
		if (_0024EsC(p2, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			p2 = _0024dN._0024rhC(1 << (int)p1);
		}
		if (_0024EsC(p2, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			p2 = _0024dN._0024rhC(1 << (int)p1);
		}
		if (_0024EsC(p2, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			p2 = _0024dN._0024rhC(1 << (int)p1);
		}
		if (_0024EsC(p2, BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage))
		{
			p2 = _0024dN._0024rhC(1 << (int)p1);
		}
		if (_0024EsC(p2, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			p2 = _0024dN._0024rhC(1 << (int)p1);
		}
		_0024EsC(p2, BufFuncType.BufFuncType_BanlanceHpOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_HealByTargetOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_HealBySpecialActorOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_Heal4SelfOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_Damage4SelfOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_KillMeOnStage);
		if (_0024EsC(p2, BufFuncType.BufFuncType_DisperseBufBySelfOnStage))
		{
			p2 = _0024dN._0024rhC(1 << (int)p1);
		}
		_0024EsC(p2, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
		if (_0024EsC(p2, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			p2 = _0024dN._0024rhC(1 << (int)p1);
		}
		_0024EsC(p2, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024EsC(p2, BufFuncType.BufFuncType_SpreadBufBySelfOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_HealBySelfOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_DamageBySelfOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_DamageBySPLandOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
		p2 = _0024dN._0024rhC(1 << (int)p1);
		_0024EsC(p2, BufFuncType.BufFuncType_SummonOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_SummonFacilityOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByPetsOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
		if (_0024EsC(p2, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			p2 = _0024dN._0024rhC(1 << (int)p1);
		}
		p2 = _0024dN._0024rhC(1 << (int)p1);
		_0024EsC(p2, BufFuncType.BufFuncType_ExtraSkillListActionEnd);
		_0024EsC(p2, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage);
		_0024EsC(p2, BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage);
	}

	private void _0024Sz()
	{
		List<ActorBufBase> p = _0024dN._0024rhC(16384);
		_0024EsC(p, BufFuncType.BufFuncType_CreateSPLandformByMove);
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			p = _0024dN._0024rhC(16384);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			p = _0024dN._0024rhC(16384);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			p = _0024dN._0024rhC(16384);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			p = _0024dN._0024rhC(16384);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			p = _0024dN._0024rhC(16384);
		}
		_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
	}

	private void _0024tz()
	{
		List<ActorBufBase> p = _0024dN._0024rhC(256);
		_0024EsC(p, BufFuncType.BufFuncType_CreateSPLandformByMove);
		if (_0024EsC(p, BufFuncType.BufFuncType_DivertBufBySelfOnStage))
		{
			p = _0024dN._0024rhC(256);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_DisperseBuf4SelfOnStage))
		{
			p = _0024dN._0024rhC(256);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_DisperseSrcActorBufOnStage))
		{
			p = _0024dN._0024rhC(256);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			p = _0024dN._0024rhC(256);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			p = _0024dN._0024rhC(256);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			p = _0024dN._0024rhC(256);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			p = _0024dN._0024rhC(256);
		}
		_0024EsC(p, BufFuncType.BufFuncType_BanlanceHpOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_HealByTargetOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_HealBySpecialActorOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_Heal4SelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_Damage4SelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_KillMeOnStage);
		if (_0024EsC(p, BufFuncType.BufFuncType_DisperseBufBySelfOnStage))
		{
			p = _0024dN._0024rhC(256);
		}
		_0024EsC(p, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			p = _0024dN._0024rhC(256);
		}
		_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024EsC(p, BufFuncType.BufFuncType_SpreadBufBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_HealBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_DamageBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_DamageBySPLandOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
		p = _0024dN._0024rhC(256);
		_0024EsC(p, BufFuncType.BufFuncType_SummonOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_SummonFacilityOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
		if (_0024EsC(p, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			p = _0024dN._0024rhC(256);
		}
		_0024EsC(p, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage);
		_0024EsC(p, BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage);
	}

	private void _0024Tz()
	{
		List<ActorBufBase> list = _0024dN._0024rhC(8192);
		if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024dN._0024rhC(8192, list);
		}
		if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024dN._0024rhC(8192, list);
		}
		if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024dN._0024rhC(8192, list);
		}
		if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024dN._0024rhC(8192, list);
		}
		if (_0024EsC(list, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			list = _0024dN._0024rhC(8192, list);
		}
		_0024EsC(list, BufFuncType.BufFuncType_ExtraMove);
		if (_0024EsC(list, BufFuncType.BufFuncType_ExtraSkill))
		{
			list = _0024dN._0024rhC(8192, list);
		}
		if (_0024EsC(list, BufFuncType.BufFuncType_ExtraSkillListActionEnd))
		{
			list = _0024dN._0024rhC(8192, list);
		}
		_0024EsC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
	}

	private void _0024uz()
	{
		List<ActorBufBase> list = _0024dN._0024rhC(512);
		if (_0024EsC(list, BufFuncType.BufFuncType_DivertBufBySelfOnStage))
		{
			list = _0024dN._0024rhC(512, list);
		}
		if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBuf4SelfOnStage))
		{
			list = _0024dN._0024rhC(512, list);
		}
		if (_0024EsC(list, BufFuncType.BufFuncType_DisperseSrcActorBufOnStage))
		{
			list = _0024dN._0024rhC(512, list);
		}
		if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			list = _0024dN._0024rhC(512, list);
		}
		if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			list = _0024dN._0024rhC(512, list);
		}
		if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySpecialActorOnStage))
		{
			list = _0024dN._0024rhC(512, list);
		}
		if (_0024EsC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage))
		{
			m_env._0024Ngd();
			list = _0024dN._0024rhC(512, list);
		}
		if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufOrConvert4SelfOnStage))
		{
			list = _0024dN._0024rhC(512, list);
		}
		_0024EsC(list, BufFuncType.BufFuncType_BanlanceHpOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_BanlanceHpAndHealByMagitAttackOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_HealByTargetOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_HealBySpecialActorOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_Heal4SelfOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_Heal4SrcActorBySelfOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_Damage4SelfOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_KillMeOnStage);
		if (_0024EsC(list, BufFuncType.BufFuncType_DisperseBufBySelfOnStage))
		{
			list = _0024dN._0024rhC(512, list);
		}
		_0024EsC(list, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
		if (_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage))
		{
			list = _0024dN._0024rhC(512, list);
		}
		_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
		_0024EsC(list, BufFuncType.BufFuncType_SpreadBufBySelfOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_HealBySelfOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_DamageBySPLandOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_DamageBySelfByMoveDistance);
		_0024EsC(list, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
		list = _0024dN._0024rhC(512, list);
		_0024EsC(list, BufFuncType.BufFuncType_SummonOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_SummonFacilityOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_PassiveMoveBySelfOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_RandomShiftSingleBySelfOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_TeleportToRandomTargetOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_ReplaceOtherBySelfOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
		if (_0024EsC(list, BufFuncType.BufFuncType_ReduceBufLvlOnStage))
		{
			list = _0024dN._0024rhC(512, list);
		}
		list = _0024dN._0024rhC(512, list);
		_0024EsC(list, BufFuncType.BufFuncType_Bloodsuck);
		_0024vz(list);
		_0024EsC(list, BufFuncType.BufFuncType_ExtraAction);
		list = _0024dN._0024rhC(512);
		_0024EsC(list, BufFuncType.BufFuncType_ExtraSkillListActionEnd);
		_0024EsC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_YinYangDivertOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_CreateGroundBufBetweenOwnerAndSrcOnStage);
		_0024EsC(list, BufFuncType.BufFuncType_AttachBufBetweenMasterAndSummonsOnStage);
	}

	private void _0024Uz()
	{
		List<ActorBufBase> p = _0024dN._0024rhC(524288);
		_0024EsC(p, BufFuncType.BufFuncType_AttachBuf4SelfOnStage);
	}

	private void _0024vz(List<ActorBufBase> p1)
	{
		_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType, _0024BN);
		_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2, _0024BN);
		_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId, _0024BN);
		_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill, _0024BN);
		_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage, _0024BN);
		m_env._0024hAb();
		_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillType, _0024cN);
		_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillTypeVersion2, _0024cN);
		_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillBySkillId, _0024cN);
		_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4TargetSwapSkill, _0024cN);
		_0024EsC(p1, BufFuncType.BufFuncType_RemoveCD4ActiveSkillByMoveGridsOnStage, _0024cN);
	}

	private void _0024Vz(ActorBufBase p1)
	{
		_0024wz(p1);
		_0024Wz(p1);
	}

	private void _0024wz(ActorBufBase p1)
	{
		if (m_owner._0024stC()._0024grC().HasValue && p1._0024vl(p1: true))
		{
			m_owner._0024stC()._0024hrC();
		}
	}

	private void _0024Wz(ActorBufBase p1)
	{
		foreach (ActorBufBase item in _0024dN._0024PhC(_0024EN))
		{
			if (item is IActorBufTriggerableWhenAttachBuf actorBufTriggerableWhenAttachBuf)
			{
				actorBufTriggerableWhenAttachBuf._0024rlC(p1);
			}
		}
	}

	private void _0024xz(ActorBufBase p1)
	{
		_0024Xz(p1);
	}

	private void _0024Xz(ActorBufBase p1)
	{
		foreach (ActorBufBase item in _0024dN._0024PhC(_0024fN))
		{
			if (item is IActorBufTriggerableWhenDetachBuf actorBufTriggerableWhenDetachBuf)
			{
				actorBufTriggerableWhenDetachBuf._0024slC(p1);
			}
		}
	}

	private void _0024yz(BattleActorBase p1)
	{
		foreach (ActorBufBase item in _0024dN._0024PhC(_0024FN))
		{
			if (item is ActorBufDivideMapAura actorBufDivideMapAura)
			{
				actorBufDivideMapAura._0024vo(p1);
			}
		}
		if (m_owner._0024PtC()._0024wgC() == p1._0024wgC())
		{
			_0024gsC(p1: false);
			m_env._0024Ngd();
		}
	}

	private void _0024Yz()
	{
		foreach (ActorBufDivideMapAuraFixedDir item in _0024dN._0024NhC<ActorBufDivideMapAuraFixedDir>(BufFuncType.BufFuncType_DivideMapAuraFixedDir))
		{
			item._0024Xo();
		}
	}

	public bool _0024gsC(bool p1)
	{
		int p2 = ((!p1) ? 262144 : 393217);
		List<ActorBufBase> list = _0024dN._0024rhC(p2);
		bool flag = false;
		if (list.Count > 0)
		{
			flag |= _0024EsC(list, BufFuncType.BufFuncType_DisperseBufBySelfOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_DetachBufBySelfOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfOnStageVersion2);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_HealBySelfOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_HealBySelfAndFacilitieOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_DamageBySelfOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_DamageBySPLandOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_DeleteFacilityAndGroundBuffOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_SummonOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_SummonDuplicatedActorOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_SummonFacilityOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage);
			if (p1)
			{
				flag |= _0024EsC(list, BufFuncType.BufFuncType_AttachBuf2SrcActorOnStage);
				flag |= _0024EsC(list, BufFuncType.BufFuncType_AttachBuf2OpponentsOnDeath);
				flag |= _0024EsC(list, BufFuncType.BufFuncType_AttachBuf2MyKillerOnDeath);
			}
			flag |= _0024EsC(list, BufFuncType.BufFuncType_SummonWeatherBufOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_SummonEnclosureBufOnStage);
			if (p1)
			{
				flag |= _0024EsC(list, BufFuncType.BufFuncType_SpreadBufBySelfOnDeath);
			}
			flag |= _0024EsC(list, BufFuncType.BufFuncType_TriggerBuffBySelfOnStage);
			flag |= _0024EsC(list, BufFuncType.BufFuncType_AttachBufBySelfToFacilitieOnStage);
		}
		if (!p1)
		{
			_0024dN._0024LHC();
		}
		return flag;
	}

	public void _0024GsC()
	{
		int num = 15;
		List<ActorBufBase> p = _0024dN._0024rhC(1 << num);
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBuf4SelfOnStage))
		{
			p = _0024dN._0024rhC(1 << num);
		}
		if (_0024EsC(p, BufFuncType.BufFuncType_AttachBufByTargetOnStage))
		{
			p = _0024dN._0024rhC(1 << num);
		}
		_0024EsC(p, BufFuncType.BufFuncType_AttachBufBySelfOnStage);
	}
}
