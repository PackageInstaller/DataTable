using System;
using System.Collections.Generic;
using Animancer;
using BoBo.CharacterControllerFramework;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Cysharp.Threading.Tasks;
using Entitas;
using FluxEnum;
using UnityEngine;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class MonsterAnimationLogicSocket : MonsterBaseLogicSocket, IHumanoidAnimData
{
	private Vector3 m_LastFrameVelocity;

	private bool _isShotCurrentFrame;

	public bool bIsGetHitState;

	public bool bIsHeavyGetHitState;

	public bool bIsHitAgain;

	public AIAnimationConfig m_AnimationConfig;

	[SerializeField]
	[Header("程序受击动画配置")]
	[Tooltip("替代老的受击动画")]
	public HitAnimConfig hitAnimConfig;

	public HumanoidAnimationFSM Fsm = new HumanoidAnimationFSM();

	private bool m_IsUseGPUAnim;

	private HumanoidFullBodyLayerFSM m_HumanoidFullBodyLayerFSM;

	private HumanoidFullBodyMontageState m_HumanoidFullBodyMontageState;

	private HumanoidFullBodyMontageLayerFSM humanoidMontageLayerFsm;

	private GenericFullbodyMontageState GenericFullBodyMontageState;

	private GenericUpperBodyAdditiveMontageState GenericUpperBodyAdditiveMontageState;

	private GenericUpperBodyMontageState GenericUpperBodyMontageState;

	private AIHumanoidFullBodyMontageNoneState FullBodyNoneMontageState;

	private Queue<FPlayMontageInfo> MontageQueue = new Queue<FPlayMontageInfo>();

	protected AnimancerState CurrentMontageStackState;

	[SerializeField]
	private BoneLeanController boneLeanController;

	[SerializeField]
	private AnimancerComponent animancerComponent;

	[SerializeField]
	private GPUSkinningAnimationPlayer GPUAniPlayer;

	public Quaternion SmoothedControlRotation = Quaternion.identity;

	private MonsterRotationDataComponent m_RotationDataComp;

	private StatusEffectComponent m_StatusEffectComponent;

	private float m_StunDuration;

	private MotionTransition m_CacheHitTransition;

	private MotionTransition m_KillTransition;

	private GpuSkinHelper _skinHelper;

	private MonsterAvatarLoaderLogicSocket _monsterAvatarLoaderLogicSocket;

	private MonsterControllerLogicSocket _monsterControllerLogicSocket;

	protected bool IsStarted { get; set; }

	protected bool m_Paused { get; set; }

	public AnimancerComponent mAnimancerComponent => Fsm.Parameter.AnimancerComponent;

	public bool bHasBoneLeanController => boneLeanController != null;

	public bool bHasAnimancerComponent => animancerComponent != null;

	public bool bUseGPUAnim => GPUAniPlayer != null;

	protected MonsterAvatarLoaderLogicSocket MonsterAvatarLoaderLogicSocket
	{
		get
		{
			if (_monsterAvatarLoaderLogicSocket == null)
			{
				_monsterAvatarLoaderLogicSocket = EntityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>();
			}
			return _monsterAvatarLoaderLogicSocket;
		}
		set
		{
			_monsterAvatarLoaderLogicSocket = null;
		}
	}

	protected MonsterControllerLogicSocket MonsterControllerLogicSocket
	{
		get
		{
			if (_monsterControllerLogicSocket == null)
			{
				_monsterControllerLogicSocket = EntityActor.FindLogicSocket<MonsterControllerLogicSocket>();
			}
			return _monsterControllerLogicSocket;
		}
		set
		{
			_monsterControllerLogicSocket = value;
		}
	}

	public MotionTransition HitTransition
	{
		get
		{
			if (m_CacheHitTransition == null)
			{
				m_CacheHitTransition = new MotionTransition();
			}
			return m_CacheHitTransition;
		}
	}

	public MotionTransition KillTransition
	{
		get
		{
			if (m_KillTransition == null)
			{
				m_KillTransition = new MotionTransition();
			}
			return m_KillTransition;
		}
	}

	public Vector3 GetDesiredVelocity()
	{
		return GetVelocity();
	}

	public float GetDesiredMaxSpeed()
	{
		return GetMaxSpeed();
	}

	public Vector3 GetVelocity()
	{
		return Entity.GetComponent<VelocityComponent, Game>().ActualVelocity.ToVector3();
	}

	public float GetMaxSpeed()
	{
		return Entity.GetComponent<VelocityComponent, Game>().DesiredMaxSpeed;
	}

	public float GetGameTime()
	{
		return World.GetSingletonComponent<TimeScaleComponent>().GameTime;
	}

	public bool IsOpenRagDoll()
	{
		return false;
	}

	public Vector2 GetInput()
	{
		return GetVelocity().normalized;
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
		return ERotationMode.SyncRotation;
	}

	public Vector3 GetLastFrameVelocity()
	{
		return Entity.GetComponent<VelocityComponent, Game>().ActualVelocity.ToVector3();
	}

	public Vector3 GetTheoryAcceleration()
	{
		return (Entity?.GetComponent<AccelerationComponent, Game>())?.DesiredAcceleration.ToVector3() ?? Vector3.zero;
	}

	public float GetMoveSpeedAnimRate()
	{
		return 1f;
	}

	public Vector3 GetActualAcceleration()
	{
		return (Entity?.GetComponent<AccelerationComponent, Game>())?.ActualAcceleration.ToVector3() ?? Vector3.zero;
	}

	public bool GetShouldMove()
	{
		Vector3 velocity = GetVelocity();
		return new Vector2(velocity.x, velocity.z).magnitude > 0.1f;
	}

	public bool GetIsDashState()
	{
		return false;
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
		return false;
	}

	public bool GetIsEnterAdsState()
	{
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
		return float.MaxValue;
	}

	public bool GetIsFrozenState()
	{
		return GamePlayStaticUtils.IsInStatusEffect(World, Entity.ID, EStatusEffectType.Freeze);
	}

	public float GetReloadSpeed()
	{
		return 1f;
	}

	public bool GetIsReloadState(bool fromFsm = false)
	{
		return false;
	}

	public bool GetIsSkillPrepareState()
	{
		return false;
	}

	public bool GetIsEmptyReloadState()
	{
		return false;
	}

	public bool GetIsShotGunReload()
	{
		return false;
	}

	public bool GetIsSniperGunReload()
	{
		return false;
	}

	public EShotGunReloadState GetShotGunReloadState()
	{
		return EShotGunReloadState.None;
	}

	public ESniperReloadState GetSniperReloadState()
	{
		return ESniperReloadState.None;
	}

	public EWeaponBattleState GetBattleState()
	{
		if (Entity.GetComponent<MonsterRotationDataComponent>().RotationMode == AIRotationMode.Velocity)
		{
			return EWeaponBattleState.GunNotRaise;
		}
		return EWeaponBattleState.GunRaise;
	}

	public bool GetIsRaisingGun()
	{
		return GetBattleState() == EWeaponBattleState.GunRaise;
	}

	public bool GetIsGeneralAimOrAdsState()
	{
		if (Entity.GetComponent<MonsterRotationDataComponent>().RotationMode != AIRotationMode.Velocity)
		{
			return m_RotationDataComp.bEnableUpperBodyAim;
		}
		return false;
	}

	public EWeaponMainStateType GetWeaponState()
	{
		return EWeaponMainStateType.WS_None;
	}

	public bool GetIsSprintState()
	{
		return Entity.GetComponent<MonsterMovementDataComponent>().Gait == AIGait.Sprint;
	}

	public bool GetIsDieState()
	{
		return Entity.HasTag(17);
	}

	public DeathAnimInfo GetDeathAnimInfo()
	{
		return default;
	}

	public bool GetIsOrientToMove()
	{
		return Entity.GetComponent<MonsterRotationDataComponent>().RotationMode == AIRotationMode.Velocity;
	}

	public Vector3 GetControlRotationEulerAngles()
	{
		return MonsterControllerLogicSocket.GetControlRotation().ToQuaternion().eulerAngles;
	}

	public Quaternion GetAdjustAimRotation()
	{
		return MonsterControllerLogicSocket.GetControlRotation().ToQuaternion();
	}

	public ECoverState GetCoverState()
	{
		return ECoverState.NoneCover;
	}

	public ECoverHeight GetCoverHeight()
	{
		return ECoverHeight.None;
	}

	public bool GetFaceRightInCover()
	{
		return false;
	}

	public bool GetReachedRightEdgeInCover()
	{
		return false;
	}

	public bool GetReachedLeftEdgeInCover()
	{
		return false;
	}

	public bool GetIsMoveOverCover()
	{
		return false;
	}

	public bool GetIsShotCurrentFrame()
	{
		return _isShotCurrentFrame;
	}

	public EAbilitySlotType GetCurrentAbilityType()
	{
		return EAbilitySlotType.None;
	}

	public EVaultActionType GetVaultActionType()
	{
		return EVaultActionType.Vault_None;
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

	public bool GetIsHitState()
	{
		return bIsGetHitState;
	}

	public bool GetIsHeavyHit()
	{
		return bIsHeavyGetHitState;
	}

	public bool GetIsHitAgain()
	{
		return bIsHitAgain;
	}

	public bool GetIsCameraOwner()
	{
		return false;
	}

	public bool GetIsPlayer()
	{
		return false;
	}

	public bool GetIsMonster()
	{
		return true;
	}

	public float GetCameraSide()
	{
		return 1f;
	}

	public bool GetIsAirDash()
	{
		return false;
	}

	public EAnimCombatState GetAnimCombatState()
	{
		return Entity.GetComponent<AIReplicationStateComponent, Game>().AnimCombatState;
	}

	public EAnimAimState GetAnimAimState()
	{
		return Entity.GetComponent<AIReplicationStateComponent, Game>().AnimAimState;
	}

	public bool GetIsFlying()
	{
		return Entity.GetComponent<MonsterMovementDataComponent, Game>().Gait == AIGait.Fly;
	}

	public bool GetIsLanding()
	{
		return Entity.GetComponent<MonsterMovementDataComponent, Game>().IsLanding;
	}

	public bool GetIsLocalPlayer()
	{
		return false;
	}

	public Quaternion GetControlRotation()
	{
		return (EntityActor as IController).GetControlRotation().ToQuaternion();
	}

	protected virtual AvatarMask GetUpperBodyMask()
	{
		return m_AnimationConfig.UpperBodyMask;
	}

	protected virtual AvatarMask GetUpperBodyAdditiveMask()
	{
		return GetUpperBodyMask();
	}

	public void SetGPUSkinAnimForceRenderingOff(bool forceRenderOff)
	{
		GPUAniPlayer?.SetForceRenderOff(forceRenderOff);
	}

	protected override void OnShutDown()
	{
		StopMontage();
		StopAnimation();
		Fsm.ShutDown();
		if (_skinHelper != null)
		{
			_skinHelper.Terminate();
			_skinHelper = null;
		}
		m_AnimationConfig = null;
		Fsm.Parameter.GPUAnimPlayer = null;
		Fsm.Parameter.IsUseGPUAnim = false;
		MonsterAvatarLoaderLogicSocket = null;
		MonsterControllerLogicSocket = null;
		if (animancerComponent != null)
		{
			int num = 14;
			for (int i = 0; i < num; i++)
			{
				if (animancerComponent.Layers.get_Item(i) != null)
				{
					animancerComponent.Layers.get_Item(i).DestroyStates();
					animancerComponent.Layers.get_Item(i).DestroyPlayable();
				}
			}
			animancerComponent.Cleanup();
		}
		Fsm.Parameter.UpperBodyLayer = null;
		Fsm.Parameter.UpperBodyLayerAdditive_01 = null;
		Fsm.Parameter.UpperBodyLayerAdditive_02 = null;
		Fsm.Parameter.UpperBodyLayerAdditive_03 = null;
		Fsm.Parameter.UpperBodyMontageLayer_01 = null;
		Fsm.Parameter.UpperBodyMontageLayer_02 = null;
		Fsm.Parameter.UpperBodyMontageLayer_03 = null;
		OnReset();
		Fsm.Parameter.AnimancerComponent = null;
	}

	protected override void OnReset()
	{
		base.OnReset();
		Fsm.ClearLayerState();
		MontageQueue.Clear();
		m_LastFrameVelocity = Vector3.zero;
		IsStarted = false;
		m_StatusEffectComponent = null;
		boneLeanController?.Reset();
		boneLeanController = null;
		GPUAniPlayer = null;
		animancerComponent = null;
		m_RotationDataComp = null;
	}

	protected override void OnInit()
	{
		m_RotationDataComp = Entity.GetComponent<MonsterRotationDataComponent, Game>();
		m_StatusEffectComponent = Entity.GetComponent<StatusEffectComponent, Game>();
		SmoothedControlRotation = GetControlRotation();
	}

	public void OnMeshLoadComplete(AssetLogicLoader meshloader)
	{
		InitAndStartAnimationAsync().Forget();
	}

	private async UniTaskVoid InitAndStartAnimationAsync()
	{
		await UniTask.NextFrame(PlayerLoopTiming.Update);
		InitMonoComponent();
		if (_skinHelper != null)
		{
			_skinHelper.Initialize();
		}
		await InitializeLayerAsync();
		InitializeState();
		StartFsm();
	}

	public override void OnKilled(BattleKillNotifyKeyMsg msg)
	{
		if (!(m_AnimationConfig == null))
		{
			ApplyDamageInfo damageNotify = monsterEntityActor.LastDamageNotify;
			AnimationClip dieMontage = monsterEntityActor.GetDieMontage(World, ref damageNotify, monsterEntityActor.AnimationConfig.DeathAnimations);
			KillTransition.Clip = dieMontage;
			StopAnimation();
			StopMontage();
			CleanMontageQueue();
			if (AIUtility.IsHidePerformance(msg.KillNotifyInfo.DeathType))
			{
				OnShutDown();
			}
			else
			{
				PlayMontage(KillTransition, null, forceRestart: true, EAIMontageType.FullBody, isLoop: false, KillTransition.Length, wontExit: true);
			}
		}
	}

	private void InitMonoComponent()
	{
		GameObject byName = EntityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>().GetByName("MainMesh");
		if (byName == null)
		{
			return;
		}
		boneLeanController = byName.transform.GetComponentInChildren<BoneLeanController>();
		animancerComponent = byName.transform.GetComponentInChildren<AnimancerComponent>();
		GPUAniPlayer = byName.transform.GetComponentInChildren<GPUSkinningAnimationPlayer>();
		byName.transform.parent.TryGetComponent<GpuSkinHelper>(out _skinHelper);
		if (animancerComponent != null && animancerComponent.Animator != null)
		{
			animancerComponent.Animator.applyRootMotion = false;
			MonsterAnimationClipBehaviour componentInChildren = byName.transform.GetComponentInChildren<MonsterAnimationClipBehaviour>();
			if (componentInChildren != null && componentInChildren.defaultClip != null)
			{
				animancerComponent.Play(componentInChildren.defaultClip, 0f);
				animancerComponent.Evaluate(Time.deltaTime);
			}
		}
		if (boneLeanController != null && bHasAnimancerComponent)
		{
			boneLeanController.Init(animancerComponent, Fsm.Parameter);
		}
		(EntityActor as MonsterEntityActor4Client).SetVisibleStateDirty();
	}

	public IUserAsset LoadAnimationConfig(string animationConfigPath, Action<AIAnimationConfig> callback)
	{
		return AssetFacade4Battle.LoadAssetAsync<AIAnimationConfig>(animationConfigPath, (IUserAsset t, object o) =>
		{
			if (t != null && t.Error == BundleAssetError.None)
			{
				m_AnimationConfig = t.GetAssetObject<AIAnimationConfig>();
				if (m_AnimationConfig == null)
				{
					Entity.GetComponent<MonsterInfoComponent, Game>();
				}
			}
			if (callback != null)
			{
				callback(m_AnimationConfig);
			}
		}, null);
	}

	protected virtual void StartFsm()
	{
		if (!(m_AnimationConfig == null) && Entity != null)
		{
			IsStarted = true;
			ResumeAnimation();
			Fsm.Start(EAnimDataUpdateType.UpdateMonster);
		}
	}

	protected virtual async UniTask InitializeLayerAsync()
	{
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent, Game>();
		int avatarId = 0;
		if (component != null && component.HasInitialized)
		{
			avatarId = component.InstanceInfo.MonsterTypeId;
		}
		GameObject byName = EntityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>().GetByName("MainMesh");
		Fsm.Parameter.Init((EntityActor as IViewExtend).GetLogicGameObject(), World, Entity, avatarId, 0);
		Fsm.Parameter.AnimDataInterface = this;
		Fsm.Parameter.AnimationEvent = EntityActor as IAnimationEvent;
		byName.TryGetComponent<BoneLeanController>(out Fsm.BoneLeanController);
		byName.TryGetComponent<AnimancerComponent>(out Fsm.Parameter.AnimancerComponent);
		if (byName.TryGetComponent<GPUSkinningAnimationPlayer>(out var component2))
		{
			Fsm.Parameter.GPUAnimPlayer = component2;
		}
		else
		{
			Fsm.Parameter.GPUAnimPlayer = null;
		}
		Fsm.Parameter.IsUseGPUAnim = Fsm.Parameter.GPUAnimPlayer != null && Fsm.Parameter.GPUAnimPlayer.enabled;
		if (!Fsm.Parameter.IsUseGPUAnim)
		{
			if (Fsm.Parameter.AnimancerComponent == null)
			{
				_ = EntityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>().AvatarMeshPath;
			}
			Fsm.Parameter.BaseLayer = Fsm.Parameter.AnimancerComponent.Layers.get_Item(0);
			Fsm.Parameter.OverridableFullBodyMontageLayer_01 = Fsm.Parameter.AnimancerComponent.Layers.get_Item(1);
			Fsm.Parameter.OverridableFullBodyMontageLayer_02 = Fsm.Parameter.AnimancerComponent.Layers.get_Item(2);
			Fsm.Parameter.OverridableFullBodyMontageLayer_03 = Fsm.Parameter.AnimancerComponent.Layers.get_Item(3);
			Fsm.Parameter.UpperBodyLayer = Fsm.Parameter.AnimancerComponent.Layers.get_Item(4);
			Fsm.Parameter.UpperBodyLayerAdditive_01 = Fsm.Parameter.AnimancerComponent.Layers.get_Item(5);
			Fsm.Parameter.UpperBodyLayerAdditive_01.IsAdditive = true;
			Fsm.Parameter.UpperBodyLayerAdditive_02 = Fsm.Parameter.AnimancerComponent.Layers.get_Item(6);
			Fsm.Parameter.UpperBodyLayerAdditive_02.IsAdditive = true;
			Fsm.Parameter.UpperBodyLayerAdditive_03 = Fsm.Parameter.AnimancerComponent.Layers.get_Item(7);
			Fsm.Parameter.UpperBodyLayerAdditive_03.IsAdditive = true;
			Fsm.Parameter.UpperBodyMontageLayer_01 = Fsm.Parameter.AnimancerComponent.Layers.get_Item(8);
			Fsm.Parameter.UpperBodyMontageLayer_02 = Fsm.Parameter.AnimancerComponent.Layers.get_Item(9);
			Fsm.Parameter.UpperBodyMontageLayer_03 = Fsm.Parameter.AnimancerComponent.Layers.get_Item(10);
			Fsm.Parameter.FullBodyMontageLayer_01 = Fsm.Parameter.AnimancerComponent.Layers.get_Item(11);
			Fsm.Parameter.FullBodyMontageLayer_02 = Fsm.Parameter.AnimancerComponent.Layers.get_Item(12);
			Fsm.Parameter.FullBodyMontageLayer_03 = Fsm.Parameter.AnimancerComponent.Layers.get_Item(13);
		}
		string animationConfigPath = EntityActor.FindLogicSocket<MonsterDismembermentLogicSocket>()?.GetCurrentAnimationConfigPath();
		IUserAsset asset = LoadAnimationConfig(animationConfigPath, null);
		while (!asset.IsDone())
		{
			await UniTask.Yield(PlayerLoopTiming.Update);
		}
		SetFsmParameterAnimation();
	}

	public virtual void SetFsmParameterAnimation()
	{
		if (m_AnimationConfig != null)
		{
			Fsm.Parameter.AIAnimationData = m_AnimationConfig;
			if (bHasAnimancerComponent)
			{
				Fsm.Parameter.UpperBodyLayer.SetMask(GetUpperBodyMask());
				Fsm.Parameter.UpperBodyLayerAdditive_01.SetMask(GetUpperBodyAdditiveMask());
				Fsm.Parameter.UpperBodyLayerAdditive_02.SetMask(GetUpperBodyAdditiveMask());
				Fsm.Parameter.UpperBodyLayerAdditive_03.SetMask(GetUpperBodyAdditiveMask());
				Fsm.Parameter.UpperBodyMontageLayer_01.SetMask(GetUpperBodyMask());
				Fsm.Parameter.UpperBodyMontageLayer_02.SetMask(GetUpperBodyMask());
				Fsm.Parameter.UpperBodyMontageLayer_03.SetMask(GetUpperBodyMask());
			}
		}
	}

	protected virtual void InitializeState()
	{
		if (Entity != null)
		{
			if (Fsm.Parameter.IsUseGPUAnim)
			{
				m_HumanoidFullBodyLayerFSM = CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyLayerFSM>();
				m_HumanoidFullBodyLayerFSM.Init(World, Entity, Fsm, Fsm.Parameter);
				m_HumanoidFullBodyMontageState = CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyMontageState>().Init(m_HumanoidFullBodyLayerFSM);
				m_HumanoidFullBodyLayerFSM.AddStates(EHumanoidFullBodyLayerState.BaseIdle, CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyIdleState>().Init(m_HumanoidFullBodyLayerFSM));
				m_HumanoidFullBodyLayerFSM.AddStates(EHumanoidFullBodyLayerState.BaseFalling, CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyFallingState>().Init(m_HumanoidFullBodyLayerFSM));
				m_HumanoidFullBodyLayerFSM.AddStates(EHumanoidFullBodyLayerState.BaseIdleRotate, CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyIdleRotationState>().Init(m_HumanoidFullBodyLayerFSM));
				m_HumanoidFullBodyLayerFSM.AddStates(EHumanoidFullBodyLayerState.BaseRepel, CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyRepelState>().Init(m_HumanoidFullBodyLayerFSM));
				m_HumanoidFullBodyLayerFSM.AddStates(EHumanoidFullBodyLayerState.BaseLocomotion, CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyLocomotionState>().Init(m_HumanoidFullBodyLayerFSM));
				m_HumanoidFullBodyLayerFSM.AddStates(EHumanoidFullBodyLayerState.BaseLocomotionStartState, CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyLocomotionStartState>().Init(m_HumanoidFullBodyLayerFSM));
				m_HumanoidFullBodyLayerFSM.AddStates(EHumanoidFullBodyLayerState.BaseLocomotionStopState, CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyLocomotionEndState>().Init(m_HumanoidFullBodyLayerFSM));
				m_HumanoidFullBodyLayerFSM.AddStates(EHumanoidFullBodyLayerState.Transition, CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyTransitionState>().Init(m_HumanoidFullBodyLayerFSM));
				m_HumanoidFullBodyLayerFSM.AddStates(EHumanoidFullBodyLayerState.BaseStun, CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyStunState>().Init(m_HumanoidFullBodyLayerFSM));
				m_HumanoidFullBodyLayerFSM.AddStates(EHumanoidFullBodyLayerState.Fly, CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyFlyState>().Init(m_HumanoidFullBodyLayerFSM));
				m_HumanoidFullBodyLayerFSM.AddStates(EHumanoidFullBodyLayerState.Montage, m_HumanoidFullBodyMontageState);
				Fsm.AddStateSyncMachine(EAnimationLayerFSMType.GPUAnimFullBody, m_HumanoidFullBodyLayerFSM);
				return;
			}
			HumanoidBaseLayerFSM oneObject = CommonObjectPool.Instance().GetOneObject<HumanoidBaseLayerFSM>();
			oneObject.Init(World, Entity, Fsm, Fsm.Parameter);
			oneObject.SetCapacity(16);
			oneObject.AddStates(EHumanoidBaseLayerState.BaseIdle, CommonObjectPool.Instance().GetOneObject<AIHumanoidIdleState>().Init(oneObject));
			oneObject.AddStates(EHumanoidBaseLayerState.BaseLocomotion, CommonObjectPool.Instance().GetOneObject<AIHumanoidLocomotionState>().Init(oneObject));
			oneObject.AddStates(EHumanoidBaseLayerState.BaseFalling, CommonObjectPool.Instance().GetOneObject<AIHumanoidFallingState>().Init(oneObject));
			oneObject.AddStates(EHumanoidBaseLayerState.BaseIdleRotate, CommonObjectPool.Instance().GetOneObject<AIHumanoidIdleRotationState>().Init(oneObject));
			oneObject.AddStates(EHumanoidBaseLayerState.BaseStun, CommonObjectPool.Instance().GetOneObject<AIStunState>().Init(oneObject));
			oneObject.AddStates(EHumanoidBaseLayerState.BaseRepel, CommonObjectPool.Instance().GetOneObject<AIHumanoidRepelState>().Init(oneObject));
			oneObject.AddStates(EHumanoidBaseLayerState.BaseLocomotionStartState, CommonObjectPool.Instance().GetOneObject<AIHumanoidLocomotionStartState>().Init(oneObject));
			oneObject.AddStates(EHumanoidBaseLayerState.BaseLocomotionStopState, CommonObjectPool.Instance().GetOneObject<AIHumanoidLocomotionEndState>().Init(oneObject));
			oneObject.AddStates(EHumanoidBaseLayerState.Transition, CommonObjectPool.Instance().GetOneObject<AIHumanoidFullBodyTransitionState>().Init(oneObject));
			oneObject.AddStates(EHumanoidBaseLayerState.Fly, CommonObjectPool.Instance().GetOneObject<AIHumanoidFlyState>().Init(oneObject));
			HumanoidUpperBodyLayerFSM oneObject2 = CommonObjectPool.Instance().GetOneObject<HumanoidUpperBodyLayerFSM>();
			oneObject2.Init(Fsm, Fsm.Parameter);
			oneObject2.SetCapacity(4);
			oneObject2.AddStates(EHumanoidUpperBodyLayerState.None, CommonObjectPool.Instance().GetOneObject<AIHumanoidUpperBodyNoneState>().Init(oneObject2));
			oneObject2.AddStates(EHumanoidUpperBodyLayerState.ZoomAndFire, CommonObjectPool.Instance().GetOneObject<AIUpperBodyFireAndZoomState>().Init(oneObject2));
			oneObject2.AddStates(EHumanoidUpperBodyLayerState.Transition, CommonObjectPool.Instance().GetOneObject<AIHumanoidUpperBodyTransitionState>().Init(oneObject2));
			humanoidMontageLayerFsm = CommonObjectPool.Instance().GetOneObject<HumanoidFullBodyMontageLayerFSM>();
			humanoidMontageLayerFsm.Init(Fsm, Fsm.Parameter);
			humanoidMontageLayerFsm.SetCapacity(4);
			FullBodyNoneMontageState = CommonObjectPool.Instance().GetOneObject<AIHumanoidFullBodyMontageNoneState>().Init(humanoidMontageLayerFsm);
			GenericFullBodyMontageState = CommonObjectPool.Instance().GetOneObject<GenericFullbodyMontageState>().Init(humanoidMontageLayerFsm, Entity.ID);
			GenericUpperBodyAdditiveMontageState = CommonObjectPool.Instance().GetOneObject<GenericUpperBodyAdditiveMontageState>().Init(humanoidMontageLayerFsm);
			GenericUpperBodyMontageState = CommonObjectPool.Instance().GetOneObject<GenericUpperBodyMontageState>().Init(humanoidMontageLayerFsm);
			humanoidMontageLayerFsm.AddStates(EHumanoidFullBodyMontageLayerState.None, FullBodyNoneMontageState);
			humanoidMontageLayerFsm.AddStates(EHumanoidFullBodyMontageLayerState.FullBodyMontage, GenericFullBodyMontageState);
			humanoidMontageLayerFsm.AddStates(EHumanoidFullBodyMontageLayerState.UpperBodyAdditiveMontage, GenericUpperBodyAdditiveMontageState);
			humanoidMontageLayerFsm.AddStates(EHumanoidFullBodyMontageLayerState.UpperBodyMontage, GenericUpperBodyMontageState);
			Fsm.AddStateSyncMachine(EAnimationLayerFSMType.Base, oneObject);
			Fsm.AddStateSyncMachine(EAnimationLayerFSMType.UpperBody, oneObject2);
			Fsm.AddStateSyncMachine(EAnimationLayerFSMType.FullBody, humanoidMontageLayerFsm);
		}
	}

	public virtual void PauseAnimation()
	{
		if (IsStarted && !m_Paused)
		{
			m_Paused = true;
			if (Fsm.Parameter.IsUseGPUAnim)
			{
				Fsm.Parameter.GPUAnimPlayer.PauseAnim();
			}
			else if (!(Fsm?.Parameter?.AnimancerComponent == null) && Fsm.Parameter.AnimancerComponent != null)
			{
				Fsm.Parameter.AnimancerComponent.Playable.Speed = 0f;
				Fsm.Parameter.AnimancerComponent.Animator.speed = 0f;
			}
		}
	}

	public virtual void ResumeAnimation()
	{
		if (IsStarted && m_Paused)
		{
			m_Paused = false;
			if (Fsm.Parameter.IsUseGPUAnim)
			{
				Fsm.Parameter.GPUAnimPlayer.ResumeAnim();
			}
			else if (Fsm.Parameter.AnimancerComponent != null)
			{
				Fsm.Parameter.AnimancerComponent.Playable.Speed = 1f;
				Fsm.Parameter.AnimancerComponent.Animator.speed = 1f;
			}
		}
	}

	public virtual void StopAnimation()
	{
		if (IsStarted)
		{
			Fsm.Parameter.AnimancerComponent?.Stop();
			if (bUseGPUAnim)
			{
				GPUAniPlayer.Stop();
			}
		}
	}

	public void PushPlayMontageQueue(FPlayMontageInfo info)
	{
		if (info.Transition != null && info.Transition.Clip != null)
		{
			MontageQueue.Enqueue(info);
		}
	}

	public void CleanMontageQueue()
	{
		MontageQueue.Clear();
	}

	private bool CanPlayMontage(EAIMontageType montageType)
	{
		if (Fsm.Parameter.IsUseGPUAnim)
		{
			return true;
		}
		int num = 0;
		num = humanoidMontageLayerFsm.CurrentStateType switch
		{
			EHumanoidFullBodyMontageLayerState.None => 0, 
			EHumanoidFullBodyMontageLayerState.FullBodyMontage => 3, 
			EHumanoidFullBodyMontageLayerState.UpperBodyAdditiveMontage => 1, 
			EHumanoidFullBodyMontageLayerState.UpperBodyMontage => 2, 
			_ => 0, 
		};
		int num2 = 0;
		if (montageType switch
		{
			EAIMontageType.FullBody => 3, 
			EAIMontageType.UpperBody => 2, 
			EAIMontageType.UpperBodyAdditive => 1, 
			_ => 0, 
		} < num)
		{
			return false;
		}
		return true;
	}

	public virtual AnimancerState PlayMontage(MotionTransition montage, AvatarMask avatarMask = null, bool forceRestart = false, EAIMontageType montageType = EAIMontageType.FullBody, bool isLoop = false, float duration = 0f, bool wontExit = false, Action onActivonEnd = null)
	{
		if (!IsStarted)
		{
			return null;
		}
		if (!forceRestart && !CanPlayMontage(montageType))
		{
			return null;
		}
		if (Fsm.Parameter.IsUseGPUAnim)
		{
			m_HumanoidFullBodyMontageState.montage = montage;
			m_HumanoidFullBodyMontageState.isLoop = isLoop;
			m_HumanoidFullBodyMontageState.duration = duration;
			m_HumanoidFullBodyMontageState.WontExit = wontExit;
			m_HumanoidFullBodyMontageState.OnActionEnd = onActivonEnd;
			m_HumanoidFullBodyLayerFSM.TransitionState(EHumanoidFullBodyLayerState.Montage);
			return null;
		}
		switch (montageType)
		{
		case EAIMontageType.FullBody:
			if (GenericFullBodyMontageState != null)
			{
				GenericFullBodyMontageState.montage = montage;
				GenericFullBodyMontageState.isLoop = isLoop;
				GenericFullBodyMontageState.duration = duration;
				GenericFullBodyMontageState.WontExit = wontExit;
				GenericFullBodyMontageState.OnActionEnd = onActivonEnd;
				humanoidMontageLayerFsm.TransitionState(EHumanoidFullBodyMontageLayerState.FullBodyMontage);
				return GenericFullBodyMontageState.montageState;
			}
			break;
		case EAIMontageType.UpperBody:
			if (GenericUpperBodyMontageState != null)
			{
				GenericUpperBodyMontageState.montage = montage;
				GenericUpperBodyMontageState.isLoop = isLoop;
				GenericUpperBodyMontageState.duration = duration;
				GenericUpperBodyMontageState.OnActionEnd = onActivonEnd;
				humanoidMontageLayerFsm.TransitionState(EHumanoidFullBodyMontageLayerState.UpperBodyMontage);
				return GenericUpperBodyMontageState.montageState;
			}
			break;
		case EAIMontageType.UpperBodyAdditive:
			if (GenericUpperBodyAdditiveMontageState != null)
			{
				GenericUpperBodyAdditiveMontageState.AvatarMask = avatarMask;
				GenericUpperBodyAdditiveMontageState.montage = montage;
				GenericUpperBodyAdditiveMontageState.isLoop = isLoop;
				GenericUpperBodyAdditiveMontageState.duration = duration;
				GenericUpperBodyAdditiveMontageState.OnActionEnd = onActivonEnd;
				humanoidMontageLayerFsm.TransitionState(EHumanoidFullBodyMontageLayerState.UpperBodyAdditiveMontage);
				return GenericUpperBodyAdditiveMontageState.montageState;
			}
			break;
		}
		return null;
	}

	public AnimancerState GetAnimancerStateByAIMontageType(EAIMontageType montageType)
	{
		return montageType switch
		{
			EAIMontageType.FullBody => GenericFullBodyMontageState?.montageState, 
			EAIMontageType.UpperBody => GenericUpperBodyMontageState?.montageState, 
			EAIMontageType.UpperBodyAdditive => GenericUpperBodyAdditiveMontageState?.montageState, 
			_ => null, 
		};
	}

	public virtual void StopMontage()
	{
		if (IsStarted && !Fsm.Parameter.IsUseGPUAnim)
		{
			humanoidMontageLayerFsm.TransitionState(EHumanoidFullBodyMontageLayerState.None);
		}
	}

	private AnimationClip GetHitMontage(World world, ref ApplyDamageInfo damageNotify, List<FAIDirectionAnimation> heavyHitAnimations, List<FAIDirectionAnimation> lightHitAnimations, bool isHeavy = false)
	{
		EHitDirection direction = EHitDirection.Forward;
		ApplyPointDamageInfo damageNotify2 = damageNotify as ApplyPointDamageInfo;
		if (damageNotify2 != null)
		{
			direction = GetHitDirection(world, ref damageNotify2);
		}
		if (isHeavy)
		{
			return heavyHitAnimations.Find((FAIDirectionAnimation hitData) => hitData.Direction == direction).Clip;
		}
		return lightHitAnimations.Find((FAIDirectionAnimation hitData) => hitData.Direction == direction).Clip;
	}

	private float CalculateDirection(World world, ref ApplyPointDamageInfo damageNotify)
	{
		Entity entity = world.GetEntity(damageNotify.TargetEntityID);
		if (entity == null)
		{
			return 0f;
		}
		Vector3 vector = damageNotify.HitPos.ToVector3() - damageNotify.HitSourcePos.ToVector3();
		ITransformView obj = entity.GetEntityActor<IEntityActor>() as ITransformView;
		IViewExtend viewExtend = entity.GetEntityActor<IEntityActor>() as IViewExtend;
		Vector3 self = new Vector3(vector.x, 0f, vector.z);
		obj.GetRotation().ToQuaternion();
		if (viewExtend != null || !entity.HasTag(3))
		{
		}
		Vector3 forward = viewExtend.GetLogicGameObject().transform.forward;
		_ = viewExtend.GetLogicGameObject().transform.right;
		if (!Mathf.Approximately(0f, self.magnitude))
		{
			float f = Vector3.Dot(forward, self.SafeNormal());
			float num = 57.29578f * Mathf.Acos(f);
			float num2 = Vector3.Dot(forward, self.SafeNormal());
			Mathf.Acos(num2);
			if (num2 < 0f)
			{
				num *= -1f;
			}
			return num;
		}
		return 0f;
	}

	private bool PlayHitMontage(ApplyDamageInfo damageInfo)
	{
		if (m_AnimationConfig != null && m_AnimationConfig.HeavyHitAnimations != null && m_AnimationConfig.LightHitAnimations != null)
		{
			AnimationClip hitMontage = GetHitMontage(World, ref damageInfo, m_AnimationConfig.HeavyHitAnimations, m_AnimationConfig.LightHitAnimations);
			if (hitMontage != null)
			{
				HitTransition.Clip = hitMontage;
				PlayMontage(HitTransition, null, forceRestart: false, EAIMontageType.UpperBodyAdditive, isLoop: false, HitTransition.Length);
				return true;
			}
		}
		return false;
	}

	public void AnimationUpdate(float dt, bool lowUpdateRateEnabled = false)
	{
		if (MontageQueue.Count > 0 && humanoidMontageLayerFsm.CurrentStateType == EHumanoidFullBodyMontageLayerState.None)
		{
			FPlayMontageInfo fPlayMontageInfo = MontageQueue.Dequeue();
			CurrentMontageStackState = PlayMontage(fPlayMontageInfo.Transition, null, fPlayMontageInfo.ForceRestart, fPlayMontageInfo.MontageType, fPlayMontageInfo.IsLoop, fPlayMontageInfo.Duration);
		}
		if (!IsStarted || m_Paused)
		{
			return;
		}
		if (lowUpdateRateEnabled)
		{
			if (bHasAnimancerComponent)
			{
				animancerComponent.Playable.PauseGraph();
				if (dt > 0f)
				{
					OnUpdateFsm(dt);
				}
			}
		}
		else
		{
			if (bHasAnimancerComponent)
			{
				animancerComponent.Playable.UnpauseGraph();
			}
			OnUpdateFsm(dt, pauseGraph: true);
		}
	}

	private void OnUpdateFsm(float dt, bool pauseGraph = false)
	{
		Fsm.Update(dt);
		if ((bool)boneLeanController && m_RotationDataComp != null)
		{
			Quaternion controlRotation = GetControlRotation();
			SmoothedControlRotation = Quaternion.Lerp(SmoothedControlRotation, controlRotation, dt * 10f);
			Fsm.Parameter.PlayerControllerRotation = SmoothedControlRotation.eulerAngles;
			bool boneLearnEnabled = true;
			if (EntityActor is IDepthTest depthTest)
			{
				boneLearnEnabled = depthTest.DepthTestResult;
			}
			boneLeanController?.OnMonoUpdate(dt, boneLearnEnabled);
		}
		if (bHasAnimancerComponent && !pauseGraph)
		{
			animancerComponent.Playable.Evaluate(dt);
		}
	}

	public void OnMonoUpdateAnimationJob(float dt)
	{
		if (!IsShippingAnim() && IsStarted && !m_Paused)
		{
			Fsm.MonoUpdateAnimationJob(dt, EAnimDataUpdateType.UpdateMonster);
		}
	}

	private bool IsShippingAnim()
	{
		if (Fsm.Parameter?.AnimancerComponent != null && Fsm.Parameter.AnimancerComponent.IsCullCompletely)
		{
			return true;
		}
		return false;
	}

	private void SetSpeed(float speed)
	{
		speed = Mathf.Max(0f, speed);
		if ((animancerComponent != null) & (animancerComponent.Animator != null))
		{
			animancerComponent.Animator.speed = speed;
		}
	}

	public EHitDirection GetHitDirection(World world, ref ApplyPointDamageInfo damageNotify)
	{
		float num = CalculateDirection(world, ref damageNotify);
		float num2 = Mathf.Abs(num);
		if (num2 > 120f)
		{
			return EHitDirection.Backward;
		}
		if (num2 <= 60f)
		{
			if (num > 5f)
			{
				return EHitDirection.Right;
			}
			return EHitDirection.Left;
		}
		return EHitDirection.Forward;
	}

	public void OnGetHit(ApplyPointDamageInfo pointDamageInfo)
	{
		if (PawnUtil.ShouldPlayEffect(World, Entity) && !PlayHitMontage(pointDamageInfo) && hitAnimConfig != null)
		{
			EHitType hitType = AnimCommonUtil.GetHitType(Entity, World, pointDamageInfo, hitAnimConfig.lightHitThreshold, hitAnimConfig.heavyHitThresholdPercent);
			Vector3 hitDir = pointDamageInfo.HitFromDir.ToVector3();
			boneLeanController?.OnGetHit(hitDir, hitType);
		}
	}

	public void OnGetHit(ApplyRadialDamageInfo radialDamageInfo)
	{
		if (PawnUtil.ShouldPlayEffect(World, Entity) && !PlayHitMontage(radialDamageInfo) && hitAnimConfig != null)
		{
			EHitType hitType = AnimCommonUtil.GetHitType(Entity, World, radialDamageInfo, hitAnimConfig.lightHitThreshold, hitAnimConfig.heavyHitThresholdPercent);
			Vector3 hitDir = (radialDamageInfo.RadialCenterPoint - radialDamageInfo.HitPos).ToVector3();
			boneLeanController?.OnGetHit(hitDir, hitType);
		}
	}

	public Vector3 GetPawnScale()
	{
		if (MonsterAvatarLoaderLogicSocket != null)
		{
			return MonsterAvatarLoaderLogicSocket.cachedModelScale;
		}
		return Vector3.one;
	}
}
