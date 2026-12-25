using System;
using System.Threading;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Battle.Process;

namespace BlackJack.ProjectU.Common;

public static class ProcessFactory
{
	private static readonly ActionProcessBlockBar _0024OW = new ActionProcessBlockBar(-1);

	private static int _0024pW;

	public static ActionProcess _0024Uab(ProcessType p1)
	{
		int p2 = _0024Vab();
		ActionProcess result = null;
		switch (p1)
		{
		case ProcessType.ProcessType_SupplyCountUpdate:
			result = new ActionProcessSupplyCountUpdate(p2);
			break;
		case ProcessType.ProcessType_ResetPose:
			result = new ActionProcessResetPose(p2);
			break;
		case ProcessType.ProcessType_Move:
			result = new ActionProcessMove(p2);
			break;
		case ProcessType.ProcessType_Wait:
			result = new ActionProcessWait(p2);
			break;
		case ProcessType.ProcessType_OnHit:
			result = new ActionProcessOnHit(p2);
			break;
		case ProcessType.ProcessType_Heal:
			result = new ActionProcessHeal(p2);
			break;
		case ProcessType.ProcessType_Immune:
			result = new ActionProcessImmune(p2);
			break;
		case ProcessType.ProcessType_Dead:
			result = new ActionProcessDead(p2);
			break;
		case ProcessType.ProcessType_NormalAttack:
			result = new ActionProcessNormalAttack(p2);
			break;
		case ProcessType.ProcessType_NormalAttackFast:
			result = new ActionProcessNormalAttackFast(p2);
			break;
		case ProcessType.ProcessType_NormalDoubleHit:
			result = new ActionProcessNormalDoubleHit(p2);
			break;
		case ProcessType.ProcessType_NormalChasingStrike:
			result = new ActionProcessNormalChasingStrike(p2);
			break;
		case ProcessType.ProcessType_NormalChasingStrikeFast:
			result = new ActionProcessNormalChasingStrikeFast(p2);
			break;
		case ProcessType.ProcessType_NormalFightBack:
			result = new ActionProcessNormalFightBack(p2);
			break;
		case ProcessType.ProcessType_CastSkill:
			result = new ActionProcessCastSkill(p2);
			break;
		case ProcessType.ProcessType_AttachBuf:
			result = new ActionProcessAttachBuf(p2);
			break;
		case ProcessType.ProcessType_DetachBuf:
			result = new ActionProcessDetachBuf(p2);
			break;
		case ProcessType.ProcessType_BlockBar:
			result = _0024OW;
			break;
		case ProcessType.ProcessType_TurnDir:
			result = new ActionProcessTurnDir(p2);
			break;
		case ProcessType.ProcessType_SkillHead:
			result = new ActionProcessSkillHead(p2);
			break;
		case ProcessType.ProcessType_PassiveMove:
			result = new ActionProcessPassiveMove(p2);
			break;
		case ProcessType.ProcessType_CooperateAttack:
			result = new ActionProcessCooperateProcess(p2);
			break;
		case ProcessType.ProcessType_ExtraMove:
			result = new ActionProcessExtraMove(p2);
			break;
		case ProcessType.ProcessType_ExtraAction:
			result = new ActionProcessExtraAction(p2);
			break;
		case ProcessType.ProcessType_ActionEnd:
			result = new ActionProcessActionEnd(p2);
			break;
		case ProcessType.ProcessType_SkillTail:
			result = new ActionProcessSkillTail(p2);
			break;
		case ProcessType.ProcessType_BufTriggerAnnounce:
			result = new ActionProcessBufTriggerAnnounce(p2);
			break;
		case ProcessType.ProcessType_CameraShake:
			result = new ActionProcessCameraShake(p2);
			break;
		case ProcessType.ProcessType_Teleport:
			result = new ActionProcessTeleport(p2);
			break;
		case ProcessType.ProcessType_Summon:
			result = new ActionProcessSummon(p2);
			break;
		case ProcessType.ProcessType_SummonOnceStart:
			result = new ActionProcessSummonOnceStart(p2);
			break;
		case ProcessType.ProcessType_SummonOnceEnd:
			result = new ActionProcessSummonOnceEnd(p2);
			break;
		case ProcessType.ProcessType_SummonGroupStart:
			result = new ActionProcessSummonGroupStart(p2);
			break;
		case ProcessType.ProcessType_SummonGroupEnd:
			result = new ActionProcessSummonGroupEnd(p2);
			break;
		case ProcessType.ProcessType_SkillPipelineBegin:
			result = new ActionProcessSkillPipeLineBegin(p2);
			break;
		case ProcessType.ProcessType_SkillPipelineEnd:
			result = new ActionProcessSkillPipeLineEnd(p2);
			break;
		case ProcessType.ProcessType_AttackBegin:
			result = new ActionProcessAttackBegin(p2);
			break;
		case ProcessType.ProcessType_AttackEnd:
			result = new ActionProcessAttackEnd(p2);
			break;
		case ProcessType.ProcessType_BufTriggerAroundAttackBegin:
			result = new ActionProcessBufTriggerAroundAttackBegin(p2);
			break;
		case ProcessType.ProcessType_BufTriggerAroundAttackEnd:
			result = new ActionProcessBufTriggerAroundAttackEnd(p2);
			break;
		case ProcessType.ProcessType_BufTriggerAnnounceGroupBegin:
			result = new ActionProcessBufTriggerAnnounceGroupBegin(p2);
			break;
		case ProcessType.ProcessType_BufTriggerAnnounceGroupEnd:
			result = new ActionProcessBufTriggerAnnounceGroupEnd(p2);
			break;
		case ProcessType.ProcessType_Dialog:
			result = new ActionProcessDialog(p2);
			break;
		case ProcessType.ProcessType_CameraFocusPositionByTime:
			result = new ActionProcessCameraFocusPositionByTime(p2);
			break;
		case ProcessType.ProcessType_CameraFocusPosition:
			result = new ActionProcessCameraFocusPosition(p2);
			break;
		case ProcessType.ProcessType_CameraFocusActor:
			result = new ActionProcessCameraFocusActor(p2);
			break;
		case ProcessType.ProcessType_ActorAnimation:
			result = new ActionProcessActorAnimation(p2);
			break;
		case ProcessType.ProcessType_SceneActionBegin:
			result = new ActionProcessSceneActionBegin(p2);
			break;
		case ProcessType.ProcessType_SceneActionEnd:
			result = new ActionProcessSceneActionEnd(p2);
			break;
		case ProcessType.ProcessType_FadeIn:
			result = new ActionProcessFadeIn(p2);
			break;
		case ProcessType.ProcessType_FadeOut:
			result = new ActionProcessFadeOut(p2);
			break;
		case ProcessType.ProcessType_PlayMusic:
			result = new ActionProcessPlayMusic(p2);
			break;
		case ProcessType.ProcessType_ActorAnimationEnd:
			result = new ActionProcessActorAnimationEnd(p2);
			break;
		case ProcessType.ProcessType_Delay:
			result = new ActionProcessDelay(p2);
			break;
		case ProcessType.ProcessType_MorphAnimation:
			result = new ActionProcessMorphAnimation(p2);
			break;
		case ProcessType.ProcessType_MorphAnimationQueue:
			result = new ActionProcessMorphAnimationQueue(p2);
			break;
		case ProcessType.ProcessType_TimeLine:
			result = new ActionProcessTimeLine(p2);
			break;
		case ProcessType.ProcessType_SceneObjSetActive:
			result = new ActionProcessSceneObjSetActive(p2);
			break;
		case ProcessType.ProcessType_SceneObjSetPosition:
			result = new ActionProcessSceneObjSetPosition(p2);
			break;
		case ProcessType.ProcessType_SceneObjSetRotation:
			result = new ActionProcessSceneObjSetRotation(p2);
			break;
		case ProcessType.ProcessType_CameraFollow:
			result = new ActionProcessCameraFollow(p2);
			break;
		case ProcessType.ProcessType_Retreat:
			result = new ActionProcessRetreat(p2);
			break;
		case ProcessType.ProcessType_TerrainEffect:
			result = new ActionProcessTerrainEffect(p2);
			break;
		case ProcessType.ProcessType_ActorEffect:
			result = new ActionProcessActorEffect(p2);
			break;
		case ProcessType.ProcessType_PlaySound:
			result = new ActionProcessPlaySound(p2);
			break;
		case ProcessType.ProcessType_BindFaceTarget:
			result = new ActionProcessBindFaceTarget(p2);
			break;
		case ProcessType.ProcessType_UnBindFaceTarget:
			result = new ActionProcessUnBindFaceTarget(p2);
			break;
		case ProcessType.ProcessType_CloseLoadingUI:
			result = new ActionProcessCloseLoadingUI(p2);
			break;
		case ProcessType.ProcessType_CameraFadeIn:
			result = new ActionProcessCameraFadeIn(p2);
			break;
		case ProcessType.ProcessType_CameraFadeOut:
			result = new ActionProcessCameraFadeOut(p2);
			break;
		case ProcessType.ProcessType_CutSceneBegin:
			result = new ActionProcessCutSceneBegin(p2);
			break;
		case ProcessType.ProcessType_CutSceneEnd:
			result = new ActionProcessCutSceneEnd(p2);
			break;
		case ProcessType.ProcessType_BattleTreasureBoxGained:
			result = new ActionProcessBattleTreasureBoxGained(p2);
			break;
		case ProcessType.ProcessType_ExtraActive:
			result = new ActionProcessExtraActive(p2);
			break;
		case ProcessType.ProcessType_TeamActive:
			result = new ActionProcessTeamActive(p2);
			break;
		case ProcessType.ProcessType_DefaultActionActorActive:
			result = new ActionProcessDefaultActionActorActive(p2);
			break;
		case ProcessType.ProcessType_InnerSkillHead:
			result = new ActionProcessInnerSkillHead(p2);
			break;
		case ProcessType.ProcessType_InnerSkillTail:
			result = new ActionProcessInnerSkillTail(p2);
			break;
		case ProcessType.ProcessType_FacilitieChangeState:
			result = new ActionProcessFacilitieChangeState(p2);
			break;
		case ProcessType.ProcessType_ShieldRestore:
			result = new ActionProcessShieldRestore(p2);
			break;
		case ProcessType.ProcessType_ShieldBroken:
			result = new ActionProcessShieldBroken(p2);
			break;
		case ProcessType.ProcessType_SkillPredictBreak:
			result = new ActionProcessSkillPredictBreak(p2);
			break;
		case ProcessType.ProcessType_SkillPredictStart:
			result = new ActionProcessSkillPredictStart(p2);
			break;
		case ProcessType.ProcessType_SkillPredictEnd:
			result = new ActionProcessSkillPredictEnd(p2);
			break;
		case ProcessType.ProcessType_Replace:
			result = new ActionProcessReplace(p2);
			break;
		case ProcessType.ProcessType_Revive:
			result = new ActionProcessRevive(p2);
			break;
		case ProcessType.ProcessType_SceneEclipse:
			result = new ActionProcessSceneEclipse(p2);
			break;
		case ProcessType.ProcessType_SceneActorBlood:
			result = new ActionProcessSceneActorBlood(p2);
			break;
		case ProcessType.ProcessType_ResumeActorMaterial:
			result = new ActionProcessResumeActorMaterial(p2);
			break;
		case ProcessType.ProcessType_ChangeTeam:
			result = new ActionProcessChangeTeam(p2);
			break;
		case ProcessType.ProcessType_BattleCampActionStart:
			result = new ActionProcessBattleCampActionStart(p2);
			break;
		case ProcessType.ProcessType_ChangeWinCondAndDesc:
			result = new ActionProcessChangeWinCondAndDesc(p2);
			break;
		case ProcessType.ProcessType_Jump:
			result = new ActionProcessJump(p2);
			break;
		case ProcessType.ProcessType_BattleActorPropSnapshot:
			result = new ActionProcessBattleActorPropSnapshot(p2);
			break;
		case ProcessType.ProcessType_ShowTipWindow:
			result = new ActionProcessShowTipWindow(p2);
			break;
		case ProcessType.ProcessType_BuffLevel:
			result = new ActionProcessBufLevel(p2);
			break;
		case ProcessType.ProcessType_ExchangePosition:
			result = new ActionProcessExchangePosition(p2);
			break;
		case ProcessType.ProcessType_Metamorphosis:
			result = new ActionProcessMetamorphosis(p2);
			break;
		case ProcessType.ProcessType_SceneRectEclipse:
			result = new ActionProcessSceneRectEclipse(p2);
			break;
		case ProcessType.ProcessType_HpMaxUpdate:
			result = new ActionProcessHpMaxUpdate(p2);
			break;
		case ProcessType.ProcessType_ScreenEffect:
			result = new ActionProcessScreenEffect(p2);
			break;
		case ProcessType.ProcessType_ChangeBgm:
			result = new ActionProcessChangeBgm(p2);
			break;
		case ProcessType.ProcessType_ChangeOverrideAnim:
			result = new ActionProcessChangeOverrideAnim(p2);
			break;
		case ProcessType.ProcessType_ResetOverrideAnim:
			result = new ActionProcessResetOverrideAnim(p2);
			break;
		case ProcessType.ProcessType_ChangeMoveSpeedRate:
			result = new ActionProcessChangeMoveSpeedRate(p2);
			break;
		case ProcessType.ProcessType_ResetMoveSpeedRate:
			result = new ActionProcessResetMoveSpeedRate(p2);
			break;
		case ProcessType.ProcessType_WeatherLevel:
			result = new ActionProcessWeatherBufLevelUp(p2);
			break;
		case ProcessType.ProcessType_EnclosureLevel:
			result = new ActionProcessEnclosureBufLevelUp(p2);
			break;
		case ProcessType.ProcessType_ActorBuffStoreValueChange:
			result = new ActionProcessActorBuffStoreValueChange(p2);
			break;
		case ProcessType.ProcessType_PveWarFog:
			result = new ActionProcessPveWarFog(p2);
			break;
		case ProcessType.ProcessType_OnlyForwardBackward:
			result = new ActionProcessOnlyForwardBackward(p2);
			break;
		case ProcessType.ProcessType_BattleActorSignChange:
			result = new ActionProcessBattleActorSignChange(p2);
			break;
		case ProcessType.ProcessType_ShieldLifeTimeUpdate:
			result = new ActionProcessShieldLifeTimeUpdate(p2);
			break;
		case ProcessType.ProcessType_FacilitieChangeVisible:
			result = new ActionProcessFacilitieChangeVisible(p2);
			break;
		case ProcessType.ProcessType_LoopEffect:
			result = new ActionProcessLoopEffect(p2);
			break;
		case ProcessType.ProcessType_FacilitieVanish:
			result = new ActionProcessFacilitieVanish(p2);
			break;
		case ProcessType.ProcessType_SkillStageBegin:
			result = new ActionProcessSkillStageBegin(p2);
			break;
		case ProcessType.ProcessType_SkillStageEnd:
			result = new ActionProcessSkillStageEnd(p2);
			break;
		case ProcessType.ProcessType_ActionPointUpdate:
			result = new ActionProcessActionPointUpdate(p2);
			break;
		case ProcessType.ProcessType_Popup:
			result = new ActionProcessPopup(p2);
			break;
		case ProcessType.ProcessType_PutCardIntoHand:
			result = new ActionProcessPutCardIntoHand(p2);
			break;
		case ProcessType.ProcessType_CardDiscard:
			result = new ActionProcessCardDiscard(p2);
			break;
		case ProcessType.ProcessType_PlayCard:
			result = new ActionProcessPlayCard(p2);
			break;
		case ProcessType.ProcessType_PlayCardEnd:
			result = new ActionProcessPlayCardEnd(p2);
			break;
		case ProcessType.ProcessType_ProcessParallelBegin:
			result = new ActionProcessParallelBegin(p2);
			break;
		case ProcessType.ProcessType_ProcessParallelEnd:
			result = new ActionProcessParallelEnd(p2);
			break;
		case ProcessType.ProcessType_HandCardRemove:
			result = new ActionProcessHandCardRemove(p2);
			break;
		case ProcessType.ProcessType_CardManaCostUpdate:
			result = new ActionProcessCardManaCostUpdate(p2);
			break;
		case ProcessType.ProcessType_MonsterRefinerManaUpdate:
			result = new ActionProcessMonsterRefinerManaUpdate(p2);
			break;
		case ProcessType.ProcessType_MonsterRefinerUseSpell:
			result = new ActionProcessMonsterRefinerUseSpell(p2);
			break;
		case ProcessType.ProcessType_MonsterRefinerUseSpellEnd:
			result = new ActionProcessMonsterRefinerUseSpellEnd(p2);
			break;
		case ProcessType.ProcessType_PutCardIntoLib:
			result = new ActionProcessPutCardIntoLib(p2);
			break;
		case ProcessType.ProcessType_PutHandCardIntoLib:
			result = new ActionProcessPutHandCardIntoLib(p2);
			break;
		case ProcessType.ProcessType_BatchReplaceHandCard:
			result = new ActionProcessBatchReplaceHandCard(p2);
			break;
		case ProcessType.ProcessType_CardDiscover:
			result = new ActionProcessCardDiscover(p2);
			break;
		case ProcessType.ProcessType_DamageToMonsterRefiner:
			result = new ActionProcessDamageToMonsterRefiner(p2);
			break;
		case ProcessType.ProcessType_Projectile:
			result = new ActionProcessProjectile(p2);
			break;
		case ProcessType.ProcessType_SemiTransparent:
			result = new ActionProcessSemiTransparent(p2);
			break;
		case ProcessType.ProcessType_SouShen_FatigueDamage:
			result = new ActionProcessSouShenFatigueDamage(p2);
			break;
		case ProcessType.ProcessType_PlayDrama:
			result = new ActionProcessPlayDrama(p2);
			break;
		case ProcessType.ProcessType_ChangeMap:
			result = new ActionProcessChangeMap(p2);
			break;
		case ProcessType.ProcessType_UpdatePostProcess:
			result = new ActionProcessUpdatePostProcess(p2);
			break;
		case ProcessType.ProcessType_ChangeMoralePoint:
			result = new ActionProcessChangeMoralePoint(p2);
			break;
		case ProcessType.ProcessType_ShowExtraHpBarEfx:
			result = new ActionProcessShowExtraHpBarEfx(p2);
			break;
		case ProcessType.ProcessType_ExtraHpBarMaxUpdate:
			result = new ActionProcessExtraHpBarMaxUpdate(p2);
			break;
		case ProcessType.ProcessType_ShowExtraHpBarExtraSkill:
			result = new ActionProcessShowExtraHpBarExtraSkill(p2);
			break;
		case ProcessType.ProcessType_PlayVideo:
			result = new ActionProcessPlayVideo(p2);
			break;
		case ProcessType.ProcessType_ClickPos:
			result = new ActionProcessClickPos(p2);
			break;
		case ProcessType.ProcessType_GetKillExp:
			result = new ActionProcessGetKillExp(p2);
			break;
		case ProcessType.ProcessType_StartNextWave:
			result = new ActionProcessStartNextWave(p2);
			break;
		case ProcessType.ProcessType_SelectBuff:
			result = new ActionProcessSelectBuff(p2);
			break;
		case ProcessType.ProcessType_RiderShiChange:
			result = new ActionProcessRiderShiChange(p2);
			break;
		case ProcessType.ProcessType_ChangeMoraleBar:
			result = new ActionProcessChangeMoraleBar(p2);
			break;
		case ProcessType.ProcessType_ProcessInMainBattleScene:
			result = new ActionProcessInMainBattleScene(p2);
			break;
		case ProcessType.ProcessType_SixXuanXuTalismanShow:
			result = new ActionProcessSixXuanXuTalismanShow(p2);
			break;
		case ProcessType.ProcessType_SixXuanXuTalismanTask:
			result = new ActionProcessSixXuanXuTalismanTask(p2);
			break;
		default:
			throw new ArgumentOutOfRangeException("type", p1, null);
		case ProcessType.ProcessType_None:
		case ProcessType.ProcessType_CameraFade:
			break;
		}
		return result;
	}

	public static T _0024vab<T>(ProcessType p1) where T : ActionProcess
	{
		return _0024Uab(p1) as T;
	}

	private static int _0024Vab()
	{
		return Interlocked.Increment(ref _0024pW);
	}
}
