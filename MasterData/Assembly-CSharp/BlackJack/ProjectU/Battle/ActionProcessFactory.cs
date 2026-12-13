using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public static class ActionProcessFactory
{
	private class Analyzer
	{
		public delegate ProcessClip FuncOnAnalyze(ActionProcess _1);

		private FuncOnAnalyze m_funcOnAnalyze;

		public Analyzer(FuncOnAnalyze _1)
		{
			m_funcOnAnalyze = _1;
		}

		public ProcessClip Analyze(ActionProcess _1)
		{
			return m_funcOnAnalyze(_1);
		}
	}

	private static Dictionary<int, Analyzer> m_analyzerMap;

	static ActionProcessFactory()
	{
		m_analyzerMap = new Dictionary<int, Analyzer>();
		m_analyzerMap.Add(39, new Analyzer(OnAnalyzeCameraFocusPosition));
		m_analyzerMap.Add(38, new Analyzer(OnAnalyzeCameraFocusPositionByTime));
		m_analyzerMap.Add(40, new Analyzer(OnAnalyzeCameraFocusActor));
		m_analyzerMap.Add(48, new Analyzer(OnAnalyzeDelay));
		m_analyzerMap.Add(61, new Analyzer(OnCutSceneBegin));
		m_analyzerMap.Add(62, new Analyzer(OnCutSceneEnd));
		m_analyzerMap.Add(16, new Analyzer(OnTurnDir));
		m_analyzerMap.Add(37, new Analyzer(OnDialog));
		m_analyzerMap.Add(120, new Analyzer(OnPopup));
		m_analyzerMap.Add(66, new Analyzer(OnDefaultActionActorActive));
		m_analyzerMap.Add(25, new Analyzer(OnBufTriggerAnnounce));
	}

	private static ProcessClip OnDefaultActionActorActive(ActionProcess _1)
	{
		bool flag = false;
		ActionProcessDefaultActionActorActive actionProcessDefaultActionActorActive = _1 as ActionProcessDefaultActionActorActive;
		int num = actionProcessDefaultActionActorActive.m_actor._0024AFC();
		if (TeamUtility.IsHostTeamActorId(actionProcessDefaultActionActorActive.m_actor._0024AFC()))
		{
			bool flag2 = false;
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num);
			if (actor != null && actor.BattleActor._0024MjC())
			{
				flag2 = true;
			}
			Grid2D _2;
			if (flag2)
			{
				if (BattleStaticVar.extraActionProcess != null)
				{
					flag = true;
				}
				else if (BattleStaticVar.extraMoveProcess != null)
				{
					flag = true;
				}
			}
			else if (BattleStaticVar.forceNextActionActorId > 0)
			{
				SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(BattleStaticVar.forceNextActionActorId);
				if (sceneActor != null && !sceneActor.BattleActorInfo._0024Wtb())
				{
					flag = true;
					num = BattleStaticVar.forceNextActionActorId;
				}
				BattleStaticVar.forceNextActionActorId = 0;
			}
			else if (BattleStaticVar.extraActiveProcess != null)
			{
				num = BattleStaticVar.extraActiveProcess.m_owner._0024AFC();
			}
			else if (MonoSingleton<BattleSceneCameraManager>.Instance.GetGrid2DByScreenPosition(new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f), out _2))
			{
				List<BattleActorInfo> allActorByTeam = BattleActorInfoManager.Instance.GetAllActorByTeam(TeamUtility.GetHostTeam());
				int num2 = -1;
				Grid2D grid2D = default;
				for (int i = 0; i < allActorByTeam.Count; i++)
				{
					BattleActorInfo battleActorInfo = allActorByTeam.get_Item(i);
					if ((battleActorInfo.BattleActor == null || !battleActorInfo.BattleActor._0024kIC()) && battleActorInfo._0024wtb() && battleActorInfo._0024Vtb() && !battleActorInfo._0024xtb() && (num2 < 0 || Grid2D._0024afb(battleActorInfo.Location, _2) < Grid2D._0024afb(grid2D, _2)))
					{
						num2 = battleActorInfo.ActorId;
						grid2D = battleActorInfo.Location;
					}
				}
				if (num2 > 0)
				{
					num = num2;
				}
			}
		}
		BattleStaticVar.extraActiveProcess = null;
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		if (BattleStaticVar.extraActionProcess != null)
		{
			SceneActorBase sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor(num);
			sequenceProcessClip.Add(BattleHelper._0024xub(sceneActor2, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ExtraActionAnnounceFromBuf)));
		}
		else if (BattleStaticVar.extraMoveProcess != null)
		{
			SceneActorBase sceneActor3 = BattleSceneActorManager.Instance.GetSceneActor(num);
			sequenceProcessClip.Add(BattleHelper._0024xub(sceneActor3, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ExtraMoveAnnounceFromBuf)));
		}
		BattleStaticVar.actionActorId = num;
		DefaultActionActorActiveProcessClip defaultActionActorActiveProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<DefaultActionActorActiveProcessClip>();
		defaultActionActorActiveProcessClip.actorId = num;
		defaultActionActorActiveProcessClip.isNeedAnnounce = !flag;
		defaultActionActorActiveProcessClip.isForceActiveInSouShen = actionProcessDefaultActionActorActive.m_isForce;
		BattleStaticVar.extraActionProcess = null;
		BattleStaticVar.extraMoveProcess = null;
		sequenceProcessClip.Add(defaultActionActorActiveProcessClip);
		if (BattleStaticVar.actionOnProcessAfterNextFocus != null)
		{
			sequenceProcessClip.Add(CallbackProcessClip.Create(BattleStaticVar.actionOnProcessAfterNextFocus));
			BattleStaticVar.actionOnProcessAfterNextFocus = null;
		}
		return sequenceProcessClip;
	}

	private static ProcessClip OnBufTriggerAnnounce(ActionProcess _1)
	{
		ActionProcessBufTriggerAnnounce actionProcessBufTriggerAnnounce = _1 as ActionProcessBufTriggerAnnounce;
		SceneActorBase actor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessBufTriggerAnnounce.m_owner._0024AFC());
		if (actor == null)
		{
			return null;
		}
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		sequenceProcessClip.funcOnCustomCheckCanStart = () => actor.IsVisible;
		sequenceProcessClip.Add(CallbackProcessClip.Create(() =>
		{
			Singleton<EventManager>.Instance._0024wNb<ActionProcess, Action>(EventID.CombatUIShowDetail, _1, null);
		}));
		ProcessClip processClip = BattleHelper._0024xub(actor, actionProcessBufTriggerAnnounce.m_triggerBufId);
		if (processClip != null)
		{
			CameraFocusPosProcessClip cameraFocusPosProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraFocusPosProcessClip>();
			cameraFocusPosProcessClip.lookAtTrans = actor.transform;
			cameraFocusPosProcessClip.Speed = 25f;
			sequenceProcessClip.Add(cameraFocusPosProcessClip);
			sequenceProcessClip.Add(processClip);
		}
		return sequenceProcessClip;
	}

	private static ProcessClip OnDialog(ActionProcess _1)
	{
		ActionProcessDialog actionProcessDialog = _1 as ActionProcessDialog;
		DialogProcessClip dialogProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<DialogProcessClip>();
		dialogProcessClip.DialogId = actionProcessDialog.m_dialogId;
		dialogProcessClip.DialogType = actionProcessDialog.m_dialogType;
		return dialogProcessClip;
	}

	private static ProcessClip OnPopup(ActionProcess _1)
	{
		ActionProcessPopup actionProcessPopup = _1 as ActionProcessPopup;
		PopupProcessClip popupProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<PopupProcessClip>();
		popupProcessClip.PopupType = actionProcessPopup.m_popupType;
		popupProcessClip.PopupId = actionProcessPopup.m_popupId;
		return popupProcessClip;
	}

	private static ProcessClip OnCutSceneBegin(ActionProcess _1)
	{
		CutSceneProcessClip cutSceneProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CutSceneProcessClip>();
		cutSceneProcessClip.isBegin = true;
		return cutSceneProcessClip;
	}

	private static ProcessClip OnCutSceneEnd(ActionProcess _1)
	{
		CutSceneProcessClip cutSceneProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CutSceneProcessClip>();
		cutSceneProcessClip.isBegin = false;
		return cutSceneProcessClip;
	}

	private static ProcessClip OnTurnDir(ActionProcess _1)
	{
		ActionProcessTurnDir actionProcessTurnDir = _1 as ActionProcessTurnDir;
		TurnDirProcessClip turnDirProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<TurnDirProcessClip>();
		turnDirProcessClip.actorId = _1.m_owner._0024AFC();
		if (actionProcessTurnDir != null)
		{
			turnDirProcessClip.duration = actionProcessTurnDir.m_duration;
			turnDirProcessClip.isNeedTurnDirAnimation = actionProcessTurnDir.m_isNeedTurnDirAnimation;
			turnDirProcessClip.targetGrid = actionProcessTurnDir.m_grid;
			turnDirProcessClip.isImmediate = actionProcessTurnDir.m_immediatelyEnd;
		}
		return turnDirProcessClip;
	}

	private static ProcessClip OnAnalyzeDelay(ActionProcess _1)
	{
		ActionProcessDelay actionProcessDelay = _1 as ActionProcessDelay;
		DelayProcessClip delayProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<DelayProcessClip>();
		delayProcessClip.delayTime = (float)actionProcessDelay.m_delayTime / 1000f;
		delayProcessClip.ignoreTimeScale = actionProcessDelay.m_ignoreTimeScale;
		return delayProcessClip;
	}

	private static ProcessClip OnAnalyzeCameraFocusPositionByTime(ActionProcess _1)
	{
		ActionProcessCameraFocusPositionByTime actionProcessCameraFocusPositionByTime = _1 as ActionProcessCameraFocusPositionByTime;
		CameraFocusPosByTimeProcessClip cameraFocusPosByTimeProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraFocusPosByTimeProcessClip>();
		cameraFocusPosByTimeProcessClip.lookAtPos = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid(actionProcessCameraFocusPositionByTime.m_position.X, actionProcessCameraFocusPositionByTime.m_position.Y);
		cameraFocusPosByTimeProcessClip.Time = actionProcessCameraFocusPositionByTime.m_time;
		cameraFocusPosByTimeProcessClip.ImmediatelyEnd = actionProcessCameraFocusPositionByTime.m_immediatelyEnd;
		return cameraFocusPosByTimeProcessClip;
	}

	private static ProcessClip OnAnalyzeCameraFocusPosition(ActionProcess _1)
	{
		ActionProcessCameraFocusPosition actionProcessCameraFocusPosition = _1 as ActionProcessCameraFocusPosition;
		CameraFocusPosProcessClip cameraFocusPosProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraFocusPosProcessClip>();
		cameraFocusPosProcessClip.lookAtPos = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid(actionProcessCameraFocusPosition.m_position.X, actionProcessCameraFocusPosition.m_position.Y);
		cameraFocusPosProcessClip.Speed = actionProcessCameraFocusPosition.m_speed;
		cameraFocusPosProcessClip.ImmediatelyEnd = actionProcessCameraFocusPosition.m_immediatelyEnd;
		return cameraFocusPosProcessClip;
	}

	private static ProcessClip OnAnalyzeCameraFocusActor(ActionProcess _1)
	{
		ActionProcessCameraFocusActor actionProcessCameraFocusActor = _1 as ActionProcessCameraFocusActor;
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessCameraFocusActor.m_actorId);
		if (sceneActor == null)
		{
			return null;
		}
		CameraFocusPosProcessClip cameraFocusPosProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<CameraFocusPosProcessClip>();
		cameraFocusPosProcessClip.lookAtTrans = sceneActor.transform;
		cameraFocusPosProcessClip.Speed = actionProcessCameraFocusActor.m_speed;
		cameraFocusPosProcessClip.ImmediatelyEnd = actionProcessCameraFocusActor.m_immediatelyEnd;
		return cameraFocusPosProcessClip;
	}

	public static ProcessClip CreateProcessClip(ActionProcess _1)
	{
		Analyzer value = null;
		if (m_analyzerMap.TryGetValue((int)_1.Type, out value))
		{
			return value.Analyze(_1);
		}
		ActionProcessClip actionProcessClip = CreateActionProcessClip(_1.Type);
		if (actionProcessClip != null)
		{
			actionProcessClip.SetActionProcess(_1);
			if (actionProcessClip is SummonProcessClip summonProcessClip)
			{
				summonProcessClip.PrepareFacility();
			}
			return actionProcessClip;
		}
		return null;
	}

	private static ActionProcessClip CreateActionProcessClip(ProcessType _1)
	{
		switch (_1)
		{
		case ProcessType.ProcessType_OnHit:
			return Singleton<ClassPoolManager>.Instance.Fetch<OnHitProcessClip>();
		case ProcessType.ProcessType_Heal:
			return Singleton<ClassPoolManager>.Instance.Fetch<HealProcessClip>();
		case ProcessType.ProcessType_Dead:
			return Singleton<ClassPoolManager>.Instance.Fetch<DeadProcessClip>();
		case ProcessType.ProcessType_AttachBuf:
			return Singleton<ClassPoolManager>.Instance.Fetch<AttachBufProcessClip>();
		case ProcessType.ProcessType_BuffLevel:
			return Singleton<ClassPoolManager>.Instance.Fetch<BufLevelProcessClip>();
		case ProcessType.ProcessType_ActionEnd:
			return Singleton<ClassPoolManager>.Instance.Fetch<ActionEndProcessClip>();
		case ProcessType.ProcessType_ResetPose:
			return Singleton<ClassPoolManager>.Instance.Fetch<ResetPoseProcessClip>();
		case ProcessType.ProcessType_Wait:
			return Singleton<ClassPoolManager>.Instance.Fetch<WaitProcessClip>();
		case ProcessType.ProcessType_DetachBuf:
			return Singleton<ClassPoolManager>.Instance.Fetch<DetachBufProcessClip>();
		case ProcessType.ProcessType_ExtraAction:
			return Singleton<ClassPoolManager>.Instance.Fetch<ExtraActionProcessClip>();
		case ProcessType.ProcessType_ExtraMove:
			return Singleton<ClassPoolManager>.Instance.Fetch<ExtraMoveProcessClip>();
		case ProcessType.ProcessType_ActorAnimation:
			return Singleton<ClassPoolManager>.Instance.Fetch<ActorAnimationProcessClip>();
		case ProcessType.ProcessType_ActorAnimationEnd:
			return Singleton<ClassPoolManager>.Instance.Fetch<ActorAnimationEndProcessClip>();
		case ProcessType.ProcessType_Teleport:
			return Singleton<ClassPoolManager>.Instance.Fetch<TeleportProcessClip>();
		case ProcessType.ProcessType_Summon:
			return Singleton<ClassPoolManager>.Instance.Fetch<SummonProcessClip>();
		case ProcessType.ProcessType_CameraFollow:
			return Singleton<ClassPoolManager>.Instance.Fetch<CameraFollowProcessClip>();
		case ProcessType.ProcessType_ActorEffect:
			return Singleton<ClassPoolManager>.Instance.Fetch<ActorEffectProcessClip>();
		case ProcessType.ProcessType_TerrainEffect:
			return Singleton<ClassPoolManager>.Instance.Fetch<TerrainEffectProcessClip>();
		case ProcessType.ProcessType_FadeIn:
		case ProcessType.ProcessType_FadeOut:
			return Singleton<ClassPoolManager>.Instance.Fetch<FadeProcessClip>();
		case ProcessType.ProcessType_PassiveMove:
			return Singleton<ClassPoolManager>.Instance.Fetch<PassiveMoveProcessClip>();
		case ProcessType.ProcessType_BindFaceTarget:
		case ProcessType.ProcessType_UnBindFaceTarget:
			return Singleton<ClassPoolManager>.Instance.Fetch<BindFaceTargetProcessClip>();
		case ProcessType.ProcessType_Retreat:
			return Singleton<ClassPoolManager>.Instance.Fetch<RetreatProcessClip>();
		case ProcessType.ProcessType_CloseLoadingUI:
			return Singleton<ClassPoolManager>.Instance.Fetch<CloseLoadingUIProcessClip>();
		case ProcessType.ProcessType_CameraFadeIn:
		case ProcessType.ProcessType_CameraFadeOut:
			return Singleton<ClassPoolManager>.Instance.Fetch<CameraFadeProcessClip>();
		case ProcessType.ProcessType_TimeLine:
			return Singleton<ClassPoolManager>.Instance.Fetch<TimeLineProcessClip>();
		case ProcessType.ProcessType_MorphAnimation:
			return Singleton<ClassPoolManager>.Instance.Fetch<MorphAnimationProcessClip>();
		case ProcessType.ProcessType_MorphAnimationQueue:
			return Singleton<ClassPoolManager>.Instance.Fetch<MorphAnimationQueueProcessClip>();
		case ProcessType.ProcessType_CameraShake:
			return Singleton<ClassPoolManager>.Instance.Fetch<CameraShakeProcessClip>();
		case ProcessType.ProcessType_PlaySound:
			return Singleton<ClassPoolManager>.Instance.Fetch<PlaySoundProcessClip>();
		case ProcessType.ProcessType_PlayMusic:
			return Singleton<ClassPoolManager>.Instance.Fetch<PlayMusicProcessClip>();
		case ProcessType.ProcessType_BattleTreasureBoxGained:
			return Singleton<ClassPoolManager>.Instance.Fetch<TreasureBoxGainedProcessClip>();
		case ProcessType.ProcessType_ExtraActive:
			return Singleton<ClassPoolManager>.Instance.Fetch<ExtraActiveProcessClip>();
		case ProcessType.ProcessType_FacilitieChangeState:
			return Singleton<ClassPoolManager>.Instance.Fetch<FacilitieChangeStateProcessClip>();
		case ProcessType.ProcessType_Replace:
			return Singleton<ClassPoolManager>.Instance.Fetch<ReplaceProcessClip>();
		case ProcessType.ProcessType_SkillPredictStart:
			return Singleton<ClassPoolManager>.Instance.Fetch<SkillPredictStartProcessClip>();
		case ProcessType.ProcessType_SkillPredictBreak:
			return Singleton<ClassPoolManager>.Instance.Fetch<SkillPredictBreakProcessClip>();
		case ProcessType.ProcessType_SkillPredictEnd:
			return Singleton<ClassPoolManager>.Instance.Fetch<SkillPredictEndProcessClip>();
		case ProcessType.ProcessType_ShieldBroken:
			return Singleton<ClassPoolManager>.Instance.Fetch<ShieldBrokenProcessClip>();
		case ProcessType.ProcessType_ShieldRestore:
			return Singleton<ClassPoolManager>.Instance.Fetch<ShieldRestoreProcessClip>();
		case ProcessType.ProcessType_SceneEclipse:
			return Singleton<ClassPoolManager>.Instance.Fetch<SceneEclipseProcessClip>();
		case ProcessType.ProcessType_SceneActorBlood:
			return Singleton<ClassPoolManager>.Instance.Fetch<SceneActorBloodProcessClip>();
		case ProcessType.ProcessType_ResumeActorMaterial:
			return Singleton<ClassPoolManager>.Instance.Fetch<ResumeActorMaterialProcessClip>();
		case ProcessType.ProcessType_ChangeTeam:
			return Singleton<ClassPoolManager>.Instance.Fetch<ChangeTeamProcessClip>();
		case ProcessType.ProcessType_Immune:
			return Singleton<ClassPoolManager>.Instance.Fetch<ImmuneProcessClip>();
		case ProcessType.ProcessType_BattleActorPropSnapshot:
			return Singleton<ClassPoolManager>.Instance.Fetch<BattleActorPropSnapshotActionClip>();
		case ProcessType.ProcessType_BattleCampActionStart:
			return Singleton<ClassPoolManager>.Instance.Fetch<BattleCampActionStartProcessClip>();
		case ProcessType.ProcessType_SceneObjSetActive:
			return Singleton<ClassPoolManager>.Instance.Fetch<SceneObjSetActiveProcessClip>();
		case ProcessType.ProcessType_SceneObjSetPosition:
			return Singleton<ClassPoolManager>.Instance.Fetch<SceneObjSetPositionProcessClip>();
		case ProcessType.ProcessType_SceneObjSetRotation:
			return Singleton<ClassPoolManager>.Instance.Fetch<SceneObjSetRotationProcessClip>();
		case ProcessType.ProcessType_TeamActive:
			return Singleton<ClassPoolManager>.Instance.Fetch<BattleTeamActiveProcessClip>();
		case ProcessType.ProcessType_ShowTipWindow:
			return Singleton<ClassPoolManager>.Instance.Fetch<ShowTipWindowProcessClip>();
		case ProcessType.ProcessType_ExchangePosition:
			return Singleton<ClassPoolManager>.Instance.Fetch<ExchangePositionProcessClip>();
		case ProcessType.ProcessType_ChangeWinCondAndDesc:
			return Singleton<ClassPoolManager>.Instance.Fetch<ChangeWinCondAndDescProcessClip>();
		case ProcessType.ProcessType_SceneRectEclipse:
			return Singleton<ClassPoolManager>.Instance.Fetch<SceneRectEclipseProcessClip>();
		case ProcessType.ProcessType_Metamorphosis:
			return Singleton<ClassPoolManager>.Instance.Fetch<MetamorphosisProcessClip>();
		case ProcessType.ProcessType_HpMaxUpdate:
			return Singleton<ClassPoolManager>.Instance.Fetch<HpMaxUpdateProcessClip>();
		case ProcessType.ProcessType_ScreenEffect:
			return Singleton<ClassPoolManager>.Instance.Fetch<ScreenEffectProcessClip>();
		case ProcessType.ProcessType_ChangeBgm:
			return Singleton<ClassPoolManager>.Instance.Fetch<ChangeBgmProcessClip>();
		case ProcessType.ProcessType_ChangeOverrideAnim:
			return Singleton<ClassPoolManager>.Instance.Fetch<ChangeOverrideAnimProcessClip>();
		case ProcessType.ProcessType_ResetOverrideAnim:
			return Singleton<ClassPoolManager>.Instance.Fetch<ResetOverrideAnimProcessClip>();
		case ProcessType.ProcessType_ChangeMoveSpeedRate:
			return Singleton<ClassPoolManager>.Instance.Fetch<ChangeMoveSpeedRateProcessClip>();
		case ProcessType.ProcessType_ResetMoveSpeedRate:
			return Singleton<ClassPoolManager>.Instance.Fetch<ResetMoveSpeedRateProcessClip>();
		case ProcessType.ProcessType_WeatherLevel:
			return Singleton<ClassPoolManager>.Instance.Fetch<WeatherBufLevelUpProcessClip>();
		case ProcessType.ProcessType_EnclosureLevel:
			return Singleton<ClassPoolManager>.Instance.Fetch<EnclosureBufLevelUpProcessClip>();
		case ProcessType.ProcessType_ActorBuffStoreValueChange:
			return Singleton<ClassPoolManager>.Instance.Fetch<ActorBuffStoreValueChangeProcessClip>();
		case ProcessType.ProcessType_PveWarFog:
			return Singleton<ClassPoolManager>.Instance.Fetch<PveWarFogProcessClip>();
		case ProcessType.ProcessType_OnlyForwardBackward:
			return Singleton<ClassPoolManager>.Instance.Fetch<OnlyForwardBackwardProcessClip>();
		case ProcessType.ProcessType_BattleActorSignChange:
			return Singleton<ClassPoolManager>.Instance.Fetch<BattleActorSignChangeProcessClip>();
		case ProcessType.ProcessType_ShieldLifeTimeUpdate:
			return Singleton<ClassPoolManager>.Instance.Fetch<ShieldLifeTimeUpdateProcessClip>();
		case ProcessType.ProcessType_FacilitieChangeVisible:
			return Singleton<ClassPoolManager>.Instance.Fetch<ActionProcessFacilitieChangeVisibleClip>();
		case ProcessType.ProcessType_LoopEffect:
			return Singleton<ClassPoolManager>.Instance.Fetch<LoopEffectProcessClip>();
		case ProcessType.ProcessType_FacilitieVanish:
			return Singleton<ClassPoolManager>.Instance.Fetch<FacilitieVanishProcessClip>();
		case ProcessType.ProcessType_SkillStageBegin:
			return Singleton<ClassPoolManager>.Instance.Fetch<SkillStageBeginProcessClip>();
		case ProcessType.ProcessType_SkillStageEnd:
			return Singleton<ClassPoolManager>.Instance.Fetch<SkillStageEndProcessClip>();
		case ProcessType.ProcessType_ActionPointUpdate:
			return Singleton<ClassPoolManager>.Instance.Fetch<ActionPointUpdateProcessClip>();
		case ProcessType.ProcessType_PutCardIntoHand:
			return Singleton<ClassPoolManager>.Instance.Fetch<PutCardIntoHandProcessClip>();
		case ProcessType.ProcessType_CardDiscard:
			return Singleton<ClassPoolManager>.Instance.Fetch<CardDiscardProcessClip>();
		case ProcessType.ProcessType_PlayCard:
			return Singleton<ClassPoolManager>.Instance.Fetch<PlayCardProcessClip>();
		case ProcessType.ProcessType_HandCardRemove:
			return Singleton<ClassPoolManager>.Instance.Fetch<HandCardRemoveProcessClip>();
		case ProcessType.ProcessType_CardManaCostUpdate:
			return Singleton<ClassPoolManager>.Instance.Fetch<CardManaCostUpdateProcessClip>();
		case ProcessType.ProcessType_MonsterRefinerManaUpdate:
			return Singleton<ClassPoolManager>.Instance.Fetch<MonsterRefinerManaUpdateProcessClip>();
		case ProcessType.ProcessType_MonsterRefinerUseSpell:
			return Singleton<ClassPoolManager>.Instance.Fetch<MonsterRefinerUseSpellProcessClip>();
		case ProcessType.ProcessType_PutCardIntoLib:
			return Singleton<ClassPoolManager>.Instance.Fetch<PutCardIntoLibProcessClip>();
		case ProcessType.ProcessType_PutHandCardIntoLib:
			return Singleton<ClassPoolManager>.Instance.Fetch<PutHandCardIntoLibProcessClip>();
		case ProcessType.ProcessType_PlayCardEnd:
			return Singleton<ClassPoolManager>.Instance.Fetch<PlayCardEndProcessClip>();
		case ProcessType.ProcessType_MonsterRefinerUseSpellEnd:
			return Singleton<ClassPoolManager>.Instance.Fetch<MonsterRefinerUseSpellEndProcessClip>();
		case ProcessType.ProcessType_BatchReplaceHandCard:
			return Singleton<ClassPoolManager>.Instance.Fetch<BatchReplaceHandCardProcessClip>();
		case ProcessType.ProcessType_DamageToMonsterRefiner:
			return Singleton<ClassPoolManager>.Instance.Fetch<DamageToMonsterRefinerProcessClip>();
		case ProcessType.ProcessType_Projectile:
			return Singleton<ClassPoolManager>.Instance.Fetch<ProjectileProcessClip>();
		case ProcessType.ProcessType_SemiTransparent:
			return Singleton<ClassPoolManager>.Instance.Fetch<SemiTransparentClip>();
		case ProcessType.ProcessType_SouShen_FatigueDamage:
			return Singleton<ClassPoolManager>.Instance.Fetch<FatigueDamageProcessClip>();
		case ProcessType.ProcessType_PlayDrama:
			return Singleton<ClassPoolManager>.Instance.Fetch<PlayDramaProcessClip>();
		case ProcessType.ProcessType_ChangeMap:
			return Singleton<ClassPoolManager>.Instance.Fetch<ChangeSceneProcessClip>();
		case ProcessType.ProcessType_UpdatePostProcess:
			return Singleton<ClassPoolManager>.Instance.Fetch<ChangePostProcessClip>();
		case ProcessType.ProcessType_ChangeMoralePoint:
			return Singleton<ClassPoolManager>.Instance.Fetch<MoralePointChangeProcessClip>();
		case ProcessType.ProcessType_ChangeMoraleBar:
			return Singleton<ClassPoolManager>.Instance.Fetch<ChangeMoraleBarProcessClip>();
		case ProcessType.ProcessType_PlayVideo:
			return Singleton<ClassPoolManager>.Instance.Fetch<PlayVideoProcessClip>();
		case ProcessType.ProcessType_ClickPos:
			return Singleton<ClassPoolManager>.Instance.Fetch<ClickPosProcessClip>();
		case ProcessType.ProcessType_StartNextWave:
			return Singleton<ClassPoolManager>.Instance.Fetch<StartNextWaveProcessClip>();
		case ProcessType.ProcessType_GetKillExp:
			return Singleton<ClassPoolManager>.Instance.Fetch<GetKillExpProcessClip>();
		case ProcessType.ProcessType_SelectBuff:
			return Singleton<ClassPoolManager>.Instance.Fetch<SelectBuffProcessClip>();
		case ProcessType.ProcessType_RiderShiChange:
			return Singleton<ClassPoolManager>.Instance.Fetch<RiderShiChangeProcessClip>();
		case ProcessType.ProcessType_SixXuanXuTalismanShow:
			return Singleton<ClassPoolManager>.Instance.Fetch<SixXuanXuTalismanShowProcessClip>();
		case ProcessType.ProcessType_SixXuanXuTalismanTask:
			return Singleton<ClassPoolManager>.Instance.Fetch<SixXuanXuTalismanTaskProcessClip>();
		default:
			return null;
		}
	}
}
