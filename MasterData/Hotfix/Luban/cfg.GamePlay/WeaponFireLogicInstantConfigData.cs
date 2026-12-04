using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.GamePlay;

public sealed class WeaponFireLogicInstantConfigData : BaseFireLogicConfigData
{
	public readonly int BulletID;

	public readonly int LaserID;

	public readonly int MaxShotsFired;

	public readonly float MinInaccuracy;

	public readonly float MaxInaccuracy;

	public readonly float DisperseModifierStanding;

	public readonly float DisperseModifierJumping;

	public readonly float DisperseModifierWalking;

	public readonly float PunchAngleXDecreseSpeed;

	public readonly float PunchAngleYDecreseSpeed;

	public readonly float RecoilUpBase;

	public readonly float RecoilUpModifier;

	public readonly float RecoilUpMax;

	public readonly float RecoilLateralBase;

	public readonly float RecoilLateralModifier;

	public readonly float RecoilLateralMax;

	public readonly float RecoilScaleStanding;

	public readonly float RecoilScaleWalking;

	public readonly float RecoilScaleJumping;

	public readonly float ReachMaxDirectionChangePerc;

	public readonly float UnreachMaxDirectionChangePerc;

	public readonly float GetHitPunchAngleX;

	public readonly float GetHitPunchAngleXDecreseSpeed;

	public readonly float PenetrationDamageModifier;

	public readonly int MaxThroughWall;

	public readonly bool EnableContinuousFire;

	public readonly float DecaySpreadSpeed;

	public readonly float NotFiringDecaySpreadSpeed;

	public readonly float SpreadMultiple;

	public readonly float SpreadBase;

	public readonly float SpreadAim;

	public readonly float SpreadHipFire;

	public readonly float SlowSpeed;

	public readonly float NormalSpeed;

	public readonly List<int> InaccuracySegmentsAmmo;

	public readonly List<float> InaccuracyFire;

	public readonly List<float> InaccuracyFireMax;

	public readonly List<float> InaccuracyFireMin;

	public readonly float InaccuracyFireLimitCount;

	public readonly float InaccuracyStand;

	public readonly float InaccuracyCrouch;

	public readonly float InaccuracyLadder;

	public readonly float InaccuracyLand;

	public readonly float InaccuracyMove;

	public readonly float InaccuracySlientStep;

	public readonly float InaccuracyJump;

	public readonly float InaccuracyMoveInitValue;

	public readonly float InaccuracyVelocityMove;

	public readonly float InaccuracyVelocityMoveMax;

	public readonly float InaccuracyVelocityMoveMin;

	public readonly float InaccuracyJumpInitValue;

	public readonly float InaccuracyVelocityJump;

	public readonly float InaccuracyVelocityJumpMax;

	public readonly float InaccuracySlientStepInitValue;

	public readonly float InaccuracyVelocitySlientStep;

	public readonly float InaccuracyVelocitySlientStepMax;

	public readonly float InaccuracyVelocityBase;

	public readonly bool UseRandomRecoin;

	public readonly float MaxShotSpread;

	public readonly float PunchAngleRecoverySpeed;

	public readonly bool DecayRecoilDuringFireState;

	public readonly float PunchAngleDumping;

	public readonly float PunchAngleRadiusPer;

	public readonly float PunchAngleRadiusMax;

	public readonly float PunchAngleRadiusMin;

	public readonly float PunchAngleRadiusDecaySpeed;

	public readonly float PunchAngleFireDecayRatio;

	public readonly float PunchAngleZoomFactorMove;

	public readonly float PunchAngleZoomFactorSlientStep;

	public readonly float PunchAngleZoomFactorCrouch;

	public readonly float PunchAngleZoomFactor;

	public readonly float PunchAngleZoomFactorX;

	public readonly float PunchAngleZoomFactorY;

	public readonly float PunchAngleAimAdsFactor;

	public readonly float DecaySpreadLandValueSpeed;

	public readonly float CrosshairMaxDistance;

	public readonly int RecoilType;

	public readonly int SpreadType;

	public readonly float DecayMirrorOpenSpreadSpeed;

	public readonly List<int> OneShotBulletCount;

	public readonly float InnerCircleRadius;

	public readonly float InnerCircleRange;

	public readonly float OutCircleRadius;

	public readonly float OutCircleRange;

	public readonly float InnerCircleRandomRotate;

	public readonly float OutCircleRandomRotate;

	public readonly int InnerCircleShotCount;

	public readonly int OutCircleShotCount;

	public readonly int CenterCircleShotCount;

	public readonly float TripleFireInterval;

	public readonly List<float> PunchAngle;

	public readonly List<float> CrosshairMoveByPunchAngle;

	public readonly int RecycleOneShotBulletCountIndex;

	public readonly List<float> OffSetAngle;

	public readonly List<float> OffSetAngleRandomDelta;

	public readonly int RecycleRecoilIndex;

	public readonly float StopDecayRecoilRotateInputSpeedThreshold;

	public readonly float SectorRecoilAngle;

	public readonly float FireContinueInternel;

	public readonly bool IsContinueFireCount;

	public readonly int FireContinueMax;

	public readonly float MiddleAngleEnhancementRatio;

	public readonly float RightAngleEnhancementRatio;

	public readonly float LeftAngleEnhancementRatio;

	public readonly bool EnableOpenMirrorAndFire;

	public readonly float SniperMirrorCloseDelayTime;

	public readonly bool SniperMirrorCloseOff;

	public readonly List<float> AttenuationDistances;

	public readonly List<float> AttenuationPercents;

	public readonly List<float> BRAttenuationDistances;

	public readonly List<float> BRAttenuationPercents;

	public readonly float PenetrationValue;

	public readonly float PenetrationMaterialValue;

	public readonly float InitialChargeDamageMultiplier;

	public readonly float ChargeDamageMultiplierGrowthRate;

	public readonly float MaxChargeDamageMultiplier;

	public readonly int AdditionEnergyBuffConfigID;

	public readonly int AdditionSpinUpConfigID;

	public readonly int AdditionOverheatConfigID;

	public readonly int AdditionShootSpecialBulletConfigID;

	public readonly string AimHelperConfig;

	public readonly string SmartAimConfig;

	public readonly string AutoAimConfig;

	public const int __ID__ = 770899657;

	public WeaponFireLogicInstantConfigData(ByteBuf _buf)
		: base(_buf)
	{
		BulletID = _buf.ReadInt();
		LaserID = _buf.ReadInt();
		MaxShotsFired = _buf.ReadInt();
		MinInaccuracy = _buf.ReadFloat();
		MaxInaccuracy = _buf.ReadFloat();
		DisperseModifierStanding = _buf.ReadFloat();
		DisperseModifierJumping = _buf.ReadFloat();
		DisperseModifierWalking = _buf.ReadFloat();
		PunchAngleXDecreseSpeed = _buf.ReadFloat();
		PunchAngleYDecreseSpeed = _buf.ReadFloat();
		RecoilUpBase = _buf.ReadFloat();
		RecoilUpModifier = _buf.ReadFloat();
		RecoilUpMax = _buf.ReadFloat();
		RecoilLateralBase = _buf.ReadFloat();
		RecoilLateralModifier = _buf.ReadFloat();
		RecoilLateralMax = _buf.ReadFloat();
		RecoilScaleStanding = _buf.ReadFloat();
		RecoilScaleWalking = _buf.ReadFloat();
		RecoilScaleJumping = _buf.ReadFloat();
		ReachMaxDirectionChangePerc = _buf.ReadFloat();
		UnreachMaxDirectionChangePerc = _buf.ReadFloat();
		GetHitPunchAngleX = _buf.ReadFloat();
		GetHitPunchAngleXDecreseSpeed = _buf.ReadFloat();
		PenetrationDamageModifier = _buf.ReadFloat();
		MaxThroughWall = _buf.ReadInt();
		EnableContinuousFire = _buf.ReadBool();
		DecaySpreadSpeed = _buf.ReadFloat();
		NotFiringDecaySpreadSpeed = _buf.ReadFloat();
		SpreadMultiple = _buf.ReadFloat();
		SpreadBase = _buf.ReadFloat();
		SpreadAim = _buf.ReadFloat();
		SpreadHipFire = _buf.ReadFloat();
		SlowSpeed = _buf.ReadFloat();
		NormalSpeed = _buf.ReadFloat();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		InaccuracySegmentsAmmo = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			InaccuracySegmentsAmmo.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		InaccuracyFire = new List<float>(num2);
		for (int j = 0; j < num2; j++)
		{
			float item2 = _buf.ReadFloat();
			InaccuracyFire.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		InaccuracyFireMax = new List<float>(num3);
		for (int k = 0; k < num3; k++)
		{
			float item3 = _buf.ReadFloat();
			InaccuracyFireMax.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		InaccuracyFireMin = new List<float>(num4);
		for (int l = 0; l < num4; l++)
		{
			float item4 = _buf.ReadFloat();
			InaccuracyFireMin.Add(item4);
		}
		InaccuracyFireLimitCount = _buf.ReadFloat();
		InaccuracyStand = _buf.ReadFloat();
		InaccuracyCrouch = _buf.ReadFloat();
		InaccuracyLadder = _buf.ReadFloat();
		InaccuracyLand = _buf.ReadFloat();
		InaccuracyMove = _buf.ReadFloat();
		InaccuracySlientStep = _buf.ReadFloat();
		InaccuracyJump = _buf.ReadFloat();
		InaccuracyMoveInitValue = _buf.ReadFloat();
		InaccuracyVelocityMove = _buf.ReadFloat();
		InaccuracyVelocityMoveMax = _buf.ReadFloat();
		InaccuracyVelocityMoveMin = _buf.ReadFloat();
		InaccuracyJumpInitValue = _buf.ReadFloat();
		InaccuracyVelocityJump = _buf.ReadFloat();
		InaccuracyVelocityJumpMax = _buf.ReadFloat();
		InaccuracySlientStepInitValue = _buf.ReadFloat();
		InaccuracyVelocitySlientStep = _buf.ReadFloat();
		InaccuracyVelocitySlientStepMax = _buf.ReadFloat();
		InaccuracyVelocityBase = _buf.ReadFloat();
		UseRandomRecoin = _buf.ReadBool();
		MaxShotSpread = _buf.ReadFloat();
		PunchAngleRecoverySpeed = _buf.ReadFloat();
		DecayRecoilDuringFireState = _buf.ReadBool();
		PunchAngleDumping = _buf.ReadFloat();
		PunchAngleRadiusPer = _buf.ReadFloat();
		PunchAngleRadiusMax = _buf.ReadFloat();
		PunchAngleRadiusMin = _buf.ReadFloat();
		PunchAngleRadiusDecaySpeed = _buf.ReadFloat();
		PunchAngleFireDecayRatio = _buf.ReadFloat();
		PunchAngleZoomFactorMove = _buf.ReadFloat();
		PunchAngleZoomFactorSlientStep = _buf.ReadFloat();
		PunchAngleZoomFactorCrouch = _buf.ReadFloat();
		PunchAngleZoomFactor = _buf.ReadFloat();
		PunchAngleZoomFactorX = _buf.ReadFloat();
		PunchAngleZoomFactorY = _buf.ReadFloat();
		PunchAngleAimAdsFactor = _buf.ReadFloat();
		DecaySpreadLandValueSpeed = _buf.ReadFloat();
		CrosshairMaxDistance = _buf.ReadFloat();
		RecoilType = _buf.ReadInt();
		SpreadType = _buf.ReadInt();
		DecayMirrorOpenSpreadSpeed = _buf.ReadFloat();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		OneShotBulletCount = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			OneShotBulletCount.Add(item5);
		}
		InnerCircleRadius = _buf.ReadFloat();
		InnerCircleRange = _buf.ReadFloat();
		OutCircleRadius = _buf.ReadFloat();
		OutCircleRange = _buf.ReadFloat();
		InnerCircleRandomRotate = _buf.ReadFloat();
		OutCircleRandomRotate = _buf.ReadFloat();
		InnerCircleShotCount = _buf.ReadInt();
		OutCircleShotCount = _buf.ReadInt();
		CenterCircleShotCount = _buf.ReadInt();
		TripleFireInterval = _buf.ReadFloat();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		PunchAngle = new List<float>(num6);
		for (int n = 0; n < num6; n++)
		{
			float item6 = _buf.ReadFloat();
			PunchAngle.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		CrosshairMoveByPunchAngle = new List<float>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			float item7 = _buf.ReadFloat();
			CrosshairMoveByPunchAngle.Add(item7);
		}
		RecycleOneShotBulletCountIndex = _buf.ReadInt();
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		OffSetAngle = new List<float>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			float item8 = _buf.ReadFloat();
			OffSetAngle.Add(item8);
		}
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		OffSetAngleRandomDelta = new List<float>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			float item9 = _buf.ReadFloat();
			OffSetAngleRandomDelta.Add(item9);
		}
		RecycleRecoilIndex = _buf.ReadInt();
		StopDecayRecoilRotateInputSpeedThreshold = _buf.ReadFloat();
		SectorRecoilAngle = _buf.ReadFloat();
		FireContinueInternel = _buf.ReadFloat();
		IsContinueFireCount = _buf.ReadBool();
		FireContinueMax = _buf.ReadInt();
		MiddleAngleEnhancementRatio = _buf.ReadFloat();
		RightAngleEnhancementRatio = _buf.ReadFloat();
		LeftAngleEnhancementRatio = _buf.ReadFloat();
		EnableOpenMirrorAndFire = _buf.ReadBool();
		SniperMirrorCloseDelayTime = _buf.ReadFloat();
		SniperMirrorCloseOff = _buf.ReadBool();
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		AttenuationDistances = new List<float>(num13);
		for (int num14 = 0; num14 < num13; num14++)
		{
			float item10 = _buf.ReadFloat();
			AttenuationDistances.Add(item10);
		}
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		AttenuationPercents = new List<float>(num15);
		for (int num16 = 0; num16 < num15; num16++)
		{
			float item11 = _buf.ReadFloat();
			AttenuationPercents.Add(item11);
		}
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		BRAttenuationDistances = new List<float>(num17);
		for (int num18 = 0; num18 < num17; num18++)
		{
			float item12 = _buf.ReadFloat();
			BRAttenuationDistances.Add(item12);
		}
		int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
		BRAttenuationPercents = new List<float>(num19);
		for (int num20 = 0; num20 < num19; num20++)
		{
			float item13 = _buf.ReadFloat();
			BRAttenuationPercents.Add(item13);
		}
		PenetrationValue = _buf.ReadFloat();
		PenetrationMaterialValue = _buf.ReadFloat();
		InitialChargeDamageMultiplier = _buf.ReadFloat();
		ChargeDamageMultiplierGrowthRate = _buf.ReadFloat();
		MaxChargeDamageMultiplier = _buf.ReadFloat();
		AdditionEnergyBuffConfigID = _buf.ReadInt();
		AdditionSpinUpConfigID = _buf.ReadInt();
		AdditionOverheatConfigID = _buf.ReadInt();
		AdditionShootSpecialBulletConfigID = _buf.ReadInt();
		AimHelperConfig = _buf.ReadString();
		SmartAimConfig = _buf.ReadString();
		AutoAimConfig = _buf.ReadString();
	}

	public static WeaponFireLogicInstantConfigData DeserializeWeaponFireLogicInstantConfigData(ByteBuf _buf)
	{
		return new WeaponFireLogicInstantConfigData(_buf);
	}

	public override int GetTypeId()
	{
		return 770899657;
	}

	public override void ResolveRef(Tables tables)
	{
		base.ResolveRef(tables);
	}

	public override string ToString()
	{
		return "{ Key:" + Key + ",FireInterval:" + FireInterval + ",FireAnimInterval:" + FireAnimInterval + ",FireAnimRate:" + FireAnimRate + ",FirePreInputTime:" + FirePreInputTime + ",ShotCost:" + ShotCost + ",Damage:" + Damage + ",DamageArmorScale:" + DamageArmorScale + ",DamageWeaknessScale:" + DamageWeaknessScale + ",InteractDamageScale:" + InteractDamageScale + ",CantReload:" + CantReload + ",CanTacticalReload:" + CanTacticalReload + ",ReloadTime:" + ReloadTime + ",ReloadStateTotalTime:" + ReloadStateTotalTime + ",EmptyReloadTime:" + EmptyReloadTime + ",EmptyReloadStateTotalTime:" + EmptyReloadStateTotalTime + ",LastShootToAutoReloadTime:" + LastShootToAutoReloadTime + ",SGReloadThrowingShellWindowSkipFireTime:" + SGReloadThrowingShellWindowSkipFireTime + ",SGReloadThrowingShellWindowTotalTime:" + SGReloadThrowingShellWindowTotalTime + ",SGReloadThrowingShellWindowExecuteTime:" + SGReloadThrowingShellWindowExecuteTime + ",SGTiltGunBodyTime:" + SGTiltGunBodyTime + ",SGTiltGunBodyAndReloadTotalTime:" + SGTiltGunBodyAndReloadTotalTime + ",SGTiltGunBodyAndReloadExecuteTime:" + SGTiltGunBodyAndReloadExecuteTime + ",SGReloadMagazineOneLoopTotalTime:" + SGReloadMagazineOneLoopTotalTime + ",SGReloadMagazineOneLoopExecuteTime:" + SGReloadMagazineOneLoopExecuteTime + ",SGReturnNormalTime:" + SGReturnNormalTime + ",SGReloadThrowingShellWindowCameraEffect:" + SGReloadThrowingShellWindowCameraEffect + ",SGTiltGunBodyCameraEffect:" + SGTiltGunBodyCameraEffect + ",SGTiltGunBodyAndReloadCameraEffect:" + SGTiltGunBodyAndReloadCameraEffect + ",SGReloadMagazineOneLoopCameraEffect:" + SGReloadMagazineOneLoopCameraEffect + ",SGReturnNormalCameraEffect:" + SGReturnNormalCameraEffect + ",EquipTime:" + EquipTime + ",PrepareTime:" + PrepareTime + ",CrosshairTexName:" + CrosshairTexName + ",IsSingleShot:" + IsSingleShot + ",IsChargingWeapon:" + IsChargingWeapon + ",EnableQuickFireShot:" + EnableQuickFireShot + ",EquipAnimRate:" + EquipAnimRate + ",EquipAddition:" + EquipAddition + ",ClipAmmoCount:" + ClipAmmoCount + ",CarriedAmmoCount:" + CarriedAmmoCount + ",MaxAmmoCount:" + MaxAmmoCount + ",FriendDamageFactor:" + FriendDamageFactor + ",CrosshairStateName:" + StringUtil.CollectionToString(CrosshairStateName) + ",CrosshairStateVersion:" + CrosshairStateVersion + ",CrossHairStateConfigData:" + StringUtil.CollectionToString(CrossHairStateConfigData) + ",CrosshairSubType:" + CrosshairSubType + ",CrosshairBaseSpreadCoeff:" + CrosshairBaseSpreadCoeff + ",CrossHairBaseIntervel:" + CrossHairBaseIntervel + ",CrossHairCenterPointFollowHitLocation:" + CrossHairCenterPointFollowHitLocation + ",AccumulateNeedTime:" + AccumulateNeedTime + ",StaleSpeed:" + StaleSpeed + ",FootDamageRate:" + FootDamageRate + ",HandDamageRate:" + HandDamageRate + ",BodyDamageRate:" + BodyDamageRate + ",BellyDamageRate:" + BellyDamageRate + ",HeadDamageRate:" + HeadDamageRate + ",BrFootDamageRate:" + BrFootDamageRate + ",BrHandDamageRate:" + BrHandDamageRate + ",BrBodyDamageRate:" + BrBodyDamageRate + ",BrBellyDamageRate:" + BrBellyDamageRate + ",BrHeadDamageRate:" + BrHeadDamageRate + ",EnhanceShakeOnHit:" + EnhanceShakeOnHit + ",WeakenShakeOnHit:" + WeakenShakeOnHit + ",FootShakeOnHit:" + FootShakeOnHit + ",HandShakeOnHit:" + HandShakeOnHit + ",BodyShakeOnHit:" + BodyShakeOnHit + ",BellyShakeOnHit:" + BellyShakeOnHit + ",HeadShakeOnHit:" + HeadShakeOnHit + ",QuitSprintTime:" + QuitSprintTime + ",AimSightOnShotBeginCameraEffect:" + AimSightOnShotBeginCameraEffect + ",HipFireOnShotBeginCameraEffect:" + HipFireOnShotBeginCameraEffect + ",AimSightDuringFireStateCameraEffect:" + AimSightDuringFireStateCameraEffect + ",HipFireDuringFireStateCameraEffect:" + HipFireDuringFireStateCameraEffect + ",CameraEffectLayerDuringFireState:" + CameraEffectLayerDuringFireState + ",EmptyReloadStateCameraEffect:" + EmptyReloadStateCameraEffect + ",ReloadStateCameraEffect:" + ReloadStateCameraEffect + ",EnableSmartAim:" + EnableSmartAim + ",AimAimAssistCondition:" + AimAimAssistCondition + ",NotAimAimAssistCondition:" + NotAimAimAssistCondition + ",AimAssistStrength:" + AimAssistStrength + ",AimAssistInterruptCondition:" + AimAssistInterruptCondition + ",RotateInputSpeedThresholdAim:" + RotateInputSpeedThresholdAim + ",RotateInputSpeedThresholdNotAim:" + RotateInputSpeedThresholdNotAim + ",AdsorptionSpeedNotAim:" + AdsorptionSpeedNotAim + ",AdsorptionSpeedAim:" + AdsorptionSpeedAim + ",AimAssistMaxWorkDistance:" + AimAssistMaxWorkDistance + ",LockTargetTime:" + LockTargetTime + ",AfterEscapeDontLockTime:" + AfterEscapeDontLockTime + ",YAxisReducePercent:" + YAxisReducePercent + ",DelayDeactiveTime:" + DelayDeactiveTime + ",EnableAutoFire:" + EnableAutoFire + ",AutoFireMaxWorkDistance:" + AutoFireMaxWorkDistance + ",AutoFireDelayStartTime:" + AutoFireDelayStartTime + ",AutoFireDelayEndTime:" + AutoFireDelayEndTime + ",EnterADSTime:" + EnterADSTime + ",DelayExitADSTime:" + DelayExitADSTime + ",BulletID:" + BulletID + ",LaserID:" + LaserID + ",MaxShotsFired:" + MaxShotsFired + ",MinInaccuracy:" + MinInaccuracy + ",MaxInaccuracy:" + MaxInaccuracy + ",DisperseModifierStanding:" + DisperseModifierStanding + ",DisperseModifierJumping:" + DisperseModifierJumping + ",DisperseModifierWalking:" + DisperseModifierWalking + ",PunchAngleXDecreseSpeed:" + PunchAngleXDecreseSpeed + ",PunchAngleYDecreseSpeed:" + PunchAngleYDecreseSpeed + ",RecoilUpBase:" + RecoilUpBase + ",RecoilUpModifier:" + RecoilUpModifier + ",RecoilUpMax:" + RecoilUpMax + ",RecoilLateralBase:" + RecoilLateralBase + ",RecoilLateralModifier:" + RecoilLateralModifier + ",RecoilLateralMax:" + RecoilLateralMax + ",RecoilScaleStanding:" + RecoilScaleStanding + ",RecoilScaleWalking:" + RecoilScaleWalking + ",RecoilScaleJumping:" + RecoilScaleJumping + ",ReachMaxDirectionChangePerc:" + ReachMaxDirectionChangePerc + ",UnreachMaxDirectionChangePerc:" + UnreachMaxDirectionChangePerc + ",GetHitPunchAngleX:" + GetHitPunchAngleX + ",GetHitPunchAngleXDecreseSpeed:" + GetHitPunchAngleXDecreseSpeed + ",PenetrationDamageModifier:" + PenetrationDamageModifier + ",MaxThroughWall:" + MaxThroughWall + ",EnableContinuousFire:" + EnableContinuousFire + ",DecaySpreadSpeed:" + DecaySpreadSpeed + ",NotFiringDecaySpreadSpeed:" + NotFiringDecaySpreadSpeed + ",SpreadMultiple:" + SpreadMultiple + ",SpreadBase:" + SpreadBase + ",SpreadAim:" + SpreadAim + ",SpreadHipFire:" + SpreadHipFire + ",SlowSpeed:" + SlowSpeed + ",NormalSpeed:" + NormalSpeed + ",InaccuracySegmentsAmmo:" + StringUtil.CollectionToString(InaccuracySegmentsAmmo) + ",InaccuracyFire:" + StringUtil.CollectionToString(InaccuracyFire) + ",InaccuracyFireMax:" + StringUtil.CollectionToString(InaccuracyFireMax) + ",InaccuracyFireMin:" + StringUtil.CollectionToString(InaccuracyFireMin) + ",InaccuracyFireLimitCount:" + InaccuracyFireLimitCount + ",InaccuracyStand:" + InaccuracyStand + ",InaccuracyCrouch:" + InaccuracyCrouch + ",InaccuracyLadder:" + InaccuracyLadder + ",InaccuracyLand:" + InaccuracyLand + ",InaccuracyMove:" + InaccuracyMove + ",InaccuracySlientStep:" + InaccuracySlientStep + ",InaccuracyJump:" + InaccuracyJump + ",InaccuracyMoveInitValue:" + InaccuracyMoveInitValue + ",InaccuracyVelocityMove:" + InaccuracyVelocityMove + ",InaccuracyVelocityMoveMax:" + InaccuracyVelocityMoveMax + ",InaccuracyVelocityMoveMin:" + InaccuracyVelocityMoveMin + ",InaccuracyJumpInitValue:" + InaccuracyJumpInitValue + ",InaccuracyVelocityJump:" + InaccuracyVelocityJump + ",InaccuracyVelocityJumpMax:" + InaccuracyVelocityJumpMax + ",InaccuracySlientStepInitValue:" + InaccuracySlientStepInitValue + ",InaccuracyVelocitySlientStep:" + InaccuracyVelocitySlientStep + ",InaccuracyVelocitySlientStepMax:" + InaccuracyVelocitySlientStepMax + ",InaccuracyVelocityBase:" + InaccuracyVelocityBase + ",UseRandomRecoin:" + UseRandomRecoin + ",MaxShotSpread:" + MaxShotSpread + ",PunchAngleRecoverySpeed:" + PunchAngleRecoverySpeed + ",DecayRecoilDuringFireState:" + DecayRecoilDuringFireState + ",PunchAngleDumping:" + PunchAngleDumping + ",PunchAngleRadiusPer:" + PunchAngleRadiusPer + ",PunchAngleRadiusMax:" + PunchAngleRadiusMax + ",PunchAngleRadiusMin:" + PunchAngleRadiusMin + ",PunchAngleRadiusDecaySpeed:" + PunchAngleRadiusDecaySpeed + ",PunchAngleFireDecayRatio:" + PunchAngleFireDecayRatio + ",PunchAngleZoomFactorMove:" + PunchAngleZoomFactorMove + ",PunchAngleZoomFactorSlientStep:" + PunchAngleZoomFactorSlientStep + ",PunchAngleZoomFactorCrouch:" + PunchAngleZoomFactorCrouch + ",PunchAngleZoomFactor:" + PunchAngleZoomFactor + ",PunchAngleZoomFactorX:" + PunchAngleZoomFactorX + ",PunchAngleZoomFactorY:" + PunchAngleZoomFactorY + ",PunchAngleAimAdsFactor:" + PunchAngleAimAdsFactor + ",DecaySpreadLandValueSpeed:" + DecaySpreadLandValueSpeed + ",CrosshairMaxDistance:" + CrosshairMaxDistance + ",RecoilType:" + RecoilType + ",SpreadType:" + SpreadType + ",DecayMirrorOpenSpreadSpeed:" + DecayMirrorOpenSpreadSpeed + ",OneShotBulletCount:" + StringUtil.CollectionToString(OneShotBulletCount) + ",InnerCircleRadius:" + InnerCircleRadius + ",InnerCircleRange:" + InnerCircleRange + ",OutCircleRadius:" + OutCircleRadius + ",OutCircleRange:" + OutCircleRange + ",InnerCircleRandomRotate:" + InnerCircleRandomRotate + ",OutCircleRandomRotate:" + OutCircleRandomRotate + ",InnerCircleShotCount:" + InnerCircleShotCount + ",OutCircleShotCount:" + OutCircleShotCount + ",CenterCircleShotCount:" + CenterCircleShotCount + ",TripleFireInterval:" + TripleFireInterval + ",PunchAngle:" + StringUtil.CollectionToString(PunchAngle) + ",CrosshairMoveByPunchAngle:" + StringUtil.CollectionToString(CrosshairMoveByPunchAngle) + ",RecycleOneShotBulletCountIndex:" + RecycleOneShotBulletCountIndex + ",OffSetAngle:" + StringUtil.CollectionToString(OffSetAngle) + ",OffSetAngleRandomDelta:" + StringUtil.CollectionToString(OffSetAngleRandomDelta) + ",RecycleRecoilIndex:" + RecycleRecoilIndex + ",StopDecayRecoilRotateInputSpeedThreshold:" + StopDecayRecoilRotateInputSpeedThreshold + ",SectorRecoilAngle:" + SectorRecoilAngle + ",FireContinueInternel:" + FireContinueInternel + ",IsContinueFireCount:" + IsContinueFireCount + ",FireContinueMax:" + FireContinueMax + ",MiddleAngleEnhancementRatio:" + MiddleAngleEnhancementRatio + ",RightAngleEnhancementRatio:" + RightAngleEnhancementRatio + ",LeftAngleEnhancementRatio:" + LeftAngleEnhancementRatio + ",EnableOpenMirrorAndFire:" + EnableOpenMirrorAndFire + ",SniperMirrorCloseDelayTime:" + SniperMirrorCloseDelayTime + ",SniperMirrorCloseOff:" + SniperMirrorCloseOff + ",AttenuationDistances:" + StringUtil.CollectionToString(AttenuationDistances) + ",AttenuationPercents:" + StringUtil.CollectionToString(AttenuationPercents) + ",BRAttenuationDistances:" + StringUtil.CollectionToString(BRAttenuationDistances) + ",BRAttenuationPercents:" + StringUtil.CollectionToString(BRAttenuationPercents) + ",PenetrationValue:" + PenetrationValue + ",PenetrationMaterialValue:" + PenetrationMaterialValue + ",InitialChargeDamageMultiplier:" + InitialChargeDamageMultiplier + ",ChargeDamageMultiplierGrowthRate:" + ChargeDamageMultiplierGrowthRate + ",MaxChargeDamageMultiplier:" + MaxChargeDamageMultiplier + ",AdditionEnergyBuffConfigID:" + AdditionEnergyBuffConfigID + ",AdditionSpinUpConfigID:" + AdditionSpinUpConfigID + ",AdditionOverheatConfigID:" + AdditionOverheatConfigID + ",AdditionShootSpecialBulletConfigID:" + AdditionShootSpecialBulletConfigID + ",AimHelperConfig:" + AimHelperConfig + ",SmartAimConfig:" + SmartAimConfig + ",AutoAimConfig:" + AutoAimConfig + ",}";
	}
}
