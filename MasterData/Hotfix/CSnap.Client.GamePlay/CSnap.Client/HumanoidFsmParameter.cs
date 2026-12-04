using System;
using Animancer;
using BoBo.CharacterControllerFramework;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.Serialization;

namespace CSnap.Client;

[Serializable]
public class HumanoidFsmParameter
{
	public struct RotateInfoStruct
	{
		[Header("角色是否应该旋转")]
		public ECharacterRotateType CharacterRotateType;

		public float StopRotateTimer;

		public float RotateSpeed;

		public float RotateFadeDuration;
	}

	[Header("状态机归属网格体")]
	public GameObject Owner;

	public uint mEntityId;

	private World _mWorld;

	public int mAvatarId;

	public int mSoundEffectIndex;

	[Header("AnimancerComponent")]
	public AnimancerComponent AnimancerComponent;

	[Header("是否使用GPU动画")]
	public bool IsUseGPUAnim;

	[Header("GPUSkinningAnimationPlayer")]
	public GPUSkinningAnimationPlayer GPUAnimPlayer;

	[Header("角色用动画参数")]
	public PlayerAnimationControllerConfig Config = new PlayerAnimationControllerConfig();

	[Header("旧动画资产引用")]
	public HumanoidAnimationScriptObject AnimationData;

	[Header("当前动画资产引用")]
	public SO_Anim_Human HumanAnimData;

	[FormerlySerializedAs("SkillAnimData")]
	[Header("当前技能动画资产引用")]
	public SO_Anim_Ability AbilityAnimData;

	[Header("AI动画资产引用")]
	public AIAnimationConfig AIAnimationData;

	[Header("IK控制器的引用")]
	public HumanoidIKController IKController;

	[Header("全身层级")]
	public AnimancerLayer BaseLayer;

	[Header("全身层级_叠加层1")]
	public AnimancerLayer BaseLayerAdditive;

	[Header("上半身层级")]
	public AnimancerLayer UpperBodyLayer;

	[Header("上半身层是否需要覆盖BaseLayer")]
	public bool UpperLayerShouldPlayFullBody;

	[Header("上半身层级_叠加1")]
	public AnimancerLayer UpperBodyLayerAdditive_01;

	[Header("上半身层级_叠加2")]
	public AnimancerLayer UpperBodyLayerAdditive_02;

	[Header("上半身MontageLayer01层是否需要覆盖BaseLayer")]
	public bool UpperMontageLayer01ShouldPlayFullBody;

	[Header("上半身层级_叠加3")]
	public AnimancerLayer UpperBodyLayerAdditive_03;

	[Header("全身蒙太奇层级_01")]
	public AnimancerLayer FullBodyMontageLayer_01;

	[Header("全身蒙太奇层级_02")]
	public AnimancerLayer FullBodyMontageLayer_02;

	[Header("全身蒙太奇层级_03")]
	public AnimancerLayer FullBodyMontageLayer_03;

	[Header("全身蒙太奇层级_叠加01")]
	public AnimancerLayer FullBodyMontageAdditiveLayer_01;

	[Header("全身蒙太奇层级_叠加02")]
	public AnimancerLayer FullBodyMontageAdditiveLayer_02;

	[Header("全身蒙太奇层级_叠加03")]
	public AnimancerLayer FullBodyMontageAdditiveLayer_03;

	[Header("能覆盖部分的全身蒙太奇层级_01")]
	public AnimancerLayer OverridableFullBodyMontageLayer_01;

	[Header("能覆盖部分的全身蒙太奇层级_02")]
	public AnimancerLayer OverridableFullBodyMontageLayer_02;

	[Header("能覆盖部分的全身蒙太奇层级_03")]
	public AnimancerLayer OverridableFullBodyMontageLayer_03;

	[Header("上半身蒙太奇层级_01")]
	public AnimancerLayer UpperBodyMontageLayer_01;

	[Header("上半身蒙太奇层级_02")]
	public AnimancerLayer UpperBodyMontageLayer_02;

	[Header("上半身蒙太奇层级_03")]
	public AnimancerLayer UpperBodyMontageLayer_03;

	[Header("角色专属Mask层级(比如尾巴)_01")]
	public AnimancerLayer CharacterSpecificMaskAdditiveLayer_01;

	[Header("当前游戏时间")]
	public float Time;

	[Header("动画时间缩放")]
	public float AnimTimeScale = 1f;

	[Header("当前动画LOD")]
	public EAnimURO CurAnimURO;

	[Header("实际速度")]
	public Vector3 PlayerVelocity;

	[Header("期望速度")]
	public Vector3 DesiredVelocity;

	[Header("期望的最大速度")]
	public float DesiredMaxSpeed;

	[Header("动画设计速度和实际移速的比例")]
	public float MoveSpeedAnimRate = 1f;

	public float PlayerBaseWalkSpeed;

	public float PlayerBaseSprintSpeed;

	[Header("受buff影响的移速比例")]
	public float BDMoveSpeedRate = 1f;

	[Header("体型缩放比例，会影响移速动画")]
	public Vector3 CharacterScale = Vector3.one;

	[Header("是否开启布娃娃")]
	public bool openRagDoll;

	[Header("理论加速度")]
	public Vector3 PlayerTheoryAcceleration;

	[Header("实际加速度")]
	public Vector3 PlayerActualAcceleration;

	[Header("是否应该移动")]
	public bool bShouldMove;

	[Header("角色向前向量")]
	public Vector3 PlayerForwardVector;

	[Header("角色向上向量")]
	public Vector3 PlayerUpVector;

	[Header("角色向右向量")]
	public Vector3 PlayerRightVector;

	public Vector3 LastPlayerControllerRotation;

	[Header("角色控制器的旋转")]
	public Vector3 PlayerControllerRotation;

	[Header("角色控制器叠加武器后坐力的旋转")]
	public Quaternion PlayerAdjustAimRotation;

	[Header("角色的位置")]
	public Vector3 PlayerPosition;

	[Header("当前角色的相机位置，1为右侧，0为左侧")]
	public float cameraSide;

	[Header("角色模型的旋转")]
	public Vector3 ModelRotation;

	[Header("上一帧角色模型的旋转")]
	public Vector3 LastFrameModelRotation;

	public ERotationMode RotationMode;

	[Header("当前开火时间")]
	public float CurrentFireTime;

	[Header("上一次开火时间")]
	public float LastFireTime;

	[Header("是否处于开火或者预备开火状态")]
	public bool bIsFireOrEnterADSState;

	[Header("是否处于开火状态")]
	public bool bIsFireState;

	[Header("是否是本地玩家的FSM")]
	public bool bIsLocalPlayer;

	[Header("是否是当前镜头观察的对象")]
	public bool bIsCameraOwner;

	public bool bUseLowLevelAnim;

	[Header("是否是玩家的FSM")]
	public bool bIsPlayer;

	[Header("是否处于广义的瞄准状态")]
	public bool bIsGeneralAimOrAdsState;

	[Header("是否处于换弹状态")]
	public bool bIsReloadState;

	[Header("换弹速度")]
	public float ReloadSpeed = 1f;

	[Header("是否处于空仓换弹状态")]
	public bool bIsEmptyReloadState;

	[Header("是否是霰弹枪换弹")]
	public bool bIsShotGunReload;

	[Header("是否是狙击枪换弹")]
	public bool bIsSniperGunReload;

	[Header("霰弹枪换弹的逻辑阶段状态")]
	public EShotGunReloadState ShotGunReloadState;

	[Header("狙击枪换弹的逻辑阶段状态")]
	public ESniperReloadState SniperReloadState;

	[Header("是否处于武器切换状态")]
	public bool bIsSwitchState;

	[Header("当前技能动画信息")]
	public MontageAnim[] currentMontageAnimInfo;

	[Header("当帧是否打出子弹")]
	public ECurrentFrameShotType CurrentFrameShotType;

	[Header("最后一次打出子弹的类型")]
	public ECurrentFrameShotType LastShotType;

	[Header("当帧是否起跳")]
	public bool bIsJumpCurrentFrame;

	[HideInInspector]
	public float rawFireCount;

	[Header("当前叠加的子弹数量")]
	public float outputFireCount;

	public bool openRecoilPose;

	public float stackedRecoilValue;

	[Header("叠加的后坐力淡出时间")]
	public float fireCountReduceTime;

	[Header("叠加的后坐力淡出延迟")]
	public float fireCountReduceDelayTime;

	[Header("连续多少发子弹到达最大后坐力")]
	public int maxRecoilFireCount;

	[Header("战斗状态")]
	public EWeaponBattleState BattleState;

	[Header("是否是持枪状态")]
	public bool bIsRaisingGun;

	[Header("是否是移动开火状态")]
	public bool bIsFireWalk;

	[Header("是否是结束开火状态")]
	public bool bIsFireEnd;

	[Header("是否是腰射状态")]
	public bool bIsHipFire;

	[Header("是否处于翻越掩体状态")]
	public bool bIsMoveOverCover;

	[Header("翻越动作类型")]
	public EVaultActionType VaultActionType;

	[Header("是否处于冲刺状态")]
	public bool bIsSprintState;

	[Header("是否处于疾跑状态")]
	public bool bIsGallopState;

	[Header("是否处于击退状态")]
	public bool bIsRepelState;

	[Header("是否处于角色死亡状态")]
	public bool bIsDead;

	[SerializeField]
	[Header("当前死亡信息")]
	public DeathAnimInfo deathAnimInfo;

	[Header("是否一开始就处于角色死亡状态")]
	public bool bIsDieStateOnInit;

	[Header("是否处于旋转朝向运动状态")]
	public bool bIsOrientToMove;

	[Header("是否处于下落状态")]
	public bool bIsFallingState;

	[Header("最近一次落地的高度")]
	public float LastLandHeight;

	[Header("上一帧空中状态")]
	public EAirState LastAirState;

	[Header("空中状态")]
	public EAirState AirState;

	[Header("逻辑上的移动状态")]
	public EMoveState MoveState;

	[Header("逻辑上的细分移动状态")]
	public ESubMoveState SubMoveState;

	[Header("着陆landing状态")]
	public bool bAirStateIsLanding;

	[Header("飞行状态")]
	public bool bIsFlying;

	[Header("降落状态")]
	public bool bIsLanding;

	[Header("掩体状态")]
	public ECoverState m_CoverState;

	[Header("掩体高度")]
	public ECoverHeight m_CoverHeight;

	[Header("新的上半身旋转夹角")]
	public float rotateAnglePerSec;

	[Header("平均的上半身旋转夹角")]
	public float rotateAnglePerSecAvg;

	[Header("空中冲刺")]
	public bool bAirDash;

	[Header("冲刺")]
	public bool bIsDash;

	[Header("眩晕")]
	public bool bIsStun;

	[Header("禁锢")]
	[Header("眩晕时间")]
	public float StunDuration;

	[Header("是否需要变向")]
	public bool bShouldTurn;

	[Header("是否需要变向")]
	public int turnDirection;

	[Header("休闲")]
	public bool bCasual;

	[Header("起步")]
	public bool bShouldLocomotionStart;

	[Header("角色起步动画结束时长")]
	public float locomotionStartEndTime = 0.66667f;

	[Header("落地起步")]
	public bool bShouldLandLocomotionStart;

	[Header("急停")]
	public bool bShouldLocomotionStop;

	[Header("目标走跑停状态")]
	public ELocomotionTarget LocomotionTarget;

	public ELocomotionTarget AnimLocomotionTarget;

	public float lastFromForward;

	public float lastDiffFromForward;

	public float lastAngleFromUp;

	public float lastDifferentAngleFromUp;

	[Header("当前动画的走跑停状态")]
	public ELocomotionTarget CurrentLocomotionAnim;

	[Header("BaseLayer层是否能被覆盖")]
	public bool BaseLayerCanBeOverride;

	public float currentVelocityInterpSpeed = 4f;

	public bool stopUpdateVelocityInterp;

	[Header("输入方向")]
	public Vector2 PlayerInput = new Vector2(0f, 0f);

	[Header("原始跑停方向")]
	public Vector2 RawVelocity = new Vector2(0f, 0f);

	[Header("后处理过的跑停方向")]
	public Vector2 CurrentVelocity = new Vector2(0f, 0f);

	[Header("目标跑停方向")]
	public Vector2 TargetVelocity = new Vector2(0f, 0f);

	[Header("角色每帧Yaw变化角度")]
	public float YawDelta;

	[Header("角色平均每帧Yaw变化角度")]
	public float YawDeltaPerSec;

	public float currentYaw;

	[Header("角色当前pitch角度与最大pitch角度之比")]
	public float pitchAnglePercent;

	public float currentAppliedYaw;

	public RotateInfoStruct rotateInfoStruct;

	[Header("当前奔跑时角色偏移角度")]
	public float moveCompensationYaw;

	[Header("策划需求的临时参数，枪口偏移角度")]
	public Vector2 RotateAngle = new Vector2(0f, 0f);

	[Header("策划需求的临时参数，枪口偏移角度")]
	public float Rotatefactor = 0.1f;

	[Header("数据接口")]
	public IHumanoidAnimData AnimDataInterface;

	public IAnimationEvent AnimationEvent;

	public EAnimCombatState CombatState;

	public EAnimAimState AimState;

	public bool bNeedIdleCombatTransition;

	public EAnimCombatState IdleCombatTransitionState;

	public World mWorld
	{
		get
		{
			return _mWorld;
		}
		set
		{
			_mWorld = value;
		}
	}

	public Vector2 VelocityRemapRange => Config.VelocityRemapRange;

	public Vector2 AnimRateClampRange => Config.AnimRateClampRange;

	public float DefaultVelocityInterpSpeed => Config.DefaultVelocityInterpSpeed;

	public float forwardVelocityInterpSpeed => Config.forwardVelocityInterpSpeed;

	public float backwardVelocityInterpSpeed => Config.backwardVelocityInterpSpeed;

	public float updateVelocityInterpSpeed => Config.updateVelocityInterpSpeed;

	public float turnThreshold => Config.turnThreshold;

	public float RotateAnimSpeedFactor => Config.RotateAnimSpeedFactor;

	public float RotateAnimDurationFactor => Config.RotateAnimDurationFactor;

	public float MaxRotateSpeed => Config.MaxRotateSpeed;

	public float AimYawRotateSpeed => Config.AimYawRotateSpeed;

	public void Init(GameObject owner, World world, Entity entity, int avatarId, int soundEffectIndex)
	{
		Owner = owner;
		mEntityId = entity.ID;
		mWorld = world;
		mAvatarId = avatarId;
		mSoundEffectIndex = soundEffectIndex;
		InitConfig(entity);
		currentMontageAnimInfo = new MontageAnim[4];
	}

	private void InitConfig(Entity ownerEntity)
	{
		if (ownerEntity == null || !PawnUtil.IsRole(ownerEntity) || !(ownerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor is CombatBasePawnActor combatBasePawnActor))
		{
			return;
		}
		PawnMoveConfigs pawnMoveConfigs = combatBasePawnActor.PawnMoveConfigs;
		if (!(pawnMoveConfigs == null))
		{
			if (pawnMoveConfigs.RoleAimingAnimSpeed != 0f)
			{
				PlayerBaseWalkSpeed = pawnMoveConfigs.RoleAimingAnimSpeed;
			}
			else
			{
				PlayerBaseWalkSpeed = Config.PlayerBaseWalkSpeed;
			}
			if (pawnMoveConfigs.LocomoationStartEndTime != 0f)
			{
				locomotionStartEndTime = pawnMoveConfigs.LocomoationStartEndTime;
			}
			else
			{
				locomotionStartEndTime = Config.locomotionStartEndTime;
			}
			if (pawnMoveConfigs.RoleSprintAnimSpeed != 0f)
			{
				PlayerBaseSprintSpeed = pawnMoveConfigs.RoleSprintAnimSpeed;
			}
			else
			{
				PlayerBaseSprintSpeed = Config.PlayerBaseSprintSpeed;
			}
		}
	}

	public void Clear()
	{
		Owner = null;
		mEntityId = 0u;
		_mWorld = null;
		mAvatarId = 0;
		mSoundEffectIndex = 0;
		AnimancerComponent = null;
		IKController = null;
		HumanAnimData = null;
		stopUpdateVelocityInterp = false;
		AbilityAnimData = null;
		currentMontageAnimInfo = new MontageAnim[4];
		deathAnimInfo.Reset();
	}
}
