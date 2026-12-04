#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using Animancer;
using CSnap.CPURaster;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.Performance;
using CustomGamePlay;
using CustomGamePlay.Math;
using CustomGamePlay.MessageService;
using Entitas;
using Flux;
using FluxEnum;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using cfg;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class MonsterEntityActor4Client : TPSBasePawnEntityActor, IAIAbilityCaster, IAISkillCaster, IAISkillRunner, IAnimationEvent, INavigationAnimProxy, IAnimProxy, IAudioHandler, IDamageInfoUI, ICameraHandler, IController, IControllerExtend, ICPURasterDynamicOccludee, IDepthTest, IMonsterPawnActor, IBasePawnActor, ITPSBaseActor, IEntityActor, IBeAttackAble, IBeAttackAbleColliderDetailHandler, IAnimatorProxy, ITransformView, IKinematicCharacterControllerProxy, ICharacterControllerProxy, IPassiveSkillVisualEffectHandler, IPredict, IProxyShield, IShaderEffectHolder, IShaderEffectAbilityHolder, ISocketActor, IColliderDetail, IViewExtend, IVisibleProxy
{
	private FShaderEffectHandle? m_FreezeShaderEffectHandle;

	private FShaderEffectHandle? m_InvincibleShaderEffectHandle;

	private HashSet<EStatusEffectType> InvincibleStatusList = new HashSet<EStatusEffectType>();

	public MonsterInfoComponent InfoComponent;

	private MonsterEntityActor4ClientDelegateHandler _entityActorDelegateHandler;

	private bool LocalTriggerTurret;

	public List<FAISkillExecutingData> ExecutingSkillDatas;

	[FormerlySerializedAs("ExecutingSkillRunners")]
	public List<XCEventsRunner> SkillRunners;

	private XCEventsRunner m_Runner;

	private SkillOwner m_SkillOwner;

	private bool m_SkillInitialized;

	private Dictionary<int, List<long>> animationEffect = new Dictionary<int, List<long>>();

	private EAnimState PreAnimState = EAnimState.Normal;

	private MonsterAnimationLogicSocket _animationLogicSocket;

	[Header("音频GameObject")]
	[SerializeField]
	private AkGameObj m_AkGameObjectComp;

	private Action<ApplyDamageInfo> _PlayTakenDamageAudio;

	private Action<ApplyDamageInfo> _PlayKillAudio;

	private Action<float> _PlayArmorDestroyAudio;

	private ApplyDamageInfo m_LastDamageNotify;

	protected MonsterAvatarLoaderLogicSocket AvatarLoaderLogicSocket;

	private float m_LastHitTime;

	private bool m_HasPlayedDeathEffect;

	private float m_DeathEffectCurrentDelayTime;

	public Action<ApplyDamageInfo> OnKill;

	public Action<float> OnArmorDestroy;

	public Transform m_WorldCameraSocketTS;

	public Transform m_WorldCameraLookAtSocketTS;

	public string cameraFollow = "Root";

	public string cameraLookAt = "AimCenter";

	protected bool _forceLerp;

	public SocketAvatarColliderLogicSocket m_ColliderDetail;

	public MonsterControllerLogicSocket m_ControllerImpl;

	private bool _cpuRasterTestResult = true;

	private int _cullingMode = -1;

	private readonly int[] _effectServiceCullingGroupDistance = new int[6] { 100, 100, 400, 2500, 10000, 10000 };

	private Dictionary<int, FShaderEffectHandle> passiveSkillShaderEffectsDict;

	private Transform m_ProxyShieldRoot;

	private CapsuleCollider m_ShieldCollider;

	public const float ShieldEffectRadius = 1.5f;

	private long ShieldEffectIndex;

	private bool bIsShieldEnabled;

	private ColliderActorBinder mBinder;

	private List<FMaterialLerpSetData> shaderPendingData;

	private List<FShaderEffectHandle> removalData;

	private Dictionary<FShaderEffectHandle, LerpEffectCtrl> currentShaderEffectDic;

	private Material[] m_allMaterials;

	private bool m_ShaderEffectEnabled;

	private uint m_EffectHandleCounter;

	private IShaderEffectHolder _shaderEffectHolderImplementation;

	private SO_AnimCurve m_AnimCurve;

	private VFXAttachHelper _vfxAttachHelper = new VFXAttachHelper();

	private GameObject m_CacheLogicGameObject;

	private ColliderActorBinder m_ColliderActorBinder;

	private float height = -1f;

	private float radius = -1f;

	private List<Renderer> allRenders;

	public CombatActor CombatActor => OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;

	public MonsterAnimationLogicSocket animationLogicSocket
	{
		get
		{
			if (_animationLogicSocket == null)
			{
				InitAnimProxy();
			}
			return _animationLogicSocket;
		}
		set
		{
			_animationLogicSocket = value;
		}
	}

	public AIAnimationConfig AnimationConfig => FindLogicSocket<MonsterAnimationLogicSocket>()?.m_AnimationConfig;

	public ApplyDamageInfo LastDamageNotify => m_LastDamageNotify;

	public override Entity AttackAbleEntity => OwnerEntity;

	public GameObject WorldCameraSocketTS => m_WorldCameraSocketTS?.gameObject;

	public GameObject WorldCameraLookAtSocketTS => m_WorldCameraLookAtSocketTS?.gameObject;

	public SocketAvatarColliderLogicSocket ColliderDetailSocketTS
	{
		get
		{
			if (m_ColliderDetail == null)
			{
				m_ColliderDetail = FindLogicSocket<SocketAvatarColliderLogicSocket>();
			}
			if (m_ColliderDetail == null)
			{
				return null;
			}
			return m_ColliderDetail;
		}
	}

	public MonsterControllerLogicSocket ControllerImpl
	{
		get
		{
			if (m_ControllerImpl == null)
			{
				m_ControllerImpl = FindLogicSocket<MonsterControllerLogicSocket>();
			}
			return m_ControllerImpl;
		}
	}

	public bool HasFocus => ControllerImpl.HasFocus;

	public string AssetPath => AvatarLoaderLogicSocket.AvatarMeshPath;

	public Unity.Mathematics.float4x4 LocalToWorldMatrix => AvatarLoaderLogicSocket.MonsterMeshLoader.AvatarMesh?.transform.localToWorldMatrix ?? ((Matrix4x4)Unity.Mathematics.float4x4.identity);

	public bool DepthTestResult
	{
		get
		{
			return _cpuRasterTestResult;
		}
		set
		{
			if (_cpuRasterTestResult != value)
			{
				_cpuRasterTestResult = value;
				SetVisibleStateDirty();
			}
		}
	}

	public int InstanceId => gameObject.GetInstanceID();

	public bool IsRegisterInCPURaster { get; set; }

	public int CullingMode
	{
		get
		{
			if (_cullingMode != -1)
			{
				return _cullingMode;
			}
			return _cullingMode = OwnerEntity.GetComponent<MonsterInfoComponent, Game>().InstanceInfo.CullingMode;
		}
	}

	public SO_AnimCurve AnimCurve => m_AnimCurve;

	public Action<IShaderEffectHolder> RemoveHolderShaderEffectDelegate { get; set; }

	public void InitRegisterBDChange()
	{
		StatusEffectComponent component = OwnerEntity.GetComponent<StatusEffectComponent, Game>();
		if (component != null)
		{
			component.RegisterOnStatusChangeEvent(World, EStatusEffectType.Freeze, OnFreezeChange, isImmediatelyCheck: true);
			if (OwnerEntity.HasTag(1018))
			{
				component.RegisterOnStatusChangeEvent(World, EStatusEffectType.TurretInvincible, OnTurretInvincibleChange, isImmediatelyCheck: true);
			}
			else
			{
				component.RegisterOnStatusChangeEvent(World, EStatusEffectType.ImmuneDamage, OnImmuneDamageChange, isImmediatelyCheck: true);
			}
		}
	}

	public void ShutdownUnregisterBDChange()
	{
		StatusEffectComponent component = OwnerEntity.GetComponent<StatusEffectComponent, Game>();
		if (component != null)
		{
			component.UnRegisterOnStatusChangeEvent(World, EStatusEffectType.Freeze, OnFreezeChange);
			if (OwnerEntity.HasTag(1018))
			{
				component.UnRegisterOnStatusChangeEvent(World, EStatusEffectType.TurretInvincible, OnTurretInvincibleChange);
			}
			else
			{
				component.UnRegisterOnStatusChangeEvent(World, EStatusEffectType.ImmuneDamage, OnImmuneDamageChange);
			}
		}
		m_FreezeShaderEffectHandle = null;
		m_InvincibleShaderEffectHandle = null;
		InvincibleStatusList.Clear();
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
					EffectType = EffectType.Freeze
				});
				if (animationLogicSocket != null)
				{
					animationLogicSocket.PauseAnimation();
				}
			}
		}
		else if (info.ChangeType == EStatusEffectChangeType.Remove && m_FreezeShaderEffectHandle.HasValue)
		{
			AddRemovalShaderEffect(m_FreezeShaderEffectHandle.Value);
			m_FreezeShaderEffectHandle = null;
			if (animationLogicSocket != null)
			{
				animationLogicSocket.ResumeAnimation();
			}
		}
	}

	private void OnTurretInvincibleChange(StatusEffectChangeInfo info)
	{
		if (info.ChangeType == EStatusEffectChangeType.Add)
		{
			InvincibleStatusList.Add(EStatusEffectType.TurretInvincible);
		}
		else if (info.ChangeType == EStatusEffectChangeType.Remove)
		{
			InvincibleStatusList.Remove(EStatusEffectType.TurretInvincible);
		}
		CheckInvincibleAndImmuneDamage(info.ChangeType);
	}

	private void OnImmuneDamageChange(StatusEffectChangeInfo info)
	{
		if (info.ChangeType == EStatusEffectChangeType.Add)
		{
			InvincibleStatusList.Add(EStatusEffectType.ImmuneDamage);
		}
		else if (info.ChangeType == EStatusEffectChangeType.Remove)
		{
			InvincibleStatusList.Remove(EStatusEffectType.ImmuneDamage);
		}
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
					EffectType = EffectType.Elite,
					CreateImmediately = true
				});
			}
			break;
		case EStatusEffectChangeType.Remove:
			if (m_InvincibleShaderEffectHandle.HasValue && InvincibleStatusList.Count == 0)
			{
				AddRemovalShaderEffect(m_InvincibleShaderEffectHandle.Value);
				m_InvincibleShaderEffectHandle = null;
			}
			break;
		}
	}

	protected override void OnInit(World world, Entity ownerEntity)
	{
		IsExecute = false;
		_entityActorDelegateHandler = CommonObjectPool.Instance().GetOneObject<MonsterEntityActor4ClientDelegateHandler>();
		_entityActorDelegateHandler.Initialize(world, ownerEntity, this);
		InfoComponent = ownerEntity.GetComponent<MonsterInfoComponent>();
		InitBeAttackable();
		InitSkillCaster();
		InitShaderEffectHolder();
		InitAudioHandler();
		InitVFXManager();
		InitController();
		if (GameEntryIni.ENABLE_CPURASTER && !(this is MonsterEntityActor4Standalone))
		{
			CPURasterizer.Instance.RegisterDynamicOccludee(this);
		}
		uint entityID = ownerEntity?.ID ?? 0;
		FindLogicSocket<MonsterAvatarLoaderLogicSocket>().BeginLoadMesh(entityID);
		base.OnInit(world, ownerEntity);
		BindRepListener(world, ownerEntity);
		if (MonsterUtility.IsBossType(OwnerEntity))
		{
			InitProxyShield();
		}
		IMessageSystem messageSystem = world?.GetService<IMessageSystem>("MessageService");
		if (ownerEntity.HasTag(1018))
		{
			messageSystem?.DoBroadCast(7100u, ownerEntity.ID);
			ComponentEventHandler.RegisterComponentAddEvent(ComponentIndex<Game, HateTargetComponent>.value, _entityActorDelegateHandler.OnAddHateTargetComponentData);
			ComponentEventHandler.RegisterComponentModifyEvent(ComponentIndex<Game, HateTargetComponent>.value, _entityActorDelegateHandler.OnModifyHateTargetComponentData);
		}
		else if (ownerEntity.HasTag(1024))
		{
			Signals.Get<OnSpawnMinion>().Dispatch(ownerEntity.ID);
		}
		else
		{
			messageSystem?.DoBroadCast(7005u, ownerEntity.ID);
		}
	}

	public override void MonoUpdate(float deltaTime)
	{
		if (CullingGroupVisible || _forceLerp)
		{
			base.MonoUpdate(deltaTime);
			MonoUpdateBeAttackAble(deltaTime);
			TurretAimLocalRole(deltaTime);
		}
		else
		{
			UpdateVisibleState();
		}
	}

	private void BindRepListener(World world, Entity ownerEntity)
	{
		PropertyComponent component = ownerEntity.GetComponent<PropertyComponent>();
		if (component != null)
		{
			component.RegisterOnValueChangeEvent(EPropertyEnum.Armor, _entityActorDelegateHandler.OnCheckArmorDestroy);
			if (ownerEntity.GetComponent<MonsterInfoComponent, Game>().TypeInfo.MonsterFormMask > 0)
			{
				component.RegisterOnValueChangeEvent(EPropertyEnum.Armor, _entityActorDelegateHandler.OnArmorChange);
				component.RegisterOnValueChangeEvent(EPropertyEnum.Health, _entityActorDelegateHandler.OnHealthChange);
				component.RegisterOnValueChangeEvent(EPropertyEnum.LeftArmHealth, _entityActorDelegateHandler.OnLeftArmHealthChange);
				component.RegisterOnValueChangeEvent(EPropertyEnum.LeftLegHealth, _entityActorDelegateHandler.OnLeftLegHealthChange);
				component.RegisterOnValueChangeEvent(EPropertyEnum.RightArmHealth, _entityActorDelegateHandler.OnRightArmHealthChange);
				component.RegisterOnValueChangeEvent(EPropertyEnum.RightLegHealth, _entityActorDelegateHandler.OnRightLegHealthChange);
				component.RegisterOnValueChangeEvent(EPropertyEnum.ExtraHealth, _entityActorDelegateHandler.OnExtraHealthChange);
				component.RegisterOnValueChangeEvent(EPropertyEnum.HeadHealth, _entityActorDelegateHandler.OnHeadHealthChange);
				RegisterNromalPartHealthPropertyEvent(component);
				_entityActorDelegateHandler.OnCheckArmorDestroyHandler(new PropertyChangeInfo
				{
					newValue = GamePlayStaticUtils.GetFinalPropertyValue(world, ownerEntity.ID, EPropertyEnum.Armor, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f)
				});
			}
		}
	}

	private void UnBindRepListener(World world, Entity ownerEntity)
	{
		PropertyComponent component = ownerEntity.GetComponent<PropertyComponent>();
		if (component != null)
		{
			component.UnRegisterOnValueChangeEvent(EPropertyEnum.Armor, _entityActorDelegateHandler.OnCheckArmorDestroy);
			if (ownerEntity.GetComponent<MonsterInfoComponent, Game>().TypeInfo.MonsterFormMask > 0)
			{
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.Armor, _entityActorDelegateHandler.OnArmorChange);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.Health, _entityActorDelegateHandler.OnHealthChange);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.LeftArmHealth, _entityActorDelegateHandler.OnLeftArmHealthChange);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.LeftLegHealth, _entityActorDelegateHandler.OnLeftLegHealthChange);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.RightArmHealth, _entityActorDelegateHandler.OnRightArmHealthChange);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.RightLegHealth, _entityActorDelegateHandler.OnRightLegHealthChange);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.ExtraHealth, _entityActorDelegateHandler.OnExtraHealthChange);
				component.UnRegisterOnValueChangeEvent(EPropertyEnum.HeadHealth, _entityActorDelegateHandler.OnHeadHealthChange);
				UnRegisterNromalPartHealthPropertyEvent(component);
			}
		}
	}

	private void RegisterNromalPartHealthPropertyEvent(PropertyComponent propertyComp)
	{
		BodyPartTableInterface iConfigData = GameConfigManager.GetIConfigData<BodyPartTableInterface>(World);
		foreach (int normalPart in AttackAbleEntity.GetComponent<MonsterInfoComponent>().TypeInfo.NormalPartList)
		{
			int normalPartID = normalPart;
			BodyPartData bodyPartConfig = iConfigData.GetBodyPartConfig(normalPartID);
			if (bodyPartConfig != null)
			{
				propertyComp.RegisterOnValueChangeEvent((EPropertyEnum)(7010 + bodyPartConfig.OffsetNum), OnHealthChange);
			}
			void OnHealthChange(PropertyChangeInfo info)
			{
				_entityActorDelegateHandler.OnNormalPartHealthChange(info.oldValue, info.newValue, normalPartID);
			}
		}
	}

	private void UnRegisterNromalPartHealthPropertyEvent(PropertyComponent propertyComp)
	{
		BodyPartTableInterface iConfigData = GameConfigManager.GetIConfigData<BodyPartTableInterface>(World);
		foreach (int normalPart in AttackAbleEntity.GetComponent<MonsterInfoComponent>().TypeInfo.NormalPartList)
		{
			int normalPartID = normalPart;
			BodyPartData bodyPartConfig = iConfigData.GetBodyPartConfig(normalPartID);
			if (bodyPartConfig != null)
			{
				propertyComp.UnRegisterOnValueChangeEvent((EPropertyEnum)(7010 + bodyPartConfig.OffsetNum), OnHealthChange);
			}
			void OnHealthChange(PropertyChangeInfo info)
			{
				_entityActorDelegateHandler.OnNormalPartHealthChange(info.oldValue, info.newValue, normalPartID);
			}
		}
	}

	protected override void OnShutdown()
	{
		if (GameEntryIni.ENABLE_CPURASTER)
		{
			CPURasterizer.Instance.UnregisterDynamicOccludee(this);
		}
		ShutDownVFXManager();
		ShutDownAnimationEffect();
		ShutdownAudioHandler();
		ShutdownUnregisterBDChange();
		ShutdownBeAttackAble();
		ShutdownProxyShield();
		StopSkillCaster();
		ShutdownAbilityComponent();
		ShutDownPassiveSkillVisualEffectHandler();
		ShutdownShaderEffectHolder();
		ShutDownController();
		UnBindRepListener(World, OwnerEntity);
		InfoComponent = null;
		if (LevelUtils.ChecKWorldValid(World))
		{
			IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
			if (OwnerEntity.HasTag(1018))
			{
				service?.DoBroadCast(7101u, OwnerEntity.ID);
				ComponentEventHandlerForShutDown.UnRegisterComponentAddEvent(ComponentIndex<Game, HateTargetComponent>.value, _entityActorDelegateHandler.OnAddHateTargetComponentData);
				ComponentEventHandlerForShutDown.UnRegisterComponentModifyEvent(ComponentIndex<Game, HateTargetComponent>.value, _entityActorDelegateHandler.OnModifyHateTargetComponentData);
			}
			else
			{
				service?.DoBroadCast(7006u, OwnerEntity.ID);
			}
		}
		CommonObjectPool.Instance().RecycleToPool(ref _entityActorDelegateHandler);
		base.OnShutdown();
	}

	public override void PlayMaterialEffect(EMaterialEffectType effectType, string param = "")
	{
		ShaderEffectDataSocket shaderEffectDataSocket = FindLogicSocket<ShaderEffectDataSocket>();
		if (shaderEffectDataSocket != null)
		{
			shaderEffectDataSocket.PlayMaterialEffect(effectType, param);
		}
	}

	public virtual void OnMeshLoadComplete()
	{
		DelayAttachEffect();
		InitAllMaterials();
		InitAnimationEffectState();
		InitCameraHandlerOnMeshLoadComplete();
		InitTurret();
		SetDefaultShaderEffect();
		RenderModifyComplete();
		InitRegisterOnPassiveChange();
		InitRegisterBDChange();
	}

	public override bool CheckRenderVisible()
	{
		if (!CullingGroupVisible || !DepthTestResult)
		{
			return false;
		}
		return true;
	}

	public virtual void InitTurret()
	{
		if (!AttackAbleEntity.HasTag(1018))
		{
			return;
		}
		LocalTriggerTurret = false;
		int uniqueID = AttackAbleEntity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
		Turret turretConfig = GameConfigManager.GetIConfigData<TurretTableInterface>(World).GetTurretConfig(uniqueID);
		if (turretConfig == null)
		{
			return;
		}
		OnAnimationState(1001);
		List<long> stateVfxByState = GetStateVfxByState(1001);
		if (stateVfxByState == null)
		{
			return;
		}
		foreach (long item in stateVfxByState)
		{
			if (VFXUtils.GetVFX(World, item) is VFXBase vFXBase)
			{
				vFXBase.transform.localScale = Vector3.one * turretConfig.AttackRange;
				vFXBase.gameObject.SetActive(value: false);
			}
		}
	}

	private void TurretAimLocalRole(float deltaTime)
	{
		if (!AttackAbleEntity.HasTag(1018))
		{
			return;
		}
		bool trigger = false;
		uint localRoleEntityId = World.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		Entity entity = World.GetEntity(localRoleEntityId);
		if (localRoleEntityId != 0 && PawnUtil.IsAlive(entity) && TeamUtils.IsHostile(World, entity, AttackAbleEntity))
		{
			int uniqueID = AttackAbleEntity.GetComponent<TurretAvatarInfoComponent, Game>().UniqueID;
			Turret turretConfig = GameConfigManager.GetIConfigData<TurretTableInterface>(World).GetTurretConfig(uniqueID);
			if (turretConfig != null && MathExtendUtils.IsInCylindricalRange(entity.GetComponent<TransformPositionComponent, Game>().LogicPosition, AttackAbleEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition, turretConfig.AttackRange, turretConfig.AttackLimitHeight))
			{
				trigger = true;
			}
		}
		ShowTurretAttackRangVfx(trigger);
	}

	private void ShowTurretAttackRangVfx(bool trigger)
	{
		if (trigger == LocalTriggerTurret)
		{
			return;
		}
		List<long> stateVfxByState = GetStateVfxByState(1001);
		if (stateVfxByState == null)
		{
			return;
		}
		LocalTriggerTurret = trigger;
		foreach (long item in stateVfxByState)
		{
			if (VFXUtils.GetVFX(World, item) is VFXBase vFXBase)
			{
				vFXBase.gameObject.SetActive(trigger);
			}
		}
	}

	public bool ReleaseAbility(int abilityID)
	{
		if (OwnerEntity == null)
		{
			return false;
		}
		if (!TryGetAbilityBase(abilityID, out var abilityBase))
		{
			return false;
		}
		abilityBase.RegisterOnAbilityDeactiveCallback(_entityActorDelegateHandler.OnAbilityDeActive);
		if (abilityBase.TryActiveAbility(World, new FAbilityActiveReasonParam
		{
			TriggerEntity = OwnerEntity.ID
		}) != EAbilityTriggerResult.SUCCESS)
		{
			return false;
		}
		return true;
	}

	public void OnAbilityDeActive(AbilityBase abilityBase)
	{
		if (abilityBase != null)
		{
			abilityBase.UnRegisterOnAbilityDeactiveCallback(_entityActorDelegateHandler.OnAbilityDeActive);
			OnAbilityFinish(success: true, abilityBase.GetAbilityCfg()?.AbilityID ?? 0);
		}
	}

	protected virtual void OnAbilityFinish(bool success, int abilityID)
	{
	}

	private bool TryGetAbilityBase(int abilityID, out AbilityBase abilityBase)
	{
		abilityBase = null;
		if (OwnerEntity == null)
		{
			return false;
		}
		AbilityComponent component = OwnerEntity.GetComponent<AbilityComponent>();
		if (component == null)
		{
			return false;
		}
		IAbilityCore value = null;
		if (!component.AbilityCompData.AbilityDic.TryGetValue(abilityID, out value))
		{
			AbilityUtils.AddAbilityToEntity(World, OwnerEntity.ID, OwnerEntity.ID, abilityID, 1);
			if (!component.AbilityCompData.AbilityDic.TryGetValue(abilityID, out value))
			{
				return false;
			}
		}
		abilityBase = value as AbilityBase;
		if (value == null)
		{
			return false;
		}
		return true;
	}

	public bool CancelAbility(int abilityID)
	{
		if (OwnerEntity == null)
		{
			return false;
		}
		if (!TryGetAbilityBase(abilityID, out var abilityBase))
		{
			return false;
		}
		abilityBase.TryCancelAbility(World, OwnerEntity.ID);
		return true;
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

	public void InitSkillCaster()
	{
		m_SkillOwner = new SkillOwner(World, OwnerEntity.ID, GetLogicGameObject().transform);
		ExecutingSkillDatas = CollectionPool<List<FAISkillExecutingData>, FAISkillExecutingData>.Get();
		SkillRunners = CollectionPool<List<XCEventsRunner>, XCEventsRunner>.Get();
		m_SkillInitialized = true;
	}

	public void StopSkillCaster()
	{
		if (!m_SkillInitialized)
		{
			return;
		}
		foreach (XCEventsRunner skillRunner in SkillRunners)
		{
			if ((bool)skillRunner)
			{
				skillRunner.BreakSkill();
			}
		}
		for (int num = SkillRunners.Count - 1; num >= 0; num--)
		{
			SkillLauncher.RecycleSkillRunner(World, SkillRunners.get_Item(num));
		}
		ExecutingSkillDatas.Clear();
		SkillRunners.Clear();
		CollectionPool<List<FAISkillExecutingData>, FAISkillExecutingData>.Release(ExecutingSkillDatas);
		CollectionPool<List<XCEventsRunner>, XCEventsRunner>.Release(SkillRunners);
		m_Runner = null;
		m_SkillInitialized = false;
	}

	public bool ReleaseSkill(FAISkillReleaseData skillReleaseData)
	{
		if (!m_SkillInitialized)
		{
			return false;
		}
		bool flag = false;
		PoolService poolService = World.GetService<IService>("NewPoolService") as PoolService;
		string skillName = string.Empty;
		if (!SkillMapperHelper.FindHashName(skillReleaseData.SkillHash, ref skillName))
		{
			return false;
		}
		GameObject gameObject = poolService.GetDefault().Spawn(skillName, null).GetGameObject();
		if (!(gameObject == null))
		{
			SkillEventData component = gameObject.GetComponent<SkillEventData>();
			flag = SkillLauncher.StartPlayerSkill(World, component, m_SkillOwner, CSnap.Core.MathAdapter.ToQuaternion(GetRotation()).eulerAngles, CSnap.Core.MathAdapter.ToVector3(GetPosition()), ref m_Runner);
			if (flag)
			{
				SkillRunners.Add(m_Runner);
				m_Runner.onDestroyEvent.AddListener(_entityActorDelegateHandler.OnSKillDestroy);
			}
		}
		return flag;
	}

	public bool StopSkillByHash(int hash)
	{
		string skillName = string.Empty;
		if (SkillMapperHelper.FindHashName(hash, ref skillName))
		{
			StopSkill(skillName);
			return true;
		}
		return false;
	}

	public bool StopSkill(string skillName)
	{
		if (!m_SkillInitialized)
		{
			return false;
		}
		XCEventsRunner xCEventsRunner = null;
		foreach (XCEventsRunner skillRunner in SkillRunners)
		{
			if ((bool)skillRunner && skillRunner.skillData.skillName.Equals(skillName) && !skillRunner.isFinished)
			{
				xCEventsRunner = skillRunner;
				break;
			}
		}
		if ((bool)xCEventsRunner)
		{
			xCEventsRunner.BreakSkill();
			return true;
		}
		return false;
	}

	public void OnSKillDestroy(XCEventsRunner runner)
	{
		if ((bool)runner)
		{
			OnSkillFinish(runner);
			runner.onDestroyEvent.RemoveListener(_entityActorDelegateHandler.OnSKillDestroy);
			SkillRunners.Remove(runner);
			OnSkillFinish(!runner.isBreak, runner.skillData.skillName);
			SkillLauncher.RecycleSkillRunner(World, runner);
		}
	}

	protected virtual void OnSkillFinish(bool success, string skillName)
	{
	}

	protected virtual void OnSkillFinish(XCEventsRunner runner)
	{
	}

	public void OnUpdateSkill(float deltaTime)
	{
		if (SkillRunners == null)
		{
			return;
		}
		for (int num = SkillRunners.Count - 1; num >= 0; num--)
		{
			XCEventsRunner xCEventsRunner = SkillRunners.get_Item(num);
			if ((bool)xCEventsRunner)
			{
				xCEventsRunner.OnUpdateSkill(deltaTime);
			}
		}
	}

	public string GetSkillIDStr()
	{
		return $"[MonsterEntity][Client]:{OwnerEntity?.ID}";
	}

	public void InitAnimationEffectState()
	{
		OnAnimationState(1);
	}

	public void OnAnimationState(int state)
	{
		if (animationEffect.ContainsKey(state))
		{
			return;
		}
		TbMonsterEffect tbMonsterEffect = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbMonsterEffect;
		int id = OwnerEntity.GetComponent<MonsterInfoComponent>().InstanceInfo.Id;
		MonsterEffect monsterEffect = tbMonsterEffect.Get(id, state);
		if (monsterEffect == null)
		{
			return;
		}
		for (int i = 0; i < monsterEffect.Effect.Count; i++)
		{
			VFXBaseSpawnParam vfx = null;
			switch ((MonsterSpawnEffectType)monsterEffect.EffectType)
			{
			case MonsterSpawnEffectType.AttachEffect:
				if (monsterEffect.AttachPoint.Count > i)
				{
					vfx = AttachEffectToAvatar(monsterEffect.Effect.get_Item(i), monsterEffect.AttachPoint.get_Item(i), state);
					break;
				}
				return;
			case MonsterSpawnEffectType.World:
				vfx = SpawnWorldEffect(monsterEffect.Effect.get_Item(i), state);
				break;
			}
			SaveEffect(vfx, state);
		}
	}

	private VFXBaseSpawnParam AttachEffectToAvatar(int vfxIndex, string socketName, int state)
	{
		Transform transform = FindLogicSocket<MonsterAvatarLoaderLogicSocket>()?.FindTransformFromAvatarMesh(socketName, 1);
		if (transform == null)
		{
			return null;
		}
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXIndexId = vfxIndex;
		oneObject.Position = CSnap.Core.MathAdapter.ToFloat3(transform.position);
		oneObject.Rotation = CSnap.Core.MathAdapter.ToQuaternion(transform.rotation);
		oneObject.Scale = new CSnap.Math.float3(v: true);
		oneObject.Parent = transform;
		oneObject.ReceiverEntityId = OwnerEntity.ID;
		oneObject.SpawnerEntityId = OwnerEntity.ID;
		return oneObject;
	}

	private VFXBaseSpawnParam SpawnWorldEffect(int vfxIndex, int state)
	{
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXIndexId = vfxIndex;
		oneObject.Scale = new CSnap.Math.float3(v: true);
		oneObject.Position = AttackAbleEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		oneObject.Rotation = CSnap.Core.MathAdapter.ToQuaternion(CSnap.Core.MathAdapter.ToQuaternion(AttackAbleEntity.GetComponent<TransformRotationComponent, Game>().LogicRotation));
		oneObject.ReceiverEntityId = OwnerEntity.ID;
		oneObject.SpawnerEntityId = OwnerEntity.ID;
		return oneObject;
	}

	private void SaveEffect(VFXBaseSpawnParam vfx, int state)
	{
		if (vfx != null)
		{
			vfx.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.Monster,
				HintID = InfoComponent.InstanceInfo.Id
			};
			long item = VFXUtils.SpawnVFX(World, vfx);
			if (!animationEffect.TryGetValue(state, out var value))
			{
				value = CollectionPool<List<long>, long>.Get();
				animationEffect.Add(state, value);
			}
			value.Add(item);
		}
	}

	protected List<long> GetStateVfxByState(int state)
	{
		if (animationEffect.TryGetValue(state, out var value))
		{
			return value;
		}
		return null;
	}

	public void OnAnimationStateEnd(int state)
	{
		if (!animationEffect.TryGetValue(state, out var value))
		{
			return;
		}
		foreach (long item in value)
		{
			VFXUtils.DeSpawnVFX(World, item);
		}
		value.Clear();
		CollectionPool<List<long>, long>.Release(value);
		animationEffect.Remove(state);
	}

	private void ShutDownAnimationEffect()
	{
		foreach (KeyValuePair<int, List<long>> item in animationEffect)
		{
			foreach (long item2 in item.Value)
			{
				VFXUtils.DeSpawnVFX(World, item2);
			}
			item.Value.Clear();
			CollectionPool<List<long>, long>.Release(item.Value);
		}
		animationEffect.Clear();
	}

	public void InitAnimation()
	{
		CullingGroupVisible = false;
	}

	public override void ResetAnimatorCullingMode()
	{
		if (!(_animationLogicSocket == null) && !_animationLogicSocket.bUseGPUAnim)
		{
			_animationLogicSocket.mAnimancerComponent?.ResetAnimatorCullingMode();
		}
	}

	public override void ChangeAnimatorCullingMode(CAnimatorCullingMode newMode)
	{
		if (!(_animationLogicSocket == null) && !_animationLogicSocket.bUseGPUAnim)
		{
			_animationLogicSocket.mAnimancerComponent?.ChangeAnimatorCullingMode((AnimatorCullingMode)newMode);
		}
	}

	public override CAnimatorCullingMode GetAnimatorCullingMode()
	{
		if (_animationLogicSocket == null)
		{
			return CAnimatorCullingMode.CullCompletely;
		}
		if (_animationLogicSocket.bUseGPUAnim || _animationLogicSocket.mAnimancerComponent == null)
		{
			return CAnimatorCullingMode.CullCompletely;
		}
		if (OwnerEntity.HasTag(1026) || OwnerEntity.HasTag(1027))
		{
			return CAnimatorCullingMode.AlwaysAnimate;
		}
		return (CAnimatorCullingMode)_animationLogicSocket.mAnimancerComponent.GetAnimatorCullingMode();
	}

	public override void PlayMontageThroughLogicSocket(string animationClipPath, float fadeDuration, float speed, byte AIMontageType, float timeSinceTrigger)
	{
		MontageAssetData oneObject = CommonObjectPool.Instance().GetOneObject<MontageAssetData>();
		oneObject.Initializer(animationClipPath, fadeDuration, speed, AIMontageType, timeSinceTrigger);
		AssetFacade4Battle.LoadAssetAsync<AnimationClip>(animationClipPath, _entityActorDelegateHandler.ActionfterLoadAnimationClipAction, oneObject);
	}

	public void AfterLoadAnimationClip(IUserAsset userAsset, object para)
	{
		if (userAsset == null)
		{
			return;
		}
		MontageAssetData obj = para as MontageAssetData;
		AnimationClip assetObject = userAsset.GetAssetObject<AnimationClip>();
		if (!(assetObject == null))
		{
			MotionTransition motionTransition = new MotionTransition();
			motionTransition.Clip = assetObject;
			motionTransition.FadeDuration = obj.FadeDuration;
			motionTransition.Speed = obj.Speed;
			AnimancerState animancerState = FindLogicSocket<MonsterAnimationLogicSocket>().PlayMontage(motionTransition, null, forceRestart: true, (EAIMontageType)obj.AIMontageType, isLoop: false, motionTransition.Length);
			if (obj.TimeSinceTrigger > 0f && animancerState != null && !animancerState.IsStopped)
			{
				animancerState.MoveTime(obj.TimeSinceTrigger, normalized: false);
			}
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
	}

	public override void StopMotageThroughLogicSocket(byte AIMontageType)
	{
		AnimancerState animancerStateByAIMontageType = FindLogicSocket<MonsterAnimationLogicSocket>().GetAnimancerStateByAIMontageType((EAIMontageType)AIMontageType);
		if (animancerStateByAIMontageType != null && !animancerStateByAIMontageType.IsStopped)
		{
			animancerStateByAIMontageType.Layer.StartFade(0f);
		}
	}

	public void InitAnimProxy()
	{
		_animationLogicSocket = FindLogicSocket<MonsterAnimationLogicSocket>();
		_ = _animationLogicSocket == null;
	}

	public void RequestChangeAnimState(EAnimState animState)
	{
		switch (animState)
		{
		case EAnimState.None:
			animationLogicSocket.StopMontage();
			break;
		case EAnimState.Normal:
			if (PreAnimState == EAnimState.Stun)
			{
				animationLogicSocket.StopMontage();
				MotionTransition motionTransition2 = new MotionTransition
				{
					Clip = AnimationConfig.StunEndClip,
					FadeDuration = 0.1f
				};
				animationLogicSocket.PushPlayMontageQueue(new FPlayMontageInfo
				{
					Transition = motionTransition2,
					MontageType = EAIMontageType.FullBody,
					Duration = motionTransition2.Length
				});
			}
			break;
		case EAnimState.Stun:
		{
			animationLogicSocket.StopMontage();
			MotionTransition motionTransition = new MotionTransition
			{
				Clip = AnimationConfig.StunStartClip,
				FadeDuration = 0.1f
			};
			MotionTransition transition = new MotionTransition
			{
				Clip = AnimationConfig.StunLoopClip,
				FadeDuration = 0.1f
			};
			animationLogicSocket.PushPlayMontageQueue(new FPlayMontageInfo
			{
				Transition = motionTransition,
				MontageType = EAIMontageType.FullBody,
				Duration = motionTransition.Length
			});
			animationLogicSocket.PushPlayMontageQueue(new FPlayMontageInfo
			{
				Transition = transition,
				MontageType = EAIMontageType.FullBody,
				IsLoop = true,
				Duration = 9999f
			});
			break;
		}
		}
		PreAnimState = animState;
	}

	public override void GetQualityUpdateFrequency(int distanceLOD, out int updateFrameCount)
	{
		AnimCommonUtil.MonsterGetQualityUpdateFrequency(distanceLOD, out updateFrameCount);
	}

	public override void AnimationUpdate(float deltaTime, bool lowUpdateRateEnabled = false)
	{
		animationLogicSocket.AnimationUpdate(deltaTime, lowUpdateRateEnabled);
	}

	public override void MonoUpdateAnimationJob(float deltaTime)
	{
		animationLogicSocket.OnMonoUpdateAnimationJob(deltaTime);
	}

	public bool TraverseSpecialPath(AISpecialNavigationComponent specialPathNotifyDataComponet)
	{
		if (specialPathNotifyDataComponet.SpecialPathType == ENavigationSpecialPathType.Link)
		{
			if (AnimationConfig == null || AnimationConfig.AcrossStart == null || AnimationConfig.AcrossLoop == null || AnimationConfig.AcrossEnd == null)
			{
				OwnerEntity.GetComponent<MonsterInfoComponent, Game>();
				return false;
			}
			float duration = specialPathNotifyDataComponet.Duration;
			float num = AnimationConfig.AcrossStart.Length;
			float num2 = AnimationConfig.AcrossEnd.Length;
			if (duration < num + num2)
			{
				if (duration < num2)
				{
					num = 0f;
					num2 = duration;
				}
				else
				{
					num = duration - num2;
				}
			}
			animationLogicSocket.StopMontage();
			animationLogicSocket.CleanMontageQueue();
			if (num == 0f)
			{
				num2 /= 2f;
				num = num2;
			}
			if (InfoComponent.SoundConfig != null)
			{
				AudioUtil.PendingMonsterAudioWorldPosition(OwnerEntity, EMonsterAudioType.Jump, InfoComponent.SoundConfig.JumpSound, GetPosition());
			}
			if (num > 0f)
			{
				animationLogicSocket.PushPlayMontageQueue(new FPlayMontageInfo
				{
					Transition = new MotionTransition
					{
						Clip = AnimationConfig.AcrossStart.Clip
					},
					MontageType = EAIMontageType.FullBody,
					Duration = num
				});
			}
			if (duration > num + num2)
			{
				animationLogicSocket.PushPlayMontageQueue(new FPlayMontageInfo
				{
					Transition = new MotionTransition
					{
						Clip = AnimationConfig.AcrossLoop.Clip
					},
					IsLoop = true,
					Duration = duration - num - num2,
					MontageType = EAIMontageType.FullBody
				});
			}
			animationLogicSocket.PushPlayMontageQueue(new FPlayMontageInfo
			{
				Transition = new MotionTransition
				{
					Clip = AnimationConfig.AcrossEnd.Clip
				},
				MontageType = EAIMontageType.FullBody,
				Duration = num2
			});
			return true;
		}
		return false;
	}

	public bool InterruptTraversingSpecialPath(AISpecialNavigationComponent specialPathNotifyData)
	{
		return false;
	}

	public MonsterEntityActor4Client()
	{
		_PlayTakenDamageAudio = PlayTakenDamageAudio;
		_PlayKillAudio = PlayKillAudio;
		_PlayArmorDestroyAudio = PlayArmorDestroyAudio;
	}

	public void InitAudioHandler()
	{
		OnTakenDamage = (Action<ApplyDamageInfo>)Delegate.Combine(OnTakenDamage, _PlayTakenDamageAudio);
		OnKill = (Action<ApplyDamageInfo>)Delegate.Combine(OnKill, _PlayKillAudio);
		OnArmorDestroy = (Action<float>)Delegate.Combine(OnArmorDestroy, _PlayArmorDestroyAudio);
		if (InfoComponent.SoundConfig != null)
		{
			AudioUtil.PendingMonsterAudioWorldPosition(OwnerEntity, EMonsterAudioType.Born, InfoComponent.SoundConfig.BirthSound, GetPosition());
		}
	}

	private void PlayArmorDestroyAudio(float obj)
	{
		if (LastDamageNotify != null && InfoComponent != null && InfoComponent.HasInitialized && InfoComponent.SoundConfig != null)
		{
			int key = 0;
			if (LastDamageNotify is ApplyPointDamageInfo applyPointDamageInfo)
			{
				key = (int)applyPointDamageInfo.HitGroup;
			}
			if (!InfoComponent.SoundConfig.ArmorDestroyedSoundEffect.TryGetValue(key, out var value))
			{
				InfoComponent.SoundConfig.ArmorDestroyedSoundEffect.TryGetValue(0, out value);
			}
			if (!string.IsNullOrEmpty(value))
			{
				AudioUtil.PendingMonsterAudioWorldPosition(OwnerEntity, EMonsterAudioType.Ability, value, GetPosition());
			}
		}
	}

	private void PlayKillAudio(ApplyDamageInfo damageInfo)
	{
		MonsterSoundEffectConfig soundConfig = InfoComponent.SoundConfig;
		if (LastDamageNotify == null || soundConfig == null)
		{
			return;
		}
		bool flag = HitTypeMask.HitMaskHasEnum(LastDamageNotify.HitTypeMask, EFireColliderHardness.Weak);
		_ = damageInfo.HitTypeMask;
		string text = string.Empty;
		string value6;
		if (damageInfo is ApplyPointDamageInfo applyPointDamageInfo)
		{
			int hitGroup = (int)applyPointDamageInfo.HitGroup;
			HitTypeMask.GetTagFireColliderEffectIndex(applyPointDamageInfo.HitTypeMask);
			string value3;
			string value4;
			if (flag)
			{
				string value2;
				if (soundConfig.WeakKilledSoundEffect.TryGetValue(hitGroup, out var value))
				{
					text = value;
				}
				else if (soundConfig.WeakKilledSoundEffect.TryGetValue(0, out value2))
				{
					text = value2;
				}
			}
			else if (soundConfig.KilledSoundEffect.TryGetValue(hitGroup, out value3))
			{
				text = value3;
			}
			else if (soundConfig.KilledSoundEffect.TryGetValue(0, out value4))
			{
				text = value4;
			}
		}
		else if (flag)
		{
			if (soundConfig.WeakKilledSoundEffect.TryGetValue(0, out var value5))
			{
				text = value5;
			}
		}
		else if (soundConfig.KilledSoundEffect.TryGetValue(0, out value6))
		{
			text = value6;
		}
		if (!string.IsNullOrEmpty(text))
		{
			AudioUtil.PendingMonsterAudioWorldPosition(OwnerEntity, EMonsterAudioType.Ability, text, (damageInfo is ApplyPointDamageInfo applyPointDamageInfo2) ? applyPointDamageInfo2.HitPos : GetPosition());
		}
	}

	private void PlayTakenDamageAudio(ApplyDamageInfo damageInfo)
	{
		bool flag = (damageInfo.HitTypeMask & 0x800) != 0;
		MonsterSoundEffectConfig soundConfig = InfoComponent.SoundConfig;
		string text = string.Empty;
		if (soundConfig == null)
		{
			return;
		}
		string value8;
		if (damageInfo is ApplyPointDamageInfo applyPointDamageInfo)
		{
			int hitGroup = (int)applyPointDamageInfo.HitGroup;
			int tagFireColliderEffectIndex = HitTypeMask.GetTagFireColliderEffectIndex(applyPointDamageInfo.HitTypeMask);
			if (soundConfig != null)
			{
				string value4;
				string value5;
				string value6;
				if (flag)
				{
					string value2;
					string value3;
					if (soundConfig.ArmorHitGroupSoundEffect.TryGetValue(hitGroup, out var value))
					{
						text = value;
					}
					else if (soundConfig.ArmorHitSoundTagMap.TryGetValue(tagFireColliderEffectIndex, out value2))
					{
						text = value2;
					}
					else if (soundConfig.ArmorHitSoundTagMap.TryGetValue(0, out value3))
					{
						text = value3;
					}
				}
				else if (soundConfig.NoArmorHitSoundGroupMap.TryGetValue(hitGroup, out value4))
				{
					text = value4;
				}
				else if (soundConfig.NoArmorHitSoundTagMap.TryGetValue(tagFireColliderEffectIndex, out value5))
				{
					text = value5;
				}
				else if (soundConfig.NoArmorHitSoundTagMap.TryGetValue(0, out value6))
				{
					text = value6;
				}
			}
		}
		else if (flag)
		{
			if (soundConfig.ArmorHitSoundTagMap.TryGetValue(0, out var value7))
			{
				text = value7;
			}
		}
		else if (soundConfig.NoArmorHitSoundTagMap.TryGetValue(0, out value8))
		{
			text = value8;
		}
		if (!string.IsNullOrEmpty(text))
		{
			AudioUtil.PendingMonsterAudioWorldPosition(OwnerEntity, EMonsterAudioType.Fire, text, (damageInfo is ApplyPointDamageInfo applyPointDamageInfo2) ? applyPointDamageInfo2.HitPos : GetPosition());
		}
	}

	public void ShutdownAudioHandler()
	{
		OnTakenDamage = (Action<ApplyDamageInfo>)Delegate.Remove(OnTakenDamage, _PlayTakenDamageAudio);
		OnKill = (Action<ApplyDamageInfo>)Delegate.Remove(OnKill, _PlayKillAudio);
		OnArmorDestroy = (Action<float>)Delegate.Remove(OnArmorDestroy, _PlayArmorDestroyAudio);
	}

	public GameObject GetAkGameObj()
	{
		if (m_AkGameObjectComp == null)
		{
			return null;
		}
		return m_AkGameObjectComp.gameObject;
	}

	public void InitBeAttackable()
	{
		AvatarLoaderLogicSocket = FindLogicSocket<MonsterAvatarLoaderLogicSocket>();
		m_HasPlayedDeathEffect = false;
		m_DeathEffectCurrentDelayTime = 0f;
	}

	public virtual void ShutdownBeAttackAble()
	{
		OnKill = null;
		m_LastDamageNotify = null;
		ResetHitEffectConfig();
		FindLogicSocket<SocketAvatarColliderLogicSocket>()?.SetAvatarAllColliderEnabled(value: true);
	}

	public void ResetHitEffectConfig()
	{
		AvatarLoaderLogicSocket = null;
	}

	public override void OnTakenDamageActor(ApplyDamageInfo damageInfo)
	{
	}

	public override void OnTakenDamageActor_Client(ApplyDamageInfo damageInfo)
	{
		SendToUI(damageInfo);
		m_LastDamageNotify = damageInfo;
		if (!PawnUtil.IsAlive(OwnerEntity))
		{
			return;
		}
		OnTakenDamage?.Invoke(damageInfo);
		if (!((float)damageInfo.DamageNum.TotalDamageNum > 1f))
		{
			return;
		}
		IMessageSystem messageSystem = World?.GetService<IMessageSystem>("MessageService");
		if (OwnerEntity.HasTag(1018))
		{
			messageSystem?.DoBroadCast(7102u, OwnerEntity.ID);
			return;
		}
		messageSystem?.DoBroadCast(7007u, OwnerEntity.ID, damageInfo.CasterEntityID, false);
		if (OwnerEntity.HasTag(1026))
		{
			messageSystem?.DoBroadCast(7912u, damageInfo.CasterEntityID);
		}
		else if (OwnerEntity.HasTag(1027))
		{
			messageSystem?.DoBroadCast(7913u, damageInfo.CasterEntityID);
		}
	}

	public override void OnTakenPointDamageActor(ApplyPointDamageInfo pointDamageInfo)
	{
		if (InfoComponent != null && InfoComponent.HitConfig != null && !FindLogicSocket<MonsterDismembermentLogicSocket>().ApplyBodyPartHitEffect(pointDamageInfo))
		{
			PawnUtil.PlayHitEffect(World, InfoComponent.HitConfig.Id, pointDamageInfo);
			animationLogicSocket.OnGetHit(pointDamageInfo);
		}
	}

	public override void OnTakenRadialDamageActor(ApplyRadialDamageInfo radialDamageInfo)
	{
		if (InfoComponent != null && InfoComponent.HitConfig != null && (radialDamageInfo.HitTypeMask & 0x800) == 0 && !PawnUtil.IsStun(OwnerEntity))
		{
			animationLogicSocket.OnGetHit(radialDamageInfo);
		}
	}

	public override void OnKilled(BattleKillNotifyKeyMsg msg)
	{
		StopSkillCaster();
		FindLogicSocket<SocketAvatarColliderLogicSocket>()?.SetAvatarAllColliderEnabled(value: false);
		foreach (EntityActorLogicSocket actorLogicSocket in ActorLogicSocketList)
		{
			if (actorLogicSocket is IKillAction killAction)
			{
				killAction.OnKilled(msg);
			}
		}
		bool flag = AIUtility.IsHidePerformance(msg.KillNotifyInfo.DeathType);
		if (flag)
		{
			m_HasPlayedDeathEffect = true;
		}
		if (InfoComponent != null && InfoComponent.HitConfig != null && !flag && !animationLogicSocket.bUseGPUAnim && InfoComponent.HitConfig.DeathDissolveDuration > 0f)
		{
			OuterSetShaderEffect(new FOuterSetShaderEffectData
			{
				AutoRelease = true,
				Delay = InfoComponent.HitConfig.DeathDissolveDelay,
				Duration = Mathf.Max(4f - InfoComponent.HitConfig.DeathDissolveDelay, 0f),
				EffectType = EffectType.Dissolve
			});
		}
		SetDeathShaderEffect();
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		service.DoBroadCast(1003u, LastDamageNotify);
		if (World.IsStandalone)
		{
			service.DoBroadCast(3206u, msg.KillNotifyInfo);
		}
		Signals.Get<FlowGuideMonsterDeadSignal>().Dispatch(OwnerEntity.ID, InfoComponent.InstanceInfo.Id);
		if (OwnerEntity.HasTag(1018))
		{
			service?.DoBroadCast(7101u, OwnerEntity.ID);
		}
		else
		{
			service?.DoBroadCast(7006u, OwnerEntity.ID);
		}
		if (OwnerEntity.HasTag(1018))
		{
			Entity entity = World.GetEntity(World.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId);
			if (entity != null)
			{
				if (TeamUtils.IsTeamMate(AttackAbleEntity, entity))
				{
					CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowBroadCast(1801);
				}
				else
				{
					CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowBroadCast(1800);
				}
			}
		}
		else if (OwnerEntity.HasTag(1024))
		{
			Signals.Get<OnDeSpawnMinion>().Dispatch(OwnerEntity.ID);
		}
		OnKill?.Invoke(LastDamageNotify);
		Tables tables = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		if (InfoComponent.InstanceInfo.MonsterSoundEffectindex == 0)
		{
			return;
		}
		MonsterSoundEffectConfig monsterSoundEffectConfig = tables.TbMonsterSoundEffectConfig.Get(InfoComponent.InstanceInfo.MonsterSoundEffectindex);
		if (monsterSoundEffectConfig != null && monsterSoundEffectConfig.Death3PSoundEffect.TryGetValue(0, out var value))
		{
			if (LastDamageNotify == null)
			{
				AudioUtil.PendingMonsterAudioWorldPosition(OwnerEntity, EMonsterAudioType.Death, value, GetPosition());
			}
		}
		else
		{
			Log.Error("dieSoundEffect【0】value为空，请检查配置！！");
		}
	}

	private void CheckSpawnDeathEffect(float deltaTime)
	{
		if (OwnerEntity == null || m_HasPlayedDeathEffect || !PawnUtil.IsDead(OwnerEntity))
		{
			return;
		}
		m_DeathEffectCurrentDelayTime += deltaTime;
		if (InfoComponent != null && InfoComponent.HitConfig != null && WeaponSkinKillEffect() && m_DeathEffectCurrentDelayTime >= InfoComponent.HitConfig.DeathEffectDelay)
		{
			m_HasPlayedDeathEffect = true;
			int num = 0;
			Vector3 one = Vector3.one;
			if (LastDamageNotify != null)
			{
				bool flag = (LastDamageNotify.HitTypeMask & 2) != 0;
				num = (flag ? InfoComponent.HitConfig.WeaknessDeathEffectIndex3P : InfoComponent.HitConfig.DeathEffectIndex3P);
				one = (flag ? InfoComponent.HitConfig.WeaknessDeathEffectScale : InfoComponent.HitConfig.DeathEffectScale);
			}
			else
			{
				num = InfoComponent.HitConfig.DeathEffectIndex3P;
				one = InfoComponent.HitConfig.DeathEffectScale;
			}
			string deathEffectSocketName = InfoComponent.HitConfig.DeathEffectSocketName;
			CSnap.Math.float3 zero = CSnap.Math.float3.zero;
			if (string.IsNullOrEmpty(deathEffectSocketName))
			{
				zero = GetPosition();
			}
			else
			{
				Transform transform = FindLogicSocket<MonsterAvatarLoaderLogicSocket>()?.FindTransformFromAvatarMesh(deathEffectSocketName, 1);
				zero = ((!(transform != null)) ? GetPosition() : CSnap.Core.MathAdapter.ToFloat3(transform.position));
			}
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXIndexId = num;
			oneObject.Position = zero;
			oneObject.Rotation = GetRotation();
			oneObject.Scale = CSnap.Core.MathAdapter.ToFloat3(one);
			oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = OwnerEntity.ID);
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.Monster,
				HintID = InfoComponent.InstanceInfo.Id
			};
			if (World != null)
			{
				VFXUtils.SpawnAsyncVFX(World, oneObject);
			}
		}
	}

	private bool WeaponSkinKillEffect()
	{
		bool result = true;
		if (InfoComponent != null && InfoComponent.HitConfig != null && InfoComponent.HitConfig.DeathEffectWillBeCoveredByWeaponSkin && LastDamageNotify != null)
		{
			uint casterEntityID = LastDamageNotify.CasterEntityID;
			Entity entity = World.GetEntity(casterEntityID);
			if (WeaponUtil.EntityIsWeapon(entity) && WeaponUtil.HasVFXTriggerFireKilledDeadAsset1P(World, entity))
			{
				result = false;
			}
		}
		return result;
	}

	public void MonoUpdateBeAttackAble(float deltaTime)
	{
		CheckSpawnDeathEffect(deltaTime);
	}

	public AnimationClip GetDieMontage(World world, ref ApplyDamageInfo damageNotify, List<FAIDirectionAnimation> deathAnimations)
	{
		EHitDirection direction = EHitDirection.Forward;
		ApplyPointDamageInfo damageNotify2 = damageNotify as ApplyPointDamageInfo;
		if (damageNotify2 != null)
		{
			direction = animationLogicSocket.GetHitDirection(world, ref damageNotify2);
		}
		return deathAnimations.Find((FAIDirectionAnimation hitData) => hitData.Direction == direction).Clip;
	}

	private void SendToUI(ApplyDamageInfo damageInfo)
	{
		if (!World.IsOBMode && PawnUtil.LocalPlayerEntity(World) != null)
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
	}

	public FCreateDamageTextInfo CreateDamageTextInfo(ApplyDamageInfo damageInfo, Vector3 positionOptional = default(Vector3))
	{
		MonsterInfoComponent component = OwnerEntity.GetComponent<MonsterInfoComponent>();
		int hitTypeMask = HitTypeMask.GetSpecificPartsDamageType(hitTypeMask: damageInfo.HitTypeMask, BodyPartConfig: component.BodyPartConfig);
		FCreateDamageTextInfo result = new FCreateDamageTextInfo
		{
			worldPos = transform.position,
			bIsCritical = false,
			damageType = 0,
			HitTypeMask = hitTypeMask,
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

	public virtual void ApplyBodyPartEvent(float oldValue, float newValue, EFireColliderHardness hardness, int bodyPartID = 0)
	{
		FindLogicSocket<MonsterDismembermentLogicSocket>().RefreshOnHealthChange(hardness, bodyPartID, newValue);
	}

	public virtual void OnArmorDestroyCall(float oldValue)
	{
		if (InfoComponent == null || InfoComponent.HitConfig == null)
		{
			return;
		}
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXTypeId = 3u;
		oneObject.VFXIndexId = InfoComponent.HitConfig.BreakArmorEffectIndex3P;
		oneObject.Scale = new CSnap.Math.float3(1f, 1f, 1f);
		oneObject.Position = GetPosition();
		oneObject.Rotation = GetRotation();
		oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = OwnerEntity.ID);
		if (!string.IsNullOrEmpty(InfoComponent.HitConfig.ArmorEffectSocketName))
		{
			Transform transform = FindLogicSocket<MonsterAvatarLoaderLogicSocket>().FindTransformFromAvatarMesh(InfoComponent.HitConfig.ArmorEffectSocketName, 1);
			if (transform != null)
			{
				oneObject.Parent = transform;
				oneObject.Position = CSnap.Core.MathAdapter.ToFloat3(transform.position);
				oneObject.Rotation = CSnap.Core.MathAdapter.ToQuaternion(transform.rotation);
			}
		}
		oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
		{
			Source = EVFXSpawnSource.Monster,
			HintID = InfoComponent.InstanceInfo.Id
		};
		VFXUtils.SpawnAsyncVFX(World, oneObject);
		OnArmorDestroy?.Invoke(oldValue);
	}

	private bool CheckHitBodyPartValid(ApplyDamageInfo damageInfo)
	{
		EFireColliderHardness[] specificParts = HitTypeMask.SpecificParts;
		foreach (EFireColliderHardness eFireColliderHardness in specificParts)
		{
			if (((uint)damageInfo.HitTypeMask & (uint)eFireColliderHardness) != 0)
			{
				return true;
			}
		}
		return false;
	}

	public void PlayPartBreakTextInfo(string socketName)
	{
		FCreateDamageTextInfo arg = new FCreateDamageTextInfo
		{
			worldPos = base.transform.position,
			bIsCritical = false,
			damageType = 0,
			IsPartBreak = true
		};
		if (CombatActor != null)
		{
			arg.worldPos = CSnap.Core.MathAdapter.ToVector3(CombatActor.GetLogicPos() + new CSnap.Math.float3(0f, GetHeight(), 0f));
		}
		if (!string.IsNullOrEmpty(socketName))
		{
			Transform transform = FindLogicSocket<MonsterAvatarLoaderLogicSocket>().FindTransformFromAvatarMesh(socketName, 1);
			if (transform != null)
			{
				arg.worldPos = transform.position;
			}
		}
		Signals.Get<CreateDamageTextSignal>().Dispatch(arg, null);
	}

	public void PlayTurretHitTargetVfx(uint entityId)
	{
	}

	public void InitCameraHandlerOnMeshLoadComplete()
	{
		m_WorldCameraSocketTS = AvatarLoaderLogicSocket.FindTransformFromAvatarMesh(cameraFollow, 1);
		m_WorldCameraLookAtSocketTS = AvatarLoaderLogicSocket.FindTransformFromAvatarMesh(cameraLookAt, 1);
	}

	public void ManualUpdateCameraRotation(World world, CSnap.Math.float3 rotation)
	{
	}

	protected void InitController()
	{
		_forceLerp = OwnerEntity.GetComponent<MonsterRotationDataComponent, Game>()?.ForceLerp ?? false;
	}

	public override bool GetIsGrounded()
	{
		EAirState entityAirState = PawnUtil.GetEntityAirState(OwnerEntity);
		return entityAirState == EAirState.Grounded || entityAirState == EAirState.Landing_Base || entityAirState == EAirState.Landing_High;
	}

	public override void ForceUnGround(float time = 0.1f)
	{
	}

	public override void SetGroundSolvingActivation(bool active)
	{
	}

	public override Collider GetGroundCollider()
	{
		return null;
	}

	public override CSnap.Math.float3 GetActualVelocity()
	{
		return OwnerEntity.GetComponent<VelocityComponent, Game>().ActualVelocity;
	}

	public override CSnap.Math.float3 GetBaseVelocity()
	{
		return OwnerEntity.GetComponent<VelocityComponent, Game>().ActualVelocity;
	}

	public override void SetMovementSolveActive(bool enable)
	{
	}

	public override void GetKccBounds(out CSnap.Math.float3 center, out CSnap.Math.float3 size)
	{
		center = CSnap.Math.float3.zero;
		size = CSnap.Math.float3.zero;
	}

	protected void ShutDownController()
	{
		_forceLerp = false;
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
			if (AvatarLoaderLogicSocket.MonsterMeshLoader.AvatarMesh != null)
			{
				_ = AvatarLoaderLogicSocket.MonsterMeshLoader.AvatarMesh.name;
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
			if (AvatarLoaderLogicSocket.MonsterMeshLoader.AvatarMesh != null)
			{
				_ = AvatarLoaderLogicSocket.MonsterMeshLoader.AvatarMesh.name;
			}
			return false;
		}
		if (!(service is UnityPhysicsService unityPhysicsService))
		{
			return false;
		}
		return unityPhysicsService.MultiLineCheckDetailNoPhysics(fireColliderList, ColliderDetailSocketTS.GetFireColliderResolvers(), world, detailEntityID, startTrace, direction, distance, traceFlag, ref impactList);
	}

	public void ExecuteController()
	{
	}

	private void DrawControllerDebug()
	{
		Vector3 position = GetLogicGameObject().transform.position;
		Vector3 end = position + CSnap.Core.MathAdapter.ToQuaternion(GetControlRotation()) * Vector3.forward * 2f;
		Debug.DrawLine(position, end, Color.blue);
	}

	public CSnap.Math.quaternion GetControlRotation()
	{
		return ControllerImpl.GetControlRotation();
	}

	public CSnap.Math.float3 GetFocalPoint()
	{
		return ControllerImpl.GetFocalPoint();
	}

	public AIRotationMode GetRotationMode()
	{
		return ControllerImpl.GetRotationMode();
	}

	public bool SetRotationMode(AIRotationMode newRotationMode)
	{
		return ControllerImpl.SetRotationMode(newRotationMode);
	}

	public void RestoreFocus()
	{
		ControllerImpl.RestoreFocus();
	}

	public void SetFocus(GameObject newFocusGO)
	{
		ControllerImpl.SetFocus(newFocusGO);
	}

	public void SetFocalPoint(CSnap.Math.float3 newFocus)
	{
		ControllerImpl.SetFocalPoint(newFocus);
	}

	public GameObject GetFocalGameObject()
	{
		return ControllerImpl.GetFocalGameObject();
	}

	public void ClearFocus()
	{
		ControllerImpl.ClearFocus();
	}

	public void ResetController()
	{
		ControllerImpl.ResetController();
	}

	public void SetFocus(CSnap.Math.float3 pos)
	{
	}

	public void SetFocus(uint entityID)
	{
	}

	public void ResetCPURasterState()
	{
		_cpuRasterTestResult = true;
		if (animationLogicSocket.bUseGPUAnim)
		{
			animationLogicSocket.SetGPUSkinAnimForceRenderingOff(!_cpuRasterTestResult);
		}
		if (AvatarLoaderLogicSocket != null)
		{
			AvatarLoaderLogicSocket.SetAllRendererForceRenderingOff(!_cpuRasterTestResult);
		}
	}

	protected override bool OnUpdateVisibleState()
	{
		if (animationLogicSocket == null)
		{
			return false;
		}
		AnimationDataComponent component = OwnerEntity.GetComponent<AnimationDataComponent, Game>();
		if (_curOutlineState != EOutlineState.Disable && _cullingGroupVisible)
		{
			component.isVisible = true;
		}
		else
		{
			component.isVisible = _cullingGroupVisible & DepthTestResult;
		}
		component.distanceLOD = CullingGroupLOD;
		component.CoverageRatio = CoverageRatio;
		bool flag = _curOutlineState == EOutlineState.Disable && !DepthTestResult;
		if (animationLogicSocket.bUseGPUAnim)
		{
			animationLogicSocket.SetGPUSkinAnimForceRenderingOff(flag);
			return true;
		}
		if (AvatarLoaderLogicSocket != null)
		{
			AvatarLoaderLogicSocket.SetAllRendererForceRenderingOff(flag);
			return true;
		}
		if (_cullingGroupVisible)
		{
			World.GetService<IShaderEffectService>("ClientShaderEffectService").RegisterShaderEffectHandler(this);
		}
		else if (CSnap.Math.math.distancesq(CSnap.Core.MathAdapter.ToFloat3(Camera.main.transform.position), OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition) > (float)_effectServiceCullingGroupDistance[(int)CSnap.Core.MonoSingleton<QualityManager>.Instance.CurDeviceLevel])
		{
			World.GetService<IShaderEffectService>("ClientShaderEffectService").DisableShaderEffectHandlerUpdate(this);
		}
		return false;
	}

	public override void EquipWeaponActorMesh(World world, IEntityActor weaponActor)
	{
		if (AvatarLoaderLogicSocket == null)
		{
			AvatarLoaderLogicSocket = FindLogicSocket<MonsterAvatarLoaderLogicSocket>();
			if (AvatarLoaderLogicSocket == null)
			{
				throw new Exception("[AI][Monster]MonsterEntityActor4Client want equip weapon mesh ,but not find AvatarLoaderLogic ,do you need avatar loader or not ?");
			}
		}
		if (AvatarLoaderLogicSocket.LoadComplete)
		{
			AvatarLoaderLogicSocket.SetWeaponAttachToSocket();
			return;
		}
		MonsterAvatarLoaderLogicSocket avatarLoaderLogicSocket = AvatarLoaderLogicSocket;
		avatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(avatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(DelayAttachWeapon));
	}

	private void DelayAttachWeapon(AssetLogicLoader meshloader)
	{
		MonsterAvatarLoaderLogicSocket avatarLoaderLogicSocket = AvatarLoaderLogicSocket;
		avatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Remove(avatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(DelayAttachWeapon));
		AvatarLoaderLogicSocket.SetWeaponAttachToSocket();
	}

	public override void UnEquipWeaponActorMesh(World world, IEntityActor weaponActor)
	{
		AvatarLoaderLogicSocket.SetWeaponAttachToSocket(string.Empty);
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

	public void AppendPosition(CSnap.Math.float3 position, CSnap.Math.float3 velocity)
	{
		FindLogicSocket<SocketTransformLerpByVelocity>()?.AppendPosition(position, velocity);
	}

	public void ApplyPosition(CSnap.Math.float3 position)
	{
		FindLogicSocket<SocketTransformLerpByVelocity>()?.ApplyPosition(position);
	}

	public void InitProxyShield()
	{
		bIsShieldEnabled = false;
	}

	public void ShutdownProxyShield()
	{
		mBinder?.UnBindColliderToEntityActor();
		if ((bool)m_ProxyShieldRoot)
		{
			for (int i = 0; i < m_ProxyShieldRoot.childCount; i++)
			{
				UnityEngine.Object.Destroy(m_ProxyShieldRoot.GetChild(i).gameObject);
			}
		}
	}

	public void SetProxyShieldActive(FShieldInfo info)
	{
		if (m_ProxyShieldRoot == null && !info.Enable)
		{
			return;
		}
		if (m_ProxyShieldRoot == null)
		{
			m_ProxyShieldRoot = new GameObject("Shield").transform;
			m_ProxyShieldRoot.gameObject.layer = UnityLayersUtil.LayerMask_Fire;
			m_ProxyShieldRoot.SetParent(transform, worldPositionStays: false);
			m_ShieldCollider = m_ProxyShieldRoot.gameObject.AddComponent<CapsuleCollider>();
			m_ShieldCollider.isTrigger = true;
			ColliderDetailSocketTS.fireColliders.Add(m_ShieldCollider);
			mBinder = m_ProxyShieldRoot.gameObject.AddComponent<ColliderActorBinder>();
			mBinder.mCollider = m_ShieldCollider;
			mBinder.BindColliderToEntityActor(this);
			PropertyComponent component = OwnerEntity.GetComponent<PropertyComponent, Game>();
			if (component == null)
			{
				return;
			}
			if (info.OverrideShield)
			{
				component.OverridePropertyOriginValue(World, EPropertyEnum.MaxArmor, info.AddShield);
				component.OverridePropertyOriginValue(World, EPropertyEnum.Armor, info.AddShield);
			}
			else
			{
				component.ChangeOriginValue(World, EPropertyEnum.Armor, info.AddShield);
			}
		}
		m_ProxyShieldRoot.gameObject.SetActive(info.Enable);
		m_ShieldCollider.enabled = info.Enable;
		m_ShieldCollider.radius = info.Radius;
		m_ShieldCollider.height = info.Radius;
		m_ShieldCollider.center = new Vector3(0f, info.YOffset, 0f);
		if (info.Enable)
		{
			int vFXIndexId = 300806;
			if (!bIsShieldEnabled)
			{
				_ = GetPosition() + new CSnap.Math.float3(0f, info.YOffset, 0f);
				VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
				oneObject.VFXTypeId = 0u;
				oneObject.VFXIndexId = vFXIndexId;
				oneObject.Position = CSnap.Math.float3.zero;
				oneObject.Rotation = GetRotation();
				oneObject.Scale = new CSnap.Math.float3(1f, 1f, 1f) * info.Radius / 1.5f;
				oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = OwnerEntity.ID);
				oneObject.Parent = transform;
				ShieldEffectIndex = VFXUtils.SpawnAsyncVFX(World, oneObject);
				bIsShieldEnabled = true;
			}
		}
		else
		{
			bIsShieldEnabled = false;
			if (ShieldEffectIndex > 0)
			{
				VFXUtils.DeSpawnVFX(World, ShieldEffectIndex);
				ShieldEffectIndex = 0L;
			}
			int vFXIndexId2 = 1010;
			VFXBaseSpawnParam oneObject2 = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject2.VFXTypeId = 0u;
			oneObject2.VFXIndexId = vFXIndexId2;
			oneObject2.Position = CSnap.Math.float3.zero;
			oneObject2.Rotation = GetRotation();
			oneObject2.Scale = new CSnap.Math.float3(1f, 1f, 1f) * info.Radius / 1.5f;
			oneObject2.ReceiverEntityId = (oneObject2.SpawnerEntityId = OwnerEntity.ID);
			VFXUtils.SpawnAsyncVFX(World, oneObject2);
		}
	}

	public void InitShaderEffectHolder()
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
		World.GetService<IShaderEffectService>("ClientShaderEffectService").RegisterShaderEffectHandler(this);
		m_ShaderEffectEnabled = true;
		InitAnimCurveData();
	}

	private void InitAnimCurveData()
	{
		MonsterInfoComponent component = OwnerEntity.GetComponent<MonsterInfoComponent, Game>();
		if (!string.IsNullOrEmpty(component.TypeInfo.AnimationCurveConfigPath))
		{
			m_AnimCurve = AssetFacade4Battle.LoadAsset<SO_AnimCurve>(component.TypeInfo.AnimationCurveConfigPath);
		}
	}

	public void InitAllMaterials()
	{
		MonsterAvatarLoaderLogicSocket monsterAvatarLoaderLogicSocket = FindLogicSocket<MonsterAvatarLoaderLogicSocket>();
		if (!monsterAvatarLoaderLogicSocket.LoadComplete || !monsterAvatarLoaderLogicSocket.IsWeaponLoadCompleted)
		{
			return;
		}
		int num = 0;
		Material[] allMaterialArray = monsterAvatarLoaderLogicSocket.MonsterMeshLoader.AllMaterialArray;
		num += allMaterialArray.Length;
		Dictionary<string, MonsterWeaponMeshLoader> weaponLoaderMap = monsterAvatarLoaderLogicSocket.WeaponLoaderMap;
		string key;
		MonsterWeaponMeshLoader value;
		if (weaponLoaderMap != null && weaponLoaderMap.Count > 0)
		{
			foreach (KeyValuePair<string, MonsterWeaponMeshLoader> item in weaponLoaderMap)
			{
				item.Deconstruct(out key, out value);
				MonsterWeaponMeshLoader monsterWeaponMeshLoader = value;
				num += monsterWeaponMeshLoader.AllMaterialArray.Length;
			}
		}
		Material[] array = new Material[num];
		int num2 = 0;
		Array.Copy(allMaterialArray, array, allMaterialArray.Length);
		num2 += allMaterialArray.Length;
		if (weaponLoaderMap != null && weaponLoaderMap.Count > 0)
		{
			foreach (KeyValuePair<string, MonsterWeaponMeshLoader> item2 in weaponLoaderMap)
			{
				item2.Deconstruct(out key, out value);
				MonsterWeaponMeshLoader monsterWeaponMeshLoader2 = value;
				Array.Copy(monsterWeaponMeshLoader2.AllMaterialArray, 0, array, num2, monsterWeaponMeshLoader2.AllMaterialArray.Length);
				num2 += monsterWeaponMeshLoader2.AllMaterialArray.Length;
			}
		}
		m_allMaterials = array;
	}

	public void PendingShaderEffect(FMaterialLerpSetData setData)
	{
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

	public FShaderEffectHandle OuterSetShaderEffect(FOuterSetShaderEffectData outerSetData, Material[] AllMaterialArray = null)
	{
		if (AllMaterialArray == null)
		{
			AllMaterialArray = m_allMaterials;
		}
		if (AllMaterialArray == null)
		{
			if (AvatarLoaderLogicSocket == null || AvatarLoaderLogicSocket.MonsterMeshLoader == null)
			{
				return default;
			}
			AllMaterialArray = AvatarLoaderLogicSocket.MonsterMeshLoader.AllMaterialArray;
		}
		FShaderEffectHandle fShaderEffectHandle = new FShaderEffectHandle
		{
			UniCode = ++m_EffectHandleCounter
		};
		ShaderEffectUtils.SetUberShaderEffect(OwnerEntity, new FMaterialLerpSetData(fShaderEffectHandle, AllMaterialArray, outerSetData.EffectType, outerSetData.CreateImmediately, outerSetData.Delay, outerSetData.Duration, outerSetData.AutoRelease, outerSetData.AnimationCurve));
		return fShaderEffectHandle;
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
		m_allMaterials = null;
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
		m_AnimCurve = null;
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

	private void SetDefaultShaderEffect()
	{
		MonsterInfoComponent component = OwnerEntity.GetComponent<MonsterInfoComponent, Game>();
		if (component.InstanceInfo.ShowCampOutline > 0)
		{
			ShowOutLineShaderEffect();
		}
		int shaderEffect = component.TypeInfo.ShaderEffect;
		if (shaderEffect <= 0)
		{
			return;
		}
		if (shaderEffect == 101)
		{
			if (m_AnimCurve != null)
			{
				m_AnimCurve.AnimationCurveMap.TryGetValue(EAnimCurveType.EnterHolographic, out var value);
				if (value != null)
				{
					OuterSetShaderEffect(new FOuterSetShaderEffectData
					{
						EffectType = (EffectType)shaderEffect,
						Delay = 0f,
						Duration = value.GetInitDuration(),
						ReleaseWhenEventEnd = false,
						CreateImmediately = true,
						AnimationCurve = value
					});
				}
			}
		}
		else
		{
			OuterSetShaderEffect(new FOuterSetShaderEffectData
			{
				EffectType = (EffectType)shaderEffect,
				Delay = 0f,
				Duration = float.MaxValue,
				ReleaseWhenEventEnd = false,
				AutoRelease = false,
				CreateImmediately = true
			});
		}
	}

	private void SetDeathShaderEffect()
	{
		int shaderEffect = OwnerEntity.GetComponent<MonsterInfoComponent, Game>().TypeInfo.ShaderEffect;
		if (shaderEffect <= 0 || shaderEffect != 101 || !(m_AnimCurve != null))
		{
			return;
		}
		m_AnimCurve.AnimationCurveMap.TryGetValue(EAnimCurveType.ExitHolographic, out var value);
		if (value == null)
		{
			return;
		}
		FOuterSetShaderEffectData outerSetData = new FOuterSetShaderEffectData
		{
			EffectType = (EffectType)shaderEffect,
			Delay = 0f,
			Duration = CSnap.Math.math.min(value.GetInitDuration(), 4f),
			ReleaseWhenEventEnd = false,
			CreateImmediately = true,
			AnimationCurve = value
		};
		OuterSetShaderEffect(outerSetData);
		MonsterAvatarLoaderLogicSocket monsterAvatarLoaderLogicSocket = FindLogicSocket<MonsterAvatarLoaderLogicSocket>();
		if (!monsterAvatarLoaderLogicSocket.IsWeaponLoadCompleted)
		{
			return;
		}
		Dictionary<string, MonsterWeaponMeshLoader> weaponLoaderMap = monsterAvatarLoaderLogicSocket.WeaponLoaderMap;
		if (weaponLoaderMap == null || weaponLoaderMap.Count <= 0)
		{
			return;
		}
		foreach (var (_, monsterWeaponMeshLoader2) in monsterAvatarLoaderLogicSocket.WeaponLoaderMap)
		{
			OuterSetShaderEffect(outerSetData, monsterWeaponMeshLoader2.AllMaterialArray);
		}
	}

	private void ShowOutLineShaderEffect()
	{
		FOuterSetShaderEffectData outerSetData = new FOuterSetShaderEffectData
		{
			EffectType = EffectType.CampOutline,
			Delay = 0f,
			Duration = float.MaxValue,
			ReleaseWhenEventEnd = false,
			AutoRelease = false,
			CreateImmediately = true
		};
		FShaderEffectHandle key = OuterSetShaderEffect(outerSetData);
		if (currentShaderEffectDic.TryGetValue(key, out var value) && value is StaticEffectCtrl staticEffectCtrl)
		{
			staticEffectCtrl.SetLerpValue(1f);
		}
	}

	public bool TryGetSocketPosition(string socketName, out CSnap.Math.float3 position, bool debugError = true)
	{
		position = CSnap.Math.float3.zero;
		MonsterAvatarLoaderLogicSocket monsterAvatarLoaderLogicSocket = FindLogicSocket<MonsterAvatarLoaderLogicSocket>();
		if (null == monsterAvatarLoaderLogicSocket)
		{
			return false;
		}
		Transform transform = monsterAvatarLoaderLogicSocket.FindTransformFromAvatarMesh(socketName, 1, debugError);
		if (null == transform)
		{
			return false;
		}
		position = CustomGamePlay.Math.MathAdapter.ToFloat3(transform.position);
		return true;
	}

	public bool TryGetSocketRotation(string socketName, out CSnap.Math.quaternion rot)
	{
		rot = CSnap.Math.quaternion.identity;
		MonsterAvatarLoaderLogicSocket monsterAvatarLoaderLogicSocket = FindLogicSocket<MonsterAvatarLoaderLogicSocket>();
		if (null == monsterAvatarLoaderLogicSocket)
		{
			return false;
		}
		Transform transform = monsterAvatarLoaderLogicSocket.FindTransformFromAvatarMesh(socketName, 1);
		if (null == transform)
		{
			return false;
		}
		rot = CustomGamePlay.Math.MathAdapter.ToQuaternion(transform.rotation);
		return true;
	}

	public void RegisterLockSocket(string socketNameA, string socketNameB)
	{
		MonsterAvatarLoaderLogicSocket monsterAvatarLoaderLogicSocket = FindLogicSocket<MonsterAvatarLoaderLogicSocket>();
		if (null == monsterAvatarLoaderLogicSocket)
		{
			return;
		}
		Transform transform = monsterAvatarLoaderLogicSocket.FindTransformFromAvatarMesh(socketNameA, 1);
		if (!(null == transform))
		{
			AutoAimLockTransformComponent singletonComponent = monsterAvatarLoaderLogicSocket.World.GetSingletonComponent<AutoAimLockTransformComponent>();
			if (singletonComponent != null)
			{
				singletonComponent.CurrentLockSocketA = transform;
				singletonComponent.LockType = LockType.Monster;
			}
		}
	}

	private void InitVFXManager()
	{
		_vfxAttachHelper.Init(World, OwnerEntity, this, AvatarLoaderLogicSocket);
	}

	private void ShutDownVFXManager()
	{
		_vfxAttachHelper.ShutDown();
	}

	public override long AttachEffectTo(VFXBaseSpawnParam attachVFXInfo)
	{
		return _vfxAttachHelper.AttachEffectTo(attachVFXInfo);
	}

	public void DelayAttachEffect()
	{
		_vfxAttachHelper.DelayAttachEffect();
	}

	public override long PlayHitEffect(VFXBaseSpawnParam info)
	{
		return _vfxAttachHelper.AttachEffectTo(info);
	}

	public GameObject GetByName(string name = "")
	{
		MonsterAvatarLoaderLogicSocket monsterAvatarLoaderLogicSocket = FindLogicSocket<MonsterAvatarLoaderLogicSocket>();
		if (monsterAvatarLoaderLogicSocket == null)
		{
			return null;
		}
		return monsterAvatarLoaderLogicSocket.GetByName(name);
	}

	public GameObject GetLogicGameObject()
	{
		if (m_CacheLogicGameObject == null)
		{
			m_CacheLogicGameObject = transform.gameObject;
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
		MonsterAvatarLoaderLogicSocket monsterAvatarLoaderLogicSocket = FindLogicSocket<MonsterAvatarLoaderLogicSocket>();
		if (null == monsterAvatarLoaderLogicSocket)
		{
			return null;
		}
		return monsterAvatarLoaderLogicSocket.FindTransformFromAvatarMesh(socketName, 1);
	}

	public override void SetVisual(bool vlaue)
	{
	}

	public void InitSceneCapsuleCollider()
	{
		float num = -1f;
		float num2 = 0f;
		Collider sceneCapsuleCollider = AvatarLoaderLogicSocket.SceneCapsuleCollider;
		if (sceneCapsuleCollider == null)
		{
			return;
		}
		if (sceneCapsuleCollider is CapsuleCollider capsuleCollider)
		{
			if (capsuleCollider.direction == 1)
			{
				num = capsuleCollider.height;
				num2 = capsuleCollider.radius;
			}
			else
			{
				num = 2f * capsuleCollider.radius;
				num2 = capsuleCollider.height / 2f;
			}
		}
		else if (sceneCapsuleCollider is BoxCollider boxCollider)
		{
			num = boxCollider.size.y;
			num2 = Mathf.Max(boxCollider.size.x, boxCollider.size.z) / 2f;
		}
		float y = AvatarLoaderLogicSocket.AvatarScale.y;
		num *= y;
		float x = AvatarLoaderLogicSocket.AvatarScale.x;
		num2 *= x;
		SetHeight(num);
		SetRadius(num2);
	}

	public void SetHeight(float value)
	{
		height = value;
	}

	public float GetHeight()
	{
		return height;
	}

	public void SetRadius(float value)
	{
		radius = value;
	}

	public float GetRadius()
	{
		return radius;
	}

	public HashSet<uint> GetEnemyEntitiesInFrustum()
	{
		return null;
	}

	public void SetEnemyEntitiesInFrustum(HashSet<uint> entities)
	{
	}

	public void AddEnemyEntitiesInFrustum(uint entityId)
	{
		throw new NotImplementedException();
	}

	public bool IsMeshLoadComplete()
	{
		return AvatarLoaderLogicSocket?.LoadComplete ?? false;
	}

	protected override void InitVisible()
	{
		base.InitVisible();
	}

	protected override List<Renderer> GetAllRender()
	{
		if (AvatarLoaderLogicSocket != null && AvatarLoaderLogicSocket.LoadComplete && AvatarLoaderLogicSocket.IsWeaponLoadCompleted && (allRenders == null || allRenders.Count == 0))
		{
			if (allRenders == null)
			{
				allRenders = CollectionPool<List<Renderer>, Renderer>.Get();
			}
			List<Renderer> allRenderer = AvatarLoaderLogicSocket.MonsterMeshLoader.AllRenderer;
			foreach (Renderer item in allRenderer)
			{
				if (FilterXRayRender(item))
				{
					allRenders.Add(item);
				}
			}
			foreach (KeyValuePair<string, MonsterWeaponMeshLoader> item2 in AvatarLoaderLogicSocket.WeaponLoaderMap)
			{
				item2.Deconstruct(out var _, out var value);
				foreach (Renderer item3 in value.AllRenderer)
				{
					if (FilterXRayRender(item3))
					{
						allRenders.Add(item3);
					}
				}
			}
			_ = allRenderer.Count;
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
	}
}
