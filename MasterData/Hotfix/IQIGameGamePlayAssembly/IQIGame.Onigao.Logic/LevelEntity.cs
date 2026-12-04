using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LevelEntity : BaseEntity, IConditionDynCfgKeyEntityPropFetcher, IConditionEntityPropTypeFetcher
{
	public class SyncTransformData : IReusableClass
	{
		public LgLevelSyncTransformType type;

		public float speedRatio;

		public EntityMoveDirType dirType;

		public int rotationY;

		public bool needSync => type != LgLevelSyncTransformType.None;

		public uint MaxStore => 5u;

		public void AddMoveSync(float speedRatio, EntityMoveDirType dirType)
		{
			type = LgLevelSyncTransformType.Move;
			this.speedRatio = speedRatio;
			this.dirType = dirType;
		}

		public void AddRatateSync(int rotationY)
		{
			type = LgLevelSyncTransformType.Rotate;
			this.rotationY = rotationY;
		}

		public void OnReset()
		{
			type = LgLevelSyncTransformType.None;
			speedRatio = 0f;
			dirType = EntityMoveDirType.None;
			rotationY = 0;
		}
	}

	private static Converter<ElevatorFloorData, bool> _convertElevatorToActiveList = (ElevatorFloorData x) => x.isActive;

	private LevelEntityCtorData _initData;

	public LevelEntityConfig _entityConfig;

	private byte _lastInteractType;

	private LgBehavScriptComponent _behavScriptCom;

	private ConfigurableFSM stateMachine;

	private List<SyncTransformData> _syncTransDataList = new List<SyncTransformData>(5);

	private float _syncTransElapsedTime;

	private HashSet<long> _aoiRangeSubscribers = new HashSet<long>();

	private bool _isFunctionEnabled;

	private long _delayedInteractPlayerId;

	private long _delayedInteractFrame;

	public override uint MaxStore => 480u;

	public LevelEntityConfig entityConfig => _entityConfig;

	public int mcid => _entityConfig.id;

	public HashSet<ushort> tags { get; private set; }

	public int execCount { get; set; }

	public ServiceManager serviceMgr { get; private set; }

	public RectInt triggerRect { get; private set; }

	public int triggerRectHalfHeight { get; private set; }

	public bool isTriggerRectRotated { get; private set; }

	public int curAnimationCid { get; set; }

	public bool isObstacleActive { get; private set; }

	public Vector3Logic triggerRectBoxSize => new Vector3Logic((float)triggerRect.Width * 1.2f, triggerRectHalfHeight * 2, (float)triggerRect.Height * 1.2f);

	public bool isCheckPoint => HasDynamicParam(EntityDynamicParamType.CheckPoint);

	public bool isCheckPointActive
	{
		get
		{
			if (GetDynamicProperty(EntityDynamicPropertyType.CheckPoint) is EntityPropCheckPoint entityPropCheckPoint)
			{
				return entityPropCheckPoint.isActive;
			}
			return false;
		}
	}

	public bool isNonpersistent { get; private set; }

	public byte interactType { get; private set; }

	public override bool isBehavTreeActive
	{
		get
		{
			if (isAvailable && !isFreeze && region.level.isActive && !region.level.isClientPause)
			{
				if (_behavScriptCom != null)
				{
					return !_behavScriptCom.isActive;
				}
				return true;
			}
			return false;
		}
	}

	public override bool isFsmAvailable => isBehavTreeActive;

	public override bool isNavAgent => IsMovableObstacle();

	public bool isInAOIRange => _aoiRangeSubscribers.Count > 0;

	public bool isTemporarilyHidden { get; private set; }

	public bool isFreeze
	{
		get
		{
			if (entityConfig.dontFreezeOnOutOfView || isInAOIRange)
			{
				return _isSystemPauseBehav;
			}
			return true;
		}
	}

	public bool meetShowCondition { get; set; }

	public override bool isAvailable
	{
		get
		{
			if (base.isAvailable)
			{
				return meetShowCondition;
			}
			return false;
		}
	}

	public int customEntityCid { get; set; }

	public int monsterTeamGroupCid { get; private set; }

	public int mapUIEntityCid
	{
		get
		{
			if (customMapUIEntityCid == -1)
			{
				return entityConfig.mapUIEntityCid;
			}
			return customMapUIEntityCid;
		}
	}

	public int customMapUIEntityCid { get; set; } = -1;

	public int FetchConditionProp(ConditionBlackboard blackboard, ConditionEntityPropType type, IReadOnlyList<int> curValueParams)
	{
		LevelPlayer levelPlayer = blackboard.curPlayer as LevelPlayer;
		switch (type)
		{
		case ConditionEntityPropType.IsHeroInSight:
			if (!IsEntityInSight(levelPlayer.entity))
			{
				return 0;
			}
			return 1;
		case ConditionEntityPropType.IsStoppedElevator:
			if (!HasDynamicParam(EntityDynamicParamType.Elevator) || region.IsRunningElevator(id))
			{
				return 0;
			}
			return 1;
		case ConditionEntityPropType.EntityCountWithinDistance:
		{
			int tagOrMcid = curValueParams.get_Item(1);
			int num6 = curValueParams.get_Item(2);
			List<LevelEntity> list = ListPool<LevelEntity>.Get();
			region.GetEntitiesByTagOrMcid(tagOrMcid, list);
			int num7 = 0;
			foreach (LevelEntity item in list)
			{
				if ((item.position - position).sqrMagnitude < (float)(num6 * num6))
				{
					num7++;
				}
			}
			ListPool<LevelEntity>.Put(list);
			return num7;
		}
		case ConditionEntityPropType.ExecCounts:
			return execCount;
		case ConditionEntityPropType.IsObstacleActive:
			if (!isObstacleActive)
			{
				return 0;
			}
			return 1;
		case ConditionEntityPropType.ElevatorCurFloor:
			return this.CalcElevatorFloor();
		case ConditionEntityPropType.HaveBuff:
		{
			int buffCid = curValueParams.get_Item(1);
			if (!buffManager.ContainsBuff(buffCid))
			{
				return 0;
			}
			return 1;
		}
		case ConditionEntityPropType.DistanceToPosition:
		{
			int num2 = curValueParams.get_Item(1);
			int num3 = curValueParams.get_Item(2);
			int num4 = curValueParams.get_Item(3);
			return (int)(new Vector3Logic(num2, num3, num4) - position).sqrMagnitude;
		}
		case ConditionEntityPropType.IsNavigating:
		{
			bool num5 = _navigator != null && navigator.isNavigating;
			bool flag = IsInOccupation(EntityOccupationStatus.BeingPush);
			if (!(num5 | flag))
			{
				return 0;
			}
			return 1;
		}
		case ConditionEntityPropType.IsElevatorFloorActive:
		{
			int num = curValueParams.get_Item(1);
			if (!(GetDynamicProperty(EntityDynamicPropertyType.Elevator) is EntityPropElevator entityPropElevator) || !entityPropElevator.floorActiveList[num])
			{
				return 0;
			}
			return 1;
		}
		default:
			throw new Exception($"关卡逻辑层不支持的条件类型：3 - {type}");
		}
	}

	public int GetValueFromDynCfgKey(string key)
	{
		IReadOnlyDictionary<string, int> serviceDynamicParam = entityConfig.serviceDynamicParam;
		if (serviceDynamicParam != null && serviceDynamicParam.TryGetValue(key, out var value))
		{
			return value;
		}
		return -1;
	}

	public bool Init(int id, LevelRegion region, LevelEntityCtorData data)
	{
		_initData = data;
		InnerInit(id, region, data.position, data.isActive, data.isRemoved, data.initDirEuler);
		isNonpersistent = data.isNonpersistent;
		if (!this.region.gameplayConfig.entityMap.TryGetValue(data.mcid, out _entityConfig))
		{
			LogicLog.LogFatal($"初始化实体失败，找不到mcid：{data.mcid}。");
			return false;
		}
		if (_entityConfig.initShowCondition != 0)
		{
			bool item = ConditionLevelLogicUtil.Check(_entityConfig.initShowCondition, region, null, this).Item1;
			isActive = item;
		}
		if (_entityConfig.entityCid != 0)
		{
			CfgPhysicalEntity cfgPhysicalEntity = TableCenter.physicalEntity.Get(entityConfig.entityCid);
			defaultMoveSpeed = cfgPhysicalEntity.DefaultSpeed;
			defaultChaseSpeed = cfgPhysicalEntity.MonsterChaseSpeed;
		}
		behaviourName = _entityConfig.behaviourName;
		stateMachineName = _entityConfig.stateMachineName;
		behavScriptName = data.behavScriptName;
		execCount = data.execCount;
		interactType = data.interactType;
		_lastInteractType = interactType;
		curAnimationCid = data.defaultAnimation;
		isObstacleActive = data.isObstacleActive;
		customEntityCid = data.customEntityCid;
		customMapUIEntityCid = data.customMapUIEntityCid;
		if (data.serviceUnitEnabled != null)
		{
			foreach (KeyValuePair<long, bool> item3 in data.serviceUnitEnabled)
			{
				_serviceUnitEnabled.set_Item(ServiceUnitIdIndex.FromLong(item3.Key), item3.Value);
			}
		}
		int num = ((data.tags != null) ? data.tags.Count : 0);
		tags = new HashSet<ushort>(num);
		for (int i = 0; i < num; i++)
		{
			ushort item2 = data.tags.get_Item(i);
			tags.Add(item2);
		}
		if (data.bindEffectResId != 0)
		{
			EntityPropEntityBindEffect orAddDynProperty = GetOrAddDynProperty<EntityPropEntityBindEffect>(EntityDynamicPropertyType.EntityBindEffect);
			orAddDynProperty.effectResCid = data.bindEffectResId;
			orAddDynProperty.bindPoint = data.effectBindPoint;
		}
		if (data.loopAudioCid != 0)
		{
			GetOrAddDynProperty<EntityPropAudio>(EntityDynamicPropertyType.Audio).loopAudioCid = data.loopAudioCid;
		}
		if (entityConfig?.paramMap != null)
		{
			foreach (KeyValuePair<EntityDynamicParamType, BaseEntityDynamicParam> item4 in entityConfig.paramMap)
			{
				BaseEntityDynamicParam value = item4.Value;
				if (value is EntityParamTriggerRect)
				{
					EntityParamTriggerRect entityParamTriggerRect = value as EntityParamTriggerRect;
					triggerRect = entityParamTriggerRect.rect;
					triggerRectHalfHeight = entityParamTriggerRect.halfHeight;
					isTriggerRectRotated = entityParamTriggerRect.isRotatable;
				}
				else if (value is EntityParamElevator)
				{
					EntityParamElevator entityParamElevator = value as EntityParamElevator;
					EntityPropElevator entityPropElevator = GetDynamicProperty(EntityDynamicPropertyType.Elevator) as EntityPropElevator;
					if (entityPropElevator == null)
					{
						entityPropElevator = new EntityPropElevator();
						AddDynamicProperty(entityPropElevator);
					}
					entityPropElevator.floorActiveList = entityPropElevator.floorActiveList ?? new bool[entityParamElevator.floors.Count];
					entityPropElevator.curFloor = entityParamElevator.initStayFloor;
					if (entityPropElevator.floorActiveList.Length != data.elevatorFloorActive.Count)
					{
						LogicLog.LogFatal($"entityConfig={entityConfig.id}, elevatorProp={entityPropElevator.floorActiveList.Length}, elevatorFloorActive = {data.elevatorFloorActive.Count}");
						continue;
					}
					for (int j = 0; j < data.elevatorFloorActive.Count; j++)
					{
						entityPropElevator.floorActiveList[j] = data.elevatorFloorActive.get_Item(j);
					}
				}
				else if (value is EntityParamCheckPoint)
				{
					EntityPropCheckPoint entityPropCheckPoint = GetDynamicProperty(EntityDynamicPropertyType.CheckPoint) as EntityPropCheckPoint;
					if (entityPropCheckPoint == null)
					{
						entityPropCheckPoint = new EntityPropCheckPoint();
						AddDynamicProperty(entityPropCheckPoint);
					}
					entityPropCheckPoint.isActive = data.isCheckPointActive;
				}
				else if (value is EntityParamMonsterTeamGroup)
				{
					EntityParamMonsterTeamGroup entityParamMonsterTeamGroup = value as EntityParamMonsterTeamGroup;
					monsterTeamGroupCid = entityParamMonsterTeamGroup.cid;
				}
			}
		}
		EntityPropSceneEffect entityPropSceneEffect = GetDynamicProperty(EntityDynamicPropertyType.SceneEffect) as EntityPropSceneEffect;
		entityPropSceneEffect?.effectIds.Clear();
		int num2 = ((data.areaEffectCids != null) ? data.areaEffectCids.Count : 0);
		if (num2 > 0)
		{
			if (entityPropSceneEffect == null)
			{
				entityPropSceneEffect = new EntityPropSceneEffect();
				entityPropSceneEffect.effectIds = new List<int>(num2);
				AddDynamicProperty(entityPropSceneEffect);
			}
			for (int k = 0; k < num2; k++)
			{
				entityPropSceneEffect.effectIds.Add(data.areaEffectCids.get_Item(k));
			}
		}
		InitBuffs(data.savedBuffs);
		serviceMgr = serviceMgr ?? ClassPool.Get<ServiceManager>();
		serviceMgr.SetHost(this);
		serviceMgr.Refresh(data.services);
		if (data.isSaveData && GetDynamicProperty(EntityDynamicPropertyType.Elevator) is EntityPropElevator entityPropElevator2)
		{
			entityPropElevator2.curFloor = this.CalcElevatorFloor();
		}
		return true;
	}

	public void StartAI()
	{
		StopExecNavigation();
		Singleton<SLevelLogicModule>.Instance.BehaviacManager.RemoveAgentFrom(this);
		if (!string.IsNullOrEmpty(behaviourName))
		{
			if (!Singleton<SLevelLogicModule>.Instance.BehaviacManager.AddAgent<LgLevelEntityBtAgent>(this, behaviourName))
			{
				LogicLog.LogError($"初始化行为树失败，实体mcid：{entityConfig.id}, 行为树名：{behaviourName}");
			}
			return;
		}
		Singleton<SLevelLogicModule>.Instance.StateMachineManager.RemoveFSM(this);
		stateMachine = null;
		if (!string.IsNullOrEmpty(stateMachineName))
		{
			stateMachine = Singleton<SLevelLogicModule>.Instance.StateMachineManager.AddFSM(PathConstant.GetStateMachineConfigPath(stateMachineName), this);
			if (stateMachine != null)
			{
				stateMachine.Start();
			}
			else
			{
				LogicLog.LogError($"初始化状态机失败，实体mcid：{entityConfig.id}, 状态机名：{stateMachineName}");
			}
		}
		else
		{
			string andStartBehavScrpt = behavScriptName;
			StopBehavScript();
			SetAndStartBehavScrpt(andStartBehavScrpt);
		}
	}

	public void StopAI()
	{
		StopExecNavigation();
		StopBehavScript();
		Singleton<SLevelLogicModule>.Instance.BehaviacManager.RemoveAgentFrom(this);
		Singleton<SLevelLogicModule>.Instance.StateMachineManager.RemoveFSM(this);
	}

	public void SwitchEntityBehaviour(bool isPause)
	{
		_isSystemPauseBehav = isPause;
	}

	public bool TryTriggerService(LevelPlayer player, ServiceTriggerType triggerType, object objectParam = null, TrigValueTypeParam valueTypeParam = default(TrigValueTypeParam))
	{
		if (!isAvailable)
		{
			return false;
		}
		bool flag = isOccupied;
		bool flag2 = player?.entity.isOccupied ?? false;
		int num = 0;
		int num2 = 0;
		if (flag)
		{
			num = serviceMgr.GetServiceCount(triggerType);
			num2 = (LevelServiceModule.CanTriggerBuff(triggerType) ? (_buffManager?.GetServiceCount(triggerType) ?? 0) : 0);
		}
		else if (flag2)
		{
			num = serviceMgr.serviceCount;
			num2 = _buffManager?.GetServiceCount() ?? 0;
		}
		if (flag)
		{
			if (num > 0 || num2 > 0)
			{
				_ = 13;
			}
			return false;
		}
		if (player != null)
		{
			if (flag2)
			{
				if (num > 0 || num2 > 0)
				{
					_ = 13;
				}
				return false;
			}
			if (player.isTeamWipe)
			{
				return false;
			}
		}
		bool flag3 = serviceMgr.TryTrigger(player, triggerType, objectParam, valueTypeParam);
		bool flag4 = false;
		if (_buffManager != null && LevelServiceModule.CanTriggerBuff(triggerType))
		{
			flag4 = _buffManager.TryTriggerService(triggerType, objectParam, valueTypeParam);
		}
		return flag3 | flag4;
	}

	public void EnableServiceUnit(int serviceId, int unitIndex, bool isEnabled)
	{
		serviceMgr.SetServiceUnitEnabled(serviceId, unitIndex, isEnabled);
	}

	public override bool SetActive(bool value)
	{
		if (!base.SetActive(value))
		{
			return false;
		}
		RefreshDisplayActive();
		if (HasDynamicParam(EntityDynamicParamType.Area))
		{
			region.CheckAllPlayerAreaChange();
		}
		return true;
	}

	public void RefreshDisplayActive()
	{
		bool flag = false;
		flag = ((!isAvailable) ? DisableFunction() : EnableFunction());
		if (flag && isAvailable)
		{
			TryTriggerService(null, ServiceTriggerType.EntityBorn);
		}
	}

	public bool EnableFunction(bool startAI = true)
	{
		if (_isFunctionEnabled)
		{
			return false;
		}
		_isFunctionEnabled = true;
		LevelRegionTerrain terrain = region.terrain;
		terrain.AddIntoQuadTree(this);
		if (this.HasTriggerRect())
		{
			terrain.AddIntoBvhTree(this);
		}
		if (isObstacleActive)
		{
			region.AddEntityObstacle(this);
		}
		if (tags.Contains(ushort.MaxValue))
		{
			region.CacheSpeEntity(this, LevelEntityTag.DefaultBorn, isActive: true);
		}
		else if (tags.Contains(65534))
		{
			region.CacheSpeEntity(this, LevelEntityTag.CheckPoint, isActive: true);
		}
		region.RefreshEntityAOIState(this, isFunctionActived: true);
		if (startAI)
		{
			StartAI();
		}
		return true;
	}

	private bool DisableFunction(bool cleanBuffEvenIsSave = false)
	{
		DiscardDelayedInteraction(0L);
		if (!_isFunctionEnabled)
		{
			return false;
		}
		_isFunctionEnabled = false;
		LevelRegionTerrain terrain = region.terrain;
		terrain.RemoveFromQuadTree(this);
		if (this.HasTriggerRect())
		{
			terrain.RemoveFromBvhTree(this);
		}
		if (ObstacleId != 0)
		{
			region.RemoveEntityObstacle(this);
		}
		if (tags.Contains(ushort.MaxValue))
		{
			region.CacheSpeEntity(this, LevelEntityTag.DefaultBorn, isActive: false);
		}
		else if (tags.Contains(65534))
		{
			region.CacheSpeEntity(this, LevelEntityTag.CheckPoint, isActive: false);
		}
		if (_buffManager != null)
		{
			_buffManager.RemoveAll(cleanBuffEvenIsSave);
		}
		StopAI();
		region.RefreshEntityAOIState(this, isFunctionActived: false);
		return true;
	}

	public override void LogicOnUpdate()
	{
		base.LogicOnUpdate();
		if (_syncTransDataList.Count > 0)
		{
			_syncTransElapsedTime += LgLevelConst.deltaTime;
			if (_syncTransElapsedTime >= 0.2f)
			{
				_syncTransElapsedTime = 0f;
				foreach (SyncTransformData syncTransData in _syncTransDataList)
				{
					if (syncTransData.type == LgLevelSyncTransformType.Move)
					{
						region.NotifySyncMove(null, LevelMoveReason.Move, LevelEntityType.Normal, this, position, position, null, syncTransData.speedRatio, syncTransData.dirType);
					}
					else if (syncTransData.type == LgLevelSyncTransformType.Rotate)
					{
						region.UpdateEntityRotationY(null, this, LevelEntityType.Normal, syncTransData.rotationY, isInstantly: false);
					}
					ClassPool.Put(syncTransData);
				}
				_syncTransDataList.Clear();
			}
		}
		UpdateDelayedInteraction();
	}

	internal void BeginDelayedInteraction(LevelPlayer player, int delayMilliseconds)
	{
		_delayedInteractPlayerId = player.id;
		_delayedInteractFrame = region.level.levelFrame + ((long)delayMilliseconds * 30L + 999) / 1000;
		OccupiedBy(EntityOccupationStatus.InteractAnimation);
	}

	private void UpdateDelayedInteraction()
	{
		if (_delayedInteractFrame != 0L && region.level.levelFrame >= _delayedInteractFrame)
		{
			long delayedInteractPlayerId = _delayedInteractPlayerId;
			bool flag = IsInOccupation(EntityOccupationStatus.InteractAnimation);
			_delayedInteractPlayerId = 0L;
			_delayedInteractFrame = 0L;
			ReleaseOccupation(EntityOccupationStatus.InteractAnimation);
			if (!flag)
			{
				LogicLog.LogError($"延迟交互被忽略：演播占用已失效，player={delayedInteractPlayerId}, entity={id}。");
			}
			else
			{
				region.ExecuteDelayedInteraction(region.GetPlayer(delayedInteractPlayerId), this);
			}
		}
	}

	internal void DiscardDelayedInteraction(long playerId = 0L)
	{
		if (_delayedInteractFrame != 0L && (playerId == 0L || playerId == _delayedInteractPlayerId))
		{
			LogicLog.LogError($"延迟交互被忽略：玩家离开或实体失活，player={_delayedInteractPlayerId}, entity={id}。");
			_delayedInteractPlayerId = 0L;
			_delayedInteractFrame = 0L;
			ReleaseOccupation(EntityOccupationStatus.InteractAnimation);
		}
	}

	private bool IsMovableObstacle()
	{
		return false;
	}

	public override bool UpdateMove(Vector3Logic position, EntityMoveDirType dirType = EntityMoveDirType.KeepVertical)
	{
		if (!base.UpdateMove(position, dirType))
		{
			return false;
		}
		region.terrain.MoveInQuadTree(this);
		if (this.HasTriggerRect())
		{
			region.terrain.MoveInBvhTree(this);
		}
		return true;
	}

	public bool UpdateMoveAndSync(Vector3Logic position, Vector3Logic pathPoint1, Vector3Logic? pathPoint2, float speedRatio, EntityMoveDirType dirType = EntityMoveDirType.KeepVertical)
	{
		bool result = UpdateMove(position, dirType);
		region.NotifySyncMove(null, LevelMoveReason.Move, LevelEntityType.Normal, this, position, pathPoint1, pathPoint2, speedRatio, dirType);
		return result;
	}

	protected override bool TeleportInNavMesh(Vector3Logic targetPoint)
	{
		if (navigator.isNavigating)
		{
			LogicLog.LogError("实体正在寻路，无法直接传送");
			return false;
		}
		return base.TeleportInNavMesh(targetPoint);
	}

	public void UpdateRotation(Vector3Logic euler, bool syncToClient)
	{
		dirUnnormalized = Vector3Logic.EulerXyToDirection(euler, requireNormalized: false);
		if (syncToClient)
		{
			region.UpdateEntityRotationY(null, this, LevelEntityType.Normal, (int)euler.y, isInstantly: false);
		}
	}

	private void TryAddMoveNotify(float speedRatio, EntityMoveDirType dirType)
	{
		GenDataIntoSyncTransformList(LgLevelSyncTransformType.Move).AddMoveSync(speedRatio, dirType);
	}

	private void TryAddRotateNotify(int rotationY)
	{
		GenDataIntoSyncTransformList(LgLevelSyncTransformType.Rotate).AddRatateSync(rotationY);
	}

	private SyncTransformData GenDataIntoSyncTransformList(LgLevelSyncTransformType syncType)
	{
		SyncTransformData syncTransformData = ((_syncTransDataList.Count == 0) ? null : _syncTransDataList.get_Item(_syncTransDataList.Count - 1));
		if (syncTransformData == null || syncTransformData.type != syncType)
		{
			syncTransformData = ClassPool.Get<SyncTransformData>();
			_syncTransDataList.Add(syncTransformData);
		}
		return syncTransformData;
	}

	public bool StartNavigation(Vector3Logic targetPosition)
	{
		return navigator.NavigateTo(targetPosition, moveSpeed);
	}

	public bool StartNavigation(Vector3Logic targetPosition, int speed)
	{
		return navigator.NavigateTo(targetPosition, speed);
	}

	public bool StartNavigation(Vector3Logic targetPosition, int speed, int stopRotationY)
	{
		return navigator.NavigateTo(targetPosition, speed, stopRotationY);
	}

	public void PauseNavigation()
	{
		navigator.SetActive(isActive: false);
	}

	public void StopNavigation(bool resetSpeed = true)
	{
		navigator.StopNavigation(resetSpeed, position);
	}

	public void StopNavigation(bool resetSpeed, Vector3Logic stopPos)
	{
		navigator.StopNavigation(resetSpeed, stopPos);
	}

	public bool IsEntityInSight(BaseEntity target)
	{
		if (target.navigator.isPhysical)
		{
			return false;
		}
		if (Math.Abs(target.position.y - position.y) > 150f)
		{
			return false;
		}
		if ((target.position - position).sqrMagnitude < (float)(entityConfig.viewRange * entityConfig.viewRange))
		{
			float num = Vector3Logic.Dot((target.position - position).normalized, dir);
			if (LgMathUtil.FastCos(entityConfig.viewAngle / 2, out var cosValue))
			{
				if (num >= cosValue)
				{
					return true;
				}
			}
			else
			{
				LogicLog.LogFatal($"关卡配置的实体视野范围：viewAngle非法: {entityConfig.viewAngle}");
			}
		}
		return false;
	}

	public void SetInteractType(byte value, bool syncToClientIfChanged)
	{
		if (interactType != value)
		{
			_lastInteractType = interactType;
			interactType = value;
			if (syncToClientIfChanged)
			{
				region.UpdateEntity(null, this, LevelEntityShowHideAction.None, stopMoveAndSyncPos: false);
			}
		}
	}

	public bool RecoverInteractType(bool syncToClientIfChanged)
	{
		if (interactType == _lastInteractType)
		{
			return false;
		}
		byte lastInteractType = _lastInteractType;
		_lastInteractType = interactType;
		interactType = lastInteractType;
		if (syncToClientIfChanged)
		{
			region.UpdateEntity(null, this, LevelEntityShowHideAction.None, stopMoveAndSyncPos: false);
		}
		return true;
	}

	public void OnRemove()
	{
		isRemoved = true;
		Singleton<SLevelLogicModule>.Instance.BehaviacManager.RemoveAgentFrom(this);
		Singleton<SLevelLogicModule>.Instance.StateMachineManager.RemoveFSM(this);
		StopBehavScript();
		ReleaseComponents();
		_buffManager?.RemoveAll(cleanBuffEvenIsSave: true);
		region.level.delayServiceMgr.CancelDelayByEntity(id);
	}

	public bool HasDynamicParam(EntityDynamicParamType type)
	{
		if (entityConfig?.paramMap == null)
		{
			return false;
		}
		return entityConfig.paramMap.ContainsKey(type);
	}

	public BaseEntityDynamicParam GetDynamicParam(EntityDynamicParamType type)
	{
		if (entityConfig?.paramMap == null)
		{
			return null;
		}
		if (entityConfig.paramMap.TryGetValue(type, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetObstacleActive(bool value)
	{
		if (isObstacleActive == value)
		{
			return;
		}
		isObstacleActive = value;
		bool flag = false;
		if (isObstacleActive && isAvailable)
		{
			flag = region.AddEntityObstacle(this);
		}
		else
		{
			region.RemoveEntityObstacle(this);
		}
		if (!flag || !entityConfig.obstacle.isStatic)
		{
			return;
		}
		foreach (LevelPlayer player in region.players)
		{
			if (!player.isInMainPhasing || player.entity.navigator.isPhysical)
			{
				continue;
			}
			Vector3Logic vector3Logic = player.entity.position;
			Vector3Logic realEndPos = default;
			Vector3Logic vector3Logic2 = default;
			bool flag2 = false;
			for (int num = 50; num <= 400; num *= 2)
			{
				if (region.terrain.FindNearestPoint(vector3Logic, out realEndPos, 150, num))
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				LogGame.LogError($"[Logic] 激活阻挡后，在最大4米水平查询半范围内未找到可行走点，尝试传送到最近传送点。Region={region.CfgRegionInstance.Id}, mcid={mcid}, playerId={player.id}, position={vector3Logic}");
				LevelEntity nearestPortal = region.GetNearestPortal(player);
				if (nearestPortal == null)
				{
					LogGame.LogError($"[Logic] 阻挡脱困失败，找不到任何传送点或出生点。Region={region.CfgRegionInstance.Id}, mcid={mcid}, playerId={player.id}, position={vector3Logic}");
					continue;
				}
				if (!region.terrain.FindNearestPoint(nearestPortal.position, out realEndPos) || FindCharacterBlockingEntity(realEndPos) != null)
				{
					LogGame.LogError($"[Logic] 阻挡脱困失败，最近传送点没有同时满足导航和碰撞条件的落点。Region={region.CfgRegionInstance.Id}, mcid={mcid}, playerId={player.id}, portalMcid={nearestPortal.mcid}, position={nearestPortal.position}");
					continue;
				}
				vector3Logic2 = nearestPortal.dirUnnormalized;
			}
			else if (!TryFindCharacterRecoveryPoint(vector3Logic, realEndPos, out realEndPos))
			{
				LogGame.LogError($"[Logic] 阻挡脱困失败，最近导航点周围四方向均不可到达或仍与Collider重叠，请检查道路和阻挡配置。Region={region.CfgRegionInstance.Id}, mcid={mcid}, playerId={player.id}, position={vector3Logic}");
				continue;
			}
			if (realEndPos != vector3Logic && !region.InnerTeleport(player, realEndPos, vector3Logic2, isNotify: true, LevelMoveReason.ShortTeleport))
			{
				LogGame.LogError($"[Logic] 阻挡脱困传送失败。Region={region.CfgRegionInstance.Id}, mcid={mcid}, playerId={player.id}, position={vector3Logic}, targetPos={realEndPos}");
			}
		}
	}

	private LevelEntity FindCharacterBlockingEntity(Vector3Logic point)
	{
		foreach (LevelEntity entity in region.entities)
		{
			ObstacleInfo obstacle = entity.entityConfig.obstacle;
			if (entity.isAvailable && entity.isObstacleActive && obstacle != null && !obstacle.invalid)
			{
				float y = Vector3Logic.DirectionToEulerXy(entity.dir).y;
				if (obstacle.IntersectsCharacterCapsule(entity.position, y, point, 30f, 100f))
				{
					return entity;
				}
			}
		}
		return null;
	}

	private bool TryFindCharacterRecoveryPoint(Vector3Logic playerPos, Vector3Logic navPos, out Vector3Logic targetPos)
	{
		targetPos = navPos;
		LevelEntity levelEntity = FindCharacterBlockingEntity(navPos);
		if (levelEntity == null)
		{
			return true;
		}
		List<Vector3Logic> list = ListPool<Vector3Logic>.Get();
		try
		{
			float y = Vector3Logic.DirectionToEulerXy(levelEntity.dir).y;
			for (int i = 0; i < 4; i++)
			{
				list.Add(levelEntity.entityConfig.obstacle.GetCharacterExitPoint(levelEntity.position, y, navPos, 30f, i));
			}
			for (int j = 0; j < list.Count; j++)
			{
				int index = j;
				for (int k = j + 1; k < list.Count; k++)
				{
					if ((list.get_Item(k) - playerPos).sqrMagnitude < (list.get_Item(index) - playerPos).sqrMagnitude)
					{
						index = k;
					}
				}
				Vector3Logic vector3Logic = list.get_Item(index);
				list.set_Item(index, list.get_Item(j));
				list.set_Item(j, vector3Logic);
				if (region.terrain.TryMove(navPos, vector3Logic, out var realEndPos))
				{
					float num = realEndPos.x - vector3Logic.x;
					float num2 = realEndPos.z - vector3Logic.z;
					if (!(num * num + num2 * num2 > 0.01f) && FindCharacterBlockingEntity(realEndPos) == null)
					{
						targetPos = realEndPos;
						return true;
					}
				}
			}
			return false;
		}
		finally
		{
			ListPool<Vector3Logic>.Put(list);
		}
	}

	public void SetAndStartBehavScrpt(string behavScriptName)
	{
		base.behavScriptName = behavScriptName;
		if (string.IsNullOrEmpty(behavScriptName))
		{
			StopBehavScript();
			return;
		}
		if (_behavScriptCom == null)
		{
			_behavScriptCom = AddComponent<LgBehavScriptComponent>();
			_behavScriptCom.onSwitchToNextScript += OnSwitchToNextScript;
		}
		_behavScriptCom.Play(behavScriptName);
	}

	private void StopBehavScript()
	{
		if (_behavScriptCom != null)
		{
			_behavScriptCom.onSwitchToNextScript -= OnSwitchToNextScript;
			RemoveComponent<LgBehavScriptComponent>();
			_behavScriptCom = null;
		}
	}

	private void OnSwitchToNextScript(string behavScriptName)
	{
		if (!string.IsNullOrEmpty(behavScriptName))
		{
			SetAndStartBehavScrpt(behavScriptName);
		}
	}

	public void ChangeSceneEffect(int effectCid, bool isAdd)
	{
		EntityPropSceneEffect entityPropSceneEffect = GetDynamicProperty(EntityDynamicPropertyType.SceneEffect) as EntityPropSceneEffect;
		if (isAdd && entityPropSceneEffect == null)
		{
			entityPropSceneEffect = new EntityPropSceneEffect();
			entityPropSceneEffect.effectIds = new List<int>();
			AddDynamicProperty(entityPropSceneEffect);
		}
		if (isAdd)
		{
			entityPropSceneEffect.effectIds.Add(effectCid);
		}
		else
		{
			entityPropSceneEffect?.effectIds.Remove(effectCid);
		}
	}

	public void ChangeBindEffect(int effectResid, int bindPoint, bool isAdd)
	{
		EntityPropEntityBindEffect orAddDynProperty = GetOrAddDynProperty<EntityPropEntityBindEffect>(EntityDynamicPropertyType.EntityBindEffect);
		if (isAdd)
		{
			orAddDynProperty.effectResCid = effectResid;
			orAddDynProperty.bindPoint = bindPoint;
		}
		else
		{
			orAddDynProperty.effectResCid = 0;
			orAddDynProperty.bindPoint = 0;
		}
	}

	public bool CanFollowHero(LevelPlayer player)
	{
		if (!isAvailable || !_isFunctionEnabled || player.entity == null || region != player.region)
		{
			LogGame.LogError($"实体当前无法跟随玩家，需实体已激活且与玩家处于同一地区。实体:{id}，玩家:{player.id}");
			return false;
		}
		if (!isNavAgent && entityConfig.obstacle.isStatic)
		{
			LogGame.LogError($"静态阻挡实体不支持跟随寻路。实体:{id}，mcid:{mcid}");
			return false;
		}
		return true;
	}

	public void FollowHero(LevelPlayer player)
	{
		if (player.entityFollowingMe != this)
		{
			RemoveComponent<LgFollowHeroComponent>();
			player.entityFollowingMe?.StopFollow(player);
			AddComponent<LgFollowHeroComponent>().SetHero(player.entity);
		}
	}

	public void StopFollow(LevelPlayer player)
	{
		if (this == player.entityFollowingMe)
		{
			RemoveComponent<LgFollowHeroComponent>();
		}
	}

	public void Attack(LevelPlayer player)
	{
		region.TryStartBattle(player, this, BattleTeamId.Blue);
	}

	public void ChangeAlertEnemy(BaseEntity enemyEntity, float alertValue)
	{
		region.UpdateEntityAlert(this, enemyEntity, (int)alertValue);
	}

	public void Reset(bool cleanBuffEvenIsSave)
	{
		DisableFunction(cleanBuffEvenIsSave);
		Init(id, region, _initData.isSaveData ? new LevelEntityCtorData(entityConfig) : _initData);
		if (isNavAgent)
		{
			region.terrain.TeleportAgentTo(ObstacleId, position);
		}
		if (isAvailable)
		{
			EnableFunction();
		}
	}

	private void StopExecNavigation()
	{
		LgNpcNavAssistantComponent component = GetComponent<LgNpcNavAssistantComponent>();
		if (component != null && !component.combinedWithOtherComponent)
		{
			component.StopAndDestroy();
		}
	}

	public override IPOD GeneratePOD()
	{
		LevelEntityPOD levelEntityPOD = new LevelEntityPOD();
		levelEntityPOD.id = id;
		levelEntityPOD.type = LevelEntityType.Normal;
		levelEntityPOD.IsRemoved = isRemoved;
		LevelNormalEntityPOD levelNormalEntityPOD = (levelEntityPOD.normal = new LevelNormalEntityPOD());
		levelNormalEntityPOD.mcid = ((_entityConfig != null) ? _entityConfig.id : 0);
		levelEntityPOD.x = (int)position.x;
		levelEntityPOD.y = (int)position.y;
		levelEntityPOD.z = (int)position.z;
		Vector3Int euler = Vector3Logic.DirectionToEulerXy(dir);
		levelEntityPOD.dirEuler = Vector3Int.ToIntEuler(euler);
		levelEntityPOD.isActive = isActive;
		levelNormalEntityPOD.curAnimationCid = curAnimationCid;
		levelNormalEntityPOD.isObstacleActive = isObstacleActive;
		levelNormalEntityPOD.unsafe_tags = tags?.ToList();
		levelNormalEntityPOD.execCount = execCount;
		levelNormalEntityPOD.unsafe_services = serviceMgr.ToServiceCidList();
		levelNormalEntityPOD.interactType = interactType;
		levelNormalEntityPOD.unsafe_elevatorFloorActive = this.GetElevatorFloorActivation()?.ToList();
		levelNormalEntityPOD.isCheckPointActive = isCheckPointActive;
		levelNormalEntityPOD.unsafe_areaEffectCids = (GetDynamicProperty(EntityDynamicPropertyType.SceneEffect) as EntityPropSceneEffect)?.effectIds?.Clone();
		EntityPropEntityBindEffect entityPropEntityBindEffect = GetDynamicProperty(EntityDynamicPropertyType.EntityBindEffect) as EntityPropEntityBindEffect;
		levelNormalEntityPOD.bindEffectRes = entityPropEntityBindEffect?.effectResCid ?? 0;
		levelNormalEntityPOD.effectBindPoint = entityPropEntityBindEffect?.bindPoint ?? 0;
		levelNormalEntityPOD.loopAudio = (GetDynamicProperty(EntityDynamicPropertyType.Audio) as EntityPropAudio)?.loopAudioCid ?? 0;
		levelNormalEntityPOD.unsafe_buffs = _buffManager?.GenerateBuffPODs();
		levelNormalEntityPOD.behavScriptName = behavScriptName;
		levelNormalEntityPOD.customEntityCid = customEntityCid;
		levelNormalEntityPOD.customMapUIEntityCid = customMapUIEntityCid;
		if (_serviceUnitEnabled.Count > 0)
		{
			Dictionary<long, bool> dictionary = (levelNormalEntityPOD.unsafe_serviceUnitEnabled = new Dictionary<long, bool>());
			foreach (KeyValuePair<ServiceUnitIdIndex, bool> item in _serviceUnitEnabled)
			{
				dictionary.set_Item(item.Key.ToLong(), item.Value);
			}
		}
		return levelEntityPOD;
	}

	private List<bool> GetInitElevatorFloorActive()
	{
		IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> readOnlyDictionary = entityConfig?.paramMap;
		if (readOnlyDictionary == null)
		{
			return null;
		}
		if (readOnlyDictionary.TryGetValue(EntityDynamicParamType.Elevator, out var value))
		{
			return ((value as EntityParamElevator).floors as List<ElevatorFloorData>).ConvertAll(_convertElevatorToActiveList);
		}
		return null;
	}

	private bool GetInitIsCheckPointActive()
	{
		IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> readOnlyDictionary = entityConfig?.paramMap;
		if (readOnlyDictionary == null)
		{
			return false;
		}
		if (readOnlyDictionary.TryGetValue(EntityDynamicParamType.CheckPoint, out var value))
		{
			return (value as EntityParamCheckPoint).isActive;
		}
		return false;
	}

	public EntityDynamicParamType GetPhysicType()
	{
		if (entityConfig == null)
		{
			return EntityDynamicParamType.None;
		}
		if (GetDynamicParam(EntityDynamicParamType.TriggerRect) is EntityParamTriggerRect { isPhysicNavTrigger: not false })
		{
			foreach (KeyValuePair<EntityDynamicParamType, BaseEntityDynamicParam> item in entityConfig.paramMap)
			{
				EntityDynamicParamType key = item.Key;
				if (key == EntityDynamicParamType.Elevator || key == EntityDynamicParamType.House)
				{
					return item.Key;
				}
			}
		}
		return EntityDynamicParamType.None;
	}

	public void OnAOIRangeEnter(long playerId)
	{
		_aoiRangeSubscribers.Add(playerId);
	}

	public void OnAOIRangeExit(long playerId)
	{
		_aoiRangeSubscribers.Remove(playerId);
	}

	public LevelEntityMapPOD GenerateMapPOD(LevelPlayer player, List<int> validOfferingQuests)
	{
		LevelEntityMapPOD levelEntityMapPOD = new LevelEntityMapPOD
		{
			id = id,
			mcid = entityConfig.id,
			mapUIEntityCid = mapUIEntityCid,
			x = (int)position.x,
			y = (int)position.y,
			z = (int)position.z
		};
		Vector3Int euler = Vector3Logic.DirectionToEulerXy(dir);
		levelEntityMapPOD.dir = Vector3Int.ToIntEuler(euler);
		levelEntityMapPOD.isObstacleActive = isObstacleActive;
		levelEntityMapPOD.isCheckPointActive = isCheckPointActive;
		levelEntityMapPOD.isCheckPoint = HasDynamicParam(EntityDynamicParamType.CheckPoint);
		levelEntityMapPOD.unsafe_quests = validOfferingQuests;
		return levelEntityMapPOD;
	}

	public void SetTemporarilyHidden(bool hidden)
	{
		if (isTemporarilyHidden != hidden)
		{
			isTemporarilyHidden = hidden;
			if (isAvailable && _isFunctionEnabled)
			{
				region.RefreshEntityAOIVisibility(this);
			}
		}
	}

	public override void OnReset()
	{
		_delayedInteractPlayerId = 0L;
		_delayedInteractFrame = 0L;
		isTemporarilyHidden = false;
		Singleton<SLevelLogicModule>.Instance.BehaviacManager.RemoveAgentFrom(this);
		if (stateMachine != null)
		{
			Singleton<SLevelLogicModule>.Instance.StateMachineManager.RemoveFSM(this);
			stateMachine = null;
		}
		ClassPool.Put(serviceMgr);
		serviceMgr = null;
		foreach (SyncTransformData syncTransData in _syncTransDataList)
		{
			ClassPool.Put(syncTransData);
		}
		_syncTransDataList.Clear();
		_syncTransElapsedTime = 0f;
		_entityConfig = null;
		isObstacleActive = false;
		interactType = 0;
		_lastInteractType = 0;
		triggerRect = default;
		triggerRectHalfHeight = 0;
		bvhBounds = default;
		tags?.Clear();
		tags = null;
		isTriggerRectRotated = false;
		execCount = 0;
		_aoiRangeSubscribers.Clear();
		_initData = default;
		meetShowCondition = false;
		_isFunctionEnabled = false;
		isNonpersistent = false;
		curAnimationCid = 0;
		_behavScriptCom = null;
		monsterTeamGroupCid = 0;
		customMapUIEntityCid = -1;
		customEntityCid = 0;
		base.OnReset();
	}
}
