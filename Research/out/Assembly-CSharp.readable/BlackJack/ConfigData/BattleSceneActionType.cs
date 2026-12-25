using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleSceneActionType
{
	[OriginalName("BattleSceneActionType_None")]
	BattleSceneActionType_None = 0,
	[OriginalName("BattleSceneActionType_Dialog")]
	BattleSceneActionType_Dialog = 1,
	[OriginalName("BattleSceneActionType_AttachBuff")]
	BattleSceneActionType_AttachBuff = 2,
	[OriginalName("BattleSceneActionType_ChangeTerrain")]
	BattleSceneActionType_ChangeTerrain = 3,
	[OriginalName("BattleSceneActionType_Sound")]
	BattleSceneActionType_Sound = 4,
	[OriginalName("BattleSceneActionType_Music")]
	BattleSceneActionType_Music = 5,
	[OriginalName("BattleSceneActionType_Perform")]
	BattleSceneActionType_Perform = 6,
	[OriginalName("BattleSceneActionType_ChangeBehavior")]
	BattleSceneActionType_ChangeBehavior = 7,
	[OriginalName("BattleSceneActionType_Replace")]
	BattleSceneActionType_Replace = 8,
	[OriginalName("BattleSceneActionType_DetachBuff")]
	BattleSceneActionType_DetachBuff = 9,
	[OriginalName("BattleSceneActionType_ActorAppearance")]
	BattleSceneActionType_ActorAppearance = 10,
	[OriginalName("BattleSceneActionType_ActorRetreat")]
	BattleSceneActionType_ActorRetreat = 11,
	[OriginalName("BattleSceneActionType_ActorRetreatByPos")]
	BattleSceneActionType_ActorRetreatByPos = 12,
	[OriginalName("BattleSceneActionType_NpcChangeTeamType")]
	BattleSceneActionType_NpcChangeTeamType = 13,
	[OriginalName("BattleSceneActionType_Summon")]
	BattleSceneActionType_Summon = 14,
	[OriginalName("BattleSceneActionType_CameraFocusPosition")]
	BattleSceneActionType_CameraFocusPosition = 15,
	[OriginalName("BattleSceneActionType_CameraFocusActor")]
	BattleSceneActionType_CameraFocusActor = 16,
	[OriginalName("BattleSceneActionType_ActorMove")]
	BattleSceneActionType_ActorMove = 17,
	[OriginalName("BattleSceneActionType_MultiActorMove")]
	BattleSceneActionType_MultiActorMove = 18,
	[OriginalName("BattleSceneActionType_MultiActorBackMove")]
	BattleSceneActionType_MultiActorBackMove = 19,
	[OriginalName("BattleSceneActionType_ActorTurnDir")]
	BattleSceneActionType_ActorTurnDir = 20,
	[OriginalName("BattleSceneActionType_ActorAnimation")]
	BattleSceneActionType_ActorAnimation = 21,
	[OriginalName("BattleSceneActionType_ActorAnimationEnd")]
	BattleSceneActionType_ActorAnimationEnd = 22,
	[OriginalName("BattleSceneActionType_MorphAnimation")]
	BattleSceneActionType_MorphAnimation = 23,
	[OriginalName("BattleSceneActionType_ActorCastSkill")]
	BattleSceneActionType_ActorCastSkill = 24,
	[OriginalName("BattleSceneActionType_FadeIn")]
	BattleSceneActionType_FadeIn = 25,
	[OriginalName("BattleSceneActionType_FadeOut")]
	BattleSceneActionType_FadeOut = 26,
	[OriginalName("BattleSceneActionType_Delay")]
	BattleSceneActionType_Delay = 27,
	[OriginalName("BattleSceneActionType_SummonNear")]
	BattleSceneActionType_SummonNear = 28,
	[OriginalName("BattleSceneActionType_TimeLine")]
	BattleSceneActionType_TimeLine = 29,
	[OriginalName("BattleSceneActionType_CameraFollow")]
	BattleSceneActionType_CameraFollow = 30,
	[OriginalName("BattleSceneActionType_ActorEffect")]
	BattleSceneActionType_ActorEffect = 31,
	[OriginalName("BattleSceneActionType_TerrainEffect")]
	BattleSceneActionType_TerrainEffect = 32,
	[OriginalName("BattleSceneActionType_SetTriggerStatus")]
	BattleSceneActionType_SetTriggerStatus = 33,
	[OriginalName("BattleSceneActionType_Teleport")]
	BattleSceneActionType_Teleport = 34,
	[OriginalName("BattleSceneActionType_BindFaceTarget")]
	BattleSceneActionType_BindFaceTarget = 35,
	[OriginalName("BattleSceneActionType_UnBindFaceTarget")]
	BattleSceneActionType_UnBindFaceTarget = 36,
	[OriginalName("BattleSceneActionType_CloseLoadingUI")]
	BattleSceneActionType_CloseLoadingUI = 37,
	[OriginalName("BattleSceneActionType_CameraFadeIn")]
	BattleSceneActionType_CameraFadeIn = 38,
	[OriginalName("BattleSceneActionType_CameraFadeOut")]
	BattleSceneActionType_CameraFadeOut = 39,
	[OriginalName("BattleSceneActionType_CameraShake")]
	BattleSceneActionType_CameraShake = 40,
	[OriginalName("BattleSceneActionType_CutScene")]
	BattleSceneActionType_CutScene = 41,
	[OriginalName("BattleSceneActionType_ChangeAI")]
	BattleSceneActionType_ChangeAI = 42,
	[OriginalName("BattleSceneActionType_SetReachZone")]
	BattleSceneActionType_SetReachZone = 43,
	[OriginalName("BattleSceneActionType_TeamActorAttachBuf")]
	BattleSceneActionType_TeamActorAttachBuf = 44,
	[OriginalName("BattleSceneActionType_BattleEventTriggerFail")]
	BattleSceneActionType_BattleEventTriggerFail = 45,
	[OriginalName("BattleSceneActionType_ActorAISet")]
	BattleSceneActionType_ActorAISet = 46,
	[OriginalName("BattleSceneActionType_TeamAIStateSet")]
	BattleSceneActionType_TeamAIStateSet = 47,
	[OriginalName("BattleSceneActionType_TriggerFacilitie")]
	BattleSceneActionType_TriggerFacilitie = 48,
	[OriginalName("BattleSceneActionType_SummonFacilitie")]
	BattleSceneActionType_SummonFacilitie = 49,
	[OriginalName("BattleSceneActionType_CameraFocusPositionByTime")]
	BattleSceneActionType_CameraFocusPositionByTime = 50,
	[OriginalName("BattleSceneActionType_SceneEclipse")]
	BattleSceneActionType_SceneEclipse = 51,
	[OriginalName("BattleSceneActionType_ResumeActorMaterial")]
	BattleSceneActionType_ResumeActorMaterial = 52,
	[OriginalName("BattleSceneActionType_SceneActorBlood")]
	BattleSceneActionType_SceneActorBlood = 53,
	[OriginalName("BattleSceneActionType_SummonNearRandom")]
	BattleSceneActionType_SummonNearRandom = 54,
	[OriginalName("BattleSceneActionType_HurtActorHpPercent")]
	BattleSceneActionType_HurtActorHpPercent = 55,
	[OriginalName("BattleSceneActionType_CampActorAttachBuf")]
	BattleSceneActionType_CampActorAttachBuf = 56,
	[OriginalName("BattleSceneActionType_ResetSceneAction")]
	BattleSceneActionType_ResetSceneAction = 57,
	[OriginalName("BattleSceneActionType_ActiveSceneRefresh")]
	BattleSceneActionType_ActiveSceneRefresh = 58,
	[OriginalName("BattleSceneActionType_ActorsTeleport2NearbyGrid")]
	BattleSceneActionType_ActorsTeleport2NearbyGrid = 59,
	[OriginalName("BattleSceneActionType_ActorsFace2Grid")]
	BattleSceneActionType_ActorsFace2Grid = 60,
	[OriginalName("BattleSceneActionType_AttachBuffByGridPosition")]
	BattleSceneActionType_AttachBuffByGridPosition = 61,
	[OriginalName("BattleSceneActionType_HurtActorHpPercentByGridPosition")]
	BattleSceneActionType_HurtActorHpPercentByGridPosition = 62,
	[OriginalName("BattleSceneActionType_MorphAnimationQueue")]
	BattleSceneActionType_MorphAnimationQueue = 63,
	[OriginalName("BattleSceneActionType_SceneObjSetActive")]
	BattleSceneActionType_SceneObjSetActive = 64,
	[OriginalName("BattleSceneActionType_SceneObjSetPosition")]
	BattleSceneActionType_SceneObjSetPosition = 65,
	[OriginalName("BattleSceneActionType_SceneObjSetRotation")]
	BattleSceneActionType_SceneObjSetRotation = 66,
	[OriginalName("BattleSceneActionType_ActorTeleportByPosition")]
	BattleSceneActionType_ActorTeleportByPosition = 67,
	[OriginalName("BattleSceneActionType_SummonGroundBuf")]
	BattleSceneActionType_SummonGroundBuf = 68,
	[OriginalName("BattleSceneActionType_ChangeWinCondAndDesc")]
	BattleSceneActionType_ChangeWinCondAndDesc = 69,
	[OriginalName("BattleSceneActionType_AddDelayBattleEventTrigger")]
	BattleSceneActionType_AddDelayBattleEventTrigger = 70,
	[OriginalName("BattleSceneActionType_MultiActorExtraActive")]
	BattleSceneActionType_MultiActorExtraActive = 71,
	[OriginalName("BattleSceneActionType_ShowTipWindow")]
	BattleSceneActionType_ShowTipWindow = 72,
	[OriginalName("BattleSceneActionType_TeamFirstAttackTeamTypeSet")]
	BattleSceneActionType_TeamFirstAttackTeamTypeSet = 73,
	[OriginalName("BattleSceneActionType_KillCharacterCount")]
	BattleSceneActionType_KillCharacterCount = 74,
	[OriginalName("BattleSceneActionType_CreateTrigger")]
	BattleSceneActionType_CreateTrigger = 75,
	[OriginalName("BattleSceneActionType_SceneRectEclipse")]
	BattleSceneActionType_SceneRectEclipse = 76,
	[OriginalName("BattleSceneActionType_BattleCtxParamSet")]
	BattleSceneActionType_BattleCtxParamSet = 77,
	[OriginalName("BattleSceneActionType_CampActorDetachBuf")]
	BattleSceneActionType_CampActorDetachBuf = 78,
	[OriginalName("BattleSceneActionType_ScreenEffect")]
	BattleSceneActionType_ScreenEffect = 79,
	[OriginalName("BattleSceneActionType_ChangeBgm")]
	BattleSceneActionType_ChangeBgm = 80,
	[OriginalName("BattleSceneActionType_ChangeOverrideAnim")]
	BattleSceneActionType_ChangeOverrideAnim = 81,
	[OriginalName("BattleSceneActionType_ResetOverrideAnim")]
	BattleSceneActionType_ResetOverrideAnim = 82,
	[OriginalName("BattleSceneActionType_ChangeMoveSpeedRate")]
	BattleSceneActionType_ChangeMoveSpeedRate = 83,
	[OriginalName("BattleSceneActionType_ResetMoveSpeedRate")]
	BattleSceneActionType_ResetMoveSpeedRate = 84,
	[OriginalName("BattleSceneActionType_BattleCtxTempParamSet")]
	BattleSceneActionType_BattleCtxTempParamSet = 85,
	[OriginalName("BattleSceneActionType_BattleCtxTempParamAdd")]
	BattleSceneActionType_BattleCtxTempParamAdd = 86,
	[OriginalName("BattleSceneActionType_AttachCharacterBuff")]
	BattleSceneActionType_AttachCharacterBuff = 87,
	[OriginalName("BattleSceneActionType_DetachBuffV2")]
	BattleSceneActionType_DetachBuffV2 = 88,
	[OriginalName("BattleSceneActionType_ActorRetreatTemporary")]
	BattleSceneActionType_ActorRetreatTemporary = 89,
	[OriginalName("BattleSceneActionType_SummonTemporaryActor")]
	BattleSceneActionType_SummonTemporaryActor = 90,
	[OriginalName("BattleSceneActionType_TriggerFacilitieToNextState")]
	BattleSceneActionType_TriggerFacilitieToNextState = 91,
	[OriginalName("BattleSceneActionType_FacilitieRetreatByPlayerSummoned")]
	BattleSceneActionType_FacilitieRetreatByPlayerSummoned = 92,
	[OriginalName("BattleSceneActionType_ActorPassiveMove")]
	BattleSceneActionType_ActorPassiveMove = 93,
	[OriginalName("BattleSceneActionType_ThreatListSpecialActorSet")]
	BattleSceneActionType_ThreatListSpecialActorSet = 96,
	[OriginalName("BattleSceneActionType_UpdateAllAura")]
	BattleSceneActionType_UpdateAllAura = 98,
	[OriginalName("BattleSceneActionType_BattleCtxTempParamRandomSet")]
	BattleSceneActionType_BattleCtxTempParamRandomSet = 103,
	[OriginalName("BattleSceneActionType_ModifyNotPveWarFogGridList")]
	BattleSceneActionType_ModifyNotPveWarFogGridList = 104,
	[OriginalName("BattleSceneActionType_DisablePveWarFog")]
	BattleSceneActionType_DisablePveWarFog = 105,
	[OriginalName("BattleSceneActionType_ChangeWeatherBufTurn")]
	BattleSceneActionType_ChangeWeatherBufTurn = 107,
	[OriginalName("BattleSceneActionType_DetachBuffByGridPosition")]
	BattleSceneActionType_DetachBuffByGridPosition = 108,
	[OriginalName("BattleSceneActionType_SetMaxExtraActionTimesOfEachTurn")]
	BattleSceneActionType_SetMaxExtraActionTimesOfEachTurn = 109,
	[OriginalName("BattleSceneActionType_ActorMoveV2")]
	BattleSceneActionType_ActorMoveV2 = 110,
	[OriginalName("BattleSceneActionType_MultiActorMoveV2")]
	BattleSceneActionType_MultiActorMoveV2 = 111,
	[OriginalName("BattleSceneActionType_MultiActorBackMoveV2")]
	BattleSceneActionType_MultiActorBackMoveV2 = 112,
	[OriginalName("BattleSceneActionType_ChangeSkill")]
	BattleSceneActionType_ChangeSkill = 113,
	[OriginalName("BattleSceneActionType_Win")]
	BattleSceneActionType_Win = 114,
	[OriginalName("BattleSceneActionType_ReduceBufLv")]
	BattleSceneActionType_ReduceBufLv = 115,
	[OriginalName("BattleSceneActionType_SummonCopyActor")]
	BattleSceneActionType_SummonCopyActor = 116,
	[OriginalName("BattleSceneActionType_SummonCopyActorByPos")]
	BattleSceneActionType_SummonCopyActorByPos = 117,
	[OriginalName("BattleSceneActionType_SummonCopyActorByBuf")]
	BattleSceneActionType_SummonCopyActorByBuf = 118,
	[OriginalName("BattleSceneActionType_TeleportNear")]
	BattleSceneActionType_TeleportNear = 119,
	[OriginalName("BattleSceneActionType_Popup")]
	BattleSceneActionType_Popup = 120,
	[OriginalName("BattleSceneActionType_SouShenAddBuf")]
	BattleSceneActionType_SouShenAddBuf = 121,
	[OriginalName("BattleSceneActionType_SouShenTriggerBuf")]
	BattleSceneActionType_SouShenTriggerBuf = 122,
	[OriginalName("BattleSceneActionType_ReplaceHandCard")]
	BattleSceneActionType_ReplaceHandCard = 123,
	[OriginalName("BattleSceneActionType_AddCardToHand")]
	BattleSceneActionType_AddCardToHand = 124,
	[OriginalName("BattleSceneActionType_DoFixedCardAction")]
	BattleSceneActionType_DoFixedCardAction = 125,
	[OriginalName("BattleSceneActionType_ActorSemiTransparent")]
	BattleSceneActionType_ActorSemiTransparent = 126,
	[OriginalName("BattleSceneActionType_ChangeMap")]
	BattleSceneActionType_ChangeMap = 127,
	[OriginalName("BattleSceneActionType_UpdatePostProcess")]
	BattleSceneActionType_UpdatePostProcess = 128,
	[OriginalName("BattleSceneActionType_AddMoralePoint")]
	BattleSceneActionType_AddMoralePoint = 129,
	[OriginalName("BattleSceneActionType_ShowExtraHpBarEfx")]
	BattleSceneActionType_ShowExtraHpBarEfx = 130,
	[OriginalName("BattleSceneActionType_ChangeTalent")]
	BattleSceneActionType_ChangeTalent = 131,
	[OriginalName("BattleSceneActionType_PlayVideo")]
	BattleSceneActionType_PlayVideo = 132,
	[OriginalName("BattleSceneActionType_UpdateGodDemonLinkSlot")]
	BattleSceneActionType_UpdateGodDemonLinkSlot = 133,
	[OriginalName("BattleSceneActionType_StartNextWave")]
	BattleSceneActionType_StartNextWave = 134,
	[OriginalName("BattleSceneActionType_BattleExpAdd")]
	BattleSceneActionType_BattleExpAdd = 135,
	[OriginalName("BattleSceneActionType_BattleSelectBufGroup")]
	BattleSceneActionType_BattleSelectBufGroup = 136,
	[OriginalName("BattleSceneActionType_CreateTriggerAndTriggerImm")]
	BattleSceneActionType_CreateTriggerAndTriggerImm = 137,
	[OriginalName("BattleSceneActionType_TriggerByTriggerId")]
	BattleSceneActionType_TriggerByTriggerId = 138,
	[OriginalName("BattleSceneActionType_AddPveFog")]
	BattleSceneActionType_AddPveFog = 139,
	[OriginalName("BattleSceneActionType_RemovePveFog")]
	BattleSceneActionType_RemovePveFog = 140,
	[OriginalName("BattleSceneActionType_SetMoralePoint")]
	BattleSceneActionType_SetMoralePoint = 141,
	[OriginalName("BattleSceneActionType_ChangeMoraleBar")]
	BattleSceneActionType_ChangeMoraleBar = 142,
	[OriginalName("BattleSceneActionType_AllGroundBufRetreat")]
	BattleSceneActionType_AllGroundBufRetreat = 143,
	[OriginalName("BattleSceneActionType_AllSummonedRetreat")]
	BattleSceneActionType_AllSummonedRetreat = 144,
	[OriginalName("BattleSceneActionType_ChangeBigBloodBossId")]
	BattleSceneActionType_ChangeBigBloodBossId = 145,
	[OriginalName("BattleSceneActionType_DeleteTrigger")]
	BattleSceneActionType_DeleteTrigger = 146
}
