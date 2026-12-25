using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Battle.Process;

namespace BlackJack.ProjectU.Common;

public static class ProcessPushHelper
{
	public static void _0024wab(this IProcessQueue p1, BattleActorBase p2, float p3 = 0f)
	{
		ActionProcessWait actionProcessWait = ProcessFactory._0024vab<ActionProcessWait>(ProcessType.ProcessType_Wait);
		actionProcessWait.m_owner = p2;
		actionProcessWait.m_duration = p3;
		p1._0024uEC(actionProcessWait);
	}

	public static void _0024Wab(this IProcessQueue p1, BattleActorBase p2, Grid2D p3)
	{
		ActionProcessResetPose actionProcessResetPose = ProcessFactory._0024vab<ActionProcessResetPose>(ProcessType.ProcessType_ResetPose);
		actionProcessResetPose.m_owner = p2;
		actionProcessResetPose.m_trigerByProcessId = 0;
		actionProcessResetPose.Location = p3;
		p1._0024uEC(actionProcessResetPose);
	}

	public static void _0024xab(this IProcessQueue p1, BattleActorBase p2, DeadType p3, bool p4, int p5, int p6, int p7 = 0, int p8 = 0)
	{
		ActionProcessDead actionProcessDead = ProcessFactory._0024vab<ActionProcessDead>(ProcessType.ProcessType_Dead);
		actionProcessDead.m_owner = p2;
		actionProcessDead.m_deadType = p3;
		actionProcessDead.m_finalDead = p4;
		actionProcessDead.m_trigerByProcessId = p5;
		actionProcessDead.m_trigerIndex = p6;
		actionProcessDead.m_killerActorId = p7;
		actionProcessDead.m_killEffectId = p8;
		p1._0024uEC(actionProcessDead);
	}

	public static void _0024Xab(this IProcessQueue p1, BattleActorBase p2, int p3, int p4)
	{
		ActionProcessRevive actionProcessRevive = ProcessFactory._0024vab<ActionProcessRevive>(ProcessType.ProcessType_Revive);
		actionProcessRevive.m_owner = p2;
		actionProcessRevive.m_trigerByProcessId = p3;
		actionProcessRevive.m_trigerIndex = p4;
		p1._0024uEC(actionProcessRevive);
	}

	public static ActionProcess _0024yab(this IProcessQueue p1, BattleActorBase p2, DamageInfo p3, int p4, int p5)
	{
		ActionProcessOnHit actionProcessOnHit = ProcessFactory._0024vab<ActionProcessOnHit>(ProcessType.ProcessType_OnHit);
		actionProcessOnHit.m_owner = p2;
		actionProcessOnHit.m_damageInfo = p3._0024DYA();
		actionProcessOnHit.m_trigerByProcessId = p4;
		actionProcessOnHit.m_trigerIndex = p5;
		if (p3.m_sourceInfo != null && p3.m_sourceInfo.m_srcType == DamageSourceType.Buff)
		{
			BattleActorBase srcActor = p3.m_srcActor;
			if (srcActor != null)
			{
				ActorBufBase actorBufBase = srcActor._0024ihC(p3.m_sourceInfo.m_srcParam1);
				if (actorBufBase is IActorBufWithDir actorBufWithDir)
				{
					actionProcessOnHit.m_bufDir = actorBufWithDir._0024gmC();
				}
				if (actorBufBase is IActorBufWithSpecialTarget actorBufWithSpecialTarget)
				{
					BattleActorChar battleActorChar = actorBufWithSpecialTarget._0024GmC();
					actionProcessOnHit.m_skipOnHit = battleActorChar != p2;
					if (actionProcessOnHit.m_skipOnHit && battleActorChar != null && battleActorChar._0024di() && Grid2D._0024hFb(p2._0024GGC(), battleActorChar._0024GGC()))
					{
						actionProcessOnHit.m_skipOnHit = false;
					}
				}
			}
		}
		p1._0024uEC(actionProcessOnHit);
		return actionProcessOnHit;
	}

	public static void _0024Yab(this IProcessQueue p1, BattleActorBase p2)
	{
		ActionProcessShieldRestore actionProcessShieldRestore = ProcessFactory._0024vab<ActionProcessShieldRestore>(ProcessType.ProcessType_ShieldRestore);
		actionProcessShieldRestore.m_owner = p2;
		p1._0024uEC(actionProcessShieldRestore);
	}

	public static void _0024zab(this IProcessQueue p1, BattleActorBase p2, int p3 = 0, int p4 = 0)
	{
		ActionProcessShieldBroken actionProcessShieldBroken = ProcessFactory._0024vab<ActionProcessShieldBroken>(ProcessType.ProcessType_ShieldBroken);
		actionProcessShieldBroken.m_owner = p2;
		actionProcessShieldBroken.m_brokenStage = p3;
		actionProcessShieldBroken.m_hpChange = p4;
		p1._0024uEC(actionProcessShieldBroken);
	}

	public static void _0024Zab(this IProcessQueue p1, BattleActorBase p2)
	{
		ActionProcessShieldLifeTimeUpdate actionProcessShieldLifeTimeUpdate = ProcessFactory._0024vab<ActionProcessShieldLifeTimeUpdate>(ProcessType.ProcessType_ShieldLifeTimeUpdate);
		actionProcessShieldLifeTimeUpdate.m_owner = p2;
		actionProcessShieldLifeTimeUpdate.m_curShieldHp = p2._0024wGC();
		p1._0024uEC(actionProcessShieldLifeTimeUpdate);
	}

	public static void _0024aAb(this IProcessQueue p1, long p2)
	{
		ActionProcessSkillPredictBreak actionProcessSkillPredictBreak = ProcessFactory._0024vab<ActionProcessSkillPredictBreak>(ProcessType.ProcessType_SkillPredictBreak);
		actionProcessSkillPredictBreak.m_skillPredictInfoId = p2;
		p1._0024uEC(actionProcessSkillPredictBreak);
	}

	public static void _0024AAb(this IProcessQueue p1, SkillPredictInfo p2)
	{
		ActionProcessSkillPredictStart actionProcessSkillPredictStart = ProcessFactory._0024vab<ActionProcessSkillPredictStart>(ProcessType.ProcessType_SkillPredictStart);
		actionProcessSkillPredictStart.m_skillPredictInfo = p2;
		p1._0024uEC(actionProcessSkillPredictStart);
	}

	public static void _0024bAb(this IProcessQueue p1, long p2)
	{
		ActionProcessSkillPredictEnd actionProcessSkillPredictEnd = ProcessFactory._0024vab<ActionProcessSkillPredictEnd>(ProcessType.ProcessType_SkillPredictEnd);
		actionProcessSkillPredictEnd.m_skillPredictInfoId = p2;
		p1._0024uEC(actionProcessSkillPredictEnd);
	}

	public static ActionProcess _0024BAb(this IProcessQueue p1, BattleActorBase p2, HealInfo p3, int p4, int p5)
	{
		ActionProcessHeal actionProcessHeal = ProcessFactory._0024vab<ActionProcessHeal>(ProcessType.ProcessType_Heal);
		actionProcessHeal.m_owner = p2;
		actionProcessHeal.m_heal = p3.m_heal;
		actionProcessHeal.m_shieldHeal = p3.m_shieldHeal;
		actionProcessHeal.m_showHeal = p3.m_showHeal;
		actionProcessHeal.m_showShieldHeal = p3.m_showShieldHeal;
		actionProcessHeal.m_srcActorId = p3.m_srcActor._0024wgC();
		actionProcessHeal.m_trigerByProcessId = p4;
		actionProcessHeal.m_trigerIndex = p5;
		p1._0024uEC(actionProcessHeal);
		return actionProcessHeal;
	}

	public static ActionProcess _0024cAb(this IProcessQueue p1, BattleActorBase p2, Grid2D p3, bool p4, int p5, int p6, bool p7 = false)
	{
		ActionProcessPassiveMove actionProcessPassiveMove = ProcessFactory._0024vab<ActionProcessPassiveMove>(ProcessType.ProcessType_PassiveMove);
		actionProcessPassiveMove.m_owner = p2;
		actionProcessPassiveMove.m_location = p3;
		actionProcessPassiveMove.m_isFront = p4;
		actionProcessPassiveMove.m_trigerByProcessId = p5;
		actionProcessPassiveMove.m_trigerIndex = p6;
		actionProcessPassiveMove.m_hideInMoveProcess = p7;
		p1._0024uEC(actionProcessPassiveMove);
		return actionProcessPassiveMove;
	}

	public static void _0024CAb(this IProcessQueue p1, BattleActorBase p2, int p3, int p4)
	{
		ActionProcessExtraMove actionProcessExtraMove = ProcessFactory._0024vab<ActionProcessExtraMove>(ProcessType.ProcessType_ExtraMove);
		actionProcessExtraMove.m_owner = p2;
		actionProcessExtraMove.m_trigerByProcessId = p3;
		actionProcessExtraMove.m_trigerIndex = p4;
		p1._0024uEC(actionProcessExtraMove);
	}

	public static void _0024dAb(this IProcessQueue p1, BattleActorBase p2, int p3, int p4)
	{
		ActionProcessExtraAction actionProcessExtraAction = ProcessFactory._0024vab<ActionProcessExtraAction>(ProcessType.ProcessType_ExtraAction);
		actionProcessExtraAction.m_owner = p2;
		actionProcessExtraAction.m_trigerByProcessId = p3;
		actionProcessExtraAction.m_trigerIndex = p4;
		p1._0024uEC(actionProcessExtraAction);
	}

	public static void _0024DAb(this IProcessQueue p1, BattleActorBase p2, BattleActorChar p3, int p4, int p5)
	{
		ActionProcessExtraActive actionProcessExtraActive = ProcessFactory._0024vab<ActionProcessExtraActive>(ProcessType.ProcessType_ExtraActive);
		actionProcessExtraActive.m_owner = p3;
		actionProcessExtraActive.m_trigerByProcessId = p4;
		actionProcessExtraActive.m_trigerIndex = p5;
		p1._0024uEC(actionProcessExtraActive);
	}

	public static void _0024eAb(this IProcessQueue p1, BattleActorBase p2, int p3, int p4, Grid2D p5, BattleActorChar p6, Grid2D p7)
	{
		ActionProcessExchangePosition actionProcessExchangePosition = ProcessFactory._0024vab<ActionProcessExchangePosition>(ProcessType.ProcessType_ExchangePosition);
		actionProcessExchangePosition.m_owner = p2;
		actionProcessExchangePosition.m_trigerByProcessId = p3;
		actionProcessExchangePosition.m_trigerIndex = p4;
		actionProcessExchangePosition.Location = p5;
		actionProcessExchangePosition.TargetActor = p6;
		actionProcessExchangePosition.TargetActorLocation = p7;
		if (p6 != null)
		{
			actionProcessExchangePosition.CanInteraction1 = p6._0024hJC();
		}
		p1._0024uEC(actionProcessExchangePosition);
	}

	public static void _0024EAb(this IProcessQueue p1, BattleActorBase p2)
	{
		ActionProcessActionEnd actionProcessActionEnd = ProcessFactory._0024vab<ActionProcessActionEnd>(ProcessType.ProcessType_ActionEnd);
		actionProcessActionEnd.m_owner = p2;
		p1._0024uEC(actionProcessActionEnd);
	}

	public static ActionProcess _0024fAb(this IProcessQueue p1, BattleActorBase p2, Grid2D p3, bool p4, int p5, int p6)
	{
		ActionProcessTeleport actionProcessTeleport = ProcessFactory._0024vab<ActionProcessTeleport>(ProcessType.ProcessType_Teleport);
		actionProcessTeleport.m_owner = p2;
		actionProcessTeleport.m_destLocation = p3;
		actionProcessTeleport.m_trigerByProcessId = p5;
		actionProcessTeleport.m_trigerIndex = p6;
		actionProcessTeleport.m_cameraFocus = p4;
		p1._0024uEC(actionProcessTeleport);
		return actionProcessTeleport;
	}

	public static ActionProcess _0024FAb(this IProcessQueue p1, BattleActorBase p2, Grid2D p3, bool p4, int p5, int p6)
	{
		ActionProcessJump actionProcessJump = ProcessFactory._0024vab<ActionProcessJump>(ProcessType.ProcessType_Jump);
		actionProcessJump.m_owner = p2;
		actionProcessJump.m_destLocation = p3;
		actionProcessJump.m_trigerByProcessId = p5;
		actionProcessJump.m_trigerIndex = p6;
		actionProcessJump.m_cameraFocus = p4;
		p1._0024uEC(actionProcessJump);
		return actionProcessJump;
	}

	public static void _0024gAb(this IProcessQueue p1, BattleActorBase p2)
	{
		ActionProcessSceneActionBegin p3 = ProcessFactory._0024vab<ActionProcessSceneActionBegin>(ProcessType.ProcessType_SceneActionBegin);
		p1._0024uEC(p3);
	}

	public static void _0024GAb(this IProcessQueue p1)
	{
		ActionProcessSceneActionEnd p2 = ProcessFactory._0024vab<ActionProcessSceneActionEnd>(ProcessType.ProcessType_SceneActionEnd);
		p1._0024uEC(p2);
	}

	public static void _0024hAb(this IProcessQueue p1)
	{
		p1._0024uEC(ProcessFactory._0024Uab(ProcessType.ProcessType_BlockBar));
	}

	public static ActionProcessSkillHead _0024HAb(this IProcessQueue p1, BattleActorBase p2, int p3, Grid2D p4, Grid2D p5, int p6 = 0, bool p7 = false)
	{
		p1._0024hAb();
		ActionProcessSkillHead actionProcessSkillHead = ProcessFactory._0024vab<ActionProcessSkillHead>(ProcessType.ProcessType_SkillHead);
		actionProcessSkillHead.m_owner = p2;
		actionProcessSkillHead.m_skillId = p3;
		actionProcessSkillHead.m_destLocation = p4;
		actionProcessSkillHead.m_destLocation2 = p5;
		actionProcessSkillHead.m_destActorId = p6;
		actionProcessSkillHead.m_isInnerSkill = p7;
		p1._0024uEC(actionProcessSkillHead);
		p1._0024hAb();
		return actionProcessSkillHead;
	}

	public static void _0024iAb(this IProcessQueue p1, BattleActorBase p2)
	{
		p1._0024hAb();
		ActionProcessSkillTail actionProcessSkillTail = ProcessFactory._0024vab<ActionProcessSkillTail>(ProcessType.ProcessType_SkillTail);
		actionProcessSkillTail.m_owner = p2;
		p1._0024uEC(actionProcessSkillTail);
		p1._0024hAb();
	}

	public static ActionProcessInnerSkillHead _0024IAb(this IProcessQueue p1, BattleActorBase p2, int p3, int? p4)
	{
		p1._0024hAb();
		ActionProcessInnerSkillHead actionProcessInnerSkillHead = ProcessFactory._0024vab<ActionProcessInnerSkillHead>(ProcessType.ProcessType_InnerSkillHead);
		actionProcessInnerSkillHead.m_owner = p2;
		actionProcessInnerSkillHead.m_skillId = p3;
		actionProcessInnerSkillHead.m_srcBufId = p4;
		p1._0024uEC(actionProcessInnerSkillHead);
		p1._0024hAb();
		return actionProcessInnerSkillHead;
	}

	public static void _0024jAb(this IProcessQueue p1, int p2, int? p3)
	{
		p1._0024hAb();
		ActionProcessInnerSkillTail actionProcessInnerSkillTail = ProcessFactory._0024vab<ActionProcessInnerSkillTail>(ProcessType.ProcessType_InnerSkillTail);
		actionProcessInnerSkillTail.m_skillId = p2;
		actionProcessInnerSkillTail.m_srcBufId = p3;
		p1._0024uEC(actionProcessInnerSkillTail);
		p1._0024hAb();
	}

	public static ActionProcessSkillPipeLineBegin _0024JAb(this IProcessQueue p1, BattleActorBase p2)
	{
		p1._0024hAb();
		ActionProcessSkillPipeLineBegin actionProcessSkillPipeLineBegin = ProcessFactory._0024vab<ActionProcessSkillPipeLineBegin>(ProcessType.ProcessType_SkillPipelineBegin);
		actionProcessSkillPipeLineBegin.m_owner = p2;
		p1._0024uEC(actionProcessSkillPipeLineBegin);
		p1._0024hAb();
		return actionProcessSkillPipeLineBegin;
	}

	public static void _0024kAb(this IProcessQueue p1, BattleActorBase p2)
	{
		p1._0024hAb();
		ActionProcessSkillPipeLineEnd actionProcessSkillPipeLineEnd = ProcessFactory._0024vab<ActionProcessSkillPipeLineEnd>(ProcessType.ProcessType_SkillPipelineEnd);
		actionProcessSkillPipeLineEnd.m_owner = p2;
		p1._0024uEC(actionProcessSkillPipeLineEnd);
		p1._0024hAb();
	}

	public static void _0024KAb(this IProcessQueue p1, BattleActorBase p2)
	{
		p1._0024hAb();
		ActionProcessBufTriggerAroundAttackBegin actionProcessBufTriggerAroundAttackBegin = ProcessFactory._0024vab<ActionProcessBufTriggerAroundAttackBegin>(ProcessType.ProcessType_BufTriggerAroundAttackBegin);
		actionProcessBufTriggerAroundAttackBegin.m_owner = p2;
		p1._0024uEC(actionProcessBufTriggerAroundAttackBegin);
		p1._0024hAb();
	}

	public static void _0024lAb(this IProcessQueue p1, BattleActorBase p2)
	{
		p1._0024hAb();
		ActionProcessBufTriggerAroundAttackEnd actionProcessBufTriggerAroundAttackEnd = ProcessFactory._0024vab<ActionProcessBufTriggerAroundAttackEnd>(ProcessType.ProcessType_BufTriggerAroundAttackEnd);
		actionProcessBufTriggerAroundAttackEnd.m_owner = p2;
		p1._0024uEC(actionProcessBufTriggerAroundAttackEnd);
		p1._0024hAb();
	}

	public static void _0024LAb(this IProcessQueue p1)
	{
		p1._0024hAb();
		ActionProcessBufTriggerAnnounceGroupBegin p2 = ProcessFactory._0024vab<ActionProcessBufTriggerAnnounceGroupBegin>(ProcessType.ProcessType_BufTriggerAnnounceGroupBegin);
		p1._0024uEC(p2);
		p1._0024hAb();
	}

	public static void _0024mAb(this IProcessQueue p1)
	{
		p1._0024hAb();
		ActionProcessBufTriggerAnnounceGroupEnd p2 = ProcessFactory._0024vab<ActionProcessBufTriggerAnnounceGroupEnd>(ProcessType.ProcessType_BufTriggerAnnounceGroupEnd);
		p1._0024uEC(p2);
		p1._0024hAb();
	}

	public static void _0024MAb(this IProcessQueue p1, BattleActorBase p2, bool p3 = false)
	{
		p1._0024hAb();
		ActionProcessAttackBegin actionProcessAttackBegin = ProcessFactory._0024vab<ActionProcessAttackBegin>(ProcessType.ProcessType_AttackBegin);
		actionProcessAttackBegin.m_owner = p2;
		actionProcessAttackBegin.m_ignoreCastProcess = p3;
		p1._0024uEC(actionProcessAttackBegin);
		p1._0024hAb();
	}

	public static void _0024nAb(this IProcessQueue p1, BattleActorBase p2)
	{
		p1._0024hAb();
		ActionProcessAttackEnd actionProcessAttackEnd = ProcessFactory._0024vab<ActionProcessAttackEnd>(ProcessType.ProcessType_AttackEnd);
		actionProcessAttackEnd.m_owner = p2;
		p1._0024uEC(actionProcessAttackEnd);
		p1._0024hAb();
	}

	public static void _0024NAb(this IProcessQueue p1, BattleActorChar p2, Grid2D p3, bool p4 = true, int p5 = 0, bool p6 = false, int p7 = 0, int p8 = 0)
	{
		ActionProcessTurnDir actionProcessTurnDir = ProcessFactory._0024vab<ActionProcessTurnDir>(ProcessType.ProcessType_TurnDir);
		actionProcessTurnDir.m_owner = p2;
		actionProcessTurnDir.m_grid = p3;
		actionProcessTurnDir.m_isNeedTurnDirAnimation = p4;
		actionProcessTurnDir.m_duration = p5;
		actionProcessTurnDir.m_trigerByProcessId = p7;
		actionProcessTurnDir.m_trigerIndex = p8;
		actionProcessTurnDir.m_immediatelyEnd = p6;
		p1._0024uEC(actionProcessTurnDir);
	}

	public static void _0024oAb(this IProcessQueue p1, BattleActorBase p2, ProcessImmuneType p3)
	{
		ActionProcessImmune actionProcessImmune = ProcessFactory._0024vab<ActionProcessImmune>(ProcessType.ProcessType_Immune);
		actionProcessImmune.m_owner = p2;
		actionProcessImmune.m_immuneType = p3;
		p1._0024uEC(actionProcessImmune);
	}

	public static void _0024OAb(this IProcessQueue p1, BattleActorBase p2, ActorBufBase p3, int p4 = 0, int p5 = 0, bool p6 = false, bool p7 = true)
	{
		p3._0024Al(p2 as BattleActorChar);
		ActionProcessAttachBuf actionProcessAttachBuf = ProcessFactory._0024vab<ActionProcessAttachBuf>(ProcessType.ProcessType_AttachBuf);
		actionProcessAttachBuf.m_owner = p2;
		actionProcessAttachBuf.m_srcActor = p2;
		actionProcessAttachBuf.m_bufInstanceId = p3._0024WK();
		actionProcessAttachBuf.m_bufId = p3._0024wK();
		actionProcessAttachBuf.m_bufLevel = p3._0024xK();
		actionProcessAttachBuf.m_lifeTime = p3._0024Fl();
		actionProcessAttachBuf.m_trigerByProcessId = p4;
		actionProcessAttachBuf.m_trigerIndex = p5;
		actionProcessAttachBuf.m_processImm = p6;
		actionProcessAttachBuf.m_isShowInScene = p7;
		actionProcessAttachBuf.m_disabledByNoSensationBufInstanceIdList = p2._0024dI();
		p1._0024uEC(actionProcessAttachBuf);
	}

	public static void _0024pAb(this IProcessQueue p1, BattleActorBase p2, ActorBufBase p3, int p4 = 0, int p5 = 0)
	{
		ActionProcessDetachBuf actionProcessDetachBuf = ProcessFactory._0024vab<ActionProcessDetachBuf>(ProcessType.ProcessType_DetachBuf);
		actionProcessDetachBuf.m_owner = p2;
		actionProcessDetachBuf.m_bufInstanceId = p3._0024WK();
		actionProcessDetachBuf.m_bufId = p3._0024wK();
		actionProcessDetachBuf.m_trigerByProcessId = p4;
		actionProcessDetachBuf.m_trigerIndex = p5;
		actionProcessDetachBuf.m_disabledByNoSensationBufInstanceIdList = p2._0024dI();
		p1._0024uEC(actionProcessDetachBuf);
	}

	public static void _0024PAb(this IProcessQueue p1, BattleActorBase p2, ActorBufBase p3)
	{
		ActionProcessBufLevel actionProcessBufLevel = ProcessFactory._0024vab<ActionProcessBufLevel>(ProcessType.ProcessType_BuffLevel);
		actionProcessBufLevel.m_owner = p2;
		actionProcessBufLevel.m_bufInstanceId = p3._0024WK();
		actionProcessBufLevel.m_bufId = p3._0024wK();
		actionProcessBufLevel.m_bufLevel = p3._0024xK();
		actionProcessBufLevel.m_lifeTime = p3._0024Fl();
		p1._0024uEC(actionProcessBufLevel);
	}

	public static ActionProcess _0024qAb(this IProcessQueue p1, BattleActorBase p2, int p3, int p4 = 0, int p5 = 0)
	{
		ActionProcessBufTriggerAnnounce actionProcessBufTriggerAnnounce = ProcessFactory._0024vab<ActionProcessBufTriggerAnnounce>(ProcessType.ProcessType_BufTriggerAnnounce);
		actionProcessBufTriggerAnnounce.m_owner = p2;
		actionProcessBufTriggerAnnounce.m_triggerBufId = p3;
		actionProcessBufTriggerAnnounce.m_trigerByProcessId = p4;
		actionProcessBufTriggerAnnounce.m_trigerIndex = p5;
		p1._0024uEC(actionProcessBufTriggerAnnounce);
		return actionProcessBufTriggerAnnounce;
	}

	public static void _0024QAb(this IProcessQueue p1, BattleActorBase p2, BattleActorBase p3, int p4 = 0, int p5 = 0, Grid2D? p6 = null, int? p7 = null, Grid2D? p8 = null, Grid2D? p9 = null, Grid2D? p10 = null)
	{
		ActionProcessSummon actionProcessSummon = ProcessFactory._0024vab<ActionProcessSummon>(ProcessType.ProcessType_Summon);
		actionProcessSummon.m_owner = p2;
		actionProcessSummon.m_trigerByProcessId = p4;
		actionProcessSummon.m_trigerIndex = p5;
		actionProcessSummon.m_actor = p3;
		actionProcessSummon.m_faced = p6;
		actionProcessSummon.m_fadeInEffectId = p7;
		actionProcessSummon.m_fixedDir = p8;
		actionProcessSummon.m_rushStartLocation = p9;
		actionProcessSummon.m_rushTargetLocation = p10;
		actionProcessSummon.m_rushDestLocation = (p9.HasValue ? new Grid2D?(p3._0024GGC()) : ((Grid2D?)null));
		p1._0024uEC(actionProcessSummon);
	}

	public static void _0024rAb(this IProcessQueue p1, BattleCamp p2)
	{
		ActionProcessBattleCampActionStart actionProcessBattleCampActionStart = ProcessFactory._0024vab<ActionProcessBattleCampActionStart>(ProcessType.ProcessType_BattleCampActionStart);
		actionProcessBattleCampActionStart.m_battleCamp = p2;
		p1._0024uEC(actionProcessBattleCampActionStart);
	}

	public static void _0024RAb(this IProcessQueue p1, BattleTeamBase p2)
	{
		ActionProcessTeamActive actionProcessTeamActive = ProcessFactory._0024vab<ActionProcessTeamActive>(ProcessType.ProcessType_TeamActive);
		actionProcessTeamActive.m_team = p2;
		p1._0024uEC(actionProcessTeamActive);
	}

	public static void _0024sAb(this IProcessQueue p1, BattleActorChar p2, bool p3 = false)
	{
		ActionProcessDefaultActionActorActive actionProcessDefaultActionActorActive = ProcessFactory._0024vab<ActionProcessDefaultActionActorActive>(ProcessType.ProcessType_DefaultActionActorActive);
		actionProcessDefaultActionActorActive.m_actor = p2;
		actionProcessDefaultActionActorActive.m_isForce = p3;
		p1._0024uEC(actionProcessDefaultActionActorActive);
	}

	public static void _0024SAb(this IProcessQueue p1, List<ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot> p2, int p3)
	{
		ActionProcessBattleActorPropSnapshot actionProcessBattleActorPropSnapshot = ProcessFactory._0024vab<ActionProcessBattleActorPropSnapshot>(ProcessType.ProcessType_BattleActorPropSnapshot);
		actionProcessBattleActorPropSnapshot.m_actorPropSnapshots = p2;
		actionProcessBattleActorPropSnapshot.m_step = p3;
		p1._0024uEC(actionProcessBattleActorPropSnapshot);
	}

	public static void _0024tAb(this IProcessQueue p1, BattleActorBase p2, ProcessType p3)
	{
		ActionProcess actionProcess = ProcessFactory._0024Uab(p3);
		actionProcess.m_owner = p2;
		p1._0024uEC(actionProcess);
	}

	public static void _0024TAb(this IProcessQueue p1, BattleActorBase p2, BattleActorBase p3, int? p4, bool p5 = false, bool p6 = false, bool p7 = false)
	{
		ActionProcessReplace actionProcessReplace = ProcessFactory._0024vab<ActionProcessReplace>(ProcessType.ProcessType_Replace);
		actionProcessReplace.m_owner = p2;
		actionProcessReplace.m_replaceactor = p3;
		actionProcessReplace.m_fadeInEffectId = p4;
		actionProcessReplace.m_actorSnapshot.m_hp = p3?.GetCurrHp() ?? 0;
		actionProcessReplace.m_isNeedAttachBuffsInClient = p5;
		actionProcessReplace.m_playImmediatelyInSkillPipeline = p6;
		actionProcessReplace.m_skipReplacePerformance = p7;
		actionProcessReplace.m_replaceActorLocation = p3?._0024GGC() ?? Grid2D.Null;
		actionProcessReplace.m_disabledByNoSensationBufInstanceIdList = p3._0024dI();
		p1._0024uEC(actionProcessReplace);
	}

	public static void _0024uAb(this IProcessQueue p1, BattleActorBase p2, bool p3, int p4 = 0)
	{
		ActionProcessRetreat actionProcessRetreat = ProcessFactory._0024vab<ActionProcessRetreat>(ProcessType.ProcessType_Retreat);
		actionProcessRetreat.m_owner = p2;
		actionProcessRetreat.m_isHaveEffect = p3;
		actionProcessRetreat.m_effectId = p4;
		p1._0024uEC(actionProcessRetreat);
	}

	public static void _0024UAb(this IProcessQueue p1, BattleActorChar p2, int p3, int p4 = 0, int p5 = 0)
	{
		ActionProcessMetamorphosis actionProcessMetamorphosis = ProcessFactory._0024vab<ActionProcessMetamorphosis>(ProcessType.ProcessType_Metamorphosis);
		actionProcessMetamorphosis.m_owner = p2;
		actionProcessMetamorphosis.Morph = p3;
		actionProcessMetamorphosis.m_trigerByProcessId = p4;
		actionProcessMetamorphosis.m_trigerIndex = p5;
		p1._0024uEC(actionProcessMetamorphosis);
	}

	public static void _0024vAb(this IProcessQueue p1, BattleActorBase p2, int p3, int p4, bool p5 = false)
	{
		if (p5 || p2._0024Di())
		{
			int hpShieldMax = 0;
			int hpShieldCur = 0;
			if (p2 is BattleActorChar battleActorChar)
			{
				hpShieldMax = battleActorChar._0024xkC();
				hpShieldCur = battleActorChar._0024VkC();
			}
			ActionProcessHpMaxUpdate actionProcessHpMaxUpdate = ProcessFactory._0024vab<ActionProcessHpMaxUpdate>(ProcessType.ProcessType_HpMaxUpdate);
			actionProcessHpMaxUpdate.m_owner = p2;
			actionProcessHpMaxUpdate.m_hpMax = p3;
			actionProcessHpMaxUpdate.m_hpCur = p4;
			actionProcessHpMaxUpdate.m_hpShieldMax = hpShieldMax;
			actionProcessHpMaxUpdate.m_hpShieldCur = hpShieldCur;
			p1._0024uEC(actionProcessHpMaxUpdate);
		}
	}

	public static void _0024VAb(this IProcessQueue p1, BattleActorBase p2, ActorBufBase p3, ActorBufStoreValue p4)
	{
		ActionProcessActorBuffStoreValueChange actionProcessActorBuffStoreValueChange = ProcessFactory._0024vab<ActionProcessActorBuffStoreValueChange>(ProcessType.ProcessType_ActorBuffStoreValueChange);
		actionProcessActorBuffStoreValueChange.m_owner = p2;
		actionProcessActorBuffStoreValueChange.m_bufInstanceId = p3._0024WK();
		actionProcessActorBuffStoreValueChange.m_bufId = p3._0024wK();
		actionProcessActorBuffStoreValueChange.m_storeValue1 = p4.m_storeValue1;
		actionProcessActorBuffStoreValueChange.m_storeValue2 = p4.m_storeValue2;
		actionProcessActorBuffStoreValueChange.m_storeValue3 = p4.m_storeValue3;
		actionProcessActorBuffStoreValueChange.m_storeValue4 = p4.m_storeValue4;
		actionProcessActorBuffStoreValueChange.m_storeValue5 = p4.m_storeValue5;
		p1._0024uEC(actionProcessActorBuffStoreValueChange);
	}

	public static void _0024wAb(this IProcessQueue p1, List<BattleGrid> p2, List<BattleGrid> p3, List<BattleGrid> p4, bool p5, BattleGrid p6, BattleGrid p7)
	{
		if (p5)
		{
			ActionProcessPveWarFog actionProcessPveWarFog = ProcessFactory._0024vab<ActionProcessPveWarFog>(ProcessType.ProcessType_PveWarFog);
			actionProcessPveWarFog._0024sab(p2);
			actionProcessPveWarFog._0024Sab(p3);
			actionProcessPveWarFog._0024Tab(p4);
			actionProcessPveWarFog._0024uab(p4);
			actionProcessPveWarFog._0024tab();
			actionProcessPveWarFog.m_flagPveWarFog = true;
			actionProcessPveWarFog.m_actorFromPos = p6;
			actionProcessPveWarFog.m_actorToPos = p7;
			p1._0024uEC(actionProcessPveWarFog);
		}
		else
		{
			ActionProcessPveWarFog actionProcessPveWarFog2 = ProcessFactory._0024vab<ActionProcessPveWarFog>(ProcessType.ProcessType_PveWarFog);
			actionProcessPveWarFog2.m_flagPveWarFog = false;
			p1._0024uEC(actionProcessPveWarFog2);
		}
	}

	public static void _0024WAb(this IProcessQueue p1, int p2, int p3)
	{
		ActionProcessOnlyForwardBackward actionProcessOnlyForwardBackward = ProcessFactory._0024vab<ActionProcessOnlyForwardBackward>(ProcessType.ProcessType_OnlyForwardBackward);
		actionProcessOnlyForwardBackward.m_posX = p2;
		actionProcessOnlyForwardBackward.m_posY = p3;
		p1._0024uEC(actionProcessOnlyForwardBackward);
	}

	public static void _0024xAb(this IProcessQueue p1, int p2, ActorSign? p3)
	{
		ActionProcessBattleActorSignChange actionProcessBattleActorSignChange = ProcessFactory._0024vab<ActionProcessBattleActorSignChange>(ProcessType.ProcessType_BattleActorSignChange);
		actionProcessBattleActorSignChange.m_actorId = p2;
		actionProcessBattleActorSignChange.m_changeedSign = p3;
		p1._0024uEC(actionProcessBattleActorSignChange);
	}

	public static void _0024XAb(this IProcessQueue p1, BattleActorBase p2, BattleActorBase p3, bool p4, ActorBufBase p5)
	{
		ActionProcessLoopEffect actionProcessLoopEffect = ProcessFactory._0024vab<ActionProcessLoopEffect>(ProcessType.ProcessType_LoopEffect);
		actionProcessLoopEffect.m_owner = p2;
		actionProcessLoopEffect.m_srcActor = p2;
		actionProcessLoopEffect.m_bufInstanceId = p5._0024WK();
		actionProcessLoopEffect.m_bufId = p5._0024wK();
		actionProcessLoopEffect.m_tgtActor = p3;
		actionProcessLoopEffect.m_isAdd = p4;
		p1._0024uEC(actionProcessLoopEffect);
	}

	public static void _0024yAb(this IProcessQueue p1, BattleActorBase p2, int p3)
	{
		ActionProcessActionPointUpdate actionProcessActionPointUpdate = ProcessFactory._0024vab<ActionProcessActionPointUpdate>(ProcessType.ProcessType_ActionPointUpdate);
		actionProcessActionPointUpdate.m_owner = p2;
		actionProcessActionPointUpdate.m_actionPoint = p3;
		p1._0024uEC(actionProcessActionPointUpdate);
	}

	public static void _0024YAb(this IProcessQueue p1, ControllerId p2, BattleSouShenCard p3, SouShenCardSrcType p4)
	{
		ActionProcessPutCardIntoHand actionProcessPutCardIntoHand = ProcessFactory._0024vab<ActionProcessPutCardIntoHand>(ProcessType.ProcessType_PutCardIntoHand);
		actionProcessPutCardIntoHand.m_card = p3;
		actionProcessPutCardIntoHand.m_controllerId = p2;
		actionProcessPutCardIntoHand.m_src = p4;
		p1._0024uEC(actionProcessPutCardIntoHand);
	}

	public static void _0024zAb(this IProcessQueue p1, ControllerId p2, int p3, int p4)
	{
		ActionProcessCardDiscard actionProcessCardDiscard = ProcessFactory._0024vab<ActionProcessCardDiscard>(ProcessType.ProcessType_CardDiscard);
		actionProcessCardDiscard.m_cardInstanceId = p3;
		actionProcessCardDiscard.m_cardId = p4;
		actionProcessCardDiscard.m_controllerId = p2;
		p1._0024uEC(actionProcessCardDiscard);
	}

	public static void _0024ZAb(this IProcessQueue p1, ControllerId p2, CardRecord p3)
	{
		ActionProcessPlayCard actionProcessPlayCard = ProcessFactory._0024vab<ActionProcessPlayCard>(ProcessType.ProcessType_PlayCard);
		actionProcessPlayCard.m_cardInstanceId = p3.Card._0024imA();
		actionProcessPlayCard.m_cardId = p3.Card._0024hmA();
		actionProcessPlayCard.m_record = p3;
		actionProcessPlayCard.m_controllerId = p2;
		p1._0024uEC(actionProcessPlayCard);
	}

	public static void _0024abb(this IProcessQueue p1, ControllerId p2, BattleSouShenCard p3)
	{
		ActionProcessPlayCardEnd actionProcessPlayCardEnd = ProcessFactory._0024vab<ActionProcessPlayCardEnd>(ProcessType.ProcessType_PlayCardEnd);
		actionProcessPlayCardEnd.m_controllerId = p2;
		actionProcessPlayCardEnd.m_card = p3;
		p1._0024uEC(actionProcessPlayCardEnd);
	}

	public static void _0024Abb(this IProcessQueue p1, bool p2)
	{
		if (p2)
		{
			ActionProcessParallelBegin p3 = ProcessFactory._0024vab<ActionProcessParallelBegin>(ProcessType.ProcessType_ProcessParallelBegin);
			p1._0024uEC(p3);
		}
		else
		{
			ActionProcessParallelEnd p4 = ProcessFactory._0024vab<ActionProcessParallelEnd>(ProcessType.ProcessType_ProcessParallelEnd);
			p1._0024uEC(p4);
		}
	}

	public static void _0024bbb(this IProcessQueue p1, ControllerId p2, SouShenCardRemoveSrcType p3, List<BattleSouShenCard> p4)
	{
		ActionProcessHandCardRemove actionProcessHandCardRemove = ProcessFactory._0024vab<ActionProcessHandCardRemove>(ProcessType.ProcessType_HandCardRemove);
		actionProcessHandCardRemove.m_controllerId = p2;
		actionProcessHandCardRemove.m_srcType = p3;
		actionProcessHandCardRemove.m_cards.AddRange(p4);
		p1._0024uEC(actionProcessHandCardRemove);
	}

	public static void _0024Bbb(this IProcessQueue p1, ControllerId p2, BattleSouShenCard p3, int p4)
	{
		ActionProcessCardManaCostUpdate actionProcessCardManaCostUpdate = ProcessFactory._0024vab<ActionProcessCardManaCostUpdate>(ProcessType.ProcessType_CardManaCostUpdate);
		actionProcessCardManaCostUpdate.m_controllerId = p2;
		actionProcessCardManaCostUpdate.m_card = p3;
		actionProcessCardManaCostUpdate.m_cost = p4;
		p1._0024uEC(actionProcessCardManaCostUpdate);
	}

	public static void _0024cbb(this IProcessQueue p1, ControllerId p2, int p3, int p4)
	{
		ActionProcessMonsterRefinerManaUpdate actionProcessMonsterRefinerManaUpdate = ProcessFactory._0024vab<ActionProcessMonsterRefinerManaUpdate>(ProcessType.ProcessType_MonsterRefinerManaUpdate);
		actionProcessMonsterRefinerManaUpdate.m_controllerId = p2;
		actionProcessMonsterRefinerManaUpdate.m_curMana = p3;
		actionProcessMonsterRefinerManaUpdate.m_maxMana = p4;
		p1._0024uEC(actionProcessMonsterRefinerManaUpdate);
	}

	public static void _0024Cbb(this IProcessQueue p1, ControllerId p2, CardRecord p3)
	{
		ActionProcessMonsterRefinerUseSpell actionProcessMonsterRefinerUseSpell = ProcessFactory._0024vab<ActionProcessMonsterRefinerUseSpell>(ProcessType.ProcessType_MonsterRefinerUseSpell);
		actionProcessMonsterRefinerUseSpell.m_controllerId = p2;
		actionProcessMonsterRefinerUseSpell.m_record = p3;
		p1._0024uEC(actionProcessMonsterRefinerUseSpell);
	}

	public static void _0024dbb(this IProcessQueue p1, ControllerId p2)
	{
		ActionProcessMonsterRefinerUseSpellEnd actionProcessMonsterRefinerUseSpellEnd = ProcessFactory._0024vab<ActionProcessMonsterRefinerUseSpellEnd>(ProcessType.ProcessType_MonsterRefinerUseSpellEnd);
		actionProcessMonsterRefinerUseSpellEnd.m_controllerId = p2;
		p1._0024uEC(actionProcessMonsterRefinerUseSpellEnd);
	}

	public static void _0024Dbb(this IProcessQueue p1, ControllerId p2, IEnumerable<BattleSouShenCard> p3)
	{
		ActionProcessPutCardIntoLib actionProcessPutCardIntoLib = ProcessFactory._0024vab<ActionProcessPutCardIntoLib>(ProcessType.ProcessType_PutCardIntoLib);
		actionProcessPutCardIntoLib.m_controllerId = p2;
		actionProcessPutCardIntoLib.m_cards.AddRange(p3);
		p1._0024uEC(actionProcessPutCardIntoLib);
	}

	public static void _0024ebb(this IProcessQueue p1, ControllerId p2, IEnumerable<int> p3)
	{
		ActionProcessPutHandCardIntoLib actionProcessPutHandCardIntoLib = ProcessFactory._0024vab<ActionProcessPutHandCardIntoLib>(ProcessType.ProcessType_PutHandCardIntoLib);
		actionProcessPutHandCardIntoLib.m_controllerId = p2;
		actionProcessPutHandCardIntoLib.m_cardInsIds.AddRange(p3);
		p1._0024uEC(actionProcessPutHandCardIntoLib);
	}

	public static void _0024Ebb(this IProcessQueue p1, ControllerId p2, IEnumerable<BattleSouShenCard> p3, IEnumerable<BattleSouShenCard> p4)
	{
		ActionProcessBatchReplaceHandCard actionProcessBatchReplaceHandCard = ProcessFactory._0024vab<ActionProcessBatchReplaceHandCard>(ProcessType.ProcessType_BatchReplaceHandCard);
		actionProcessBatchReplaceHandCard.m_controllerId = p2;
		actionProcessBatchReplaceHandCard.m_removedCards.AddRange(p3);
		actionProcessBatchReplaceHandCard.m_addedCards.AddRange(p4);
		p1._0024uEC(actionProcessBatchReplaceHandCard);
	}

	public static void _0024fbb(this IProcessQueue p1, ControllerId p2, DiscoverTargetType p3, List<int> p4, int p5)
	{
		ActionProcessCardDiscover actionProcessCardDiscover = ProcessFactory._0024vab<ActionProcessCardDiscover>(ProcessType.ProcessType_CardDiscover);
		actionProcessCardDiscover.m_controllerId = p2;
		actionProcessCardDiscover.m_targetType = p3;
		if (p4 != null)
		{
			actionProcessCardDiscover.m_candidateCardIdList.AddRange(p4);
		}
		actionProcessCardDiscover.m_selectCardId = p5;
		p1._0024uEC(actionProcessCardDiscover);
	}

	public static void _0024Fbb(this IProcessQueue p1, ControllerId p2, int p3)
	{
		ActionProcessDamageToMonsterRefiner actionProcessDamageToMonsterRefiner = ProcessFactory._0024vab<ActionProcessDamageToMonsterRefiner>(ProcessType.ProcessType_DamageToMonsterRefiner);
		actionProcessDamageToMonsterRefiner.m_controllerId = p2;
		actionProcessDamageToMonsterRefiner.m_effectId = p3;
		p1._0024uEC(actionProcessDamageToMonsterRefiner);
	}

	public static void _0024gbb(this IProcessQueue p1, int p2, int p3, int p4, float p5 = 0f)
	{
		ActionProcessProjectile actionProcessProjectile = ProcessFactory._0024vab<ActionProcessProjectile>(ProcessType.ProcessType_Projectile);
		actionProcessProjectile.m_sourceActorId = p2;
		actionProcessProjectile.m_targetActorId = p3;
		actionProcessProjectile.m_flyObjectId = p4;
		actionProcessProjectile.m_delayTime = p5;
		p1._0024uEC(actionProcessProjectile);
	}

	public static void _0024Gbb(this IProcessQueue p1, ControllerId p2, int p3)
	{
		ActionProcessSouShenFatigueDamage actionProcessSouShenFatigueDamage = ProcessFactory._0024vab<ActionProcessSouShenFatigueDamage>(ProcessType.ProcessType_SouShen_FatigueDamage);
		actionProcessSouShenFatigueDamage.m_controllerId = p2;
		actionProcessSouShenFatigueDamage.m_factor = p3;
		p1._0024uEC(actionProcessSouShenFatigueDamage);
	}

	public static void _0024hbb(this IProcessQueue p1, int p2, int p3, bool p4 = false)
	{
		ActionProcessPlayDrama actionProcessPlayDrama = ProcessFactory._0024vab<ActionProcessPlayDrama>(ProcessType.ProcessType_PlayDrama);
		actionProcessPlayDrama.m_actorId = p2;
		actionProcessPlayDrama.m_dramaId = p3;
		actionProcessPlayDrama.m_isWithMove = p4;
		p1._0024uEC(actionProcessPlayDrama);
	}

	public static void _0024Hbb(this IProcessQueue p1, int p2)
	{
		ActionProcessInMainBattleScene p3 = ProcessFactory._0024vab<ActionProcessInMainBattleScene>(ProcessType.ProcessType_ProcessInMainBattleScene);
		p1._0024uEC(p3);
	}

	public static void _0024ibb(this IProcessQueue p1, int p2, int p3)
	{
		ActionProcessChangeMap actionProcessChangeMap = ProcessFactory._0024vab<ActionProcessChangeMap>(ProcessType.ProcessType_ChangeMap);
		actionProcessChangeMap.m_mapResIndex = p2;
		actionProcessChangeMap.m_mapResId = p3;
		p1._0024uEC(actionProcessChangeMap);
	}

	public static void _0024Ibb(this IProcessQueue p1, int p2, int p3, int p4)
	{
		ActionProcessChangeMoralePoint actionProcessChangeMoralePoint = ProcessFactory._0024vab<ActionProcessChangeMoralePoint>(ProcessType.ProcessType_ChangeMoralePoint);
		actionProcessChangeMoralePoint.m_oldValue = p2;
		actionProcessChangeMoralePoint.m_newValue = p3;
		actionProcessChangeMoralePoint.m_delta = p4;
		p1._0024uEC(actionProcessChangeMoralePoint);
	}

	public static void _0024jbb(this IProcessQueue p1, int p2)
	{
		ActionProcessSupplyCountUpdate actionProcessSupplyCountUpdate = ProcessFactory._0024vab<ActionProcessSupplyCountUpdate>(ProcessType.ProcessType_SupplyCountUpdate);
		actionProcessSupplyCountUpdate.m_supplyCount = p2;
		p1._0024uEC(actionProcessSupplyCountUpdate);
	}

	public static void _0024Jbb(this IProcessQueue p1, int p2, int p3)
	{
		ActionProcessChangeMoraleBar actionProcessChangeMoraleBar = ProcessFactory._0024vab<ActionProcessChangeMoraleBar>(ProcessType.ProcessType_ChangeMoraleBar);
		actionProcessChangeMoraleBar.m_moralConfId = p2;
		actionProcessChangeMoraleBar.m_value = p3;
		p1._0024uEC(actionProcessChangeMoraleBar);
	}

	public static void _0024kbb(this IProcessQueue p1, bool p2)
	{
		ActionProcessShowExtraHpBarEfx actionProcessShowExtraHpBarEfx = ProcessFactory._0024vab<ActionProcessShowExtraHpBarEfx>(ProcessType.ProcessType_ShowExtraHpBarEfx);
		actionProcessShowExtraHpBarEfx.m_isShow = p2;
		p1._0024uEC(actionProcessShowExtraHpBarEfx);
	}

	public static void _0024Kbb(this IProcessQueue p1, BattleActorBase p2, int p3, int p4)
	{
		ActionProcessExtraHpBarMaxUpdate actionProcessExtraHpBarMaxUpdate = ProcessFactory._0024vab<ActionProcessExtraHpBarMaxUpdate>(ProcessType.ProcessType_ExtraHpBarMaxUpdate);
		actionProcessExtraHpBarMaxUpdate.m_owner = p2;
		actionProcessExtraHpBarMaxUpdate.m_hpMax = p3;
		actionProcessExtraHpBarMaxUpdate.m_hpCur = p4;
		p1._0024uEC(actionProcessExtraHpBarMaxUpdate);
	}

	public static void _0024lbb(this IProcessQueue p1, int p2, bool p3)
	{
		ActionProcessShowExtraHpBarExtraSkill actionProcessShowExtraHpBarExtraSkill = ProcessFactory._0024vab<ActionProcessShowExtraHpBarExtraSkill>(ProcessType.ProcessType_ShowExtraHpBarExtraSkill);
		actionProcessShowExtraHpBarExtraSkill.m_skillId = p2;
		actionProcessShowExtraHpBarExtraSkill.m_isShow = p3;
		p1._0024uEC(actionProcessShowExtraHpBarExtraSkill);
	}

	public static void _0024Lbb(this IProcessQueue p1, int p2, bool p3, int p4, bool p5)
	{
		ActionProcessPlayVideo actionProcessPlayVideo = ProcessFactory._0024vab<ActionProcessPlayVideo>(ProcessType.ProcessType_PlayVideo);
		actionProcessPlayVideo.m_videoId = p2;
		actionProcessPlayVideo.m_isClose = p3;
		actionProcessPlayVideo.m_immEndEvent = p4;
		actionProcessPlayVideo.m_canSkip = p5;
		p1._0024uEC(actionProcessPlayVideo);
	}

	public static void _0024mbb(this IProcessQueue p1, Grid2D p2, Grid2D p3, BattleActorBase p4, ActorSkillBase p5, List<BattleGridInfo4Attack> p6)
	{
		ActionProcessClickPos actionProcessClickPos = ProcessFactory._0024vab<ActionProcessClickPos>(ProcessType.ProcessType_ClickPos);
		actionProcessClickPos.m_pos = p2;
		actionProcessClickPos.m_originPos = p3;
		actionProcessClickPos.m_owner = p4;
		actionProcessClickPos.m_skill = p5;
		actionProcessClickPos.m_skillAttackableGrid.AddRange(p6);
		p1._0024uEC(actionProcessClickPos);
	}

	public static void _0024Mbb(this IProcessQueue p1, int p2, int p3)
	{
		ActionProcessPopup actionProcessPopup = ProcessFactory._0024vab<ActionProcessPopup>(ProcessType.ProcessType_Popup);
		actionProcessPopup.m_popupType = p2;
		actionProcessPopup.m_popupId = p3;
		p1._0024uEC(actionProcessPopup);
	}

	public static void _0024nbb(this IProcessQueue p1, int p2, int p3, bool p4, Grid2D p5, bool p6)
	{
		ActionProcessGetKillExp actionProcessGetKillExp = ProcessFactory._0024vab<ActionProcessGetKillExp>(ProcessType.ProcessType_GetKillExp);
		actionProcessGetKillExp.m_exp = p2;
		actionProcessGetKillExp.m_score = p3;
		actionProcessGetKillExp.m_isUpgrade = p4;
		actionProcessGetKillExp.m_location = p5;
		actionProcessGetKillExp.m_isFlush = p6;
		p1._0024uEC(actionProcessGetKillExp);
	}

	public static void _0024Nbb(this IProcessQueue p1, int p2, bool p3)
	{
		ActionProcessStartNextWave actionProcessStartNextWave = ProcessFactory._0024vab<ActionProcessStartNextWave>(ProcessType.ProcessType_StartNextWave);
		actionProcessStartNextWave.m_wave = p2;
		actionProcessStartNextWave.m_isBoss = p3;
		p1._0024uEC(actionProcessStartNextWave);
	}

	public static void _0024obb(this IProcessQueue p1, int p2, bool p3, List<int> p4)
	{
		p1._0024hAb();
		ActionProcessSelectBuff actionProcessSelectBuff = ProcessFactory._0024vab<ActionProcessSelectBuff>(ProcessType.ProcessType_SelectBuff);
		actionProcessSelectBuff.m_level = p2;
		actionProcessSelectBuff.m_isLevelUp = p3;
		actionProcessSelectBuff.m_bufList.AddRange(p4);
		p1._0024uEC(actionProcessSelectBuff);
		p1._0024hAb();
	}

	public static void _0024Obb(this IProcessQueue p1, BattleActorBase p2)
	{
		ActionProcessChangeTeam actionProcessChangeTeam = ProcessFactory._0024vab<ActionProcessChangeTeam>(ProcessType.ProcessType_ChangeTeam);
		actionProcessChangeTeam.m_owner = p2;
		p1._0024uEC(actionProcessChangeTeam);
	}

	public static void _0024pbb(this IProcessQueue p1, BattleActorBase p2, int p3, int p4, BattleGrid p5 = null, Grid2D? p6 = null)
	{
		ActionProcessActorEffect actionProcessActorEffect = ProcessFactory._0024vab<ActionProcessActorEffect>(ProcessType.ProcessType_ActorEffect);
		actionProcessActorEffect.m_owner = p2;
		actionProcessActorEffect.m_effectId = p3;
		actionProcessActorEffect.m_effectInstance = p4;
		actionProcessActorEffect.m_battleGrid = p5;
		actionProcessActorEffect.m_dir = p6.GetValueOrDefault(Grid2D.Null);
		p1._0024uEC(actionProcessActorEffect);
	}

	public static void _0024Pbb(this IProcessQueue p1, Grid2D p2, int p3, int p4, float p5 = 0f)
	{
		ActionProcessTerrainEffect actionProcessTerrainEffect = ProcessFactory._0024vab<ActionProcessTerrainEffect>(ProcessType.ProcessType_TerrainEffect);
		actionProcessTerrainEffect.m_effectId = p3;
		actionProcessTerrainEffect.m_effectInstance = p4;
		actionProcessTerrainEffect.m_locations = new List<GridPosition> { p2._0024zH() };
		actionProcessTerrainEffect.m_delayEndTime = p5;
		p1._0024uEC(actionProcessTerrainEffect);
	}

	public static void _0024qbb(this IProcessQueue p1, List<SixXuanXuTalismanRateInfo> p2, int p3, int p4)
	{
		if (p2 == null || p2.Count == 0)
		{
			return;
		}
		ActionProcessSixXuanXuTalismanShow actionProcessSixXuanXuTalismanShow = ProcessFactory._0024vab<ActionProcessSixXuanXuTalismanShow>(ProcessType.ProcessType_SixXuanXuTalismanShow);
		actionProcessSixXuanXuTalismanShow.m_baseDamageRate = p3;
		actionProcessSixXuanXuTalismanShow.m_finalDamageRate = p4;
		foreach (SixXuanXuTalismanRateInfo item in p2)
		{
			if (item != null)
			{
				actionProcessSixXuanXuTalismanShow.m_talismanRateInfoList.Add(new SixXuanXuTalismanRateInfo(item.m_talismanId, item.m_modifyDamageRate));
			}
		}
		p1._0024uEC(actionProcessSixXuanXuTalismanShow);
	}

	public static void _0024Qbb(this IProcessQueue p1, int p2, int p3, bool p4)
	{
		if (p1 != null && p2 > 0)
		{
			ActionProcessSixXuanXuTalismanTask actionProcessSixXuanXuTalismanTask = ProcessFactory._0024vab<ActionProcessSixXuanXuTalismanTask>(ProcessType.ProcessType_SixXuanXuTalismanTask);
			actionProcessSixXuanXuTalismanTask.m_talismanId = p2;
			actionProcessSixXuanXuTalismanTask.m_currentProgress = p3;
			actionProcessSixXuanXuTalismanTask.m_isCompleted = p4;
			p1._0024uEC(actionProcessSixXuanXuTalismanTask);
		}
	}

	public static void _0024rbb(this IProcessQueue p1, int p2, int p3, int p4 = -1)
	{
		ActionProcessRiderShiChange actionProcessRiderShiChange = ProcessFactory._0024vab<ActionProcessRiderShiChange>(ProcessType.ProcessType_RiderShiChange);
		actionProcessRiderShiChange.m_actorId = p2;
		actionProcessRiderShiChange.m_riderShiChangeValue = p3;
		actionProcessRiderShiChange.m_riderShiTotalValue = p4;
		p1._0024uEC(actionProcessRiderShiChange);
	}
}
