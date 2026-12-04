#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using Animancer;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class AnimationDataSocket : EntityActorLogicSocket, IHumanoidAnimData
{
	public Transform entityRoot;

	public PlayerAnimationController playerAnimationController;

	public BoneLeanController boneLeanController;

	public PbConfigService PBService;

	private HitAnimConfig hitAnimConfig;

	public bool puppetMasterInit;

	private MontageInfo cachedMontageInfo;

	private RolePawnAvatarLoaderLogicSocket meshLoaderLogicSocket;

	public bool inited;

	[SerializeField]
	public bool isLocalPlayer => GetIsLocalPlayer();

	protected override void OnInit()
	{
		inited = false;
		if (entityRoot == null)
		{
			entityRoot = CachedTransform;
		}
		playerAnimationController = null;
		meshLoaderLogicSocket = EntityActor.FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
		PuppetMasterDataSocket puppetMasterDataSocket = EntityActor.FindLogicSocket<PuppetMasterDataSocket>();
		if (puppetMasterDataSocket != null)
		{
			puppetMasterDataSocket.OnPuppetMasterStateChanged = (Action<bool>)Delegate.Combine(puppetMasterDataSocket.OnPuppetMasterStateChanged, new Action<bool>(OnPuppetMasterStateChanged));
		}
	}

	public override void AfterEntityActorInit()
	{
		if (meshLoaderLogicSocket != null)
		{
			if (meshLoaderLogicSocket.LoadComplete)
			{
				TryInit();
				return;
			}
			RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = meshLoaderLogicSocket;
			rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(OnLoadComplete));
		}
	}

	private void OnLoadComplete(AssetLogicLoader meshLoader)
	{
		if (EntityActor == null)
		{
			return;
		}
		RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = EntityActor.FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
		if (rolePawnAvatarLoaderLogicSocket != null)
		{
			rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Remove(rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(OnLoadComplete));
			TryInit();
			if (cachedMontageInfo != null && playerAnimationController != null)
			{
				playerAnimationController.PlayMontage(cachedMontageInfo);
				cachedMontageInfo = null;
			}
		}
	}

	public void OnWeaponLoadComplete()
	{
		RebindAnimator();
	}

	public void RebindAnimator()
	{
		if (inited && playerAnimationController != null)
		{
			AnimancerComponent animancerComponent = playerAnimationController.humanoidAnimationFsm.Parameter.AnimancerComponent;
			if (animancerComponent != null && animancerComponent.Animator != null)
			{
				animancerComponent.Animator.Rebind();
			}
		}
	}

	protected override void OnShutDown()
	{
		inited = false;
		meshLoaderLogicSocket = null;
		cachedMontageInfo = null;
		playerAnimationController?.OnStop();
		playerAnimationController = null;
		IMessageSystem messageSystem = World?.GetService<IMessageSystem>("MessageService");
		messageSystem?.RemoveListenerCB<uint, List<float3>, uint>(4003u, OnWeaponFire);
		messageSystem?.RemoveListenerCB<uint>(8006u, OnEnterJump);
		boneLeanController?.Reset();
	}

	public void OnAnimationExecute(float deltaTime, bool isOpenRagDoll, bool lowUpdateRateEnabled = false)
	{
		if (inited)
		{
			if (meshLoaderLogicSocket == null || !meshLoaderLogicSocket.LoadComplete)
			{
				inited = false;
			}
			else if (!isOpenRagDoll)
			{
				playerAnimationController?.OnMonoUpdate(deltaTime, lowUpdateRateEnabled);
			}
		}
	}

	public void OnAnimationDataExecute(float deltaTime, EAnimDataUpdateType animDataUpdateType, EAnimURO eAnimURO = EAnimURO.LOD0_AlwaysUpdate)
	{
		if (inited)
		{
			if (meshLoaderLogicSocket == null || !meshLoaderLogicSocket.LoadComplete)
			{
				inited = false;
			}
			else
			{
				playerAnimationController?.MonoUpdateAnimationJob(deltaTime, animDataUpdateType, eAnimURO);
			}
		}
	}

	public void ClearAnimation()
	{
		if (inited)
		{
			playerAnimationController?.ClearLayerState();
		}
	}

	public void PauseAnimation()
	{
		if (inited)
		{
			playerAnimationController?.PauseAnimation();
		}
	}

	public void ResumeAnimation()
	{
		if (inited)
		{
			playerAnimationController?.ResumeAnimation();
		}
	}

	private void TryInit()
	{
		if (!(entityRoot != null) || inited)
		{
			return;
		}
		if (World != null)
		{
			PBService = World.GetService<PbConfigService>(EServiceType.PbConfig);
			IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
			service?.AddListenerCB<uint, List<float3>, uint>(4003u, OnWeaponFire);
			service?.AddListenerCB<uint>(8006u, OnEnterJump);
		}
		if (entityRoot.childCount <= 0 || !(playerAnimationController == null))
		{
			return;
		}
		PlayerAnimationController[] componentsInChildren = entityRoot.transform.GetComponentsInChildren<PlayerAnimationController>();
		if (componentsInChildren == null || componentsInChildren.Length == 0 || componentsInChildren[0] == null)
		{
			Log.Error("[PlayerAnimationController]没找到角色预制体上的PlayerAnimationController组件，不能播放动画了");
			return;
		}
		playerAnimationController = componentsInChildren[componentsInChildren.Length - 1];
		playerAnimationController.InitBySocket(World, Entity, this, isLocalPlayer);
		string overrideWeaponAnimName = "";
		string overrideWeaponAndChaAnimName = "";
		int num = 0;
		RoleAndWeaponSkinComponent component = Entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component != null && component.RoleSkin != null && component.WeaponSkin != null)
		{
			num = component.RoleSkin.AvatarId;
			int id = component.WeaponSkin.Id;
			WeaponSkin weaponSkin = PBService.GetTables().TbWeaponSkin.Get(id);
			if (weaponSkin != null)
			{
				overrideWeaponAnimName = weaponSkin.OverrideWeaponAnim;
				overrideWeaponAndChaAnimName = weaponSkin.OverrideWeaponAndChaAnim;
			}
		}
		else
		{
			RoleAvatarInfoComponent component2 = Entity.GetComponent<RoleAvatarInfoComponent>();
			num = PBService.GetTables().TbRoleBase.Get((int)component2.m_PlayerRoleId).AvatarId;
		}
		RoleAvatarConfig roleAvatarConfig = PBService.GetTables().TbRoleAvatar.Get(num);
		string overrideChaAnim = roleAvatarConfig.OverrideChaAnim;
		bool isLocalTeam = World.IsStandalone || TeamUtils.IsLocalTeamMate(World, Entity);
		playerAnimationController.InitHumanAnimConfig(roleAvatarConfig.HumanAnim, roleAvatarConfig.HumanAnim3P, roleAvatarConfig.SkillAnim, isLocalTeam);
		playerAnimationController.InitOverrideAnimConfig(overrideChaAnim, overrideWeaponAnimName, overrideWeaponAndChaAnimName);
		boneLeanController = entityRoot.transform.GetComponentInChildren<BoneLeanController>();
		if (boneLeanController != null)
		{
			AnimancerComponent componentInChildren = entityRoot.transform.GetComponentInChildren<AnimancerComponent>();
			boneLeanController.Init(componentInChildren, playerAnimationController.humanoidAnimationFsm.Parameter);
			hitAnimConfig = boneLeanController.hitAnimConfig;
		}
		playerAnimationController.OnStart();
		FWeaponAnim weaponAnim = playerAnimationController.HumanAnimData.GetWeaponAnim();
		AddShellDropCallBack(weaponAnim.Fire, isLeftWeaponFire: false);
		AddShellDropCallBack(weaponAnim.Fire_L, isLeftWeaponFire: true);
		AddLoopShellDropCallBack(weaponAnim.Fire_Loop, weaponAnim.Fire_Loop_Interval);
		AddShellDropCallBack(weaponAnim.Walk_Fire, isLeftWeaponFire: false);
		AddShellDropCallBack(weaponAnim.Walk_Fire_L, isLeftWeaponFire: true);
		AddLoopShellDropCallBack(weaponAnim.Walk_Fire_Loop, weaponAnim.Fire_Loop_Interval);
		inited = true;
		playerAnimationController.humanoidAnimationFsm.Parameter.AnimancerComponent?.Evaluate(0f);
	}

	private void AddLoopShellDropCallBack(MotionTransition targetMotionTransition, float fireInterval)
	{
		if (targetMotionTransition == null || !AnimancerUtilities.IsValid(targetMotionTransition) || fireInterval <= 0f)
		{
			return;
		}
		targetMotionTransition.Events.Clear();
		float num = targetMotionTransition.Length / fireInterval;
		for (int i = 0; (float)i < num; i++)
		{
			LRWeaponType lrWeaponType = ((i % 2 != 0) ? LRWeaponType.LeftWeapon : LRWeaponType.RightWeapon);
			float normalizedTime = (float)i / num;
			targetMotionTransition.Events.Add(normalizedTime, () =>
			{
				PostShellDroppedEvent(lrWeaponType);
			});
		}
	}

	private void PostShellDroppedEvent(LRWeaponType lrWeaponType)
	{
		uint iD = Entity.ID;
		World.GetService<IMessageSystem>("MessageService").DoBroadCast(8050u, iD, lrWeaponType, false);
	}

	private void AddShellDropCallBack(MotionTransition targetMotionTransition, bool isLeftWeaponFire)
	{
		if (targetMotionTransition == null || !AnimancerUtilities.IsValid(targetMotionTransition))
		{
			return;
		}
		LRWeaponType lrWeaponType = (isLeftWeaponFire ? LRWeaponType.LeftWeapon : LRWeaponType.RightWeapon);
		if (targetMotionTransition.Events.Count > 0)
		{
			for (int i = 0; i < targetMotionTransition.Events.Count; i++)
			{
				targetMotionTransition.Events.RemoveCallback(i, targetMotionTransition.Events.get_Item(i).callback);
				targetMotionTransition.Events.AddCallback(i, () =>
				{
					PostShellDroppedEvent(lrWeaponType);
				});
			}
		}
		else
		{
			targetMotionTransition.Events.Add(0f, () =>
			{
				PostShellDroppedEvent(lrWeaponType);
			});
		}
	}

	private void OnPuppetMasterStateChanged(bool puppetMasterEnabled)
	{
		puppetMasterInit = puppetMasterEnabled;
	}

	public Vector3 GetDesiredVelocity()
	{
		return (Entity?.GetComponent<VelocityComponent, Game>())?.DesiredVelocity.ToVector3() ?? Vector3.zero;
	}

	public float GetDesiredMaxSpeed()
	{
		return (Entity?.GetComponent<VelocityComponent, Game>())?.DesiredMaxSpeed ?? 0f;
	}

	public Vector3 GetVelocity()
	{
		return (Entity?.GetComponent<VelocityComponent, Game>())?.ActualVelocity.ToVector3() ?? Vector3.zero;
	}

	public float GetGameTime()
	{
		return World.GetSingletonComponent<TimeScaleComponent>().GameTime;
	}

	public Vector2 GetInput()
	{
		return MovementUtils.PlayerGetInputAxis(World, Entity).ToVector2();
	}

	public float GetAnimTimeScale()
	{
		return World.GetSingletonComponent<TimeScaleComponent>().TimeScale;
	}

	public float GetMoveSpeedRate()
	{
		return MoveUtil.GetPawnSpeedRate(World, Entity);
	}

	public EAnimURO GetCurAnimURO()
	{
		if (Entity == null)
		{
			return EAnimURO.LOD6_UNKNOWN;
		}
		return Entity.GetComponent<AnimationDataComponent, Game>().mEAnimURO;
	}

	public Vector3 GetPawnScale()
	{
		return Vector3.one;
	}

	public Vector3 GetLastFrameVelocity()
	{
		return (Entity?.GetComponent<VelocityComponent, Game>())?.LastFrameVelocity.ToVector3() ?? Vector3.zero;
	}

	public bool IsOpenRagDoll()
	{
		if (!puppetMasterInit)
		{
			return false;
		}
		return (Entity?.GetComponent<AnimationDataComponent, Game>())?.openRagDoll ?? false;
	}

	public Vector3 GetTheoryAcceleration()
	{
		return (Entity?.GetComponent<AccelerationComponent, Game>())?.DesiredAcceleration.ToVector3() ?? Vector3.zero;
	}

	public Vector3 GetActualAcceleration()
	{
		return (Entity?.GetComponent<AccelerationComponent, Game>())?.ActualAcceleration.ToVector3() ?? Vector3.zero;
	}

	public bool GetShouldMove()
	{
		MovementFSMComponent component = Entity.GetComponent<MovementFSMComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (component.MoveState == EMoveState.CommonProceduralMove || component.AirState == EAirState.Suspend)
		{
			return false;
		}
		if (isLocalPlayer)
		{
			return math.length(MovementUtils.PlayerGetInputAxis(World, Entity)) >= 0.01f;
		}
		VelocityComponent velocityComponent = Entity?.GetComponent<VelocityComponent, Game>();
		if (velocityComponent != null)
		{
			float magnitude = new Vector3(velocityComponent.DesiredVelocity.x, 0f, velocityComponent.DesiredVelocity.z).magnitude;
			if (magnitude > 0.5f)
			{
				return true;
			}
			AccelerationComponent accelerationComponent = Entity?.GetComponent<AccelerationComponent, Game>();
			if (accelerationComponent != null)
			{
				if (accelerationComponent.ActualAcceleration.ToVector3() != Vector3.zero)
				{
					return magnitude > 0.01f;
				}
				return false;
			}
			return magnitude > 0.01f;
		}
		return false;
	}

	public bool GetIsStunState()
	{
		return GamePlayStaticUtils.IsInStatusEffect(World, Entity.ID, EStatusEffectType.Stun);
	}

	public bool GetIsImprisonState()
	{
		return false;
	}

	public float GetStunDuration()
	{
		return 0f;
	}

	public bool GetIsFrozenState()
	{
		return GamePlayStaticUtils.IsInStatusEffect(World, Entity.ID, EStatusEffectType.Freeze);
	}

	public VectorStruct GetVectorStruct()
	{
		quaternion q = quaternion.Euler(math.radians(Entity.GetComponent<TransformRotationComponent, Game>().LogicRotation));
		return new VectorStruct
		{
			ForwardVector = math.mul(q, float3.forward).ToVector3(),
			RightVector = math.mul(q, float3.right).ToVector3()
		};
	}

	public bool GetIsFireState()
	{
		Entity entity = Entity;
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = ((entity != null) ? entity.GetComponent<PlayerCurrentWeaponComponent>() : null);
		if (playerCurrentWeaponComponent != null)
		{
			Entity entity2 = World.GetEntity(playerCurrentWeaponComponent.CurrentWeaponEntityId);
			if (entity2 != null)
			{
				return WeaponStateUtil.GetWeaponIsFireState(entity2);
			}
		}
		return false;
	}

	public bool GetIsEnterAdsState()
	{
		return GetWeaponState() == EWeaponMainStateType.WS_EnterHipFire;
	}

	public float GetReloadSpeed()
	{
		return WeaponUtil.GetFinalReloadSpeed(World, Entity);
	}

	private void OnWeaponFire(uint ownerEntityId, List<float3> bulletDirList, uint leftWeaponFire)
	{
		bool flag = leftWeaponFire == 1;
		if (inited && Entity != null && ownerEntityId == Entity.ID)
		{
			playerAnimationController.OnWeaponFire((!flag) ? ECurrentFrameShotType.MainWeaponFired : ECurrentFrameShotType.SecondaryWeaponFired);
			boneLeanController?.OnWeaponFire(bulletDirList);
		}
	}

	public void OnRespawn()
	{
		if (inited && Entity != null && playerAnimationController != null)
		{
			playerAnimationController.OnRespawn();
		}
	}

	private void OnEnterJump(uint ownerEntityId)
	{
		if (inited && Entity != null && ownerEntityId == Entity.ID)
		{
			playerAnimationController.OnEnterJump();
		}
	}

	public byte PlayMontage(string abilityName, ERoleAnimLayer overrideAnimLayer, float speed, int abilityId)
	{
		MontageInfo montageInfo = new MontageInfo
		{
			AbilityName = abilityName,
			AbilityId = abilityId,
			OverrideAnimLayer = overrideAnimLayer,
			Speed = speed
		};
		if (playerAnimationController == null || !playerAnimationController.isTick)
		{
			cachedMontageInfo = montageInfo;
			return (byte)overrideAnimLayer;
		}
		return playerAnimationController.PlayMontage(montageInfo);
	}

	public string GetCurrentMontageNameByLayer(ERoleAnimLayer overrideAnimLayer)
	{
		if (playerAnimationController == null)
		{
			return string.Empty;
		}
		return playerAnimationController.GetCurrentMontageNameByLayer(overrideAnimLayer);
	}

	public bool GetIsReloadState(bool fromFsm = false)
	{
		Entity entity = Entity;
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = ((entity != null) ? entity.GetComponent<PlayerCurrentWeaponComponent>() : null);
		if (playerCurrentWeaponComponent != null)
		{
			Entity entity2 = World.GetEntity(playerCurrentWeaponComponent.CurrentWeaponEntityId);
			if (entity2 != null)
			{
				return WeaponStateUtil.GetWeaponIsReloadState(entity2, fromFsm);
			}
		}
		return false;
	}

	public bool GetIsEmptyReloadState()
	{
		Entity entity = Entity;
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = ((entity != null) ? entity.GetComponent<PlayerCurrentWeaponComponent>() : null);
		if (playerCurrentWeaponComponent != null)
		{
			Entity entity2 = World.GetEntity(playerCurrentWeaponComponent.CurrentWeaponEntityId);
			if (entity2 != null)
			{
				if (WeaponStateUtil.GetWeaponIsReloadState(entity2))
				{
					return WeaponStateUtil.GetThisReloadIsEmptyReload(entity2);
				}
				return false;
			}
		}
		return false;
	}

	public bool GetIsShotGunReload()
	{
		Entity entity = Entity;
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = ((entity != null) ? entity.GetComponent<PlayerCurrentWeaponComponent>() : null);
		if (playerCurrentWeaponComponent != null)
		{
			Entity entity2 = World.GetEntity(playerCurrentWeaponComponent.CurrentWeaponEntityId);
			if (entity2 != null)
			{
				return WeaponStateUtil.GetWeaponIsShotGunReloadState(entity2);
			}
		}
		return false;
	}

	public bool GetIsSniperGunReload()
	{
		Entity entity = Entity;
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = ((entity != null) ? entity.GetComponent<PlayerCurrentWeaponComponent>() : null);
		if (playerCurrentWeaponComponent != null)
		{
			Entity entity2 = World.GetEntity(playerCurrentWeaponComponent.CurrentWeaponEntityId);
			if (entity2 != null)
			{
				return WeaponStateUtil.GetWeaponIsSniperGunReloadState(entity2);
			}
		}
		return false;
	}

	public ESniperReloadState GetSniperReloadState()
	{
		Entity entity = Entity;
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = ((entity != null) ? entity.GetComponent<PlayerCurrentWeaponComponent>() : null);
		if (playerCurrentWeaponComponent != null)
		{
			Entity entity2 = World.GetEntity(playerCurrentWeaponComponent.CurrentWeaponEntityId);
			if (entity2 != null)
			{
				return WeaponStateUtil.GetWeaponSniperGunReloadState(entity2);
			}
		}
		return ESniperReloadState.None;
	}

	public EShotGunReloadState GetShotGunReloadState()
	{
		Entity entity = Entity;
		PlayerCurrentWeaponComponent playerCurrentWeaponComponent = ((entity != null) ? entity.GetComponent<PlayerCurrentWeaponComponent>() : null);
		if (playerCurrentWeaponComponent != null)
		{
			Entity entity2 = World.GetEntity(playerCurrentWeaponComponent.CurrentWeaponEntityId);
			if (entity2 != null)
			{
				return WeaponStateUtil.GetWeaponShotGunReloadState(entity2);
			}
		}
		return EShotGunReloadState.None;
	}

	public EWeaponBattleState GetBattleState()
	{
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(Entity, World);
		if (currentWeaponEntity == null)
		{
			return EWeaponBattleState.GunNotRaise;
		}
		if (!WeaponStateUtil.GetWeaponIsRaiseGun(currentWeaponEntity))
		{
			return EWeaponBattleState.GunNotRaise;
		}
		return EWeaponBattleState.GunRaise;
	}

	public bool GetIsRaisingGun()
	{
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(Entity, World);
		if (currentWeaponEntity == null)
		{
			return false;
		}
		return WeaponStateUtil.WeaponStateIsRaisingGun(currentWeaponEntity);
	}

	public EWeaponMainStateType GetWeaponState()
	{
		return PawnUtil.GetEntityWeaponState(Entity, World);
	}

	public bool GetIsGeneralAimOrAdsState()
	{
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(Entity, World);
		if (currentWeaponEntity == null)
		{
			return false;
		}
		return WeaponStateUtil.GetWeaponIsInGeneralAdsOrAimState(currentWeaponEntity);
	}

	public Vector3 GetPosition()
	{
		if (Entity == null)
		{
			return Vector3.zero;
		}
		return Entity.GetComponent<TransformPositionComponent, Game>().LogicPosition.ToVector3();
	}

	public ERotationMode GetRotationMode()
	{
		if (Entity == null)
		{
			return ERotationMode.SyncRotation;
		}
		return Entity.GetComponent<PlayerAimViewComponent, Game>()?.RotationMode ?? ERotationMode.SyncRotation;
	}

	public bool GetIsDieState()
	{
		return PawnUtil.IsDead(Entity);
	}

	public DeathAnimInfo GetDeathAnimInfo()
	{
		return AnimCommonUtil.GetDeathAnimInfo(Entity);
	}

	public bool GetIsOrientToMove()
	{
		return false;
	}

	public Vector3 GetControlRotationEulerAngles()
	{
		return PawnUtil.GetControlRotationEulerAngles(Entity).ToVector3();
	}

	public Quaternion GetAdjustAimRotation()
	{
		return PawnUtil.GetCameraAimRotationEulerAngles(Entity).ToQuaternion();
	}

	public EAirState GetAirState()
	{
		return PawnUtil.GetEntityAirState(Entity);
	}

	public float GetLandHeight()
	{
		return PawnUtil.GetEntityLandHeight(Entity);
	}

	public ESubMoveState GetSubMoveState()
	{
		return PawnUtil.GetEntitySubMoveState(Entity);
	}

	public EMoveState GetMoveState()
	{
		return PawnUtil.GetEntityMoveState(Entity);
	}

	public void OnGetHit(ApplyPointDamageInfo pointDamageInfo)
	{
		if (inited && hitAnimConfig != null && (!isLocalPlayer || CanPlayHit()))
		{
			EHitType hitType = AnimCommonUtil.GetHitType(Entity, World, pointDamageInfo, hitAnimConfig.lightHitThreshold, hitAnimConfig.heavyHitThresholdPercent);
			Vector3 hitDir = pointDamageInfo.HitFromDir.ToVector3();
			boneLeanController?.OnGetHit(hitDir, hitType);
		}
	}

	public void OnGetHit(ApplyRadialDamageInfo radialDamageInfo)
	{
		if (inited && hitAnimConfig != null && (!isLocalPlayer || CanPlayHit()))
		{
			EHitType hitType = AnimCommonUtil.GetHitType(Entity, World, radialDamageInfo, hitAnimConfig.lightHitThreshold, hitAnimConfig.heavyHitThresholdPercent);
			Vector3 hitDir = (radialDamageInfo.RadialCenterPoint - radialDamageInfo.HitPos).ToVector3();
			boneLeanController?.OnGetHit(hitDir, hitType);
		}
	}

	private bool CanPlayHit()
	{
		if (!PawnUtil.ShouldPlayEffect(World, Entity))
		{
			return false;
		}
		IAnimationLayerFSM stateSyncMachine = playerAnimationController.humanoidAnimationFsm.GetStateSyncMachine(EAnimationLayerFSMType.UpperBody);
		if (stateSyncMachine == null || stateSyncMachine.GetCurrentStateType() != 0)
		{
			return false;
		}
		IAnimationLayerFSM stateSyncMachine2 = playerAnimationController.humanoidAnimationFsm.GetStateSyncMachine(EAnimationLayerFSMType.FullBody);
		if (stateSyncMachine2 == null || stateSyncMachine2.GetCurrentStateType() != 0)
		{
			return false;
		}
		return playerAnimationController.humanoidAnimationFsm.Parameter.BaseLayerCanBeOverride;
	}

	public bool GetIsLocalPlayer()
	{
		if (World == null || World.GetSingletonComponent<FastToolComponent>() == null)
		{
			return false;
		}
		return Entity.ID == World.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
	}

	public bool GetIsCameraOwner()
	{
		if (Entity == null)
		{
			return false;
		}
		return CameraUtil.IsCameraOwnerEntity(World, Entity.ID);
	}

	public bool GetIsPlayer()
	{
		return true;
	}

	public bool GetIsMonster()
	{
		return false;
	}

	public float GetCameraSide()
	{
		return EntityActor.FindLogicSocket<CameraSideHandler>().currentCameraSide;
	}

	public bool GetIsAirDash()
	{
		return false;
	}

	public EAnimCombatState GetAnimCombatState()
	{
		return EAnimCombatState.None;
	}

	public EAnimAimState GetAnimAimState()
	{
		return EAnimAimState.None;
	}

	public bool GetIsFlying()
	{
		return false;
	}

	public bool GetIsLanding()
	{
		return false;
	}
}
