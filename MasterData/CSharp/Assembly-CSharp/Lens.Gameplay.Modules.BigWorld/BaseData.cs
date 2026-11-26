using System;
using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class BaseData : IClass
{
	public class CollisionProperty : IClass
	{
		public struct Collider
		{
			public EColliderType colliderType { get; set; }

			public ECollisionLayer collsionLayer { get; set; }

			public MyVector2 size { get; set; }

			public Vector3 center { get; set; }

			public float radius { get; set; }

			public float height { get; set; }
		}

		private Vector3 m_hitOffset;

		public List<Collider> colliders { get; private set; } = new List<Collider>(2);

		public MyFloat radius { get; private set; }

		public MyFloat rvoRadius { get; private set; }

		public MyFloat height { get; private set; }

		public MyVector2 size { get; private set; }

		public int latestTriggeredColliderIndex { get; private set; } = -1;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void AddCollider(ref Collider collider)
		{
			colliders.Add(collider);
		}

		public void SetHitOffset(Vector3 _hitOffset)
		{
			m_hitOffset = _hitOffset;
		}

		public Vector3 GetHitOffset()
		{
			return m_hitOffset;
		}

		public CollisionProperty()
		{
			radius = 0;
			height = 0;
		}

		public void SetRvoRadius(MyFloat value)
		{
			rvoRadius = value;
		}

		public void SetRadius(MyFloat value)
		{
			radius = value;
		}

		public void SetHeight(MyFloat value)
		{
			height = value;
		}

		public void SetSize(MyVector2 value)
		{
			size = value;
		}

		public void SetLatestTriggeredColliderIndex(int index)
		{
			latestTriggeredColliderIndex = index;
		}

		public void OnReset()
		{
			radius = 0;
			height = 0;
			latestTriggeredColliderIndex = -1;
			colliders.Clear();
			rvoRadius = MyFloat.Zero;
			size = MyVector2.zero;
			m_hitOffset = Vector3.zero;
		}
	}

	public enum ControlMode
	{
		NormalControl,
		RecordControl,
		ReplayControl
	}

	public Action freezeFrameCountChangeHandler;

	public EventListHandler<bool, bool> freezeFrameStateChangeHandler;

	public Action<long, string> effectStoreHandler;

	public EventListHandler<MyVector3> moveHandler;

	public EventListHandler<MyQuaternion, bool> rotateHandler;

	public EventListHandler<MyVector3> calculateMoveHandler;

	public EventListHandler<MyQuaternion> calculateRotateHandler;

	public EventListHandler<EAnimationType, MyFloat> crossFadeHandler;

	public EventListHandler<EAnimationType, MyFloat> setBlendTreeHandle;

	public EventListHandler<MyFloat> setVelocityHandle;

	public EventListHandler<int> setLockTargetHandle;

	public Action<EAnimationType, MyFloat> setAnimationTimeHandle;

	public EventListHandler<RadialBlurInfo> setRadialBlurHandle;

	public EventListHandler<BaseElement> onAddElement;

	public EventListHandler<BaseElement> onRemoveElement;

	public EventListHandler<int, int> onTriggerStackElement;

	public EventListHandler OnTimeScaleChanged;

	public EventListHandler<MyVector3, List<MyVector3>> modelShakeHandle;

	private int m_tauntTarget;

	protected int m_lockTarget;

	private int m_lookAtLockTarget;

	private int m_collisionType;

	private int inPreCheckAreaCounter;

	private List<int> witchTimeAreaFromList;

	private string m_aiPath;

	private float m_selfTimeScale;

	public ControlMode controlMode;

	public float controlDeltaTime;

	public RangeEntitysSystem.RangeEntitysData rangeEntitysData;

	public RelativeTransform transform { get; protected set; }

	public bool isWaitDelete { get; set; }

	public virtual EntityHandle lockTarget
	{
		get
		{
			if (tauntTarget != null && tauntTarget.entity is AliveEntity aliveEntity && aliveEntity.data.controlProperty.show)
			{
				return tauntTarget;
			}
			EntityHandle entity = EntityManager.GetEntity(m_lockTarget);
			if (entity?.entity is AliveEntity aliveEntity2 && aliveEntity2 is HeroEntity heroEntity)
			{
				return heroEntity.GetPlayer()?.GetEntity<PlayerEntity>().data.controllingEntity;
			}
			return entity;
		}
		protected set
		{
			int num = -1;
			if (value != null && value.entity != null)
			{
				num = value.entity.data.entityId;
			}
			m_lockTarget = num;
			setLockTargetHandle?.Invoke(m_lockTarget);
		}
	}

	public EntityHandle tauntTarget
	{
		get
		{
			return EntityManager.GetEntity(m_tauntTarget);
		}
		protected set
		{
			if (value == null)
			{
				m_tauntTarget = -1;
			}
			else
			{
				m_tauntTarget = value.entity.data.entityId;
			}
		}
	}

	public EntityHandle lookAtLockTarget
	{
		get
		{
			return EntityManager.GetEntity(m_lookAtLockTarget);
		}
		set
		{
			if (value == null)
			{
				m_lookAtLockTarget = -1;
			}
			else
			{
				m_lookAtLockTarget = value.entity.data.entityId;
			}
		}
	}

	public bool isAlertLockTarget { get; protected set; }

	public int rvoId { get; set; }

	public bool IsOpenORCA { get; private set; }

	public Vector3 bornPos { get; protected set; }

	public Quaternion bornRot { get; protected set; }

	public Vector3 battlefieldBornPosition { get; protected set; }

	public Vector3 aimPosition { get; set; }

	public Vector3 battlefieldBornForward { get; protected set; }

	public bool CanBeCollisionChecked { get; protected set; }

	public EEntityCategoryType entityCategoryType { get; private set; }

	public MyFloat lockTargetResetTime { get; protected set; }

	public Vector3 lockPosition { get; protected set; }

	public Vector3 jointStrikeSkillLockPosition { get; protected set; }

	public int battleId { get; protected set; }

	public int playerId { get; protected set; }

	public int entityId { get; protected set; }

	public ECampType campType { get; protected set; }

	public int pierceCounter { get; protected set; }

	public int collisionType
	{
		get
		{
			if (pierceCounter <= 0)
			{
				return m_collisionType;
			}
			return 1024;
		}
		protected set
		{
			m_collisionType = value;
		}
	}

	public EEntityType entityType { get; protected set; }

	public EDataType dataType { get; protected set; }

	public int configId { get; protected set; }

	public string configName { get; protected set; }

	public bool freezeFrame { get; protected set; }

	public bool freezeWithStopEffect { get; protected set; }

	public bool freezeWithStopHitEffect { get; protected set; }

	public bool freeHitRotateType { get; protected set; }

	public int currentFreezeFrameCount { get; protected set; }

	public int frameInterpolateCount { get; protected set; }

	public string currentAnimationType { get; protected set; }

	public bool IsInWitchTimeArea => inPreCheckAreaCounter > 0;

	public bool InWitchTime => witchTimeLeftTime > 0f;

	public float witchTimeLeftTime { get; private set; }

	public MyDictionary<int, EAnimationType> animationRedirection { get; protected set; }

	public CollisionProperty collisionProperty { get; private set; }

	public EAliveUnitStateMachineType m_stateMachineType { get; private set; }

	public int behaviorTreeID { get; private set; }

	public string aiPath
	{
		get
		{
			if (!string.IsNullOrEmpty(forceAiPath))
			{
				return forceAiPath;
			}
			return m_aiPath;
		}
		protected set
		{
			m_aiPath = value;
		}
	}

	public string forceAiPath { get; protected set; }

	public MyFloat corpseTime { get; protected set; }

	public bool finalKilled { get; protected set; }

	public Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator { get; protected set; }

	public long controllerHash { get; set; }

	public bool isAvatarController { get; set; }

	public int animatorTimelineType { get; set; } = -1;

	public GameplayTagContainer gameplayTagContainer { get; protected set; }

	public long configModelId { get; protected set; }

	public long currentModelId { get; protected set; }

	public string animatorTimelinePreloadPath { get; protected set; }

	public bool active { get; private set; }

	public int level { get; private set; }

	public bool isPaused { get; private set; }

	public float selfTimeScale
	{
		get
		{
			if (isIgnoreSelfTimeScale)
			{
				return 1f;
			}
			return m_selfTimeScale;
		}
		set
		{
			m_selfTimeScale = value;
		}
	}

	public int lastUpdateFrameFrameCount_begin { get; set; }

	public int lastUpdateFrameFrameCount_end { get; set; }

	public double lastUpdateFrameGlobalTimeAsDouble { get; set; }

	public double lastLastUpdateFrameGlobalTimeAsDouble { get; set; }

	public float aveUpdateFrameDeltaTime { get; set; }

	public float globalTime => TimeManager.globalTime;

	public double globalTimeAsDouble => TimeManager.globalTimeAsDouble;

	public float deltaGlobalTimeFrame
	{
		get
		{
			if (lastUpdateFrameGlobalTimeAsDouble == 0.0)
			{
				return TimeManager.globalDeltaTime;
			}
			return (float)(globalTimeAsDouble - lastUpdateFrameGlobalTimeAsDouble);
		}
	}

	public float timeScale
	{
		get
		{
			if (isIgnoreGlobalTimeScale)
			{
				return selfTimeScale;
			}
			return TimeScaleManager.GetTimeScale(campType, entityType) * selfTimeScale;
		}
	}

	public float deltaTimeFrame => deltaGlobalTimeFrame * timeScale;

	public float flashTimeFrame
	{
		get
		{
			float flashTimeScale = FreezeManager.GetFlashTimeScale(entityId);
			float num = ((flashTimeScale < 0f) ? timeScale : flashTimeScale);
			return deltaGlobalTimeFrame * num;
		}
	}

	public float deltaTimeOneFrame => TimeManager.globalDeltaTime * timeScale;

	public float deltaTime
	{
		get
		{
			if (controlMode == ControlMode.NormalControl)
			{
				return deltaTimeOneFrame;
			}
			return controlDeltaTime;
		}
	}

	public bool isIgnoreGlobalTimeScale => TimeScaleManager.IsEntityIgnoreGlobalTimeScale(entityId);

	public bool isIgnoreSelfTimeScale { get; private set; }

	public bool enable { get; private set; }

	public string relatedWorldNode { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public Vector3 GetPosition()
	{
		return transform.position;
	}

	public Quaternion GetRotation()
	{
		return transform.rotation;
	}

	public void SetActive(bool _active)
	{
		active = _active;
	}

	public void SetControllerHash(long controllerHash)
	{
		this.controllerHash = controllerHash;
	}

	public void OnEnableUpdateFrame()
	{
	}

	public void OnDisableUpdateFrame()
	{
		lastUpdateFrameFrameCount_begin = 0;
		lastUpdateFrameFrameCount_end = 0;
		lastUpdateFrameGlobalTimeAsDouble = 0.0;
		lastLastUpdateFrameGlobalTimeAsDouble = 0.0;
		aveUpdateFrameDeltaTime = 0f;
	}

	public BaseData()
	{
		CanBeCollisionChecked = true;
		selfTimeScale = 1f;
		onAddElement = new EventListHandler<BaseElement>();
		onRemoveElement = new EventListHandler<BaseElement>();
		onTriggerStackElement = new EventListHandler<int, int>();
		OnTimeScaleChanged = new EventListHandler();
		modelShakeHandle = new EventListHandler<MyVector3, List<MyVector3>>();
		setBlendTreeHandle = new EventListHandler<EAnimationType, MyFloat>();
		freezeFrameStateChangeHandler = new EventListHandler<bool, bool>();
		entityCategoryType = EEntityCategoryType.Wolrd;
		moveHandler = new EventListHandler<MyVector3>();
		rotateHandler = new EventListHandler<MyQuaternion, bool>();
		calculateMoveHandler = new EventListHandler<MyVector3>();
		calculateRotateHandler = new EventListHandler<MyQuaternion>();
		crossFadeHandler = new EventListHandler<EAnimationType, MyFloat>();
		setRadialBlurHandle = new EventListHandler<RadialBlurInfo>();
		setVelocityHandle = new EventListHandler<MyFloat>();
		setLockTargetHandle = new EventListHandler<int>();
		m_stateMachineType = EAliveUnitStateMachineType.Idle;
		forceAiPath = null;
		animatorTimelinePreloadPath = null;
		lockTarget = null;
		freezeFrame = false;
		freezeWithStopEffect = false;
		freezeWithStopHitEffect = false;
		currentFreezeFrameCount = -1;
		animationRedirection = new MyDictionary<int, EAnimationType>(1);
		tauntTarget = null;
		corpseTime = 0;
		lockTargetResetTime = 0;
		isAlertLockTarget = false;
		frameInterpolateCount = 0;
		inPreCheckAreaCounter = 0;
		active = true;
		level = 1;
		gameplayTagContainer = ClassManager.Get<GameplayTagContainer>();
		rangeEntitysData = default;
		collisionProperty = new CollisionProperty();
	}

	public virtual void Init(int entityId)
	{
		level = 1;
	}

	public void SetEnable(bool enable)
	{
		this.enable = enable;
	}

	public void SetPaused(bool pause)
	{
		isPaused = pause;
	}

	public void SetTransform(RelativeTransform _transform)
	{
		transform = _transform;
	}

	public void SetRvoId(int rvoid)
	{
		rvoId = rvoid;
	}

	public void SetIsOpenORCA(bool value)
	{
		IsOpenORCA = value;
	}

	public void SetEntityCategoryType(EEntityCategoryType type)
	{
		entityCategoryType = type;
	}

	public void SetLevel(int lv)
	{
		level = lv;
	}

	public void SetConfigModelId(long modelId)
	{
		configModelId = modelId;
	}

	public void SetCurrentModelId(long modelId)
	{
		currentModelId = modelId;
	}

	public void SetCanBeCollisionChecked(bool b)
	{
		CanBeCollisionChecked = b;
	}

	public void SetPosition(Vector3 pos)
	{
		transform.position = pos;
	}

	public void SetBornPos(Vector3 bornPos)
	{
		this.bornPos = bornPos;
	}

	public void SetBornRot(Quaternion bornRot)
	{
		this.bornRot = bornRot;
	}

	public void SetBattlefieldBornPosition(Vector3 battlefieldBornPosition)
	{
		this.battlefieldBornPosition = battlefieldBornPosition;
	}

	public void SetAimPosition(Vector3 aimPosition)
	{
		this.aimPosition = aimPosition;
	}

	public void SetBattlefieldBornForward(Vector3 battlefieldBornForward)
	{
		this.battlefieldBornForward = battlefieldBornForward;
	}

	public void SetLocalPosition(Vector3 pos)
	{
		transform.localPosition = pos;
	}

	public void SetRotation(Quaternion rot)
	{
		transform.rotation = rot;
	}

	public void SetLocalScale(Vector3 scale)
	{
		transform.localScale = scale;
	}

	public void SetAnimator(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator)
	{
		this.animator = animator;
	}

	public void SetAnimatorSpeed(float speed)
	{
		animator.speed = speed;
	}

	public void AddFreshBonesCallBack(Action callBack)
	{
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator playableAnimator = animator;
		playableAnimator.freshBonesCallBack = (Action)Delegate.Combine(playableAnimator.freshBonesCallBack, callBack);
	}

	public void RemoveFreshBonesCallBack(Action callBack)
	{
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator playableAnimator = animator;
		playableAnimator.freshBonesCallBack = (Action)Delegate.Remove(playableAnimator.freshBonesCallBack, callBack);
	}

	public void ClearFreshBonesCallBack()
	{
		animator.freshBonesCallBack = null;
	}

	public void SetBehaviorTreeID(int _behaviorTreeID)
	{
		behaviorTreeID = _behaviorTreeID;
	}

	public void SetIsAlertLockTarget(bool b)
	{
		isAlertLockTarget = b;
	}

	public void SetLockTargetResetTime(MyFloat t)
	{
		lockTargetResetTime = t;
	}

	public void SetCorpseTime(MyFloat corpseTime)
	{
		this.corpseTime = corpseTime;
	}

	public void SetFinalKilled(bool finalKill)
	{
		finalKilled = finalKill;
	}

	public void SetConfigId(int configId)
	{
		this.configId = configId;
	}

	public void SetConfigName(string name)
	{
		configName = name;
	}

	public void SetEntityType(EEntityType type)
	{
		entityType = type;
	}

	public virtual void SetEntityId(int entityId)
	{
		this.entityId = entityId;
		if (gameplayTagContainer != null)
		{
			gameplayTagContainer.EntityID = (ulong)entityId;
		}
	}

	public void SetCampType(ECampType type)
	{
		campType = type;
	}

	public void SetInWitchTimeArea(bool _isInWitchArea)
	{
		if (_isInWitchArea)
		{
			inPreCheckAreaCounter++;
			using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
			transmitTriggerParams.entityID = entityId;
			SmartTriggerManager.Trigger(ETriggerType.OnCanEnterWitchTime, transmitTriggerParams);
			return;
		}
		inPreCheckAreaCounter = MyMath.Max(0, inPreCheckAreaCounter - 1);
	}

	public void SetWitchTimeAreaFrom(int entityId)
	{
		if (witchTimeAreaFromList == null)
		{
			witchTimeAreaFromList = new List<int>();
		}
		if (!witchTimeAreaFromList.Contains(entityId))
		{
			witchTimeAreaFromList.Add(entityId);
		}
	}

	public void RemoveWitchTimeAreaFrom(int entityId)
	{
		if (witchTimeAreaFromList != null && witchTimeAreaFromList.Contains(entityId))
		{
			witchTimeAreaFromList.Remove(entityId);
		}
	}

	public EntityHandle GetWitchTimeAreaFrom()
	{
		if (witchTimeAreaFromList == null)
		{
			return null;
		}
		if (witchTimeAreaFromList.Count > 0)
		{
			for (int num = witchTimeAreaFromList.Count - 1; num >= 0; num--)
			{
				EntityHandle entity = EntityManager.GetEntity(witchTimeAreaFromList.get_Item(num));
				if (entity.IsValid())
				{
					return entity;
				}
			}
		}
		return null;
	}

	public void SetWitchTimeLeftTime(float _leftTime)
	{
		witchTimeLeftTime = _leftTime;
	}

	public void SetPierce(bool value)
	{
		if (value)
		{
			pierceCounter++;
		}
		else
		{
			pierceCounter--;
		}
	}

	public void SetCollisionType(int type)
	{
		collisionType = type;
	}

	public virtual bool CheckMask(CollisionDefinitionData collisionData, ECollisionDefinitionType type, int passiveType)
	{
		return type switch
		{
			ECollisionDefinitionType.CanPush => (int)((uint)collisionData.CanPush & (uint)passiveType) > 0, 
			ECollisionDefinitionType.Ignore => (int)((uint)collisionData.Ignore & (uint)passiveType) > 0, 
			ECollisionDefinitionType.FullyBlocked => (int)((uint)collisionData.FullyBlocked & (uint)passiveType) > 0, 
			_ => false, 
		};
	}

	public virtual void SetLockTarget(EntityHandle entity)
	{
		lockTarget = entity;
	}

	public void SetPlayerId(int playerId)
	{
		this.playerId = playerId;
	}

	public void SetTauntTarget(EntityHandle t)
	{
		tauntTarget = t;
	}

	public void SetLockPosition(MyVector3 pos)
	{
		lockPosition = pos;
	}

	public void SetJointStrikeSkillLockPosition(MyVector3 pos)
	{
		jointStrikeSkillLockPosition = pos;
	}

	public void StoreEffect(long id, string path)
	{
		effectStoreHandler?.Invoke(id, path);
	}

	public void SetStateType(EAliveUnitStateMachineType type)
	{
		m_stateMachineType = type;
	}

	public void SetAnimationTime(EAnimationType type, MyFloat time)
	{
		setAnimationTimeHandle?.Invoke(type, time);
	}

	public void SetFreezeFrameCount(int frameCount)
	{
	}

	[BlackList]
	public void SetFreezeFrame(bool freeze, bool _freezeWithStopEffect, bool _freezeWithStopHitEffect)
	{
		freezeFrame = freeze;
		freezeWithStopEffect = _freezeWithStopEffect;
		freezeWithStopHitEffect = _freezeWithStopHitEffect;
	}

	public void SetAiPath(string path)
	{
		aiPath = path;
	}

	public void SetForceAiPath(string path)
	{
		forceAiPath = path;
	}

	public void SetAnimatorTimelinePreloadPath(string path)
	{
		animatorTimelinePreloadPath = path;
	}

	public void SetBattleId(int battleId)
	{
		this.battleId = battleId;
	}

	public EntityHandle GetBattle(int battleId)
	{
		EntityHandle entity = EntityManager.GetEntity(battleId);
		Entity entity2 = entity.entity;
		if (entity2 != null && entity2.data != null && entity2.data.entityType == EEntityType.BattleField)
		{
			return entity;
		}
		return null;
	}

	public void SetCrossFadeName(string animationName, int fadeTime = 250)
	{
		currentAnimationType = animationName;
	}

	public void SetVelocity(MyFloat v)
	{
		setVelocityHandle?.Invoke(v);
	}

	public void SetSelfTimeScale(float selfTimeScale)
	{
		m_selfTimeScale = selfTimeScale;
		if (!Mathf.Approximately(this.selfTimeScale, selfTimeScale))
		{
			OnTimeScaleChanged?.Invoke();
		}
	}

	public void SetIgnoreSelfTimeScale(bool isIgnore)
	{
		isIgnoreSelfTimeScale = isIgnore;
	}

	public IReadOnlyList<int> GetRangeEntitys(RangeEntitysSystem.ERangeType type)
	{
		return rangeEntitysData.Get(type);
	}

	public void GetRangeEntityIdsCustom(float range, ref List<int> entityIds)
	{
		entityIds.Clear();
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			Entity entity = allEntities.get_Item(i).entity;
			if (entity != null && entity.data.entityId != entityId && LockUtility.CheckIsRange(GetPosition(), entity.transform.position, range))
			{
				entityIds.Add(entity.data.entityId);
			}
		}
	}

	public void GetRangeEntitySpawnerIdsCustom(float range, ref List<int> entityIds)
	{
		entityIds.Clear();
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			Entity entity = allEntities.get_Item(i).entity;
			if (entity != null && entity.data.entityId != entityId && entity.data is WorldEntityData worldEntityData && LockUtility.CheckIsRange(GetPosition(), entity.transform.position, range))
			{
				entityIds.Add(worldEntityData.spawnerId);
			}
		}
	}

	public virtual void OnReset()
	{
		if (animator != null)
		{
			if (!animator.animator.enabled)
			{
				animator.animator.enabled = true;
			}
			animator.freshBonesCallBack = null;
		}
		isWaitDelete = false;
		active = true;
		isPaused = false;
		CanBeCollisionChecked = true;
		selfTimeScale = 1f;
		modelShakeHandle.Clear();
		m_stateMachineType = EAliveUnitStateMachineType.Idle;
		corpseTime = 0;
		finalKilled = false;
		tauntTarget = null;
		lookAtLockTarget = null;
		forceAiPath = null;
		animatorTimelinePreloadPath = null;
		lockTargetResetTime = 0;
		currentFreezeFrameCount = -1;
		freezeFrame = false;
		lockPosition = MyVector3.zero;
		lockTarget = null;
		aiPath = null;
		onTriggerStackElement.Clear();
		onAddElement.Clear();
		onRemoveElement.Clear();
		OnTimeScaleChanged.Clear();
		collisionProperty.OnReset();
		moveHandler.Clear();
		rotateHandler.Clear();
		calculateMoveHandler.Clear();
		calculateRotateHandler.Clear();
		freezeFrameStateChangeHandler.Clear();
		freezeFrameCountChangeHandler = null;
		setBlendTreeHandle.Clear();
		effectStoreHandler = null;
		crossFadeHandler.Clear();
		setRadialBlurHandle.Clear();
		setVelocityHandle.Clear();
		setLockTargetHandle.Clear();
		setAnimationTimeHandle = null;
		isAlertLockTarget = false;
		m_lockTarget = -1;
		lockTargetResetTime = MyFloat.Zero;
		if (!string.IsNullOrEmpty(relatedWorldNode))
		{
			AzurWorld.Instance.SetEntityDeattach(entityId, relatedWorldNode, refresh: false);
			relatedWorldNode = string.Empty;
		}
		entityId = 0;
		campType = ECampType.None;
		configId = 0;
		controllerHash = 0L;
		frameInterpolateCount = 0;
		currentAnimationType = "Idle";
		animationRedirection.Clear();
		behaviorTreeID = -1;
		m_aiPath = null;
		if (!isAvatarController && animator != null && animator.defaultAnimatorController != null)
		{
			animator.defaultAnimatorController = null;
		}
		animator = null;
		isAvatarController = false;
		entityCategoryType = EEntityCategoryType.Wolrd;
		level = 1;
		gameplayTagContainer.OnReset();
		rangeEntitysData.OnReset();
		ClassManager.Free(transform);
		transform = null;
		m_lookAtLockTarget = -1;
		lastUpdateFrameFrameCount_begin = 0;
		lastUpdateFrameFrameCount_end = 0;
		lastUpdateFrameGlobalTimeAsDouble = 0.0;
		lastLastUpdateFrameGlobalTimeAsDouble = 0.0;
		aveUpdateFrameDeltaTime = 0f;
		pierceCounter = 0;
		inPreCheckAreaCounter = 0;
		witchTimeLeftTime = 0f;
	}

	public virtual void OnReborn()
	{
		inPreCheckAreaCounter = 0;
		witchTimeLeftTime = 0f;
	}
}
