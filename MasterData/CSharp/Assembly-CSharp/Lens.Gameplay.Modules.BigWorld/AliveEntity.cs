using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Gameplay.Modules.BigWorld.Entity.Common.NetWork.Component;
using Gameplay.Modules.BigWorld.Entity.Common.State;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Gameplay.Modules.Service.BigWorld.FsmService;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.Service;
using Lens.Gameplay.Modules.BigWorld.Synchronizing;
using Pathfinding.RVO;
using ProtoBuf;
using Protocal.Cs;
using Protocal.ProtoID;
using SpaceNavigation;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveEntity : Entity, IEntitySyncs, ICombatNumericalUnit
{
	private IModel m_model;

	[NonSerialized]
	public new AliveData data;

	[NonSerialized]
	public new AliveHandler handler;

	public bool useUnityRootMotion;

	protected bool _gameobjectRecycle = true;

	public AsyncPhysicsQueryAbility asyncPhysicsQueryAbility;

	private List<INetworkUpdate> m_UpdateData = new List<INetworkUpdate>();

	protected List<INetwork> m_aliveNetworks = new List<INetwork>();

	public override string className => "AliveEntity";

	public IModel model
	{
		get
		{
			return m_model;
		}
		set
		{
			m_model = value;
			avatarBehaviour = m_model as AvatarBehaviour;
		}
	}

	public AvatarBehaviour avatarBehaviour { get; private set; }

	public BehaviourTreeOwner ai { get; set; }

	public FSMOwner fsm { get; set; }

	public DoMoveHandlerFactory movementProvider { get; set; }

	public ITransformSetProvider transformSetProvider { get; set; }

	public EAnimationType currentStateType { get; private set; }

	public string currentStateName => currentStateType.ToString();

	public RootMotionController rootMotionController { get; set; }

	public Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement characterMovement { get; private set; }

	public bool shouldSync
	{
		get
		{
			if (!data.isMainControl || data.controlProperty.background)
			{
				return false;
			}
			if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
			{
				return AzurWorld.Instance.OnlineMode != SceneMode.SceneModeMultiWorld;
			}
			return false;
		}
	}

	public virtual bool isAlive => data.aliveState == EEntityAliveState.Alive;

	public bool isReady { get; private set; }

	public BiologyAvatar biologyAvatar { get; private set; }

	public Quaternion LogicRotation
	{
		get
		{
			return data.transform.rotation;
		}
		set
		{
			data.transform.rotation = value;
		}
	}

	public Vector3 LogicForward => LogicRotation * Vector3.forward;

	public Vector3 LogicPosition
	{
		get
		{
			return data.transform.position;
		}
		set
		{
			data.transform.position = value;
		}
	}

	public MoveNetwork moveNetwork { get; private set; }

	public DamageNetwork damageNetwork { get; private set; }

	public BasicInfoNetwork basicInfoNetwork { get; private set; }

	public BattlePropertyNetWork battlePropertyNetWork { get; private set; }

	public BuffNetwork buffNetwork { get; private set; }

	public SkillNetwork skillNetwork { get; protected set; }

	public AttributeNetwork attributeNetwork { get; private set; }

	public FsmNetwork fsmNetwork { get; private set; }

	public PresentationNetwork presentationNetwork { get; private set; }

	public HitNetwork hitNetwork { get; private set; }

	public AliveStateNetwork aliveStateNetwork { get; private set; }

	public BulletNetWork bulletNetWork { get; protected set; }

	public AnimatorSyncNetwork animatorNetWork { get; protected set; }

	public KiBoVersusPvpBtNetwork kbVersusPvpBtNetwork { get; protected set; }

	internal EntityHandle CncBindHandle => _bindHandle;

	int ICombatNumericalUnit.entityId => data.entityId;

	int ICombatNumericalUnit.configId => data.configId;

	string ICombatNumericalUnit.configName => data.configName;

	int ICombatNumericalUnit.level => data.level;

	int ICombatNumericalUnit.playerId => data.playerId;

	int ICombatNumericalUnit.entityType => (int)data.entityType;

	int ICombatNumericalUnit.aliveState => (int)data.aliveState;

	int ICombatNumericalUnit.campType => (int)data.campType;

	bool ICombatNumericalUnit.isLocalLogic => data.isLocalLogic;

	int ICombatNumericalUnit.ownSkillId => data.ownSkillId;

	ICombatNumericalUnit ICombatNumericalUnit.owner => data.owner?.GetEntity<AliveEntity>();

	public int unitId
	{
		get
		{
			if (!(data.unitConfig != null))
			{
				return 0;
			}
			return data.unitConfig.id;
		}
	}

	float ICombatNumericalUnit.LocalHp => data.aliveProperty.LocalHp;

	float ICombatNumericalUnit.maxHp => data.aliveProperty.maxHp;

	float ICombatNumericalUnit.sp => data.aliveProperty.sp;

	float ICombatNumericalUnit.OverHeal => data.aliveProperty.OverHeal;

	float ICombatNumericalUnit.weaknessPoint => data.aliveProperty.weaknessPoint;

	float ICombatNumericalUnit.preBreakThreshold => data.aliveProperty.preBreakThreshold;

	bool ICombatNumericalUnit.forceBreak => data.aliveProperty.forceBreak;

	bool ICombatNumericalUnit.canBreak => data.controlProperty.canBreak;

	bool ICombatNumericalUnit.lockBreakWeakPoint => data.aliveProperty.lockBreakWeakPoint;

	int ICombatNumericalUnit.lockHpPercent => data.aliveProperty.lockHpPercent;

	int ICombatNumericalUnit.lockTotalHpPercent => data.aliveProperty.lockTotalHpPercent;

	int ICombatNumericalUnit.lockHpFullPercent => data.aliveProperty.lockHpFullPercent;

	int ICombatNumericalUnit.hpIndex => data.aliveProperty.hpIndex;

	int ICombatNumericalUnit.hpCount => data.aliveProperty.hpCount;

	int ICombatNumericalUnit.star
	{
		get
		{
			if (data is HeroData heroData)
			{
				return heroData.star;
			}
			if (data.owner != null)
			{
				HeroEntity entity = data.owner.GetEntity<HeroEntity>();
				if (entity != null)
				{
					return entity.data.star;
				}
			}
			return 0;
		}
	}

	int ICombatNumericalUnit.curSkillId => data.skillSyncInfo.curSkillId;

	float ICombatNumericalUnit.chargingTime => data.skillSyncInfo.chargingTime;

	IReadOnlyDictionary<int, int> ICombatNumericalUnit.consumePackElementCount => data.skillSyncInfo.consumePackElementCount;

	bool ICombatNumericalUnit.inWeakState => data.controlProperty.inWeakState;

	bool ICombatNumericalUnit.IsSummon => data.summonProperty.IsSummon();

	bool ICombatNumericalUnit.isDead
	{
		get
		{
			EEntityAliveState aliveState = data.aliveState;
			if (aliveState >= EEntityAliveState.OverHurt)
			{
				return aliveState <= EEntityAliveState.Dead;
			}
			return false;
		}
	}

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = (AliveData)data;
		this.handler = (AliveHandler)handler;
		this.data.changePlayerNetworkStateHandler.Add(OnChangePlayerNetworkStateHandler);
		base.Ctor(data, handler);
	}

	protected virtual void OnChangePlayerNetworkStateHandler()
	{
	}

	protected virtual async UniTask AddSkillSystem(CancellationToken? _token = null)
	{
		if (data.isMainControl)
		{
			RemoveSystem<RemoteAliveSkillSystem>();
			if (GetSystem<AliveSkillSystem>() == null)
			{
				await AddSystem(ClassManager.Get<AliveSkillSystem>(), _token);
			}
		}
		else
		{
			RemoveSystem<AliveSkillSystem>();
			if (GetSystem<RemoteAliveSkillSystem>() == null)
			{
				await AddSystem(ClassManager.Get<RemoteAliveSkillSystem>(), _token);
			}
		}
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		InitAllStates();
		AddService();
	}

	public override void OnBorn()
	{
		base.OnBorn();
		InitService();
		isReady = true;
		UpdateNetWork();
		TryApplyRemoteSyncAnimState();
		EntityManager.entityOnBornHandler?.Invoke(_bindHandle);
	}

	private void TryApplyRemoteSyncAnimState()
	{
		string remoteSyncAnimStateName = data.remoteSyncAnimStateName;
		if (string.IsNullOrEmpty(remoteSyncAnimStateName))
		{
			return;
		}
		data.remoteSyncAnimStateName = null;
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator = data.animator;
		if (!(animator == null))
		{
			RuntimeAnimatorControllerLayer runtimeAnimatorControllerLayer = animator.runtimeAnimatorController?.GetRuntimeLayer(0);
			if (runtimeAnimatorControllerLayer != null && runtimeAnimatorControllerLayer.HasMotionState(remoteSyncAnimStateName))
			{
				animator.Play(remoteSyncAnimStateName, 0);
			}
		}
	}

	public override void WaitDelete()
	{
		data.isWaitDelete = true;
		if (model != null)
		{
			Vector3 localScale = model.transform.localScale;
			model.transform.SetParent(null);
			model.transform.localScale = localScale;
		}
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await base.InitSystem(_token);
		await AddSystem(ClassManager.Get<EntitySoundSystem>(), _token);
		SetCollisionResponseCallback();
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		data.SetSelfTimeScale(1f);
		if (model != null && data != null && data.unitConfig != null)
		{
			data.transform.localScale = data.GetModelScale();
		}
		model.entityId = data.entityId;
		model.entityType = data.entityType;
		avatarBehaviour.entityAgent.entityId = data.entityId;
		avatarBehaviour.entityAgent.entityType = data.entityType;
		if (model != null)
		{
			model.useCustomRootMotion = true;
		}
		if (asyncPhysicsQueryAbility == null)
		{
			asyncPhysicsQueryAbility = ClassManager.Get<AsyncPhysicsQueryAbility>();
		}
		biologyAvatar = model?.Get<BiologyAvatar>();
		if ((bool)biologyAvatar)
		{
			biologyAvatar.entityId = data.entityId;
			biologyAvatar.SetLodPreOffset(0);
			RefreshLod();
		}
		ICollider collider = model as ICollider;
		InitCollider(collider);
		EntityHandle modelColliderEntity = GetCollierEntityHandle();
		PreciseCollision preciseCollision = model.Get<PreciseCollision>();
		collider?.GetAllCollider((Collider p, int colliderIndex) =>
		{
			PreciseCollisionAttribute attribute = new PreciseCollisionAttribute
			{
				colliderIndex = colliderIndex,
				entityHandle = modelColliderEntity,
				collisionType = ((!(preciseCollision == null)) ? preciseCollision.GetPreciseCollisionType(p) : PreciseCollisionType.Head)
			};
			p.enabled = true;
			CollisionManager.ColliderCreated(p, attribute);
		});
		await base.InitCom(_token);
	}

	public void RefreshLod()
	{
		if (!data.isMainControl && (bool)biologyAvatar)
		{
			int otherPlayerLodOffset = AvatarLodUtility.OtherPlayerLodOffset;
			biologyAvatar.SetLodPreOffset(otherPlayerLodOffset);
		}
	}

	protected virtual EntityHandle GetCollierEntityHandle()
	{
		return _bindHandle;
	}

	protected virtual void InitCollider(ICollider modelCollider)
	{
		if (data.entityType != EEntityType.Hero && data.entityType != EEntityType.NPC && data.entityType != EEntityType.KiBoNpcEntity && data.entityType != EEntityType.PhotoEntity && data.entityType != EEntityType.UIHeroEntity && data.entityType != EEntityType.KiBoAiFriend && data.entityType != EEntityType.KiBoRingNpcEntity && data.entityType != EEntityType.Monster)
		{
			return;
		}
		if (modelCollider != null && !modelCollider.HasCollier())
		{
			CapsuleCollider capsuleCollider = modelCollider.AddCollider<CapsuleCollider>(null, isTrigger: false);
			List<float> colliderList = TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetData(data.unitConfig.id).colliderList;
			float x = 0f;
			float y = 0.8f;
			float z = 0f;
			float num = 0.3f;
			float num2 = 1.6f;
			if (colliderList != null && colliderList.Count == 4)
			{
				x = colliderList.get_Item(0);
				y = colliderList.get_Item(3) / 2f;
				z = colliderList.get_Item(1);
				num = colliderList.get_Item(2);
				num2 = colliderList.get_Item(3);
			}
			capsuleCollider.enabled = true;
			capsuleCollider.center = new Vector3(x, y, z);
			if (num > num2 / 2f)
			{
				num = num2 / 2f;
			}
			capsuleCollider.radius = num;
			capsuleCollider.height = num2;
		}
		if (transform.rigidbody != null)
		{
			transform.rigidbody.mass = 1f;
			transform.rigidbody.interpolation = RigidbodyInterpolation.None;
		}
	}

	public virtual void PauseAI()
	{
		if (ai == null)
		{
			GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
			graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
			graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Pause;
			Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
			ClassManager.Free(graphOwnerOperateData);
		}
		else
		{
			ai.PauseBehaviour();
		}
	}

	public virtual void ResumeAI()
	{
		if (ai == null)
		{
			GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
			graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
			graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Resume;
			Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
			ClassManager.Free(graphOwnerOperateData);
		}
		else
		{
			ai.StartBehaviour();
		}
	}

	public virtual void RemoveAI()
	{
		if (!(ai == null))
		{
			ai.PauseBehaviour();
			RemoveSystem<AliveGraphSystem>();
		}
	}

	public virtual void InitMoveType()
	{
		FsmGlobalData globalData = state.globalData;
		state.SetInteger(globalData.CurrentMoveType, (int)data.controlProperty.currentMoveType);
		state.SetBool(globalData.CanWaterSurface, data.controlProperty.CanWaterSurface);
		state.SetBool(globalData.CanGround, data.controlProperty.CanGround);
		state.SetBool(globalData.CanAir, data.controlProperty.CanAir);
		data.animator.SetInteger(AnimParamHash.CurrentMoveType, (int)data.controlProperty.currentMoveType);
		data.animator.SetBool(AnimParamHash.CanWaterSurface, data.controlProperty.CanWaterSurface);
		data.animator.SetBool(AnimParamHash.CanGround, data.controlProperty.CanGround);
		data.animator.SetBool(AnimParamHash.CanAir, data.controlProperty.CanAir);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		UpdateSummonAgent();
		UpdateService();
		asyncPhysicsQueryAbility?.Update();
	}

	public bool IsInCollisionArea()
	{
		return WorldSceneManager.IsInCollisionArea(transform.GetRawTransform());
	}

	protected void UpdateSummonAgent()
	{
		data.summonProperty.summonAgent?.UpdateSummon(TimeManager.localDeltaTime);
	}

	public override void OnLateFixedUpdate()
	{
		if (characterMovement != null && rootMotionController != null)
		{
			base.OnLateFixedUpdate();
		}
	}

	public override void OnDying()
	{
		base.OnDying();
		if (data.corpseTime <= 0)
		{
			data.SetAliveState(EEntityAliveState.Dead);
		}
	}

	public override void OnReset()
	{
		isReady = false;
		DisposeService();
		if (!data.active || !data.controlProperty.show)
		{
			SetActive(active: true, EntityVisibleData.EEntityVisibleSourceType.ResetEntity, EEffectHiddenType.BackGround, 99);
		}
		data.changePlayerNetworkStateHandler.Remove(OnChangePlayerNetworkStateHandler);
		base.OnReset();
		if (Macro.BATTLEMEMORY_OPT_VALUE && data.animator != null)
		{
			data.animator.ClearAnimator();
			data.SetAnimator(null);
		}
		(model as ICollider)?.GetAllCollider((Collider p) =>
		{
			p.enabled = true;
			CollisionManager.RemoveCollider(p);
		});
		if (model != null)
		{
			BiologyAvatar biologyAvatar = model.Get<BiologyAvatar>();
			if ((bool)biologyAvatar)
			{
				biologyAvatar.SetStarColor(0);
				biologyAvatar.SetLodPreOffset(0);
				biologyAvatar.ResetAllPartBlockData();
			}
			ModelManager.Free(model, -1, null, _gameobjectRecycle);
			model = null;
		}
		characterMovement = null;
		ClassManager.Free(asyncPhysicsQueryAbility);
		asyncPhysicsQueryAbility = null;
		ai = null;
		data = null;
		handler = null;
	}

	public override void ResetAttr(bool refreshSkillData)
	{
		base.ResetAttr(refreshSkillData);
	}

	public override void OnDead()
	{
		base.OnDead();
		data.summonProperty.summonAgent?.OnDead();
	}

	public override void Transmit(ETransmitType type, ITransmitArgs args)
	{
		if (!IsValid())
		{
			MJLog.LogError("[逻辑错误] 请排查对应调用堆栈, 不可向已经回池的Entity派发事件", ELogModule.Entity);
			return;
		}
		base.Transmit(type, args);
		data.summonProperty.summonAgent?.OnTransmit(type, args);
	}

	public void ClearGameObjectActive(EntityVisibleData.EEntityVisibleSourceType sourceType, int prority = 0)
	{
		data.transform.gameObject.SetActive(value: true);
	}

	public virtual void SetGameObjectActive(bool active, EntityVisibleData.EEntityVisibleSourceType sourceType, int priority = 0)
	{
	}

	[BlackList]
	public virtual void SetLogicActive(bool active, EntityVisibleData.EEntityVisibleSourceType sourceType, int priority = 0, int operaCount = 1)
	{
		bool logicActive = data.controlProperty.logicActive;
		data.controlProperty.SetLogicActive(active, sourceType, priority, operaCount);
		data.SetActive(data.controlProperty.logicActive);
		int num = (active ? 1 : 0);
		data.SetSelfTimeScale(num);
		RefreshRVOController();
		handler?.onLogicActiveChangeHandler?.Invoke(data.controlProperty.logicActive);
		if (logicActive && !data.controlProperty.logicActive)
		{
			EntityManager.entityLogicDisabledHandler?.Invoke(BindHandle);
		}
	}

	[BlackList]
	public virtual void SetActive(bool active, EntityVisibleData.EEntityVisibleSourceType sourceType, EEffectHiddenType hiddenType = EEffectHiddenType.BackGround, int priority = 0, int operaCount = 1)
	{
		SetLogicActive(active, sourceType, priority, operaCount);
		SetObjActive(active, sourceType, hiddenType, priority);
	}

	[BlackList]
	public virtual void SetObjActive(bool active, EntityVisibleData.EEntityVisibleSourceType sourceType, EEffectHiddenType hiddenType = EEffectHiddenType.BackGround, int priority = 0, int operaCount = 1)
	{
		data.controlProperty.SetShow(active, sourceType, priority, operaCount);
		data.controlProperty.SetBackground(sourceType, !data.controlProperty.show);
		Transmit(ETransmitType.ChangeModelActiveState, null);
		SetEffectActive(!active, hiddenType);
		handler?.onShowActiveChangeHandler?.Invoke(data.controlProperty.show, data.entityId);
	}

	[BlackList]
	public virtual void SetColliderAndViewActive(bool active, EntityVisibleData.EEntityVisibleSourceType sourceType, EEffectHiddenType hiddenType = EEffectHiddenType.BackGround, int priority = 0, int operaCount = 1)
	{
		SetColliderActive(active, sourceType, priority, operaCount);
		SetObjActive(active, sourceType, hiddenType, priority);
	}

	[BlackList]
	public void ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType sourceType, EEffectHiddenType hiddenType = EEffectHiddenType.BackGround, int priority = 0)
	{
		data.controlProperty.ClearShowSourceType(sourceType, priority);
		data.controlProperty.SetBackground(sourceType, !data.controlProperty.show);
		Transmit(ETransmitType.ChangeModelActiveState, null);
		SetEffectActive(!data.controlProperty.show, hiddenType, resetHiddenType: true);
		handler?.onShowActiveChangeHandler?.Invoke(data.controlProperty.show, data.entityId);
	}

	[BlackList]
	public virtual void SetEffectActive(bool hide, EEffectHiddenType hiddenType = EEffectHiddenType.BackGround, bool resetHiddenType = false)
	{
		if (hiddenType == EEffectHiddenType.None)
		{
			return;
		}
		using EffectChangeActiveArgs args = ClassManager.Get<EffectChangeActiveArgs>().Init(hide, hiddenType, resetHiddenType);
		Transmit(ETransmitType.EffectChangeActive, args);
		handler?.onEffecyHideDataChange?.Invoke();
	}

	[BlackList]
	public void SetPassiveSkillEffectVisible(bool active)
	{
		data.controlProperty.SetPassiveSkillEffectVisible(active);
	}

	[BlackList]
	public virtual void SetColliderActive(bool active, EntityVisibleData.EEntityVisibleSourceType sourceType = EntityVisibleData.EEntityVisibleSourceType.None, int priority = 0, int operaCount = 1)
	{
		data.controlProperty.SetColliderActive(active, sourceType, priority, operaCount);
		handler?.onColliderActiveChangeHandler?.Invoke(data.controlProperty.colliderActive);
		RefreshRVOController();
	}

	[BlackList]
	public void ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType sourceType, int priority = 0)
	{
		data.controlProperty.ClearColliderSourceType(sourceType, priority);
		handler?.onColliderActiveChangeHandler?.Invoke(data.controlProperty.colliderActive);
		RefreshRVOController();
	}

	public void ClearLogicSourceType(EntityVisibleData.EEntityVisibleSourceType sourceType, int priority = 0)
	{
		bool logicActive = data.controlProperty.logicActive;
		data.controlProperty.ClearLogicSourceType(sourceType, priority);
		handler?.onLogicActiveChangeHandler?.Invoke(data.controlProperty.logicActive);
		if (logicActive && !data.controlProperty.logicActive)
		{
			EntityManager.entityLogicDisabledHandler?.Invoke(BindHandle);
		}
	}

	public virtual void SetAnimatorInfo()
	{
		data.animator.cullingMode = AnimatorCullingMode.CullCompletely;
		data.animator.SetOverrideTypeId(0);
		data.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Manual;
		data.animator.useLod = false;
	}

	public void PlayAnimation(string name)
	{
		data.animator?.Play(name);
	}

	public virtual void SetAnimatorFloat(int parameterName, float value)
	{
		data.animator.SetFloat(parameterName, value);
	}

	public virtual void SetAnimatorInteger(int parameterName, int value)
	{
		data.animator.SetInteger(parameterName, value);
	}

	public virtual void SetAnimatorBool(int parameterName, bool value)
	{
		data.animator.SetBool(parameterName, value);
	}

	public virtual float GetAnimatorFloat(int parameterName)
	{
		return data.animator.GetFloat(parameterName);
	}

	public virtual int GetAnimatorInteger(int parameterName)
	{
		return data.animator.GetInteger(parameterName);
	}

	public virtual bool GetAnimatorBool(int parameterName)
	{
		return data.animator.GetBool(parameterName);
	}

	public virtual void Play(string stateName, int layerIndex = -1, float normalizedTime = float.NegativeInfinity, bool checkSameState = true)
	{
		data.animator.Play(stateName, layerIndex, normalizedTime, enablePoseMatching: true, checkSameState);
	}

	public virtual void PlayInFixedTime(string stateName, int layerIndex = -1, float fixedTime = float.NegativeInfinity)
	{
		data.animator.PlayInFixedTime(stateName, layerIndex, fixedTime);
	}

	public virtual void CrossFade(string stateName, int layerIndex = -1, float normalizedOffsetTime = 0f, float dValue = 0f)
	{
		data.animator.CrossFade(stateName, layerIndex, normalizedOffsetTime, dValue);
	}

	public virtual void CrossFade(string stateName, float normalizedTransitionTime, int layerIndex = -1, float normalizedOffsetTime = 0f, float dValue = 0f)
	{
		if (!(data.animator == null))
		{
			data.animator.CrossFade(stateName, normalizedTransitionTime, layerIndex, normalizedOffsetTime, dValue);
		}
	}

	public virtual void CrossFadeInFixedTime(string stateName, int layerIndex = -1, float fixedOffsetTime = 0f, float dValue = 0f)
	{
		data.animator.CrossFadeInFixedTime(stateName, layerIndex, fixedOffsetTime, dValue);
	}

	public virtual void CrossFadeInFixedTime(string stateName, float fixedTransitionTime, int layerIndex = -1, float normalizedOffsetTime = 0f, float dValue = 0f)
	{
		data.animator.CrossFadeInFixedTime(stateName, fixedTransitionTime, layerIndex, normalizedOffsetTime, dValue);
	}

	public void ForceStopAnim()
	{
		ControlProperty.EMoveType currentMoveType = data.controlProperty.currentMoveType;
		state.ForceChangeState(currentMoveType switch
		{
			ControlProperty.EMoveType.Air => EFsmStateType.IdleAir, 
			ControlProperty.EMoveType.WaterSurface => EFsmStateType.IdleWater, 
			_ => EFsmStateType.Idle, 
		});
		data.animator.CrossFade(WorldConst.AnimationStateName.GetIdleStateName(currentMoveType));
	}

	public void ClearAllAnimClip()
	{
		AnimatorControllerManager.ClearClips(data.controllerHash, data.entityId);
	}

	public virtual void HandlePlayerInput_RemoteControlled()
	{
	}

	public virtual void HandlePlayerInput()
	{
		if (data.controlProperty.movementDirectionType == EMovementDirectionType.RemoteControlled || data.controlProperty.movementDirectionType == EMovementDirectionType.AI)
		{
			return;
		}
		state.globalData.movementDirection = Vector3.zero;
		if (data.controlProperty.movementDirectionType == EMovementDirectionType.Rocker || data.controlProperty.movementDirectionType == EMovementDirectionType.Rail || data.controlProperty.movementDirectionType == EMovementDirectionType.OperaReplay)
		{
			EntityHandle player = GetPlayer();
			if (EntityManager.ControllingEntity == null || EntityManager.ControllingEntity.entity.data.entityId != data.entityId)
			{
				state.globalData.movementInput = Vector2.zero;
			}
			else
			{
				state.globalData.movementInput = player.GetEntity<PlayerEntity>().data.playerMoveAxis;
			}
			if (data.controlProperty.movementDirectionType == EMovementDirectionType.OperaReplay)
			{
				state.globalData.movementInput = player.GetEntity<PlayerEntity>().data.playerMoveAxis;
			}
			state.globalData.movementDirection.x = state.globalData.movementInput.x;
			state.globalData.movementDirection.z = state.globalData.movementInput.y;
			if (state.globalData.overrideInputRelativeForward || data.controlProperty.movementDirectionType == EMovementDirectionType.OperaReplay)
			{
				state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(state.globalData.inputRelativeForward);
			}
			else
			{
				state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(CameraManager.mainCamera.transform, state.globalData.limitInputPlanar);
			}
			if (data.controlProperty.interruptSkill && data.controlProperty.CanForceReceiveInputType(EInputEventType.Move) && state.globalData.movementDirection.magnitude > 0f)
			{
				using SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
				skillEventTransmitArgs.type = ESkillEventType.InterruptSkill;
				skillEventTransmitArgs.inputControlType = EInputEventType.Move;
				Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
			}
		}
		else if (data.controlProperty.movementDirectionType == EMovementDirectionType.NavAgent)
		{
			NavMeshAgent navmeshAgent = data.characterControlProperty.navmeshAgent;
			INavigator navigator = data.characterControlProperty.navigator;
			if (navmeshAgent != null && navmeshAgent.InPathing)
			{
				state.globalData.movementDirection = Vector3.forward;
				if (state.globalData.overrideInputRelativeForward)
				{
					state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(state.globalData.inputRelativeForward);
				}
				else
				{
					state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(navmeshAgent.nextPathPoint - transform.position, state.globalData.limitInputPlanar);
				}
			}
			else if (navigator != null && navigator.IsRunning() && navigator.StateCheckAndChange(_bindHandle))
			{
				state.globalData.movementDirection = Vector3.forward;
				if (state.globalData.overrideInputRelativeForward)
				{
					state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(state.globalData.inputRelativeForward);
				}
				else if (navigator.GetVelocity() <= 0f)
				{
					state.globalData.movementDirection = Vector3.zero;
				}
				else
				{
					state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(navigator.GetDirection(), state.globalData.limitInputPlanar);
				}
			}
		}
		else if (data.controlProperty.movementDirectionType == EMovementDirectionType.LocalControlled)
		{
			Vector3 targetDir = state.globalData.airWallRepatriateFsmArgs.targetDir;
			state.globalData.movementDirection += Vector3.right * 0f;
			state.globalData.movementDirection += Vector3.forward * 1f;
			state.globalData.movementDirection = state.globalData.movementDirection.relativeTo(targetDir);
		}
		data.inputVector = state.globalData.movementDirection.ToVector2XZ();
		if (!data.controlProperty.canMove)
		{
			state.globalData.movementDirection = Vector3.zero;
		}
		data.characterControlProperty.SetMovementDirection(state.globalData.movementDirection);
		data.moveProperty.SetMoveDirection(state.globalData.movementDirection);
	}

	public virtual void UpdateStateParameter_localControlled()
	{
	}

	public virtual void UpdateStateParameter_RemoteControlled()
	{
	}

	public virtual Quaternion GetRootMotionDeltaRotation(float deltaTime)
	{
		if (useUnityRootMotion)
		{
			return rootMotionController.ConsumeRootMotionRotation();
		}
		return data.animator.GetCurrentDeltaRotation(deltaTime);
	}

	public virtual Quaternion GetRootMotionDeltaRotation(float offsetTime, float deltaTime)
	{
		if (useUnityRootMotion)
		{
			return rootMotionController.ConsumeRootMotionRotation();
		}
		return data.animator.GetCurrentDeltaRotation(offsetTime, deltaTime);
	}

	public virtual Quaternion GetAccumulatedRootRotation()
	{
		if (useUnityRootMotion)
		{
			return Quaternion.identity;
		}
		return data.animator.GetAccumulatedRootRotation();
	}

	public virtual Vector3 GetRootMotionVelocity(float deltaTime)
	{
		if (useUnityRootMotion)
		{
			return rootMotionController.ConsumeRootMotionVelocity(deltaTime);
		}
		return data.GetModelScale().x * rootMotionController.offsetValue * data.animator.GetCurrentDeltaVelocity(deltaTime);
	}

	public virtual Vector3 GetRootMotionVelocity(float offsetTime, float deltaTime)
	{
		if (useUnityRootMotion)
		{
			return rootMotionController.ConsumeRootMotionVelocity(deltaTime);
		}
		return data.GetModelScale().x * rootMotionController.offsetValue * data.animator.GetCurrentDeltaVelocity(offsetTime, deltaTime);
	}

	public float GetStateRootMotionSpeedNoScale(string stateName)
	{
		return data.animator.GetStateRootMotionSpeed(stateName) * rootMotionController.offsetValue;
	}

	public float GetRootMotionAverageSpeedNoScale()
	{
		return data.animator.GetRootMotionAverageSpeed(ignoreWeight: false) * rootMotionController.offsetValue;
	}

	public float GetRootMotionAverageSpeedNoScaleNoAniSpeed()
	{
		return data.animator.GetRootMotionAverageSpeed(ignoreWeight: false, ingoreAniSpeed: true) * rootMotionController.offsetValue;
	}

	public float GetRootMotionAverageSpeedNoScale(float velocityReviseRatio)
	{
		return GetRootMotionAverageSpeedNoScale() * velocityReviseRatio;
	}

	public float GetRootMotionAverageSpeedNoScaleNoAniSpeed(float velocityReviseRatio)
	{
		return GetRootMotionAverageSpeedNoScaleNoAniSpeed() * velocityReviseRatio;
	}

	public float GetStateRootMotionSpeed(string stateName, float scale)
	{
		return data.animator.GetStateRootMotionSpeed(stateName) * rootMotionController.offsetValue * scale;
	}

	public float GetStateRootMotionSpeed(string stateName, float scale, float velocityReviseRatio)
	{
		return GetStateRootMotionSpeed(stateName, scale) * velocityReviseRatio;
	}

	public float GetStateRootMotionSpeed(float scale)
	{
		return data.animator.GetRootMotionAverageSpeed(ignoreWeight: true) * rootMotionController.offsetValue * scale;
	}

	public float GetTheoreticalSpeedNoScale(float fixedVelocity, float velocityReviseRatio)
	{
		return fixedVelocity * velocityReviseRatio;
	}

	public float GetTheoreticalSpeed(float fixedVelocity, float velocityReviseRatio, float scale)
	{
		return GetTheoreticalSpeedNoScale(fixedVelocity, velocityReviseRatio) * scale;
	}

	public float GetAnimationSpeed(string stateName, float fixedVelocity, float velocityReviseRatio)
	{
		float stateRootMotionSpeedNoScale = GetStateRootMotionSpeedNoScale(stateName);
		if (stateRootMotionSpeedNoScale == 0f || fixedVelocity < 0f)
		{
			return velocityReviseRatio;
		}
		return GetTheoreticalSpeedNoScale(fixedVelocity, velocityReviseRatio) / stateRootMotionSpeedNoScale;
	}

	public float GetAnimationSpeed(float rootMotionSpeed, float fixedVelocity, float velocityReviseRatio)
	{
		if (rootMotionSpeed == 0f || fixedVelocity < 0f)
		{
			return velocityReviseRatio;
		}
		return GetTheoreticalSpeedNoScale(fixedVelocity, velocityReviseRatio) / rootMotionSpeed;
	}

	public virtual void SetMovementControlType(EMovementDirectionType type)
	{
		data.controlProperty.SetMovementDirectionType(type);
		state.UpdateMovementDirectionType();
	}

	public virtual void MoveToLocation(Vector3 pos, Action arriveCallback, float speed = 3.5f)
	{
	}

	public virtual void MoveToLocationWithNavMesh(Vector3 pos, Action arriveCallback)
	{
	}

	public void SetCharacterMovementLod(EcMovementLod lod)
	{
		if (characterMovement != null)
		{
			characterMovement.SetCMovementLod(lod);
		}
	}

	public void SetWorldPosition(Vector3 worldPos)
	{
		Vector3 position = worldPos - UniversalRenderPipeline.rootNode.position;
		if (characterMovement != null)
		{
			characterMovement.SetPosition(worldPos);
		}
		else
		{
			data.SetPosition(position);
		}
	}

	public void SetPosition(Vector3 pos, bool forceMovement = false)
	{
		if (characterMovement != null)
		{
			characterMovement.SetPosition(pos + UniversalRenderPipeline.rootNode.position, data.active);
			if (forceMovement)
			{
				characterMovement.ForceMovement();
			}
		}
		else
		{
			data.SetPosition(pos);
		}
	}

	public virtual bool SafeSetPosition(Vector3 pos, bool forceMovement = false, bool forceToGround = false)
	{
		if (PhysicalUtility.CheckPosIsValid(pos, out var target, 1.5f, forceToGround))
		{
			SetPosition(target, forceMovement);
			return true;
		}
		return false;
	}

	public void SetGroundPosition(Vector3 pos)
	{
		Vector3 vector = pos + UniversalRenderPipeline.rootNode.position;
		Vector3 vector2 = vector;
		bool flag;
		RaycastHit hitInfo;
		if (transform.GetRawTransform().TryGetComponent<CapsuleCollider>(out var component))
		{
			Vector3 vector3 = vector + component.center;
			flag = Physics.CapsuleCast(vector3, vector3, component.radius, Vector3.down, out hitInfo, 10f);
		}
		else
		{
			flag = Physics.Raycast(vector, Vector3.down, out hitInfo, 10f);
		}
		vector2 = ((!flag) ? vector : hitInfo.point);
		SetPosition(vector2 - UniversalRenderPipeline.rootNode.position);
	}

	public void SetDeltaPos(Vector3 deltaPos, float dtime)
	{
		if (characterMovement != null)
		{
			Translate(deltaPos, dtime, accumulatedVelocity: false);
		}
		else
		{
			data.SetPosition(data.transform.position + deltaPos);
		}
	}

	public void SetAngles(Vector3 angle)
	{
		SetRotation(Quaternion.Euler(angle));
	}

	public void SetRotation(Quaternion rot)
	{
		if (characterMovement != null)
		{
			characterMovement.SetRotation(rot);
		}
		else
		{
			data.SetRotation(rot);
		}
	}

	public void SetEuler(Vector3 rot)
	{
		SetRotation(Quaternion.Euler(rot));
	}

	public void SetScale(Vector3 scale)
	{
		data.SetLocalScale(scale);
		if (characterMovement != null)
		{
			characterMovement.ResetDimensions();
		}
	}

	public void SetSize(float size)
	{
		data.SetLocalScale(new Vector3(size, size, size));
		if (characterMovement != null)
		{
			characterMovement.ResetDimensions();
		}
	}

	public void Rotate(Vector3 vector)
	{
		if (characterMovement != null)
		{
			characterMovement.SetRotation(Quaternion.Euler(vector));
		}
		else
		{
			data.transform.Rotate(vector);
		}
	}

	public void Rotate(Quaternion rot)
	{
		if (transformSetProvider != null)
		{
			transformSetProvider.Rotate(rot);
		}
		else
		{
			data.transform.rotation *= rot;
		}
	}

	public virtual void Translate(Vector3 velocity, float _deltatTime = -1f, bool accumulatedVelocity = true, bool ignoreGlobalTimeScale = false)
	{
		if (data.isMainControl)
		{
			float num = ((_deltatTime > 0f) ? _deltatTime : deltaTime);
			if (state != null)
			{
				state.Translate(velocity, accumulatedVelocity, num);
			}
			else
			{
				data.transform.Translate(velocity * num, Space.World);
			}
		}
	}

	public Vector3 TranslateTransform(Vector3 velocity, float _deltatTime, bool accumulatedVelocity, bool applyToTransform = true)
	{
		if (!data.isMainControl)
		{
			return LogicPosition;
		}
		float num = ((_deltatTime > 0f) ? _deltatTime : deltaTime);
		Vector3 zero = Vector3.zero;
		if (state != null)
		{
			return state.TranslateTransform(velocity, accumulatedVelocity, num, applyToTransform);
		}
		data.transform.Translate(velocity * num, Space.World);
		return data.transform.position;
	}

	public void UpdateRotation()
	{
		if (state != null)
		{
			state.UpdateRotation();
		}
	}

	public void TranslateWithRVO(Vector3 velocity, bool accumulatedVelocity = true, bool ignoreGlobalTimeScale = false)
	{
		if (state != null)
		{
			float num = data.deltaTime;
			state.Translate(velocity, accumulatedVelocity, num);
		}
		else
		{
			data.transform.Translate(velocity, Space.World);
		}
	}

	public void TranslateTo(Vector3 target, bool accumulatedVelocity = true)
	{
		Vector3 velocity = target / deltaTime;
		Translate(velocity, deltaTime, accumulatedVelocity);
	}

	public EntityHandle GetPlayer()
	{
		if (this is PlayerEntity)
		{
			return _bindHandle;
		}
		EntityHandle player = EntityManager.GetPlayer(data.playerId);
		if (player == null && this is HeroEntity && (data as HeroData).IsAIControl)
		{
			return EntityManager.MainPlayer;
		}
		return player;
	}

	private void InitAllStates()
	{
	}

	protected virtual void SetCollisionResponseCallback()
	{
		if ((bool)characterMovement)
		{
			characterMovement.collisionResponseCallback = OnCollisionResponseCallback;
		}
	}

	private bool OnCollisionResponseCallback(Collider collider)
	{
		if (data.moveProperty.cantPushCounter)
		{
			return false;
		}
		AliveEntity aliveEntity = CollisionManager.GetEntityFromCollider(collider).entityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity == null || aliveEntity.characterMovement == null)
		{
			return false;
		}
		if (aliveEntity.data.moveProperty.cantBePushedCounter)
		{
			return false;
		}
		return CheckMask(aliveEntity.data.collisionType, ECollisionDefinitionType.CanPush);
	}

	public bool CheckMask(int passiveType, ECollisionDefinitionType type)
	{
		return CollisionManager.CheckMask(passiveType, type, data);
	}

	public void EnableRimLightEffect(bool enable, float fadeTime, float lightTime, float blackTime, float minValue, float maxValue, float power)
	{
		using RimEffectArgs rimEffectArgs = ClassManager.Get<RimEffectArgs>();
		rimEffectArgs.enable = enable;
		rimEffectArgs.fadeTime = fadeTime;
		rimEffectArgs.lightTime = lightTime;
		rimEffectArgs.blackTime = blackTime;
		rimEffectArgs.minValue = minValue;
		rimEffectArgs.maxValue = maxValue;
		rimEffectArgs.power = power;
		Transmit(ETransmitType.RimEffect, rimEffectArgs);
	}

	public void PlaySolveEffect(float solveTime, float delaySolveTime, bool show, Action start = null, Action end = null)
	{
		using DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
		dissolveArgs.dissolveTime = solveTime;
		dissolveArgs.delaySolveTime = delaySolveTime;
		dissolveArgs.isShow = show;
		dissolveArgs.startCallback = start;
		dissolveArgs.endCallback = end;
		Transmit(ETransmitType.DyingDissolve, dissolveArgs);
	}

	public void GraduallyFade(bool visible, float duration, Action onEnd = null)
	{
		using GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
		graduallyFadeArgs.visible = visible;
		graduallyFadeArgs.duration = duration;
		graduallyFadeArgs.endCallback = onEnd;
		Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
	}

	public void ForceGraduallyFadeEnd()
	{
		Transmit(ETransmitType.ForceGraduallyFadeEnd, null);
	}

	public void SetCurrentMoveType(ControlProperty.EMoveType moveType, bool isForce = false)
	{
		if (isForce || data.controlProperty.currentMoveType != moveType)
		{
			if (moveType != ControlProperty.EMoveType.Air && moveType != ControlProperty.EMoveType.WaterSurface)
			{
				characterMovement.constrainToGround = true;
				data.controlProperty.SetCanUseGravity(canUseGravity: true);
			}
			data.controlProperty.currentMoveType = moveType;
			state.SetInteger(state.globalData.CurrentMoveType, (int)data.controlProperty.currentMoveType);
			data.animator.SetInteger(AnimParamHash.CurrentMoveType, (int)data.controlProperty.currentMoveType);
			RefreshRVOController();
		}
	}

	protected void InitRVOController()
	{
		Transform transform = model.transform.FindChildRecursive("RVO", 1);
		if (!transform)
		{
			transform = new GameObject("RVO").transform;
			transform.Reset(model.transform, isResetScale: true);
		}
		transform.gameObject.SetActive(value: true);
		RVOController orAddComponent = transform.gameObject.GetOrAddComponent<RVOController>();
		CapsuleCollider component = base.transform.gameObject.GetComponent<CapsuleCollider>();
		if ((bool)component)
		{
			Vector3 center = component.center;
			center.y = 0f;
			transform.localPosition = center;
			orAddComponent.height = component.height;
			orAddComponent.center = orAddComponent.height * 0.5f;
			orAddComponent.radius = component.radius + 0.2f;
		}
		else
		{
			transform.localPosition = Vector3.zero;
			orAddComponent.radius = 0.8f;
			orAddComponent.center = 1f;
			orAddComponent.height = 2f;
		}
		if (data is MonsterData { IsWorldMonster: not false })
		{
			orAddComponent.radius += 0.1f;
			orAddComponent.agentTimeHorizon = 1.5f;
		}
		SpaceRVOAgent spaceRVOAgent = transform.gameObject.GetComponent<SpaceRVOAgent>();
		if (data.controlProperty.CanAir)
		{
			if ((object)spaceRVOAgent == null)
			{
				spaceRVOAgent = transform.gameObject.AddComponent<SpaceRVOAgent>();
			}
			spaceRVOAgent.radius = orAddComponent.radius;
		}
		data.SetRVOController(orAddComponent, spaceRVOAgent);
		AzurWorld.RVOMgr.RefreshRVOCtrl(orAddComponent, (EColliderDefinitionType)data.collisionType);
		RefreshRVOController();
	}

	protected void RefreshRVOController()
	{
		bool colliderActive = data.controlProperty.colliderActive;
		ControlProperty.EMoveType currentMoveType = data.controlProperty.currentMoveType;
		if ((bool)(UnityEngine.Object)(object)data.RVOCtrl)
		{
			((Behaviour)(object)data.RVOCtrl).enabled = (currentMoveType != ControlProperty.EMoveType.Air) & colliderActive;
		}
		if ((bool)data.SpaceRVOAgent)
		{
			data.SpaceRVOAgent.enabled = (currentMoveType == ControlProperty.EMoveType.Air) & colliderActive;
		}
	}

	public void SetCharacterMovement(Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement characterMovement)
	{
		this.characterMovement = characterMovement;
	}

	public void AsyncGroundCheck()
	{
		characterMovement.AsyncGroundCheck();
	}

	public void OnSetStarColor(int starColorId)
	{
		BiologyAvatar biologyAvatar = model?.Get<BiologyAvatar>();
		if (!(biologyAvatar == null))
		{
			biologyAvatar.SetStarColor(starColorId);
		}
	}

	public void StopSkill()
	{
	}

	public void CaptureSnapshot()
	{
	}

	[Obsolete("此接口弃用")]
	public void SendMessage(CSProtoIDType protoId, IExtensible data = null, OnNetMsgCallback callback = null, bool isMask = true, NetChannel channel = NetChannel.Main)
	{
		MJLog.LogError("AliveEntity.SendMessage 已弃用");
	}

	protected virtual void AddService()
	{
		AddAliveStateNetwork();
		if (data.entityType == EEntityType.Hero || data.entityType == EEntityType.Pet || data.entityType == EEntityType.Mount || data.entityType == EEntityType.Monster || data.entityType == EEntityType.Item || data.entityType == EEntityType.KiBo || data.entityType == EEntityType.KiBoMonster || data.entityType == EEntityType.KiBoBoss || data.entityType == EEntityType.ControllableEntity || data.entityType == EEntityType.BaseTower || data.entityType == EEntityType.DefenseTower)
		{
			List<INetwork> aliveNetworks = m_aliveNetworks;
			DamageNetwork item = (this.damageNetwork = new DamageNetwork());
			aliveNetworks.Add(item);
			List<INetwork> aliveNetworks2 = m_aliveNetworks;
			BasicInfoNetwork item2 = (this.basicInfoNetwork = new BasicInfoNetwork());
			aliveNetworks2.Add(item2);
			List<INetwork> aliveNetworks3 = m_aliveNetworks;
			BattlePropertyNetWork item3 = (this.battlePropertyNetWork = new BattlePropertyNetWork());
			aliveNetworks3.Add(item3);
			List<INetwork> aliveNetworks4 = m_aliveNetworks;
			MoveNetwork item4 = (this.moveNetwork = new MoveNetwork());
			aliveNetworks4.Add(item4);
			List<INetwork> aliveNetworks5 = m_aliveNetworks;
			SkillNetwork item5 = (this.skillNetwork = new SkillNetwork());
			aliveNetworks5.Add(item5);
			List<INetwork> aliveNetworks6 = m_aliveNetworks;
			AttributeNetwork item6 = (this.attributeNetwork = new AttributeNetwork());
			aliveNetworks6.Add(item6);
			if (data.entityType != EEntityType.Item)
			{
				List<INetwork> aliveNetworks7 = m_aliveNetworks;
				FsmNetwork item7 = (this.fsmNetwork = new FsmNetwork());
				aliveNetworks7.Add(item7);
			}
			if (data.entityType == EEntityType.Pet || data.entityType == EEntityType.Monster || data.entityType == EEntityType.KiBo || data.entityType == EEntityType.KiBoBoss || data.entityType == EEntityType.KiBoMonster)
			{
				List<INetwork> aliveNetworks8 = m_aliveNetworks;
				PresentationNetwork item8 = (this.presentationNetwork = new PresentationNetwork());
				aliveNetworks8.Add(item8);
			}
		}
		if (data.entityType == EEntityType.Item)
		{
			List<INetwork> aliveNetworks9 = m_aliveNetworks;
			AnimatorSyncNetwork item9 = (animatorNetWork = new AnimatorSyncNetwork());
			aliveNetworks9.Add(item9);
		}
		AddNetHitWork();
		AddKiboVersusPvpNetwork();
	}

	private void UpdateNetWork()
	{
		if (!(data is HeroData heroData) || (!heroData.isPhantomHero && !heroData.isPhotoHero && !heroData.isClientOnly))
		{
			ServiceProxy.Instance.Get<AttributeService>().OnAttributeUpdate(_bindHandle);
			ServiceProxy.Instance.Get<FsmService>().OnFsmChangeUpdate(_bindHandle);
		}
	}

	protected void AddNetHitWork()
	{
		if (data.entityType == EEntityType.Hero || data.entityType == EEntityType.ControllableEntity || data.entityType == EEntityType.Pet || data.entityType == EEntityType.Monster || data.entityType == EEntityType.KiBo || data.entityType == EEntityType.KiBoMonster || data.entityType == EEntityType.BaseTower || data.entityType == EEntityType.DefenseTower || data.entityType == EEntityType.KiBoBoss)
		{
			List<INetwork> aliveNetworks = m_aliveNetworks;
			HitNetwork item = (this.hitNetwork = new HitNetwork());
			aliveNetworks.Add(item);
		}
		else if (data.entityType == EEntityType.Item && data is ItemData itemData && itemData.summonProperty.IsSummon())
		{
			List<INetwork> aliveNetworks2 = m_aliveNetworks;
			HitNetwork item = (this.hitNetwork = new HitNetwork());
			aliveNetworks2.Add(item);
		}
	}

	protected void AddAliveStateNetwork()
	{
		if (data.entityType == EEntityType.Hero || data.entityType == EEntityType.ControllableEntity || data.entityType == EEntityType.Monster || data.entityType == EEntityType.KiBo || data.entityType == EEntityType.KiBoMonster || data.entityType == EEntityType.BaseTower || data.entityType == EEntityType.DefenseTower || data.entityType == EEntityType.Mount || data.entityType == EEntityType.KiBoBoss)
		{
			List<INetwork> aliveNetworks = m_aliveNetworks;
			AliveStateNetwork item = (this.aliveStateNetwork = new AliveStateNetwork());
			aliveNetworks.Add(item);
		}
	}

	protected void AddKiboVersusPvpNetwork()
	{
		if ((data.entityType == EEntityType.KiBo || data.entityType == EEntityType.BaseTower || data.entityType == EEntityType.DefenseTower || data.entityType == EEntityType.KiBoRingNpcEntity) && !KiboVersusAIUtility.IsKiboPvpRunBt())
		{
			List<INetwork> aliveNetworks = m_aliveNetworks;
			KiBoVersusPvpBtNetwork item = (kbVersusPvpBtNetwork = new KiBoVersusPvpBtNetwork());
			aliveNetworks.Add(item);
			data.aiProperty.isAiRunInService = true;
		}
		if (data.entityType == EEntityType.KiBoRingNpcEntity)
		{
			List<INetwork> aliveNetworks2 = m_aliveNetworks;
			MoveNetwork item2 = (this.moveNetwork = new MoveNetwork());
			aliveNetworks2.Add(item2);
		}
	}

	protected virtual void InitService()
	{
		data.changePlayerNetworkStateHandler.Add(ChangePlayerNetworkStateHandler);
		foreach (INetwork aliveNetwork in m_aliveNetworks)
		{
			aliveNetwork.InitNetwork(_bindHandle);
			if (aliveNetwork is INetworkUpdate)
			{
				m_UpdateData.Add((INetworkUpdate)aliveNetwork);
			}
		}
	}

	protected virtual void UpdateService()
	{
		int count = m_UpdateData.Count;
		if (count > 0)
		{
			for (int i = 0; i < count; i++)
			{
				m_UpdateData.get_Item(i).OnUpdate();
			}
		}
	}

	protected virtual void DisposeService()
	{
		foreach (INetwork aliveNetwork in m_aliveNetworks)
		{
			aliveNetwork.Dispose();
		}
		m_UpdateData.Clear();
		m_aliveNetworks.Clear();
		data.changePlayerNetworkStateHandler.Remove(ChangePlayerNetworkStateHandler);
		moveNetwork = null;
		damageNetwork = null;
		basicInfoNetwork = null;
		battlePropertyNetWork = null;
		buffNetwork = null;
		skillNetwork = null;
		attributeNetwork = null;
		fsmNetwork = null;
		presentationNetwork = null;
		hitNetwork = null;
		aliveStateNetwork = null;
		bulletNetWork = null;
		animatorNetWork = null;
		kbVersusPvpBtNetwork = null;
	}

	[Obsolete("获取某个类型的Network，速度慢，不推荐使用")]
	public T GetNetwork<T>() where T : INetwork
	{
		foreach (INetwork aliveNetwork in m_aliveNetworks)
		{
			if (aliveNetwork is T)
			{
				return (T)aliveNetwork;
			}
		}
		return default;
	}

	public void ChangePlayerNetworkStateHandler()
	{
		foreach (INetwork aliveNetwork in m_aliveNetworks)
		{
			aliveNetwork.ChangePlayerNetworkState();
		}
	}

	public ControlProperty.EMoveType GetCurrentMoveType()
	{
		return data.controlProperty.currentMoveType;
	}

	public bool IsGroundMove()
	{
		return GetCurrentMoveType() == ControlProperty.EMoveType.Ground;
	}

	public bool IsWaterSurfaceMove()
	{
		return GetCurrentMoveType() == ControlProperty.EMoveType.WaterSurface;
	}

	public bool IsAirMove()
	{
		return GetCurrentMoveType() == ControlProperty.EMoveType.Air;
	}

	public void StartTakeOff()
	{
		if (GetCurrentMoveType() != ControlProperty.EMoveType.Air)
		{
			state.SetTrigger(state.globalData.TakeOff);
		}
	}

	public bool CheckTakeOffComplete()
	{
		return GetCurrentMoveType() == ControlProperty.EMoveType.Air;
	}

	public void StartLandOn(ControlProperty.EMoveType landOnType)
	{
		ControlProperty.EMoveType currentMoveType = GetCurrentMoveType();
		if (currentMoveType != ControlProperty.EMoveType.Ground && currentMoveType != ControlProperty.EMoveType.WaterSurface)
		{
			state.SetInteger(state.globalData.LandOnType, (int)landOnType);
			state.SetTrigger(state.globalData.LandOn);
		}
	}

	public bool CheckLandOnComplete()
	{
		ControlProperty.EMoveType currentMoveType = GetCurrentMoveType();
		if (currentMoveType != ControlProperty.EMoveType.Ground)
		{
			return currentMoveType == ControlProperty.EMoveType.WaterSurface;
		}
		return true;
	}

	public void StartSocialAction(int id)
	{
		if (data.controlProperty.UnderControl() || data.elementProperty.HasElementTag(EElementTag.Control))
		{
			return;
		}
		if (data.isMainControl)
		{
			state.SetInteger(state.globalData.SocialActionId, id);
			if (state.GetCurrentStateType() == EFsmStateType.Social && state.GetCurrentState() is SocialState socialState)
			{
				socialState.ReplaySocialAction(id);
			}
			state.SetTrigger(state.globalData.Social);
		}
		else if (state.GetCurrentStateType() == EFsmStateType.Social && state.GetCurrentState() is SocialState socialState2)
		{
			socialState2.ReplaySocialAction(id);
		}
	}

	bool ICombatNumericalUnit.IsValid()
	{
		return IsValid();
	}

	void ICombatNumericalUnit.InvokeOnCommonDamageRecordHandler(IDamageRecord record)
	{
		handler?.onCommonDamageRecordHandler?.Invoke((DamageRecord)record);
	}

	void ICombatNumericalUnit.InvokeOnWeakPointChangeHandler(ICombatNumericalUnit unit)
	{
		handler?.onWeakPointChangeHandler?.Invoke(((AliveEntity)unit)._bindHandle);
	}

	void ICombatNumericalUnit.InvokeOnUncommonDamageRecordHandler(IDamageRecord damageRecord)
	{
		handler?.onUncommonDamageRecordHandler?.Invoke((DamageRecord)damageRecord);
	}

	float ICombatNumericalUnit.GetTotalHp()
	{
		return data.GetTotalHp();
	}

	float ICombatNumericalUnit.GetTotalMaxHp()
	{
		return data.GetTotalMaxHp();
	}

	float ICombatNumericalUnit.GetLinkDmg()
	{
		return data.damageRecordProperty.linkDmg;
	}

	IBattlePropertyData ICombatNumericalUnit.GetBattlePropertyData(int propertyId)
	{
		return data.aliveProperty.GetBattlePropertyData(propertyId);
	}

	void ICombatNumericalUnit.SetHp(float hp)
	{
		data.aliveProperty.SetHp(hp);
	}

	bool ICombatNumericalUnit.SetWeaknessPoint(float value, bool force)
	{
		return data.aliveProperty.SetWeaknessPoint(value, force);
	}

	void ICombatNumericalUnit.SetOverHeal(float value)
	{
		data.aliveProperty.SetOverHeal(value);
	}

	float ICombatNumericalUnit.GetBattlePropertyCurrentValue(int propertyId, bool isRatio, List<int> tags)
	{
		return data.aliveProperty.GetBattlePropertyCurrentValue(propertyId, isRatio, tags);
	}

	int ICombatNumericalUnit.GetElementTotalLayer(int elementId)
	{
		int num = 0;
		foreach (BaseElement existElement in data.elementProperty.existElements)
		{
			if (!existElement.free && existElement.elementId == elementId)
			{
				num += existElement.numberLayers;
			}
		}
		return num;
	}

	IFormulaElement ICombatNumericalUnit.GetExistElement(int elementId)
	{
		return data.elementProperty.GetExistElement(elementId);
	}

	bool ICombatNumericalUnit.HasTargetElementType(int damageElementalType)
	{
		return data.elementProperty.HasTargetElementType((EDamageElementalType)damageElementalType);
	}

	ISkillTargetRecord ICombatNumericalUnit.GetSkillTargetRecord(int skillId)
	{
		data.skillSyncInfo.skillTargetRecodMap.TryGetValue(skillId, out var value);
		return value;
	}

	float ICombatNumericalUnit.GetHitValue(ICombatNumericalUnit source, ICombatNumericalUnit attacker)
	{
		return data.hitRecordProperty.GetHitValue(((AliveEntity)source).data, ((AliveEntity)attacker).data);
	}

	float ICombatNumericalUnit.GetHitValue(ICombatNumericalUnit source)
	{
		return data.hitRecordProperty.GetHitValue(((AliveEntity)source).data);
	}

	void ICombatNumericalUnit.RemoveHitRecord(ICombatNumericalUnit source, int clearEventType)
	{
		data.hitRecordProperty.RemoveHitRecord(((AliveEntity)source).data, (HitRecordProperty.EClearEventType)clearEventType);
	}

	float ICombatNumericalUnit.GetTotalConsumeByElementConfig(ulong elementUniqueId)
	{
		return data.consumeRecordProperty.GetTotalConsumeByElementConfig(elementUniqueId);
	}

	float ICombatNumericalUnit.GetBloodDecayCount(int elementId)
	{
		return data.bloodDecayRecordProperty.GetBloodDecayCount(elementId);
	}

	IDamageRecord ICombatNumericalUnit.DealDamage(ICombatNumericalUnit source, float damage, IFormulaElement element, int damageType, int damageElementalType, int skillGroupId, bool isCritical, int shieldId, int extraValue)
	{
		return data.damageRecordProperty.DealDamage(((AliveEntity)source)._bindHandle, damage, element as BaseElement, (EDamageType)damageType, (EDamageElementalType)damageElementalType, skillGroupId, isCritical, shieldId, extraValue);
	}

	void ICombatNumericalUnit.HealDamage(float value, ICombatNumericalUnit healer)
	{
		data.damageRecordProperty.Heal(value, ((AliveEntity)healer).data);
	}

	bool ICombatNumericalUnit.ShieldHitValue(ICombatNumericalUnit executor, ICombatNumericalUnit source, int outputType1, int outputType2, ref int outputDamage, int skillGroupId, bool isCritical, IFormulaElement element)
	{
		return FormulaUtility.ShieldHitValue(((AliveEntity)executor)._bindHandle, ((AliveEntity)source)._bindHandle, outputType1, outputType2, ref outputDamage, skillGroupId, isCritical, element as BaseElement);
	}

	bool ICombatNumericalUnit.ShieldOutputValue(ICombatNumericalUnit executor, ICombatNumericalUnit source, int outputType1, int outputType2, ref int outputDamage, int skillGroupId, bool isCritical, IFormulaElement element, float restraintValue)
	{
		return FormulaUtility.ShieldOutputValue(((AliveEntity)executor)._bindHandle, ((AliveEntity)source)._bindHandle, outputType1, outputType2, ref outputDamage, skillGroupId, isCritical, element as BaseElement, restraintValue);
	}

	float ICombatNumericalUnit.ShieldOutputValue()
	{
		int num = 0;
		foreach (ShieldData shieldOutputValue in data.aliveProperty.shieldOutputValueList)
		{
			num += shieldOutputValue.shieldHp;
		}
		return num;
	}

	ICombatNumericalUnit ICombatNumericalUnit.GetConsumeRecordOwner(ICombatNumericalUnit player)
	{
		if (data is PetData || data is HeroData)
		{
			return ((AliveEntity)player)?._bindHandle?.GetEntity<PlayerEntity>();
		}
		if (data is PlayerData)
		{
			return this;
		}
		return null;
	}
}
