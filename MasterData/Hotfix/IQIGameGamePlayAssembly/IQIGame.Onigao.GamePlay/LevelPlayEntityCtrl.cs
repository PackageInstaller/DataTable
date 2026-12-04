using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayEntityCtrl : LevelPlaySubBaseCtrl, IConditionEnviromentPropFetcher
{
	private LevelCharacterEntity _characterEntity;

	private QuadTree<LevelPlayBaseEntity> _entityQuadTree;

	private BVHTree2D<LevelPlayBaseEntity> _triggerBVHTree;

	private List<DropItemPlay> _dropItemPlays = new List<DropItemPlay>();

	private Dictionary<int, uint> _deadingEntitys = new Dictionary<int, uint>();

	private bool _disposed;

	private bool _initialBindEffectsPreloaded;

	private float _checkTime;

	private Dictionary<BaseEntityDynamicParam, LevelPlayBaseEntity> _currentParamMapping = new Dictionary<BaseEntityDynamicParam, LevelPlayBaseEntity>();

	private Dictionary<BaseEntityDynamicParam, LevelPlayBaseEntity> _updateParmMapping = new Dictionary<BaseEntityDynamicParam, LevelPlayBaseEntity>();

	private EntityOccupationStatus[] _cacheOccupationDefines;

	public Transform entityHolder { get; private set; }

	public Dictionary<int, LevelCharacterEntity> heroEntities { get; set; } = new Dictionary<int, LevelCharacterEntity>();

	public Dictionary<int, LevelPlayBaseEntity> entitys { get; set; } = new Dictionary<int, LevelPlayBaseEntity>();

	public Dictionary<int, List<LevelPlayBaseEntity>> mcidEntityMap { get; set; } = new Dictionary<int, List<LevelPlayBaseEntity>>();

	public DynParamProcessBase[] dynParamPrcoesses { get; private set; }

	public Dictionary<LevelPlayBaseEntity, EntityParamTriggerRect> triggerRangeEntitys { get; set; } = new Dictionary<LevelPlayBaseEntity, EntityParamTriggerRect>();

	public LevelNormalEntity toInteractEntity { get; set; }

	public bool activeLogicUpdate { get; private set; }

	public DynParamEffectiveList dynParamEffectiveList { get; } = new DynParamEffectiveList();

	public int FetchConditionProp(ConditionBlackboard blackboard, ConditionEnviromentPropType type, IReadOnlyList<int> curValueParams)
	{
		switch (type)
		{
		case ConditionEnviromentPropType.LevelParams:
		{
			levelPlayCtrl.levelParams.TryGetValue(curValueParams.get_Item(0), out var value);
			return value;
		}
		case ConditionEnviromentPropType.EntityActive:
			if (GetPropFetcherById(curValueParams.get_Item(0)) == null)
			{
				return 0;
			}
			return 1;
		case ConditionEnviromentPropType.ClientTimeDayHour:
			return levelPlayCtrl.curTimeHour;
		case ConditionEnviromentPropType.Random:
		{
			int maxExclusive = curValueParams.get_Item(0);
			return UnityEngine.Random.Range(0, maxExclusive);
		}
		default:
			throw new Exception($"关卡视图层不支持的条件类型：1 - {type}");
		}
	}

	public IConditionEntityPropTypeFetcher GetPropFetcherById(int id)
	{
		return GetEntityByMcid(id);
	}

	public LevelPlayEntityCtrl()
	{
		AddMsgListener();
	}

	public LevelCharacterEntity GetMainCharacter()
	{
		return _characterEntity;
	}

	private async UniTask AddEntityByDynData(DynLevelEntity dynEntity, LevelEntityShowHideAction showHideAction)
	{
		LevelPlayBaseEntity entity = LevelEntityFactory.CreateEntity(dynEntity);
		entitys.Add(entity.id, entity);
		if (!mcidEntityMap.TryGetValue(dynEntity.mcid, out var value))
		{
			value = ListPool<LevelPlayBaseEntity>.Get();
			mcidEntityMap.Add(dynEntity.mcid, value);
		}
		value.Add(entity);
		if (entity is LevelPlayRealityEntity levelPlayRealityEntity)
		{
			if (await levelPlayRealityEntity.LoadAndInstantiate(entityHolder) != EntityLoadState.Error && !_disposed && entitys.ContainsKey(entity.id))
			{
				OnEntityCreate(entity, showHideAction);
			}
		}
		else
		{
			OnEntityCreate(entity, LevelEntityShowHideAction.None);
		}
	}

	private DynLevelEntity RemoveEntity(int id, bool playDie = true)
	{
		if (regionCtrl.levelRegion.RemoveDynEntity(id, out var dynLevelEntity) && entitys.TryGetValue(id, out var value))
		{
			entitys.Remove(id);
			if (mcidEntityMap.TryGetValue(value.GetDynLevelEntity().mcid, out var value2))
			{
				value2.Remove(value);
			}
			OnEntityDestroy(value, playDie);
			return dynLevelEntity;
		}
		return null;
	}

	private void SetEntityActivation(LevelPlayBaseEntity entity, bool active, LevelEntityShowHideAction showHideAction, int customActiveAnimId = 0)
	{
		if (_deadingEntitys.TryGetValue(entity.id, out var value))
		{
			_deadingEntitys.Remove(entity.id);
			value.StopTimer(invokeComplete: true);
		}
		if (active)
		{
			entity.SetEntityActive(active: true);
			entity.RefreshQuestState();
			OnLevelEntityAdded(entity);
			LevelAnimationComponent animationComponent = entity.GetAnimationComponent();
			if (animationComponent == null)
			{
				return;
			}
			int curAnimationCid = entity.GetDynLevelEntity().curAnimationCid;
			if (customActiveAnimId > 0)
			{
				animationComponent.StartAnimAction(customActiveAnimId);
				return;
			}
			if (curAnimationCid > 0)
			{
				animationComponent.RestoreDefaultAnimation();
				return;
			}
			DynLevelEntity dynLevelEntity = entity.GetDynLevelEntity();
			if (dynLevelEntity != null && dynLevelEntity.activateWallActionPlay)
			{
				animationComponent.PlayStateOpenCloseEnd(!dynLevelEntity.isObstacleActive);
			}
			else if (showHideAction == LevelEntityShowHideAction.PlayBornOnAdd || showHideAction == LevelEntityShowHideAction.PlayAnimOnAddRemove)
			{
				animationComponent.PlayBorn();
			}
		}
		else
		{
			OnLevelEntityRemoved(entity);
			entity.GetAnimationComponent()?.ResetAnim();
			entity.SetEntityActive(active: false);
		}
	}

	private void OnHeroEntityCreate(LevelCharacterEntity heroEntity)
	{
		heroEntity.OnEntityBirth();
		if (heroEntity.isMine)
		{
			heroEntity.PlayTeleportEfxLater().Forget();
		}
	}

	private void OnEntityCreate(LevelPlayBaseEntity entity, LevelEntityShowHideAction showHideAction, bool loadBindEffect = true)
	{
		entity.OnEntityBirth();
		SetEntityActivation(entity, entity.active, showHideAction);
		if (loadBindEffect)
		{
			ShowEntityBindEffect(entity).Forget();
		}
	}

	private UniTask ShowEntityBindEffect(LevelPlayBaseEntity entity)
	{
		DynLevelEntity dynLevelEntity = entity.GetDynLevelEntity();
		if (dynLevelEntity.bindEffectResId != 0)
		{
			return regionCtrl.effectCtrl.ShowEntityEffect(entity, (EntityBindPointCommonType)dynLevelEntity.effectBindPoint, dynLevelEntity.bindEffectResId, Vector3.zero, playStartPart: false);
		}
		return UniTask.CompletedTask;
	}

	private void OnEntityDestroy(LevelPlayBaseEntity entity, bool playDie)
	{
		entity.BroadcastComponentEvent(TComponentEvent.OnEntityObjectStartHide);
		MsgDispatcher.Broadcast(MsgEventType.Level_EntityStartHide, entity.id);
		OnLevelEntityRemoved(entity);
		if (playDie)
		{
			KillEntity(entity, needFree: true).Forget();
		}
		else
		{
			entity.Free();
		}
	}

	private async UniTask KillEntity(LevelPlayBaseEntity entity, bool needFree)
	{
		LevelAnimationComponent animationComponent = entity.GetAnimationComponent();
		if (animationComponent != null && animationComponent.PlayDie())
		{
			float num = 2.5f;
			DynLevelEntity dynLevelEntity = entity.GetDynLevelEntity();
			if (dynLevelEntity != null && dynLevelEntity.cfgLevelEntity != null)
			{
				int dieDuration = dynLevelEntity.cfgLevelEntity.DieDuration;
				num = ((dieDuration > 0) ? dieDuration.MillisecToSec() : num);
			}
			uint num2 = Singleton<TimerManager>.Instance.StartOneTimer(num);
			_deadingEntitys.Add(entity.id, num2);
			await num2.AwaitTimer();
			if (_disposed)
			{
				return;
			}
			_deadingEntitys.Remove(entity.id);
		}
		if (needFree)
		{
			entity.Free();
		}
	}

	public void QTRetrieveObjects(List<LevelPlayBaseEntity> returnObjects, Rect area)
	{
		_entityQuadTree.RetrieveObjects(returnObjects, area);
	}

	public void BVHRetrieveObjects(List<LevelPlayBaseEntity> returnObjects, BVHBounds2D bounds)
	{
		_triggerBVHTree.RetrieveObjects(returnObjects, bounds);
	}

	public void AddEntityTriggerRange(LevelPlayBaseEntity entity, EntityParamTriggerRect triggerRect)
	{
		if (triggerRangeEntitys.TryAdd(entity, triggerRect))
		{
			BVHBounds2D bVHBounds = entity.GetBVHBounds(triggerRect.rect, triggerRect.isRotatable);
			entity.bvhBounds = bVHBounds;
			_triggerBVHTree.Insert(entity);
		}
	}

	protected void OnLevelEntityAdded(LevelPlayBaseEntity entity)
	{
		Vector3 vector = GameMathUtil.LogicPos2UnityPosV2(entity.x, entity.z);
		entity.quadTreePos = vector;
		_entityQuadTree.Insert(entity);
		DynLevelEntity dynLevelEntity = entity.GetDynLevelEntity();
		if (dynLevelEntity != null && dynLevelEntity.levelEntityConfig != null)
		{
			IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> paramMap = dynLevelEntity.levelEntityConfig.paramMap;
			if (paramMap != null)
			{
				foreach (KeyValuePair<EntityDynamicParamType, BaseEntityDynamicParam> item in paramMap)
				{
					dynParamPrcoesses[(int)item.Key]?.OnEntityAddProcess(entity, item.Value, in paramMap);
				}
			}
		}
		regionCtrl.displayObjCtrl.OnAddEntity(entity as LevelPlayRealityEntity);
		regionCtrl.mapRoomCtrl.OnAddEntity(entity as LevelPlayRealityEntity);
	}

	protected void OnLevelEntityRemoved(LevelPlayBaseEntity entity)
	{
		regionCtrl.displayObjCtrl.OnRemoveEntity(entity as LevelPlayRealityEntity);
		regionCtrl.mapRoomCtrl.OnRemoveEntity(entity as LevelPlayRealityEntity);
		_entityQuadTree.Remove(entity);
		if (triggerRangeEntitys.Remove(entity))
		{
			_triggerBVHTree.Remove(entity);
		}
		if (entity == toInteractEntity)
		{
			toInteractEntity = null;
		}
	}

	public void RefreshEntityLayerData(LevelPlayBaseEntity entity)
	{
		Vector3 vector = GameMathUtil.LogicPos2UnityPosV2(entity.x, entity.z);
		_entityQuadTree.Update(entity, vector);
		regionCtrl.displayObjCtrl.UpdateEntity(entity as LevelPlayRealityEntity);
		if (triggerRangeEntitys.TryGetValue(entity, out var value))
		{
			BVHBounds2D bVHBounds = entity.GetBVHBounds(value.rect, value.isRotatable);
			_triggerBVHTree.Update(entity, bVHBounds);
		}
	}

	protected override void OnDispose()
	{
		_disposed = true;
		DisposeLogic();
		RemoveMsgListener();
		foreach (DropItemPlay dropItemPlay in _dropItemPlays)
		{
			dropItemPlay.Release();
		}
		_dropItemPlays.Clear();
		_characterEntity = null;
		if (_deadingEntitys.Count > 0)
		{
			List<uint> list = ListPool<uint>.Get();
			list.AddRangValue(_deadingEntitys);
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i).StopTimer(invokeComplete: true);
			}
			ListPool<uint>.Put(list);
			_deadingEntitys.Clear();
		}
		foreach (KeyValuePair<int, LevelCharacterEntity> heroEntity in heroEntities)
		{
			heroEntity.Value.Free();
		}
		heroEntities.Clear();
		foreach (KeyValuePair<int, LevelPlayBaseEntity> entity in entitys)
		{
			entity.Value.Free();
		}
		entitys.Clear();
		foreach (KeyValuePair<int, List<LevelPlayBaseEntity>> item in mcidEntityMap)
		{
			ListPool<LevelPlayBaseEntity>.Put(item.Value);
		}
		mcidEntityMap.Clear();
		_entityQuadTree = null;
		_triggerBVHTree = null;
		ManagerCenter.Entity.DisableGroup(3);
		ManagerCenter.Entity.DisableGroup(17);
	}

	protected virtual async UniTask AddEntityPreload()
	{
		entityHolder = new GameObject("Entitys").transform;
		List<UniTask> tasks = ListPool<UniTask>.Get();
		foreach (KeyValuePair<int, LevelCharacterEntity> heroEntity in heroEntities)
		{
			tasks.Add(heroEntity.Value.Preload(entityHolder));
			LevelCharacterEntity value = heroEntity.Value;
			if (value.isMine && _characterEntity == null)
			{
				_characterEntity = value;
			}
		}
		foreach (KeyValuePair<int, LevelPlayBaseEntity> entity in entitys)
		{
			tasks.Add(PreloadEntity(entity.Value));
		}
		try
		{
			await UniTask.WhenAll(tasks);
			if (_disposed)
			{
				throw new OperationCanceledException();
			}
			_initialBindEffectsPreloaded = true;
			EnsureTriggerRanges();
		}
		finally
		{
			ListPool<UniTask>.Put(tasks);
		}
	}

	private async UniTask PreloadEntity(LevelPlayBaseEntity entity)
	{
		LevelPlayRealityEntity levelPlayRealityEntity = entity as LevelPlayRealityEntity;
		bool flag = levelPlayRealityEntity != null;
		if (flag)
		{
			flag = await levelPlayRealityEntity.LoadAndInstantiate(entityHolder) == EntityLoadState.Error;
		}
		if (!flag)
		{
			await ShowEntityBindEffect(entity);
		}
	}

	protected override void OnModuleGameplayInit()
	{
		dynParamPrcoesses = RegisterDynParamProcess.CreateDynParamProcesses(regionCtrl);
		ManagerCenter.Entity.EnableGroup(3);
		ManagerCenter.Entity.EnableGroup(17);
		regionCtrl.sceneCtrl.AddPreloadAfterScene(AddEntityPreload);
		DynLevelRegion levelRegion = regionCtrl.levelRegion;
		foreach (DynLevelHeroEntity dynHeroEntity in levelRegion.dynHeroEntitys)
		{
			LevelCharacterEntity levelCharacterEntity = LevelEntityFactory.CreateEntity(dynHeroEntity);
			heroEntities.Add(levelCharacterEntity.id, levelCharacterEntity);
		}
		foreach (DynLevelEntity dynLevelEntity in levelRegion.dynLevelEntitys)
		{
			LevelPlayBaseEntity levelPlayBaseEntity = LevelEntityFactory.CreateEntity(dynLevelEntity);
			entitys.Add(levelPlayBaseEntity.id, levelPlayBaseEntity);
			if (!mcidEntityMap.TryGetValue(dynLevelEntity.mcid, out var value))
			{
				value = ListPool<LevelPlayBaseEntity>.Get();
				mcidEntityMap.Add(dynLevelEntity.mcid, value);
			}
			value.Add(levelPlayBaseEntity);
		}
	}

	protected override void OnSceneLoaded()
	{
		Rect boundsRect = regionCtrl.navigationCtrl.boundsRect;
		_entityQuadTree = new QuadTree<LevelPlayBaseEntity>(boundsRect);
		EnsureTriggerRanges();
		foreach (KeyValuePair<int, LevelCharacterEntity> heroEntity in heroEntities)
		{
			OnHeroEntityCreate(heroEntity.Value);
		}
		foreach (KeyValuePair<int, LevelPlayBaseEntity> entity in entitys)
		{
			LevelPlayBaseEntity value = entity.Value;
			OnEntityCreate(value, LevelEntityShowHideAction.None, !_initialBindEffectsPreloaded);
		}
		InitLogicInternal();
		activeLogicUpdate = true;
		regionCtrl.playerCharacterCtrl.Active();
	}

	protected override void OnUpdate(float deltaTime)
	{
		LevelPlayBaseEntity levelPlayBaseEntity = null;
		int valueOrDefault = (regionCtrl?.levelPlayCtrl?.levelPlayer?.manualTrackingEntity).GetValueOrDefault();
		foreach (KeyValuePair<int, LevelPlayBaseEntity> entity in entitys)
		{
			LevelPlayBaseEntity value = entity.Value;
			if (valueOrDefault != 0 && value.id == valueOrDefault)
			{
				levelPlayBaseEntity = value;
			}
			if (value.active)
			{
				value.OnUpdate(deltaTime);
			}
		}
		foreach (KeyValuePair<int, LevelCharacterEntity> heroEntity in heroEntities)
		{
			heroEntity.Value.OnUpdate(deltaTime);
		}
		UpdateLogicInternal(deltaTime);
		UpdateDropItems(deltaTime);
		if (levelPlayBaseEntity != null && !levelPlayBaseEntity.isMannualTrackable)
		{
			Singleton<LevelPlayModule>.Instance.MarkTrackingEntity(0);
		}
	}

	public LevelPlayBaseEntity GetEntityByMcid(int id)
	{
		if (mcidEntityMap.TryGetValue(id, out var value))
		{
			if (value.Count == 0)
			{
				return null;
			}
			if (value.Count > 1)
			{
				LogGame.LogError("通过mcid获取实体时，发现了多个相同mcid的实体，可能有克隆出来的实体，目前克隆出来的实体不支持直接通过mcid获取，因为包含多个，请找程序商量解决方式。");
			}
			return value.get_Item(0);
		}
		return null;
	}

	public async UniTask ShowEntityDrop(int srcEntityId, List<ItemShowPOD> items)
	{
		Vector3 vector;
		if (srcEntityId != 0 && entitys.TryGetValue(srcEntityId, out var value))
		{
			vector = ((!(value is LevelPlayRealityEntity { isSuccessfullyLoaded: not false })) ? value.unityPosOfData : value.GetComponent<EntityBindPointComponent>(ETComponentType.EntityBindPoint).GetBindPoint(EntityBindPointCommonType.Middle).position);
		}
		else
		{
			TransformAgent transform = GetMainCharacter().transform;
			vector = transform.position + transform.forward;
			vector.y += 0.5f;
		}
		List<Vector3> landPoints = ListPool<Vector3>.Get();
		List<UniTask> tasks = ListPool<UniTask>.Get();
		GameScenePlayUtil.GetRandomPointInCircleOnGround(vector, 0.8f, items.Count, landPoints);
		for (int i = 0; i < items.Count; i++)
		{
			ItemShowPOD itemShowPOD = items.get_Item(i);
			LevelDropItemPlay levelDropItemPlay = ClassPool<LevelDropItemPlay>.Get();
			_dropItemPlays.Add(levelDropItemPlay);
			tasks.Add(levelDropItemPlay.Show(itemShowPOD.cid, itemShowPOD.num, vector, landPoints.get_Item(i)));
		}
		await UniTask.WhenAll(tasks);
		ListPool<UniTask>.Put(tasks);
		ListPool<Vector3>.Put(landPoints);
	}

	private void UpdateDropItems(float deltaTime)
	{
		if (_dropItemPlays.Count <= 0)
		{
			return;
		}
		for (int num = _dropItemPlays.Count - 1; num >= 0; num--)
		{
			DropItemPlay dropItemPlay = _dropItemPlays.get_Item(num);
			dropItemPlay.Update(deltaTime);
			if (dropItemPlay.isExpired)
			{
				dropItemPlay.Release();
				_dropItemPlays.RemoveAt(num);
			}
		}
	}

	public void RefreshInteactHeadIndicator(LevelNormalEntity entity)
	{
		LevelNormalEntity levelNormalEntity = toInteractEntity;
		toInteractEntity = entity;
		levelNormalEntity?.OnIndicatorChange();
		toInteractEntity?.OnIndicatorChange();
	}

	public void PlayRevive(long pid)
	{
		foreach (KeyValuePair<int, LevelCharacterEntity> heroEntity in heroEntities)
		{
			LevelCharacterEntity value = heroEntity.Value;
			if ((value.GetDynEntityData() as DynLevelHeroEntity).playerId == pid)
			{
				value.GetAnimationComponent().ResetAnim();
				break;
			}
		}
	}

	public void AdjustAllExistedEntityPos()
	{
		foreach (KeyValuePair<int, LevelPlayBaseEntity> entity in entitys)
		{
			entity.Deconstruct(out var _, out var value);
			if (value is LevelNormalEntity levelNormalEntity)
			{
				levelNormalEntity.AdjustPos2GroundCollider();
			}
		}
	}

	private void InitLogicInternal()
	{
		dynParamEffectiveList.onParamEffectAdded += OnParamEffectiveAdded;
		dynParamEffectiveList.onParamEffectRemoved += OnParamEffectiveRemoved;
		dynParamEffectiveList.onParamListChanged += OnParamEffectiveListChanged;
		MsgDispatcher.AddListener<LevelPlayBaseEntity, EntityParamSwitchState, int>(MsgEventType.Level_EntityStateChanged, OnTriggerEntityStateChanged);
	}

	private void DisposeLogic()
	{
		MsgDispatcher.RemoveListener<LevelPlayBaseEntity, EntityParamSwitchState, int>(MsgEventType.Level_EntityStateChanged, OnTriggerEntityStateChanged);
	}

	private void UpdateLogicInternal(float deltaTime)
	{
		if (activeLogicUpdate)
		{
			_checkTime += deltaTime;
			if (_checkTime >= 0.2f)
			{
				_checkTime = 0f;
				CheckEntityLogic();
			}
		}
	}

	protected void CheckEntityLogic()
	{
		if (GetMainCharacter() != null)
		{
			CollectTriggerParams(_updateParmMapping);
			CollectionsExtension.Swap(ref _currentParamMapping, ref _updateParmMapping);
			dynParamEffectiveList.UpdateParamEffectives(_updateParmMapping, _currentParamMapping);
		}
	}

	private void CollectTriggerParams(Dictionary<BaseEntityDynamicParam, LevelPlayBaseEntity> result)
	{
		result.Clear();
		LevelCharacterEntity mainCharacter = GetMainCharacter();
		if (mainCharacter == null)
		{
			return;
		}
		Vector3 unityVec3Pos = mainCharacter.GetUnityVec3Pos();
		List<LevelPlayBaseEntity> list = ListPool<LevelPlayBaseEntity>.Get();
		if (triggerRangeEntitys.Count > 0)
		{
			BVHBounds2D bounds = BVHBounds2D.FromPosSize(unityVec3Pos, ViewEntityConst.CharacterObbSize);
			BVHRetrieveObjects(list, bounds);
		}
		if (list.Count == 0)
		{
			ListPool<LevelPlayBaseEntity>.Put(list);
			return;
		}
		foreach (LevelPlayBaseEntity item in list)
		{
			IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> readOnlyDictionary = null;
			DynLevelEntity dynLevelEntity = item.GetDynLevelEntity();
			if (dynLevelEntity != null)
			{
				readOnlyDictionary = dynLevelEntity.levelEntityConfig.paramMap;
			}
			if (readOnlyDictionary == null)
			{
				continue;
			}
			BaseEntityDynamicParam triggerParam = GetTriggerParam(readOnlyDictionary, out var ignoreTriggerHeight);
			EntityParamTriggerRect entityParamTriggerRect = null;
			if (triggerParam == null || !readOnlyDictionary.TryGetValue(EntityDynamicParamType.TriggerRect, out var value))
			{
				continue;
			}
			entityParamTriggerRect = value as EntityParamTriggerRect;
			if (CheckInTriggerRect(item, ignoreTriggerHeight))
			{
				if (triggerParam != null)
				{
					result.set_Item(triggerParam, item);
				}
				result.set_Item((BaseEntityDynamicParam)entityParamTriggerRect, item);
			}
		}
		ListPool<LevelPlayBaseEntity>.Put(list);
	}

	private BaseEntityDynamicParam GetTriggerParam(IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> paramMap, out bool ignoreTriggerHeight)
	{
		ignoreTriggerHeight = false;
		for (int i = 0; i < dynParamPrcoesses.Length; i++)
		{
			DynParamProcessBase dynParamProcessBase = dynParamPrcoesses[i];
			if (dynParamProcessBase != null && dynParamProcessBase.isContainTriggerRect && paramMap.TryGetValue((EntityDynamicParamType)i, out var value))
			{
				ignoreTriggerHeight = dynParamProcessBase.ignoreTriggerHeight;
				return value;
			}
		}
		return null;
	}

	private void EnsureTriggerRanges()
	{
		if (_triggerBVHTree != null)
		{
			return;
		}
		_triggerBVHTree = new BVHTree2D<LevelPlayBaseEntity>(BVHBounds2D.FromRect(regionCtrl.navigationCtrl.boundsRect));
		foreach (LevelPlayBaseEntity value2 in entitys.Values)
		{
			IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> readOnlyDictionary = value2.GetDynLevelEntity()?.levelEntityConfig?.paramMap;
			if (value2.active && readOnlyDictionary != null && GetTriggerParam(readOnlyDictionary, out var _) != null && readOnlyDictionary.TryGetValue(EntityDynamicParamType.TriggerRect, out var value) && value is EntityParamTriggerRect triggerRect)
			{
				AddEntityTriggerRange(value2, triggerRect);
			}
		}
	}

	public LevelPlayBaseEntity GetInitialAreaEntity()
	{
		CollectTriggerParams(_updateParmMapping);
		foreach (KeyValuePair<BaseEntityDynamicParam, LevelPlayBaseEntity> item in _updateParmMapping)
		{
			if (item.Key is EntityParamArea)
			{
				return item.Value;
			}
		}
		return null;
	}

	public bool CheckInTriggerRect(LevelPlayBaseEntity entity, bool ignoreTriggerHeight)
	{
		LevelCharacterEntity mainCharacter = GetMainCharacter();
		if (mainCharacter == null)
		{
			return false;
		}
		Vector3 unityVec3Pos = mainCharacter.GetUnityVec3Pos();
		IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> paramMap = entity.GetDynLevelEntity().levelEntityConfig.paramMap;
		if (paramMap == null)
		{
			return false;
		}
		if (!paramMap.TryGetValue(EntityDynamicParamType.TriggerRect, out var value))
		{
			return false;
		}
		EntityParamTriggerRect entityParamTriggerRect = value as EntityParamTriggerRect;
		Vector3 unityVec3Pos2 = entity.GetUnityVec3Pos();
		if (!ignoreTriggerHeight && entityParamTriggerRect.halfHeight > 0 && Mathf.Abs(unityVec3Pos2.y - unityVec3Pos.y) * 100f > (float)entityParamTriggerRect.halfHeight)
		{
			return false;
		}
		Vector3 vector = GameMathUtil.GetRectOffset(entityParamTriggerRect.rect);
		float yRotation = 0f;
		if (entityParamTriggerRect.isRotatable)
		{
			Vector3 euler = GameMathUtil.IntEulerToVector3(entity.dirEuler);
			yRotation = euler.y;
			vector = Quaternion.Euler(euler) * vector;
		}
		Vector3 size = LevelMathUtil.Rect2OBBSize(entityParamTriggerRect.rect);
		OBBRect other = new OBBRect(unityVec3Pos2 + vector, size, yRotation);
		return new OBBRect(unityVec3Pos, ViewEntityConst.CharacterObbSize, 0f).IsIntersecting(other);
	}

	private void OnParamEffectiveAdded(BaseEntityDynamicParam paramValue, LevelPlayBaseEntity entity)
	{
		dynParamPrcoesses[(int)paramValue.type]?.OnOneParamEffectiveAdded(paramValue, entity);
	}

	private void OnParamEffectiveRemoved(BaseEntityDynamicParam paramValue, LevelPlayBaseEntity entity)
	{
		dynParamPrcoesses[(int)paramValue.type]?.OnOneParamEffectiveRemoved(paramValue, entity);
	}

	private void OnParamEffectiveListChanged(EntityDynamicParamType paramType, IReadOnlyList<BaseEntityDynamicParam> paramValueList, IReadOnlyList<LevelPlayBaseEntity> entityList)
	{
		dynParamPrcoesses[(int)paramType]?.OnListParamEffectiveChanged(paramType, paramValueList, entityList);
	}

	private void OnTriggerEntityStateChanged(LevelPlayBaseEntity entity, EntityParamSwitchState switchState, int stateIndex)
	{
		if (_currentParamMapping.ContainsKey(switchState))
		{
			CLevelLogicModule.NetCore.CS_TriggerInEntityState(entity.id, stateIndex);
		}
	}

	protected virtual void AddMsgListener()
	{
		MsgDispatcher.AddListener<List<LevelEntityPOD>, List<int>, LevelEntityShowHideAction, bool>(MsgEventType.Level_UpdateEntities, RecvUpdateEntities);
		MsgDispatcher.AddListener<SyncMoveParam>(MsgEventType.Level_SyncEntityPos, RecvSyncEntityPos);
		MsgDispatcher.AddListener<int, int, bool, bool>(MsgEventType.Level_ElevatorMoveOrStop, RecvElevatorMoveOrStop);
		MsgDispatcher.AddListener<List<int>, bool>(MsgEventType.Level_NotifyEntityObstacleChange, RecvEntityObstacleChange);
		MsgDispatcher.AddListener<int, LevelEntityType, int, bool>(MsgEventType.Level_UpdateEntityRotationY, RecvUpdateEntityRotationY);
		MsgDispatcher.AddListener<int, bool>(MsgEventType.Level_NotifyActiveCheckPoint, NotifyActiveCheckPoint);
		MsgDispatcher.AddListener<List<LevelBuffChangePOD>>(MsgEventType.Level_NotifyBuffChange, NotifyBuffChange);
		MsgDispatcher.AddListener<int, int, bool, bool>(MsgEventType.Level_UpdateCarrier, OnCarrierChanged);
		MsgDispatcher.AddListener<int, LevelHeroPOD, int>(MsgEventType.Level_LeaderChanged, NotifyLeaderChanged);
		MsgDispatcher.AddListener<List<QuestPOD>>(MsgEventType.QuestAdd, NotifyQuestAdd);
		MsgDispatcher.AddListener<List<int>>(MsgEventType.QuestCommit, OnNotifyQuestCommit);
		MsgDispatcher.AddListener(MsgEventType.QuestGiveUp, OnNotifyQuestGiveUp);
		MsgDispatcher.AddListener(MsgEventType.QuestTrackUpdate, NotifyQuestTrackUpdate);
		MsgDispatcher.AddListener<long, int, int, AttrChangeReason>(MsgEventType.Level_LeaderHeroAddHpSp, NotifyLeaderHeroAddHpSp);
		MsgDispatcher.AddListener<List<int>, int, int>(MsgEventType.Level_ChangeEntityAudio, OnNotifyChangeEntityAudio);
		MsgDispatcher.AddListener<long, List<LevelHeroPOD>, long, bool>(MsgEventType.Level_ServerNotifyFormationChange, OnNotifyFormationChange);
		MsgDispatcher.AddListener<List<int>, int>(MsgEventType.Level_ChangeCustomEntityCid, OnNotifyChangeCustomEntityCid);
		MsgDispatcher.AddListener<long, int>(MsgEventType.Level_MonsterStartAttack, OnMonsterStartAttack);
		MsgDispatcher.AddListener<int>(MsgEventType.Level_StartItemSubmit, OnStartItemSubmit);
		MsgDispatcher.AddListener<int, long, bool>(MsgEventType.Level_MonsterChasing, OnMonsterChasingChanged);
		MsgDispatcher.AddListener<int>(MsgEventType.Level_PlaySmallTheatre, OnPlaySmallTheatre);
		MsgDispatcher.AddListener<List<int>, int, bool>(MsgEventType.Level_NotifyPlayEntityAnimAction, PlayEntityAnimAction);
		MsgDispatcher.AddListener<List<int>, int>(MsgEventType.Level_MapUIEntityIconChanged, OnMapUIEntityIconChanged);
		MsgDispatcher.AddListener<long, long>(MsgEventType.Level_ServerUpdatePlayerOccupation, OnUpdatePlayerOccupation);
	}

	protected virtual void RemoveMsgListener()
	{
		MsgDispatcher.RemoveListener<List<LevelEntityPOD>, List<int>, LevelEntityShowHideAction, bool>(MsgEventType.Level_UpdateEntities, RecvUpdateEntities);
		MsgDispatcher.RemoveListener<SyncMoveParam>(MsgEventType.Level_SyncEntityPos, RecvSyncEntityPos);
		MsgDispatcher.RemoveListener<int, int, bool, bool>(MsgEventType.Level_ElevatorMoveOrStop, RecvElevatorMoveOrStop);
		MsgDispatcher.RemoveListener<List<int>, bool>(MsgEventType.Level_NotifyEntityObstacleChange, RecvEntityObstacleChange);
		MsgDispatcher.RemoveListener<int, LevelEntityType, int, bool>(MsgEventType.Level_UpdateEntityRotationY, RecvUpdateEntityRotationY);
		MsgDispatcher.RemoveListener<int, bool>(MsgEventType.Level_NotifyActiveCheckPoint, NotifyActiveCheckPoint);
		MsgDispatcher.RemoveListener<List<LevelBuffChangePOD>>(MsgEventType.Level_NotifyBuffChange, NotifyBuffChange);
		MsgDispatcher.RemoveListener<int, int, bool, bool>(MsgEventType.Level_UpdateCarrier, OnCarrierChanged);
		MsgDispatcher.RemoveListener<int, LevelHeroPOD, int>(MsgEventType.Level_LeaderChanged, NotifyLeaderChanged);
		MsgDispatcher.RemoveListener<List<QuestPOD>>(MsgEventType.QuestAdd, NotifyQuestAdd);
		MsgDispatcher.RemoveListener<List<int>>(MsgEventType.QuestCommit, OnNotifyQuestCommit);
		MsgDispatcher.RemoveListener(MsgEventType.QuestGiveUp, OnNotifyQuestGiveUp);
		MsgDispatcher.RemoveListener(MsgEventType.QuestTrackUpdate, NotifyQuestTrackUpdate);
		MsgDispatcher.RemoveListener<long, int, int, AttrChangeReason>(MsgEventType.Level_LeaderHeroAddHpSp, NotifyLeaderHeroAddHpSp);
		MsgDispatcher.RemoveListener<List<int>, int, int>(MsgEventType.Level_ChangeEntityAudio, OnNotifyChangeEntityAudio);
		MsgDispatcher.RemoveListener<long, List<LevelHeroPOD>, long, bool>(MsgEventType.Level_ServerNotifyFormationChange, OnNotifyFormationChange);
		MsgDispatcher.RemoveListener<List<int>, int>(MsgEventType.Level_ChangeCustomEntityCid, OnNotifyChangeCustomEntityCid);
		MsgDispatcher.RemoveListener<long, int>(MsgEventType.Level_MonsterStartAttack, OnMonsterStartAttack);
		MsgDispatcher.RemoveListener<int>(MsgEventType.Level_StartItemSubmit, OnStartItemSubmit);
		MsgDispatcher.RemoveListener<int, long, bool>(MsgEventType.Level_MonsterChasing, OnMonsterChasingChanged);
		MsgDispatcher.RemoveListener<int>(MsgEventType.Level_PlaySmallTheatre, OnPlaySmallTheatre);
		MsgDispatcher.RemoveListener<List<int>, int, bool>(MsgEventType.Level_NotifyPlayEntityAnimAction, PlayEntityAnimAction);
		MsgDispatcher.RemoveListener<List<int>, int>(MsgEventType.Level_MapUIEntityIconChanged, OnMapUIEntityIconChanged);
		MsgDispatcher.RemoveListener<long, long>(MsgEventType.Level_ServerUpdatePlayerOccupation, OnUpdatePlayerOccupation);
	}

	private void NotifyQuestAdd(List<QuestPOD> list)
	{
		foreach (LevelPlayBaseEntity value in entitys.Values)
		{
			value.RefreshQuestState();
		}
	}

	private void OnNotifyQuestCommit(List<int> cids)
	{
		OnNotifyQuestRemove();
	}

	private void OnNotifyQuestGiveUp()
	{
		OnNotifyQuestRemove();
	}

	private void OnNotifyQuestRemove()
	{
		foreach (LevelPlayBaseEntity value in entitys.Values)
		{
			value.RefreshQuestState();
		}
	}

	private void NotifyQuestTrackUpdate()
	{
		GameScenePlayUtil.RefreshEntityTrack().Forget();
	}

	public void RecvSyncEntityPos(SyncMoveParam syncMoveParam)
	{
		LevelMoveReason reason = syncMoveParam.reason;
		int entityId = syncMoveParam.entityId;
		LevelEntityType entityType = syncMoveParam.entityType;
		Vector3Logic curPos = syncMoveParam.curPos;
		float speedRatio = syncMoveParam.speedRatio;
		EntityMoveDirType dirType = syncMoveParam.dirType;
		Vector3Logic pathPoint = syncMoveParam.pathPoint1;
		Vector3Logic? pathPoint2 = syncMoveParam.pathPoint2;
		if (reason == LevelMoveReason.JumpFail)
		{
			LogGame.LogError($"跳跃失败，拉回到起跳位置 {pathPoint}。");
			if (regionCtrl.playerCharacterCtrl.fsm.currentStateId == LevelInteractState.Jump)
			{
				regionCtrl.playerCharacterCtrl.fsm.ChangeState(LevelInteractState.Operational);
			}
			if (heroEntities.TryGetValue(entityId, out var value))
			{
				value.SyncEntityPos(curPos, pathPoint, pathPoint2, speedRatio, dirType, reason);
			}
			return;
		}
		_ = 1;
		LevelPlayBaseEntity value3;
		if (entityType == LevelEntityType.Hero)
		{
			if (heroEntities.TryGetValue(entityId, out var value2))
			{
				value2.SyncEntityPos(curPos, pathPoint, pathPoint2, speedRatio, dirType, reason);
			}
		}
		else if (entitys.TryGetValue(entityId, out value3))
		{
			value3.SyncEntityPos(curPos, pathPoint, pathPoint2, speedRatio, dirType, reason);
		}
	}

	public void RecvUpdateEntities(List<LevelEntityPOD> modifiedList, List<int> removedList, LevelEntityShowHideAction showHideAction, bool stopMoveAndSyncPos)
	{
		DynLevelRegion levelRegion = regionCtrl.levelRegion;
		if (removedList != null)
		{
			foreach (int removed in removedList)
			{
				RemoveEntity(removed, showHideAction == LevelEntityShowHideAction.PlayDieOnRemove || showHideAction == LevelEntityShowHideAction.PlayAnimOnAddRemove)?.Dispose();
			}
		}
		if (modifiedList == null)
		{
			return;
		}
		foreach (LevelEntityPOD modified in modifiedList)
		{
			LevelPlayBaseEntity value;
			if (modified.IsHero())
			{
				DynLevelHeroEntity dynLevelHeroEntity = null;
				if (heroEntities.TryGetValue(modified.id, out var heroEntity))
				{
					dynLevelHeroEntity = heroEntity.dynEntity;
					levelRegion.UpdateDynHeroEntity(modified);
					LevelMoveComponent moveComponent = heroEntity.GetMoveComponent();
					if (moveComponent != null)
					{
						if (stopMoveAndSyncPos)
						{
							moveComponent.SyncPositionAndStop(dynLevelHeroEntity.x, dynLevelHeroEntity.y, dynLevelHeroEntity.z);
						}
						moveComponent.SyncRotation(GameMathUtil.IntEulerToVector3(dynLevelHeroEntity.dirEuler));
					}
					continue;
				}
				dynLevelHeroEntity = levelRegion.UpdateDynHeroEntity(modified);
				heroEntity = LevelEntityFactory.CreateEntity(dynLevelHeroEntity);
				heroEntities.Add(modified.id, heroEntity);
				UniTask.Void(async () =>
				{
					if (await heroEntity.LoadAndInstantiate(entityHolder) != EntityLoadState.Error && !_disposed)
					{
						OnHeroEntityCreate(heroEntity);
					}
				});
			}
			else if (entitys.TryGetValue(modified.id, out value))
			{
				DynLevelEntity dynLevelEntity = value.GetDynLevelEntity();
				bool isObstacleActive = dynLevelEntity.isObstacleActive;
				bool active = dynLevelEntity.active;
				byte interactType = dynLevelEntity.interactType;
				levelRegion.UpdateDynEntity(modified, out var isPos2DChanged, out var isPosYChanged);
				if (isPos2DChanged)
				{
					RefreshEntityLayerData(value);
				}
				if (isPosYChanged && dynLevelEntity.levelEntityConfig.paramMap.ContainsKey(EntityDynamicParamType.Elevator))
				{
					value.GetElevatorComponent().OnServiceRefreshY();
				}
				if (dynLevelEntity.isObstacleActive != isObstacleActive)
				{
					RefreshEntityObstacle(value, dynLevelEntity, dynLevelEntity.isObstacleActive);
				}
				if (active != dynLevelEntity.active)
				{
					SetEntityActivation(value, dynLevelEntity.active, showHideAction);
				}
				LevelMoveComponent moveComponent2 = value.GetMoveComponent();
				if (moveComponent2 != null)
				{
					if (stopMoveAndSyncPos)
					{
						moveComponent2.SyncPositionAndStop(dynLevelEntity.x, dynLevelEntity.y, dynLevelEntity.z);
					}
					moveComponent2.SyncRotation(GameMathUtil.IntEulerToVector3(dynLevelEntity.dirEuler));
				}
				if (interactType != dynLevelEntity.interactType && value is LevelNormalEntity levelNormalEntity)
				{
					levelNormalEntity.OnInteractTypeChange();
				}
			}
			else
			{
				DynLevelEntity dynLevelEntity2 = levelRegion.UpdateDynEntity(modified, out var _, out var _);
				if (dynLevelEntity2 != null)
				{
					AddEntityByDynData(dynLevelEntity2, showHideAction).Forget();
				}
			}
		}
	}

	public void RecvElevatorMoveOrStop(int elevatorEntityId, int targetFloor, bool isRidingMode, bool isMoveState)
	{
		if (!entitys.TryGetValue(elevatorEntityId, out var value))
		{
			LogGame.LogError("[LevelPlayEntityCtrl|RecvSyncElevatorFloor]Can't found Entity,id:" + elevatorEntityId);
			return;
		}
		if (isMoveState)
		{
			LevelElevatorComponent levelElevatorComponent = value.GetLevelElevatorComponent();
			if (levelElevatorComponent != null)
			{
				levelElevatorComponent.SetTargetFloor(targetFloor);
			}
			else
			{
				LogGame.LogError("[LevelPlayEntityCtrl|RecvSyncElevatorFloor] Can't found Elevator,id:" + elevatorEntityId);
			}
		}
		value.GetElevatorComponent()?.OnMoveStateChange(!isMoveState);
	}

	private void RefreshEntityObstacle(LevelPlayBaseEntity entity, DynLevelEntity dynEntity, bool isObstacleActive)
	{
		dynEntity.UpdateObstacleActive(isObstacleActive);
		entity.GetMoveComponent()?.SetColliderActive(isObstacleActive);
		if (dynEntity.activateWallActionPlay)
		{
			entity.GetAnimationComponent()?.PlayStateOpenClose(!isObstacleActive);
		}
	}

	public void RecvEntityObstacleChange(List<int> entityIdList, bool isObstacleActive)
	{
		foreach (int entityId in entityIdList)
		{
			if (!entitys.TryGetValue(entityId, out var value))
			{
				LogGame.LogError("[LevelPlayEntityCtrl|RecvEntityObstacleChange] Can't found Entity,id:" + entityId);
				break;
			}
			DynLevelEntity dynLevelEntity = value.GetDynLevelEntity();
			if (dynLevelEntity != null && dynLevelEntity.isObstacleActive != isObstacleActive)
			{
				RefreshEntityObstacle(value, dynLevelEntity, isObstacleActive);
			}
		}
	}

	public void RecvUpdateEntityRotationY(int entityId, LevelEntityType entityType, int rotationY, bool isInstantly)
	{
		switch (entityType)
		{
		case LevelEntityType.Normal:
		{
			if (!entitys.TryGetValue(entityId, out var value))
			{
				LogGame.LogError("[LevelPlayEntityCtrl|RecvUpdateEntityRotationY] Can't found Entity,id:" + entityId);
			}
			else
			{
				value.GetMoveComponent()?.RotateAfterMove(rotationY, isPlayerAvatar: false, isInstantly);
			}
			break;
		}
		case LevelEntityType.Hero:
			GetMainCharacter().GetMoveComponent()?.RotateAfterMove(rotationY, isPlayerAvatar: true, isInstantly);
			break;
		}
	}

	public void NotifyActiveCheckPoint(int entityId, bool isActive)
	{
		if (!entitys.TryGetValue(entityId, out var value))
		{
			LogGame.LogError("[LevelPlayEntityCtrl|NotifyActiveCheckPoint] Can't found Entity,id:" + entityId);
		}
		else
		{
			value.GetDynLevelEntity()?.UpdateCheckPointActive(isActive);
		}
	}

	public void NotifyBuffChange(List<LevelBuffChangePOD> changes)
	{
		for (int i = 0; i < changes.Count; i++)
		{
			LevelBuffChangePOD levelBuffChangePOD = changes.get_Item(i);
			switch ((LevelBuffHostType)(byte)levelBuffChangePOD.hostType)
			{
			case LevelBuffHostType.Player:
				levelPlayCtrl.levelPlayer.buffHolder.ProcessBuffChange(levelBuffChangePOD);
				break;
			case LevelBuffHostType.Entity:
			{
				if (entitys.TryGetValue((int)levelBuffChangePOD.hostId, out var value))
				{
					value.GetDynLevelEntity()?.buffHolder.ProcessBuffChange(levelBuffChangePOD);
				}
				break;
			}
			default:
				LogGame.LogWarning("[LevelPlayEntityCtrl|NotifyBuffChange] Unknow hostType:" + levelBuffChangePOD.hostType);
				break;
			case LevelBuffHostType.SingleHero:
				break;
			}
		}
	}

	private void OnCarrierChanged(int heroEntityId, int carrierEntityId, bool forbiddenMove, bool isRemoved)
	{
		if (!heroEntities.TryGetValue(heroEntityId, out var value))
		{
			return;
		}
		value.GetMoveComponent().ChangeCarrier(carrierEntityId, forbiddenMove, isRemoved);
		value.BroadcastComponentEvent(TComponentEvent.OnEntityChangeVehicle, !isRemoved);
		if (carrierEntityId == 0 || !entitys.TryGetValue(carrierEntityId, out var value2))
		{
			return;
		}
		LevelAnimationComponent animationComponent = value2.GetAnimationComponent();
		if (animationComponent != null)
		{
			if (isRemoved)
			{
				animationComponent.ResetAnim();
			}
			else
			{
				animationComponent.StartAnimAction(40110, -1f, 0f, ignoreStateNotExistErr: true);
			}
		}
	}

	private void NotifyLeaderChanged(int heroEntityId, LevelHeroPOD leaderHeroPOD, int dirEuler)
	{
		Singleton<LevelPlayModule>.Instance.levelPlay.levelPlayer.UpdateLeaderHero(leaderHeroPOD);
		if (heroEntities.TryGetValue(heroEntityId, out var value))
		{
			value.ChangeHero(leaderHeroPOD, dirEuler).Forget();
		}
	}

	private void NotifyLeaderHeroAddHpSp(long leaderHeroId, int addHp, int addSp, AttrChangeReason reason)
	{
		if (addHp != 0 && _characterEntity.dynLevelHero.id == leaderHeroId)
		{
			Transform bindPoint = _characterEntity.GetComponent<EntityBindPointComponent>(ETComponentType.EntityBindPoint).GetBindPoint(EntityBindPointCommonType.Top);
			EHUDNumberRenderType nType = ((addHp <= 0) ? EHUDNumberRenderType.NormalHurt : EHUDNumberRenderType.Cure);
			HUDNumberRender.Instance.AddHudNumber(bindPoint.position, Vector3.zero, (int)nType, Math.Abs(addHp));
		}
		if (reason != AttrChangeReason.UnderAttack)
		{
			return;
		}
		LevelCharacterEntity levelCharacterEntity = null;
		foreach (KeyValuePair<int, LevelCharacterEntity> heroEntity in heroEntities)
		{
			if (heroEntity.Value.dynLevelHero.id == leaderHeroId)
			{
				levelCharacterEntity = heroEntity.Value;
				break;
			}
		}
		levelCharacterEntity?.GetAnimationComponent()?.PlayHit();
	}

	private void OnNotifyChangeEntityAudio(List<int> entities, int loopAudioCid, int shortLivedAudioCid)
	{
		foreach (int entity in entities)
		{
			if (!entitys.TryGetValue(entity, out var value))
			{
				LogGame.LogError("[LevelPlayEntityCtrl|OnNotifyChangeEntityAudio] Can't found Entity,id:" + entity);
				continue;
			}
			if (loopAudioCid != 0)
			{
				value.GetDynLevelEntity().loopAudio = loopAudioCid;
				value.GetAudioComponent().PlayLoopAudio(loopAudioCid);
			}
			if (shortLivedAudioCid != 0)
			{
				value.GetAudioComponent().PlaySoundEffect(shortLivedAudioCid);
			}
		}
	}

	private void OnNotifyFormationChange(long pid, List<LevelHeroPOD> heroes, long leaderHeroId, bool isFormationChange)
	{
		DynLevelPlayer levelPlayer = regionCtrl.levelPlayCtrl.levelPlayer;
		if (levelPlayer.id == pid)
		{
			levelPlayer.UpdateFormationHeroes(heroes, leaderHeroId, isFormationChange);
		}
		MsgDispatcher.Broadcast(MsgEventType.Level_FormationChange);
	}

	private void OnNotifyChangeCustomEntityCid(List<int> entityIdList, int entityCid)
	{
		foreach (int entityId in entityIdList)
		{
			if (!entitys.TryGetValue(entityId, out var value))
			{
				LogGame.LogError("[LevelPlayEntityCtrl|OnNotifyChangeCustomEntityCid] Can't found Entity,id:" + entityId);
				continue;
			}
			DynLevelEntity dynLevelEntity = value.GetDynLevelEntity();
			int id = dynLevelEntity.cfgLevelEntity.Id;
			dynLevelEntity.ChangeCustomEntityCid(entityCid);
			if (dynLevelEntity.cfgLevelEntity.Id != id)
			{
				(value as LevelNormalEntity).ReloadAsset().Forget();
			}
		}
	}

	private void OnMonsterStartAttack(long targetPid, int monsterEntityId)
	{
		if (entitys.TryGetValue(monsterEntityId, out var value))
		{
			value.GetAnimationComponent()?.StartAnimAction(1);
		}
		DynLevelPlayer levelPlayer = regionCtrl.levelPlayCtrl.levelPlayer;
		if (targetPid == levelPlayer.id)
		{
			levelPlayer.isPreparEnterBattle = true;
			GetMainCharacter().GetMoveComponent().StopMove();
		}
	}

	private void OnStartItemSubmit(int cid)
	{
		ManagerCenter.UI.ShowWindow<UISubmitItem>(UD_SubmitItem.Create(cid));
	}

	private void OnMonsterChasingChanged(int entityId, long targetPid, bool isChasing)
	{
		if (regionCtrl.levelPlayCtrl.levelPlayer.id == targetPid && entitys.ContainsKey(entityId))
		{
			if (isChasing)
			{
				ManagerCenter.Audio.AddBgm(991003);
			}
			else
			{
				ManagerCenter.Audio.RemoveBgm(991003);
			}
		}
	}

	private void OnPlaySmallTheatre(int cid)
	{
		Singleton<SmallTheatreModule>.Instance.Play(cid);
	}

	public void PlayEntityAnimAction(List<int> entityIds, int actionId, bool isOneTime)
	{
		foreach (int entityId in entityIds)
		{
			if (entitys.TryGetValue(entityId, out var value))
			{
				if (!isOneTime)
				{
					value.ApplyAction(actionId);
				}
				else
				{
					value.GetAnimationComponent()?.StartAnimAction(actionId);
				}
			}
		}
	}

	private void OnMapUIEntityIconChanged(List<int> entityIdList, int mapUIEntityCid)
	{
		foreach (int entityId in entityIdList)
		{
			if (entitys.TryGetValue(entityId, out var value))
			{
				value.SetCustomMapUIEntityCid(mapUIEntityCid);
			}
		}
	}

	private void OnUpdatePlayerOccupation(long pid, long status)
	{
		LevelPlayController levelPlayController = regionCtrl.levelPlayCtrl;
		if (pid != levelPlayController.levelPlayer.id)
		{
			return;
		}
		DynLevelHero dynLevelHero = GetMainCharacter().dynLevelHero;
		dynLevelHero.occupationStatus = status;
		LevelOccupationAffectUI levelOccupationAffectUI = LevelOccupationAffectUI.None;
		if (status != 0L)
		{
			if (_cacheOccupationDefines == null)
			{
				_cacheOccupationDefines = (EntityOccupationStatus[])Enum.GetValues(typeof(EntityOccupationStatus));
			}
			EntityOccupationStatus[] cacheOccupationDefines = _cacheOccupationDefines;
			foreach (EntityOccupationStatus entityOccupationStatus in cacheOccupationDefines)
			{
				if (dynLevelHero.IsInOccupation(entityOccupationStatus))
				{
					if (LevelDataConsts.HideDefaultUIOccupationState.Contains(entityOccupationStatus))
					{
						levelOccupationAffectUI = LevelOccupationAffectUI.ForbiddenInteractAndHide;
					}
					else if (LevelDataConsts.ForbiddenInteractOccupationState.Contains(entityOccupationStatus))
					{
						levelOccupationAffectUI = LevelOccupationAffectUI.ForbiddenInteract;
					}
					if (levelOccupationAffectUI == LevelOccupationAffectUI.ForbiddenInteractAndHide)
					{
						break;
					}
				}
			}
		}
		LevelOccupationAffectUI occupationAffectUI = levelPlayController.occupationAffectUI;
		levelPlayController.occupationAffectUI = levelOccupationAffectUI;
		if (occupationAffectUI != levelOccupationAffectUI)
		{
			MsgDispatcher.Broadcast(MsgEventType.Level_OccupationControlDefaultUI);
		}
	}
}
