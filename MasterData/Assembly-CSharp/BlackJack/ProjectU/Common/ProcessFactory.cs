using System;
using System.Threading;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Battle.Process;

namespace BlackJack.ProjectU.Common;

public static class ProcessFactory
{
	private static readonly ActionProcessBlockBar _0024vw = new ActionProcessBlockBar(-1);

	private static int _0024Vw;

	public static ActionProcess _0024OZA(ProcessType _1)
	{
		int num = _0024PZA();
		ActionProcess result = null;
		switch (_1)
		{
		case ProcessType.ProcessType_ResetPose:
			result = new ActionProcessResetPose(num);
			break;
		case ProcessType.ProcessType_Move:
			result = new ActionProcessMove(num);
			break;
		case ProcessType.ProcessType_Wait:
			result = new ActionProcessWait(num);
			break;
		case ProcessType.ProcessType_OnHit:
			result = new ActionProcessOnHit(num);
			break;
		case ProcessType.ProcessType_Heal:
			result = new ActionProcessHeal(num);
			break;
		case ProcessType.ProcessType_Immune:
			result = new ActionProcessImmune(num);
			break;
		case ProcessType.ProcessType_Dead:
			result = new ActionProcessDead(num);
			break;
		case ProcessType.ProcessType_NormalAttack:
			result = new ActionProcessNormalAttack(num);
			break;
		case ProcessType.ProcessType_NormalAttackFast:
			result = new ActionProcessNormalAttackFast(num);
			break;
		case ProcessType.ProcessType_NormalDoubleHit:
			result = new ActionProcessNormalDoubleHit(num);
			break;
		case ProcessType.ProcessType_NormalChasingStrike:
			result = new ActionProcessNormalChasingStrike(num);
			break;
		case ProcessType.ProcessType_NormalChasingStrikeFast:
			result = new ActionProcessNormalChasingStrikeFast(num);
			break;
		case ProcessType.ProcessType_NormalFightBack:
			result = new ActionProcessNormalFightBack(num);
			break;
		case ProcessType.ProcessType_CastSkill:
			result = new ActionProcessCastSkill(num);
			break;
		case ProcessType.ProcessType_AttachBuf:
			result = new ActionProcessAttachBuf(num);
			break;
		case ProcessType.ProcessType_DetachBuf:
			result = new ActionProcessDetachBuf(num);
			break;
		case ProcessType.ProcessType_BlockBar:
			result = _0024vw;
			break;
		case ProcessType.ProcessType_TurnDir:
			result = new ActionProcessTurnDir(num);
			break;
		case ProcessType.ProcessType_SkillHead:
			result = new ActionProcessSkillHead(num);
			break;
		case ProcessType.ProcessType_PassiveMove:
			result = new ActionProcessPassiveMove(num);
			break;
		case ProcessType.ProcessType_CooperateAttack:
			result = new ActionProcessCooperateProcess(num);
			break;
		case ProcessType.ProcessType_ExtraMove:
			result = new ActionProcessExtraMove(num);
			break;
		case ProcessType.ProcessType_ExtraAction:
			result = new ActionProcessExtraAction(num);
			break;
		case ProcessType.ProcessType_ActionEnd:
			result = new ActionProcessActionEnd(num);
			break;
		case ProcessType.ProcessType_SkillTail:
			result = new ActionProcessSkillTail(num);
			break;
		case ProcessType.ProcessType_BufTriggerAnnounce:
			result = new ActionProcessBufTriggerAnnounce(num);
			break;
		case ProcessType.ProcessType_CameraShake:
			result = new ActionProcessCameraShake(num);
			break;
		case ProcessType.ProcessType_Teleport:
			result = new ActionProcessTeleport(num);
			break;
		case ProcessType.ProcessType_Summon:
			result = new ActionProcessSummon(num);
			break;
		case ProcessType.ProcessType_SummonOnceStart:
			result = new ActionProcessSummonOnceStart(num);
			break;
		case ProcessType.ProcessType_SummonOnceEnd:
			result = new ActionProcessSummonOnceEnd(num);
			break;
		case ProcessType.ProcessType_SummonGroupStart:
			result = new ActionProcessSummonGroupStart(num);
			break;
		case ProcessType.ProcessType_SummonGroupEnd:
			result = new ActionProcessSummonGroupEnd(num);
			break;
		case ProcessType.ProcessType_SkillPipelineBegin:
			result = new ActionProcessSkillPipeLineBegin(num);
			break;
		case ProcessType.ProcessType_SkillPipelineEnd:
			result = new ActionProcessSkillPipeLineEnd(num);
			break;
		case ProcessType.ProcessType_AttackBegin:
			result = new ActionProcessAttackBegin(num);
			break;
		case ProcessType.ProcessType_AttackEnd:
			result = new ActionProcessAttackEnd(num);
			break;
		case ProcessType.ProcessType_BufTriggerAroundAttackBegin:
			result = new ActionProcessBufTriggerAroundAttackBegin(num);
			break;
		case ProcessType.ProcessType_BufTriggerAroundAttackEnd:
			result = new ActionProcessBufTriggerAroundAttackEnd(num);
			break;
		case ProcessType.ProcessType_BufTriggerAnnounceGroupBegin:
			result = new ActionProcessBufTriggerAnnounceGroupBegin(num);
			break;
		case ProcessType.ProcessType_BufTriggerAnnounceGroupEnd:
			result = new ActionProcessBufTriggerAnnounceGroupEnd(num);
			break;
		case ProcessType.ProcessType_Dialog:
			result = new ActionProcessDialog(num);
			break;
		case ProcessType.ProcessType_CameraFocusPositionByTime:
			result = new ActionProcessCameraFocusPositionByTime(num);
			break;
		case ProcessType.ProcessType_CameraFocusPosition:
			result = new ActionProcessCameraFocusPosition(num);
			break;
		case ProcessType.ProcessType_CameraFocusActor:
			result = new ActionProcessCameraFocusActor(num);
			break;
		case ProcessType.ProcessType_ActorAnimation:
			result = new ActionProcessActorAnimation(num);
			break;
		case ProcessType.ProcessType_SceneActionBegin:
			result = new ActionProcessSceneActionBegin(num);
			break;
		case ProcessType.ProcessType_SceneActionEnd:
			result = new ActionProcessSceneActionEnd(num);
			break;
		case ProcessType.ProcessType_FadeIn:
			result = new ActionProcessFadeIn(num);
			break;
		case ProcessType.ProcessType_FadeOut:
			result = new ActionProcessFadeOut(num);
			break;
		case ProcessType.ProcessType_PlayMusic:
			result = new ActionProcessPlayMusic(num);
			break;
		case ProcessType.ProcessType_ActorAnimationEnd:
			result = new ActionProcessActorAnimationEnd(num);
			break;
		case ProcessType.ProcessType_Delay:
			result = new ActionProcessDelay(num);
			break;
		case ProcessType.ProcessType_MorphAnimation:
			result = new ActionProcessMorphAnimation(num);
			break;
		case ProcessType.ProcessType_MorphAnimationQueue:
			result = new ActionProcessMorphAnimationQueue(num);
			break;
		case ProcessType.ProcessType_TimeLine:
			result = new ActionProcessTimeLine(num);
			break;
		case ProcessType.ProcessType_SceneObjSetActive:
			result = new ActionProcessSceneObjSetActive(num);
			break;
		case ProcessType.ProcessType_SceneObjSetPosition:
			result = new ActionProcessSceneObjSetPosition(num);
			break;
		case ProcessType.ProcessType_SceneObjSetRotation:
			result = new ActionProcessSceneObjSetRotation(num);
			break;
		case ProcessType.ProcessType_CameraFollow:
			result = new ActionProcessCameraFollow(num);
			break;
		case ProcessType.ProcessType_Retreat:
			result = new ActionProcessRetreat(num);
			break;
		case ProcessType.ProcessType_TerrainEffect:
			result = new ActionProcessTerrainEffect(num);
			break;
		case ProcessType.ProcessType_ActorEffect:
			result = new ActionProcessActorEffect(num);
			break;
		case ProcessType.ProcessType_PlaySound:
			result = new ActionProcessPlaySound(num);
			break;
		case ProcessType.ProcessType_BindFaceTarget:
			result = new ActionProcessBindFaceTarget(num);
			break;
		case ProcessType.ProcessType_UnBindFaceTarget:
			result = new ActionProcessUnBindFaceTarget(num);
			break;
		case ProcessType.ProcessType_CloseLoadingUI:
			result = new ActionProcessCloseLoadingUI(num);
			break;
		case ProcessType.ProcessType_CameraFadeIn:
			result = new ActionProcessCameraFadeIn(num);
			break;
		case ProcessType.ProcessType_CameraFadeOut:
			result = new ActionProcessCameraFadeOut(num);
			break;
		case ProcessType.ProcessType_CutSceneBegin:
			result = new ActionProcessCutSceneBegin(num);
			break;
		case ProcessType.ProcessType_CutSceneEnd:
			result = new ActionProcessCutSceneEnd(num);
			break;
		case ProcessType.ProcessType_BattleTreasureBoxGained:
			result = new ActionProcessBattleTreasureBoxGained(num);
			break;
		case ProcessType.ProcessType_ExtraActive:
			result = new ActionProcessExtraActive(num);
			break;
		case ProcessType.ProcessType_TeamActive:
			result = new ActionProcessTeamActive(num);
			break;
		case ProcessType.ProcessType_DefaultActionActorActive:
			result = new ActionProcessDefaultActionActorActive(num);
			break;
		case ProcessType.ProcessType_InnerSkillHead:
			result = new ActionProcessInnerSkillHead(num);
			break;
		case ProcessType.ProcessType_InnerSkillTail:
			result = new ActionProcessInnerSkillTail(num);
			break;
		case ProcessType.ProcessType_FacilitieChangeState:
			result = new ActionProcessFacilitieChangeState(num);
			break;
		case ProcessType.ProcessType_ShieldRestore:
			result = new ActionProcessShieldRestore(num);
			break;
		case ProcessType.ProcessType_ShieldBroken:
			result = new ActionProcessShieldBroken(num);
			break;
		case ProcessType.ProcessType_SkillPredictBreak:
			result = new ActionProcessSkillPredictBreak(num);
			break;
		case ProcessType.ProcessType_SkillPredictStart:
			result = new ActionProcessSkillPredictStart(num);
			break;
		case ProcessType.ProcessType_SkillPredictEnd:
			result = new ActionProcessSkillPredictEnd(num);
			break;
		case ProcessType.ProcessType_Replace:
			result = new ActionProcessReplace(num);
			break;
		case ProcessType.ProcessType_Revive:
			result = new ActionProcessRevive(num);
			break;
		case ProcessType.ProcessType_SceneEclipse:
			result = new ActionProcessSceneEclipse(num);
			break;
		case ProcessType.ProcessType_SceneActorBlood:
			result = new ActionProcessSceneActorBlood(num);
			break;
		case ProcessType.ProcessType_ResumeActorMaterial:
			result = new ActionProcessResumeActorMaterial(num);
			break;
		case ProcessType.ProcessType_ChangeTeam:
			result = new ActionProcessChangeTeam(num);
			break;
		case ProcessType.ProcessType_BattleCampActionStart:
			result = new ActionProcessBattleCampActionStart(num);
			break;
		case ProcessType.ProcessType_ChangeWinCondAndDesc:
			result = new ActionProcessChangeWinCondAndDesc(num);
			break;
		case ProcessType.ProcessType_Jump:
			result = new ActionProcessJump(num);
			break;
		case ProcessType.ProcessType_BattleActorPropSnapshot:
			result = new ActionProcessBattleActorPropSnapshot(num);
			break;
		case ProcessType.ProcessType_ShowTipWindow:
			result = new ActionProcessShowTipWindow(num);
			break;
		case ProcessType.ProcessType_BuffLevel:
			result = new ActionProcessBufLevel(num);
			break;
		case ProcessType.ProcessType_ExchangePosition:
			result = new ActionProcessExchangePosition(num);
			break;
		case ProcessType.ProcessType_Metamorphosis:
			result = new ActionProcessMetamorphosis(num);
			break;
		case ProcessType.ProcessType_SceneRectEclipse:
			result = new ActionProcessSceneRectEclipse(num);
			break;
		case ProcessType.ProcessType_HpMaxUpdate:
			result = new ActionProcessHpMaxUpdate(num);
			break;
		case ProcessType.ProcessType_ScreenEffect:
			result = new ActionProcessScreenEffect(num);
			break;
		case ProcessType.ProcessType_ChangeBgm:
			result = new ActionProcessChangeBgm(num);
			break;
		case ProcessType.ProcessType_ChangeOverrideAnim:
			result = new ActionProcessChangeOverrideAnim(num);
			break;
		case ProcessType.ProcessType_ResetOverrideAnim:
			result = new ActionProcessResetOverrideAnim(num);
			break;
		case ProcessType.ProcessType_ChangeMoveSpeedRate:
			result = new ActionProcessChangeMoveSpeedRate(num);
			break;
		case ProcessType.ProcessType_ResetMoveSpeedRate:
			result = new ActionProcessResetMoveSpeedRate(num);
			break;
		case ProcessType.ProcessType_WeatherLevel:
			result = new ActionProcessWeatherBufLevelUp(num);
			break;
		case ProcessType.ProcessType_EnclosureLevel:
			result = new ActionProcessEnclosureBufLevelUp(num);
			break;
		case ProcessType.ProcessType_ActorBuffStoreValueChange:
			result = new ActionProcessActorBuffStoreValueChange(num);
			break;
		case ProcessType.ProcessType_PveWarFog:
			result = new ActionProcessPveWarFog(num);
			break;
		case ProcessType.ProcessType_OnlyForwardBackward:
			result = new ActionProcessOnlyForwardBackward(num);
			break;
		case ProcessType.ProcessType_BattleActorSignChange:
			result = new ActionProcessBattleActorSignChange(num);
			break;
		case ProcessType.ProcessType_ShieldLifeTimeUpdate:
			result = new ActionProcessShieldLifeTimeUpdate(num);
			break;
		case ProcessType.ProcessType_FacilitieChangeVisible:
			result = new ActionProcessFacilitieChangeVisible(num);
			break;
		case ProcessType.ProcessType_LoopEffect:
			result = new ActionProcessLoopEffect(num);
			break;
		case ProcessType.ProcessType_FacilitieVanish:
			result = new ActionProcessFacilitieVanish(num);
			break;
		case ProcessType.ProcessType_SkillStageBegin:
			result = new ActionProcessSkillStageBegin(num);
			break;
		case ProcessType.ProcessType_SkillStageEnd:
			result = new ActionProcessSkillStageEnd(num);
			break;
		case ProcessType.ProcessType_ActionPointUpdate:
			result = new ActionProcessActionPointUpdate(num);
			break;
		case ProcessType.ProcessType_Popup:
			result = new ActionProcessPopup(num);
			break;
		case ProcessType.ProcessType_PutCardIntoHand:
			result = new ActionProcessPutCardIntoHand(num);
			break;
		case ProcessType.ProcessType_CardDiscard:
			result = new ActionProcessCardDiscard(num);
			break;
		case ProcessType.ProcessType_PlayCard:
			result = new ActionProcessPlayCard(num);
			break;
		case ProcessType.ProcessType_PlayCardEnd:
			result = new ActionProcessPlayCardEnd(num);
			break;
		case ProcessType.ProcessType_ProcessParallelBegin:
			result = new ActionProcessParallelBegin(num);
			break;
		case ProcessType.ProcessType_ProcessParallelEnd:
			result = new ActionProcessParallelEnd(num);
			break;
		case ProcessType.ProcessType_HandCardRemove:
			result = new ActionProcessHandCardRemove(num);
			break;
		case ProcessType.ProcessType_CardManaCostUpdate:
			result = new ActionProcessCardManaCostUpdate(num);
			break;
		case ProcessType.ProcessType_MonsterRefinerManaUpdate:
			result = new ActionProcessMonsterRefinerManaUpdate(num);
			break;
		case ProcessType.ProcessType_MonsterRefinerUseSpell:
			result = new ActionProcessMonsterRefinerUseSpell(num);
			break;
		case ProcessType.ProcessType_MonsterRefinerUseSpellEnd:
			result = new ActionProcessMonsterRefinerUseSpellEnd(num);
			break;
		case ProcessType.ProcessType_PutCardIntoLib:
			result = new ActionProcessPutCardIntoLib(num);
			break;
		case ProcessType.ProcessType_PutHandCardIntoLib:
			result = new ActionProcessPutHandCardIntoLib(num);
			break;
		case ProcessType.ProcessType_BatchReplaceHandCard:
			result = new ActionProcessBatchReplaceHandCard(num);
			break;
		case ProcessType.ProcessType_CardDiscover:
			result = new ActionProcessCardDiscover(num);
			break;
		case ProcessType.ProcessType_DamageToMonsterRefiner:
			result = new ActionProcessDamageToMonsterRefiner(num);
			break;
		case ProcessType.ProcessType_Projectile:
			result = new ActionProcessProjectile(num);
			break;
		case ProcessType.ProcessType_SemiTransparent:
			result = new ActionProcessSemiTransparent(num);
			break;
		case ProcessType.ProcessType_SouShen_FatigueDamage:
			result = new ActionProcessSouShenFatigueDamage(num);
			break;
		case ProcessType.ProcessType_PlayDrama:
			result = new ActionProcessPlayDrama(num);
			break;
		case ProcessType.ProcessType_ChangeMap:
			result = new ActionProcessChangeMap(num);
			break;
		case ProcessType.ProcessType_UpdatePostProcess:
			result = new ActionProcessUpdatePostProcess(num);
			break;
		case ProcessType.ProcessType_ChangeMoralePoint:
			result = new ActionProcessChangeMoralePoint(num);
			break;
		case ProcessType.ProcessType_ShowExtraHpBarEfx:
			result = new ActionProcessShowExtraHpBarEfx(num);
			break;
		case ProcessType.ProcessType_ExtraHpBarMaxUpdate:
			result = new ActionProcessExtraHpBarMaxUpdate(num);
			break;
		case ProcessType.ProcessType_ShowExtraHpBarExtraSkill:
			result = new ActionProcessShowExtraHpBarExtraSkill(num);
			break;
		case ProcessType.ProcessType_PlayVideo:
			result = new ActionProcessPlayVideo(num);
			break;
		case ProcessType.ProcessType_ClickPos:
			result = new ActionProcessClickPos(num);
			break;
		case ProcessType.ProcessType_GetKillExp:
			result = new ActionProcessGetKillExp(num);
			break;
		case ProcessType.ProcessType_StartNextWave:
			result = new ActionProcessStartNextWave(num);
			break;
		case ProcessType.ProcessType_SelectBuff:
			result = new ActionProcessSelectBuff(num);
			break;
		case ProcessType.ProcessType_RiderShiChange:
			result = new ActionProcessRiderShiChange(num);
			break;
		case ProcessType.ProcessType_ChangeMoraleBar:
			result = new ActionProcessChangeMoraleBar(num);
			break;
		case ProcessType.ProcessType_ProcessInMainBattleScene:
			result = new ActionProcessInMainBattleScene(num);
			break;
		case ProcessType.ProcessType_SixXuanXuTalismanShow:
			result = new ActionProcessSixXuanXuTalismanShow(num);
			break;
		case ProcessType.ProcessType_SixXuanXuTalismanTask:
			result = new ActionProcessSixXuanXuTalismanTask(num);
			break;
		default:
			throw new ArgumentOutOfRangeException("type", _1, null);
		case ProcessType.ProcessType_None:
		case ProcessType.ProcessType_CameraFade:
			break;
		}
		return result;
	}

	public static T _0024pZA<T>(ProcessType _1) where T : ActionProcess
	{
		return _0024OZA(_1) as T;
	}

	private static int _0024PZA()
	{
		return Interlocked.Increment(ref _0024Vw);
	}
}
