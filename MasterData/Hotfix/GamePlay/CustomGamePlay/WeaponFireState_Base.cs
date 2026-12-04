#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.GamePlay;
using cfg.common;

namespace CustomGamePlay;

internal class WeaponFireState_Base : WeaponFSMState_Base
{
	protected List<ImpactInfo> m_ImpactList = new List<ImpactInfo>();

	protected List<ImpactInfo> AllBulletImpacts = new List<ImpactInfo>();

	private bool _loopFireAudioEnable;

	private bool _energyloopFireAudioEnable;

	private Action _OnVirtualAbilityInterruptAction;

	private bool bAutoReloadTimerIsRunning;

	private float _autoReloadTimer;

	private bool bFiringRateIsZero;

	protected bool RegisteredListener;

	private AntiCheatSwitchSingletonComponent _AntiCheatSwitchSingletonComponent;

	private static List<ImpactInfo> autonomousShotImpactInfos = new List<ImpactInfo>();

	private static List<float3> autonomousShotBulletList = new List<float3>();

	private AudioUtil.LoopAudioInfo _loopAudioInfo;

	private AudioUtil.LoopAudioInfo _energyLoopAudioInfo;

	private bool _isAutonomousEntity;

	private bool _isOwnerRoleEntityNotAI;

	private AntiCheatSwitchSingletonComponent mAntiCheatSwitchSingletonComponent
	{
		get
		{
			if (_AntiCheatSwitchSingletonComponent == null)
			{
				_AntiCheatSwitchSingletonComponent = attachedWorld?.GetSingletonComponent<AntiCheatSwitchSingletonComponent>();
			}
			return _AntiCheatSwitchSingletonComponent;
		}
	}

	protected void AddDuringFireCameraEffectOnEnter()
	{
		if (IsCameraOwnerEntity() && attachedWorld.IsRunningClient() && currentFireLogicComp is WeaponFireLogicInstantComponent)
		{
			WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>();
			string text = null;
			text = ((!WeaponStateUtil.GetWeaponIsInGeneralAdsState(attachedEntity)) ? weaponFireLogicValue.HipFireDuringFireStateCameraEffect : weaponFireLogicValue.AimSightDuringFireStateCameraEffect);
			if (text != string.Empty)
			{
				CameraUtil.AddCameraEffect(OwnerRoleEntity, text);
			}
		}
	}

	protected void RemoveDuringFireCameraEffectOnExit()
	{
		if (IsCameraOwnerEntity() && attachedWorld.IsRunningClient() && currentFireLogicComp is WeaponFireLogicInstantComponent)
		{
			WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>();
			string text = null;
			text = ((!WeaponStateUtil.GetWeaponIsInGeneralAdsState(attachedEntity)) ? weaponFireLogicValue.HipFireDuringFireStateCameraEffect : weaponFireLogicValue.AimSightDuringFireStateCameraEffect);
			if (text != string.Empty)
			{
				CameraEffectLayer cameraEffectLayerDuringFireState = (CameraEffectLayer)weaponFireLogicValue.CameraEffectLayerDuringFireState;
				CameraUtil.RemoveCameraEffect(OwnerRoleEntity, cameraEffectLayerDuringFireState, text);
			}
		}
	}

	protected void AddOnShotBeginCameraEffect()
	{
		if (IsCameraOwnerEntity() && attachedWorld.IsRunningClient() && currentFireLogicComp is WeaponFireLogicInstantComponent)
		{
			string text = null;
			bool weaponIsInGeneralAdsState = WeaponStateUtil.GetWeaponIsInGeneralAdsState(attachedEntity);
			WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>();
			text = ((!weaponIsInGeneralAdsState) ? weaponFireLogicValue.HipFireOnShotBeginCameraEffect : weaponFireLogicValue.AimSightOnShotBeginCameraEffect);
			if (text != string.Empty)
			{
				CameraUtil.AddCameraEffect(OwnerRoleEntity, text);
			}
		}
	}

	public WeaponFireState_Base(CombatActorWeapon combatActorWeapon, World w)
		: base(combatActorWeapon, w)
	{
		_OnVirtualAbilityInterruptAction = OnVirtualAbilityInterrupt;
	}

	protected override void SetFSMTransition()
	{
		base.SetFSMTransition();
		if (IsAutonomousEntity())
		{
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).AddTransition(new Transition<byte>(5, 7, (Transition<byte> t) => !WeaponFireUtil.CantReload(attachedWorld, attachedEntity) && attachedCombatActorWeapon.IsReloadInput && CanReload_AmmoNotReachMax()));
		}
	}

	public override void OnEnter()
	{
		base.OnEnter();
		IMessageSystem service = attachedWorld.GetService<IMessageSystem>("MessageService");
		if (!RegisteredListener)
		{
			service.AddListenerCB<uint, uint>(8100u, OnCameraFollowEntityChanged);
			RegisteredListener = true;
		}
		ResetReloadVar();
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunRaise);
		CheckEquipWeaponMesh();
		OnEnterAfterCheckEquip();
		if (attachedWorld.IsRunningDedicatedServer() && IsAutonomousEntity())
		{
			MoveStateEnterCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateEnterCommandArgs>();
			oneObject.Init(1);
			PassiveSkillUtils.DoCommand(attachedWorld, OwnerRoleEntity.ID, OwnerRoleEntity.ID, CommandID.EOnMoveStateEnter, oneObject);
		}
		AddDuringFireCameraEffectOnEnter();
		ResetHasRotationMoveDuringFireState();
		if (attachedWorld.IsRunningClient() && attachedEntity.IsAutonomousEntity(attachedWorld))
		{
			if (AbilityUtils.GetAbilitySlotAbility(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Fire) is VirtualAbilityBase virtualAbilityBase)
			{
				virtualAbilityBase.RegisterOnVirtualAbilityInterrupt(_OnVirtualAbilityInterruptAction);
			}
			AbilityUtils.TryTriggerAbilitySlot(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Fire);
		}
		SetRTPCLoopFire();
	}

	private void ResetReloadVar()
	{
		bAutoReloadTimerIsRunning = false;
		_autoReloadTimer = 0f;
	}

	protected bool CheckSpinUpCondition()
	{
		return (attachedCombatActorWeapon?.GetWeaponAdditionSpinUpComponent())?.IsFull() ?? true;
	}

	protected virtual void OnEnterAfterCheckEquip()
	{
		if (IsAutonomousEntity())
		{
			if (AmmoCanFire())
			{
				if (CheckSpinUpCondition())
				{
					WeaponFireUtil.SetFireCountValue(attachedEntity, 1);
					WeaponFireUtil.AddFireCountPersistValue(attachedEntity);
					WeaponFireUtil.AddFireCountNeverResetValue(attachedWorld, attachedEntity);
					WeaponStartFire_Autonomous(_isOwnerRoleEntityNotAI);
					PlayFireSingleSound();
				}
				CheckAutoReloadConditionAfterFire_NormalWeapon();
			}
			else
			{
				WeaponGotoStateType(EWeaponMainStateType.WS_Active);
			}
		}
		else if (CheckSpinUpCondition())
		{
			WeaponStartFire_Simulate();
			PlayFireSingleSound();
		}
	}

	public override void OnClear()
	{
		base.OnClear();
		IMessageSystem service = attachedWorld.GetService<IMessageSystem>("MessageService");
		if (RegisteredListener)
		{
			service?.RemoveListenerCB<uint, uint>(8100u, OnCameraFollowEntityChanged);
			RegisteredListener = false;
		}
	}

	public override void OnExit()
	{
		base.OnExit();
		IMessageSystem service = attachedWorld.GetService<IMessageSystem>("MessageService");
		if (RegisteredListener)
		{
			service.RemoveListenerCB<uint, uint>(8100u, OnCameraFollowEntityChanged);
			RegisteredListener = false;
		}
		if (IsAutonomousEntity())
		{
			WeaponEndFire_Autonomous();
		}
		attachedEntity.GetComponent<WeaponFireStateLocalComponent>().lastFireStateEndTime = attachedWorld.CommandFrameTime;
		WeaponParamLocalComponent component = attachedEntity.GetComponent<WeaponParamLocalComponent, Game>();
		if (component != null)
		{
			component.fireTraceCount = 0u;
		}
		WeaponParamLocalComponent component2 = attachedEntity.GetComponent<WeaponParamLocalComponent, Game>();
		if (component2 != null)
		{
			component2.simulateFireCount = 0u;
		}
		if (IsAutonomousEntity() && attachedWorld.IsRunningDedicatedServer())
		{
			MoveStateExitCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateExitCommandArgs>();
			oneObject.Init(1);
			PassiveSkillUtils.DoCommand(attachedWorld, OwnerRoleEntity.ID, OwnerRoleEntity.ID, CommandID.EOnMoveStateExit, oneObject);
		}
		if (IsAutonomousEntity())
		{
			attachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(4002u);
		}
		RemoveDuringFireCameraEffectOnExit();
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunNotRaise);
		StopFireLoopSound();
		PlayHotSmokeEffect();
		if (attachedWorld.IsRunningClient() && attachedEntity.IsAutonomousEntity(attachedWorld))
		{
			if (AbilityUtils.GetAbilitySlotAbility(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Fire) is VirtualAbilityBase virtualAbilityBase)
			{
				virtualAbilityBase.UnregisterOnVirtualAbilityInterrupt(_OnVirtualAbilityInterruptAction);
			}
			AbilityUtils.FinishVirtualAbilityBySlot_Client(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Fire);
		}
	}

	private void OnCameraFollowEntityChanged(uint oldEntityId, uint newEntityId)
	{
		if (OwnerRoleEntity != null && (oldEntityId == OwnerRoleEntity.ID || newEntityId == OwnerRoleEntity.ID))
		{
			StopFireLoopSound(playFireTail: false);
		}
	}

	protected void NoAmmoCantFireTryReload()
	{
		ClipDataComponent weaponClipComponent = WeaponFireUtil.GetWeaponClipComponent(attachedWorld, attachedEntity);
		FireMode fireMode = currentFireLogicComp.m_FireMode;
		if ((float)(int)weaponClipComponent.GetCurrentCarriedAmmoCount(fireMode) > 0f)
		{
			if (!WeaponFireUtil.CantReload(attachedWorld, attachedEntity))
			{
				WeaponGotoStateType(EWeaponMainStateType.WS_Reload);
			}
			else
			{
				Log.Error($"[Weapon] [Reload] 无法换弹的武器 却消耗完了子弹 导致触发自动换弹 WeaponId={WeaponId}");
			}
		}
		else
		{
			WeaponGotoStateType(EWeaponMainStateType.WS_Active);
		}
	}

	public override void OnUpdate(float dt)
	{
	}

	protected override bool CurrentStateCanFire()
	{
		if (GetStateElapseTime() >= GetFireInterval(attachedWorld) && AmmoCanFire())
		{
			return true;
		}
		return false;
	}

	public override bool CanFirePartOfWillStopFire(World world)
	{
		WeaponFireUtil.CheckPreFireFlagCondition(attachedEntity, world);
		return true;
	}

	protected float3 ClearOnShotProcess()
	{
		float3 zero = float3.zero;
		m_ImpactList.Clear();
		return zero;
	}

	protected virtual float3 GetAimAngle(WeaponFireLogicInstantComponent fireLogic, float3 initialAimAngle)
	{
		float3 result = initialAimAngle;
		if (!WeaponRecoilManager.GetOpenRecoilValue())
		{
			return result;
		}
		Entity ownerRoleEntity = OwnerRoleEntity;
		if (ownerRoleEntity == null)
		{
			return result;
		}
		WeaponShareFireLogicComponent component = ownerRoleEntity.GetComponent<WeaponShareFireLogicComponent, Game>();
		if (component != null)
		{
			BaseFireLogicConfigData weaponFireLogicValue = GetWeaponFireLogicValue();
			int num = 1;
			result.x += (float)num * math.min(component.m_PunchAngle.x, 0f);
			if (!weaponFireLogicValue.IsSingleShot)
			{
				result.y += (float)num * component.m_PunchAngle.y;
			}
			else
			{
				result.y += (float)num * ((math.abs(component.m_PunchAngle.y) > math.abs(component.m_PunchAngle.x)) ? (math.sign(component.m_PunchAngle.y) * math.abs(component.m_PunchAngle.x)) : component.m_PunchAngle.y);
			}
		}
		return result;
	}

	private void CalculateShotSpreadByTotalSpread(WeaponFireLogicInstantComponent fireLogic, float spread)
	{
		fireLogic.m_ShotSpreadX = RandomUtil.worldRandomFloat(-1f, 1f) * fireLogic.m_TotalSpread * spread;
		fireLogic.m_ShotSpreadY = RandomUtil.worldRandomFloat(-1f, 1f) * fireLogic.m_TotalSpread * spread;
	}

	protected float3 GetStartPositionForFiringTrace(bool isFromMuzzleSocket, bool isSimulate)
	{
		return CameraUtil.GetStartPositionForFiringTrace(attachedWorld, attachedCombatActorWeapon, isFromMuzzleSocket, isSimulate);
	}

	protected int GetOneShotBulletOrLaserCount(WeaponFireLogicInstantComponent fireLogic)
	{
		int result = 0;
		if (!(attachedCombatActorWeapon.GetWeaponFireLogicByMode() is WeaponFireLogicInstantComponent))
		{
			Log.Error("[Weapon state] fireLogicInstant == null");
			return result;
		}
		WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>();
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, WeaponId);
		if (WeaponTypeUtil.GetWeaponFireLogicType(WeaponId, weaponPersistenceConfigData) == EWeaponFireLogicType.Laser)
		{
			return 1;
		}
		return GetOneShotBulletCount(fireLogic, weaponFireLogicValue);
	}

	protected void GetFireImpactInfo_OneShot(WeaponFireLogicInstantComponent fireLogic, bool isLogicBulletFromMuzzleSocket, ref List<ImpactInfo> impactList, ref float3 aimEuler, bool isSimulate, out int oneShotBulletOrLaserCount, out float3 aimDirFinalFromCamera, ref List<float3> bulletDirList)
	{
		aimDirFinalFromCamera = default;
		aimEuler = GetAimAngle(fireLogic, CameraUtil.GetStartRotationAimingRayForFiringTrace(OwnerRoleEntity));
		WeaponFireLogicInstantComponent fireLogic2 = attachedCombatActorWeapon.GetWeaponFireLogicByMode() as WeaponFireLogicInstantComponent;
		oneShotBulletOrLaserCount = GetOneShotBulletOrLaserCount(fireLogic);
		int i = 0;
		List<float3> list = CollectionPool<List<float3>, float3>.Get();
		if (oneShotBulletOrLaserCount > 1)
		{
			AcInt fireCountPersist = attachedEntity.GetComponent<WeaponFireStateComponent, Game>().m_FireCountPersist;
			List<float2> points = CollectionPool<List<float2>, float2>.Get();
			WeaponConfigManager.Manager.GetWeaponShotGunOffsetAnglePoints(attachedWorld, WeaponId, fireLogic.m_FireMode, oneShotBulletOrLaserCount, ref points);
			float recoilZoomOut = WeaponShotFiredRecoilUtil.GetRecoilZoomOut(attachedWorld, attachedEntity);
			for (; i < oneShotBulletOrLaserCount; i++)
			{
				float weaponOffsetAngleRandomDelta = WeaponConfigManager.Manager.GetWeaponOffsetAngleRandomDelta(attachedWorld, WeaponId, fireLogic.m_FireMode, fireCountPersist);
				GetRandomFloat3OffsetAngle_V2(weaponOffsetAngleRandomDelta);
				float2 baseValue = points[i] * recoilZoomOut;
				baseValue = WeaponUtil.GetFinalOffsetAngle(attachedWorld, OwnerRoleEntity, baseValue);
				float3 offsetAngle = new float3(baseValue.x, baseValue.y, 0f);
				OnShotOneBulletOrLaser_BothFPTP(isLogicBulletFromMuzzleSocket, fireLogic2, i, offsetAngle, aimEuler, isSimulate, out aimDirFinalFromCamera, out var aimDirFinalAndOffsetAngleFromCamera, out var bulletDir, CaclSpread: true);
				list.Add(aimDirFinalAndOffsetAngleFromCamera);
				bulletDirList.Add(bulletDir);
				impactList.AddRange(m_ImpactList);
			}
			CollectionPool<List<float2>, float2>.Release(points);
		}
		else
		{
			OnShotOneBulletOrLaser_BothFPTP(isLogicBulletFromMuzzleSocket, fireLogic2, i, float3.zero, aimEuler, isSimulate, out aimDirFinalFromCamera, out var aimDirFinalAndOffsetAngleFromCamera2, out var bulletDir2, CaclSpread: true);
			list.Add(aimDirFinalAndOffsetAngleFromCamera2);
			bulletDirList.Add(bulletDir2);
			impactList.AddRange(m_ImpactList);
		}
		if (attachedWorld.IsRunningClient())
		{
			IMessageSystem service = attachedWorld.GetService<IMessageSystem>("MessageService");
			uint arg = ((OwnerRoleEntity != null) ? OwnerRoleEntity.ID : 0u);
			LRWeaponType isLeftWeaponFire = GetIsLeftWeaponFire();
			service.DoBroadCast(4003u, arg, list, (uint)isLeftWeaponFire);
		}
		CollectionPool<List<float3>, float3>.Release(list);
	}

	protected LRWeaponType GetIsLeftWeaponFire()
	{
		return WeaponUtil.GetIsLeftWeaponFire(attachedWorld, attachedEntity);
	}

	protected int GetOneShotBulletCount(WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData)
	{
		int num = attachedEntity.GetComponent<WeaponFireStateComponent>().m_FireCountPersist;
		int num2 = num - 1;
		if (fireLogicData.OneShotBulletCount.Count == 0)
		{
			Log.Error("[WeaponConfigManager] GetOneShotBulletCount | OneShotBulletCount length = 0");
			return 1;
		}
		if (num2 >= fireLogicData.OneShotBulletCount.Count)
		{
			num2 = WeaponShotFiredUtil.GetNextRealIndexByCurrentRealIndex(fireLogicData.OneShotBulletCount.Count, fireLogicData.RecycleOneShotBulletCountIndex, num2);
		}
		if (num2 > fireLogicData.OneShotBulletCount.Count - 1 || num2 < 0)
		{
			if (IsAutonomousEntity())
			{
				Log.Error($"[Weapon] [Offset Angle] weaponId={OwnerRoleEntity?.GetComponent<WeaponTagComponent, Game>()?.WeaponId} " + $"GetOneShotBulletCount | 请策划检测配置! realFireCount = {num} out of range");
			}
			return 1;
		}
		return fireLogicData.OneShotBulletCount[num2];
	}

	protected float3 GetRandomFloat3OffsetAngle_V2(float coneHalfAngleInDegrees)
	{
		coneHalfAngleInDegrees = Mathf.Abs(coneHalfAngleInDegrees);
		float3 result = math.degrees(quaternion.LookRotation(MathExtendUtils.RandomUnitVectorInConeInDegrees(float3.forward, coneHalfAngleInDegrees), float3.up).ToEular());
		result.z = 0f;
		return result;
	}

	protected void DealSpreadHistory(WeaponFireLogicInstantComponent fireLogic, float spread)
	{
		fireLogic.SpreadList.Enqueue(spread);
		if (fireLogic.SpreadList.Count > 20)
		{
			fireLogic.SpreadList.Dequeue();
		}
	}

	protected void DealDistanceHistory(WeaponFireLogicInstantComponent fireLogic, float distance)
	{
		fireLogic.DistanceList.Enqueue(distance);
		if (fireLogic.DistanceList.Count > 20)
		{
			fireLogic.DistanceList.Dequeue();
		}
	}

	protected void OnShotOneBulletOrLaser_BothFPTP(bool isLogicBulletFromMuzzleSocket, WeaponFireLogicInstantComponent fireLogic, int bulletIndexFrom0, float3 offsetAngle, float3 aimEulerOriginal, bool isSimulate, out float3 aimDirFinalFromCamera, out float3 aimDirFinalAndOffsetAngleFromCamera, out float3 bulletDir, bool CaclSpread)
	{
		bool flag = false;
		bool flag2 = false;
		AimHelperDataComponent singletonComponent = attachedWorld.GetSingletonComponent<AimHelperDataComponent>();
		if (singletonComponent != null)
		{
			flag = !isSimulate && singletonComponent.GetSmartAimActiveFinal() && singletonComponent.HasValidTarget();
			if (flag)
			{
				if ((uint)singletonComponent.CrosshairHitImpactInfo.HitEntityId != 0)
				{
					IPhysicsService service = attachedWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
					ImpactInfo impactInfo = new ImpactInfo();
					ImpactInfo crosshairHitImpactInfo = singletonComponent.CrosshairHitImpactInfo;
					if (service.SingleLineCheckNoPhysics(obstacleFlag: PhysicsLayerDefine.GetAttackCheckFlag(attachedWorld, OwnerRoleEntity), world: attachedWorld, pawnEntityID: crosshairHitImpactInfo.HitEntityId, startTrace: crosshairHitImpactInfo.StartPosition, direction: crosshairHitImpactInfo.RayDir, distance: crosshairHitImpactInfo.Distance * 2f, impactInfo: ref impactInfo))
					{
						flag2 = HitTypeMask.HitMaskHasEnum(impactInfo.HitTypeMask, EFireColliderHardness.Weak);
					}
				}
			}
			else if (singletonComponent.CrosshairHitImpactInfo.HitTypeMask > 0)
			{
				flag2 = HitTypeMask.HitMaskHasEnum(singletonComponent.CrosshairHitImpactInfo.HitTypeMask, EFireColliderHardness.Weak);
			}
		}
		if (flag && !flag2)
		{
			Entity entity = attachedWorld.GetEntity(singletonComponent.MostImportantTarget);
			if (entity != null)
			{
				float3 float5 = AimHelperSystemUtil.ClientGetAimHelperCenter(entity);
				float3 startPositionForFiringTrace = CameraUtil.GetStartPositionForFiringTrace(attachedWorld, attachedCombatActorWeapon, isFromMuzzleSocket: false, isSimulate: false);
				aimEulerOriginal = math.degrees(quaternion.LookRotation(math.normalize(float5 - startPositionForFiringTrace), float3.up).ToEular());
			}
			else
			{
				flag = false;
			}
		}
		if (CaclSpread)
		{
			float spreadMultiCoeff = WeaponFireUtil.GetSpreadMultiCoeff(attachedWorld, attachedEntity, OwnerRoleEntity, fireLogic);
			CalculateSpread(attachedEntity, ref aimEulerOriginal, fireLogic, spreadMultiCoeff);
			DealSpreadHistory(fireLogic, fireLogic.m_TotalSpread * spreadMultiCoeff);
		}
		aimDirFinalAndOffsetAngleFromCamera = math.mul(GetAdjustedAim(aimEulerOriginal, offsetAngle), float3.forward);
		bulletDir = aimDirFinalAndOffsetAngleFromCamera;
		aimDirFinalFromCamera = math.mul(GetAdjustedAim(aimEulerOriginal, float3.zero), float3.forward);
		int instantFireBulletID = GetInstantFireBulletID(WeaponId);
		LRWeaponType isLeftWeaponFire = GetIsLeftWeaponFire();
		float3 muzzleFlashSocketPosition = attachedCombatActorWeapon.WeaponActor.GetMuzzleFlashSocketPosition(isLeftWeaponFire);
		InstantHitEvent instantHitEvent = new InstantHitEvent
		{
			SourceEntityId = attachedEntity.ID,
			ShooterEntityId = OwnerRoleEntity.ID,
			ProjectileId = instantFireBulletID,
			WeaponAssetId = WeaponId,
			EmissionPoint = muzzleFlashSocketPosition,
			LrWeaponType = isLeftWeaponFire,
			AdditiveType = WeaponStateUtil.GetWeaponUpperAdditiveState(attachedEntity)
		};
		if (isSimulate)
		{
			m_ImpactList.Clear();
			if (CanCreateTrack())
			{
				float3 startPositionForFiringTrace2 = GetStartPositionForFiringTrace(isLogicBulletFromMuzzleSocket, isSimulate: true);
				instantHitEvent.TraceOrigin = startPositionForFiringTrace2;
				instantHitEvent.TraceDirection = aimDirFinalAndOffsetAngleFromCamera;
				instantHitEvent.TeamGroupId = (ETeam)TeamUtils.GetTeamGroupId(attachedWorld, OwnerRoleEntity);
				attachedWorld.GetSingletonComponent<InstantHitEffectComponent>().RequestFireEffects.Add(instantHitEvent);
			}
			return;
		}
		float3 startPositionForFiringTrace3 = GetStartPositionForFiringTrace(isFromMuzzleSocket: false, isSimulate: false);
		if (isLogicBulletFromMuzzleSocket)
		{
			m_ImpactList.Clear();
			if (StartCalcWeaponFire_LineTrace(attachedWorld, attachedEntity, OwnerRoleEntity, startPositionForFiringTrace3, aimDirFinalAndOffsetAngleFromCamera, ref m_ImpactList, withDamage: false, instantFireBulletID))
			{
				float3 x = m_ImpactList[0].HitLocation - muzzleFlashSocketPosition;
				bulletDir = math.normalizesafe(x);
				DealDistanceHistory(fireLogic, math.length(x));
			}
			else
			{
				bulletDir = math.normalizesafe(startPositionForFiringTrace3 + aimDirFinalAndOffsetAngleFromCamera * 10000f - muzzleFlashSocketPosition);
				DealDistanceHistory(fireLogic, math.length(10000f));
			}
			m_ImpactList.Clear();
			if (StartCalcWeaponFire_LineTrace(attachedWorld, attachedEntity, OwnerRoleEntity, muzzleFlashSocketPosition, bulletDir, ref m_ImpactList, withDamage: false, instantFireBulletID))
			{
				CrossHairUtil.SetCrossHairBulletHitLocation(fireLogic, m_ImpactList[0].HitLocation);
				if (CanCreateTrack())
				{
					attachedCombatActorWeapon.GetWeaponEffectCue().PlayOneBulletTrackEffectByImpactInfo(attachedWorld, instantHitEvent, m_ImpactList);
				}
			}
			else
			{
				instantHitEvent.TraceDirection = bulletDir;
				if (CanCreateTrack())
				{
					attachedCombatActorWeapon.GetWeaponEffectCue().PlayOneBulletTrackEffectByDir(attachedWorld, instantHitEvent);
				}
			}
			return;
		}
		m_ImpactList.Clear();
		if (StartCalcWeaponFire_LineTrace(attachedWorld, attachedEntity, OwnerRoleEntity, startPositionForFiringTrace3, aimDirFinalAndOffsetAngleFromCamera, ref m_ImpactList, withDamage: true, instantFireBulletID))
		{
			if (m_ImpactList.Count > 0)
			{
				float3 x2 = m_ImpactList[0].HitLocation - muzzleFlashSocketPosition;
				DealDistanceHistory(fireLogic, math.length(x2));
				CrossHairUtil.SetCrossHairBulletHitLocation(fireLogic, m_ImpactList[0].HitLocation);
			}
			else
			{
				Log.Warning($"[Weapon] m_ImpactList.Count={m_ImpactList.Count}");
			}
			if (CanCreateTrack())
			{
				attachedCombatActorWeapon.GetWeaponEffectCue().PlayOneBulletTrackEffectByImpactInfo(attachedWorld, instantHitEvent, m_ImpactList);
			}
		}
		else
		{
			DealDistanceHistory(fireLogic, 10000f);
			if (CanCreateTrack())
			{
				instantHitEvent.TraceDirection = bulletDir;
				attachedCombatActorWeapon.GetWeaponEffectCue().PlayOneBulletTrackEffectByDir(attachedWorld, instantHitEvent, dirIsFromCamera: true);
			}
		}
	}

	public static bool StartCalcWeaponFire_LineTrace(World world, Entity wpEntity, Entity ownerEntity, float3 startPos, float3 dir, ref List<ImpactInfo> impactList, bool withDamage, int instantFireBulletID)
	{
		if (wpEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorWeapon_Instant combatActor)
		{
			return WeaponFireUtil.StartCalcWeaponFire_LineTrace_V2(world, wpEntity, ownerEntity, startPos, dir, ref impactList, combatActor, instantFireBulletID);
		}
		WeaponFireUtil.CacheIgnoreEntityIds.Clear();
		WeaponFireUtil.CacheIgnoreEntityIds.Add(ownerEntity.ID);
		return WeaponFireUtil.StartCalcWeaponFire_LineTrace(world, wpEntity, ownerEntity, startPos, dir, ref impactList, withDetailPenetration: false, withDamage, WeaponFireUtil.CacheIgnoreEntityIds);
	}

	protected void CalculateSpread(Entity wpEntity, ref float3 euler, WeaponFireLogicInstantComponent fireLogic, float spreadMulti)
	{
		CalculateShotSpreadByTotalSpread(fireLogic, spreadMulti);
		euler.x += fireLogic.m_ShotSpreadX;
		euler.y += fireLogic.m_ShotSpreadY;
	}

	protected quaternion GetAdjustedAim(float3 euler, float3 offAngle)
	{
		quaternion a = quaternion.Euler(math.radians(euler));
		quaternion b = quaternion.Euler(math.radians(offAngle));
		return math.mul(a, b);
	}

	protected virtual void WeaponStartFire_Autonomous(bool isAutonomousEntityAndNotAI = false)
	{
		int fireTokenIndex = 0;
		WeaponStartFire_ClientCheatCheck(isAutonomousEntityAndNotAI, ref fireTokenIndex);
		WeaponBeginFire_Autonomous(fireTokenIndex);
	}

	private void WeaponStartFire_ClientCheatCheck(bool isAutonomousEntityAndNotAI, ref int fireTokenIndex)
	{
		attachedEntity.GetComponent<WeaponFireStateLocalComponent, Game>().m_BeginFireFrame = attachedWorld.CommandFrame;
		if (isAutonomousEntityAndNotAI && mAntiCheatSwitchSingletonComponent.CHEAT_CLIENTONLY(attachedWorld))
		{
			AntiCheatParamLocalComponent singletonComponent = attachedWorld.GetSingletonComponent<AntiCheatParamLocalComponent>(createNew: false);
			singletonComponent.FireIndicesThisFrame.Add(singletonComponent.GlobalfireTokenIndex);
			if (singletonComponent.ACKFGlobalFireTokenIndex != 0 && singletonComponent.GlobalfireTokenIndex < singletonComponent.ACKFGlobalFireTokenIndex)
			{
				singletonComponent.GlobalfireTokenIndex = singletonComponent.ACKFGlobalFireTokenIndex;
				singletonComponent.ACKFGlobalFireTokenIndex = 0;
			}
			fireTokenIndex = singletonComponent.GlobalfireTokenIndex++;
		}
	}

	protected virtual void WeaponStartFire_Simulate()
	{
		WeaponBeginFire_Simulate();
	}

	protected virtual void WeaponEndFire_Autonomous()
	{
		if (currentFireLogicComp is WeaponFireLogicInstantComponent fireLogic)
		{
			EndInstantOrBulletFire_Autonomous(fireLogic);
		}
		else
		{
			Log.Error("not implement yet");
		}
	}

	private void WeaponBeginFire_Autonomous(int fireTokenIndex = 0)
	{
		if (currentFireLogicComp is WeaponFireLogicInstantComponent fireLogic)
		{
			BeginInstantOrBulletOrLaserFire_Autonomous(fireLogic, fireTokenIndex);
		}
		else
		{
			Log.Error($"{currentFireLogicComp} not implement yet");
		}
	}

	protected virtual void BeginInstantOrBulletOrLaserFire_Autonomous(WeaponFireLogicInstantComponent fireLogic, int fireTokenIndex = 0)
	{
		WeaponFireUtil.FireConsumeAmmo_InstantAndBullet(attachedWorld, attachedEntity, OwnerRoleEntity, fireLogic);
		WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>();
		OnShotBegin_Autonomous(weaponFireLogicValue, fireLogic, fireTokenIndex);
		OnShotProcess_Autonomous(fireLogic, fireTokenIndex);
		OnShotEnd_Autonomous(weaponFireLogicValue, fireLogic, fireTokenIndex);
	}

	protected void EndInstantOrBulletFire_Autonomous(WeaponFireLogicInstantComponent fireLogic)
	{
		_ = attachedEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>();
		if (attachedWorld.IsRunningClient())
		{
			WeaponRecoilManager.InstantEndFire(attachedEntity, fireLogic, weaponFireLogicValue, attachedWorld);
		}
		WeaponFireUtil.ResetShotFireCount_Autonomous(attachedWorld, OwnerRoleEntity, attachedEntity, fireLogic);
	}

	protected virtual void OnShotBegin_Autonomous(WeaponFireLogicInstantConfigData fireLogicData, WeaponFireLogicInstantComponent fireLogic, int wpFireIndex = 0)
	{
		WeaponFireUtil.RefreshFireContinueTime(attachedWorld, attachedEntity, fireLogic);
		if (attachedWorld.IsRunningClient())
		{
			WeaponRecoilManager.ShotFiredBegin_Client(attachedWorld, attachedEntity, OwnerRoleEntity, fireLogic, fireLogicData);
		}
		AddOnShotBeginCameraEffect();
	}

	protected bool GetIsFromMuzzleSocket()
	{
		if (!attachedWorld.IsRunningClient())
		{
			return false;
		}
		return GetIsFromMuzzleSocket_Internal();
	}

	protected virtual bool GetIsFromMuzzleSocket_Internal()
	{
		return false;
	}

	protected void OnShotProcess_Autonomous(WeaponFireLogicInstantComponent fireLogic, int fireTokenIndex = 0)
	{
		if (attachedWorld.IsRunningClient() || OwnerRoleEntity.HasTag(35))
		{
			autonomousShotBulletList.Clear();
			float3 aimEuler = ClearOnShotProcess();
			bool isFromMuzzleSocket = GetIsFromMuzzleSocket();
			GetFireImpactInfo_OneShot(fireLogic, isFromMuzzleSocket, ref autonomousShotImpactInfos, ref aimEuler, isSimulate: false, out var oneShotBulletOrLaserCount, out var _, ref autonomousShotBulletList);
			float3 zero = float3.zero;
			float3 zero2 = float3.zero;
			zero2 = GetStartPositionForFiringTrace(isFromMuzzleSocket: true, isSimulate: false);
			zero = math.mul(GetAdjustedAim(aimEuler, float3.zero), float3.forward);
			UpdateBdBulletData(zero, autonomousShotImpactInfos);
			OnShotProcess_Autonomous_HitCommon_Internal(autonomousShotImpactInfos, attachedEntity.ID, fireTokenIndex);
			float3 float5 = zero2 + zero * 200f;
			if (autonomousShotImpactInfos.Count == 0)
			{
				PlayMuzzleFlashEffect();
				OnShotProcess_Autonomous_HitNothing_Internal(oneShotBulletOrLaserCount, zero, autonomousShotBulletList, zero2);
			}
			else
			{
				LRWeaponType isLeftWeaponFire = GetIsLeftWeaponFire();
				float3 muzzleFlashSocketPosition = attachedCombatActorWeapon.WeaponActor.GetMuzzleFlashSocketPosition(isLeftWeaponFire);
				float5 = autonomousShotImpactInfos[0].HitLocation;
				zero = math.normalize(float5 - muzzleFlashSocketPosition);
				OnShotProcess_Autonomous_HitSomething_Internal(autonomousShotImpactInfos, zero2);
			}
			if (attachedWorld.IsRunningClient() && IsAutonomousEntity())
			{
				WeaponUtil.SetValidFireDirection(attachedWorld, attachedEntity, OwnerRoleEntity, zero, float5);
			}
			autonomousShotImpactInfos.Clear();
		}
		if (attachedWorld.IsRunningDedicatedServer())
		{
			int instantFireBulletID = GetInstantFireBulletID(WeaponId);
			int oneShotBulletOrLaserCount2 = GetOneShotBulletOrLaserCount(fireLogic);
			for (int i = 0; i < oneShotBulletOrLaserCount2; i++)
			{
				GameBulletEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameBulletEvent>();
				oneObject.Init(instantFireBulletID, OwnerRoleEntity.ID);
				GameStatisEventUtil.AddEvent(attachedWorld, oneObject);
			}
		}
		PostOnOneShot_Autonomous();
	}

	protected void UpdateBdBulletData(float3 aimDirOriginal, List<ImpactInfo> impactList)
	{
		if (impactList.Count == 0)
		{
			float weaponRange = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, WeaponId).WeaponRange;
			float3 startPositionForFiringTrace = CameraUtil.GetStartPositionForFiringTrace(attachedWorld, attachedCombatActorWeapon, isFromMuzzleSocket: false, isSimulate: false);
			attachedEntity.GetComponent<WeaponFireStateLocalComponent, Game>().bulletMoveEndPoint = startPositionForFiringTrace + aimDirOriginal * weaponRange;
		}
		else
		{
			attachedEntity.GetComponent<WeaponFireStateLocalComponent, Game>().bulletMoveEndPoint = impactList[0].HitLocation;
		}
	}

	protected virtual void OnShotProcess_Autonomous_HitCommon_Internal(List<ImpactInfo> impactList, uint weaponEntityID = 0u, int fireTokenIndex = 0)
	{
		WeaponFireBeforeCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<WeaponFireBeforeCommandArgs>();
		oneObject.IsHitTarget = impactList != null && impactList.Count > 0 && (uint)impactList[0].HitEntityId != 0;
		oneObject.fireTokenIndex = fireTokenIndex;
		oneObject.WeaponEntityID = weaponEntityID;
		PassiveSkillUtils.DoCommand<PassiveSkillRPCReliable_WeaponFireBefore>(attachedWorld, OwnerRoleEntity.ID, OwnerRoleEntity.ID, CommandID.EWeaponFireBefore, oneObject);
	}

	protected virtual void OnShotProcess_Autonomous_HitNothing_Internal(int oneShotBulletCount, float3 aimDirOriginal, List<float3> bulletDirList, float3 startPosSocket)
	{
	}

	protected virtual void OnShotProcess_Autonomous_HitSomething_Internal(List<ImpactInfo> impactList, float3 startPosSocket)
	{
	}

	protected virtual void OnShotEnd_Autonomous(WeaponFireLogicInstantConfigData fireLogicData, WeaponFireLogicInstantComponent fireLogic, int wpFireIndex = 0)
	{
		PostFireAmmunition(fireLogic);
		if (attachedWorld.IsRunningClient())
		{
			WeaponRecoilManager.ShotFiredEnd(attachedWorld, attachedEntity, OwnerRoleEntity, fireLogic, fireLogicData);
		}
	}

	private void PostFireAmmunition(WeaponFireLogicInstantComponent fireLogic)
	{
		if (fireLogic.m_CurrentCrosshairInaccuracy < 1f)
		{
			fireLogic.m_CurrentCrosshairInaccuracy = math.clamp(fireLogic.m_CurrentCrosshairInaccuracy, 0f, 1f);
		}
	}

	protected void WeaponBeginFire_Simulate()
	{
		if (currentFireLogicComp is WeaponFireLogicInstantComponent fireLogic)
		{
			WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>();
			if (CanGetRecoilAndSpread_Simulate(attachedWorld, OwnerRoleEntity, attachedEntity, fireLogic, weaponFireLogicValue))
			{
				WeaponRecoilManager.ShotFiredBegin_Client(attachedWorld, attachedEntity, OwnerRoleEntity, fireLogic, weaponFireLogicValue);
				InstantSimulateBeginFire(fireLogic);
				OnShotEnd_Autonomous(weaponFireLogicValue, fireLogic);
			}
			else
			{
				InstantSimulateBeginFire(fireLogic);
			}
		}
	}

	protected virtual void InstantSimulateBeginFire(WeaponFireLogicInstantComponent fireLogic)
	{
		float3 aimEuler = ClearOnShotProcess();
		List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		List<float3> bulletDirList = CollectionPool<List<float3>, float3>.Get();
		PlayMuzzleFlashEffect();
		GetFireImpactInfo_OneShot(fireLogic, isLogicBulletFromMuzzleSocket: false, ref impactList, ref aimEuler, isSimulate: true, out var _, out var aimDirFinalFromCamera, ref bulletDirList);
		attachedEntity.GetComponent<WeaponParamLocalComponent, Game>().fireTraceCount += (uint)impactList.Count;
		attachedCombatActorWeapon.GetWeaponEffectCue().ProcessImpactInfo_DecalAndHitEffect(attachedWorld, WeaponId, OwnerRoleEntity.ID, impactList, GetIsLeftWeaponFire());
		if (!IsAutonomousEntity())
		{
			float3 startPositionForFiringTrace = GetStartPositionForFiringTrace(isFromMuzzleSocket: true, isSimulate: true);
			PlaySimulateEnemyBulletSound(startPositionForFiringTrace, aimDirFinalFromCamera);
		}
		WeaponParamLocalComponent component = attachedEntity.GetComponent<WeaponParamLocalComponent, Game>();
		if (component != null)
		{
			component.simulateFireCount++;
		}
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
		CollectionPool<List<float3>, float3>.Release(bulletDirList);
	}

	public static bool CanGetRecoilAndSpread_Simulate(World world, Entity ownerEntity, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData)
	{
		if (GameExportDefine.CurrentQuality >= QualityForDevice.Middle)
		{
			return CameraUtil.GetCameraViewTargetEntityId(world) == ownerEntity.ID;
		}
		return false;
	}

	protected void PostOnOneShot_Autonomous()
	{
		attachedCombatActorWeapon?.GetWeaponAdditionOverheatComponent()?.OnOneShot_Autonomous(attachedWorld, OwnerRoleEntity, attachedEntity);
		if (attachedWorld.IsRunningClient())
		{
			attachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(4001u, OwnerRoleEntity.ID);
		}
	}

	private void OnVirtualAbilityInterrupt()
	{
		WeaponGotoStateType(EWeaponMainStateType.WS_Active);
	}

	protected virtual bool NeedDecalAndHitEffect()
	{
		return false;
	}

	protected virtual bool NeedBulletTrackEffect()
	{
		return true;
	}

	protected virtual int GetEntityBulletID(uint weaponId)
	{
		return 0;
	}

	protected virtual int GetInstantFireBulletID(uint weaponId)
	{
		WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>();
		if (weaponFireLogicValue.AdditionShootSpecialBulletConfigID == 0)
		{
			return 0;
		}
		WeaponAdditionShootSpecialBulletConfigData additionShootSpecialBulletConfigData = WeaponConfigManager.Manager.GetAdditionShootSpecialBulletConfigData(attachedWorld, weaponId, FireMode.First);
		if (additionShootSpecialBulletConfigData == null)
		{
			Log.Error($"shootSpecialBulletConfig is null ID={weaponFireLogicValue.AdditionShootSpecialBulletConfigID}");
			return 0;
		}
		if ((float)(int)attachedEntity.GetComponent<WeaponFireStateComponent, Game>().m_FireCountPersist % (additionShootSpecialBulletConfigData.SpecialShootInterval + 1f) == 0f)
		{
			return additionShootSpecialBulletConfigData.SpecialShootBulletId;
		}
		return 0;
	}

	private bool CanCreateTrackByInterval()
	{
		bool flag = GetIsLeftWeaponFire() == LRWeaponType.LeftWeapon;
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, WeaponId);
		int num = weaponPersistenceConfigData.IntervalNumTrack;
		uint fireTraceCount = attachedEntity.GetComponent<WeaponParamLocalComponent, Game>().fireTraceCount;
		if (flag)
		{
			num = weaponPersistenceConfigData.IntervalNumTrackL;
		}
		if (num <= 1)
		{
			return true;
		}
		uint num2 = fireTraceCount / 2;
		if (fireTraceCount % 2 != 0 && flag == (weaponPersistenceConfigData.DualWeaponAlternatingFirePriority == 1))
		{
			num2++;
		}
		if (num2 >= 1)
		{
			return num2 % num == 0;
		}
		return true;
	}

	public bool CanCreateTrack()
	{
		if (CanCreateTrackByInterval())
		{
			return NeedBulletTrackEffect();
		}
		return false;
	}

	public void PlayMuzzleFlashEffect()
	{
		if (attachedWorld.IsRunningDedicatedServer())
		{
			return;
		}
		uint weaponId = attachedEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		IWeaponActor weaponActor = attachedCombatActorWeapon.WeaponActor;
		if (PawnUtil.ShouldPlayEffect(attachedWorld, OwnerRoleEntity))
		{
			weaponActor.PlayMuzzleFlashEffect(GetEntityBulletID(weaponId), GetIsLeftWeaponFire());
			WeaponParamLocalComponent component = attachedEntity.GetComponent<WeaponParamLocalComponent, Game>();
			if (component != null && component.EnergyBuffShot)
			{
				weaponActor.PlayAddtionMuzzleFlashEffect(GetEntityBulletID(weaponId), GetIsLeftWeaponFire());
			}
		}
	}

	protected void PlayHotSmokeEffect()
	{
		if (attachedWorld.IsRunningClient() && IsCameraOwnerEntity() && PawnUtil.ShouldPlayEffect(attachedWorld, OwnerRoleEntity))
		{
			attachedCombatActorWeapon.WeaponActor.PlayMuzzleHotSmokeEffect(GetIsLeftWeaponFire());
		}
	}

	private void ResetHasRotationMoveDuringFireState()
	{
		if (IsAutonomousEntity() && attachedWorld.IsRunningClient())
		{
			attachedEntity.GetComponent<WeaponFireStateLocalComponent, Game>().bHasRotationMoveDuringFireState = false;
			attachedEntity.GetComponent<WeaponFireStateLocalComponent, Game>().bAutoAimEtcHappenedDuringFireState = false;
		}
	}

	protected void UpdateHasRotationMoveDuringFireState()
	{
		if (!IsAutonomousEntity() || !attachedWorld.IsRunningClient())
		{
			return;
		}
		PlayerInputComponent playerInputComponent = PawnUtil.GetPlayerEntityByRoleEntity(attachedWorld, OwnerRoleEntity)?.GetComponent<PlayerInputComponent, Game>();
		WeaponFireStateLocalComponent component = attachedEntity.GetComponent<WeaponFireStateLocalComponent, Game>();
		Entity entity = PawnUtil.LocalRoleEntity(attachedWorld);
		if (entity != null)
		{
			PlayerAutoAimDataComponent component2 = entity.GetComponent<PlayerAutoAimDataComponent, Game>();
			if (component2 != null && component2.bIsActive)
			{
				component.bAutoAimEtcHappenedDuringFireState = true;
			}
			else
			{
				component.bAutoAimEtcHappenedDuringFireState = false;
			}
		}
		else
		{
			component.bAutoAimEtcHappenedDuringFireState = false;
		}
		if (playerInputComponent != null && (playerInputComponent.InputAxisRotate.x != 0f || playerInputComponent.InputAxisRotate.y != 0f) && component.bAutoAimEtcHappenedDuringFireState)
		{
			component.bHasRotationMoveDuringFireState = true;
			component.LastMove_CamRot = OwnerRoleEntity.GetComponent<PlayerAimViewComponent, Game>().CameraAimRotation;
		}
	}

	private void PreDecayRecoil(World world, Entity wpEntity, Entity roleEntity)
	{
		if (wpEntity != null && roleEntity != null)
		{
			bool bHasRotationMoveDuringFireState = wpEntity.GetComponent<WeaponFireStateLocalComponent, Game>().bHasRotationMoveDuringFireState;
			bool bAutoAimEtcHappenedDuringFireState = wpEntity.GetComponent<WeaponFireStateLocalComponent, Game>().bAutoAimEtcHappenedDuringFireState;
			PlayerAimViewComponent component = WeaponFireUtil.GetOwnerEntity(world, wpEntity).GetComponent<PlayerAimViewComponent, Game>();
			WeaponShareFireLogicLerpComponent component2 = roleEntity.GetComponent<WeaponShareFireLogicLerpComponent, Game>();
			WeaponShareFireLogicComponent component3 = roleEntity.GetComponent<WeaponShareFireLogicComponent, Game>();
			if (bHasRotationMoveDuringFireState && !bAutoAimEtcHappenedDuringFireState)
			{
				WeaponFireStateLocalComponent component4 = wpEntity.GetComponent<WeaponFireStateLocalComponent, Game>();
				float3 float5 = component4.LastMove_CamRot - component.LogicAimRotation;
				component.LogicAimRotation = component4.LastMove_CamRot;
				component3.m_PunchAngle -= float5;
				component3.m_punchAngleVel = 0f;
				component2.PunchAngle -= float5;
				component2.CurrentLerpAngle -= float5;
				component2.m_lastLerpAimAngle -= float5;
			}
		}
	}

	protected void PlayFireSingleSound()
	{
		if (attachedWorld.IsRunningClient())
		{
			AudioUtil.PostFireSingleEvent(attachedWorld, attachedEntity, OwnerRoleEntity, GetIsLeftWeaponFire());
		}
	}

	protected void PlayFireLoopSound()
	{
		if (!attachedWorld.IsRunningClient())
		{
			return;
		}
		if (_loopAudioInfo.Active)
		{
			if (_loopFireAudioEnable)
			{
				_loopFireAudioEnable = false;
			}
			AudioUtil.PostFireLoopStopEvent(attachedWorld, attachedEntity, OwnerRoleEntity, ref _loopAudioInfo);
		}
		if (_energyLoopAudioInfo.Active)
		{
			if (_energyloopFireAudioEnable)
			{
				_energyloopFireAudioEnable = false;
			}
			AudioUtil.PostEnergyFireLoopStopEvent(attachedWorld, attachedEntity, OwnerRoleEntity, ref _energyLoopAudioInfo);
		}
		if (IsSingleFireWeapon() || AudioRegardAsIsSingleFireWeapon())
		{
			AudioUtil.PostFireSingleEvent(attachedWorld, attachedEntity, OwnerRoleEntity, GetIsLeftWeaponFire());
			return;
		}
		if (IsAutonomousEntity())
		{
			AudioUtil.PlayFireAmmoExtraAudio(attachedWorld, OwnerRoleEntity, attachedEntity);
		}
		if (!_loopFireAudioEnable)
		{
			_loopFireAudioEnable = true;
			AudioUtil.PostFireLoopStartEvent(attachedWorld, attachedEntity, OwnerRoleEntity, ref _loopAudioInfo);
		}
		WeaponParamLocalComponent component = attachedEntity.GetComponent<WeaponParamLocalComponent, Game>();
		if (component != null && component.EnergyBuffShot)
		{
			if (!_energyloopFireAudioEnable)
			{
				AudioUtil.PostEnergyFireLoopStartEvent(attachedWorld, attachedEntity, OwnerRoleEntity, ref _energyLoopAudioInfo);
				_energyloopFireAudioEnable = true;
			}
		}
		else if (_energyloopFireAudioEnable)
		{
			AudioUtil.PostEnergyFireLoopStopEvent(attachedWorld, attachedEntity, OwnerRoleEntity, ref _energyLoopAudioInfo);
			_energyloopFireAudioEnable = false;
		}
		SetRTPCLoopFire();
	}

	protected void SetRTPCLoopFire()
	{
		float fireIntervalByConfig = GetFireIntervalByConfig();
		float fireInterval = GetFireInterval(attachedWorld);
		float num = (fireIntervalByConfig - fireInterval) / fireIntervalByConfig * 100f;
		if (num >= 0f)
		{
			AudioUtil.SetRTPCValue(attachedWorld, OwnerRoleEntity, attachedEntity, "Weapon_Delta_Fire_Interval", num);
		}
	}

	protected void StopFireLoopSound(bool playFireTail = true)
	{
		if (!attachedWorld.IsRunningClient())
		{
			return;
		}
		if (_loopFireAudioEnable)
		{
			AudioUtil.PostFireLoopStopEvent(attachedWorld, attachedEntity, OwnerRoleEntity, ref _loopAudioInfo);
			if (playFireTail)
			{
				AudioUtil.PostFireTailEvent(attachedWorld, attachedEntity, OwnerRoleEntity);
			}
		}
		_loopFireAudioEnable = false;
		if (_energyloopFireAudioEnable)
		{
			AudioUtil.PostEnergyFireLoopStopEvent(attachedWorld, attachedEntity, OwnerRoleEntity, ref _energyLoopAudioInfo);
		}
		_energyloopFireAudioEnable = false;
	}

	protected void PlaySimulateEnemyBulletSound(float3 bulletStartPosition, float3 bulletDirection)
	{
		if (!attachedWorld.IsRunningClient())
		{
			return;
		}
		Entity ownerRoleEntity = OwnerRoleEntity;
		Entity entity = PawnUtil.LocalRoleEntity(attachedWorld);
		if (ownerRoleEntity != null && entity != null && TeamUtils.IsHostile(attachedWorld, ownerRoleEntity, entity))
		{
			float floatData = attachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameConst.Get(70000).FloatData;
			float num = MathExtendUtils.DistanceFormPointToLine(CameraUtil.GetWorldCameraPosition(attachedWorld), bulletStartPosition, bulletDirection);
			string enemyBallisticSound = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, WeaponId).EnemyBallisticSound;
			if (num <= floatData)
			{
				AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, enemyBallisticSound);
			}
		}
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
		_isAutonomousEntity = IsAutonomousEntity();
		_isOwnerRoleEntityNotAI = !OwnerRoleEntity.HasTag(35);
		UpdateHasRotationMoveDuringFireState();
		float fireInterval = GetFireInterval(attachedWorld);
		bFiringRateIsZero = float.IsPositiveInfinity(fireInterval);
		WeaponFireStateComponent component = attachedEntity.GetComponent<WeaponFireStateComponent, Game>();
		if (IsSingleFireWeapon() && _isAutonomousEntity)
		{
			OnLogic_SingleFireWeapon_Autonomous(dt, fireInterval, component);
		}
		else if (_isAutonomousEntity)
		{
			OnLogic_NormalWeapon_Autonomous(dt, fireInterval, component);
		}
		else if (fireInterval > 0f && GetStateElapseTime() >= fireInterval)
		{
			WeaponFireStateComponent component2 = attachedEntity.GetComponent<WeaponFireStateComponent, Game>();
			WeaponParamLocalComponent component3 = attachedEntity.GetComponent<WeaponParamLocalComponent, Game>();
			if (component2 != null && component3 != null && component3.simulateFireCount < (int)component2.m_FireCounts)
			{
				WeaponStartFire_Simulate();
				PlayFireLoopSound();
			}
			ResetCurrentStateElapseTimeAndFrame();
		}
		else
		{
			ElapseMainState(dt);
		}
	}

	protected void OnLogic_SingleFireWeapon_Autonomous(float dt, float fireInterval, WeaponFireStateComponent weaponFireStateComp)
	{
		if (bFiringRateIsZero)
		{
			WeaponGotoStateType(EWeaponMainStateType.WS_Active);
			WeaponEndFire_Autonomous();
		}
		else if (GetStateElapseTime() >= fireInterval)
		{
			if (CheckSpinUpCondition())
			{
				if (weaponFireStateComp.m_PreFireFlag && !WeaponFireTypeUtil.IsChargingWeapon(attachedWorld, attachedEntity) && WeaponFireUtil.AmmoCanFire(OwnerRoleEntity, attachedEntity, currentFireLogicComp, attachedWorld))
				{
					WeaponFireUtil.AddFireCountValue(attachedEntity);
					WeaponFireUtil.AddFireCountPersistValue(attachedEntity);
					WeaponFireUtil.AddFireCountNeverResetValue(attachedWorld, attachedEntity);
					WeaponStartFire_Autonomous(_isOwnerRoleEntityNotAI);
					ElapseMainState(0f - fireInterval);
					weaponFireStateComp.m_PreFireFlag = false;
					attachedEntity.ModifyComponent<WeaponFireStateComponent, Game>(1);
					PlayFireLoopSound();
				}
				else
				{
					attachedEntity.GetComponent<WeaponFireStateComponent, Game>().m_WillStopFire = true;
					attachedEntity.ModifyComponent<WeaponFireStateComponent, Game>(1);
					WeaponGotoStateType(EWeaponMainStateType.WS_Active);
					WeaponEndFire_Autonomous();
				}
			}
			else
			{
				ElapseMainState(0f - GetStateElapseTime());
			}
		}
		else
		{
			ElapseMainState(dt);
		}
	}

	protected void OnLogic_NormalWeapon_Autonomous(float dt, float fireInterval, WeaponFireStateComponent weaponFireStateComp)
	{
		uint num = 0u;
		bool flag = mAntiCheatSwitchSingletonComponent != null && mAntiCheatSwitchSingletonComponent.CHEAT_CLIENTONLY(attachedWorld);
		bool willStopFire = weaponFireStateComp.m_WillStopFire;
		if (bAutoReloadTimerIsRunning)
		{
			float lastShootToAutoReloadTime = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>().LastShootToAutoReloadTime;
			_autoReloadTimer += dt;
			if (_autoReloadTimer >= lastShootToAutoReloadTime)
			{
				WeaponEndFire_Autonomous();
				NoAmmoCantFireTryReload();
			}
		}
		else if (bFiringRateIsZero)
		{
			WeaponGotoStateType(EWeaponMainStateType.WS_Active);
			WeaponEndFire_Autonomous();
		}
		else if (fireInterval > 0f && GetStateElapseTime() >= fireInterval)
		{
			bool flag2 = AmmoCanFire();
			if (!willStopFire & flag2)
			{
				if (CheckSpinUpCondition())
				{
					float num2 = dt;
					do
					{
						if (flag)
						{
							num++;
						}
						WeaponFireUtil.AddFireCountValue(attachedEntity);
						WeaponFireUtil.AddFireCountPersistValue(attachedEntity);
						WeaponFireUtil.AddFireCountNeverResetValue(attachedWorld, attachedEntity);
						WeaponStartFire_Autonomous(_isOwnerRoleEntityNotAI);
						ElapseMainState(0f - fireInterval);
						num2 -= fireInterval;
						PlayFireLoopSound();
					}
					while (num2 >= fireInterval && (flag2 = AmmoCanFire()));
				}
				else
				{
					ElapseMainState(0f - GetStateElapseTime());
				}
				CheckAutoReloadConditionAfterFire_NormalWeapon();
			}
			else if (!bAutoReloadTimerIsRunning)
			{
				if (!flag2)
				{
					WeaponEndFire_Autonomous();
					NoAmmoCantFireTryReload();
				}
				else
				{
					WeaponEndFire_Autonomous();
					WeaponGotoStateType(EWeaponMainStateType.WS_Active);
				}
			}
			weaponFireStateComp.m_PreFireFlag = false;
			attachedEntity.ModifyComponent<WeaponFireStateComponent, Game>(1);
		}
		if (flag)
		{
			AntiCheatParamLocalComponent antiCheatParamLocalComponent = null;
			antiCheatParamLocalComponent = attachedWorld.GetSingletonComponent<AntiCheatParamLocalComponent>(createNew: false);
			if (antiCheatParamLocalComponent != null)
			{
				antiCheatParamLocalComponent.shotsThisFrame = num;
			}
		}
		ElapseMainState(dt);
	}

	protected void CheckAutoReloadConditionAfterFire_NormalWeapon()
	{
		if (!AmmoCanFire() && GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>().LastShootToAutoReloadTime > 0f)
		{
			bAutoReloadTimerIsRunning = true;
		}
	}
}
