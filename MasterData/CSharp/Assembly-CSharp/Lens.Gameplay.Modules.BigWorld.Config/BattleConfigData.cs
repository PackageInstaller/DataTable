using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class BattleConfigData : ScriptableObject
{
	[Serializable]
	public struct StealthEffect
	{
		public Color iceTintColor;

		public float iceAlphaInten;

		public float iceMatCapIntensity;

		public float iceMatCapTint;

		public MyVector4 iceFresnelCol;

		public float iceFresnelIntensity;

		public float iceFresnelRange;

		public float fadeClip;
	}

	[Serializable]
	public struct FrozenControl
	{
		public Texture frozenIceMap;

		public Vector4 frozenIceMapTiling;

		public Color frozenIceTint;

		public float frozenIceAlphaIntensity;

		public Texture frozenMatCap;

		public Color frozenMatCapTint;

		public float frozenMatCapIntensity;

		public Color frozenIceIceMapBColor;

		public float frozenIceSurPower;

		public Color frozenIceIceMapAColor;

		public float frozenIceSurfaceIntensity;

		public Color frozenIceFresnelCol;

		public float frozenIceFresnelIntensity;

		public float frozenIceFresnelRange;

		public float frozenIceBumpScale;
	}

	[Serializable]
	public struct BurstEffect
	{
		public int id;

		public float burstDuration;

		public float burstFrePow;

		public float burstHardness;

		public MyVector4 burstFreColor;
	}

	public float petAISelfTakenDamagedRecordDuration;

	public float petAIRecordHeroDamagedEntityDuration;

	public int aiDefaultMaximumAttackToken;

	public int aiDefaultMaximumMeleeSkillToken;

	public int aiStartBattleDefaultMeleeSkillToken;

	public float aiAttackTokenRefreshInterval;

	public int aiDefaultMaximumNonMeleeSkillToken;

	public int aiStartBattleDefaultNonMeleeSkillToken;

	public int aiDefaultMaximumTotalSkillToken;

	public int aiStartBattleDefaultBossSkillToken;

	public int aiDefaultMaximumBossSkillToken;

	public int aiCAValueIncDuration;

	public int aiCAValueKeepDuration;

	public float aiCAValueDecSpeed;

	public int aiCARandomRange;

	public float aiEnemyThreatRecycleTime;

	public float aiSkillTokenRecoverSpeed;

	public float aiBossSkillTokenRecoverSpeed;

	public float aiBossSkillTokenRecoverPercent;

	public float playerEntityThreat;

	public float entityAttackThreatA;

	public float entityAttackThreatB;

	public float entityAttackThreatC;

	public float entityRecycleThreatZ;

	public float walkRunSpeedChangeRate;

	public float walkRunSpeedBufferRate;

	public float downTime;

	public float standUpControlTime;

	public float standUpDisableDodgeTime;

	public float maxKnockUpHeight;

	public float knockUpNormalizedTime;

	public List<float> hitDistanceRandomRatio;

	public List<float> hitHeightRandomRatio;

	public float autoRescueSpeed;

	public float selfRescueSpeed;

	public float selfRescueCd;

	public float rescueInteractDistance;

	public float rescueInteractAngle;

	public float otherRescueSpeed;

	public MyCurve localStaggerChainWeightCurve;

	public MyCurve localStaggerWeightCurve;

	public int maximumSwitchEnergy;

	public int defaultSwitchEnergy;

	public float switchEnergyRecoverTime;

	public MyVector3 heroSwitchOffset;

	public MyVector3 heroExitSwitchOffset;

	public MyVector3 heroSwitchDirection;

	public float shareEnergyPercent;

	public float petShareEnergyPercent;

	public float battleStateDuration;

	public float exitDashDuration;

	public float enterDashDuration;

	public int switchWitchTimeInjectElement;

	public float switchWitchTimeDuration;

	public MyCurve switchWitchTimeTimeScale;

	public string switchWitchTimeFxPath;

	public int switchStateTime;

	public string switchCamera;

	public int switchCameraRemainTime;

	public int switchCameraFadeInTime;

	public MyCurve switchCameraFadeInCurve;

	public int switchCameraFadeOutTime;

	public MyCurve switchCameraFadeOutCurve;

	public float switchCameraDistance;

	public float switchCameraHeightAngle;

	public float switchCameraFOV;

	public float switchTimescaleRemain;

	public MyCurve switchTimescaleCurve;

	public string switchEffectName;

	public float switchEffectRemainTime;

	public string switchExitEffectName;

	public float switchExitEffectRemainTime;

	public string enterSkillSwitchEffectName;

	public float enterSkillSwitchEffectRemainTime;

	public List<float> switchEnterAngles;

	public bool friendDamageTextShowColor = true;

	public float comboTime = 3f;

	public float comboHoldTime = 3f;

	public float reverberationConsumeTextCd = 1.2f;

	public float buffTipsCd = 0.5f;

	public float battleInfoDamageTextNum = 0.05f;

	public float OffFieldAudioOffset = -6f;

	public float restraintVantageSfxCd = 100f;

	public float hitProtectedTime = 1f;

	public float hitEvadeProtectedTime;

	public float heavyHitProtectedTime;

	public float heavyHitEvadeProtectedTime;

	public int preInputTime;

	public int continuousAttackProtectTime;

	public int longPressSkillCheckTime;

	public int dodgeWitchTimeInjectElement;

	public int dodgeWitchTimeFrame;

	public float dodgeWitchTimeGap;

	public float dodgeWitchTimeDuration;

	public float witchTimeAttackExtendTime;

	public float switchTimeAttackRevertSp;

	public MyCurve dodgeWitchTimeTimeScale;

	public string dodgeWitchTimeFxPath;

	public string dodgeWitchAttackFxPath = "";

	public float mountAutoMoveTime;

	public float kiboCatchCardFollowSpeed = 5f;

	public float kiboRideCatchCardFollowSpeed = 5f;

	public int catchBulletId;

	public string catchBulletPath;

	public int catchBackBulletId;

	public string catchBackBulletPath;

	public string catchEffect;

	public int catchEffectDuration;

	public float defaultSelectAngle = 60f;

	public float maxCatchDistance = 20f;

	public string catchTimelinePath;

	public string catchTimelinePathSimple;

	public int[] catchSmallValues;

	public int[] catchMiddleValues;

	public int[] catchBigeValues;

	public int catchCD = 100000;

	public int catchRedColor;

	public int catchYellowColor;

	public int catchGreenColor;

	public string catchAniId;

	public string catchStartAniName;

	public string catchLoopAniName;

	public string catchEndAniName;

	public string female_prefab_path;

	public string male_prefab_path;

	public int female_hero_id = 199001;

	public int male_hero_id = 199002;

	public string catchCameraPrefabPath;

	public float catchBattleToCatchCameraDuration;

	public float catchCameraFov;

	public MyVector3 catchCameraShoulderOffset;

	public float catchCameraArmLength;

	public float catchCameraDistance;

	public float catchCameraRotAngleVelocity;

	public MyCurve catchCameraSelectChangeCurve;

	public float catchStandardSizeFocusDis;

	public float catchStandardSizeForwardDis;

	public float catchStandardSizeBackDis;

	public float catchStandardSizeLastForwardDis;

	public float catchFocusOnCameraDuration;

	public MyCurve catchFocusOnCameraCurve;

	public MyCurve catchFocusOnHorizonCameraCurve;

	public float catchCameraForwardDuration;

	public float catchCameraVerticalOffset;

	public MyCurve catchCameraForwardCurve;

	public float catchCameraBackDuration;

	public MyCurve catchCameraBackCurve;

	public float catchCameraLastForwardDuration;

	public MyCurve catchCameraLastForwardCurve;

	public float catchCatchToBattleCameraV;

	public float catchCatchToBattleCameraDuration;

	public float catchCatchCameraFadeDuration;

	public float catchPetCatchDebugSize;

	public int LongPressInTheAirTriggerTimer = 500;

	public float sprintJumpSpeedScale = 2.5f;

	public float sprintJumpSpeedYScale = 1.5f;

	public bool openFallInheritSpeed = true;

	public float fallInheritSpeedDecreaseSpeed = 8f;

	public float fallInheritSpeedDecreaseSpeedRatio = 0.7f;

	public float rideOnAnimationOffset;

	public float rideOnAnimationTransitionTime = 0.1f;

	public float rideOnEffectSpeedFactor = 0.5f;

	public float airMountMoveDeadZoneUpAngle;

	public float airMountMoveDeadZoneDownAngle = 30f;

	public MyDictionary<int, string> battleTypeEnumDic;

	public MyDictionary<string, string> bgmEnumDic;

	public int wallLeaveTime;

	public int wallLeaveProtectTime;

	public float battleFieldRadius = 25f;

	public float forceLeaveBattleTime = 3f;

	public float forceLeaveBattleRadius = 10f;

	public float forceLeaveBattleTipRadius = 5f;

	public MyVector3 petFollowOffset;

	public MyVector3 petEnterOffset;

	public float petFlashEffectDuration;

	public float petExitDuration;

	public MyVector3 petUltimateCastPoint;

	public bool isGrounded;

	public MyVector3 petUltimateCastBackupPoint;

	public float petUltimateTimeSlowDuration;

	public MyCurve petUltimateTimeSlowCurve;

	public float petUltimateIgnoreOperateDuration;

	public float petUltimateCehekcRadius;

	public float petUltimateCommonCemeraDuration;

	public float petUltimateCommonCemeraStayTime;

	public float petUltimateCommonCemeraResumeTime;

	public float petUltimateCommonCemeraHRotation;

	public MyCurve petUltimateCommonCemeraHRotationCurve;

	public float petUltimateCommonCemeraVRotation;

	public MyCurve petUltimateCommonCemeraVRotationCurve;

	public float petUltimateCommonCemeraDis;

	public MyCurve petUltimateCommonCemeraDisCurve;

	public MyVector3 petUltimateCommonCemeraOffset;

	public MyCurve petUltimateCommonCemeraOffsetCurve;

	public float petUltimateCommonCemeraFov;

	public MyCurve petUltimateCommonCemeraFovCurve;

	public float petUltimateCommonCemeraPOVX;

	public float petUltimateCommonCemeraPOVY;

	public float petSwitchExitDissolveTime;

	public string petSwitchEnterEffectName;

	public string petSwitchEnterEffectNameInBattle;

	public string petUltimateFlashEffectName;

	public int petReponseSkillHpPer;

	public float petHideShowCdTime;

	public string petHideShowHideEffectName;

	public List<float> petFollowDis;

	public List<float> petFollowAngle;

	public List<float> petFollowRadius;

	public float battleCameraMiniDistance = 5f;

	public float battleCameraMaxDistance = 80f;

	public float battleFOV = 80f;

	public float battleDis = 80f;

	public float worldCameraMaxDistance = 3.5f;

	public float worldCameraMinDistance = 1f;

	public MyVector2 battleRotateAngleY;

	public MyCurve cameraMixEnterCurve;

	public int cameraMixEnterTime;

	public MyCurve cameraMixExitCurve;

	public int cameraMixExitTime;

	public float mainCameraMixWeight;

	public float groupCameraMixWeight;

	public float cameraResetMouseIgnoreSpeed;

	public MyCurve skillTimelineFadeOutCurve;

	public float skillTimelineFadeOutTime;

	public MyCurve skillTimelineFadeOutToLookAtCurve;

	public float skillTimelineFadeOutToLookAtTime;

	public float skillCameraMixWeight;

	public string lookAtCamera;

	public float lookAtCameraScrollSensitivity;

	public float lookAtCameraMaxDistance;

	public float lookAtCameraBossLockDistanceFactor = 2f;

	public float lookAtCameraEliteLockDistanceFactor = 1.5f;

	public float lookAtCameraSectorRadius;

	public float lookAtCameraSectorAngel;

	public float lookAtCameraSectorNarrowAngel = 60f;

	public float lookAtCameraCircularRadius;

	public float lookAtCameraMaxUpAngle = 70f;

	public float lookAtCameraMaxDownAngle = 80f;

	public float lookAtCameraTargetSelectionDistanceWeight = 0.5f;

	public float lookAtCameraTargetSelectionCameraWeight = 0.5f;

	public float lookAtCameraLookAtNodeSpeed;

	public float lookAtCameraFadeInTime;

	public float lookAtCameraDeadZoneFadeTime;

	public MyCurve lookAtCameraFadeInCurve;

	public float lookAtCameraFadeOutTime;

	public MyCurve lookAtCameraFadeOutCurve;

	public float bossUnlockCameraFadeInTime;

	public MyCurve bossUnlockCameraFadeInCurve;

	public float bossUnlockCameraFadeOutTime;

	public MyCurve bossUnlockCameraFadeOutCurve;

	public float petTransformCameraFadeInTime;

	public MyCurve petTransformCameraFadeInCurve;

	public float petTransformCameraFadeOutTime;

	public MyCurve petTransformCameraFadeOutCurve;

	public float resetDistance;

	public float resetLeftAngle;

	public float resetRightAngle;

	public float resetUpAngle;

	public float resetDownAngle;

	public int resetTime;

	public MyCurve resetCurve;

	public int interruptResetTime;

	public MyCurve interruptResetCurve;

	public float inputInterruptCameraBlendThreshold;

	public bool openCameraDirectionAssist;

	public float cameraDirectionAssistDelay;

	public float cameraDirectionAssistMinAngle = 45f;

	public float cameraDirectionAssistMaxAngle = 135f;

	public float cameraDirectionAssistBufferAngle = 10f;

	public float cameraDirectionAssistSpeed;

	public float cameraDirectionAssistSpeedLerpTime = 0.25f;

	public LockUtility.ETargetSelectionManualPreference targetSelectionManualPreferenceTest;

	public float movementPreferenceDistanceWeight = 0.7f;

	public float movementPreferenceDirectionWeight = 0.3f;

	public float cameraPreferenceDistanceWeight = 0.7f;

	public float cameraPreferenceDirectionWeight = 0.3f;

	public float distancePreferenceDistanceWeight = 0.5f;

	public float distancePreferenceDirectionWeight = 0.3f;

	public float distancePreferenceStickyWeight = 0.2f;

	public float indicatorFlashFrequency = 0.05f;

	public int weakPointInjectElement;

	public int globalHitPriority;

	public float lockTargetResetTime;

	public float skillMaintainDistanceDefault = 1f;

	public float participateInKillingTime;

	public float surroundingEffectRotateSpeed = 60f;

	public string defaultEmptyModelPath;

	public string sceneDarken;

	public float miscellaneous;

	public float continuousHitGap;

	public int continuousHitStartFrame;

	public float breakEliteInterruptionLevel;

	public int breakEliteSlowTime;

	public MyCurve breakEliteSlowCurve;

	public float breakBossInterruptionLevel = 20f;

	public int breakBossSlowTime;

	public MyCurve breakBossSlowCurve;

	public float breakFOV;

	public int breakRemainTime;

	public int breakFadeInTime;

	public MyCurve breakFadeInCurve;

	public int breakFadeOutTime;

	public MyCurve breakFadeOutCurve;

	public string breakCameraEffect;

	public string breakEliteCameraEffect;

	public string breakEliteMonsterEffect;

	public int breakCameraEffectRemainTime;

	public int breakEliteCameraEffectRemainTime;

	public MyVector3 breakEliteMonsterEffectScale;

	public string breakOutlineEffect;

	public StealthEffect stealthEffect;

	public FrozenControl frozenControl;

	public List<BurstEffect> burstEffects;

	public float occulusionOutlineThickness;

	public MyVector4 occulusionOutlineColor;

	public float battleOccludeOutlineWidth = 7.5f;

	public MyVector4 battleOccludeOutlineColor;

	public float deadHpBarRemoveTime;

	public float hpBarMaxDisplayDistance = 40f;

	public float hpBarHurtDisplayTime = 1f;

	public float hpBarMaxDisplayDistanceKiBoVersus = 40f;

	public Color[] hpBarElementColors;

	public ResourceMap globalResourceMap;

	public float moveSpeed = 1f;

	public MyCurve runRotateVelocityCurve;

	public float jointStrikeSkillTriggerDistance = -1f;

	public float jointStrikeSkillInterruptDistance = -1f;

	public float jointStrikeSkillTriggerHeight;

	public float jointStrikeSkillInterruptHeight;

	public float jointStrikeSkillSlowTime;

	public MyCurve jointStrikeSkillSlowCurve;

	public string jointStrikeSkillSlowEffectPath;

	public float jointStrikeSkillSlowEffectTime;

	public string jointStrikeSkillCommonEffectPath;

	public float jointStrikeSkillCommonEffectTime;

	public float jointStrikeSkillDisplacementTime;

	public MyCurve jointStrikeSkillDisplacementCurve;

	public float jointStrikeSkillDisplacementAnimBlendTime;

	public float jointStrikeSkillRelativeAngle;

	public float jointStrikeSkillFindGroundHeight;

	public float kiboBattleCameraFov = 75f;

	public float kiboBattleCameraDistance = 5f;

	public float kiboBattleCameraVertical = 15f;

	public List<string> kiboDuelRelaxTimelinePaths = new List<string>();

	public float kiboArenaAudioAttentionUpdateInterval = 1f;

	public List<float> kiboArenaAudioAttentionGradeScores = new List<float> { 1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f };

	public List<float> kiboArenaAudioAttentionStageScores = new List<float> { 1f, 2f, 3f, 4f };

	public float kiboArenaAudioAttentionLowHpThreshold = 0.3f;

	public float kiboArenaAudioAttentionLowHpMultiplier = 1.5f;

	public float birdViewRotateSpeed = 90f;

	public float birdViewHeightSpeed = 10f;

	public float birdViewScrollSpeed = 20f;

	public float birdViewEaseRotateSpeed = 120f;

	public float birdViewEaseHeightSpeed = 15f;

	public float birdViewMinZoomRatio = 0.5f;

	public string kiboRedCampOutlineEffect;

	public string kiboBlueCampOutlineEffect;

	public string kiboRedCampOutlineEffectFlash;

	public string kiboBlueCampOutlineEffectFlash;

	public float arenaDamageTextScale = 1f;

	public MyVector2 arenaDamageTextOffset;

	public float arenaHpBarOffset;

	public float arenaHpBarBaseDistance = 12f;

	public float arenaEndingTimeScale = 0.2f;

	public float arenaEndingTimeLength = 3f;

	public string nestcoopP1OutlineEffect;

	public string nestcoopP2OutlineEffect;

	public string nestcoopP3OutlineEffect;

	public int bindEggFrameCount;

	public int showEggTakeUpUIFrameCount;

	public int liftEndLagTimeFrameCount;

	public int avatarHeroID;

	public static BattleConfigData EditorData;

	public int combatHitEffectCountForPerfect = 2;

	public int combatHitEffectCountForHigh = 1;

	public int combatHitEffectCountForMedium = 1;

	public int combatHitEffectCountForLow = 1;

	public int hitFrameCountForPerfect = 1;

	public int hitFrameCountForHigh = 1;

	public int hitFrameCountForMedium = 2;

	public int hitFrameCountForLow = 3;

	public int bulletHitFrameForPerfect = 20;

	public int bulletHitFrameForHigh = 20;

	public int bulletHitFrameForMedium = 20;

	public int bulletHitFrameForLow = 10;

	public int replaceRideCameraMax = 1000;

	public int replaceRideCameraMin = 500;

	public int replaceRideCameraFactor = 80;

	public float flightTravelRushDistanceMax = 5f;

	public float flightTravelRushDistanceMin = 5f;

	public float flightTravelHorizontalSpeed = 5f;

	public float coolRunningHorizontalSpeed = 5f;

	public float coolRunningHorizontalAniRatio = 5f;

	public string coolRunningJumpLandMediaPack;

	public BurstEffect GetBurstEffect(int burstId)
	{
		if (burstEffects != null)
		{
			for (int i = 0; i < burstEffects.Count; i++)
			{
				if (burstEffects.get_Item(i).id == burstId)
				{
					return burstEffects.get_Item(i);
				}
			}
			return burstEffects.get_Item(0);
		}
		return default;
	}
}
