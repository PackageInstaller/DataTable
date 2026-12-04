using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.GamePlay;

public abstract class BaseFireLogicConfigData : BeanBase
{
	public readonly string Key;

	public readonly float FireInterval;

	public readonly float FireAnimInterval;

	public readonly float FireAnimRate;

	public readonly float FirePreInputTime;

	public readonly int ShotCost;

	public readonly int Damage;

	public readonly float DamageArmorScale;

	public readonly float DamageWeaknessScale;

	public readonly float InteractDamageScale;

	public readonly bool CantReload;

	public readonly bool CanTacticalReload;

	public readonly float ReloadTime;

	public readonly float ReloadStateTotalTime;

	public readonly float EmptyReloadTime;

	public readonly float EmptyReloadStateTotalTime;

	public readonly float LastShootToAutoReloadTime;

	public readonly float SGReloadThrowingShellWindowSkipFireTime;

	public readonly float SGReloadThrowingShellWindowTotalTime;

	public readonly float SGReloadThrowingShellWindowExecuteTime;

	public readonly float SGTiltGunBodyTime;

	public readonly float SGTiltGunBodyAndReloadTotalTime;

	public readonly float SGTiltGunBodyAndReloadExecuteTime;

	public readonly float SGReloadMagazineOneLoopTotalTime;

	public readonly float SGReloadMagazineOneLoopExecuteTime;

	public readonly float SGReturnNormalTime;

	public readonly string SGReloadThrowingShellWindowCameraEffect;

	public readonly string SGTiltGunBodyCameraEffect;

	public readonly string SGTiltGunBodyAndReloadCameraEffect;

	public readonly string SGReloadMagazineOneLoopCameraEffect;

	public readonly string SGReturnNormalCameraEffect;

	public readonly float EquipTime;

	public readonly float PrepareTime;

	public readonly string CrosshairTexName;

	public readonly bool IsSingleShot;

	public readonly bool IsChargingWeapon;

	public readonly bool EnableQuickFireShot;

	public readonly float EquipAnimRate;

	public readonly float EquipAddition;

	public readonly int ClipAmmoCount;

	public readonly int CarriedAmmoCount;

	public readonly int MaxAmmoCount;

	public readonly float FriendDamageFactor;

	public readonly Dictionary<int, CrossHairStateData> CrosshairStateName;

	public readonly int CrosshairStateVersion;

	public readonly Dictionary<int, CrossHairStateData> CrossHairStateConfigData;

	public readonly int CrosshairSubType;

	public readonly float CrosshairBaseSpreadCoeff;

	public readonly float CrossHairBaseIntervel;

	public readonly bool CrossHairCenterPointFollowHitLocation;

	public readonly float AccumulateNeedTime;

	public readonly float StaleSpeed;

	public readonly float FootDamageRate;

	public readonly float HandDamageRate;

	public readonly float BodyDamageRate;

	public readonly float BellyDamageRate;

	public readonly float HeadDamageRate;

	public readonly float BrFootDamageRate;

	public readonly float BrHandDamageRate;

	public readonly float BrBodyDamageRate;

	public readonly float BrBellyDamageRate;

	public readonly float BrHeadDamageRate;

	public readonly float EnhanceShakeOnHit;

	public readonly float WeakenShakeOnHit;

	public readonly float FootShakeOnHit;

	public readonly float HandShakeOnHit;

	public readonly float BodyShakeOnHit;

	public readonly float BellyShakeOnHit;

	public readonly float HeadShakeOnHit;

	public readonly float QuitSprintTime;

	public readonly string AimSightOnShotBeginCameraEffect;

	public readonly string HipFireOnShotBeginCameraEffect;

	public readonly string AimSightDuringFireStateCameraEffect;

	public readonly string HipFireDuringFireStateCameraEffect;

	public readonly int CameraEffectLayerDuringFireState;

	public readonly string EmptyReloadStateCameraEffect;

	public readonly string ReloadStateCameraEffect;

	public readonly bool EnableSmartAim;

	public readonly int AimAimAssistCondition;

	public readonly int NotAimAimAssistCondition;

	public readonly float AimAssistStrength;

	public readonly int AimAssistInterruptCondition;

	public readonly float RotateInputSpeedThresholdAim;

	public readonly float RotateInputSpeedThresholdNotAim;

	public readonly float AdsorptionSpeedNotAim;

	public readonly float AdsorptionSpeedAim;

	public readonly float AimAssistMaxWorkDistance;

	public readonly float LockTargetTime;

	public readonly float AfterEscapeDontLockTime;

	public readonly float YAxisReducePercent;

	public readonly float DelayDeactiveTime;

	public readonly bool EnableAutoFire;

	public readonly float AutoFireMaxWorkDistance;

	public readonly float AutoFireDelayStartTime;

	public readonly float AutoFireDelayEndTime;

	public readonly float EnterADSTime;

	public readonly float DelayExitADSTime;

	public BaseFireLogicConfigData(ByteBuf _buf)
	{
		Key = _buf.ReadString();
		FireInterval = _buf.ReadFloat();
		FireAnimInterval = _buf.ReadFloat();
		FireAnimRate = _buf.ReadFloat();
		FirePreInputTime = _buf.ReadFloat();
		ShotCost = _buf.ReadInt();
		Damage = _buf.ReadInt();
		DamageArmorScale = _buf.ReadFloat();
		DamageWeaknessScale = _buf.ReadFloat();
		InteractDamageScale = _buf.ReadFloat();
		CantReload = _buf.ReadBool();
		CanTacticalReload = _buf.ReadBool();
		ReloadTime = _buf.ReadFloat();
		ReloadStateTotalTime = _buf.ReadFloat();
		EmptyReloadTime = _buf.ReadFloat();
		EmptyReloadStateTotalTime = _buf.ReadFloat();
		LastShootToAutoReloadTime = _buf.ReadFloat();
		SGReloadThrowingShellWindowSkipFireTime = _buf.ReadFloat();
		SGReloadThrowingShellWindowTotalTime = _buf.ReadFloat();
		SGReloadThrowingShellWindowExecuteTime = _buf.ReadFloat();
		SGTiltGunBodyTime = _buf.ReadFloat();
		SGTiltGunBodyAndReloadTotalTime = _buf.ReadFloat();
		SGTiltGunBodyAndReloadExecuteTime = _buf.ReadFloat();
		SGReloadMagazineOneLoopTotalTime = _buf.ReadFloat();
		SGReloadMagazineOneLoopExecuteTime = _buf.ReadFloat();
		SGReturnNormalTime = _buf.ReadFloat();
		SGReloadThrowingShellWindowCameraEffect = _buf.ReadString();
		SGTiltGunBodyCameraEffect = _buf.ReadString();
		SGTiltGunBodyAndReloadCameraEffect = _buf.ReadString();
		SGReloadMagazineOneLoopCameraEffect = _buf.ReadString();
		SGReturnNormalCameraEffect = _buf.ReadString();
		EquipTime = _buf.ReadFloat();
		PrepareTime = _buf.ReadFloat();
		CrosshairTexName = _buf.ReadString();
		IsSingleShot = _buf.ReadBool();
		IsChargingWeapon = _buf.ReadBool();
		EnableQuickFireShot = _buf.ReadBool();
		EquipAnimRate = _buf.ReadFloat();
		EquipAddition = _buf.ReadFloat();
		ClipAmmoCount = _buf.ReadInt();
		CarriedAmmoCount = _buf.ReadInt();
		MaxAmmoCount = _buf.ReadInt();
		FriendDamageFactor = _buf.ReadFloat();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		CrosshairStateName = new Dictionary<int, CrossHairStateData>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			CrossHairStateData value = CrossHairStateData.DeserializeCrossHairStateData(_buf);
			CrosshairStateName.Add(key, value);
		}
		CrosshairStateVersion = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		CrossHairStateConfigData = new Dictionary<int, CrossHairStateData>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key2 = _buf.ReadInt();
			CrossHairStateData value2 = CrossHairStateData.DeserializeCrossHairStateData(_buf);
			CrossHairStateConfigData.Add(key2, value2);
		}
		CrosshairSubType = _buf.ReadInt();
		CrosshairBaseSpreadCoeff = _buf.ReadFloat();
		CrossHairBaseIntervel = _buf.ReadFloat();
		CrossHairCenterPointFollowHitLocation = _buf.ReadBool();
		AccumulateNeedTime = _buf.ReadFloat();
		StaleSpeed = _buf.ReadFloat();
		FootDamageRate = _buf.ReadFloat();
		HandDamageRate = _buf.ReadFloat();
		BodyDamageRate = _buf.ReadFloat();
		BellyDamageRate = _buf.ReadFloat();
		HeadDamageRate = _buf.ReadFloat();
		BrFootDamageRate = _buf.ReadFloat();
		BrHandDamageRate = _buf.ReadFloat();
		BrBodyDamageRate = _buf.ReadFloat();
		BrBellyDamageRate = _buf.ReadFloat();
		BrHeadDamageRate = _buf.ReadFloat();
		EnhanceShakeOnHit = _buf.ReadFloat();
		WeakenShakeOnHit = _buf.ReadFloat();
		FootShakeOnHit = _buf.ReadFloat();
		HandShakeOnHit = _buf.ReadFloat();
		BodyShakeOnHit = _buf.ReadFloat();
		BellyShakeOnHit = _buf.ReadFloat();
		HeadShakeOnHit = _buf.ReadFloat();
		QuitSprintTime = _buf.ReadFloat();
		AimSightOnShotBeginCameraEffect = _buf.ReadString();
		HipFireOnShotBeginCameraEffect = _buf.ReadString();
		AimSightDuringFireStateCameraEffect = _buf.ReadString();
		HipFireDuringFireStateCameraEffect = _buf.ReadString();
		CameraEffectLayerDuringFireState = _buf.ReadInt();
		EmptyReloadStateCameraEffect = _buf.ReadString();
		ReloadStateCameraEffect = _buf.ReadString();
		EnableSmartAim = _buf.ReadBool();
		AimAimAssistCondition = _buf.ReadInt();
		NotAimAimAssistCondition = _buf.ReadInt();
		AimAssistStrength = _buf.ReadFloat();
		AimAssistInterruptCondition = _buf.ReadInt();
		RotateInputSpeedThresholdAim = _buf.ReadFloat();
		RotateInputSpeedThresholdNotAim = _buf.ReadFloat();
		AdsorptionSpeedNotAim = _buf.ReadFloat();
		AdsorptionSpeedAim = _buf.ReadFloat();
		AimAssistMaxWorkDistance = _buf.ReadFloat();
		LockTargetTime = _buf.ReadFloat();
		AfterEscapeDontLockTime = _buf.ReadFloat();
		YAxisReducePercent = _buf.ReadFloat();
		DelayDeactiveTime = _buf.ReadFloat();
		EnableAutoFire = _buf.ReadBool();
		AutoFireMaxWorkDistance = _buf.ReadFloat();
		AutoFireDelayStartTime = _buf.ReadFloat();
		AutoFireDelayEndTime = _buf.ReadFloat();
		EnterADSTime = _buf.ReadFloat();
		DelayExitADSTime = _buf.ReadFloat();
	}

	public static BaseFireLogicConfigData DeserializeBaseFireLogicConfigData(ByteBuf _buf)
	{
		if (_buf.ReadInt() == 770899657)
		{
			return new WeaponFireLogicInstantConfigData(_buf);
		}
		throw new SerializationException();
	}

	public virtual void ResolveRef(Tables tables)
	{
		foreach (CrossHairStateData value in CrosshairStateName.Values)
		{
			value?.ResolveRef(tables);
		}
		foreach (CrossHairStateData value2 in CrossHairStateConfigData.Values)
		{
			value2?.ResolveRef(tables);
		}
	}

	public override string ToString()
	{
		return "{ Key:" + Key + ",FireInterval:" + FireInterval + ",FireAnimInterval:" + FireAnimInterval + ",FireAnimRate:" + FireAnimRate + ",FirePreInputTime:" + FirePreInputTime + ",ShotCost:" + ShotCost + ",Damage:" + Damage + ",DamageArmorScale:" + DamageArmorScale + ",DamageWeaknessScale:" + DamageWeaknessScale + ",InteractDamageScale:" + InteractDamageScale + ",CantReload:" + CantReload + ",CanTacticalReload:" + CanTacticalReload + ",ReloadTime:" + ReloadTime + ",ReloadStateTotalTime:" + ReloadStateTotalTime + ",EmptyReloadTime:" + EmptyReloadTime + ",EmptyReloadStateTotalTime:" + EmptyReloadStateTotalTime + ",LastShootToAutoReloadTime:" + LastShootToAutoReloadTime + ",SGReloadThrowingShellWindowSkipFireTime:" + SGReloadThrowingShellWindowSkipFireTime + ",SGReloadThrowingShellWindowTotalTime:" + SGReloadThrowingShellWindowTotalTime + ",SGReloadThrowingShellWindowExecuteTime:" + SGReloadThrowingShellWindowExecuteTime + ",SGTiltGunBodyTime:" + SGTiltGunBodyTime + ",SGTiltGunBodyAndReloadTotalTime:" + SGTiltGunBodyAndReloadTotalTime + ",SGTiltGunBodyAndReloadExecuteTime:" + SGTiltGunBodyAndReloadExecuteTime + ",SGReloadMagazineOneLoopTotalTime:" + SGReloadMagazineOneLoopTotalTime + ",SGReloadMagazineOneLoopExecuteTime:" + SGReloadMagazineOneLoopExecuteTime + ",SGReturnNormalTime:" + SGReturnNormalTime + ",SGReloadThrowingShellWindowCameraEffect:" + SGReloadThrowingShellWindowCameraEffect + ",SGTiltGunBodyCameraEffect:" + SGTiltGunBodyCameraEffect + ",SGTiltGunBodyAndReloadCameraEffect:" + SGTiltGunBodyAndReloadCameraEffect + ",SGReloadMagazineOneLoopCameraEffect:" + SGReloadMagazineOneLoopCameraEffect + ",SGReturnNormalCameraEffect:" + SGReturnNormalCameraEffect + ",EquipTime:" + EquipTime + ",PrepareTime:" + PrepareTime + ",CrosshairTexName:" + CrosshairTexName + ",IsSingleShot:" + IsSingleShot + ",IsChargingWeapon:" + IsChargingWeapon + ",EnableQuickFireShot:" + EnableQuickFireShot + ",EquipAnimRate:" + EquipAnimRate + ",EquipAddition:" + EquipAddition + ",ClipAmmoCount:" + ClipAmmoCount + ",CarriedAmmoCount:" + CarriedAmmoCount + ",MaxAmmoCount:" + MaxAmmoCount + ",FriendDamageFactor:" + FriendDamageFactor + ",CrosshairStateName:" + StringUtil.CollectionToString(CrosshairStateName) + ",CrosshairStateVersion:" + CrosshairStateVersion + ",CrossHairStateConfigData:" + StringUtil.CollectionToString(CrossHairStateConfigData) + ",CrosshairSubType:" + CrosshairSubType + ",CrosshairBaseSpreadCoeff:" + CrosshairBaseSpreadCoeff + ",CrossHairBaseIntervel:" + CrossHairBaseIntervel + ",CrossHairCenterPointFollowHitLocation:" + CrossHairCenterPointFollowHitLocation + ",AccumulateNeedTime:" + AccumulateNeedTime + ",StaleSpeed:" + StaleSpeed + ",FootDamageRate:" + FootDamageRate + ",HandDamageRate:" + HandDamageRate + ",BodyDamageRate:" + BodyDamageRate + ",BellyDamageRate:" + BellyDamageRate + ",HeadDamageRate:" + HeadDamageRate + ",BrFootDamageRate:" + BrFootDamageRate + ",BrHandDamageRate:" + BrHandDamageRate + ",BrBodyDamageRate:" + BrBodyDamageRate + ",BrBellyDamageRate:" + BrBellyDamageRate + ",BrHeadDamageRate:" + BrHeadDamageRate + ",EnhanceShakeOnHit:" + EnhanceShakeOnHit + ",WeakenShakeOnHit:" + WeakenShakeOnHit + ",FootShakeOnHit:" + FootShakeOnHit + ",HandShakeOnHit:" + HandShakeOnHit + ",BodyShakeOnHit:" + BodyShakeOnHit + ",BellyShakeOnHit:" + BellyShakeOnHit + ",HeadShakeOnHit:" + HeadShakeOnHit + ",QuitSprintTime:" + QuitSprintTime + ",AimSightOnShotBeginCameraEffect:" + AimSightOnShotBeginCameraEffect + ",HipFireOnShotBeginCameraEffect:" + HipFireOnShotBeginCameraEffect + ",AimSightDuringFireStateCameraEffect:" + AimSightDuringFireStateCameraEffect + ",HipFireDuringFireStateCameraEffect:" + HipFireDuringFireStateCameraEffect + ",CameraEffectLayerDuringFireState:" + CameraEffectLayerDuringFireState + ",EmptyReloadStateCameraEffect:" + EmptyReloadStateCameraEffect + ",ReloadStateCameraEffect:" + ReloadStateCameraEffect + ",EnableSmartAim:" + EnableSmartAim + ",AimAimAssistCondition:" + AimAimAssistCondition + ",NotAimAimAssistCondition:" + NotAimAimAssistCondition + ",AimAssistStrength:" + AimAssistStrength + ",AimAssistInterruptCondition:" + AimAssistInterruptCondition + ",RotateInputSpeedThresholdAim:" + RotateInputSpeedThresholdAim + ",RotateInputSpeedThresholdNotAim:" + RotateInputSpeedThresholdNotAim + ",AdsorptionSpeedNotAim:" + AdsorptionSpeedNotAim + ",AdsorptionSpeedAim:" + AdsorptionSpeedAim + ",AimAssistMaxWorkDistance:" + AimAssistMaxWorkDistance + ",LockTargetTime:" + LockTargetTime + ",AfterEscapeDontLockTime:" + AfterEscapeDontLockTime + ",YAxisReducePercent:" + YAxisReducePercent + ",DelayDeactiveTime:" + DelayDeactiveTime + ",EnableAutoFire:" + EnableAutoFire + ",AutoFireMaxWorkDistance:" + AutoFireMaxWorkDistance + ",AutoFireDelayStartTime:" + AutoFireDelayStartTime + ",AutoFireDelayEndTime:" + AutoFireDelayEndTime + ",EnterADSTime:" + EnterADSTime + ",DelayExitADSTime:" + DelayExitADSTime + ",}";
	}
}
