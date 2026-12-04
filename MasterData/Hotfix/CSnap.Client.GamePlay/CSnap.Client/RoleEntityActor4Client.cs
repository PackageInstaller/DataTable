#define LOG_WARNING
#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.CPURaster;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.Math;
using CustomGamePlay.MessageService;
using Entitas;
using KinematicCharacterController;
using MagicaCloth;
using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using cfg;
using cfg.GamePlay;
using cfg.common;

namespace CSnap.Client;

public class RoleEntityActor4Client : TPSBasePawnEntityActor, IPlayerPawnActor, IBasePawnActor, ITPSBaseActor, IEntityActor, IBeAttackAble, IBeAttackAbleColliderDetailHandler, IAnimatorProxy, ITransformView, IKinematicCharacterControllerProxy, ICharacterControllerProxy, IIkProxy, IViewExtend, IAudioHandler, IDamageInfoUI, IBrain, IResetable, IBrainGetter, ICameraHandler, IColliderDetail, ICPURasterDynamicOccludee, IDepthTest, ICharacterController, IKccControllerProxy, IPassiveSkillVisualEffectHandler, IShaderEffectHolder, IShaderEffectAbilityHolder, ISocketActor, IRolePresentationExtend
{
	public bool isDebugMode;

	private FShaderEffectHandle? m_InvincibleShaderEffectHandle;

	private FShaderEffectHandle? m_FreezeShaderEffectHandle;

	public bool selfIsInit;

	public bool playerEntityIsInit;

	public Transform presentationRoot;

	public Transform logicRoot;

	public bool isLocalPlayer;

	public SO_AnimCurve CommonRoleAnimCurve;

	public bool lastInGround;

	public CombatBasePawnActor CombatActor;

	public float targetTimeScale = 0.1f;

	public int triggeredEmotesIndex;

	public AnimationDataSocket animationData;

	public PuppetMasterDataSocket PuppetMasterDataSocket;

	[Header("切换角色时需要重置的骨骼名称,对应socketMap")]
	public List<string> BoneNames = new List<string> { "Root", "Bip001", "RightHandWeapon", "LeftHandWeapon", "MeleeWeapon_Socket" };

	public AkGameObj akGameObj;

	public AkGameObj akGameObjLoop0;

	[SerializeField]
	private bool _akGameObjLoop0IsUsingByLogic;

	[SerializeField]
	private bool _akGameObjLoop0IsUsingBySoundEngine;

	public AkGameObj akGameObjLoop1;

	[SerializeField]
	private bool _akGameObjLoop1IsUsingByLogic;

	[SerializeField]
	private bool _akGameObjLoop1IsUsingBySoundEngine;

	public GameObject[] AllAkGameObjs;

	[Header("死亡使用最后一次受伤方向宽容时间")]
	public float takenDamageInfoToleranceTime = 0.75f;

	private FShaderEffectHandle? roleDissolveHandle;

	private FShaderEffectHandle? decorationDissolveHandle;

	private RolePawnAvatarLoaderLogicSocket m_avatarLoaderLogicSocket;

	private BehaviourTreeOwner m_BTreeOwner;

	private IBrain m_BrainImpl;

	public Transform m_WorldCameraSocketTS;

	public Transform m_WorldCameraLookAtSocketTS;

	private float _height = 1.6f;

	private float _radius = 0.4f;

	public RoleSocketAvatarColliderLogicSocket m_ColliderDetail;

	private bool _depthTestResult = true;

	public DecorationAvatarLoaderLogicSocket decorationSocket;

	private bool waitingSetEnableState;

	private uint waitingSetEnableStateFrame;

	private KinematicCharacterMotor _kinematicCharacterMotor;

	private Collider[] _overlapsBuffer = new Collider[64];

	private int _recoverLayerMask;

	private bool _recoverLayerMaskInitialized;

	private static LayerMask _defaultLayer = 0;

	private int _lastPenetrationRecoverFrame = -1;

	private int _recoverIntervalFrames = 3;

	private const int ITERATIONSTIMES = 1;

	private Dictionary<int, FShaderEffectHandle> passiveSkillShaderEffectsDict;

	private Material[] _clothBrokenMaterials;

	private Material[] _roleAndWeaponMaterials;

	private Material[] _decorationMaterials;

	private Material[] _allMaterials;

	private List<FMaterialLerpSetData> shaderPendingData;

	private List<FShaderEffectHandle> removalData;

	private Dictionary<FShaderEffectHandle, LerpEffectCtrl> currentShaderEffectDic;

	private bool m_ShaderEffectEnabled;

	private uint m_EffectHandleCounter;

	private IShaderEffectHolder _shaderEffectHolderImplementation;

	private const string AimHelperRootName = "AimCenter";

	private const string AimHelperPointAName = "AutoAimA";

	private const string AimHelperPointBName = "AutoAimB";

	private const string AimHelperPointCName = "AutoAimC";

	private const string AimHelperPointDName = "AutoAimD";

	private const string AimHelperPointEName = "AutoAimE";

	private const string AimHelperPointFName = "AutoAimF";

	private const string AimHelperPointGName = "AutoAimG";

	private const string AimHelperPointHName = "AutoAimH";

	private static List<string> clothBrokenMaterialNameList = new List<string> { "C_02", "C_03", "_broken_", "_breakable_" };

	private const string clothBrokenSocketName = "Root";

	private VFXAttachHelper _vfxAttachHelper = new VFXAttachHelper();

	private long gallopVFX;

	private long permanentVFX;

	private bool trailingVFXInit;

	[Header("拖尾特效最大角度,大于这个角度后关闭拖尾特效")]
	public float TrailingEffectAngleLimit = 135f;

	private List<long> trailingVFXList = new List<long>();

	private FShaderEffectHandle? alphaEffectHandler;

	private FShaderEffectHandle? _clothBrokenHandle;

	private RoleLodGroupController _roleLodGroupController;

	private GameObject m_CacheLogicGameObject;

	private HashSet<uint> _visibleHostileEntities = new HashSet<uint>();

	private bool cachedVisualState = true;

	private float m_LimitX = 0.1f;

	private float m_LimitY = 0.2f;

	private Collider m_collider;

	public List<Renderer> allRenders;

	protected WeaponMeshLoaderLogicSocket m_WeaponLoaderLogicSocket;

	protected IEntityActor m_EquipedWeaponActor;

	private const string WeaponRootRename = "WeaponRoot";

	private const string LeftWeaponRootRename = "WeaponRoot_L";

	private const string LeftWeaponName = "_L";

	public Animator weaponAnimator;

	public override Entity AttackAbleEntity => OwnerEntity;

	protected RolePawnAvatarLoaderLogicSocket AvatarLoaderLogicSocket
	{
		get
		{
			if (m_avatarLoaderLogicSocket == null)
			{
				m_avatarLoaderLogicSocket = FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
			}
			return m_avatarLoaderLogicSocket;
		}
	}

	public bool IsActiveAndEnable => m_BrainImpl.IsActiveAndEnable;

	public EBrainState State => m_BrainImpl.State;

	public GameObject WorldCameraSocketTS => m_WorldCameraSocketTS.gameObject;

	public GameObject WorldCameraLookAtSocketTS => m_WorldCameraLookAtSocketTS.gameObject;

	public float Height { get; private set; }

	public float Radius { get; private set; }

	private RoleSocketAvatarColliderLogicSocket ColliderDetailSocketTS
	{
		get
		{
			if (m_ColliderDetail == null)
			{
				m_ColliderDetail = FindLogicSocket<RoleSocketAvatarColliderLogicSocket>();
			}
			if (m_ColliderDetail == null)
			{
				return null;
			}
			return m_ColliderDetail;
		}
	}

	public string AssetPath => AvatarLoaderLogicSocket.MeshPrefabName;

	public Unity.Mathematics.float4x4 LocalToWorldMatrix => presentationRoot.localToWorldMatrix;

	public bool DepthTestResult
	{
		get
		{
			return _depthTestResult;
		}
		set
		{
			if (_depthTestResult != value)
			{
				_depthTestResult = value;
				SetVisibleStateDirty();
			}
		}
	}

	public int InstanceId => gameObject.GetInstanceID();

	public bool IsRegisterInCPURaster { get; set; }

	public int CullingMode => 0;

	public override Vector3 BoundingSpherePosition
	{
		get
		{
			if (kinematicCharacterMotor == null)
			{
				return Vector3.negativeInfinity;
			}
			if (IsInitBoundingSphere)
			{
				return kinematicCharacterMotor.transform.TransformPoint(_boundingSphereCenter);
			}
			return Vector3.negativeInfinity;
		}
	}

	private bool IsValidUpdate => OwnerEntity != null;

	public bool IsKccTickable { get; set; }

	[SerializeField]
	public KinematicCharacterMotor kinematicCharacterMotor
	{
		get
		{
			_ = _kinematicCharacterMotor != null;
			return _kinematicCharacterMotor;
		}
	}

	public Action<IShaderEffectHolder> RemoveHolderShaderEffectDelegate { get; set; }

	public Transform LogicRoot => logicRoot;

	public Transform PresentationRoot => presentationRoot;

	public event Action OnKilledEvent;

	public event BrainEvent OnEventReceived;

	public void InitRegisterBdChange()
	{
		StatusEffectComponent component = OwnerEntity.GetComponent<StatusEffectComponent, Game>();
		if (component != null)
		{
			component.RegisterOnStatusChangeEvent(World, EStatusEffectType.Invincible, OnInvincibleChange, isImmediatelyCheck: true);
			component.RegisterOnStatusChangeEvent(World, EStatusEffectType.ImmuneDamage, OnImmuneDamageChange, isImmediatelyCheck: true);
			component.RegisterOnStatusChangeEvent(World, EStatusEffectType.Freeze, OnFreezeChange, isImmediatelyCheck: true);
		}
	}

	public void ShutdownUnregisterBdChange()
	{
		StatusEffectComponent component = OwnerEntity.GetComponent<StatusEffectComponent, Game>();
		if (component != null)
		{
			component.UnRegisterOnStatusChangeEvent(World, EStatusEffectType.Invincible, OnInvincibleChange);
			component.UnRegisterOnStatusChangeEvent(World, EStatusEffectType.ImmuneDamage, OnImmuneDamageChange);
			component.UnRegisterOnStatusChangeEvent(World, EStatusEffectType.Freeze, OnFreezeChange);
		}
		m_InvincibleShaderEffectHandle = null;
		m_FreezeShaderEffectHandle = null;
	}

	private void OnInvincibleChange(StatusEffectChangeInfo info)
	{
		CheckInvincibleAndImmuneDamage(info.ChangeType);
	}

	private void OnImmuneDamageChange(StatusEffectChangeInfo info)
	{
		CheckInvincibleAndImmuneDamage(info.ChangeType);
	}

	private void CheckInvincibleAndImmuneDamage(EStatusEffectChangeType changeType)
	{
		switch (changeType)
		{
		case EStatusEffectChangeType.Add:
			if (!m_InvincibleShaderEffectHandle.HasValue)
			{
				m_InvincibleShaderEffectHandle = OuterSetShaderEffect(new FOuterSetShaderEffectData
				{
					AutoRelease = false,
					Delay = 0f,
					Duration = float.MaxValue,
					EffectType = EffectType.FresnelBuff,
					CreateImmediately = true
				});
			}
			break;
		case EStatusEffectChangeType.Remove:
			if (m_InvincibleShaderEffectHandle.HasValue && !StatusEffectHandler.IsInStatusState(World, OwnerEntity.ID, EStatusEffectType.Invincible) && !StatusEffectHandler.IsInStatusState(World, OwnerEntity.ID, EStatusEffectType.ImmuneDamage))
			{
				AddRemovalShaderEffect(m_InvincibleShaderEffectHandle.Value);
				m_InvincibleShaderEffectHandle = null;
			}
			break;
		}
	}

	private void OnFreezeChange(StatusEffectChangeInfo info)
	{
		if (info.ChangeType == EStatusEffectChangeType.Add)
		{
			if (!m_FreezeShaderEffectHandle.HasValue)
			{
				m_FreezeShaderEffectHandle = OuterSetShaderEffect(new FOuterSetShaderEffectData
				{
					AutoRelease = false,
					Delay = 0f,
					Duration = float.MaxValue,
					EffectType = EffectType.Freeze,
					CreateImmediately = true
				});
				if (animationData != null)
				{
					animationData.PauseAnimation();
				}
			}
		}
		else if (info.ChangeType == EStatusEffectChangeType.Remove && m_FreezeShaderEffectHandle.HasValue)
		{
			AddRemovalShaderEffect(m_FreezeShaderEffectHandle.Value);
			m_FreezeShaderEffectHandle = null;
			if (animationData != null)
			{
				animationData.ResumeAnimation();
			}
		}
	}

	protected override void OnInit(World world, Entity ownerEntity)
	{
		ComponentEventHandler.RegisterComponentModifyEvent(ComponentIndex<Game, CameraControllerComponent>.value, OnCameraControllerComponentUpdate);
		DeathTagComponent component = ownerEntity.GetComponent<DeathTagComponent, Game>();
		component.OnRep_CurDead.AddOnRepListener(OnCurDeadChange);
		InitShaderEffectHolder();
		InitVFXManager();
		InitColliderDetail();
		uint entityID = ownerEntity?.ID ?? 0;
		FindLogicSocket<RolePawnAvatarLoaderLogicSocket>().BeginLoadMesh(entityID);
		base.OnInit(world, ownerEntity);
		(World?.GetService<IMessageSystem>("MessageService"))?.AddListenerCB<uint, uint>(5001u, OnChangeCharacter);
		CombatActor = ownerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor as CombatBasePawnActor;
		if (PawnUtil.IsDead(ownerEntity))
		{
			CalcDeathAnimInfo(component.killInfo);
		}
		else
		{
			ResetDeathAnimInfo();
		}
		if (AvatarLoaderLogicSocket == null)
		{
			SetupBoundingSphere();
		}
		selfIsInit = true;
		playerEntityIsInit = WaitOwnerPlayerEntityInit(ownerEntity);
		RegisterRoleVoiceEvent();
		if (!isLocalPlayer && GameEntryIni.ENABLE_CPURASTER)
		{
			CPURasterizer.Instance.RegisterDynamicOccludee(this);
		}
	}

	public DeathAnimInfo CalcDeathAnimInfo(FKillNotifyInfo killInfo)
	{
		if (OwnerEntity == null)
		{
			return default;
		}
		AnimationDataComponent component = OwnerEntity.GetComponent<AnimationDataComponent, Game>();
		DeathAnimInfo deathAnimInfo = default;
		Quaternion quaternion2 = CSnap.Core.MathAdapter.ToQuaternion(OwnerEntity.GetComponent<TransformRotationComponent, Game>().LogicRotation);
		deathAnimInfo.DamageValue = killInfo.DamageValue;
		deathAnimInfo.HitGroup = killInfo.HitGroup;
		if (!killInfo.HitFromDir.Equals(CSnap.Math.float3.zero))
		{
			deathAnimInfo.HitFromDir = CSnap.Math.math.normalize(killInfo.HitFromDir);
			deathAnimInfo.hasHitFromDir = true;
		}
		if (!deathAnimInfo.hasHitFromDir)
		{
			TakenDamageInfoComponent component2 = OwnerEntity.GetComponent<TakenDamageInfoComponent, Game>();
			if (component2 != null && World.CommandFrameTime - component2.LastDamageInfoContainer.DamageInfoGameTime < takenDamageInfoToleranceTime)
			{
				if (component2.LastDamageInfoContainer.DamageInfo is ApplyPointDamageInfo applyPointDamageInfo)
				{
					deathAnimInfo.HitFromDir = applyPointDamageInfo.HitFromDir;
					deathAnimInfo.DamageValue = applyPointDamageInfo.DamageNum;
					deathAnimInfo.HitGroup = applyPointDamageInfo.HitGroup;
					deathAnimInfo.hasHitFromDir = true;
				}
				else if (component2.LastDamageInfoContainer.DamageInfo is ApplyRadialDamageInfo applyRadialDamageInfo)
				{
					deathAnimInfo.HitFromDir = applyRadialDamageInfo.RadialCenterPoint - applyRadialDamageInfo.HitPos;
					CSnap.Math.math.normalizesafe(deathAnimInfo.HitFromDir, CSnap.Math.float3.zero);
					deathAnimInfo.DamageValue = applyRadialDamageInfo.DamageNum;
					deathAnimInfo.HitGroup = EHitGroup.Default;
					deathAnimInfo.hasHitFromDir = true;
				}
			}
		}
		if (!deathAnimInfo.hasHitFromDir)
		{
			deathAnimInfo.HitFromDir = CSnap.Math.math.mul(CSnap.Core.MathAdapter.ToQuaternion(quaternion2), CSnap.Math.float3.forward);
		}
		deathAnimInfo.Init = true;
		CSnap.Math.float3 float5 = CSnap.Core.MathAdapter.ToFloat3(Quaternion.Inverse(quaternion2) * CSnap.Core.MathAdapter.ToVector3(deathAnimInfo.HitFromDir));
		float5.y = 0f;
		deathAnimInfo.DeathAnimDir = AnimCommonUtil.RedirectToNearestCardinalDirectionFloat3(float5, useEightDirections: true);
		if (!deathAnimInfo.DeathAnimDir.Equals(CSnap.Math.float3.zero))
		{
			deathAnimInfo.fromAnimToRealAngle = Vector3.SignedAngle(CSnap.Core.MathAdapter.ToVector3(deathAnimInfo.DeathAnimDir), CSnap.Core.MathAdapter.ToVector3(float5), Vector3.up);
		}
		component.currentAdditiveRotation = new CSnap.Math.float3(0f, deathAnimInfo.fromAnimToRealAngle, 0f);
		component.CurDeathAnimInfo = deathAnimInfo;
		return deathAnimInfo;
	}

	public void ResetDeathAnimInfo()
	{
		AnimationDataComponent component = OwnerEntity.GetComponent<AnimationDataComponent, Game>();
		if (component != null)
		{
			component.currentAdditiveRotation = CSnap.Math.float3.zero;
			component.CurDeathAnimInfo.Reset();
		}
	}

	private bool CheckIsLocalPlayerCallback(MagicaBoneCloth magicaBoneCloth)
	{
		RoleEntityActor4Client componentInParent = magicaBoneCloth.gameObject.GetComponentInParent<RoleEntityActor4Client>();
		if (componentInParent != null)
		{
			return componentInParent.isLocalPlayer;
		}
		return false;
	}

	private void OnPlayerCombatStateWillModify(EPlayerCombatState oldValue, EPlayerCombatState newValue)
	{
		LevelUtilityCommon.GuideLineActionSet(PawnUtil.LocalPlayerEntity(World), needChange: true);
	}

	public override void Reinit()
	{
		CombatActor = OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor as CombatBasePawnActor;
		InitPosition();
		InitKinematicCharacterController(OwnerEntity.IsAutonomousEntity(World));
		AnimationDataSocket animationDataSocket = FindLogicSocket<AnimationDataSocket>();
		animationDataSocket.ShutDown();
		InitVFXManager();
		InitVisible();
		RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
		rolePawnAvatarLoaderLogicSocket.ShutDown();
		rolePawnAvatarLoaderLogicSocket.Init(World, OwnerEntity, this);
		animationDataSocket.Init(World, OwnerEntity, this);
		selfIsInit = true;
		playerEntityIsInit = WaitOwnerPlayerEntityInit(OwnerEntity);
	}

	protected override void OnShutdown()
	{
		ResetAnimatorCullingMode();
		ShutdownAbilityComponent();
		ObserverControllerOnShutdown();
		ShutDownPassiveSkillVisualEffectHandler();
		if (isLocalPlayer)
		{
			PlayerPrefs.SetInt(XGameSettingDefine.KXGame_InGameSelectedCharacterForCustomSettings, 0);
			PlayerPrefs.SetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, 0);
		}
		(World?.GetService<IMessageSystem>("MessageService"))?.RemoveListenerCB<uint, uint>(5001u, OnChangeCharacter);
		if (!isLocalPlayer && GameEntryIni.ENABLE_CPURASTER)
		{
			CPURasterizer.Instance.UnregisterDynamicOccludee(this);
		}
		_roleLodGroupController = null;
		selfIsInit = false;
		cachedVisualState = true;
		playerEntityIsInit = false;
		CombatActor = null;
		weaponAnimator = null;
		ComponentEventHandlerForShutDown.UnRegisterComponentRemoveEvent(ComponentIndex<Game, CameraControllerComponent>.value, OnCameraControllerComponentUpdate);
		OwnerEntity.GetComponent<DeathTagComponent, Game>().OnRep_CurDead.RemoveOnRepListener(OnCurDeadChange);
		ShutDownAudioHandler();
		ShutDownVFXManager();
		ShutdownShaderEffectHolder();
		World.GetService<IAudioService>(EServiceType.AudioService)?.StopAllSoundOnEmitter(World, OwnerEntity);
		ShutdownUnregisterBdChange();
		base.OnShutdown();
		UnregisterRoleVoiceEvent();
		ClearKinematicCharacterMotor();
	}

	public override void Execute()
	{
		if (OwnerEntity.HasTag(46))
		{
			base.Execute();
			CheckResetDelayKccOver();
		}
	}

	public override void MonoUpdate(float deltaTime)
	{
		if (!selfIsInit || !OwnerEntity.HasTag(46))
		{
			return;
		}
		if (!playerEntityIsInit)
		{
			playerEntityIsInit = WaitOwnerPlayerEntityInit(OwnerEntity);
			return;
		}
		base.MonoUpdate(deltaTime);
		if (isLocalPlayer && lastInGround != GetIsGrounded())
		{
			lastInGround = GetIsGrounded();
			LevelUtilityCommon.GuideLineActionSet(PawnUtil.LocalPlayerEntity(World), needChange: true);
		}
	}

	public void OnMeshLoadComplete(AssetLogicLoader meshloader)
	{
		SetVisibleStateDirty();
		if (meshloader is BaseMeshLoader baseMeshLoader)
		{
			_roleLodGroupController = baseMeshLoader.AvatarMesh.GetComponent<RoleLodGroupController>();
		}
		RenderModifyComplete();
	}

	private void TestPlayerInput()
	{
		if (Input.GetKeyDown(KeyCode.K) && OwnerEntity.IsAutonomousEntity(World))
		{
			if (triggeredEmotesIndex == 5)
			{
				triggeredEmotesIndex = 1;
			}
			AbilityUtils.TryTriggerEmotes(World, OwnerEntity, triggeredEmotesIndex);
		}
		if (Input.GetKeyDown(KeyCode.L))
		{
			World.GetSingletonComponent<TimeScaleComponent>().SetTimeScale(targetTimeScale);
		}
		if (Input.GetKeyDown(KeyCode.O) && OwnerEntity.IsAutonomousEntity(World))
		{
			CSnap.Math.float3 logicPos = OwnerEntity.GetComponent<BaseCombatActorComponent>().BaseCombatActor.GetLogicPos();
			logicPos += CSnap.Math.float3.up * 1f;
			CSnap.Math.float3 float5 = CSnap.Math.math.mul(CSnap.Math.quaternion.Euler(OwnerEntity.GetComponent<TransformPosition4LerpComponent>().CurrentLerpPosition), CSnap.Math.float3.forward);
			logicPos += float5 * 1f;
			BulletFromParams bulletFromParams = new BulletFromParams
			{
				spawnPosition = logicPos,
				spawnRotation = CSnap.Math.float3.zero,
				forwardVector = float5,
				casterId = OwnerEntity.ID,
				ownerId = OwnerEntity.ID,
				bulletId = BulletGmInfo.BulletID,
				bIsClientEntity = true
			};
			BulletUtil.SpawnBullet(World, bulletFromParams);
		}
		if (Input.GetKeyDown(KeyCode.I) && OwnerEntity.IsAutonomousEntity(World))
		{
			CSnap.Math.float3 logicPos2 = OwnerEntity.GetComponent<BaseCombatActorComponent>().BaseCombatActor.GetLogicPos();
			logicPos2 += CSnap.Math.float3.up * 1f;
			CSnap.Math.float3 float6 = CSnap.Math.math.mul(CSnap.Math.quaternion.Euler(OwnerEntity.GetComponent<TransformPosition4LerpComponent>().CurrentLerpPosition), CSnap.Math.float3.forward);
			logicPos2 += float6 * 1f;
			AOEFromParams aoeFromParams = new AOEFromParams
			{
				AOEId = 1008,
				OwnerId = OwnerEntity.ID,
				CasterId = OwnerEntity.ID,
				CreateType = AOECreateType.Normal,
				CreateFromType = AOECreateFromType.FromCreateAoeOnPositionAction,
				spawnPosition = logicPos2,
				spawnRotation = CSnap.Math.quaternion.identity,
				forwardVector = float6
			};
			AoeUtils.SpawnAoe(World, aoeFromParams, 0f);
		}
		if (Input.GetKeyDown(KeyCode.F4) && OwnerEntity.IsAutonomousEntity(World))
		{
			ApplyRadialDamageInfo applyRadialDamageInfo = ApplyRadialDamageInfo.SpawnNew_ApplyRadialDamageInfo(OwnerEntity.ID, OwnerEntity.ID, 300f, CSnap.Math.float3.zero, CSnap.Math.float3.zero, -1, 0, EDamageAttributeMarkers.Normal, EDamageType.Direct, EDamageWay.None, (List<int>)null, -1, default(CSnap.Math.float3), 0u, 0, default(BDSource));
			applyRadialDamageInfo.CasterCamp = 0;
			GamePlayStaticUtils.ApplyDamageTo(World, applyRadialDamageInfo);
		}
		if (Input.GetKeyDown(KeyCode.F1))
		{
			if (OwnerEntity.GetComponent<PlayerWeaponComponent>().WeaponEntityIds.Count > 0)
			{
				uint weaponEntityID = OwnerEntity.GetComponent<PlayerWeaponComponent>().WeaponEntityIds.get_Item(0);
				(OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor as CombatActorRole).SwitchToInventory(World, weaponEntityID);
			}
		}
		else if (Input.GetKeyDown(KeyCode.F2) && OwnerEntity.GetComponent<PlayerWeaponComponent>().WeaponEntityIds.Count > 1)
		{
			uint weaponEntityID2 = OwnerEntity.GetComponent<PlayerWeaponComponent>().WeaponEntityIds.get_Item(1);
			(OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor as CombatActorRole).SwitchToInventory(World, weaponEntityID2);
		}
	}

	private bool WaitOwnerPlayerEntityInit(Entity ownerEntity)
	{
		uint playerEntityId = ownerEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId;
		Entity entity = World.GetEntity(playerEntityId);
		if (entity == null)
		{
			return false;
		}
		isLocalPlayer = entity.IsLocalPlayerEntity();
		if (isLocalPlayer)
		{
			entity.GetComponent<PlayerCombatComponent>()?.OnRep_PlayerCombatState.AddOnRepListener(OnPlayerCombatStateWillModify);
		}
		ChangedEntityLayer(isLocalPlayer);
		InitPosition();
		InitAutoVaultMode();
		InitKinematicCharacterController(isLocalPlayer);
		FPlayerEntityCreateInfo arg = new FPlayerEntityCreateInfo
		{
			PlayerEntityId = OwnerEntity.ID
		};
		Signals.Get<PlayerEntityCreateSignal>().Dispatch(arg);
		ObserverControllerOnInit();
		return true;
	}

	private void InitAutoVaultMode()
	{
		if (OwnerEntity == null)
		{
			return;
		}
		SpecialMoveComponent component = OwnerEntity.GetComponent<SpecialMoveComponent, Game>();
		if (component != null)
		{
			if (isLocalPlayer)
			{
				component.AutoVault = false;
			}
			else
			{
				component.AutoVault = MonoSingleton<GameSettingManager>.Instance.s_AutoVaultMode == 1;
			}
		}
	}

	private void InitPosition()
	{
		Vector3 position = CSnap.Core.MathAdapter.ToVector3(OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition);
		logicRoot.position = position;
		if (presentationRoot != null)
		{
			presentationRoot.position = position;
		}
	}

	private void ChangedEntityLayer(bool isLocalPlayer)
	{
		int targetLayer = (isLocalPlayer ? UnityLayersUtil.LayerMask_FirstPerson : UnityLayersUtil.LayerMask_Pawn);
		int checkOriLayer = (isLocalPlayer ? UnityLayersUtil.LayerMask_Pawn : UnityLayersUtil.LayerMask_FirstPerson);
		SetLayerRecursively(CachedTransform, targetLayer, checkOriLayer);
	}

	private void SetLayerRecursively(Transform parent, int targetLayer, int checkOriLayer)
	{
		if (parent.gameObject.layer == checkOriLayer)
		{
			parent.gameObject.layer = targetLayer;
		}
		foreach (Transform item in parent)
		{
			SetLayerRecursively(item, targetLayer, checkOriLayer);
		}
	}

	private void SetAnimationData()
	{
		OwnerEntity.IsAutonomousEntity(World);
	}

	public override void PlayMaterialEffect(EMaterialEffectType effectType, string param = "")
	{
		if (effectType == EMaterialEffectType.EntranceEffect)
		{
			PlayEntranceVFX();
		}
	}

	private void OnChangeCharacter(uint oldEntityID, uint newEntityID)
	{
		if (OwnerEntity == null || !OwnerEntity.IsAutonomousEntity(World))
		{
			return;
		}
		int value = 0;
		if (newEntityID != 0)
		{
			Entity entity = World.GetEntity(newEntityID);
			if (entity != null)
			{
				RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
				if (component != null)
				{
					value = (int)component.m_PlayerRoleId;
				}
			}
		}
		PlayerPrefs.SetInt(XGameSettingDefine.KXGame_InGameSelectedCharacterForCustomSettings, value);
		PlayerPrefs.SetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, value);
		World.GetService<IInputService>(EServiceType.Input)?.RefreshInputSetting();
	}

	private void ShutdownAbilityComponent()
	{
		AbilityComponent component = OwnerEntity.GetComponent<AbilityComponent>();
		if (component == null)
		{
			return;
		}
		foreach (IAbilityCore abilityBasis in component.AbilityCompData.AbilityBases)
		{
			if (abilityBasis.IsActivating())
			{
				if (World.IsStandalone)
				{
					abilityBasis?.TryCancelAbility(World, OwnerEntity.ID);
				}
				else
				{
					abilityBasis?.ClientCancelAbilityWhenEntityActorShutdown();
				}
			}
		}
	}

	public override byte PlayMontage(string montageName, byte overrideAnimLayer = 0, float speed = 1f, int abilityID = 0)
	{
		return animationData.PlayMontage(montageName, (ERoleAnimLayer)overrideAnimLayer, speed, abilityID);
	}

	public new string GetCurrentMontageNameByLayer(byte overrideAnimLayer)
	{
		return animationData.GetCurrentMontageNameByLayer((ERoleAnimLayer)overrideAnimLayer);
	}

	public override void ForceResetAnimation()
	{
		animationData?.ClearAnimation();
	}

	protected void AnimOnSetVisual(bool active)
	{
		animationData?.ClearAnimation();
		if (!active)
		{
			animationData?.PauseAnimation();
		}
		else
		{
			animationData?.ResumeAnimation();
		}
	}

	public override void ResetAnimatorCullingMode()
	{
		if (IsValidAnim())
		{
			animationData.playerAnimationController.mAnimancerComponent.ResetAnimatorCullingMode();
		}
	}

	public override void ForceRebindAndAnimate()
	{
		if (IsValidAnim())
		{
			ForceBecameVisible = false;
			animationData.ResumeAnimation();
		}
	}

	private bool IsValidAnim()
	{
		if (animationData == null || animationData.playerAnimationController == null)
		{
			return false;
		}
		return true;
	}

	public override void ChangeAnimatorCullingMode(CAnimatorCullingMode newMode)
	{
		if (IsValidAnim())
		{
			animationData.playerAnimationController.mAnimancerComponent.ChangeAnimatorCullingMode((AnimatorCullingMode)newMode);
		}
	}

	public override CAnimatorCullingMode GetAnimatorCullingMode()
	{
		if (!IsValidAnim())
		{
			return CAnimatorCullingMode.CullCompletely;
		}
		return (CAnimatorCullingMode)animationData.playerAnimationController.mAnimancerComponent.GetAnimatorCullingMode();
	}

	public override void DebugCullingStateChange(bool isActive, float distance, bool maxRadiusUseDistanceLOD)
	{
		base.DebugCullingStateChange(isActive, distance, maxRadiusUseDistanceLOD);
	}

	public override void GetQualityUpdateFrequency(int distanceLOD, out int updateFrameCount)
	{
		if (isLocalPlayer)
		{
			updateFrameCount = 0;
		}
		else
		{
			AnimCommonUtil.PlayerGetQualityUpdateFrequency(CameraUtil.IsCameraOwnerEntity(World, OwnerEntity.ID), distanceLOD, out updateFrameCount);
		}
	}

	public override void AnimationUpdate(float deltaTime, bool lowUpdateRateEnabled = false)
	{
		if (OwnerEntity != null && !OwnerEntity.HasTag(46))
		{
			ForceResetAnimation();
		}
		else
		{
			animationData.OnAnimationExecute(deltaTime, PuppetMasterDataSocket.IsSetupRagDoll, lowUpdateRateEnabled);
		}
	}

	public override void MonoUpdateAnimationJob(float deltaTime)
	{
		animationData.OnAnimationDataExecute(deltaTime, EAnimDataUpdateType.UpdateRole);
	}

	private void SoundEngineStartUseAkGameObjLoop0()
	{
		_akGameObjLoop0IsUsingBySoundEngine = true;
	}

	private void SoundEngineStartUseAkGameObjLoop1()
	{
		_akGameObjLoop1IsUsingBySoundEngine = true;
	}

	private void SoundEngineStopUseAkGameObjLoop0()
	{
		_akGameObjLoop0IsUsingBySoundEngine = false;
		_akGameObjLoop0IsUsingByLogic = false;
	}

	private void SoundEngineStopUseAkGameObjLoop1()
	{
		_akGameObjLoop1IsUsingBySoundEngine = false;
		_akGameObjLoop1IsUsingByLogic = false;
	}

	public int GetAkGameObjCount()
	{
		return 3;
	}

	public GameObject[] GetAllAkGameObj()
	{
		return AllAkGameObjs;
	}

	public GameObject GetAkGameObj()
	{
		return akGameObj.gameObject;
	}

	private GameObject GetLoopStartAkGameObj(int index)
	{
		switch (index)
		{
		case 0:
			_akGameObjLoop0IsUsingByLogic = true;
			SoundEngineStartUseAkGameObjLoop0();
			return akGameObjLoop0.gameObject;
		case 1:
			_akGameObjLoop1IsUsingByLogic = true;
			SoundEngineStartUseAkGameObjLoop1();
			return akGameObjLoop1.gameObject;
		default:
			return null;
		}
	}

	private GameObject GetLoopStopAkGameObj(int index, ref AudioManager.EndOfEventCallback endOfEventCallback)
	{
		switch (index)
		{
		case 0:
			_akGameObjLoop0IsUsingByLogic = false;
			endOfEventCallback = SoundEngineStopUseAkGameObjLoop0;
			return akGameObjLoop0.gameObject;
		case 1:
			_akGameObjLoop1IsUsingByLogic = false;
			endOfEventCallback = SoundEngineStopUseAkGameObjLoop1;
			return akGameObjLoop1.gameObject;
		default:
			return null;
		}
	}

	protected void ShutDownAudioHandler()
	{
		_akGameObjLoop0IsUsingByLogic = false;
		_akGameObjLoop1IsUsingByLogic = false;
		_akGameObjLoop0IsUsingBySoundEngine = false;
		_akGameObjLoop1IsUsingBySoundEngine = false;
	}

	public override void OnTakenDamageActor(ApplyDamageInfo damageInfo)
	{
	}

	public override void OnTakenDamageActor_Client(ApplyDamageInfo damageInfo)
	{
		RoleAvatarInfoComponent component = OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component != null)
		{
			int getHitConfigIndex = World.GetService<PbConfigService>(EServiceType.PbConfig).GetTables().TbRoleBase.Get((int)component.m_PlayerRoleId).GetHitConfigIndex;
			PawnUtil.CheckDamageInfoEffect(World, getHitConfigIndex, damageInfo);
		}
		SendToUI(damageInfo);
		bool hasArmor = (damageInfo.HitTypeMask & 0x800) != 0;
		string farAttackEventName = GetFarAttackEventName(hasArmor);
		AudioUtil.PostEvent(World, OwnerEntity.ID, farAttackEventName);
		OnTakenDamage?.Invoke(damageInfo);
	}

	private string GetFarAttackEventName(bool hasArmor)
	{
		int playerSoundEffectIndex = AudioSetting.GetPlayerSoundEffectIndex(World, OwnerEntity);
		if (!hasArmor)
		{
			return AudioSetting.GetFarAttackSound(World, OwnerEntity.ID, playerSoundEffectIndex);
		}
		return AudioSetting.GetShieldFarAttackSound(World, OwnerEntity.ID, playerSoundEffectIndex);
	}

	public override void OnTakenPointDamageActor(ApplyPointDamageInfo pointDamageInfo)
	{
		RoleAvatarInfoComponent component = OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component != null)
		{
			int getHitConfigIndex = World.GetService<PbConfigService>(EServiceType.PbConfig).GetTables().TbRoleBase.Get((int)component.m_PlayerRoleId).GetHitConfigIndex;
			PawnUtil.PlayHitEffect(World, getHitConfigIndex, pointDamageInfo);
		}
		animationData.OnGetHit(pointDamageInfo);
		TakenDamageInfoComponent component2 = OwnerEntity.GetComponent<TakenDamageInfoComponent, Game>();
		if (component2 != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref component2.LastDamageInfoContainer.DamageInfo);
			component2.LastDamageInfoContainer.DamageInfo = pointDamageInfo.CopyOne();
			component2.LastDamageInfoContainer.DamageInfoGameTime = World.CommandFrameTime;
		}
	}

	public override void OnTakenRadialDamageActor(ApplyRadialDamageInfo radialDamageInfo)
	{
		RoleAvatarInfoComponent component = OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component != null)
		{
			int getHitConfigIndex = World.GetService<PbConfigService>(EServiceType.PbConfig).GetTables().TbRoleBase.Get((int)component.m_PlayerRoleId).GetHitConfigIndex;
			PawnUtil.PlayHitEffect(World, getHitConfigIndex, radialDamageInfo);
		}
		animationData.OnGetHit(radialDamageInfo);
		TakenDamageInfoComponent component2 = OwnerEntity.GetComponent<TakenDamageInfoComponent, Game>();
		if (component2 != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref component2.LastDamageInfoContainer.DamageInfo);
			component2.LastDamageInfoContainer.DamageInfo = radialDamageInfo.CopyOne();
			component2.LastDamageInfoContainer.DamageInfoGameTime = World.CommandFrameTime;
		}
	}

	private void SendToUI(ApplyDamageInfo damageInfo)
	{
		Entity entity = PawnUtil.LocalRoleEntity(World);
		if (entity != null)
		{
			if (damageInfo.TargetEntityID == entity.ID)
			{
				FPlayerGetHitToUIInfo arg = new FPlayerGetHitToUIInfo
				{
					CasterId = damageInfo.CasterEntityID,
					DamageNum = (int)(float)damageInfo.DamageNum,
					bIsHitArmor = HitTypeMask.HitMaskHasEnum(damageInfo.HitTypeMask, EFireColliderHardness.Armor)
				};
				Signals.Get<PlayerGetHitSignal>().Dispatch(arg);
			}
			SendToUI_DamageText(damageInfo);
		}
	}

	private void SendToUI_DamageText(ApplyDamageInfo damageInfo)
	{
		Entity entity = World.GetEntity(damageInfo.CasterEntityID);
		if (entity == null || entity.HasTag(1002))
		{
			FCreateDamageTextInfo arg = CreateDamageTextInfo(damageInfo);
			arg.DamageNum = Mathf.Max(0, (int)(float)damageInfo.DamageNum.TotalDamageNum);
			arg.bPenetrateArmor = false;
			Signals.Get<CreateDamageTextSignal>().Dispatch(arg, damageInfo.DamageTags);
		}
	}

	public FCreateDamageTextInfo CreateDamageTextInfo(ApplyDamageInfo damageInfo, Vector3 positionOptional = default(Vector3))
	{
		FCreateDamageTextInfo result = new FCreateDamageTextInfo
		{
			worldPos = transform.position,
			bIsCritical = false,
			damageType = 0,
			HitTypeMask = 0,
			DamageCorrectCoe = damageInfo.DamageNum.DamageCorrectCoe
		};
		result.IsCritical = damageInfo.IsCritical;
		result.HasArmorPiercing = damageInfo.HasArmorPiercing;
		result.IsDamageCorrectCoeHigh = damageInfo.IsDamageCorrectCoeHigh;
		result.IsAlreadyPenetrated = damageInfo.IsAlreadyPenetrated;
		result.IsZeroDamage = damageInfo.IsZeroDamage;
		result.IsLargeDistanceAttenuation = damageInfo.IsLargeDistanceAttenuation;
		result.IsLowFinalDamageMultiplier = damageInfo.IsLowFinalDamageMultiplier;
		if (damageInfo.DamageTags != null)
		{
			if (damageInfo is ApplyPointDamageInfo applyPointDamageInfo)
			{
				result.damageType = 1;
				result.worldPos = CSnap.Core.MathAdapter.ToVector3(applyPointDamageInfo.HitPos);
			}
			else if (damageInfo is ApplyRadialDamageInfo)
			{
				result.damageType = 2;
			}
			else if (CombatActor != null)
			{
				result.worldPos = CSnap.Core.MathAdapter.ToVector3(CombatActor.GetLogicPos() + new CSnap.Math.float3(0f, GetHeight(), 0f));
			}
			return result;
		}
		return result;
	}

	public override void OnKilled(BattleKillNotifyKeyMsg msg)
	{
		CalcDeathAnimInfo(msg.KillNotifyInfo);
		if (PuppetMasterDataSocket.IsPuppetMasterCfgOpen)
		{
			PuppetMasterDataSocket?.OnKilled();
		}
		if (isLocalPlayer)
		{
			Signals.Get<OnLocalPlayerDeadSignal>().Dispatch();
			BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(World);
			if (curModeConfigData.AutoRespawn || curModeConfigData.RespawnMode != eRespawnMode.None)
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("ObserverPanelController");
			}
		}
		DecorationOnKilled();
		EntityKillSound();
		GamePlayStaticUtils.GetKillDissolveConfig(World, out var delay, out var duration);
		if (delay >= 0f && duration >= 0f && _roleAndWeaponMaterials != null)
		{
			roleDissolveHandle = OuterSetShaderEffect(new FOuterSetShaderEffectData
			{
				AutoRelease = false,
				Delay = delay,
				Duration = duration,
				EffectType = EffectType.Dissolve
			}, _roleAndWeaponMaterials);
		}
		delay = 0f;
		duration = 0.5f;
		if (_decorationMaterials != null)
		{
			decorationDissolveHandle = OuterSetShaderEffect(new FOuterSetShaderEffectData
			{
				AutoRelease = false,
				Delay = delay,
				Duration = duration,
				EffectType = EffectType.Dissolve
			}, _decorationMaterials);
		}
	}

	private void EntityKillSound()
	{
		World.GetService<IAudioService>(EServiceType.AudioService);
	}

	private void OnCurDeadChange(int _oldValue, int _newValue)
	{
		DeathTagComponent component = OwnerEntity.GetComponent<DeathTagComponent, Game>();
		if (component == null)
		{
			Log.Warning("[RoleEntityActor4Client][OnCurDeadChange]_deathTagCom == null");
		}
		else if (1 == component.CurDead && PawnUtil.IsAlive(OwnerEntity))
		{
			BattleKillNotifyKeyMsg obj = CommonObjectPool.Instance().GetOneObject<BattleKillNotifyKeyMsg>();
			obj.KillNotifyInfo = component.killInfo;
			if (CombatActor == null)
			{
				Log.Warning("[RoleEntityActor4Client][OnCurDeadChange]CombatActor == null");
				return;
			}
			CombatActor.Killed_Client(obj);
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
	}

	public override void OnRespawn()
	{
		Log.Publish($"[FSM][OnRespawn]:{OwnerEntity?.ID} PuppetMasterDataSocket{PuppetMasterDataSocket.IsPuppetMasterCfgOpen}");
		ForceBecameVisible = true;
		ResetDeathAnimInfo();
		if (PuppetMasterDataSocket.IsPuppetMasterCfgOpen)
		{
			PuppetMasterDataSocket?.OnRespawn();
		}
		animationData?.OnRespawn();
		MagicaBoneClothLogicSocket magicaBoneClothLogicSocket = FindLogicSocket<MagicaBoneClothLogicSocket>();
		if (magicaBoneClothLogicSocket != null)
		{
			magicaBoneClothLogicSocket.OnRespawn();
		}
		if (isLocalPlayer)
		{
			PostRespawnEvent();
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ObserverPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("ObserverPanelController");
			}
			MonoSingleton<UIViewManager>.Instance.CloseScreen("BattleDamageSourcePanelController");
			if (OwnerEntity != null && OwnerEntity.HasTag(46))
			{
				CameraUtil.SetCameraOwnerEntity(World, OwnerEntity.ID);
				SpecialMoveComponent component = OwnerEntity.GetComponent<SpecialMoveComponent>();
				if (component != null)
				{
					Log.Publish($"[LevelProcess]RoleEntityActor4Client.IBeAttackAble OnRespawn Entity : {OwnerEntity.ID} IsAutoRun : {component.IsAutoRun} IsAutoRunning : {component.IsAutoRunning} IsLAutoDash : {component.IsLAutoDash} IsRAutoDash : {component.IsRAutoDash}");
				}
			}
		}
		DecorationOnRespawn();
		if (roleDissolveHandle.HasValue)
		{
			AddRemovalShaderEffect(roleDissolveHandle.Value);
			roleDissolveHandle = null;
		}
		if (decorationDissolveHandle.HasValue)
		{
			AddRemovalShaderEffect(decorationDissolveHandle.Value);
			decorationDissolveHandle = null;
		}
	}

	private void PostRespawnEvent()
	{
		if (CameraUtil.IsCameraOwnerEntity(World, OwnerEntity.ID))
		{
			int playerSoundEffectIndex = AudioSetting.GetPlayerSoundEffectIndex(World, OwnerEntity);
			string resurrectedSound = AudioSetting.GetResurrectedSound(World, playerSoundEffectIndex);
			if (resurrectedSound != "")
			{
				AudioUtil.PostGlobalVFXEvent(World, resurrectedSound);
			}
		}
	}

	private void ObserverControllerOnInit()
	{
		if (isLocalPlayer)
		{
			BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(World);
			if ((curModeConfigData.AutoRespawn || curModeConfigData.RespawnMode != eRespawnMode.None) && !PawnUtil.IsAlive(OwnerEntity))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("ObserverPanelController");
			}
		}
	}

	private void ObserverControllerOnShutdown()
	{
		if (isLocalPlayer)
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ObserverPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("ObserverPanelController");
			}
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BattleDamageSourcePanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("BattleDamageSourcePanelController");
			}
		}
	}

	public void AddBlackboardVariable(string name, object value)
	{
		m_BrainImpl?.AddBlackboardVariable(name, value);
	}

	public IBrain GetIBrain()
	{
		return m_BrainImpl;
	}

	public W GetVariable<W>(string name) where W : class
	{
		IBrain brainImpl = m_BrainImpl;
		if (brainImpl == null)
		{
			return null;
		}
		return brainImpl.GetVariable<W>(name);
	}

	public void Pause()
	{
		m_BrainImpl.Pause();
	}

	public void ResetBrain()
	{
		m_BrainImpl.ResetBrain();
	}

	public void Restart()
	{
		Stop();
		StartAction();
	}

	public void Resume()
	{
		m_BrainImpl.Resume();
	}

	public void SendEvent(string name)
	{
		m_BrainImpl?.SendEvent(name);
	}

	public void SendEvent<T>(string name, T value, object sender)
	{
		m_BrainImpl?.SendEvent(name, value, sender);
	}

	public void SetBlackboardVariableAsTargeID(string name, uint entityId, bool recursiveParent = false)
	{
		EntityActor entityActor = World.GetEntity(entityId).GetEntityActor<IEntityActor>() as EntityActor;
		m_BrainImpl?.SetBlackboardVariableValue(name, entityActor.gameObject, recursiveParent);
	}

	public void SetBlackboardVariableAsFloat3(string name, CSnap.Math.float3 value, bool recursiveParent = false)
	{
		m_BrainImpl?.SetBlackboardVariableValue(name, CSnap.Core.MathAdapter.ToUnityVector3(value), recursiveParent);
	}

	public void SetBlackboardVariableValue(string name, object value, bool recursiveParent = false)
	{
		m_BrainImpl?.SetBlackboardVariableValue(name, value, recursiveParent);
	}

	public void StartAction()
	{
		if (!PawnUtil.IsDead(OwnerEntity))
		{
			m_BrainImpl.StartAction();
		}
	}

	public void Stop()
	{
		m_BrainImpl.Stop();
	}

	public void Tick(float _dt)
	{
		if (m_BrainImpl != null)
		{
			m_BrainImpl.Tick(_dt);
		}
	}

	private void InitBotBT()
	{
		InitBrain();
		if (m_BrainImpl != null)
		{
			m_BrainImpl.SetBlackboardVariableValue("IsRealoadingCommand", false);
			m_BrainImpl.SetBlackboardVariableValue("TargetEnemy", 0);
			m_BrainImpl.SetBlackboardVariableValue("MoveGoal", Vector3.zero);
		}
	}

	public void InitBrain()
	{
		m_BrainImpl = null;
		string path = "";
		BehaviourTree behaviourTreeAsset = LoadBehaviourTree(World, path);
		m_BrainImpl = InitializeCanvasTree(behaviourTreeAsset);
	}

	private IBrain InitializeCanvasTree(BehaviourTree behaviourTreeAsset)
	{
		m_BTreeOwner = gameObject.GetComponent<BehaviourTreeOwner>() ?? gameObject.AddComponent<BehaviourTreeOwner>();
		m_BTreeOwner.blackboard = gameObject.GetComponent<Blackboard>() ?? gameObject.AddComponent<Blackboard>();
		m_BTreeOwner.behaviour = behaviourTreeAsset;
		NodeCanvasTree oneObject = CommonObjectPool.Instance().GetOneObject<NodeCanvasTree>();
		oneObject.Init(m_BTreeOwner, OwnerEntity.ID);
		RoleAvatarInfoComponent component = OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		AiAttr aIRoleAttrConfigWithAiID = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(World).GetAIRoleAttrConfigWithAiID(component.AiId);
		BotProfiler botProfiler = default;
		if (aIRoleAttrConfigWithAiID != null)
		{
			botProfiler.Aggression = (float)aIRoleAttrConfigWithAiID.Aggression * 0.01f;
			botProfiler.ReactionTime = (float)aIRoleAttrConfigWithAiID.ReactionTime * 0.001f;
			botProfiler.FiringInterval = (float)aIRoleAttrConfigWithAiID.FiringInterval * 0.001f;
			botProfiler.AttackDelay = (float)aIRoleAttrConfigWithAiID.AttackDelay * 0.001f;
			BotPerceptionComponent component2 = OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
			if (component2 != null)
			{
				component2.BotProfiler = botProfiler;
				return oneObject;
			}
		}
		else
		{
			Log.Error($"[Role] aiAttrConfig null.  AiId:{component.AiId}");
		}
		return oneObject;
	}

	private void SetSubTree(string blackboardName, string configName, IBrain brain)
	{
		BehaviourTree behaviourTree = LoadBehaviourTreeIfPathExists(World, configName);
		if (behaviourTree != null)
		{
			brain?.SetBlackboardVariableValue(blackboardName, behaviourTree);
		}
	}

	private BehaviourTree LoadBehaviourTreeIfPathExists(World world, string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		return LoadBehaviourTree(world, path);
	}

	private BehaviourTree LoadBehaviourTree(World world, string path)
	{
		BehaviourTree behaviourTree = LoadAIAssets<BehaviourTree>(world, path);
		if (behaviourTree == null)
		{
			Log.Error("[AI][Monster]加载行为树失败 path :" + path);
		}
		return behaviourTree;
	}

	public T LoadAIAssets<T>(World world, string cfgPath) where T : UnityEngine.Object
	{
		T result = null;
		_ = string.Empty;
		if (!string.IsNullOrEmpty(cfgPath))
		{
			if (world.IsRunningDedicatedServer())
			{
				int length = "Assets/Resources/".Length;
				int length2 = ".asset".Length;
				return Resources.Load<T>(cfgPath.Substring(length, cfgPath.Length - length - length2));
			}
		}
		else
		{
			Log.Error("[Monster]:Check AI Configs");
		}
		return result;
	}

	private void ShutdownBrain()
	{
		if (m_BrainImpl != null)
		{
			m_BrainImpl.Stop();
			m_BrainImpl.ResetBrain();
			Blackboard component = CachedTransform.GetComponent<Blackboard>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			UnityEngine.Object.Destroy(m_BTreeOwner);
			m_BTreeOwner = null;
			CommonObjectPool.Instance().RecycleToPool(ref m_BrainImpl);
			m_BrainImpl = null;
		}
	}

	private void TickBot(float deltaTime)
	{
		if (m_BrainImpl != null && !PawnUtil.IsDead(OwnerEntity) && !PawnUtil.EntityIsStun(World, OwnerEntity.ID) && !PawnUtil.EntityIsFrozen(World, OwnerEntity.ID))
		{
			Tick(deltaTime);
		}
	}

	private void OnCameraControllerComponentUpdate(Entity e, CSnap.Core.BaseComponent data)
	{
		ManualUpdateCameraRotation(World, (data as CameraControllerComponent).WorldCameraRotation);
	}

	public void ManualUpdateCameraRotation(World world, CSnap.Math.float3 rotation)
	{
		if (m_WorldCameraSocketTS != null)
		{
			m_WorldCameraSocketTS.rotation = Quaternion.Euler(CSnap.Core.MathAdapter.ToVector3(rotation));
		}
	}

	public override bool SingleLineCheckDetails(World world, uint detailEntityID, CSnap.Math.float3 startTrace, CSnap.Math.float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo)
	{
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		if (service == null || ColliderDetailSocketTS == null || ColliderDetailSocketTS.GetFireColliderList() == null)
		{
			return false;
		}
		List<Collider> fireColliderList = ColliderDetailSocketTS.GetFireColliderList();
		if (fireColliderList.Count == 0)
		{
			if (AvatarLoaderLogicSocket.AvatarMesh != null)
			{
				_ = AvatarLoaderLogicSocket.AvatarMesh.name;
			}
			return false;
		}
		if (!(service is UnityPhysicsService unityPhysicsService))
		{
			return false;
		}
		return unityPhysicsService.SingleLineCheckDetailNoPhysics(fireColliderList, ColliderDetailSocketTS.GetFireColliderResolvers(), world, detailEntityID, startTrace, direction, distance, traceFlag, ref impactInfo);
	}

	public override bool MultiLineCheckDetails(World world, uint detailEntityID, CSnap.Math.float3 startTrace, CSnap.Math.float3 direction, float distance, int traceFlag, ref List<ImpactInfo> impactList)
	{
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		if (service == null || ColliderDetailSocketTS == null || ColliderDetailSocketTS.GetFireColliderList() == null)
		{
			return false;
		}
		List<Collider> fireColliderList = ColliderDetailSocketTS.GetFireColliderList();
		if (fireColliderList.Count == 0)
		{
			if (AvatarLoaderLogicSocket.AvatarMesh != null)
			{
				_ = AvatarLoaderLogicSocket.AvatarMesh.name;
			}
			return false;
		}
		if (!(service is UnityPhysicsService unityPhysicsService))
		{
			return false;
		}
		return unityPhysicsService.MultiLineCheckDetailNoPhysics(fireColliderList, ColliderDetailSocketTS.GetFireColliderResolvers(), world, detailEntityID, startTrace, direction, distance, traceFlag, ref impactList);
	}

	protected void InitColliderDetail()
	{
		if ((bool)logicRoot)
		{
			CapsuleCollider component = logicRoot.GetComponent<CapsuleCollider>();
			if ((bool)component)
			{
				Height = component.height;
				Radius = component.radius;
			}
		}
	}

	public float GetHeight()
	{
		return Height;
	}

	public float GetRadius()
	{
		return Radius;
	}

	public void ResetCPURasterState()
	{
		_depthTestResult = true;
		if (AvatarLoaderLogicSocket != null && AvatarLoaderLogicSocket.LoadComplete)
		{
			AvatarLoaderLogicSocket.SetAllRendererForceRenderingOff(value: false);
		}
		if (m_WeaponLoaderLogicSocket != null && m_WeaponLoaderLogicSocket.LoadComplete)
		{
			m_WeaponLoaderLogicSocket.SetAllRendererForceRenderingOff(value: false);
		}
	}

	private void DecorationOnKilled()
	{
		if (!(decorationSocket == null) && decorationSocket.LoadComplete)
		{
			decorationSocket.OnKilled();
		}
	}

	private void DecorationOnRespawn()
	{
		if (!(decorationSocket == null) && decorationSocket.LoadComplete)
		{
			decorationSocket.OnRespawn();
		}
	}

	public void SetKccTickable(bool tickable)
	{
		if (IsKccTickable != tickable)
		{
			IsKccTickable = tickable;
		}
		kinematicCharacterMotor.SetKccMotorTickable(tickable);
	}

	private void InitKCCPosAndRot()
	{
		if (kinematicCharacterMotor != null)
		{
			CSnap.Math.float3 logicPosition = OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			PlayerAimViewComponent playerAimViewComponent = OwnerEntity?.GetComponent<PlayerAimViewComponent, Game>();
			Quaternion rotation = ((playerAimViewComponent == null) ? Quaternion.identity : Quaternion.Euler(0f, playerAimViewComponent.LogicAimRotation.y, 0f));
			kinematicCharacterMotor.SetPositionAndRotation(CSnap.Core.MathAdapter.ToVector3(logicPosition), rotation);
			kinematicCharacterMotor.BaseVelocity = Vector3.zero;
		}
	}

	public override void SetCharacterKccEnable(bool isEnable, uint delayFrame = 0u)
	{
		if (delayFrame == 0)
		{
			SetEnable(isEnable);
			_ = waitingSetEnableStateFrame;
		}
		else
		{
			waitingSetEnableState = isEnable;
			waitingSetEnableStateFrame = World.CommandFrame + delayFrame;
		}
	}

	public override void ForceSetKccPosition(CSnap.Math.float3 _pos)
	{
		kinematicCharacterMotor?.SetPosition(CSnap.Core.MathAdapter.ToVector3(_pos));
		TryRecoverPenetration();
	}

	private void CheckResetDelayKccOver()
	{
		if (waitingSetEnableStateFrame != 0 && World.CommandFrame >= waitingSetEnableStateFrame)
		{
			if (kinematicCharacterMotor.enabled != waitingSetEnableState)
			{
				SetEnable(waitingSetEnableState);
			}
			waitingSetEnableStateFrame = 0u;
			RoleAvatarStateComponent roleAvatarStateComponent = OwnerEntity?.GetComponent<RoleAvatarStateComponent, Game>();
			if (roleAvatarStateComponent != null)
			{
				roleAvatarStateComponent.KccChangedForSnapShotFrame = 0u;
				roleAvatarStateComponent.KccWaitForSnapShotFrameOver = 0u;
			}
		}
	}

	public override void SetMovementSolveActive(bool enable)
	{
		if ((bool)kinematicCharacterMotor)
		{
			kinematicCharacterMotor.SetMovementCollisionsSolvingActivation(enable);
		}
	}

	public override void TryProbeGround()
	{
		if ((bool)kinematicCharacterMotor)
		{
			Vector3 probingPosition = kinematicCharacterMotor.TransientPosition;
			Quaternion transientRotation = kinematicCharacterMotor.TransientRotation;
			kinematicCharacterMotor.ProbeGround(ref probingPosition, transientRotation, kinematicCharacterMotor.Capsule.radius, ref kinematicCharacterMotor.GroundingStatus);
		}
	}

	public override void SetCapsuleCollisionsActivation(bool enable)
	{
		if (kinematicCharacterMotor != null)
		{
			kinematicCharacterMotor.SetCapsuleCollisionsActivation(enable);
		}
	}

	private void InitKinematicCharacterMotor()
	{
		_ = _kinematicCharacterMotor != null;
		_kinematicCharacterMotor = gameObject.GetComponentInChildren<KinematicCharacterMotor>();
		_ = _kinematicCharacterMotor == null;
	}

	private void ClearKinematicCharacterMotor()
	{
		if (!(_kinematicCharacterMotor == null))
		{
			_kinematicCharacterMotor = null;
		}
	}

	private void InitKinematicCharacterController(bool enabled)
	{
		InitKinematicCharacterMotor();
		if (kinematicCharacterMotor != null)
		{
			if (enabled)
			{
				CSnap.Math.float3 logicPosition = OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
				kinematicCharacterMotor.SetPosition(CSnap.Core.MathAdapter.ToVector3(logicPosition));
				kinematicCharacterMotor.CharacterController = this;
				kinematicCharacterMotor.SetKccMotorTickable(tickable: true);
			}
			kinematicCharacterMotor.enabled = enabled;
		}
		SocketTransformLerpByOnRep socketTransformLerpByOnRep = FindLogicSocket<SocketTransformLerpByOnRep>();
		if (socketTransformLerpByOnRep != null)
		{
			socketTransformLerpByOnRep.ForceSetTransformPositionAction += OnForceSetTransformPosition;
		}
	}

	public override void SetEnable(bool isEnable)
	{
		if (isLocalPlayer)
		{
			if (isEnable)
			{
				InitKCCPosAndRot();
				SetGroundSolvingActivation(active: true);
				SetMovementSolveActive(enable: true);
				SetCapsuleCollisionsActivation(enable: true);
				TryProbeGround();
				TryRecoverPenetration();
			}
			if (kinematicCharacterMotor != null)
			{
				kinematicCharacterMotor.enabled = isEnable;
			}
		}
	}

	private void OnForceSetTransformPosition(Vector3 position)
	{
		if (kinematicCharacterMotor != null)
		{
			kinematicCharacterMotor.SetPosition(position);
			TryRecoverPenetration();
		}
	}

	public override object GetKinematicCharacterMotorState()
	{
		if (kinematicCharacterMotor != null)
		{
			return kinematicCharacterMotor.GetState();
		}
		return null;
	}

	public override void ApplyState(object state, bool bypassInterpolation = true)
	{
		if (kinematicCharacterMotor != null && state is KinematicCharacterMotorState kinematicCharacterMotorState)
		{
			kinematicCharacterMotor.GroundingStatus.CopyFrom(kinematicCharacterMotorState.GroundingStatus);
		}
	}

	public override bool GetIsGrounded()
	{
		if (kinematicCharacterMotor == null)
		{
			return true;
		}
		return kinematicCharacterMotor.GroundingStatus.IsStableOnGround;
	}

	public override CSnap.Math.float3 GetBaseVelocity()
	{
		if (kinematicCharacterMotor == null)
		{
			return CSnap.Math.float3.zero;
		}
		return CSnap.Core.MathAdapter.ToFloat3(kinematicCharacterMotor.BaseVelocity);
	}

	public override CSnap.Math.float3 GetActualVelocity()
	{
		if (kinematicCharacterMotor == null)
		{
			return CSnap.Math.float3.zero;
		}
		return CSnap.Core.MathAdapter.ToFloat3(kinematicCharacterMotor.Velocity);
	}

	public override CSnap.Math.float3 GetActualAdditiveVelocity()
	{
		if (kinematicCharacterMotor == null)
		{
			return CSnap.Math.float3.zero;
		}
		return CSnap.Core.MathAdapter.ToFloat3(kinematicCharacterMotor.AdditiveVelocity);
	}

	public override void GetKccBounds(out CSnap.Math.float3 center, out CSnap.Math.float3 size)
	{
		center = CSnap.Math.float3.zero;
		size = CSnap.Math.float3.zero;
		if (kinematicCharacterMotor != null)
		{
			center = CSnap.Core.MathAdapter.ToFloat3(kinematicCharacterMotor.Capsule.bounds.center);
			size = CSnap.Core.MathAdapter.ToFloat3(kinematicCharacterMotor.Capsule.bounds.size);
		}
	}

	public override void ForceUnGround(float time = 0.1f)
	{
		if (kinematicCharacterMotor != null && kinematicCharacterMotor.enabled)
		{
			kinematicCharacterMotor.ForceUnground(time);
		}
	}

	public override void SetGroundSolvingActivation(bool active)
	{
		if (kinematicCharacterMotor != null)
		{
			kinematicCharacterMotor.SetGroundSolvingActivation(active);
		}
	}

	public override Collider GetGroundCollider()
	{
		if (kinematicCharacterMotor == null)
		{
			return null;
		}
		return kinematicCharacterMotor.GroundingStatus.GroundCollider;
	}

	public void UpdateRotation(ref Quaternion currentRotation, float deltaTime)
	{
		if (IsValidUpdate)
		{
			PlayerAimViewComponent playerAimViewComponent = OwnerEntity?.GetComponent<PlayerAimViewComponent, Game>();
			currentRotation = ((playerAimViewComponent == null) ? Quaternion.identity : Quaternion.Euler(0f, playerAimViewComponent.LogicAimRotation.y, 0f));
		}
	}

	public void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
	{
		if (IsValidUpdate)
		{
			EntityActorUtil.GetPawnVelocity(World, OwnerEntity, ref currentVelocity);
			if (kinematicCharacterMotor.IsDebugMode)
			{
				Log.Publish($"[Gravity][Kcc] UpdateVelocity,curBaseVel{currentVelocity.y}");
			}
		}
	}

	public void UpdateAdditiveVelocity(ref Vector3 additiveVelocity, float deltaTime)
	{
		if (IsValidUpdate)
		{
			additiveVelocity = CSnap.Core.MathAdapter.ToVector3(MoveUtil.GetAdditiveVelocity(OwnerEntity));
			if (kinematicCharacterMotor.IsDebugMode)
			{
				Log.Publish($"[Gravity][Kcc] UpdateVelocity,curAdditiveVel{additiveVelocity.y}");
			}
		}
	}

	public ECollisionType GetCollisionType(Transform colliderTransform)
	{
		return MoveUtil.GetCollisionType(OwnerEntity, colliderTransform);
	}

	public void BeforeCharacterUpdate(float deltaTime)
	{
	}

	public void PostGroundingUpdate(float deltaTime)
	{
	}

	public void AfterCharacterUpdate(float deltaTime)
	{
		if (isLocalPlayer && _lastPenetrationRecoverFrame != Time.frameCount && (_lastPenetrationRecoverFrame < 0 || Time.frameCount - _lastPenetrationRecoverFrame >= _recoverIntervalFrames) && TryRecoverPenetration())
		{
			_lastPenetrationRecoverFrame = Time.frameCount;
		}
	}

	public bool IsColliderValidForCollisions(Collider coll)
	{
		Entity entityByCollider = EntityActorUtil.GetEntityByCollider(coll, onlyGetPlayerOrMonster: true);
		bool result = MoveUtil.CheckIsColliderValidForCollisions(World, OwnerEntity, kinematicCharacterMotor.Capsule, coll, entityByCollider);
		if (kinematicCharacterMotor.IsDebugMode)
		{
		}
		return result;
	}

	public void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
		if (EntityActorUtil.ColliderIsVehicle(hitCollider))
		{
			Entity entityByCollider = EntityActorUtil.GetEntityByCollider(hitCollider);
			if (entityByCollider != null)
			{
				MoveUtil.TryAddCarryingEntity(World, entityByCollider, OwnerEntity, CSnap.Core.MathAdapter.ToFloat3(hitPoint));
			}
		}
		else
		{
			CarriedByComponent component = OwnerEntity.GetComponent<CarriedByComponent, Game>();
			if (component != null && component.CarrierEntityID != 0)
			{
				Entity entity = World.GetEntity(component.CarrierEntityID);
				if (entity != null)
				{
					MoveUtil.TryAddCarryingEntity(World, World.GetEntity(component.CarrierEntityID), OwnerEntity, CSnap.Core.MathAdapter.ToFloat3(hitPoint));
				}
			}
		}
		CombatActor?.OnGroundHit(hitCollider, hitNormal, hitPoint, ref hitStabilityReport);
	}

	public void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
	{
		if (kinematicCharacterMotor != null)
		{
			_ = kinematicCharacterMotor.IsDebugMode;
		}
		CombatActor?.OnMovementHit(hitCollider, hitNormal, hitPoint, ref hitStabilityReport);
	}

	public void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
	{
	}

	public void OnDiscreteCollisionDetected(Collider hitCollider)
	{
	}

	private bool TryRecoverPenetration()
	{
		if (kinematicCharacterMotor == null || !kinematicCharacterMotor.enabled)
		{
			return false;
		}
		CapsuleCollider capsule = kinematicCharacterMotor.Capsule;
		if (capsule == null)
		{
			return false;
		}
		if (!_recoverLayerMaskInitialized)
		{
			_recoverLayerMask = 0;
			_recoverLayerMask |= 1 << LayerMask.NameToLayer("GamePlay/Layer_World");
			_recoverLayerMask |= 1 << LayerMask.NameToLayer("GamePlay/Layer_StaticActor");
			_recoverLayerMask |= 1 << LayerMask.NameToLayer("GamePlay/Layer_StaticActor_Breakable");
			_recoverLayerMaskInitialized = true;
		}
		Vector3 vector = capsule.transform.TransformPoint(capsule.center);
		Vector3 vector2;
		if (capsule.direction != 0)
		{
			vector2 = ((capsule.direction == 1) ? capsule.transform.up : capsule.transform.forward);
		}
		else
		{
			vector2 = capsule.transform.right;
		}
		float radius = capsule.radius;
		float num = Mathf.Max(capsule.height, radius * 2f);
		float num2 = Mathf.Max(0f, num * 0.5f - radius);
		Vector3 point = vector + vector2 * num2;
		Vector3 point2 = vector - vector2 * num2;
		int num3 = Physics.OverlapCapsuleNonAlloc(point, point2, radius, _overlapsBuffer, _recoverLayerMask, QueryTriggerInteraction.Ignore);
		bool result = false;
		for (int i = 0; i < 1; i++)
		{
			bool flag = false;
			for (int j = 0; j < num3; j++)
			{
				Collider collider = _overlapsBuffer[j];
				if (!(collider == null) && !(collider == capsule) && IsColliderValidForCollisions(collider) && Physics.ComputePenetration(capsule, capsule.transform.position, capsule.transform.rotation, collider, collider.transform.position, collider.transform.rotation, out var direction, out var distance) && distance > 0f)
				{
					Vector3 position = kinematicCharacterMotor.TransientPosition + direction * (distance + 0.001f);
					kinematicCharacterMotor.SetPosition(position);
					result = true;
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
			Vector3 vector3 = capsule.transform.TransformPoint(capsule.center);
			point = vector3 + vector2 * num2;
			point2 = vector3 - vector2 * num2;
			num3 = Physics.OverlapCapsuleNonAlloc(point, point2, radius, _overlapsBuffer, _recoverLayerMask, QueryTriggerInteraction.Ignore);
		}
		return result;
	}

	private void InitRegisterOnPassiveChange()
	{
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		service.AddListenerCB<PassiveSkillAddMsgArgs>(9013u, OwnerEntity.ID, OnPassiveSkillAdd_VisualEffect);
		service.AddListenerCB<PassiveSkillRemoveMsgArgs>(9008u, OwnerEntity.ID, OnPassiveSkillRemove_VisualEffect);
	}

	public void OnPassiveSkillAdd_VisualEffect(PassiveSkillAddMsgArgs msgArgs)
	{
		if (!msgArgs.IsNew)
		{
			return;
		}
		PassiveSkillBase passiveSkillBase = msgArgs.PassiveSkillBase;
		PassiveSkill cfg = passiveSkillBase.GetCfg();
		if (cfg.SkillShaderEffect != 0)
		{
			if (passiveSkillShaderEffectsDict == null)
			{
				passiveSkillShaderEffectsDict = UnityEngine.Rendering.DictionaryPool<int, FShaderEffectHandle>.Get();
			}
			if (!passiveSkillShaderEffectsDict.ContainsKey(passiveSkillBase.SkillID))
			{
				FShaderEffectHandle value = OuterSetShaderEffect(new FOuterSetShaderEffectData
				{
					AutoRelease = false,
					Delay = 0f,
					Duration = float.MaxValue,
					EffectType = ShaderEffectUtils.GetEffectTypeBySkillPassiveShaderEffect((EPassiveSkillShaderEffectType)cfg.SkillShaderEffect),
					CreateImmediately = true
				});
				passiveSkillShaderEffectsDict.Add(passiveSkillBase.SkillID, value);
			}
		}
	}

	public void OnPassiveSkillRemove_VisualEffect(PassiveSkillRemoveMsgArgs msgArgs)
	{
		PassiveSkillBase passiveSkillBase = msgArgs.PassiveSkillBase;
		if (passiveSkillShaderEffectsDict != null && passiveSkillShaderEffectsDict.TryGetValue(passiveSkillBase.SkillID, out var value))
		{
			AddRemovalShaderEffect(value);
			passiveSkillShaderEffectsDict.Remove(passiveSkillBase.SkillID);
		}
	}

	private void ShutDownPassiveSkillVisualEffectHandler()
	{
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		service.RemoveListenerCB<PassiveSkillAddMsgArgs>(9013u, OwnerEntity.ID, OnPassiveSkillAdd_VisualEffect);
		service.RemoveListenerCB<PassiveSkillRemoveMsgArgs>(9008u, OwnerEntity.ID, OnPassiveSkillRemove_VisualEffect);
		if (passiveSkillShaderEffectsDict == null)
		{
			return;
		}
		foreach (var (_, handle) in passiveSkillShaderEffectsDict)
		{
			AddRemovalShaderEffect(handle);
		}
		passiveSkillShaderEffectsDict.Clear();
		UnityEngine.Rendering.DictionaryPool<int, FShaderEffectHandle>.Release(passiveSkillShaderEffectsDict);
		passiveSkillShaderEffectsDict = null;
	}

	public void InitShaderEffectHolder()
	{
		if (!m_ShaderEffectEnabled)
		{
			if (shaderPendingData == null)
			{
				shaderPendingData = CollectionPool<List<FMaterialLerpSetData>, FMaterialLerpSetData>.Get();
			}
			if (removalData == null)
			{
				removalData = CollectionPool<List<FShaderEffectHandle>, FShaderEffectHandle>.Get();
			}
			if (currentShaderEffectDic == null)
			{
				CollectionPool<Dictionary<FShaderEffectHandle, LerpEffectCtrl>, KeyValuePair<FShaderEffectHandle, LerpEffectCtrl>>.Get(out currentShaderEffectDic);
			}
			m_ShaderEffectEnabled = true;
			World.GetService<IShaderEffectService>("ClientShaderEffectService").RegisterShaderEffectHandler(this);
		}
	}

	public void PendingShaderEffect(FMaterialLerpSetData setData)
	{
		if (!m_ShaderEffectEnabled)
		{
			InitShaderEffectHolder();
		}
		if (setData.createImmediately)
		{
			World.GetService<IShaderEffectService>("ClientShaderEffectService").OnProcessShaderEffectImmediately(this, setData);
		}
		else
		{
			shaderPendingData.Add(setData);
		}
	}

	public List<FMaterialLerpSetData> GetPendingData()
	{
		return shaderPendingData;
	}

	public void ClearPendingData()
	{
		shaderPendingData.Clear();
	}

	public List<FShaderEffectHandle> GetRemovalData()
	{
		return removalData;
	}

	public Dictionary<FShaderEffectHandle, LerpEffectCtrl> GetCurrentShaderEffectDic()
	{
		return currentShaderEffectDic;
	}

	public bool ShaderEffectEnabled()
	{
		return m_ShaderEffectEnabled;
	}

	public FShaderEffectHandle OuterSetShaderEffect(FOuterSetShaderEffectData outerSetData, Material[] materials = null)
	{
		FShaderEffectHandle fShaderEffectHandle = new FShaderEffectHandle
		{
			UniCode = ++m_EffectHandleCounter
		};
		if (materials == null)
		{
			if (_allMaterials == null)
			{
				return default;
			}
			materials = _allMaterials;
		}
		Entity entity = PawnUtil.LocalRoleEntity(World);
		if (entity != null)
		{
			ShaderEffectUtils.SetMaterialIsHostile(materials, TeamUtils.IsHostile(World, OwnerEntity, entity));
		}
		ShaderEffectUtils.SetUberShaderEffect(OwnerEntity, new FMaterialLerpSetData(fShaderEffectHandle, materials, outerSetData.EffectType, outerSetData.CreateImmediately, outerSetData.Delay, outerSetData.Duration, outerSetData.AutoRelease, outerSetData.AnimationCurve));
		return fShaderEffectHandle;
	}

	public FMaterialLerpSetData OuterFMaterialLerpSetData(FOuterSetShaderEffectData outerSetData, Material[] materials = null)
	{
		FShaderEffectHandle inHandle = new FShaderEffectHandle
		{
			UniCode = ++m_EffectHandleCounter
		};
		if (materials == null)
		{
			if (_allMaterials == null)
			{
				return default;
			}
			materials = _allMaterials;
		}
		Entity entity = PawnUtil.LocalRoleEntity(World);
		if (entity != null)
		{
			ShaderEffectUtils.SetMaterialIsHostile(materials, TeamUtils.IsHostile(World, OwnerEntity, entity));
		}
		return new FMaterialLerpSetData(inHandle, materials, outerSetData.EffectType, outerSetData.CreateImmediately, outerSetData.Delay, outerSetData.Duration, outerSetData.AutoRelease, outerSetData.AnimationCurve);
	}

	public void AddRemovalShaderEffect(FShaderEffectHandle handle)
	{
		removalData.Add(handle);
	}

	public uint GetOwner()
	{
		return AttackAbleEntity.ID;
	}

	public void ShutdownShaderEffectHolder()
	{
		m_ShaderEffectEnabled = false;
		World.GetService<IShaderEffectService>("ClientShaderEffectService").UnRegisterShaderEffectHandler(this);
		if (shaderPendingData != null)
		{
			shaderPendingData.Clear();
			CollectionPool<List<FMaterialLerpSetData>, FMaterialLerpSetData>.Release(shaderPendingData);
		}
		shaderPendingData = null;
		foreach (KeyValuePair<FShaderEffectHandle, LerpEffectCtrl> item in currentShaderEffectDic)
		{
			item.Value.Reset();
		}
		RemoveHolderShaderEffectDelegate = null;
		currentShaderEffectDic.Clear();
		removalData.Clear();
		_decorationMaterials = null;
		_roleAndWeaponMaterials = null;
		_allMaterials = null;
	}

	public uint OuterSetShaderEffectAbility(TimelineShaderEffectDurationEventParam param)
	{
		FOuterSetShaderEffectData outerSetData = new FOuterSetShaderEffectData
		{
			EffectType = (EffectType)param.EffectType,
			Delay = param.Delay,
			Duration = param.Duration,
			ReleaseWhenEventEnd = param.ReleaseWhenEventEnd,
			AutoRelease = param.AutoRelease,
			CreateImmediately = param.CreateImmediately,
			AnimationCurve = param.AnimationCurve
		};
		return OuterSetShaderEffect(outerSetData).UniCode;
	}

	public void AddRemovalShaderEffectAbility(uint effectHandleID)
	{
		AddRemovalShaderEffect(new FShaderEffectHandle
		{
			UniCode = effectHandleID
		});
	}

	public void TryInitDefaultMeshMaterials()
	{
		if (m_avatarLoaderLogicSocket == null || !m_avatarLoaderLogicSocket.LoadComplete || m_WeaponLoaderLogicSocket == null || !m_WeaponLoaderLogicSocket.LoadComplete || decorationSocket == null || !decorationSocket.LoadComplete)
		{
			return;
		}
		Material[] avatarMaterialArray = m_avatarLoaderLogicSocket.AvatarMaterialArray;
		Material[] meshMaterialArray = m_WeaponLoaderLogicSocket.MeshMaterialArray;
		Material[] array = decorationSocket.GetDecorationsMaterials().ToArray();
		_decorationMaterials = new Material[array.Length];
		_roleAndWeaponMaterials = new Material[avatarMaterialArray.Length + meshMaterialArray.Length];
		Array.Copy(array, _decorationMaterials, array.Length);
		Material[] array2 = new Material[avatarMaterialArray.Length + meshMaterialArray.Length + array.Length];
		Array.Copy(avatarMaterialArray, array2, avatarMaterialArray.Length);
		Array.Copy(meshMaterialArray, 0, array2, avatarMaterialArray.Length, meshMaterialArray.Length);
		Array.Copy(array2, 0, _roleAndWeaponMaterials, 0, avatarMaterialArray.Length + meshMaterialArray.Length);
		Array.Copy(array, 0, array2, avatarMaterialArray.Length + meshMaterialArray.Length, array.Length);
		List<Material> list = new List<Material>();
		Material[] array3 = avatarMaterialArray;
		foreach (Material material in array3)
		{
			foreach (string clothBrokenMaterialName in clothBrokenMaterialNameList)
			{
				if (material.name.Contains(clothBrokenMaterialName))
				{
					list.Add(material);
					break;
				}
			}
		}
		_clothBrokenMaterials = list.ToArray();
		_allMaterials = array2;
		AfterInitDefaultMeshMaterials();
	}

	public bool TryGetSocketPosition(string socketName, out CSnap.Math.float3 position, bool debugError = true)
	{
		position = CSnap.Math.float3.zero;
		if (null == AvatarLoaderLogicSocket)
		{
			return false;
		}
		Transform transform = AvatarLoaderLogicSocket.FindTransformFromAvatarMesh(socketName, 0, debugError);
		if (null == transform)
		{
			return false;
		}
		position = CSnap.Core.MathAdapter.ToFloat3(transform.position);
		return true;
	}

	public bool TryGetSocketRotation(string socketName, out CSnap.Math.quaternion rot)
	{
		rot = CSnap.Math.quaternion.identity;
		if (null == AvatarLoaderLogicSocket)
		{
			return false;
		}
		Transform transform = AvatarLoaderLogicSocket.FindTransformFromAvatarMesh(socketName);
		if (null == transform)
		{
			return false;
		}
		rot = CSnap.Core.MathAdapter.ToQuaternion(transform.rotation);
		return true;
	}

	public void RegisterLockSocket(string socketName, string socketNameB)
	{
		Transform transform = AvatarLoaderLogicSocket.FindTransformFromAvatarMesh(socketName);
		Transform transform2 = AvatarLoaderLogicSocket.FindTransformFromAvatarMesh(socketNameB);
		if (null == transform || null == transform2)
		{
			return;
		}
		AutoAimLockTransformComponent singletonComponent = AvatarLoaderLogicSocket.World.GetSingletonComponent<AutoAimLockTransformComponent>();
		if (singletonComponent != null)
		{
			singletonComponent.CurrentLockSocketA = transform;
			singletonComponent.CurrentLockSocketB = transform2;
			singletonComponent.LockType = LockType.Role;
		}
		singletonComponent.SortPoints.Clear();
		singletonComponent.SortTransforms.Clear();
		for (int i = 1; i < 8; i++)
		{
			EAutoAimPoint eAutoAimPoint = (EAutoAimPoint)i;
			string socketName2 = EAutoAimPoint2String(eAutoAimPoint);
			Transform transform3 = AvatarLoaderLogicSocket.FindTransformFromAvatarMesh(socketName2);
			if (transform3 != null)
			{
				singletonComponent.SortPoints.Add(eAutoAimPoint);
				singletonComponent.SortTransforms.Add(transform3);
			}
		}
	}

	private string EAutoAimPoint2String(EAutoAimPoint autoAimPoint)
	{
		return autoAimPoint switch
		{
			EAutoAimPoint.DefaultCenter => "AimCenter", 
			EAutoAimPoint.PointA => "AutoAimA", 
			EAutoAimPoint.PointB => "AutoAimB", 
			EAutoAimPoint.PointC => "AutoAimC", 
			EAutoAimPoint.PointD => "AutoAimD", 
			EAutoAimPoint.PointE => "AutoAimE", 
			EAutoAimPoint.PointF => "AutoAimF", 
			EAutoAimPoint.PointG => "AutoAimG", 
			EAutoAimPoint.PointH => "AutoAimH", 
			_ => "AimCenter", 
		};
	}

	private void InitVFXManager()
	{
		_vfxAttachHelper.Init(World, OwnerEntity, this, AvatarLoaderLogicSocket);
		if (AvatarLoaderLogicSocket != null && !AvatarLoaderLogicSocket.LoadComplete)
		{
			RolePawnAvatarLoaderLogicSocket avatarLoaderLogicSocket = AvatarLoaderLogicSocket;
			avatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(avatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(DelayAttachEffect));
		}
		if (AvatarLoaderLogicSocket != null)
		{
			RolePawnAvatarLoaderLogicSocket avatarLoaderLogicSocket2 = AvatarLoaderLogicSocket;
			avatarLoaderLogicSocket2.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(avatarLoaderLogicSocket2.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(OnAvatarMeshLoadComplete));
		}
		ComponentEventHandler.RegisterComponentModifyEvent(ComponentIndex<Game, RoleAvatarStateComponent>.value, OnRoleAvatarStateComponentModified);
		ComponentEventHandler.RegisterComponentAddEvent(ComponentIndex<Game, MovementFSMComponent>.value, OnMovementFSMComponentAdd);
		ComponentEventHandler.RegisterComponentModifyEvent(ComponentIndex<Game, MovementFSMComponent>.value, OnMovementFSMComponentModified);
		ComponentEventHandler.RegisterComponentModifyEvent(ComponentIndex<Game, RoleVFXControllerComponent>.value, OnRoleVFXControllerComponentModified);
		World.GetService<IMessageSystem>("MessageService")?.AddListenerCB<uint, uint>(8100u, OnMainControlCameraChanged);
		InitAnimCurveData();
		TryInitDefaultMeshMaterials();
	}

	private void ShutDownVFXManager()
	{
		ComponentEventHandlerForShutDown.UnRegisterComponentModifyEvent(ComponentIndex<Game, RoleAvatarStateComponent>.value, OnRoleAvatarStateComponentModified);
		ComponentEventHandlerForShutDown.UnRegisterComponentAddEvent(ComponentIndex<Game, MovementFSMComponent>.value, OnMovementFSMComponentAdd);
		ComponentEventHandlerForShutDown.UnRegisterComponentModifyEvent(ComponentIndex<Game, MovementFSMComponent>.value, OnMovementFSMComponentModified);
		ComponentEventHandlerForShutDown.UnRegisterComponentModifyEvent(ComponentIndex<Game, RoleVFXControllerComponent>.value, OnRoleVFXControllerComponentModified);
		World.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<uint, uint>(8100u, OnMainControlCameraChanged);
		_vfxAttachHelper.ShutDown();
		StopRoleAlphaVFX();
		StopClothBrokenVFX();
		StopGallopVFX();
		StopPermanentVFX();
		StopTrailingVFX();
	}

	private void OnAvatarMeshLoadComplete(AssetLogicLoader loader)
	{
		RolePawnAvatarLoaderLogicSocket avatarLoaderLogicSocket = AvatarLoaderLogicSocket;
		avatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Remove(avatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(OnAvatarMeshLoadComplete));
		_ = AvatarLoaderLogicSocket.AvatarRenderArray;
		TryInitDefaultMeshMaterials();
		PlayPermanentVFX();
	}

	private void OnMovementFSMComponentAdd(Entity entity, CSnap.Core.BaseComponent data)
	{
		OnMovementFSMComponentModified(entity, data);
	}

	private void OnMovementFSMComponentModified(Entity entity, CSnap.Core.BaseComponent data)
	{
		if (!(data is MovementFSMComponent movementFSMComponent))
		{
			return;
		}
		if (movementFSMComponent.MoveState != EMoveState.Walk || movementFSMComponent.SubMoveState != ESubMoveState.Walk_Gallop)
		{
			if (gallopVFX >= 0)
			{
				StopGallopVFX();
			}
		}
		else
		{
			if (gallopVFX < 0)
			{
				PlayGallopVFX();
			}
			if (movementFSMComponent.LastMoveState == 1)
			{
				PlaySpeedyTrailingVFX();
			}
		}
		_ = isDebugMode;
		movementFSMComponent.LastMoveState = (byte)movementFSMComponent.MoveState;
	}

	public override long AttachEffectTo(VFXBaseSpawnParam attachVFXInfo)
	{
		return _vfxAttachHelper.AttachEffectTo(attachVFXInfo);
	}

	private void DelayAttachEffect(AssetLogicLoader logicLoader)
	{
		RolePawnAvatarLoaderLogicSocket avatarLoaderLogicSocket = AvatarLoaderLogicSocket;
		avatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Remove(avatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(DelayAttachEffect));
		_vfxAttachHelper.DelayAttachEffect();
	}

	public override long PlayHitEffect(VFXBaseSpawnParam info)
	{
		return _vfxAttachHelper.AttachEffectTo(info);
	}

	private void AfterInitDefaultMeshMaterials()
	{
		InitRegisterBdChange();
		InitRegisterOnPassiveChange();
		InitRoleAlpha();
		InitClothBrokenHandle();
		ShowCampOutLineEffect();
		CheckShouldSpawnNormalTrailingVFX();
	}

	public void ShowCampOutLineEffect()
	{
		if (!GameModeUtils.IsPVPMode(World))
		{
			return;
		}
		float num = ((!TeamUtils.IsLocalTeamMate(World, OwnerEntity)) ? 1 : 0);
		if (num != 0f)
		{
			FOuterSetShaderEffectData outerSetData = new FOuterSetShaderEffectData
			{
				EffectType = EffectType.CampOutline
			};
			FMaterialLerpSetData setData = OuterFMaterialLerpSetData(outerSetData);
			World.GetService<IShaderEffectService>("ClientShaderEffectService").OnProcessShaderEffectImmediately(this, setData);
			if (currentShaderEffectDic.TryGetValue(setData.handle, out var value) && value is StaticEffectCtrl staticEffectCtrl)
			{
				staticEffectCtrl.SetLerpValue(num);
			}
		}
	}

	private void InitRoleAlpha()
	{
		if (!alphaEffectHandler.HasValue)
		{
			FOuterSetShaderEffectData outerSetData = new FOuterSetShaderEffectData
			{
				EffectType = EffectType.DitherAlpha,
				CreateImmediately = true
			};
			alphaEffectHandler = OuterSetShaderEffect(outerSetData);
			RoleVFXControllerComponent component = OwnerEntity.GetComponent<RoleVFXControllerComponent, Game>();
			if (component != null)
			{
				SetStaticEffectVFX(alphaEffectHandler.Value, component.TargetRoleAlpha);
				component.CurrentRoleAlpha = component.TargetRoleAlpha;
			}
		}
	}

	private void StopRoleAlphaVFX()
	{
		if (alphaEffectHandler.HasValue)
		{
			AddRemovalShaderEffect(alphaEffectHandler.Value);
			alphaEffectHandler = null;
		}
	}

	private void StopClothBrokenVFX()
	{
		if (_clothBrokenHandle.HasValue)
		{
			AddRemovalShaderEffect(_clothBrokenHandle.Value);
			_clothBrokenHandle = null;
		}
	}

	private void InitAnimCurveData()
	{
		RoleVFXControllerComponent component = OwnerEntity.GetComponent<RoleVFXControllerComponent, Game>();
		CommonRoleAnimCurve.FillAllAnimCurve(component.AnimationCurveMap);
		PbConfigService service = World.GetService<PbConfigService>(EServiceType.PbConfig);
		int num = 0;
		RoleAndWeaponSkinComponent component2 = OwnerEntity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component2 != null && component2.RoleSkin != null)
		{
			num = component2.RoleSkin.AvatarId;
		}
		else
		{
			RoleAvatarInfoComponent component3 = OwnerEntity.GetComponent<RoleAvatarInfoComponent>();
			num = service.GetTables().TbRoleBase.Get((int)component3.m_PlayerRoleId).AvatarId;
		}
		RoleAvatarConfig roleAvatarConfig = service.GetTables().TbRoleAvatar.Get(num);
		if (roleAvatarConfig != null && !(roleAvatarConfig.AnimCurve == ""))
		{
			AssetFacade4Battle.LoadAsset<SO_AnimCurve>(roleAvatarConfig.AnimCurve).FillAllAnimCurve(component.AnimationCurveMap);
			component.TrailingEffectAngleLimit = TrailingEffectAngleLimit;
		}
	}

	public void SetVFXAnimValue(EAnimCurveType targetType, float targetValue)
	{
		if ((uint)(targetType - 1) <= 1u && _clothBrokenHandle.HasValue && _clothBrokenMaterials != null)
		{
			SetStaticEffectVFX(_clothBrokenHandle.Value, targetValue);
			CheckLodGroupController(targetValue);
		}
	}

	private void CheckLodGroupController(float targetValue)
	{
		if (Mathf.Approximately(targetValue, 1f))
		{
			if (_roleLodGroupController != null && _roleLodGroupController.currentLODType != ELODType.ClothBroken)
			{
				_roleLodGroupController.SwitchLOD(ELODType.ClothBroken);
			}
		}
		else if (_roleLodGroupController != null && _roleLodGroupController.currentLODType != ELODType.Normal)
		{
			_roleLodGroupController.SwitchLOD(ELODType.Normal);
		}
	}

	private void OnMainControlCameraChanged(uint oldEntityId, uint newEntityId)
	{
		if (OwnerEntity == null)
		{
			return;
		}
		MagicaBoneClothLogicSocket magicaBoneClothLogicSocket = FindLogicSocket<MagicaBoneClothLogicSocket>();
		if (magicaBoneClothLogicSocket != null)
		{
			magicaBoneClothLogicSocket.OnCameraOwnerChanged(oldEntityId, newEntityId);
		}
		if (OwnerEntity.ID == oldEntityId || OwnerEntity.ID == newEntityId)
		{
			if (alphaEffectHandler.HasValue)
			{
				SetStaticEffectVFX(alphaEffectHandler.Value, 1f);
			}
			if (AvatarLoaderLogicSocket != null)
			{
				AvatarLoaderLogicSocket.CheckLODByCameraOwnerEntity();
			}
			if (m_WeaponLoaderLogicSocket != null)
			{
				m_WeaponLoaderLogicSocket.CheckLODByCameraOwnerEntity(OwnerEntity);
			}
		}
		CheckTrailingVFXOnCameraOwnerChanged(oldEntityId, newEntityId);
	}

	private void CheckTrailingVFXOnCameraOwnerChanged(uint oldEntityId, uint newEntityId)
	{
		Entity entity = World.GetEntity(oldEntityId);
		Entity entity2 = World.GetEntity(newEntityId);
		if ((entity == null || entity2 == null || !TeamUtils.IsTeamMate(entity, entity2)) && newEntityId != 0)
		{
			if (AvatarLoaderLogicSocket != null && !AvatarLoaderLogicSocket.LoadComplete)
			{
				RolePawnAvatarLoaderLogicSocket avatarLoaderLogicSocket = AvatarLoaderLogicSocket;
				avatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(avatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(TrailingVFXOnLoadComplete));
			}
			else
			{
				CheckShouldSpawnNormalTrailingVFX();
			}
		}
	}

	private void TrailingVFXOnLoadComplete(AssetLogicLoader loader)
	{
		if (AvatarLoaderLogicSocket != null)
		{
			RolePawnAvatarLoaderLogicSocket avatarLoaderLogicSocket = AvatarLoaderLogicSocket;
			avatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Remove(avatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(TrailingVFXOnLoadComplete));
		}
		CheckShouldSpawnNormalTrailingVFX();
	}

	private void OnRoleVFXControllerComponentModified(Entity entity, CSnap.Core.BaseComponent data)
	{
		if (!(data is RoleVFXControllerComponent roleVFXControllerComponent))
		{
			return;
		}
		if (alphaEffectHandler.HasValue && !Mathf.Approximately(roleVFXControllerComponent.CurrentRoleAlpha, roleVFXControllerComponent.TargetRoleAlpha))
		{
			SetStaticEffectVFX(alphaEffectHandler.Value, roleVFXControllerComponent.TargetRoleAlpha);
			roleVFXControllerComponent.CurrentRoleAlpha = roleVFXControllerComponent.TargetRoleAlpha;
		}
		if (roleVFXControllerComponent.TargetTrailingVFXState == roleVFXControllerComponent.CurrentTrailingVFXState)
		{
			return;
		}
		bool flag = roleVFXControllerComponent.TargetTrailingVFXState == TrailingVFXState.Play;
		foreach (long trailingVFX in trailingVFXList)
		{
			if (trailingVFX > 0)
			{
				IVFX vFX = VFXUtils.GetVFX(World, trailingVFX);
				if (vFX != null)
				{
					vFX.SetEmissionParam(flag ? 1 : 0);
					vFX.SetTrailRenderer(flag);
				}
			}
		}
		roleVFXControllerComponent.CurrentTrailingVFXState = roleVFXControllerComponent.TargetTrailingVFXState;
	}

	private void SetStaticEffectVFX(FShaderEffectHandle shaderEffect, float targetLerpValue)
	{
		currentShaderEffectDic.TryGetValue(shaderEffect, out var value);
		if (value is StaticEffectCtrl staticEffectCtrl)
		{
			staticEffectCtrl.SetLerpValue(targetLerpValue);
		}
	}

	private void PlayEntranceVFX()
	{
		OwnerEntity.IsAutonomousEntity(World);
	}

	private void PlayPermanentVFX()
	{
		RoleAvatarConfig roleAvatarConfig = GetRoleAvatarConfig();
		if (roleAvatarConfig != null)
		{
			int num = (OwnerEntity.IsAutonomousEntity(World) ? roleAvatarConfig.PermanentVFXAsset1P : roleAvatarConfig.PermanentVFXAsset3P);
			if (num != 0)
			{
				string permanentVFXSocket = roleAvatarConfig.PermanentVFXSocket;
				VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
				oneObject.VFXTypeId = 0u;
				oneObject.VFXIndexId = num;
				oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = OwnerEntity.ID);
				oneObject.SocketName = permanentVFXSocket;
				permanentVFX = AttachEffectTo(oneObject);
			}
		}
	}

	private void CheckShouldSpawnNormalTrailingVFX()
	{
		if (!OwnerEntity.IsAutonomousEntity(World) && !TeamUtils.IsLocalTeamMate(World, OwnerEntity))
		{
			StopTrailingVFX();
		}
		else
		{
			PlayNormalTrailingVFX();
		}
	}

	private void PlayNormalTrailingVFX()
	{
		if (trailingVFXInit)
		{
			return;
		}
		AvatarTrailingEffect trailingConfig = GetTrailingConfig();
		if (trailingConfig != null && trailingConfig.EffectId.Count == trailingConfig.EffectSocket.Count)
		{
			TBVFXConfig tBVFXConfig = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBVFXConfig;
			for (int i = 0; i < trailingConfig.EffectId.Count; i++)
			{
				int vfxIndex = trailingConfig.EffectId.get_Item(i);
				string socketName = trailingConfig.EffectSocket.get_Item(i);
				long item = TryAttachVFX(vfxIndex, socketName, tBVFXConfig);
				trailingVFXList.Add(item);
			}
			trailingVFXInit = true;
		}
	}

	private void PlaySpeedyTrailingVFX()
	{
		AvatarTrailingEffect trailingConfig = GetTrailingConfig();
		if (trailingConfig != null)
		{
			int speedyEffectId = trailingConfig.SpeedyEffectId;
			string speedyEffectSocket = trailingConfig.SpeedyEffectSocket;
			TryAttachVFX(speedyEffectId, speedyEffectSocket);
		}
	}

	private long TryAttachVFX(int vfxIndex, string socketName = "", TBVFXConfig tbVfxConfig = null)
	{
		if (vfxIndex == 0)
		{
			return -1L;
		}
		if (tbVfxConfig == null)
		{
			tbVfxConfig = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBVFXConfig;
		}
		TBVFXBean tBVFXBean = tbVfxConfig.Get(vfxIndex);
		if (tBVFXBean == null)
		{
			return -1L;
		}
		if (!AssetCtrl.CanLoadTemp(tBVFXBean.AssetName))
		{
			return -1L;
		}
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXTypeId = 0u;
		oneObject.VFXIndexId = vfxIndex;
		oneObject.SocketName = socketName;
		oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = OwnerEntity.ID);
		return AttachEffectTo(oneObject);
	}

	private void StopPermanentVFX()
	{
		if (permanentVFX >= 0)
		{
			VFXUtils.DeSpawnVFX(World, permanentVFX);
			permanentVFX = -1L;
		}
	}

	private void StopTrailingVFX()
	{
		if (trailingVFXInit)
		{
			for (int num = trailingVFXList.Count - 1; num >= 0; num--)
			{
				VFXUtils.DeSpawnVFX(World, trailingVFXList.get_Item(num));
				trailingVFXList.RemoveAt(num);
			}
			trailingVFXInit = false;
		}
	}

	private AvatarTrailingEffect GetTrailingConfig()
	{
		RoleAndWeaponSkinComponent component = OwnerEntity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component == null || component.TrailingEffectId <= 0)
		{
			return null;
		}
		return World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAvatarTrailingEffect.Get(component.TrailingEffectId);
	}

	private RoleAvatarConfig GetRoleAvatarConfig()
	{
		RoleAndWeaponSkinComponent component = OwnerEntity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component == null || component.RoleSkin == null)
		{
			return null;
		}
		return World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbRoleAvatar.Get(component.RoleSkin.AvatarId);
	}

	private void PlayGallopVFX()
	{
		RoleAvatarConfig roleAvatarConfig = GetRoleAvatarConfig();
		if (roleAvatarConfig != null)
		{
			int num = (OwnerEntity.IsAutonomousEntity(World) ? roleAvatarConfig.GallopVFXAsset1P : roleAvatarConfig.GallopVFXAsset3P);
			if (num != 0)
			{
				string gallopVFXSocket = roleAvatarConfig.GallopVFXSocket;
				VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
				oneObject.VFXTypeId = 0u;
				oneObject.VFXIndexId = num;
				oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = OwnerEntity.ID);
				oneObject.SocketName = gallopVFXSocket;
				gallopVFX = AttachEffectTo(oneObject);
			}
		}
	}

	private void StopGallopVFX()
	{
		if (gallopVFX >= 0)
		{
			VFXUtils.DeSpawnVFX(World, gallopVFX);
			gallopVFX = -1L;
		}
	}

	private void InitClothBrokenHandle()
	{
		if (_clothBrokenHandle.HasValue || _clothBrokenMaterials == null)
		{
			return;
		}
		RoleAndWeaponSkinComponent component = OwnerEntity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component == null || component.RoleSkin == null)
		{
			return;
		}
		List<int> specialForm = component.RoleSkin.SpecialForm;
		if (specialForm != null && specialForm.Count != 0)
		{
			FOuterSetShaderEffectData outerSetData = new FOuterSetShaderEffectData
			{
				EffectType = EffectType.ClothBroken,
				CreateImmediately = true,
				AutoRelease = false
			};
			_clothBrokenHandle = OuterSetShaderEffect(outerSetData, _clothBrokenMaterials);
			RoleAvatarStateComponent component2 = OwnerEntity.GetComponent<RoleAvatarStateComponent, Game>();
			if (component2 != null)
			{
				byte modelState = component2.ModelState;
				SetStaticEffectVFX(_clothBrokenHandle.Value, (int)modelState);
				CheckLodGroupController((int)modelState);
			}
		}
	}

	private void OnRoleAvatarStateComponentModified(Entity e, CSnap.Core.BaseComponent data)
	{
		if (data is RoleAvatarStateComponent { WeaponModelState: var weaponModelState, LastWeaponModelState: var lastWeaponModelState } roleAvatarStateComponent)
		{
			if (weaponModelState != lastWeaponModelState)
			{
				roleAvatarStateComponent.LastWeaponModelState = roleAvatarStateComponent.WeaponModelState;
				OnWeaponModelStateChange(lastWeaponModelState, weaponModelState);
			}
			byte modelState = roleAvatarStateComponent.ModelState;
			byte lastModelState = roleAvatarStateComponent.LastModelState;
			if (modelState != lastModelState)
			{
				roleAvatarStateComponent.LastModelState = roleAvatarStateComponent.ModelState;
				OnModelStateChange(lastModelState, modelState);
			}
		}
	}

	private void OnWeaponModelStateChange(byte oldValue, byte newValue)
	{
		if (oldValue == newValue || !(m_WeaponLoaderLogicSocket != null))
		{
			return;
		}
		bool flag = newValue == 0;
		foreach (GameObject avatarMesh in m_WeaponLoaderLogicSocket.AvatarMeshes)
		{
			avatarMesh.SetActive(flag);
		}
		if (flag)
		{
			m_WeaponLoaderLogicSocket.CheckLODByCameraOwnerEntity(OwnerEntity);
		}
	}

	private void OnModelStateChange(byte oldValue, byte newValue)
	{
		if (oldValue == newValue)
		{
			return;
		}
		if (!_clothBrokenHandle.HasValue)
		{
			InitClothBrokenHandle();
		}
		if (!_clothBrokenHandle.HasValue)
		{
			return;
		}
		EAnimCurveType key = EAnimCurveType.None;
		switch ((ERoleModelState)newValue)
		{
		case ERoleModelState.Base:
			key = EAnimCurveType.ExitClothBroken;
			break;
		case ERoleModelState.ClothBroken:
		{
			key = EAnimCurveType.EnterClothBroken;
			RoleAndWeaponSkinComponent component = OwnerEntity.GetComponent<RoleAndWeaponSkinComponent, Game>();
			if (component == null)
			{
				return;
			}
			RoleSkin roleSkin = component.RoleSkin;
			if (roleSkin != null)
			{
				if (roleSkin.VFXBiasPosition == null || roleSkin.VFXBiasPosition.Length != 3)
				{
					return;
				}
				float[] vFXBiasPosition = roleSkin.VFXBiasPosition;
				CSnap.Math.float3 biasPosition = new CSnap.Math.float3(vFXBiasPosition[0], vFXBiasPosition[1], vFXBiasPosition[2]);
				VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
				oneObject.VFXIndexId = roleSkin.SpecialVFX;
				oneObject.Position = GetAvatarPosition();
				oneObject.Rotation = GetRotation();
				oneObject.Scale = new CSnap.Math.float3(1f, 1f, 1f);
				oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = OwnerEntity.ID);
				oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
				{
					Source = EVFXSpawnSource.ClothBroken
				};
				oneObject.SocketName = "Root";
				oneObject.BiasPosition = biasPosition;
				AttachEffectTo(oneObject);
			}
			break;
		}
		}
		RoleVFXControllerComponent component2 = OwnerEntity.GetComponent<RoleVFXControllerComponent, Game>();
		if (component2.AnimationCurveMap.ContainsKey(key))
		{
			ITimeService service = World.GetService<ITimeService>(EServiceType.TimeService);
			if (!component2.VFXPlayingAnimDict.ContainsKey(key))
			{
				VFXPlayAnimInfo vFXPlayAnimInfo = new VFXPlayAnimInfo();
				vFXPlayAnimInfo.CachedCurveDuration = component2.AnimationCurveMap.get_Item(key).GetInitDuration();
				component2.VFXPlayingAnimDict.Add(key, vFXPlayAnimInfo);
			}
			component2.VFXPlayingAnimDict.get_Item(key).EffectStartTime = service.CurrentTime();
		}
	}

	public void AfterPresentationRootUpdate(Vector3 actualVelocity, float deltaTime)
	{
		decorationSocket?.AfterModelRootUpdate(actualVelocity, deltaTime);
	}

	public override void SetVisual(bool value)
	{
		cachedVisualState = value;
		RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
		if (rolePawnAvatarLoaderLogicSocket != null)
		{
			if (rolePawnAvatarLoaderLogicSocket.LoadComplete)
			{
				ViewExtendSetVisual(value);
			}
			else
			{
				rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(ViewExtendOnLoadComplete));
			}
		}
	}

	public void ViewExtendOnLoadComplete(AssetLogicLoader meshLoader)
	{
		RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
		if (rolePawnAvatarLoaderLogicSocket != null)
		{
			rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Remove(rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(ViewExtendOnLoadComplete));
		}
		bool value = cachedVisualState;
		ViewExtendSetVisual(value);
	}

	private void ViewExtendSetVisual(bool value)
	{
		Log.Publish($"[RoleEntityActor]:{OwnerEntity?.ID} Set Visual{value}");
		if (!value)
		{
			PuppetMasterDataSocket?.OnRespawn();
			animationData?.RebindAnimator();
			if (weaponAnimator != null)
			{
				weaponAnimator.Rebind();
			}
		}
		AnimOnSetVisual(value);
		SetEnable(value);
		base.SetVisual(value);
		foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
		{
			actorLogicSocket.SetVisual(value);
			if (actorLogicSocket.Tickabled)
			{
				actorLogicSocket.NetExecute();
			}
		}
		AfterSetVisual(value);
	}

	private void AfterSetVisual(bool value)
	{
		if (value)
		{
			if (m_avatarLoaderLogicSocket != null)
			{
				AvatarLoaderLogicSocket.CheckLODByCameraOwnerEntity();
			}
			if (m_WeaponLoaderLogicSocket != null)
			{
				m_WeaponLoaderLogicSocket.CheckLODByCameraOwnerEntity(OwnerEntity);
			}
			if (m_EquipedWeaponActor is WeaponEntityActor weaponEntityActor)
			{
				weaponEntityActor.AfterRoleVisual();
			}
		}
	}

	public GameObject GetByName(string name = "")
	{
		RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
		if (rolePawnAvatarLoaderLogicSocket == null)
		{
			return null;
		}
		if (!rolePawnAvatarLoaderLogicSocket.LoadComplete)
		{
			return null;
		}
		if (name == "MainMesh")
		{
			return rolePawnAvatarLoaderLogicSocket.AvatarMesh;
		}
		Transform transform = rolePawnAvatarLoaderLogicSocket.FindTransformFromAvatarMesh(name);
		if (!transform)
		{
			return null;
		}
		return transform.gameObject;
	}

	public GameObject GetLogicGameObject()
	{
		if (m_CacheLogicGameObject == null)
		{
			m_CacheLogicGameObject = transform.Find("LogicRoot")?.gameObject;
		}
		return m_CacheLogicGameObject;
	}

	public int GetGameObjectInstanceID()
	{
		GameObject logicGameObject = GetLogicGameObject();
		if (!logicGameObject)
		{
			return 0;
		}
		return logicGameObject.GetInstanceID();
	}

	public Transform GetTransformSocket(string socketName)
	{
		RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
		if (null == rolePawnAvatarLoaderLogicSocket)
		{
			return null;
		}
		if (!rolePawnAvatarLoaderLogicSocket.LoadComplete)
		{
			return null;
		}
		Transform transform = rolePawnAvatarLoaderLogicSocket.FindTransformFromAvatarMesh(socketName);
		if (transform == null && m_WeaponLoaderLogicSocket != null && m_WeaponLoaderLogicSocket.LoadComplete)
		{
			transform = m_WeaponLoaderLogicSocket.FindTransformFromAvatarMesh(socketName);
		}
		return transform;
	}

	public override void SetPosition(CSnap.Math.float3 position)
	{
		if (OwnerEntity == null)
		{
			return;
		}
		if (!OwnerEntity.IsAutonomousEntity(World))
		{
			SocketTransformLerpByOnRep socketTransformLerpByOnRep = FindLogicSocket<SocketTransformLerpByOnRep>();
			if (null != socketTransformLerpByOnRep)
			{
				socketTransformLerpByOnRep.ForceSetPosition(CSnap.Core.MathAdapter.ToUnityVector3(position));
			}
		}
		else if (kinematicCharacterMotor != null)
		{
			kinematicCharacterMotor.SetPosition(CSnap.Core.MathAdapter.ToUnityVector3(position));
		}
		if (presentationRoot != null)
		{
			presentationRoot.position = CSnap.Core.MathAdapter.ToVector3(position);
		}
	}

	public override void SetAvatarPosition(CSnap.Math.float3 position)
	{
		if (presentationRoot != null)
		{
			presentationRoot.position = CSnap.Core.MathAdapter.ToVector3(position);
		}
	}

	public override void SetAvatarRotation(CSnap.Math.quaternion rotation)
	{
		if (presentationRoot != null)
		{
			presentationRoot.rotation = CustomGamePlay.Math.MathAdapter.ToQuaternion(rotation);
		}
	}

	public override void SetRotationEuler(CSnap.Math.float3 rotation)
	{
		if (rotation.x != 0f)
		{
			rotation.x = 0f;
		}
		kinematicCharacterMotor?.SetRotation(CSnap.Core.MathAdapter.ToQuaternion(rotation));
	}

	public override void SetRotation(CSnap.Math.quaternion rotation)
	{
		kinematicCharacterMotor?.SetRotation(CSnap.Core.MathAdapter.ToQuaternion(rotation));
	}

	public override CSnap.Math.float3 GetAvatarPosition()
	{
		if (presentationRoot != null)
		{
			return CSnap.Core.MathAdapter.ToFloat3(presentationRoot.position);
		}
		return GetPosition();
	}

	public override CSnap.Math.float3 GetPosition()
	{
		if (kinematicCharacterMotor == null)
		{
			return CSnap.Math.float3.zero;
		}
		return CSnap.Core.MathAdapter.ToFloat3(kinematicCharacterMotor.Transform.position);
	}

	public override CSnap.Math.float3 GetRotationEuler()
	{
		if (kinematicCharacterMotor == null)
		{
			return CSnap.Math.float3.zero;
		}
		return CSnap.Core.MathAdapter.ToFloat3(kinematicCharacterMotor.Transform.rotation.eulerAngles);
	}

	public override CSnap.Math.quaternion GetRotation()
	{
		if (kinematicCharacterMotor == null)
		{
			return CSnap.Math.quaternion.identity;
		}
		return CSnap.Core.MathAdapter.ToQuaternion(kinematicCharacterMotor.Transform.rotation);
	}

	public HashSet<uint> GetEnemyEntitiesInFrustum()
	{
		return _visibleHostileEntities;
	}

	public void SetEnemyEntitiesInFrustum(HashSet<uint> entities)
	{
		_visibleHostileEntities.UnionWith(entities);
	}

	public void AddEnemyEntitiesInFrustum(uint entityId)
	{
		_visibleHostileEntities.Add(entityId);
	}

	public bool IsMeshLoadComplete()
	{
		if (!FindLogicSocket<RolePawnAvatarLoaderLogicSocket>().LoadComplete)
		{
			return false;
		}
		if (m_WeaponLoaderLogicSocket != null && !m_WeaponLoaderLogicSocket.LoadComplete)
		{
			return false;
		}
		return true;
	}

	protected override void InitVisible()
	{
		base.InitVisible();
		if ((bool)logicRoot)
		{
			m_collider = logicRoot.GetComponent<CapsuleCollider>();
		}
	}

	protected override List<Renderer> GetAllRender()
	{
		if (AvatarLoaderLogicSocket != null && AvatarLoaderLogicSocket.LoadComplete && m_WeaponLoaderLogicSocket != null && m_WeaponLoaderLogicSocket.LoadComplete && (allRenders == null || allRenders.Count == 0))
		{
			if (allRenders == null)
			{
				allRenders = CollectionPool<List<Renderer>, Renderer>.Get();
			}
			if (AvatarLoaderLogicSocket.AvatarRenderArray.Count == 0 || m_WeaponLoaderLogicSocket.MeshAllRenderers.Count == 0)
			{
				SkinnedMeshRenderer[] componentsInChildren = presentationRoot.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
				foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
				{
					if (FilterXRayRender(skinnedMeshRenderer))
					{
						allRenders.Add(skinnedMeshRenderer);
					}
				}
			}
			else
			{
				foreach (Renderer item in AvatarLoaderLogicSocket.AvatarRenderArray)
				{
					if (FilterXRayRender(item))
					{
						allRenders.Add(item);
					}
				}
				foreach (Renderer meshAllRenderer in m_WeaponLoaderLogicSocket.MeshAllRenderers)
				{
					if (FilterXRayRender(meshAllRenderer))
					{
						allRenders.Add(meshAllRenderer);
					}
				}
			}
		}
		return allRenders;
	}

	protected override void ShutDownVisible()
	{
		base.ShutDownVisible();
		if (allRenders != null)
		{
			CollectionPool<List<Renderer>, Renderer>.Release(allRenders);
			allRenders = null;
		}
		m_collider = null;
		_isVisibleStateDirty = false;
	}

	public override bool CheckRenderVisible()
	{
		if (!CullingGroupVisible || !DepthTestResult)
		{
			return false;
		}
		if (m_collider == null)
		{
			return false;
		}
		Bounds bounds = m_collider.bounds;
		Vector3 vector = Vector3.zero;
		Camera camera = null;
		if (CameraUtil.GetCameraEntityActor(World) is CameraEntityActor4Client cameraEntityActor4Client)
		{
			vector = CustomGamePlay.Math.MathAdapter.ToVector3(cameraEntityActor4Client.GetWorldCameraPosition());
			vector.y += 0.2f;
			camera = cameraEntityActor4Client.Camera;
		}
		if (camera == null)
		{
			return false;
		}
		if (RayCheck(vector, bounds.center, UnityLayersUtil.LayerMask_Pawn, out var hitInfo))
		{
			return true;
		}
		Vector3 targetPos = bounds.center + Vector3.up * (Height / 2f - m_LimitY);
		Vector3 targetPos2 = bounds.center - Vector3.up * (Height / 3f - m_LimitY);
		Vector3 normalized = Vector3.Cross(vector - bounds.center, Vector3.up).normalized;
		Vector3 targetPos3 = bounds.center - normalized * (Radius - m_LimitX) + Vector3.up * (Height / 6f);
		Vector3 targetPos4 = bounds.center + normalized * (Radius - m_LimitX) + Vector3.up * (Height / 6f);
		if (RayCheck(vector, targetPos, UnityLayersUtil.LayerMask_Pawn, out hitInfo))
		{
			return true;
		}
		if (RayCheck(vector, targetPos2, UnityLayersUtil.LayerMask_Pawn, out hitInfo))
		{
			return true;
		}
		if (RayCheck(vector, targetPos3, UnityLayersUtil.LayerMask_Pawn, out hitInfo))
		{
			return true;
		}
		if (RayCheck(vector, targetPos4, UnityLayersUtil.LayerMask_Pawn, out hitInfo))
		{
			return true;
		}
		return false;
	}

	protected override bool OnUpdateVisibleState()
	{
		AnimationDataComponent component = OwnerEntity.GetComponent<AnimationDataComponent, Game>();
		if (_curOutlineState != EOutlineState.Disable && _cullingGroupVisible)
		{
			component.isVisible = true;
		}
		else
		{
			component.isVisible = _cullingGroupVisible & DepthTestResult;
		}
		component.distanceLOD = _cullingGroupLOD;
		component.CoverageRatio = CoverageRatio;
		bool flag = false;
		bool flag2 = false;
		bool allRendererForceRenderingOff = !DepthTestResult;
		if (AvatarLoaderLogicSocket != null && AvatarLoaderLogicSocket.LoadComplete)
		{
			flag = true;
			AvatarLoaderLogicSocket.SetAllRendererForceRenderingOff(allRendererForceRenderingOff);
		}
		if (m_WeaponLoaderLogicSocket != null && m_WeaponLoaderLogicSocket.LoadComplete)
		{
			flag2 = true;
			m_WeaponLoaderLogicSocket.SetAllRendererForceRenderingOff(allRendererForceRenderingOff);
		}
		return flag & flag2;
	}

	public override void EquipWeaponActorMesh(World world, IEntityActor weaponActor)
	{
		if (AvatarLoaderLogicSocket == null)
		{
			throw new Exception("PlayerPawnEntityActor4Client want equip weapon mesh ,but not find AvatarLoaderLogic ,do you need avatar loader or not ?");
		}
		m_EquipedWeaponActor = weaponActor;
		if (m_EquipedWeaponActor is WeaponEntityActor weaponEntityActor)
		{
			m_WeaponLoaderLogicSocket = weaponEntityActor.WeaponMeshLoaderLogicSocket;
		}
		if (AvatarLoaderLogicSocket.LoadComplete)
		{
			ProcessWeaponEntityActor((WeaponEntityActor)m_EquipedWeaponActor, isDelay: false);
			return;
		}
		RolePawnAvatarLoaderLogicSocket avatarLoaderLogicSocket = AvatarLoaderLogicSocket;
		avatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(avatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(DelayEquipWeaponActorMeshAfterPlayerAvatarMeshLoadComplete));
	}

	public override void UnEquipWeaponActorMesh(World world, IEntityActor weaponActor)
	{
		WeaponEntityActor weaponEntityActor = weaponActor as WeaponEntityActor;
		if ((bool)weaponEntityActor)
		{
			weaponEntityActor.SetMeshAttachedToSocket(null, null);
		}
	}

	private void DelayEquipWeaponActorMeshAfterPlayerAvatarMeshLoadComplete(AssetLogicLoader meshLoader)
	{
		RolePawnAvatarLoaderLogicSocket avatarLoaderLogicSocket = AvatarLoaderLogicSocket;
		avatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Remove(avatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(DelayEquipWeaponActorMeshAfterPlayerAvatarMeshLoadComplete));
		WeaponEntityActor weaponEntityActor = m_EquipedWeaponActor as WeaponEntityActor;
		if (!(weaponEntityActor == null))
		{
			ProcessWeaponEntityActor(weaponEntityActor, isDelay: true);
		}
	}

	private void ProcessWeaponEntityActor(WeaponEntityActor weaponEntityActor, bool isDelay)
	{
		if (!weaponEntityActor || weaponEntityActor.GetWeaponSkinId() == 0)
		{
			return;
		}
		m_WeaponLoaderLogicSocket.EquipToTargetEntityActor(this, WeaponMeshEquipComplete);
		WeaponMeshLoaderLogicSocket weaponMeshLoaderLogicSocket = weaponEntityActor.WeaponMeshLoaderLogicSocket;
		if (!(weaponMeshLoaderLogicSocket != null))
		{
			return;
		}
		if (weaponMeshLoaderLogicSocket.LoadComplete)
		{
			if (weaponEntityActor.IsInitialized)
			{
				TryInitDefaultMeshMaterials();
				RenderModifyComplete();
				if (m_WeaponLoaderLogicSocket != null)
				{
					m_WeaponLoaderLogicSocket.CheckLODByCameraOwnerEntity(OwnerEntity);
				}
			}
			else
			{
				weaponMeshLoaderLogicSocket.OnWeaponActorInitComplete = (BaseMeshLoader.MeshActorInitedCompleteCallback)Delegate.Combine(weaponMeshLoaderLogicSocket.OnWeaponActorInitComplete, new BaseMeshLoader.MeshActorInitedCompleteCallback(OnWeaponActorInitedComplete));
			}
		}
		else
		{
			weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack = (MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback)Delegate.Combine(weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack, new MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback(OnWeaponLoadComplete));
		}
	}

	public void OnWeaponLoadComplete(List<MeshLoaderContainer> meshLoaderContainers)
	{
		if (m_EquipedWeaponActor is WeaponEntityActor { WeaponMeshLoaderLogicSocket: var weaponMeshLoaderLogicSocket } weaponEntityActor)
		{
			weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack = (MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback)Delegate.Remove(weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack, new MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback(OnWeaponLoadComplete));
			if (!weaponEntityActor.IsInitialized)
			{
				WeaponMeshLoaderLogicSocket weaponMeshLoaderLogicSocket2 = weaponEntityActor.WeaponMeshLoaderLogicSocket;
				weaponMeshLoaderLogicSocket2.OnWeaponActorInitComplete = (BaseMeshLoader.MeshActorInitedCompleteCallback)Delegate.Combine(weaponMeshLoaderLogicSocket2.OnWeaponActorInitComplete, new BaseMeshLoader.MeshActorInitedCompleteCallback(OnWeaponActorInitedComplete));
				return;
			}
		}
		TryInitDefaultMeshMaterials();
		RenderModifyComplete();
		if (m_WeaponLoaderLogicSocket != null)
		{
			m_WeaponLoaderLogicSocket.CheckLODByCameraOwnerEntity(OwnerEntity);
		}
	}

	public void OnWeaponActorInitedComplete()
	{
		_ = m_EquipedWeaponActor;
		if (m_EquipedWeaponActor is WeaponEntityActor { WeaponMeshLoaderLogicSocket: var weaponMeshLoaderLogicSocket })
		{
			weaponMeshLoaderLogicSocket.OnWeaponActorInitComplete = (BaseMeshLoader.MeshActorInitedCompleteCallback)Delegate.Remove(weaponMeshLoaderLogicSocket.OnWeaponActorInitComplete, new BaseMeshLoader.MeshActorInitedCompleteCallback(OnWeaponActorInitedComplete));
		}
		TryInitDefaultMeshMaterials();
		RenderModifyComplete();
		if (m_WeaponLoaderLogicSocket != null)
		{
			m_WeaponLoaderLogicSocket.CheckLODByCameraOwnerEntity(OwnerEntity);
		}
	}

	protected Transform GetRightHandWeaponEquipSocket(string socketName)
	{
		return AvatarLoaderLogicSocket.FindTransformFromAvatarMesh(socketName);
	}

	protected void WeaponMeshEquipComplete(object obj)
	{
		if (m_WeaponLoaderLogicSocket == null || !m_WeaponLoaderLogicSocket.LoadComplete)
		{
			return;
		}
		GameObject gameObject = obj as GameObject;
		if (gameObject != null && gameObject.transform.parent != null)
		{
			bool flag = gameObject.transform.parent.name.Contains("_L");
			gameObject.name = (flag ? "WeaponRoot_L" : "WeaponRoot");
			Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				weaponAnimator = componentInChildren;
			}
		}
		animationData?.OnWeaponLoadComplete();
	}

	protected void RegisterRoleVoiceEvent()
	{
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		if (service != null)
		{
			service.AddListenerCB<FBattleOnDeath>(9002u, OnEntityDeathCheckKill);
			service.AddListenerCB<uint>(9003u, OnRoleEntityRespawn);
			service.AddListenerCB<uint, uint>(5002u, OnChangeCharacterWithSimulate);
		}
	}

	protected void UnregisterRoleVoiceEvent()
	{
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		if (service != null)
		{
			service.RemoveListenerCB<FBattleOnDeath>(9002u, OnEntityDeathCheckKill);
			service.RemoveListenerCB<uint>(9003u, OnRoleEntityRespawn);
			service.RemoveListenerCB<uint, uint>(5002u, OnChangeCharacterWithSimulate);
		}
	}

	private void OnEntityDeathCheckKill(FBattleOnDeath fBattleOnDeath)
	{
		if (OwnerEntity != null && OwnerEntity.GetComponent<RoleAvatarStateComponent, Game>().visualState == 1)
		{
			World.GetService<IAudioService>(EServiceType.AudioService)?.PostVoiceEx(World, fBattleOnDeath.CasterID, VoiceType.Kill);
			if (World.GetService<IAudioService>(EServiceType.AudioService) != null)
			{
				World.GetService<IAudioService>(EServiceType.AudioService)?.PostVoiceEx(World, fBattleOnDeath.SelfID, VoiceType.Dead);
			}
		}
	}

	private void OnRoleEntityRespawn(uint entityId)
	{
		World.GetService<IAudioService>(EServiceType.AudioService)?.PostVoiceEx(World, entityId, VoiceType.Respawn);
	}

	private void OnChangeCharacterWithSimulate(uint oldEntityID, uint newEntityID)
	{
		if (OwnerEntity != null && OwnerEntity.ID == oldEntityID)
		{
			PawnUtil.InterruptVoice(World, OwnerEntity);
		}
	}
}
