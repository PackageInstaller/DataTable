using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Battle.Process;

namespace BlackJack.ProjectU.Common;

public static class ProcessPushHelper
{
	public static void _0024qZA(this IProcessQueue _1, BattleActorBase _1, float _1 = 0f)
	{
		ActionProcessWait actionProcessWait = ProcessFactory._0024pZA<ActionProcessWait>(ProcessType.ProcessType_Wait);
		actionProcessWait.m_owner = _1;
		actionProcessWait.m_duration = _1;
		_1._0024dZc(actionProcessWait);
	}

	public static void _0024QZA(this IProcessQueue _1, BattleActorBase _1, Grid2D _1)
	{
		ActionProcessResetPose actionProcessResetPose = ProcessFactory._0024pZA<ActionProcessResetPose>(ProcessType.ProcessType_ResetPose);
		actionProcessResetPose.m_owner = _1;
		actionProcessResetPose.m_trigerByProcessId = 0;
		actionProcessResetPose.Location = _1;
		_1._0024dZc(actionProcessResetPose);
	}

	public static void _0024rZA(this IProcessQueue _1, BattleActorBase _1, DeadType _1, bool _1, int _1, int _1, int _1 = 0, int _1 = 0)
	{
		ActionProcessDead actionProcessDead = ProcessFactory._0024pZA<ActionProcessDead>(ProcessType.ProcessType_Dead);
		actionProcessDead.m_owner = _1;
		actionProcessDead.m_deadType = _1;
		actionProcessDead.m_finalDead = _1;
		actionProcessDead.m_trigerByProcessId = _1;
		actionProcessDead.m_trigerIndex = _1;
		actionProcessDead.m_killerActorId = _1;
		actionProcessDead.m_killEffectId = _1;
		_1._0024dZc(actionProcessDead);
	}

	public static void _0024RZA(this IProcessQueue _1, BattleActorBase _1, int _1, int _1)
	{
		ActionProcessRevive actionProcessRevive = ProcessFactory._0024pZA<ActionProcessRevive>(ProcessType.ProcessType_Revive);
		actionProcessRevive.m_owner = _1;
		actionProcessRevive.m_trigerByProcessId = _1;
		actionProcessRevive.m_trigerIndex = _1;
		_1._0024dZc(actionProcessRevive);
	}

	public static ActionProcess _0024sZA(this IProcessQueue _1, BattleActorBase _1, DamageInfo _1, int _1, int _1)
	{
		ActionProcessOnHit actionProcessOnHit = ProcessFactory._0024pZA<ActionProcessOnHit>(ProcessType.ProcessType_OnHit);
		actionProcessOnHit.m_owner = _1;
		actionProcessOnHit.m_damageInfo = _1._0024iyA();
		actionProcessOnHit.m_trigerByProcessId = _1;
		actionProcessOnHit.m_trigerIndex = _1;
		if (_1.m_sourceInfo != null && _1.m_sourceInfo.m_srcType == DamageSourceType.Buff)
		{
			BattleActorBase srcActor = _1.m_srcActor;
			if (srcActor != null)
			{
				ActorBufBase actorBufBase = srcActor._0024QBC(_1.m_sourceInfo.m_srcParam1);
				if (actorBufBase is IActorBufWithDir actorBufWithDir)
				{
					actionProcessOnHit.m_bufDir = actorBufWithDir._0024mGC();
				}
				if (actorBufBase is IActorBufWithSpecialTarget actorBufWithSpecialTarget)
				{
					BattleActorChar battleActorChar = actorBufWithSpecialTarget._0024MGC();
					actionProcessOnHit.m_skipOnHit = battleActorChar != _1;
					if (actionProcessOnHit.m_skipOnHit && battleActorChar != null && battleActorChar._0024Ci() && Grid2D._0024ZEb(_1._0024pbC(), battleActorChar._0024pbC()))
					{
						actionProcessOnHit.m_skipOnHit = false;
					}
				}
			}
		}
		_1._0024dZc(actionProcessOnHit);
		return actionProcessOnHit;
	}

	public static void _0024SZA(this IProcessQueue _1, BattleActorBase _1)
	{
		ActionProcessShieldRestore actionProcessShieldRestore = ProcessFactory._0024pZA<ActionProcessShieldRestore>(ProcessType.ProcessType_ShieldRestore);
		actionProcessShieldRestore.m_owner = _1;
		_1._0024dZc(actionProcessShieldRestore);
	}

	public static void _0024tZA(this IProcessQueue _1, BattleActorBase _1, int _1 = 0, int _1 = 0)
	{
		ActionProcessShieldBroken actionProcessShieldBroken = ProcessFactory._0024pZA<ActionProcessShieldBroken>(ProcessType.ProcessType_ShieldBroken);
		actionProcessShieldBroken.m_owner = _1;
		actionProcessShieldBroken.m_brokenStage = _1;
		actionProcessShieldBroken.m_hpChange = _1;
		_1._0024dZc(actionProcessShieldBroken);
	}

	public static void _0024TZA(this IProcessQueue _1, BattleActorBase _1)
	{
		ActionProcessShieldLifeTimeUpdate actionProcessShieldLifeTimeUpdate = ProcessFactory._0024pZA<ActionProcessShieldLifeTimeUpdate>(ProcessType.ProcessType_ShieldLifeTimeUpdate);
		actionProcessShieldLifeTimeUpdate.m_owner = _1;
		actionProcessShieldLifeTimeUpdate.m_curShieldHp = _1._0024EBC();
		_1._0024dZc(actionProcessShieldLifeTimeUpdate);
	}

	public static void _0024uZA(this IProcessQueue _1, long _1)
	{
		ActionProcessSkillPredictBreak actionProcessSkillPredictBreak = ProcessFactory._0024pZA<ActionProcessSkillPredictBreak>(ProcessType.ProcessType_SkillPredictBreak);
		actionProcessSkillPredictBreak.m_skillPredictInfoId = _1;
		_1._0024dZc(actionProcessSkillPredictBreak);
	}

	public static void _0024UZA(this IProcessQueue _1, SkillPredictInfo _1)
	{
		ActionProcessSkillPredictStart actionProcessSkillPredictStart = ProcessFactory._0024pZA<ActionProcessSkillPredictStart>(ProcessType.ProcessType_SkillPredictStart);
		actionProcessSkillPredictStart.m_skillPredictInfo = _1;
		_1._0024dZc(actionProcessSkillPredictStart);
	}

	public static void _0024vZA(this IProcessQueue _1, long _1)
	{
		ActionProcessSkillPredictEnd actionProcessSkillPredictEnd = ProcessFactory._0024pZA<ActionProcessSkillPredictEnd>(ProcessType.ProcessType_SkillPredictEnd);
		actionProcessSkillPredictEnd.m_skillPredictInfoId = _1;
		_1._0024dZc(actionProcessSkillPredictEnd);
	}

	public static ActionProcess _0024VZA(this IProcessQueue _1, BattleActorBase _1, HealInfo _1, int _1, int _1)
	{
		ActionProcessHeal actionProcessHeal = ProcessFactory._0024pZA<ActionProcessHeal>(ProcessType.ProcessType_Heal);
		actionProcessHeal.m_owner = _1;
		actionProcessHeal.m_heal = _1.m_heal;
		actionProcessHeal.m_shieldHeal = _1.m_shieldHeal;
		actionProcessHeal.m_showHeal = _1.m_showHeal;
		actionProcessHeal.m_showShieldHeal = _1.m_showShieldHeal;
		actionProcessHeal.m_srcActorId = _1.m_srcActor._0024EbC();
		actionProcessHeal.m_trigerByProcessId = _1;
		actionProcessHeal.m_trigerIndex = _1;
		_1._0024dZc(actionProcessHeal);
		return actionProcessHeal;
	}

	public static ActionProcess _0024wZA(this IProcessQueue _1, BattleActorBase _1, Grid2D _1, bool _1, int _1, int _1, bool _1 = false)
	{
		ActionProcessPassiveMove actionProcessPassiveMove = ProcessFactory._0024pZA<ActionProcessPassiveMove>(ProcessType.ProcessType_PassiveMove);
		actionProcessPassiveMove.m_owner = _1;
		actionProcessPassiveMove.m_location = _1;
		actionProcessPassiveMove.m_isFront = _1;
		actionProcessPassiveMove.m_trigerByProcessId = _1;
		actionProcessPassiveMove.m_trigerIndex = _1;
		actionProcessPassiveMove.m_hideInMoveProcess = _1;
		_1._0024dZc(actionProcessPassiveMove);
		return actionProcessPassiveMove;
	}

	public static void _0024WZA(this IProcessQueue _1, BattleActorBase _1, int _1, int _1)
	{
		ActionProcessExtraMove actionProcessExtraMove = ProcessFactory._0024pZA<ActionProcessExtraMove>(ProcessType.ProcessType_ExtraMove);
		actionProcessExtraMove.m_owner = _1;
		actionProcessExtraMove.m_trigerByProcessId = _1;
		actionProcessExtraMove.m_trigerIndex = _1;
		_1._0024dZc(actionProcessExtraMove);
	}

	public static void _0024xZA(this IProcessQueue _1, BattleActorBase _1, int _1, int _1)
	{
		ActionProcessExtraAction actionProcessExtraAction = ProcessFactory._0024pZA<ActionProcessExtraAction>(ProcessType.ProcessType_ExtraAction);
		actionProcessExtraAction.m_owner = _1;
		actionProcessExtraAction.m_trigerByProcessId = _1;
		actionProcessExtraAction.m_trigerIndex = _1;
		_1._0024dZc(actionProcessExtraAction);
	}

	public static void _0024XZA(this IProcessQueue _1, BattleActorBase _1, BattleActorChar _1, int _1, int _1)
	{
		ActionProcessExtraActive actionProcessExtraActive = ProcessFactory._0024pZA<ActionProcessExtraActive>(ProcessType.ProcessType_ExtraActive);
		actionProcessExtraActive.m_owner = _1;
		actionProcessExtraActive.m_trigerByProcessId = _1;
		actionProcessExtraActive.m_trigerIndex = _1;
		_1._0024dZc(actionProcessExtraActive);
	}

	public static void _0024yZA(this IProcessQueue _1, BattleActorBase _1, int _1, int _1, Grid2D _1, BattleActorChar _1, Grid2D _1)
	{
		ActionProcessExchangePosition actionProcessExchangePosition = ProcessFactory._0024pZA<ActionProcessExchangePosition>(ProcessType.ProcessType_ExchangePosition);
		actionProcessExchangePosition.m_owner = _1;
		actionProcessExchangePosition.m_trigerByProcessId = _1;
		actionProcessExchangePosition.m_trigerIndex = _1;
		actionProcessExchangePosition.Location = _1;
		actionProcessExchangePosition.TargetActor = _1;
		actionProcessExchangePosition.TargetActorLocation = _1;
		if (_1 != null)
		{
			actionProcessExchangePosition.CanInteraction1 = _1._0024PeC();
		}
		_1._0024dZc(actionProcessExchangePosition);
	}

	public static void _0024YZA(this IProcessQueue _1, BattleActorBase _1)
	{
		ActionProcessActionEnd actionProcessActionEnd = ProcessFactory._0024pZA<ActionProcessActionEnd>(ProcessType.ProcessType_ActionEnd);
		actionProcessActionEnd.m_owner = _1;
		_1._0024dZc(actionProcessActionEnd);
	}

	public static ActionProcess _0024zZA(this IProcessQueue _1, BattleActorBase _1, Grid2D _1, bool _1, int _1, int _1)
	{
		ActionProcessTeleport actionProcessTeleport = ProcessFactory._0024pZA<ActionProcessTeleport>(ProcessType.ProcessType_Teleport);
		actionProcessTeleport.m_owner = _1;
		actionProcessTeleport.m_destLocation = _1;
		actionProcessTeleport.m_trigerByProcessId = _1;
		actionProcessTeleport.m_trigerIndex = _1;
		actionProcessTeleport.m_cameraFocus = _1;
		_1._0024dZc(actionProcessTeleport);
		return actionProcessTeleport;
	}

	public static ActionProcess _0024ZZA(this IProcessQueue _1, BattleActorBase _1, Grid2D _1, bool _1, int _1, int _1)
	{
		ActionProcessJump actionProcessJump = ProcessFactory._0024pZA<ActionProcessJump>(ProcessType.ProcessType_Jump);
		actionProcessJump.m_owner = _1;
		actionProcessJump.m_destLocation = _1;
		actionProcessJump.m_trigerByProcessId = _1;
		actionProcessJump.m_trigerIndex = _1;
		actionProcessJump.m_cameraFocus = _1;
		_1._0024dZc(actionProcessJump);
		return actionProcessJump;
	}

	public static void _0024aab(this IProcessQueue _1, BattleActorBase _1)
	{
		ActionProcessSceneActionBegin actionProcessSceneActionBegin = ProcessFactory._0024pZA<ActionProcessSceneActionBegin>(ProcessType.ProcessType_SceneActionBegin);
		_1._0024dZc(actionProcessSceneActionBegin);
	}

	public static void _0024Aab(this IProcessQueue _1)
	{
		ActionProcessSceneActionEnd actionProcessSceneActionEnd = ProcessFactory._0024pZA<ActionProcessSceneActionEnd>(ProcessType.ProcessType_SceneActionEnd);
		_1._0024dZc(actionProcessSceneActionEnd);
	}

	public static void _0024bab(this IProcessQueue _1)
	{
		_1._0024dZc(ProcessFactory._0024OZA(ProcessType.ProcessType_BlockBar));
	}

	public static ActionProcessSkillHead _0024Bab(this IProcessQueue _1, BattleActorBase _1, int _1, Grid2D _1, Grid2D _1, int _1 = 0, bool _1 = false)
	{
		_1._0024bab();
		ActionProcessSkillHead actionProcessSkillHead = ProcessFactory._0024pZA<ActionProcessSkillHead>(ProcessType.ProcessType_SkillHead);
		actionProcessSkillHead.m_owner = _1;
		actionProcessSkillHead.m_skillId = _1;
		actionProcessSkillHead.m_destLocation = _1;
		actionProcessSkillHead.m_destLocation2 = _1;
		actionProcessSkillHead.m_destActorId = _1;
		actionProcessSkillHead.m_isInnerSkill = _1;
		_1._0024dZc(actionProcessSkillHead);
		_1._0024bab();
		return actionProcessSkillHead;
	}

	public static void _0024cab(this IProcessQueue _1, BattleActorBase _1)
	{
		_1._0024bab();
		ActionProcessSkillTail actionProcessSkillTail = ProcessFactory._0024pZA<ActionProcessSkillTail>(ProcessType.ProcessType_SkillTail);
		actionProcessSkillTail.m_owner = _1;
		_1._0024dZc(actionProcessSkillTail);
		_1._0024bab();
	}

	public static ActionProcessInnerSkillHead _0024Cab(this IProcessQueue _1, BattleActorBase _1, int _1, int? _1)
	{
		_1._0024bab();
		ActionProcessInnerSkillHead actionProcessInnerSkillHead = ProcessFactory._0024pZA<ActionProcessInnerSkillHead>(ProcessType.ProcessType_InnerSkillHead);
		actionProcessInnerSkillHead.m_owner = _1;
		actionProcessInnerSkillHead.m_skillId = _1;
		actionProcessInnerSkillHead.m_srcBufId = _1;
		_1._0024dZc(actionProcessInnerSkillHead);
		_1._0024bab();
		return actionProcessInnerSkillHead;
	}

	public static void _0024dab(this IProcessQueue _1, int _1, int? _1)
	{
		_1._0024bab();
		ActionProcessInnerSkillTail actionProcessInnerSkillTail = ProcessFactory._0024pZA<ActionProcessInnerSkillTail>(ProcessType.ProcessType_InnerSkillTail);
		actionProcessInnerSkillTail.m_skillId = _1;
		actionProcessInnerSkillTail.m_srcBufId = _1;
		_1._0024dZc(actionProcessInnerSkillTail);
		_1._0024bab();
	}

	public static ActionProcessSkillPipeLineBegin _0024Dab(this IProcessQueue _1, BattleActorBase _1)
	{
		_1._0024bab();
		ActionProcessSkillPipeLineBegin actionProcessSkillPipeLineBegin = ProcessFactory._0024pZA<ActionProcessSkillPipeLineBegin>(ProcessType.ProcessType_SkillPipelineBegin);
		actionProcessSkillPipeLineBegin.m_owner = _1;
		_1._0024dZc(actionProcessSkillPipeLineBegin);
		_1._0024bab();
		return actionProcessSkillPipeLineBegin;
	}

	public static void _0024eab(this IProcessQueue _1, BattleActorBase _1)
	{
		_1._0024bab();
		ActionProcessSkillPipeLineEnd actionProcessSkillPipeLineEnd = ProcessFactory._0024pZA<ActionProcessSkillPipeLineEnd>(ProcessType.ProcessType_SkillPipelineEnd);
		actionProcessSkillPipeLineEnd.m_owner = _1;
		_1._0024dZc(actionProcessSkillPipeLineEnd);
		_1._0024bab();
	}

	public static void _0024Eab(this IProcessQueue _1, BattleActorBase _1)
	{
		_1._0024bab();
		ActionProcessBufTriggerAroundAttackBegin actionProcessBufTriggerAroundAttackBegin = ProcessFactory._0024pZA<ActionProcessBufTriggerAroundAttackBegin>(ProcessType.ProcessType_BufTriggerAroundAttackBegin);
		actionProcessBufTriggerAroundAttackBegin.m_owner = _1;
		_1._0024dZc(actionProcessBufTriggerAroundAttackBegin);
		_1._0024bab();
	}

	public static void _0024fab(this IProcessQueue _1, BattleActorBase _1)
	{
		_1._0024bab();
		ActionProcessBufTriggerAroundAttackEnd actionProcessBufTriggerAroundAttackEnd = ProcessFactory._0024pZA<ActionProcessBufTriggerAroundAttackEnd>(ProcessType.ProcessType_BufTriggerAroundAttackEnd);
		actionProcessBufTriggerAroundAttackEnd.m_owner = _1;
		_1._0024dZc(actionProcessBufTriggerAroundAttackEnd);
		_1._0024bab();
	}

	public static void _0024Fab(this IProcessQueue _1)
	{
		_1._0024bab();
		ActionProcessBufTriggerAnnounceGroupBegin actionProcessBufTriggerAnnounceGroupBegin = ProcessFactory._0024pZA<ActionProcessBufTriggerAnnounceGroupBegin>(ProcessType.ProcessType_BufTriggerAnnounceGroupBegin);
		_1._0024dZc(actionProcessBufTriggerAnnounceGroupBegin);
		_1._0024bab();
	}

	public static void _0024gab(this IProcessQueue _1)
	{
		_1._0024bab();
		ActionProcessBufTriggerAnnounceGroupEnd actionProcessBufTriggerAnnounceGroupEnd = ProcessFactory._0024pZA<ActionProcessBufTriggerAnnounceGroupEnd>(ProcessType.ProcessType_BufTriggerAnnounceGroupEnd);
		_1._0024dZc(actionProcessBufTriggerAnnounceGroupEnd);
		_1._0024bab();
	}

	public static void _0024Gab(this IProcessQueue _1, BattleActorBase _1, bool _1 = false)
	{
		_1._0024bab();
		ActionProcessAttackBegin actionProcessAttackBegin = ProcessFactory._0024pZA<ActionProcessAttackBegin>(ProcessType.ProcessType_AttackBegin);
		actionProcessAttackBegin.m_owner = _1;
		actionProcessAttackBegin.m_ignoreCastProcess = _1;
		_1._0024dZc(actionProcessAttackBegin);
		_1._0024bab();
	}

	public static void _0024hab(this IProcessQueue _1, BattleActorBase _1)
	{
		_1._0024bab();
		ActionProcessAttackEnd actionProcessAttackEnd = ProcessFactory._0024pZA<ActionProcessAttackEnd>(ProcessType.ProcessType_AttackEnd);
		actionProcessAttackEnd.m_owner = _1;
		_1._0024dZc(actionProcessAttackEnd);
		_1._0024bab();
	}

	public static void _0024Hab(this IProcessQueue _1, BattleActorChar _1, Grid2D _1, bool _1 = true, int _1 = 0, bool _1 = false, int _1 = 0, int _1 = 0)
	{
		ActionProcessTurnDir actionProcessTurnDir = ProcessFactory._0024pZA<ActionProcessTurnDir>(ProcessType.ProcessType_TurnDir);
		actionProcessTurnDir.m_owner = _1;
		actionProcessTurnDir.m_grid = _1;
		actionProcessTurnDir.m_isNeedTurnDirAnimation = _1;
		actionProcessTurnDir.m_duration = _1;
		actionProcessTurnDir.m_trigerByProcessId = _1;
		actionProcessTurnDir.m_trigerIndex = _1;
		actionProcessTurnDir.m_immediatelyEnd = _1;
		_1._0024dZc(actionProcessTurnDir);
	}

	public static void _0024iab(this IProcessQueue _1, BattleActorBase _1, ProcessImmuneType _1)
	{
		ActionProcessImmune actionProcessImmune = ProcessFactory._0024pZA<ActionProcessImmune>(ProcessType.ProcessType_Immune);
		actionProcessImmune.m_owner = _1;
		actionProcessImmune.m_immuneType = _1;
		_1._0024dZc(actionProcessImmune);
	}

	public static void _0024Iab(this IProcessQueue _1, BattleActorBase _1, ActorBufBase _1, int _1 = 0, int _1 = 0, bool _1 = false, bool _1 = true)
	{
		_1._0024Al(_1 as BattleActorChar);
		ActionProcessAttachBuf actionProcessAttachBuf = ProcessFactory._0024pZA<ActionProcessAttachBuf>(ProcessType.ProcessType_AttachBuf);
		actionProcessAttachBuf.m_owner = _1;
		actionProcessAttachBuf.m_srcActor = _1;
		actionProcessAttachBuf.m_bufInstanceId = _1._0024WK();
		actionProcessAttachBuf.m_bufId = _1._0024wK();
		actionProcessAttachBuf.m_bufLevel = _1._0024xK();
		actionProcessAttachBuf.m_lifeTime = _1._0024Fl();
		actionProcessAttachBuf.m_trigerByProcessId = _1;
		actionProcessAttachBuf.m_trigerIndex = _1;
		actionProcessAttachBuf.m_processImm = _1;
		actionProcessAttachBuf.m_isShowInScene = _1;
		actionProcessAttachBuf.m_disabledByNoSensationBufInstanceIdList = _1._0024dI();
		_1._0024dZc(actionProcessAttachBuf);
	}

	public static void _0024jab(this IProcessQueue _1, BattleActorBase _1, ActorBufBase _1, int _1 = 0, int _1 = 0)
	{
		ActionProcessDetachBuf actionProcessDetachBuf = ProcessFactory._0024pZA<ActionProcessDetachBuf>(ProcessType.ProcessType_DetachBuf);
		actionProcessDetachBuf.m_owner = _1;
		actionProcessDetachBuf.m_bufInstanceId = _1._0024WK();
		actionProcessDetachBuf.m_bufId = _1._0024wK();
		actionProcessDetachBuf.m_trigerByProcessId = _1;
		actionProcessDetachBuf.m_trigerIndex = _1;
		actionProcessDetachBuf.m_disabledByNoSensationBufInstanceIdList = _1._0024dI();
		_1._0024dZc(actionProcessDetachBuf);
	}

	public static void _0024Jab(this IProcessQueue _1, BattleActorBase _1, ActorBufBase _1)
	{
		ActionProcessBufLevel actionProcessBufLevel = ProcessFactory._0024pZA<ActionProcessBufLevel>(ProcessType.ProcessType_BuffLevel);
		actionProcessBufLevel.m_owner = _1;
		actionProcessBufLevel.m_bufInstanceId = _1._0024WK();
		actionProcessBufLevel.m_bufId = _1._0024wK();
		actionProcessBufLevel.m_bufLevel = _1._0024xK();
		actionProcessBufLevel.m_lifeTime = _1._0024Fl();
		_1._0024dZc(actionProcessBufLevel);
	}

	public static ActionProcess _0024kab(this IProcessQueue _1, BattleActorBase _1, int _1, int _1 = 0, int _1 = 0)
	{
		ActionProcessBufTriggerAnnounce actionProcessBufTriggerAnnounce = ProcessFactory._0024pZA<ActionProcessBufTriggerAnnounce>(ProcessType.ProcessType_BufTriggerAnnounce);
		actionProcessBufTriggerAnnounce.m_owner = _1;
		actionProcessBufTriggerAnnounce.m_triggerBufId = _1;
		actionProcessBufTriggerAnnounce.m_trigerByProcessId = _1;
		actionProcessBufTriggerAnnounce.m_trigerIndex = _1;
		_1._0024dZc(actionProcessBufTriggerAnnounce);
		return actionProcessBufTriggerAnnounce;
	}

	public static void _0024Kab(this IProcessQueue _1, BattleActorBase _1, BattleActorBase _1, int _1 = 0, int _1 = 0, Grid2D? _1 = null, int? _1 = null, Grid2D? _1 = null, Grid2D? _1 = null, Grid2D? _1 = null)
	{
		ActionProcessSummon actionProcessSummon = ProcessFactory._0024pZA<ActionProcessSummon>(ProcessType.ProcessType_Summon);
		actionProcessSummon.m_owner = _1;
		actionProcessSummon.m_trigerByProcessId = _1;
		actionProcessSummon.m_trigerIndex = _1;
		actionProcessSummon.m_actor = _1;
		actionProcessSummon.m_faced = _1;
		actionProcessSummon.m_fadeInEffectId = _1;
		actionProcessSummon.m_fixedDir = _1;
		actionProcessSummon.m_rushStartLocation = _1;
		actionProcessSummon.m_rushTargetLocation = _1;
		actionProcessSummon.m_rushDestLocation = (_1.HasValue ? new Grid2D?(_1._0024pbC()) : ((Grid2D?)null));
		_1._0024dZc(actionProcessSummon);
	}

	public static void _0024lab(this IProcessQueue _1, BattleCamp _1)
	{
		ActionProcessBattleCampActionStart actionProcessBattleCampActionStart = ProcessFactory._0024pZA<ActionProcessBattleCampActionStart>(ProcessType.ProcessType_BattleCampActionStart);
		actionProcessBattleCampActionStart.m_battleCamp = _1;
		_1._0024dZc(actionProcessBattleCampActionStart);
	}

	public static void _0024Lab(this IProcessQueue _1, BattleTeamBase _1)
	{
		ActionProcessTeamActive actionProcessTeamActive = ProcessFactory._0024pZA<ActionProcessTeamActive>(ProcessType.ProcessType_TeamActive);
		actionProcessTeamActive.m_team = _1;
		_1._0024dZc(actionProcessTeamActive);
	}

	public static void _0024mab(this IProcessQueue _1, BattleActorChar _1, bool _1 = false)
	{
		ActionProcessDefaultActionActorActive actionProcessDefaultActionActorActive = ProcessFactory._0024pZA<ActionProcessDefaultActionActorActive>(ProcessType.ProcessType_DefaultActionActorActive);
		actionProcessDefaultActionActorActive.m_actor = _1;
		actionProcessDefaultActionActorActive.m_isForce = _1;
		_1._0024dZc(actionProcessDefaultActionActorActive);
	}

	public static void _0024Mab(this IProcessQueue _1, List<ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot> _1, int _1)
	{
		ActionProcessBattleActorPropSnapshot actionProcessBattleActorPropSnapshot = ProcessFactory._0024pZA<ActionProcessBattleActorPropSnapshot>(ProcessType.ProcessType_BattleActorPropSnapshot);
		actionProcessBattleActorPropSnapshot.m_actorPropSnapshots = _1;
		actionProcessBattleActorPropSnapshot.m_step = _1;
		_1._0024dZc(actionProcessBattleActorPropSnapshot);
	}

	public static void _0024nab(this IProcessQueue _1, BattleActorBase _1, ProcessType _1)
	{
		ActionProcess actionProcess = ProcessFactory._0024OZA(_1);
		actionProcess.m_owner = _1;
		_1._0024dZc(actionProcess);
	}

	public static void _0024Nab(this IProcessQueue _1, BattleActorBase _1, BattleActorBase _1, int? _1, bool _1 = false, bool _1 = false, bool _1 = false)
	{
		ActionProcessReplace actionProcessReplace = ProcessFactory._0024pZA<ActionProcessReplace>(ProcessType.ProcessType_Replace);
		actionProcessReplace.m_owner = _1;
		actionProcessReplace.m_replaceactor = _1;
		actionProcessReplace.m_fadeInEffectId = _1;
		actionProcessReplace.m_actorSnapshot.m_hp = _1?.GetCurrHp() ?? 0;
		actionProcessReplace.m_isNeedAttachBuffsInClient = _1;
		actionProcessReplace.m_playImmediatelyInSkillPipeline = _1;
		actionProcessReplace.m_skipReplacePerformance = _1;
		actionProcessReplace.m_replaceActorLocation = _1?._0024pbC() ?? Grid2D.Null;
		actionProcessReplace.m_disabledByNoSensationBufInstanceIdList = _1._0024dI();
		_1._0024dZc(actionProcessReplace);
	}

	public static void _0024oab(this IProcessQueue _1, BattleActorBase _1, bool _1, int _1 = 0)
	{
		ActionProcessRetreat actionProcessRetreat = ProcessFactory._0024pZA<ActionProcessRetreat>(ProcessType.ProcessType_Retreat);
		actionProcessRetreat.m_owner = _1;
		actionProcessRetreat.m_isHaveEffect = _1;
		actionProcessRetreat.m_effectId = _1;
		_1._0024dZc(actionProcessRetreat);
	}

	public static void _0024Oab(this IProcessQueue _1, BattleActorChar _1, int _1, int _1 = 0, int _1 = 0)
	{
		ActionProcessMetamorphosis actionProcessMetamorphosis = ProcessFactory._0024pZA<ActionProcessMetamorphosis>(ProcessType.ProcessType_Metamorphosis);
		actionProcessMetamorphosis.m_owner = _1;
		actionProcessMetamorphosis.Morph = _1;
		actionProcessMetamorphosis.m_trigerByProcessId = _1;
		actionProcessMetamorphosis.m_trigerIndex = _1;
		_1._0024dZc(actionProcessMetamorphosis);
	}

	public static void _0024pab(this IProcessQueue _1, BattleActorBase _1, int _1, int _1, bool _1 = false)
	{
		if (_1 || _1._0024di())
		{
			int hpShieldMax = 0;
			int hpShieldCur = 0;
			if (_1 is BattleActorChar battleActorChar)
			{
				hpShieldMax = battleActorChar._0024dfC();
				hpShieldCur = battleActorChar._0024BfC();
			}
			ActionProcessHpMaxUpdate actionProcessHpMaxUpdate = ProcessFactory._0024pZA<ActionProcessHpMaxUpdate>(ProcessType.ProcessType_HpMaxUpdate);
			actionProcessHpMaxUpdate.m_owner = _1;
			actionProcessHpMaxUpdate.m_hpMax = _1;
			actionProcessHpMaxUpdate.m_hpCur = _1;
			actionProcessHpMaxUpdate.m_hpShieldMax = hpShieldMax;
			actionProcessHpMaxUpdate.m_hpShieldCur = hpShieldCur;
			_1._0024dZc(actionProcessHpMaxUpdate);
		}
	}

	public static void _0024Pab(this IProcessQueue _1, BattleActorBase _1, ActorBufBase _1, ActorBufStoreValue _1)
	{
		ActionProcessActorBuffStoreValueChange actionProcessActorBuffStoreValueChange = ProcessFactory._0024pZA<ActionProcessActorBuffStoreValueChange>(ProcessType.ProcessType_ActorBuffStoreValueChange);
		actionProcessActorBuffStoreValueChange.m_owner = _1;
		actionProcessActorBuffStoreValueChange.m_bufInstanceId = _1._0024WK();
		actionProcessActorBuffStoreValueChange.m_bufId = _1._0024wK();
		actionProcessActorBuffStoreValueChange.m_storeValue1 = _1.m_storeValue1;
		actionProcessActorBuffStoreValueChange.m_storeValue2 = _1.m_storeValue2;
		actionProcessActorBuffStoreValueChange.m_storeValue3 = _1.m_storeValue3;
		actionProcessActorBuffStoreValueChange.m_storeValue4 = _1.m_storeValue4;
		actionProcessActorBuffStoreValueChange.m_storeValue5 = _1.m_storeValue5;
		_1._0024dZc(actionProcessActorBuffStoreValueChange);
	}

	public static void _0024qab(this IProcessQueue _1, List<BattleGrid> _1, List<BattleGrid> _1, List<BattleGrid> _1, bool _1, BattleGrid _1, BattleGrid _1)
	{
		if (_1)
		{
			ActionProcessPveWarFog actionProcessPveWarFog = ProcessFactory._0024pZA<ActionProcessPveWarFog>(ProcessType.ProcessType_PveWarFog);
			actionProcessPveWarFog._0024mZA(_1);
			actionProcessPveWarFog._0024MZA(_1);
			actionProcessPveWarFog._0024NZA(_1);
			actionProcessPveWarFog._0024oZA(_1);
			actionProcessPveWarFog._0024nZA();
			actionProcessPveWarFog.m_flagPveWarFog = true;
			actionProcessPveWarFog.m_actorFromPos = _1;
			actionProcessPveWarFog.m_actorToPos = _1;
			_1._0024dZc(actionProcessPveWarFog);
		}
		else
		{
			ActionProcessPveWarFog actionProcessPveWarFog2 = ProcessFactory._0024pZA<ActionProcessPveWarFog>(ProcessType.ProcessType_PveWarFog);
			actionProcessPveWarFog2.m_flagPveWarFog = false;
			_1._0024dZc(actionProcessPveWarFog2);
		}
	}

	public static void _0024Qab(this IProcessQueue _1, int _1, int _1)
	{
		ActionProcessOnlyForwardBackward actionProcessOnlyForwardBackward = ProcessFactory._0024pZA<ActionProcessOnlyForwardBackward>(ProcessType.ProcessType_OnlyForwardBackward);
		actionProcessOnlyForwardBackward.m_posX = _1;
		actionProcessOnlyForwardBackward.m_posY = _1;
		_1._0024dZc(actionProcessOnlyForwardBackward);
	}

	public static void _0024rab(this IProcessQueue _1, int _1, ActorSign? _1)
	{
		ActionProcessBattleActorSignChange actionProcessBattleActorSignChange = ProcessFactory._0024pZA<ActionProcessBattleActorSignChange>(ProcessType.ProcessType_BattleActorSignChange);
		actionProcessBattleActorSignChange.m_actorId = _1;
		actionProcessBattleActorSignChange.m_changeedSign = _1;
		_1._0024dZc(actionProcessBattleActorSignChange);
	}

	public static void _0024Rab(this IProcessQueue _1, BattleActorBase _1, BattleActorBase _1, bool _1, ActorBufBase _1)
	{
		ActionProcessLoopEffect actionProcessLoopEffect = ProcessFactory._0024pZA<ActionProcessLoopEffect>(ProcessType.ProcessType_LoopEffect);
		actionProcessLoopEffect.m_owner = _1;
		actionProcessLoopEffect.m_srcActor = _1;
		actionProcessLoopEffect.m_bufInstanceId = _1._0024WK();
		actionProcessLoopEffect.m_bufId = _1._0024wK();
		actionProcessLoopEffect.m_tgtActor = _1;
		actionProcessLoopEffect.m_isAdd = _1;
		_1._0024dZc(actionProcessLoopEffect);
	}

	public static void _0024sab(this IProcessQueue _1, BattleActorBase _1, int _1)
	{
		ActionProcessActionPointUpdate actionProcessActionPointUpdate = ProcessFactory._0024pZA<ActionProcessActionPointUpdate>(ProcessType.ProcessType_ActionPointUpdate);
		actionProcessActionPointUpdate.m_owner = _1;
		actionProcessActionPointUpdate.m_actionPoint = _1;
		_1._0024dZc(actionProcessActionPointUpdate);
	}

	public static void _0024Sab(this IProcessQueue _1, ControllerId _1, BattleSouShenCard _1, SouShenCardSrcType _1)
	{
		ActionProcessPutCardIntoHand actionProcessPutCardIntoHand = ProcessFactory._0024pZA<ActionProcessPutCardIntoHand>(ProcessType.ProcessType_PutCardIntoHand);
		actionProcessPutCardIntoHand.m_card = _1;
		actionProcessPutCardIntoHand.m_controllerId = _1;
		actionProcessPutCardIntoHand.m_src = _1;
		_1._0024dZc(actionProcessPutCardIntoHand);
	}

	public static void _0024tab(this IProcessQueue _1, ControllerId _1, int _1, int _1)
	{
		ActionProcessCardDiscard actionProcessCardDiscard = ProcessFactory._0024pZA<ActionProcessCardDiscard>(ProcessType.ProcessType_CardDiscard);
		actionProcessCardDiscard.m_cardInstanceId = _1;
		actionProcessCardDiscard.m_cardId = _1;
		actionProcessCardDiscard.m_controllerId = _1;
		_1._0024dZc(actionProcessCardDiscard);
	}

	public static void _0024Tab(this IProcessQueue _1, ControllerId _1, CardRecord _1)
	{
		ActionProcessPlayCard actionProcessPlayCard = ProcessFactory._0024pZA<ActionProcessPlayCard>(ProcessType.ProcessType_PlayCard);
		actionProcessPlayCard.m_cardInstanceId = _1.Card._0024NLA();
		actionProcessPlayCard.m_cardId = _1.Card._0024MLA();
		actionProcessPlayCard.m_record = _1;
		actionProcessPlayCard.m_controllerId = _1;
		_1._0024dZc(actionProcessPlayCard);
	}

	public static void _0024uab(this IProcessQueue _1, ControllerId _1, BattleSouShenCard _1)
	{
		ActionProcessPlayCardEnd actionProcessPlayCardEnd = ProcessFactory._0024pZA<ActionProcessPlayCardEnd>(ProcessType.ProcessType_PlayCardEnd);
		actionProcessPlayCardEnd.m_controllerId = _1;
		actionProcessPlayCardEnd.m_card = _1;
		_1._0024dZc(actionProcessPlayCardEnd);
	}

	public static void _0024Uab(this IProcessQueue _1, bool _1)
	{
		if (_1)
		{
			ActionProcessParallelBegin actionProcessParallelBegin = ProcessFactory._0024pZA<ActionProcessParallelBegin>(ProcessType.ProcessType_ProcessParallelBegin);
			_1._0024dZc(actionProcessParallelBegin);
		}
		else
		{
			ActionProcessParallelEnd actionProcessParallelEnd = ProcessFactory._0024pZA<ActionProcessParallelEnd>(ProcessType.ProcessType_ProcessParallelEnd);
			_1._0024dZc(actionProcessParallelEnd);
		}
	}

	public static void _0024vab(this IProcessQueue _1, ControllerId _1, SouShenCardRemoveSrcType _1, List<BattleSouShenCard> _1)
	{
		ActionProcessHandCardRemove actionProcessHandCardRemove = ProcessFactory._0024pZA<ActionProcessHandCardRemove>(ProcessType.ProcessType_HandCardRemove);
		actionProcessHandCardRemove.m_controllerId = _1;
		actionProcessHandCardRemove.m_srcType = _1;
		actionProcessHandCardRemove.m_cards.AddRange(_1);
		_1._0024dZc(actionProcessHandCardRemove);
	}

	public static void _0024Vab(this IProcessQueue _1, ControllerId _1, BattleSouShenCard _1, int _1)
	{
		ActionProcessCardManaCostUpdate actionProcessCardManaCostUpdate = ProcessFactory._0024pZA<ActionProcessCardManaCostUpdate>(ProcessType.ProcessType_CardManaCostUpdate);
		actionProcessCardManaCostUpdate.m_controllerId = _1;
		actionProcessCardManaCostUpdate.m_card = _1;
		actionProcessCardManaCostUpdate.m_cost = _1;
		_1._0024dZc(actionProcessCardManaCostUpdate);
	}

	public static void _0024wab(this IProcessQueue _1, ControllerId _1, int _1, int _1)
	{
		ActionProcessMonsterRefinerManaUpdate actionProcessMonsterRefinerManaUpdate = ProcessFactory._0024pZA<ActionProcessMonsterRefinerManaUpdate>(ProcessType.ProcessType_MonsterRefinerManaUpdate);
		actionProcessMonsterRefinerManaUpdate.m_controllerId = _1;
		actionProcessMonsterRefinerManaUpdate.m_curMana = _1;
		actionProcessMonsterRefinerManaUpdate.m_maxMana = _1;
		_1._0024dZc(actionProcessMonsterRefinerManaUpdate);
	}

	public static void _0024Wab(this IProcessQueue _1, ControllerId _1, CardRecord _1)
	{
		ActionProcessMonsterRefinerUseSpell actionProcessMonsterRefinerUseSpell = ProcessFactory._0024pZA<ActionProcessMonsterRefinerUseSpell>(ProcessType.ProcessType_MonsterRefinerUseSpell);
		actionProcessMonsterRefinerUseSpell.m_controllerId = _1;
		actionProcessMonsterRefinerUseSpell.m_record = _1;
		_1._0024dZc(actionProcessMonsterRefinerUseSpell);
	}

	public static void _0024xab(this IProcessQueue _1, ControllerId _1)
	{
		ActionProcessMonsterRefinerUseSpellEnd actionProcessMonsterRefinerUseSpellEnd = ProcessFactory._0024pZA<ActionProcessMonsterRefinerUseSpellEnd>(ProcessType.ProcessType_MonsterRefinerUseSpellEnd);
		actionProcessMonsterRefinerUseSpellEnd.m_controllerId = _1;
		_1._0024dZc(actionProcessMonsterRefinerUseSpellEnd);
	}

	public static void _0024Xab(this IProcessQueue _1, ControllerId _1, IEnumerable<BattleSouShenCard> _1)
	{
		ActionProcessPutCardIntoLib actionProcessPutCardIntoLib = ProcessFactory._0024pZA<ActionProcessPutCardIntoLib>(ProcessType.ProcessType_PutCardIntoLib);
		actionProcessPutCardIntoLib.m_controllerId = _1;
		actionProcessPutCardIntoLib.m_cards.AddRange(_1);
		_1._0024dZc(actionProcessPutCardIntoLib);
	}

	public static void _0024yab(this IProcessQueue _1, ControllerId _1, IEnumerable<int> _1)
	{
		ActionProcessPutHandCardIntoLib actionProcessPutHandCardIntoLib = ProcessFactory._0024pZA<ActionProcessPutHandCardIntoLib>(ProcessType.ProcessType_PutHandCardIntoLib);
		actionProcessPutHandCardIntoLib.m_controllerId = _1;
		actionProcessPutHandCardIntoLib.m_cardInsIds.AddRange(_1);
		_1._0024dZc(actionProcessPutHandCardIntoLib);
	}

	public static void _0024Yab(this IProcessQueue _1, ControllerId _1, IEnumerable<BattleSouShenCard> _1, IEnumerable<BattleSouShenCard> _1)
	{
		ActionProcessBatchReplaceHandCard actionProcessBatchReplaceHandCard = ProcessFactory._0024pZA<ActionProcessBatchReplaceHandCard>(ProcessType.ProcessType_BatchReplaceHandCard);
		actionProcessBatchReplaceHandCard.m_controllerId = _1;
		actionProcessBatchReplaceHandCard.m_removedCards.AddRange(_1);
		actionProcessBatchReplaceHandCard.m_addedCards.AddRange(_1);
		_1._0024dZc(actionProcessBatchReplaceHandCard);
	}

	public static void _0024zab(this IProcessQueue _1, ControllerId _1, DiscoverTargetType _1, List<int> _1, int _1)
	{
		ActionProcessCardDiscover actionProcessCardDiscover = ProcessFactory._0024pZA<ActionProcessCardDiscover>(ProcessType.ProcessType_CardDiscover);
		actionProcessCardDiscover.m_controllerId = _1;
		actionProcessCardDiscover.m_targetType = _1;
		if (_1 != null)
		{
			actionProcessCardDiscover.m_candidateCardIdList.AddRange(_1);
		}
		actionProcessCardDiscover.m_selectCardId = _1;
		_1._0024dZc(actionProcessCardDiscover);
	}

	public static void _0024Zab(this IProcessQueue _1, ControllerId _1, int _1)
	{
		ActionProcessDamageToMonsterRefiner actionProcessDamageToMonsterRefiner = ProcessFactory._0024pZA<ActionProcessDamageToMonsterRefiner>(ProcessType.ProcessType_DamageToMonsterRefiner);
		actionProcessDamageToMonsterRefiner.m_controllerId = _1;
		actionProcessDamageToMonsterRefiner.m_effectId = _1;
		_1._0024dZc(actionProcessDamageToMonsterRefiner);
	}

	public static void _0024aAb(this IProcessQueue _1, int _1, int _1, int _1, float _1 = 0f)
	{
		ActionProcessProjectile actionProcessProjectile = ProcessFactory._0024pZA<ActionProcessProjectile>(ProcessType.ProcessType_Projectile);
		actionProcessProjectile.m_sourceActorId = _1;
		actionProcessProjectile.m_targetActorId = _1;
		actionProcessProjectile.m_flyObjectId = _1;
		actionProcessProjectile.m_delayTime = _1;
		_1._0024dZc(actionProcessProjectile);
	}

	public static void _0024AAb(this IProcessQueue _1, ControllerId _1, int _1)
	{
		ActionProcessSouShenFatigueDamage actionProcessSouShenFatigueDamage = ProcessFactory._0024pZA<ActionProcessSouShenFatigueDamage>(ProcessType.ProcessType_SouShen_FatigueDamage);
		actionProcessSouShenFatigueDamage.m_controllerId = _1;
		actionProcessSouShenFatigueDamage.m_factor = _1;
		_1._0024dZc(actionProcessSouShenFatigueDamage);
	}

	public static void _0024bAb(this IProcessQueue _1, int _1, int _1, bool _1 = false)
	{
		ActionProcessPlayDrama actionProcessPlayDrama = ProcessFactory._0024pZA<ActionProcessPlayDrama>(ProcessType.ProcessType_PlayDrama);
		actionProcessPlayDrama.m_actorId = _1;
		actionProcessPlayDrama.m_dramaId = _1;
		actionProcessPlayDrama.m_isWithMove = _1;
		_1._0024dZc(actionProcessPlayDrama);
	}

	public static void _0024BAb(this IProcessQueue _1, int _1)
	{
		ActionProcessInMainBattleScene actionProcessInMainBattleScene = ProcessFactory._0024pZA<ActionProcessInMainBattleScene>(ProcessType.ProcessType_ProcessInMainBattleScene);
		_1._0024dZc(actionProcessInMainBattleScene);
	}

	public static void _0024cAb(this IProcessQueue _1, int _1, int _1)
	{
		ActionProcessChangeMap actionProcessChangeMap = ProcessFactory._0024pZA<ActionProcessChangeMap>(ProcessType.ProcessType_ChangeMap);
		actionProcessChangeMap.m_mapResIndex = _1;
		actionProcessChangeMap.m_mapResId = _1;
		_1._0024dZc(actionProcessChangeMap);
	}

	public static void _0024CAb(this IProcessQueue _1, int _1, int _1, int _1)
	{
		ActionProcessChangeMoralePoint actionProcessChangeMoralePoint = ProcessFactory._0024pZA<ActionProcessChangeMoralePoint>(ProcessType.ProcessType_ChangeMoralePoint);
		actionProcessChangeMoralePoint.m_oldValue = _1;
		actionProcessChangeMoralePoint.m_newValue = _1;
		actionProcessChangeMoralePoint.m_delta = _1;
		_1._0024dZc(actionProcessChangeMoralePoint);
	}

	public static void _0024dAb(this IProcessQueue _1, int _1, int _1)
	{
		ActionProcessChangeMoraleBar actionProcessChangeMoraleBar = ProcessFactory._0024pZA<ActionProcessChangeMoraleBar>(ProcessType.ProcessType_ChangeMoraleBar);
		actionProcessChangeMoraleBar.m_moralConfId = _1;
		actionProcessChangeMoraleBar.m_value = _1;
		_1._0024dZc(actionProcessChangeMoraleBar);
	}

	public static void _0024DAb(this IProcessQueue _1, bool _1)
	{
		ActionProcessShowExtraHpBarEfx actionProcessShowExtraHpBarEfx = ProcessFactory._0024pZA<ActionProcessShowExtraHpBarEfx>(ProcessType.ProcessType_ShowExtraHpBarEfx);
		actionProcessShowExtraHpBarEfx.m_isShow = _1;
		_1._0024dZc(actionProcessShowExtraHpBarEfx);
	}

	public static void _0024eAb(this IProcessQueue _1, BattleActorBase _1, int _1, int _1)
	{
		ActionProcessExtraHpBarMaxUpdate actionProcessExtraHpBarMaxUpdate = ProcessFactory._0024pZA<ActionProcessExtraHpBarMaxUpdate>(ProcessType.ProcessType_ExtraHpBarMaxUpdate);
		actionProcessExtraHpBarMaxUpdate.m_owner = _1;
		actionProcessExtraHpBarMaxUpdate.m_hpMax = _1;
		actionProcessExtraHpBarMaxUpdate.m_hpCur = _1;
		_1._0024dZc(actionProcessExtraHpBarMaxUpdate);
	}

	public static void _0024EAb(this IProcessQueue _1, int _1, bool _1)
	{
		ActionProcessShowExtraHpBarExtraSkill actionProcessShowExtraHpBarExtraSkill = ProcessFactory._0024pZA<ActionProcessShowExtraHpBarExtraSkill>(ProcessType.ProcessType_ShowExtraHpBarExtraSkill);
		actionProcessShowExtraHpBarExtraSkill.m_skillId = _1;
		actionProcessShowExtraHpBarExtraSkill.m_isShow = _1;
		_1._0024dZc(actionProcessShowExtraHpBarExtraSkill);
	}

	public static void _0024fAb(this IProcessQueue _1, int _1, bool _1, int _1, bool _1)
	{
		ActionProcessPlayVideo actionProcessPlayVideo = ProcessFactory._0024pZA<ActionProcessPlayVideo>(ProcessType.ProcessType_PlayVideo);
		actionProcessPlayVideo.m_videoId = _1;
		actionProcessPlayVideo.m_isClose = _1;
		actionProcessPlayVideo.m_immEndEvent = _1;
		actionProcessPlayVideo.m_canSkip = _1;
		_1._0024dZc(actionProcessPlayVideo);
	}

	public static void _0024FAb(this IProcessQueue _1, Grid2D _1, Grid2D _1, BattleActorBase _1, ActorSkillBase _1, List<BattleGridInfo4Attack> _1)
	{
		ActionProcessClickPos actionProcessClickPos = ProcessFactory._0024pZA<ActionProcessClickPos>(ProcessType.ProcessType_ClickPos);
		actionProcessClickPos.m_pos = _1;
		actionProcessClickPos.m_originPos = _1;
		actionProcessClickPos.m_owner = _1;
		actionProcessClickPos.m_skill = _1;
		actionProcessClickPos.m_skillAttackableGrid.AddRange(_1);
		_1._0024dZc(actionProcessClickPos);
	}

	public static void _0024gAb(this IProcessQueue _1, int _1, int _1)
	{
		ActionProcessPopup actionProcessPopup = ProcessFactory._0024pZA<ActionProcessPopup>(ProcessType.ProcessType_Popup);
		actionProcessPopup.m_popupType = _1;
		actionProcessPopup.m_popupId = _1;
		_1._0024dZc(actionProcessPopup);
	}

	public static void _0024GAb(this IProcessQueue _1, int _1, int _1, bool _1, Grid2D _1, bool _1)
	{
		ActionProcessGetKillExp actionProcessGetKillExp = ProcessFactory._0024pZA<ActionProcessGetKillExp>(ProcessType.ProcessType_GetKillExp);
		actionProcessGetKillExp.m_exp = _1;
		actionProcessGetKillExp.m_score = _1;
		actionProcessGetKillExp.m_isUpgrade = _1;
		actionProcessGetKillExp.m_location = _1;
		actionProcessGetKillExp.m_isFlush = _1;
		_1._0024dZc(actionProcessGetKillExp);
	}

	public static void _0024hAb(this IProcessQueue _1, int _1, bool _1)
	{
		ActionProcessStartNextWave actionProcessStartNextWave = ProcessFactory._0024pZA<ActionProcessStartNextWave>(ProcessType.ProcessType_StartNextWave);
		actionProcessStartNextWave.m_wave = _1;
		actionProcessStartNextWave.m_isBoss = _1;
		_1._0024dZc(actionProcessStartNextWave);
	}

	public static void _0024HAb(this IProcessQueue _1, int _1, bool _1, List<int> _1)
	{
		_1._0024bab();
		ActionProcessSelectBuff actionProcessSelectBuff = ProcessFactory._0024pZA<ActionProcessSelectBuff>(ProcessType.ProcessType_SelectBuff);
		actionProcessSelectBuff.m_level = _1;
		actionProcessSelectBuff.m_isLevelUp = _1;
		actionProcessSelectBuff.m_bufList.AddRange(_1);
		_1._0024dZc(actionProcessSelectBuff);
		_1._0024bab();
	}

	public static void _0024iAb(this IProcessQueue _1, BattleActorBase _1)
	{
		ActionProcessChangeTeam actionProcessChangeTeam = ProcessFactory._0024pZA<ActionProcessChangeTeam>(ProcessType.ProcessType_ChangeTeam);
		actionProcessChangeTeam.m_owner = _1;
		_1._0024dZc(actionProcessChangeTeam);
	}

	public static void _0024IAb(this IProcessQueue _1, BattleActorBase _1, int _1, int _1, BattleGrid _1 = null, Grid2D? _1 = null)
	{
		ActionProcessActorEffect actionProcessActorEffect = ProcessFactory._0024pZA<ActionProcessActorEffect>(ProcessType.ProcessType_ActorEffect);
		actionProcessActorEffect.m_owner = _1;
		actionProcessActorEffect.m_effectId = _1;
		actionProcessActorEffect.m_effectInstance = _1;
		actionProcessActorEffect.m_battleGrid = _1;
		actionProcessActorEffect.m_dir = _1.GetValueOrDefault(Grid2D.Null);
		_1._0024dZc(actionProcessActorEffect);
	}

	public static void _0024jAb(this IProcessQueue _1, Grid2D _1, int _1, int _1, float _1 = 0f)
	{
		ActionProcessTerrainEffect actionProcessTerrainEffect = ProcessFactory._0024pZA<ActionProcessTerrainEffect>(ProcessType.ProcessType_TerrainEffect);
		actionProcessTerrainEffect.m_effectId = _1;
		actionProcessTerrainEffect.m_effectInstance = _1;
		actionProcessTerrainEffect.m_locations = new List<GridPosition> { _1._0024YH() };
		actionProcessTerrainEffect.m_delayEndTime = _1;
		_1._0024dZc(actionProcessTerrainEffect);
	}

	public static void _0024JAb(this IProcessQueue _1, List<SixXuanXuTalismanRateInfo> _1, int _1, int _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		ActionProcessSixXuanXuTalismanShow actionProcessSixXuanXuTalismanShow = ProcessFactory._0024pZA<ActionProcessSixXuanXuTalismanShow>(ProcessType.ProcessType_SixXuanXuTalismanShow);
		actionProcessSixXuanXuTalismanShow.m_baseDamageRate = _1;
		actionProcessSixXuanXuTalismanShow.m_finalDamageRate = _1;
		foreach (SixXuanXuTalismanRateInfo item in _1)
		{
			if (item != null)
			{
				actionProcessSixXuanXuTalismanShow.m_talismanRateInfoList.Add(new SixXuanXuTalismanRateInfo(item.m_talismanId, item.m_modifyDamageRate));
			}
		}
		_1._0024dZc(actionProcessSixXuanXuTalismanShow);
	}

	public static void _0024kAb(this IProcessQueue _1, int _1, int _1, bool _1)
	{
		if (_1 != null && _1 > 0)
		{
			ActionProcessSixXuanXuTalismanTask actionProcessSixXuanXuTalismanTask = ProcessFactory._0024pZA<ActionProcessSixXuanXuTalismanTask>(ProcessType.ProcessType_SixXuanXuTalismanTask);
			actionProcessSixXuanXuTalismanTask.m_talismanId = _1;
			actionProcessSixXuanXuTalismanTask.m_currentProgress = _1;
			actionProcessSixXuanXuTalismanTask.m_isCompleted = _1;
			_1._0024dZc(actionProcessSixXuanXuTalismanTask);
		}
	}

	public static void _0024KAb(this IProcessQueue _1, int _1, int _1, int _1 = -1)
	{
		ActionProcessRiderShiChange actionProcessRiderShiChange = ProcessFactory._0024pZA<ActionProcessRiderShiChange>(ProcessType.ProcessType_RiderShiChange);
		actionProcessRiderShiChange.m_actorId = _1;
		actionProcessRiderShiChange.m_riderShiChangeValue = _1;
		actionProcessRiderShiChange.m_riderShiTotalValue = _1;
		_1._0024dZc(actionProcessRiderShiChange);
	}
}
