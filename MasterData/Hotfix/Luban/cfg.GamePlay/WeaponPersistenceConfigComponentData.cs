using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.GamePlay;

public abstract class WeaponPersistenceConfigComponentData : BeanBase
{
	public readonly int Key;

	public readonly string StateMachineTypeName;

	public readonly int FireLogicType;

	public readonly string FireLogicClassName;

	public readonly string FireLogicClassConfigFileName;

	public readonly string SecondaryFireLogicClassName;

	public readonly string SecondaryFireLogicConfigFileName;

	public readonly string ImpactClassName;

	public readonly string DecalAndHitConfigFileName;

	public readonly string SecondaryImpactClassName;

	public readonly string SecondaryDecalAndHitConfigFileName;

	public readonly float WeaponRange;

	public readonly float WeaponWeight;

	public readonly int BuyPrice;

	public readonly int KillAdward;

	public readonly float Deceleration;

	public readonly string WeaponNickName;

	public readonly string MeshAssetName1P;

	public readonly string MeshAssetName3P;

	public readonly string MeshAssetNameL1P;

	public readonly string MeshAssetNameL3P;

	public readonly string MeshAssetName4Lobby;

	public readonly string WeaponSocketName;

	public readonly string WeaponSocketNameL;

	public readonly string WeaponBackSocketName;

	public readonly float CameraFOV3P;

	public readonly float CameraFOV1P;

	public readonly float SwitchTime;

	public readonly string SmokeAsset1P;

	public readonly string SmokeAsset3P;

	public readonly int DropClipAssetID1P;

	public readonly float WeaponMaxWalkSpeed;

	public readonly float WeaponAimSpeed;

	public readonly float WeaponFireSpeed;

	public readonly float WeaponSprintSpeed;

	public readonly float WeaponMaxWalkSpeedBack;

	public readonly float WeaponAimSpeedBack;

	public readonly float WeaponFireSpeedBack;

	public readonly float WeaponSprintSpeedBack;

	public readonly bool WeaponCanDiscard;

	public readonly string PickUpAssetName;

	public readonly float MaxDecalDistance;

	public readonly float MaxDecalDistanceFar;

	public readonly bool BEquipSilencer;

	public readonly string KillCounterAssetName;

	public readonly string ClipHudAssetName1P;

	public readonly string ClipHudAssetName3P;

	public readonly string SniperDelayEffect;

	public readonly float SniperDelayEffectTime;

	public readonly string SniperDelayEffectSocketName;

	public readonly string MuzzleSecondFlashAsset1P;

	public readonly int MuzzleFlashAsset;

	public readonly string MuzzleHotSmokeSocketName;

	public readonly string MuzzleFlashSocketName;

	public readonly int MuzzleHotSmokeAsset;

	public readonly int EjectPortHotSmokeAsset;

	public readonly int MuzzleDistortionAsset;

	public readonly int EjectPortDistortionSocket;

	public readonly List<int> FireTrackFlashAssetsFP;

	public readonly List<int> FireTrackFlashAssetsTP;

	public readonly List<int> FireTrackSmokeAssetsFP;

	public readonly List<int> FireTrackSmokeAssetsTP;

	public readonly float FireTrackFlashSpeed;

	public readonly float FireTrackSmokeTimeFP;

	public readonly float FireTrackSmokeTimeTP;

	public readonly float TrackMinDistance;

	public readonly int IntervalNumTrack;

	public readonly int MuzzleHotSmokeNum;

	public readonly int ShellDropAsset1P;

	public readonly string ShellDropSocketName1P;

	public readonly int ShellDropAsset3P;

	public readonly string ShellDropSocketName3P;

	public readonly int ShellDropAssetL1P;

	public readonly string ShellDropSocketNameL1P;

	public readonly int ShellDropAssetL3P;

	public readonly string ShellDropSocketNameL3P;

	public readonly string AnimPartical1P;

	public readonly string AnimPartical1PName;

	public readonly string LightPointAsset;

	public readonly string LightPointAsset3P;

	public readonly float QuickStopSpeed;

	public readonly float QuickStopTime;

	public readonly float QuickStopMoveSpread;

	public readonly bool UseCommonAmmos;

	public readonly string SilencerFlashAsset1P;

	public readonly string SilencerFlashAsset3P;

	public readonly string SilencerSmokeAsset1P;

	public readonly string SilencerSmokeAsset3P;

	public readonly bool TrackMuzzleOnPoint1P;

	public readonly List<float> TrackMuzzlePoint1P;

	public readonly int VFXTriggerFireKilledAsset1P;

	public readonly int VFXTriggerFireKilledDeadAsset1P;

	public readonly int VFXTriggerFireKilledDeadAsset3P;

	public readonly string VFXTriggerFireKilledDeadAssetSocketName;

	public readonly int VFXTriggerWeakFireKilledDeadAsset1P;

	public readonly int VFXTriggerWeakFireKilledDeadAsset3P;

	public readonly string VFXTriggerWeakFireKilledDeadAssetSocketName;

	public readonly List<int> VFXTriggerContinueFireKilledAsset1P;

	public readonly List<int> VFXTriggerContinueFireKilledAsset3P;

	public readonly List<int> VFXTriggerContinueFireKilledCount;

	public readonly string VFXTriggerFireKilledSound;

	public readonly List<string> VFXTriggerContinueFireKilledSound;

	public readonly string VFXTriggerFireAroundAsset1P;

	public readonly string VFXTriggerShowOffAsset1P;

	public readonly int VFXTriggerChangeClipAsset1P;

	public readonly string VFXTriggerEquipWeaponAsset1P;

	public readonly int VFXKeepNormalAsset1P;

	public readonly int VFXKeepNormalAsset3P;

	public readonly string VFXTriggersSocketName1P;

	public readonly int VFXMagazineNormalAsset1P;

	public readonly int VFXMagazineNormalAsset3P;

	public readonly string VFXMagazineSocketName;

	public readonly string VFXDynamicFireKilledAsset1P;

	public readonly string VFXDynamicFireAroundAsset1P;

	public readonly string VFXDynamicShowOffAsset1P;

	public readonly string VFXDynamicChangeClipAsset1P;

	public readonly string VFXDynamicEquipWeaponAsset1P;

	public readonly string VFXDynamicKeepNormalAsset1P;

	public readonly string VFXDynamicReloadAmmoAsset1P;

	public readonly string VFXDynamicFireKilledSocketName1P;

	public readonly string VFXDynamicFireAroundSocketName1P;

	public readonly string VFXDynamicShowOffSocketName1P;

	public readonly string VFXDynamicChangeClipSocketName1P;

	public readonly string VFXDynamicEquipWeaponSocketName1P;

	public readonly string VFXDynamicKeepSocketName1P;

	public readonly string VFXDynamicReloadAmmoSocketName1P;

	public readonly string VFXIgniteFlameAsset;

	public readonly string VFXLighterAsset;

	public readonly string LighterSocketName;

	public readonly string RopeFireSocketTpName;

	public readonly string VFXRopeTpAsset;

	public readonly bool IsGunSightWeapon;

	public readonly bool AudioRegardAsIsSingleFireWeapon;

	public readonly string FireCloseSoundFp;

	public readonly string FireFarSoundFp;

	public readonly string FireCloseSoundTp;

	public readonly string FireFarSoundTp;

	public readonly string FireLoopSoundStartTp;

	public readonly string FireLoopSoundStopTp;

	public readonly string FireTailSoundTp;

	public readonly string SecondFireLoopSoundTp;

	public readonly string SecondFireTailSoundTp;

	public readonly string FireLoopSoundStartFp;

	public readonly string FireLoopSoundStopFp;

	public readonly string FireTailSoundFp;

	public readonly string SecondFireLoopSoundFp;

	public readonly string SecondFireTailSoundFp;

	public readonly string FireEmptySound;

	public readonly string FireCloseSoundFpInDoor;

	public readonly string FireCloseSoundTpInDoor;

	public readonly string FireLoopSoundStartFpInDoor;

	public readonly string FireLoopSoundStopFpInDoor;

	public readonly string FireLoopSoundStartTpInDoor;

	public readonly string FireLoopSoundStopTpInDoor;

	public readonly string FireTailSoundTpInDoor;

	public readonly string FireTailSoundFpInDoor;

	public readonly string FireEmptySoundInDoor;

	public readonly string EnemyBallisticSound;

	public readonly int TriggerSoundOverheatPercent;

	public readonly string OverheatTriggerStartSound;

	public readonly string OverheatTriggerStopSound;

	public readonly string OverheatTriggerFullSound;

	public readonly string OverheatRTPCSound;

	public readonly string HitTargetSound;

	public readonly string HitTargetWeaknessSound;

	public readonly string KillTargetSound;

	public readonly string KillTargetWeaknessSound;

	public readonly string ReloadSound1P;

	public readonly string ReloadSound3P;

	public readonly string StopReloadSound1P;

	public readonly string StopReloadSound3P;

	public readonly string EmptyReloadSound1P;

	public readonly string EmptyReloadSound3P;

	public readonly string StopEmptyReloadSound1P;

	public readonly string StopEmptyReloadSound3P;

	public readonly bool EnableSingleReloadSound;

	public readonly string Reload1SoundStart;

	public readonly string Reload1SoundStop;

	public readonly string Reload2SoundStart;

	public readonly string Reload2SoundStop;

	public readonly string Reload3SoundStart;

	public readonly string Reload3SoundStop;

	public readonly string Reload4SoundStart;

	public readonly string Reload4SoundStop;

	public readonly string Reload5SoundStart;

	public readonly string Reload5SoundStop;

	public readonly string EnergyBuffFireCloseSoundFp;

	public readonly string EnergyBuffFireCloseSoundTp;

	public readonly string EnergyBuffFireLoopSoundStartFp;

	public readonly string EnergyBuffFireLoopSoundStartTp;

	public readonly string EnergyBuffFireLoopSoundStopFp;

	public readonly string EnergyBuffFireLoopSoundStopTp;

	public readonly int EnergyBuffMuzzleFlashAsset;

	public readonly string KillTargetVFXSound;

	public readonly string PreFirePlayFp;

	public readonly string PreFireStopFp;

	public readonly string PreFirePlayTp;

	public readonly string PreFireStopTp;

	public readonly string ZoomingSound1P;

	public readonly string ZoomRecoverSound1P;

	public readonly string DeploySound1P;

	public readonly string DeploySound3P;

	public readonly string DeployStopSound1P;

	public readonly string DeployStopSound3P;

	public readonly string SecondDeploySound;

	public readonly string SecondDeployStopSound;

	public readonly string WeaponImpactSound;

	public readonly int FireSoundCloseDis;

	public readonly float FireDelayTime;

	public readonly float RemainingCount;

	public readonly string SilencerFireSoundFP;

	public readonly string SilencerFireSoundTP;

	public readonly string SilencerLoadSoundFP;

	public readonly string StopSilencerLoadSoundFP;

	public readonly string SilencerUnLoadSoundFP;

	public readonly string StopSilencerUnLoadSoundFP;

	public readonly bool ClearShotShellsSoundOnDead;

	public readonly string ShotShellsSoundFP;

	public readonly float ContinuousShotShellsDelayTime;

	public readonly string ContinuousShotShellsSoundFP;

	public readonly float ShotShellsDelayTime;

	public readonly string EmptySoundFP;

	public readonly string ReloadLoopSoundFP;

	public readonly string EmptySoundTP;

	public readonly string ReloadLoopSoundTP;

	public readonly List<string> AppreciateWeaponSounds;

	public readonly List<string> AppreciateWeaponStopSounds;

	public readonly List<float> AppreciateWeaponSoundDelays;

	public readonly float HalfBodySizeX;

	public readonly float HalfBodySizeY;

	public readonly bool ProjectileEnable;

	public readonly int BallisticID;

	public readonly List<int> GunBuffIDs;

	public readonly int GunPassiveSkillGroupID;

	public readonly bool IsDual;

	public readonly int DualWeaponAlternatingFirePriority;

	public readonly string FireCloseSoundFpL;

	public readonly string FireFarSoundFpL;

	public readonly string FireCloseSoundTpL;

	public readonly string FireFarSoundTpL;

	public readonly string FireCloseSoundFpInDoorL;

	public readonly string FireCloseSoundTpInDoorL;

	public readonly string EnergyBuffFireCloseSoundFpL;

	public readonly string EnergyBuffFireCloseSoundTpL;

	public readonly int EnergyBuffMuzzleFlashAssetL;

	public readonly int MuzzleFlashAssetL;

	public readonly int MuzzleHotSmokeNumL;

	public readonly int MuzzleHotSmokeAssetL;

	public readonly int EjectPortHotSmokeAssetL;

	public readonly int MuzzleDistortionAssetL;

	public readonly int EjectPortDistortionSocketL;

	public readonly List<int> FireTrackFlashAssetsFPL;

	public readonly List<int> FireTrackFlashAssetsTPL;

	public readonly List<int> FireTrackSmokeAssetsFPL;

	public readonly List<int> FireTrackSmokeAssetsTPL;

	public readonly float TrackMinDistanceL;

	public readonly int IntervalNumTrackL;

	public readonly int VFXTriggerFireKilledAsset1PL;

	public readonly List<int> VFXTriggerContinueFireKilledAsset1PL;

	public readonly List<int> VFXTriggerContinueFireKilledAsset3PL;

	public readonly List<int> VFXTriggerContinueFireKilledCountL;

	public readonly string VFXTriggerFireKilledSoundL;

	public readonly List<string> VFXTriggerContinueFireKilledSoundL;

	public readonly int VFXKeepNormalAsset1PL;

	public readonly int VFXKeepNormalAsset3PL;

	public readonly string VFXTriggersSocketName1PL;

	public readonly int VFXMagazineNormalAsset1PL;

	public readonly int VFXMagazineNormalAsset3PL;

	public readonly string VFXMagazineSocketNameL;

	public WeaponPersistenceConfigComponentData(ByteBuf _buf)
	{
		Key = _buf.ReadInt();
		StateMachineTypeName = _buf.ReadString();
		FireLogicType = _buf.ReadInt();
		FireLogicClassName = _buf.ReadString();
		FireLogicClassConfigFileName = _buf.ReadString();
		SecondaryFireLogicClassName = _buf.ReadString();
		SecondaryFireLogicConfigFileName = _buf.ReadString();
		ImpactClassName = _buf.ReadString();
		DecalAndHitConfigFileName = _buf.ReadString();
		SecondaryImpactClassName = _buf.ReadString();
		SecondaryDecalAndHitConfigFileName = _buf.ReadString();
		WeaponRange = _buf.ReadFloat();
		WeaponWeight = _buf.ReadFloat();
		BuyPrice = _buf.ReadInt();
		KillAdward = _buf.ReadInt();
		Deceleration = _buf.ReadFloat();
		WeaponNickName = _buf.ReadString();
		MeshAssetName1P = _buf.ReadString();
		MeshAssetName3P = _buf.ReadString();
		MeshAssetNameL1P = _buf.ReadString();
		MeshAssetNameL3P = _buf.ReadString();
		MeshAssetName4Lobby = _buf.ReadString();
		WeaponSocketName = _buf.ReadString();
		WeaponSocketNameL = _buf.ReadString();
		WeaponBackSocketName = _buf.ReadString();
		CameraFOV3P = _buf.ReadFloat();
		CameraFOV1P = _buf.ReadFloat();
		SwitchTime = _buf.ReadFloat();
		SmokeAsset1P = _buf.ReadString();
		SmokeAsset3P = _buf.ReadString();
		DropClipAssetID1P = _buf.ReadInt();
		WeaponMaxWalkSpeed = _buf.ReadFloat();
		WeaponAimSpeed = _buf.ReadFloat();
		WeaponFireSpeed = _buf.ReadFloat();
		WeaponSprintSpeed = _buf.ReadFloat();
		WeaponMaxWalkSpeedBack = _buf.ReadFloat();
		WeaponAimSpeedBack = _buf.ReadFloat();
		WeaponFireSpeedBack = _buf.ReadFloat();
		WeaponSprintSpeedBack = _buf.ReadFloat();
		WeaponCanDiscard = _buf.ReadBool();
		PickUpAssetName = _buf.ReadString();
		MaxDecalDistance = _buf.ReadFloat();
		MaxDecalDistanceFar = _buf.ReadFloat();
		BEquipSilencer = _buf.ReadBool();
		KillCounterAssetName = _buf.ReadString();
		ClipHudAssetName1P = _buf.ReadString();
		ClipHudAssetName3P = _buf.ReadString();
		SniperDelayEffect = _buf.ReadString();
		SniperDelayEffectTime = _buf.ReadFloat();
		SniperDelayEffectSocketName = _buf.ReadString();
		MuzzleSecondFlashAsset1P = _buf.ReadString();
		MuzzleFlashAsset = _buf.ReadInt();
		MuzzleHotSmokeSocketName = _buf.ReadString();
		MuzzleFlashSocketName = _buf.ReadString();
		MuzzleHotSmokeAsset = _buf.ReadInt();
		EjectPortHotSmokeAsset = _buf.ReadInt();
		MuzzleDistortionAsset = _buf.ReadInt();
		EjectPortDistortionSocket = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		FireTrackFlashAssetsFP = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			FireTrackFlashAssetsFP.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		FireTrackFlashAssetsTP = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			FireTrackFlashAssetsTP.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		FireTrackSmokeAssetsFP = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			FireTrackSmokeAssetsFP.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		FireTrackSmokeAssetsTP = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			FireTrackSmokeAssetsTP.Add(item4);
		}
		FireTrackFlashSpeed = _buf.ReadFloat();
		FireTrackSmokeTimeFP = _buf.ReadFloat();
		FireTrackSmokeTimeTP = _buf.ReadFloat();
		TrackMinDistance = _buf.ReadFloat();
		IntervalNumTrack = _buf.ReadInt();
		MuzzleHotSmokeNum = _buf.ReadInt();
		ShellDropAsset1P = _buf.ReadInt();
		ShellDropSocketName1P = _buf.ReadString();
		ShellDropAsset3P = _buf.ReadInt();
		ShellDropSocketName3P = _buf.ReadString();
		ShellDropAssetL1P = _buf.ReadInt();
		ShellDropSocketNameL1P = _buf.ReadString();
		ShellDropAssetL3P = _buf.ReadInt();
		ShellDropSocketNameL3P = _buf.ReadString();
		AnimPartical1P = _buf.ReadString();
		AnimPartical1PName = _buf.ReadString();
		LightPointAsset = _buf.ReadString();
		LightPointAsset3P = _buf.ReadString();
		QuickStopSpeed = _buf.ReadFloat();
		QuickStopTime = _buf.ReadFloat();
		QuickStopMoveSpread = _buf.ReadFloat();
		UseCommonAmmos = _buf.ReadBool();
		SilencerFlashAsset1P = _buf.ReadString();
		SilencerFlashAsset3P = _buf.ReadString();
		SilencerSmokeAsset1P = _buf.ReadString();
		SilencerSmokeAsset3P = _buf.ReadString();
		TrackMuzzleOnPoint1P = _buf.ReadBool();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		TrackMuzzlePoint1P = new List<float>(num5);
		for (int m = 0; m < num5; m++)
		{
			float item5 = _buf.ReadFloat();
			TrackMuzzlePoint1P.Add(item5);
		}
		VFXTriggerFireKilledAsset1P = _buf.ReadInt();
		VFXTriggerFireKilledDeadAsset1P = _buf.ReadInt();
		VFXTriggerFireKilledDeadAsset3P = _buf.ReadInt();
		VFXTriggerFireKilledDeadAssetSocketName = _buf.ReadString();
		VFXTriggerWeakFireKilledDeadAsset1P = _buf.ReadInt();
		VFXTriggerWeakFireKilledDeadAsset3P = _buf.ReadInt();
		VFXTriggerWeakFireKilledDeadAssetSocketName = _buf.ReadString();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		VFXTriggerContinueFireKilledAsset1P = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			VFXTriggerContinueFireKilledAsset1P.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		VFXTriggerContinueFireKilledAsset3P = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			VFXTriggerContinueFireKilledAsset3P.Add(item7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		VFXTriggerContinueFireKilledCount = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item8 = _buf.ReadInt();
			VFXTriggerContinueFireKilledCount.Add(item8);
		}
		VFXTriggerFireKilledSound = _buf.ReadString();
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		VFXTriggerContinueFireKilledSound = new List<string>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			string item9 = _buf.ReadString();
			VFXTriggerContinueFireKilledSound.Add(item9);
		}
		VFXTriggerFireAroundAsset1P = _buf.ReadString();
		VFXTriggerShowOffAsset1P = _buf.ReadString();
		VFXTriggerChangeClipAsset1P = _buf.ReadInt();
		VFXTriggerEquipWeaponAsset1P = _buf.ReadString();
		VFXKeepNormalAsset1P = _buf.ReadInt();
		VFXKeepNormalAsset3P = _buf.ReadInt();
		VFXTriggersSocketName1P = _buf.ReadString();
		VFXMagazineNormalAsset1P = _buf.ReadInt();
		VFXMagazineNormalAsset3P = _buf.ReadInt();
		VFXMagazineSocketName = _buf.ReadString();
		VFXDynamicFireKilledAsset1P = _buf.ReadString();
		VFXDynamicFireAroundAsset1P = _buf.ReadString();
		VFXDynamicShowOffAsset1P = _buf.ReadString();
		VFXDynamicChangeClipAsset1P = _buf.ReadString();
		VFXDynamicEquipWeaponAsset1P = _buf.ReadString();
		VFXDynamicKeepNormalAsset1P = _buf.ReadString();
		VFXDynamicReloadAmmoAsset1P = _buf.ReadString();
		VFXDynamicFireKilledSocketName1P = _buf.ReadString();
		VFXDynamicFireAroundSocketName1P = _buf.ReadString();
		VFXDynamicShowOffSocketName1P = _buf.ReadString();
		VFXDynamicChangeClipSocketName1P = _buf.ReadString();
		VFXDynamicEquipWeaponSocketName1P = _buf.ReadString();
		VFXDynamicKeepSocketName1P = _buf.ReadString();
		VFXDynamicReloadAmmoSocketName1P = _buf.ReadString();
		VFXIgniteFlameAsset = _buf.ReadString();
		VFXLighterAsset = _buf.ReadString();
		LighterSocketName = _buf.ReadString();
		RopeFireSocketTpName = _buf.ReadString();
		VFXRopeTpAsset = _buf.ReadString();
		IsGunSightWeapon = _buf.ReadBool();
		AudioRegardAsIsSingleFireWeapon = _buf.ReadBool();
		FireCloseSoundFp = _buf.ReadString();
		FireFarSoundFp = _buf.ReadString();
		FireCloseSoundTp = _buf.ReadString();
		FireFarSoundTp = _buf.ReadString();
		FireLoopSoundStartTp = _buf.ReadString();
		FireLoopSoundStopTp = _buf.ReadString();
		FireTailSoundTp = _buf.ReadString();
		SecondFireLoopSoundTp = _buf.ReadString();
		SecondFireTailSoundTp = _buf.ReadString();
		FireLoopSoundStartFp = _buf.ReadString();
		FireLoopSoundStopFp = _buf.ReadString();
		FireTailSoundFp = _buf.ReadString();
		SecondFireLoopSoundFp = _buf.ReadString();
		SecondFireTailSoundFp = _buf.ReadString();
		FireEmptySound = _buf.ReadString();
		FireCloseSoundFpInDoor = _buf.ReadString();
		FireCloseSoundTpInDoor = _buf.ReadString();
		FireLoopSoundStartFpInDoor = _buf.ReadString();
		FireLoopSoundStopFpInDoor = _buf.ReadString();
		FireLoopSoundStartTpInDoor = _buf.ReadString();
		FireLoopSoundStopTpInDoor = _buf.ReadString();
		FireTailSoundTpInDoor = _buf.ReadString();
		FireTailSoundFpInDoor = _buf.ReadString();
		FireEmptySoundInDoor = _buf.ReadString();
		EnemyBallisticSound = _buf.ReadString();
		TriggerSoundOverheatPercent = _buf.ReadInt();
		OverheatTriggerStartSound = _buf.ReadString();
		OverheatTriggerStopSound = _buf.ReadString();
		OverheatTriggerFullSound = _buf.ReadString();
		OverheatRTPCSound = _buf.ReadString();
		HitTargetSound = _buf.ReadString();
		HitTargetWeaknessSound = _buf.ReadString();
		KillTargetSound = _buf.ReadString();
		KillTargetWeaknessSound = _buf.ReadString();
		ReloadSound1P = _buf.ReadString();
		ReloadSound3P = _buf.ReadString();
		StopReloadSound1P = _buf.ReadString();
		StopReloadSound3P = _buf.ReadString();
		EmptyReloadSound1P = _buf.ReadString();
		EmptyReloadSound3P = _buf.ReadString();
		StopEmptyReloadSound1P = _buf.ReadString();
		StopEmptyReloadSound3P = _buf.ReadString();
		EnableSingleReloadSound = _buf.ReadBool();
		Reload1SoundStart = _buf.ReadString();
		Reload1SoundStop = _buf.ReadString();
		Reload2SoundStart = _buf.ReadString();
		Reload2SoundStop = _buf.ReadString();
		Reload3SoundStart = _buf.ReadString();
		Reload3SoundStop = _buf.ReadString();
		Reload4SoundStart = _buf.ReadString();
		Reload4SoundStop = _buf.ReadString();
		Reload5SoundStart = _buf.ReadString();
		Reload5SoundStop = _buf.ReadString();
		EnergyBuffFireCloseSoundFp = _buf.ReadString();
		EnergyBuffFireCloseSoundTp = _buf.ReadString();
		EnergyBuffFireLoopSoundStartFp = _buf.ReadString();
		EnergyBuffFireLoopSoundStartTp = _buf.ReadString();
		EnergyBuffFireLoopSoundStopFp = _buf.ReadString();
		EnergyBuffFireLoopSoundStopTp = _buf.ReadString();
		EnergyBuffMuzzleFlashAsset = _buf.ReadInt();
		KillTargetVFXSound = _buf.ReadString();
		PreFirePlayFp = _buf.ReadString();
		PreFireStopFp = _buf.ReadString();
		PreFirePlayTp = _buf.ReadString();
		PreFireStopTp = _buf.ReadString();
		ZoomingSound1P = _buf.ReadString();
		ZoomRecoverSound1P = _buf.ReadString();
		DeploySound1P = _buf.ReadString();
		DeploySound3P = _buf.ReadString();
		DeployStopSound1P = _buf.ReadString();
		DeployStopSound3P = _buf.ReadString();
		SecondDeploySound = _buf.ReadString();
		SecondDeployStopSound = _buf.ReadString();
		WeaponImpactSound = _buf.ReadString();
		FireSoundCloseDis = _buf.ReadInt();
		FireDelayTime = _buf.ReadFloat();
		RemainingCount = _buf.ReadFloat();
		SilencerFireSoundFP = _buf.ReadString();
		SilencerFireSoundTP = _buf.ReadString();
		SilencerLoadSoundFP = _buf.ReadString();
		StopSilencerLoadSoundFP = _buf.ReadString();
		SilencerUnLoadSoundFP = _buf.ReadString();
		StopSilencerUnLoadSoundFP = _buf.ReadString();
		ClearShotShellsSoundOnDead = _buf.ReadBool();
		ShotShellsSoundFP = _buf.ReadString();
		ContinuousShotShellsDelayTime = _buf.ReadFloat();
		ContinuousShotShellsSoundFP = _buf.ReadString();
		ShotShellsDelayTime = _buf.ReadFloat();
		EmptySoundFP = _buf.ReadString();
		ReloadLoopSoundFP = _buf.ReadString();
		EmptySoundTP = _buf.ReadString();
		ReloadLoopSoundTP = _buf.ReadString();
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		AppreciateWeaponSounds = new List<string>(num13);
		for (int num14 = 0; num14 < num13; num14++)
		{
			string item10 = _buf.ReadString();
			AppreciateWeaponSounds.Add(item10);
		}
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		AppreciateWeaponStopSounds = new List<string>(num15);
		for (int num16 = 0; num16 < num15; num16++)
		{
			string item11 = _buf.ReadString();
			AppreciateWeaponStopSounds.Add(item11);
		}
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		AppreciateWeaponSoundDelays = new List<float>(num17);
		for (int num18 = 0; num18 < num17; num18++)
		{
			float item12 = _buf.ReadFloat();
			AppreciateWeaponSoundDelays.Add(item12);
		}
		HalfBodySizeX = _buf.ReadFloat();
		HalfBodySizeY = _buf.ReadFloat();
		ProjectileEnable = _buf.ReadBool();
		BallisticID = _buf.ReadInt();
		int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
		GunBuffIDs = new List<int>(num19);
		for (int num20 = 0; num20 < num19; num20++)
		{
			int item13 = _buf.ReadInt();
			GunBuffIDs.Add(item13);
		}
		GunPassiveSkillGroupID = _buf.ReadInt();
		IsDual = _buf.ReadBool();
		DualWeaponAlternatingFirePriority = _buf.ReadInt();
		FireCloseSoundFpL = _buf.ReadString();
		FireFarSoundFpL = _buf.ReadString();
		FireCloseSoundTpL = _buf.ReadString();
		FireFarSoundTpL = _buf.ReadString();
		FireCloseSoundFpInDoorL = _buf.ReadString();
		FireCloseSoundTpInDoorL = _buf.ReadString();
		EnergyBuffFireCloseSoundFpL = _buf.ReadString();
		EnergyBuffFireCloseSoundTpL = _buf.ReadString();
		EnergyBuffMuzzleFlashAssetL = _buf.ReadInt();
		MuzzleFlashAssetL = _buf.ReadInt();
		MuzzleHotSmokeNumL = _buf.ReadInt();
		MuzzleHotSmokeAssetL = _buf.ReadInt();
		EjectPortHotSmokeAssetL = _buf.ReadInt();
		MuzzleDistortionAssetL = _buf.ReadInt();
		EjectPortDistortionSocketL = _buf.ReadInt();
		int num21 = Math.Min(_buf.ReadSize(), _buf.Size);
		FireTrackFlashAssetsFPL = new List<int>(num21);
		for (int num22 = 0; num22 < num21; num22++)
		{
			int item14 = _buf.ReadInt();
			FireTrackFlashAssetsFPL.Add(item14);
		}
		int num23 = Math.Min(_buf.ReadSize(), _buf.Size);
		FireTrackFlashAssetsTPL = new List<int>(num23);
		for (int num24 = 0; num24 < num23; num24++)
		{
			int item15 = _buf.ReadInt();
			FireTrackFlashAssetsTPL.Add(item15);
		}
		int num25 = Math.Min(_buf.ReadSize(), _buf.Size);
		FireTrackSmokeAssetsFPL = new List<int>(num25);
		for (int num26 = 0; num26 < num25; num26++)
		{
			int item16 = _buf.ReadInt();
			FireTrackSmokeAssetsFPL.Add(item16);
		}
		int num27 = Math.Min(_buf.ReadSize(), _buf.Size);
		FireTrackSmokeAssetsTPL = new List<int>(num27);
		for (int num28 = 0; num28 < num27; num28++)
		{
			int item17 = _buf.ReadInt();
			FireTrackSmokeAssetsTPL.Add(item17);
		}
		TrackMinDistanceL = _buf.ReadFloat();
		IntervalNumTrackL = _buf.ReadInt();
		VFXTriggerFireKilledAsset1PL = _buf.ReadInt();
		int num29 = Math.Min(_buf.ReadSize(), _buf.Size);
		VFXTriggerContinueFireKilledAsset1PL = new List<int>(num29);
		for (int num30 = 0; num30 < num29; num30++)
		{
			int item18 = _buf.ReadInt();
			VFXTriggerContinueFireKilledAsset1PL.Add(item18);
		}
		int num31 = Math.Min(_buf.ReadSize(), _buf.Size);
		VFXTriggerContinueFireKilledAsset3PL = new List<int>(num31);
		for (int num32 = 0; num32 < num31; num32++)
		{
			int item19 = _buf.ReadInt();
			VFXTriggerContinueFireKilledAsset3PL.Add(item19);
		}
		int num33 = Math.Min(_buf.ReadSize(), _buf.Size);
		VFXTriggerContinueFireKilledCountL = new List<int>(num33);
		for (int num34 = 0; num34 < num33; num34++)
		{
			int item20 = _buf.ReadInt();
			VFXTriggerContinueFireKilledCountL.Add(item20);
		}
		VFXTriggerFireKilledSoundL = _buf.ReadString();
		int num35 = Math.Min(_buf.ReadSize(), _buf.Size);
		VFXTriggerContinueFireKilledSoundL = new List<string>(num35);
		for (int num36 = 0; num36 < num35; num36++)
		{
			string item21 = _buf.ReadString();
			VFXTriggerContinueFireKilledSoundL.Add(item21);
		}
		VFXKeepNormalAsset1PL = _buf.ReadInt();
		VFXKeepNormalAsset3PL = _buf.ReadInt();
		VFXTriggersSocketName1PL = _buf.ReadString();
		VFXMagazineNormalAsset1PL = _buf.ReadInt();
		VFXMagazineNormalAsset3PL = _buf.ReadInt();
		VFXMagazineSocketNameL = _buf.ReadString();
	}

	public static WeaponPersistenceConfigComponentData DeserializeWeaponPersistenceConfigComponentData(ByteBuf _buf)
	{
		return _buf.ReadInt() switch
		{
			1048665230 => (WeaponPersistenceConfigComponentData)new WeaponPersistenceConfigInstantData(_buf), 
			-602318051 => new WeaponPersistenceConfigInstantSniperData(_buf), 
			_ => throw new SerializationException(), 
		};
	}

	public virtual void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ Key:" + Key + ",StateMachineTypeName:" + StateMachineTypeName + ",FireLogicType:" + FireLogicType + ",FireLogicClassName:" + FireLogicClassName + ",FireLogicClassConfigFileName:" + FireLogicClassConfigFileName + ",SecondaryFireLogicClassName:" + SecondaryFireLogicClassName + ",SecondaryFireLogicConfigFileName:" + SecondaryFireLogicConfigFileName + ",ImpactClassName:" + ImpactClassName + ",DecalAndHitConfigFileName:" + DecalAndHitConfigFileName + ",SecondaryImpactClassName:" + SecondaryImpactClassName + ",SecondaryDecalAndHitConfigFileName:" + SecondaryDecalAndHitConfigFileName + ",WeaponRange:" + WeaponRange + ",WeaponWeight:" + WeaponWeight + ",BuyPrice:" + BuyPrice + ",KillAdward:" + KillAdward + ",Deceleration:" + Deceleration + ",WeaponNickName:" + WeaponNickName + ",MeshAssetName1P:" + MeshAssetName1P + ",MeshAssetName3P:" + MeshAssetName3P + ",MeshAssetNameL1P:" + MeshAssetNameL1P + ",MeshAssetNameL3P:" + MeshAssetNameL3P + ",MeshAssetName4Lobby:" + MeshAssetName4Lobby + ",WeaponSocketName:" + WeaponSocketName + ",WeaponSocketNameL:" + WeaponSocketNameL + ",WeaponBackSocketName:" + WeaponBackSocketName + ",CameraFOV3P:" + CameraFOV3P + ",CameraFOV1P:" + CameraFOV1P + ",SwitchTime:" + SwitchTime + ",SmokeAsset1P:" + SmokeAsset1P + ",SmokeAsset3P:" + SmokeAsset3P + ",DropClipAssetID1P:" + DropClipAssetID1P + ",WeaponMaxWalkSpeed:" + WeaponMaxWalkSpeed + ",WeaponAimSpeed:" + WeaponAimSpeed + ",WeaponFireSpeed:" + WeaponFireSpeed + ",WeaponSprintSpeed:" + WeaponSprintSpeed + ",WeaponMaxWalkSpeedBack:" + WeaponMaxWalkSpeedBack + ",WeaponAimSpeedBack:" + WeaponAimSpeedBack + ",WeaponFireSpeedBack:" + WeaponFireSpeedBack + ",WeaponSprintSpeedBack:" + WeaponSprintSpeedBack + ",WeaponCanDiscard:" + WeaponCanDiscard + ",PickUpAssetName:" + PickUpAssetName + ",MaxDecalDistance:" + MaxDecalDistance + ",MaxDecalDistanceFar:" + MaxDecalDistanceFar + ",BEquipSilencer:" + BEquipSilencer + ",KillCounterAssetName:" + KillCounterAssetName + ",ClipHudAssetName1P:" + ClipHudAssetName1P + ",ClipHudAssetName3P:" + ClipHudAssetName3P + ",SniperDelayEffect:" + SniperDelayEffect + ",SniperDelayEffectTime:" + SniperDelayEffectTime + ",SniperDelayEffectSocketName:" + SniperDelayEffectSocketName + ",MuzzleSecondFlashAsset1P:" + MuzzleSecondFlashAsset1P + ",MuzzleFlashAsset:" + MuzzleFlashAsset + ",MuzzleHotSmokeSocketName:" + MuzzleHotSmokeSocketName + ",MuzzleFlashSocketName:" + MuzzleFlashSocketName + ",MuzzleHotSmokeAsset:" + MuzzleHotSmokeAsset + ",EjectPortHotSmokeAsset:" + EjectPortHotSmokeAsset + ",MuzzleDistortionAsset:" + MuzzleDistortionAsset + ",EjectPortDistortionSocket:" + EjectPortDistortionSocket + ",FireTrackFlashAssetsFP:" + StringUtil.CollectionToString(FireTrackFlashAssetsFP) + ",FireTrackFlashAssetsTP:" + StringUtil.CollectionToString(FireTrackFlashAssetsTP) + ",FireTrackSmokeAssetsFP:" + StringUtil.CollectionToString(FireTrackSmokeAssetsFP) + ",FireTrackSmokeAssetsTP:" + StringUtil.CollectionToString(FireTrackSmokeAssetsTP) + ",FireTrackFlashSpeed:" + FireTrackFlashSpeed + ",FireTrackSmokeTimeFP:" + FireTrackSmokeTimeFP + ",FireTrackSmokeTimeTP:" + FireTrackSmokeTimeTP + ",TrackMinDistance:" + TrackMinDistance + ",IntervalNumTrack:" + IntervalNumTrack + ",MuzzleHotSmokeNum:" + MuzzleHotSmokeNum + ",ShellDropAsset1P:" + ShellDropAsset1P + ",ShellDropSocketName1P:" + ShellDropSocketName1P + ",ShellDropAsset3P:" + ShellDropAsset3P + ",ShellDropSocketName3P:" + ShellDropSocketName3P + ",ShellDropAssetL1P:" + ShellDropAssetL1P + ",ShellDropSocketNameL1P:" + ShellDropSocketNameL1P + ",ShellDropAssetL3P:" + ShellDropAssetL3P + ",ShellDropSocketNameL3P:" + ShellDropSocketNameL3P + ",AnimPartical1P:" + AnimPartical1P + ",AnimPartical1PName:" + AnimPartical1PName + ",LightPointAsset:" + LightPointAsset + ",LightPointAsset3P:" + LightPointAsset3P + ",QuickStopSpeed:" + QuickStopSpeed + ",QuickStopTime:" + QuickStopTime + ",QuickStopMoveSpread:" + QuickStopMoveSpread + ",UseCommonAmmos:" + UseCommonAmmos + ",SilencerFlashAsset1P:" + SilencerFlashAsset1P + ",SilencerFlashAsset3P:" + SilencerFlashAsset3P + ",SilencerSmokeAsset1P:" + SilencerSmokeAsset1P + ",SilencerSmokeAsset3P:" + SilencerSmokeAsset3P + ",TrackMuzzleOnPoint1P:" + TrackMuzzleOnPoint1P + ",TrackMuzzlePoint1P:" + StringUtil.CollectionToString(TrackMuzzlePoint1P) + ",VFXTriggerFireKilledAsset1P:" + VFXTriggerFireKilledAsset1P + ",VFXTriggerFireKilledDeadAsset1P:" + VFXTriggerFireKilledDeadAsset1P + ",VFXTriggerFireKilledDeadAsset3P:" + VFXTriggerFireKilledDeadAsset3P + ",VFXTriggerFireKilledDeadAssetSocketName:" + VFXTriggerFireKilledDeadAssetSocketName + ",VFXTriggerWeakFireKilledDeadAsset1P:" + VFXTriggerWeakFireKilledDeadAsset1P + ",VFXTriggerWeakFireKilledDeadAsset3P:" + VFXTriggerWeakFireKilledDeadAsset3P + ",VFXTriggerWeakFireKilledDeadAssetSocketName:" + VFXTriggerWeakFireKilledDeadAssetSocketName + ",VFXTriggerContinueFireKilledAsset1P:" + StringUtil.CollectionToString(VFXTriggerContinueFireKilledAsset1P) + ",VFXTriggerContinueFireKilledAsset3P:" + StringUtil.CollectionToString(VFXTriggerContinueFireKilledAsset3P) + ",VFXTriggerContinueFireKilledCount:" + StringUtil.CollectionToString(VFXTriggerContinueFireKilledCount) + ",VFXTriggerFireKilledSound:" + VFXTriggerFireKilledSound + ",VFXTriggerContinueFireKilledSound:" + StringUtil.CollectionToString(VFXTriggerContinueFireKilledSound) + ",VFXTriggerFireAroundAsset1P:" + VFXTriggerFireAroundAsset1P + ",VFXTriggerShowOffAsset1P:" + VFXTriggerShowOffAsset1P + ",VFXTriggerChangeClipAsset1P:" + VFXTriggerChangeClipAsset1P + ",VFXTriggerEquipWeaponAsset1P:" + VFXTriggerEquipWeaponAsset1P + ",VFXKeepNormalAsset1P:" + VFXKeepNormalAsset1P + ",VFXKeepNormalAsset3P:" + VFXKeepNormalAsset3P + ",VFXTriggersSocketName1P:" + VFXTriggersSocketName1P + ",VFXMagazineNormalAsset1P:" + VFXMagazineNormalAsset1P + ",VFXMagazineNormalAsset3P:" + VFXMagazineNormalAsset3P + ",VFXMagazineSocketName:" + VFXMagazineSocketName + ",VFXDynamicFireKilledAsset1P:" + VFXDynamicFireKilledAsset1P + ",VFXDynamicFireAroundAsset1P:" + VFXDynamicFireAroundAsset1P + ",VFXDynamicShowOffAsset1P:" + VFXDynamicShowOffAsset1P + ",VFXDynamicChangeClipAsset1P:" + VFXDynamicChangeClipAsset1P + ",VFXDynamicEquipWeaponAsset1P:" + VFXDynamicEquipWeaponAsset1P + ",VFXDynamicKeepNormalAsset1P:" + VFXDynamicKeepNormalAsset1P + ",VFXDynamicReloadAmmoAsset1P:" + VFXDynamicReloadAmmoAsset1P + ",VFXDynamicFireKilledSocketName1P:" + VFXDynamicFireKilledSocketName1P + ",VFXDynamicFireAroundSocketName1P:" + VFXDynamicFireAroundSocketName1P + ",VFXDynamicShowOffSocketName1P:" + VFXDynamicShowOffSocketName1P + ",VFXDynamicChangeClipSocketName1P:" + VFXDynamicChangeClipSocketName1P + ",VFXDynamicEquipWeaponSocketName1P:" + VFXDynamicEquipWeaponSocketName1P + ",VFXDynamicKeepSocketName1P:" + VFXDynamicKeepSocketName1P + ",VFXDynamicReloadAmmoSocketName1P:" + VFXDynamicReloadAmmoSocketName1P + ",VFXIgniteFlameAsset:" + VFXIgniteFlameAsset + ",VFXLighterAsset:" + VFXLighterAsset + ",LighterSocketName:" + LighterSocketName + ",RopeFireSocketTpName:" + RopeFireSocketTpName + ",VFXRopeTpAsset:" + VFXRopeTpAsset + ",IsGunSightWeapon:" + IsGunSightWeapon + ",AudioRegardAsIsSingleFireWeapon:" + AudioRegardAsIsSingleFireWeapon + ",FireCloseSoundFp:" + FireCloseSoundFp + ",FireFarSoundFp:" + FireFarSoundFp + ",FireCloseSoundTp:" + FireCloseSoundTp + ",FireFarSoundTp:" + FireFarSoundTp + ",FireLoopSoundStartTp:" + FireLoopSoundStartTp + ",FireLoopSoundStopTp:" + FireLoopSoundStopTp + ",FireTailSoundTp:" + FireTailSoundTp + ",SecondFireLoopSoundTp:" + SecondFireLoopSoundTp + ",SecondFireTailSoundTp:" + SecondFireTailSoundTp + ",FireLoopSoundStartFp:" + FireLoopSoundStartFp + ",FireLoopSoundStopFp:" + FireLoopSoundStopFp + ",FireTailSoundFp:" + FireTailSoundFp + ",SecondFireLoopSoundFp:" + SecondFireLoopSoundFp + ",SecondFireTailSoundFp:" + SecondFireTailSoundFp + ",FireEmptySound:" + FireEmptySound + ",FireCloseSoundFpInDoor:" + FireCloseSoundFpInDoor + ",FireCloseSoundTpInDoor:" + FireCloseSoundTpInDoor + ",FireLoopSoundStartFpInDoor:" + FireLoopSoundStartFpInDoor + ",FireLoopSoundStopFpInDoor:" + FireLoopSoundStopFpInDoor + ",FireLoopSoundStartTpInDoor:" + FireLoopSoundStartTpInDoor + ",FireLoopSoundStopTpInDoor:" + FireLoopSoundStopTpInDoor + ",FireTailSoundTpInDoor:" + FireTailSoundTpInDoor + ",FireTailSoundFpInDoor:" + FireTailSoundFpInDoor + ",FireEmptySoundInDoor:" + FireEmptySoundInDoor + ",EnemyBallisticSound:" + EnemyBallisticSound + ",TriggerSoundOverheatPercent:" + TriggerSoundOverheatPercent + ",OverheatTriggerStartSound:" + OverheatTriggerStartSound + ",OverheatTriggerStopSound:" + OverheatTriggerStopSound + ",OverheatTriggerFullSound:" + OverheatTriggerFullSound + ",OverheatRTPCSound:" + OverheatRTPCSound + ",HitTargetSound:" + HitTargetSound + ",HitTargetWeaknessSound:" + HitTargetWeaknessSound + ",KillTargetSound:" + KillTargetSound + ",KillTargetWeaknessSound:" + KillTargetWeaknessSound + ",ReloadSound1P:" + ReloadSound1P + ",ReloadSound3P:" + ReloadSound3P + ",StopReloadSound1P:" + StopReloadSound1P + ",StopReloadSound3P:" + StopReloadSound3P + ",EmptyReloadSound1P:" + EmptyReloadSound1P + ",EmptyReloadSound3P:" + EmptyReloadSound3P + ",StopEmptyReloadSound1P:" + StopEmptyReloadSound1P + ",StopEmptyReloadSound3P:" + StopEmptyReloadSound3P + ",EnableSingleReloadSound:" + EnableSingleReloadSound + ",Reload1SoundStart:" + Reload1SoundStart + ",Reload1SoundStop:" + Reload1SoundStop + ",Reload2SoundStart:" + Reload2SoundStart + ",Reload2SoundStop:" + Reload2SoundStop + ",Reload3SoundStart:" + Reload3SoundStart + ",Reload3SoundStop:" + Reload3SoundStop + ",Reload4SoundStart:" + Reload4SoundStart + ",Reload4SoundStop:" + Reload4SoundStop + ",Reload5SoundStart:" + Reload5SoundStart + ",Reload5SoundStop:" + Reload5SoundStop + ",EnergyBuffFireCloseSoundFp:" + EnergyBuffFireCloseSoundFp + ",EnergyBuffFireCloseSoundTp:" + EnergyBuffFireCloseSoundTp + ",EnergyBuffFireLoopSoundStartFp:" + EnergyBuffFireLoopSoundStartFp + ",EnergyBuffFireLoopSoundStartTp:" + EnergyBuffFireLoopSoundStartTp + ",EnergyBuffFireLoopSoundStopFp:" + EnergyBuffFireLoopSoundStopFp + ",EnergyBuffFireLoopSoundStopTp:" + EnergyBuffFireLoopSoundStopTp + ",EnergyBuffMuzzleFlashAsset:" + EnergyBuffMuzzleFlashAsset + ",KillTargetVFXSound:" + KillTargetVFXSound + ",PreFirePlayFp:" + PreFirePlayFp + ",PreFireStopFp:" + PreFireStopFp + ",PreFirePlayTp:" + PreFirePlayTp + ",PreFireStopTp:" + PreFireStopTp + ",ZoomingSound1P:" + ZoomingSound1P + ",ZoomRecoverSound1P:" + ZoomRecoverSound1P + ",DeploySound1P:" + DeploySound1P + ",DeploySound3P:" + DeploySound3P + ",DeployStopSound1P:" + DeployStopSound1P + ",DeployStopSound3P:" + DeployStopSound3P + ",SecondDeploySound:" + SecondDeploySound + ",SecondDeployStopSound:" + SecondDeployStopSound + ",WeaponImpactSound:" + WeaponImpactSound + ",FireSoundCloseDis:" + FireSoundCloseDis + ",FireDelayTime:" + FireDelayTime + ",RemainingCount:" + RemainingCount + ",SilencerFireSoundFP:" + SilencerFireSoundFP + ",SilencerFireSoundTP:" + SilencerFireSoundTP + ",SilencerLoadSoundFP:" + SilencerLoadSoundFP + ",StopSilencerLoadSoundFP:" + StopSilencerLoadSoundFP + ",SilencerUnLoadSoundFP:" + SilencerUnLoadSoundFP + ",StopSilencerUnLoadSoundFP:" + StopSilencerUnLoadSoundFP + ",ClearShotShellsSoundOnDead:" + ClearShotShellsSoundOnDead + ",ShotShellsSoundFP:" + ShotShellsSoundFP + ",ContinuousShotShellsDelayTime:" + ContinuousShotShellsDelayTime + ",ContinuousShotShellsSoundFP:" + ContinuousShotShellsSoundFP + ",ShotShellsDelayTime:" + ShotShellsDelayTime + ",EmptySoundFP:" + EmptySoundFP + ",ReloadLoopSoundFP:" + ReloadLoopSoundFP + ",EmptySoundTP:" + EmptySoundTP + ",ReloadLoopSoundTP:" + ReloadLoopSoundTP + ",AppreciateWeaponSounds:" + StringUtil.CollectionToString(AppreciateWeaponSounds) + ",AppreciateWeaponStopSounds:" + StringUtil.CollectionToString(AppreciateWeaponStopSounds) + ",AppreciateWeaponSoundDelays:" + StringUtil.CollectionToString(AppreciateWeaponSoundDelays) + ",HalfBodySizeX:" + HalfBodySizeX + ",HalfBodySizeY:" + HalfBodySizeY + ",ProjectileEnable:" + ProjectileEnable + ",BallisticID:" + BallisticID + ",GunBuffIDs:" + StringUtil.CollectionToString(GunBuffIDs) + ",GunPassiveSkillGroupID:" + GunPassiveSkillGroupID + ",IsDual:" + IsDual + ",DualWeaponAlternatingFirePriority:" + DualWeaponAlternatingFirePriority + ",FireCloseSoundFpL:" + FireCloseSoundFpL + ",FireFarSoundFpL:" + FireFarSoundFpL + ",FireCloseSoundTpL:" + FireCloseSoundTpL + ",FireFarSoundTpL:" + FireFarSoundTpL + ",FireCloseSoundFpInDoorL:" + FireCloseSoundFpInDoorL + ",FireCloseSoundTpInDoorL:" + FireCloseSoundTpInDoorL + ",EnergyBuffFireCloseSoundFpL:" + EnergyBuffFireCloseSoundFpL + ",EnergyBuffFireCloseSoundTpL:" + EnergyBuffFireCloseSoundTpL + ",EnergyBuffMuzzleFlashAssetL:" + EnergyBuffMuzzleFlashAssetL + ",MuzzleFlashAssetL:" + MuzzleFlashAssetL + ",MuzzleHotSmokeNumL:" + MuzzleHotSmokeNumL + ",MuzzleHotSmokeAssetL:" + MuzzleHotSmokeAssetL + ",EjectPortHotSmokeAssetL:" + EjectPortHotSmokeAssetL + ",MuzzleDistortionAssetL:" + MuzzleDistortionAssetL + ",EjectPortDistortionSocketL:" + EjectPortDistortionSocketL + ",FireTrackFlashAssetsFPL:" + StringUtil.CollectionToString(FireTrackFlashAssetsFPL) + ",FireTrackFlashAssetsTPL:" + StringUtil.CollectionToString(FireTrackFlashAssetsTPL) + ",FireTrackSmokeAssetsFPL:" + StringUtil.CollectionToString(FireTrackSmokeAssetsFPL) + ",FireTrackSmokeAssetsTPL:" + StringUtil.CollectionToString(FireTrackSmokeAssetsTPL) + ",TrackMinDistanceL:" + TrackMinDistanceL + ",IntervalNumTrackL:" + IntervalNumTrackL + ",VFXTriggerFireKilledAsset1PL:" + VFXTriggerFireKilledAsset1PL + ",VFXTriggerContinueFireKilledAsset1PL:" + StringUtil.CollectionToString(VFXTriggerContinueFireKilledAsset1PL) + ",VFXTriggerContinueFireKilledAsset3PL:" + StringUtil.CollectionToString(VFXTriggerContinueFireKilledAsset3PL) + ",VFXTriggerContinueFireKilledCountL:" + StringUtil.CollectionToString(VFXTriggerContinueFireKilledCountL) + ",VFXTriggerFireKilledSoundL:" + VFXTriggerFireKilledSoundL + ",VFXTriggerContinueFireKilledSoundL:" + StringUtil.CollectionToString(VFXTriggerContinueFireKilledSoundL) + ",VFXKeepNormalAsset1PL:" + VFXKeepNormalAsset1PL + ",VFXKeepNormalAsset3PL:" + VFXKeepNormalAsset3PL + ",VFXTriggersSocketName1PL:" + VFXTriggersSocketName1PL + ",VFXMagazineNormalAsset1PL:" + VFXMagazineNormalAsset1PL + ",VFXMagazineNormalAsset3PL:" + VFXMagazineNormalAsset3PL + ",VFXMagazineSocketNameL:" + VFXMagazineSocketNameL + ",}";
	}
}
