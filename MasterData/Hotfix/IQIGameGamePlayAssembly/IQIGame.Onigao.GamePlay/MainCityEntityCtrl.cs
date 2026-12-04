using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityEntityCtrl : MainCityControllerBase
{
	private Transform _entityRoot;

	private QuadTree<MainCityBaseEntity> _entityQuadTree;

	private List<MainCityBaseEntity> _tempQueryEntities = new List<MainCityBaseEntity>();

	private float _playerViewRefreshTimer;

	private bool _isActive;

	private bool _isNpcDataReady;

	private Func<UniTask> _preload;

	private Dictionary<int, uint> _deadingEntitys = new Dictionary<int, uint>();

	private List<DropItemPlay> _dropItemPlays = new List<DropItemPlay>();

	public MainCityPlayerAvatarEntity playerAvatarEntity { get; private set; }

	public Dictionary<int, MainCityBaseEntity> entities { get; } = new Dictionary<int, MainCityBaseEntity>();

	public int manualTrackingEntity { get; internal set; }

	protected override void OnModuleGameplayInit()
	{
		ManagerCenter.Entity.EnableGroup(8);
		if (_preload == null)
		{
			_preload = Preload;
		}
		regionCtrl.sceneCtrl.AddPreloadAfterScene(_preload);
		MsgDispatcher.AddListener<List<QuestPOD>>(MsgEventType.QuestAdd, NotifyQuestAdd);
		MsgDispatcher.AddListener<List<int>>(MsgEventType.QuestCommit, OnNotifyQuestCommit);
		MsgDispatcher.AddListener(MsgEventType.QuestGiveUp, OnNotifyQuestGiveUp);
		MsgDispatcher.AddListener<QuestPOD>(MsgEventType.QuestStateChange, OnQuestChange);
		MsgDispatcher.AddListener(MsgEventType.QuestTrackUpdate, NotifyQuestStartTrack);
		MsgDispatcher.AddListener<FormationData>(MsgEventType.FormationChanged, OnSomeFormationChanged);
		MsgDispatcher.AddListener(MsgEventType.FormationDefaultChanged, OnDefaultFormationChanged);
		MsgDispatcher.AddListener(MsgEventType.ClockTimeChanged, OnClockTimeChange);
	}

	protected override void OnSceneLoaded()
	{
		regionCtrl.gamepadCtrl.isActive = true;
		_isActive = true;
		playerAvatarEntity.SetAsDynObstacle();
		RefreshEntityShowByGeneralCondition();
	}

	private async UniTask Preload()
	{
		_entityRoot = new GameObject("Entitys").transform;
		Rect boundsRect = regionCtrl.navigationCtrl.boundsRect;
		_entityQuadTree = new QuadTree<MainCityBaseEntity>(boundsRect);
		MainCityEntityConfig mainCityEntityConfig = null;
		foreach (MainCityEntityConfig entityConfig in regionCtrl.sceneGameplayConfig.entityConfigs)
		{
			MainCityNormalEntity mainCityNormalEntity = ClassPool<MainCityNormalEntity>.Get();
			MainCityNpcData value = null;
			regionCtrl.dynRegion.regionSaveData?.npcs?.TryGetValue(entityConfig.id, out value);
			mainCityNormalEntity.Init(new DynMainCityEntity(entityConfig, value));
			mainCityNormalEntity.InitModelBase(_entityRoot);
			bool flag = entityConfig.paramMap.TryGetValue(MainCityEntityDynParamType.ShowCondition, out var value2);
			MainCityDynParamShowCondition mainCityDynParamShowCondition = value2 as MainCityDynParamShowCondition;
			mainCityNormalEntity.dynNormalEntity.meetShowCondition = !flag || mainCityDynParamShowCondition.generalShowCondition == 0;
			mainCityNormalEntity.RefreshIsVisibleInLayer();
			entities.Add(mainCityNormalEntity.id, mainCityNormalEntity);
			if (mainCityNormalEntity.dynNormalEntity.isAvailable)
			{
				OnEntityActive(mainCityNormalEntity);
			}
			if (entityConfig.id == regionCtrl.portalMcidOnEnter)
			{
				mainCityEntityConfig = entityConfig;
			}
		}
		regionCtrl.OnPortalMcidOnEnterUsed();
		playerAvatarEntity = ClassPool<MainCityPlayerAvatarEntity>.Get();
		Vector3 defaultBornPoint;
		IQIGame.Onigao.Framework.Vector3Int vector3Int;
		if (mainCityEntityConfig != null)
		{
			defaultBornPoint = GameMathUtil.LogicPos2UnityPos(mainCityEntityConfig.position);
			vector3Int = mainCityEntityConfig.initDirEuler;
		}
		else
		{
			Vector3 playerPos = GameDataCenter.PlayerData.mainCityData.playerPos;
			defaultBornPoint = ((!(playerPos != default(Vector3))) ? GameMathUtil.LogicPos2UnityPos(regionCtrl.sceneGameplayConfig.defaultBornPoint) : playerPos);
			vector3Int = default;
		}
		playerAvatarEntity.Init(defaultBornPoint, new Vector3(vector3Int.x, vector3Int.y, vector3Int.z));
		_isNpcDataReady = true;
		if (await playerAvatarEntity.LoadAndInstantiate(_entityRoot) == EntityLoadState.Error)
		{
			return;
		}
		playerAvatarEntity.OnEntityBirth();
		await playerAvatarEntity.PreloadBuddies();
		RefreshEntityShowByGeneralCondition();
		List<UniTask> tasks = ListPool<UniTask>.Get();
		try
		{
			RefreshPlayerView(0.5f, tasks);
			await UniTask.WhenAll(tasks);
		}
		finally
		{
			ListPool<UniTask>.Put(tasks);
		}
	}

	private void RefreshEntityShowByGeneralCondition()
	{
		OnClockTimeChange();
	}

	private void OnEntityActive(MainCityNormalEntity entity)
	{
		if (_deadingEntitys.TryGetValue(entity.id, out var value))
		{
			_deadingEntitys.Remove(entity.id);
			value.StopTimer(invokeComplete: true);
		}
		AddIntoQuadTree(entity);
	}

	public void OnEntityPosChanged(MainCityNormalEntity entity)
	{
		UpdateQuadTree(entity);
	}

	private void OnEntityDeactive(MainCityNormalEntity entity)
	{
		RemoveFromQuadTree(entity);
	}

	private void AddIntoQuadTree(MainCityBaseEntity entity)
	{
		Vector3 unityPosOfData = entity.unityPosOfData;
		Vector2 quadTreePos = new Vector2(unityPosOfData.x, unityPosOfData.z);
		entity.quadTreePos = quadTreePos;
		_entityQuadTree.Insert(entity);
	}

	private void RemoveFromQuadTree(MainCityBaseEntity entity)
	{
		_entityQuadTree.Remove(entity);
	}

	private void UpdateQuadTree(MainCityBaseEntity entity)
	{
		Vector3 unityPosOfData = entity.unityPosOfData;
		Vector2 newPosition = new Vector2(unityPosOfData.x, unityPosOfData.z);
		_entityQuadTree.Update(entity, newPosition);
	}

	public void UpdateEntity(int regionCid, int entityMcid, int causeExcutionId)
	{
		if (!_isNpcDataReady || !regionCtrl.isValid || regionCid != regionCtrl.cfgRegion.Id)
		{
			return;
		}
		Dictionary<int, MainCityNpcData> dictionary = regionCtrl.dynRegion.regionSaveData?.npcs;
		if (dictionary == null)
		{
			LogGame.LogError("数据错误");
			return;
		}
		if (!dictionary.TryGetValue(entityMcid, out var value))
		{
			LogGame.LogError("数据错误");
			return;
		}
		if (!entities.TryGetValue(entityMcid, out var value2) || !(value2 is MainCityNormalEntity { dynNormalEntity: var dynNormalEntity } mainCityNormalEntity))
		{
			LogGame.LogError($"找不到实体数据 id: {entityMcid}");
			return;
		}
		bool isAvailable = dynNormalEntity.isAvailable;
		Vector3Logic position = dynNormalEntity.position;
		IQIGame.Onigao.Framework.Vector3Int dirEuler = dynNormalEntity.dirEuler;
		bool flag = causeExcutionId != 0 && TableCenter.nonLevelExecution.Get(causeExcutionId).Type == 218;
		if (flag)
		{
			dynNormalEntity.UpdateBaseDataFromServer(value);
		}
		else
		{
			dynNormalEntity.UpdateFromServerData(value);
		}
		ChangeEntityDeadOrAlive(mainCityNormalEntity, isAvailable);
		if (!dynNormalEntity.isAvailable | flag)
		{
			return;
		}
		if ((position - dynNormalEntity.position).sqrMagnitude > 0.01f)
		{
			if (isAvailable)
			{
				OnEntityPosChanged(mainCityNormalEntity);
			}
			mainCityNormalEntity.moveComponent?.TransferLocation(mainCityNormalEntity.unityPosOfData);
		}
		if (dirEuler != dynNormalEntity.dirEuler && !mainCityNormalEntity.transform.isValueNull)
		{
			mainCityNormalEntity.moveComponent.Rotate2(dynNormalEntity.rotation);
		}
	}

	private void ChangeEntityDeadOrAlive(MainCityNormalEntity entity, bool activeBefore)
	{
		DynMainCityEntity dynNormalEntity = entity.dynNormalEntity;
		if (activeBefore && !dynNormalEntity.isAvailable)
		{
			KillEntity(entity).Forget();
		}
		else if (!activeBefore && dynNormalEntity.isAvailable)
		{
			OnEntityActive(entity);
		}
	}

	private async UniTask KillEntity(MainCityNormalEntity entity)
	{
		entity.BroadcastComponentEvent(TComponentEvent.OnEntityObjectStartHide);
		entity.isPlayingDieAnimation = true;
		MainCityAnimationComponent component = entity.GetComponent<MainCityAnimationComponent>(ETComponentType.EntityAnimation);
		if (component != null && component.PlayDie())
		{
			float interval = 2.5f;
			if (entity.dynNormalEntity.cfgEntity.DieDuration > 0)
			{
				interval = entity.dynNormalEntity.cfgEntity.DieDuration.MillisecToSec();
			}
			uint num = Singleton<TimerManager>.Instance.StartOneTimer(interval);
			_deadingEntitys.Add(entity.id, num);
			await num.AwaitTimer();
			_deadingEntitys.Remove(entity.id);
		}
		entity.isPlayingDieAnimation = false;
		OnEntityDeactive(entity);
	}

	public void ChangePlayerViewRange(float value)
	{
		playerAvatarEntity.SetViewRange(value);
		_playerViewRefreshTimer += 0.5f;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!_isActive)
		{
			return;
		}
		playerAvatarEntity?.OnUpdate(deltaTime);
		MainCityBaseEntity mainCityBaseEntity = null;
		foreach (MainCityBaseEntity value in entities.Values)
		{
			value.OnUpdate(deltaTime);
			if (manualTrackingEntity != 0 && value.id == manualTrackingEntity)
			{
				mainCityBaseEntity = value;
			}
		}
		regionCtrl.UpdateAreaServices();
		RefreshPlayerView(deltaTime);
		UpdateDropItems(deltaTime);
		if (mainCityBaseEntity != null && !mainCityBaseEntity.isMannualTrackable)
		{
			Singleton<MainCityModule>.Instance.MarkTrackingEntity(0);
		}
	}

	private void RefreshPlayerView(float delatTime, List<UniTask> preloadTasks = null)
	{
		MainCityPlayerAvatarEntity mainCityPlayerAvatarEntity = playerAvatarEntity;
		if (mainCityPlayerAvatarEntity == null)
		{
			return;
		}
		_playerViewRefreshTimer += delatTime;
		if (_playerViewRefreshTimer < 0.5f)
		{
			return;
		}
		_playerViewRefreshTimer = 0f;
		Vector3 position = mainCityPlayerAvatarEntity.transform.position;
		float viewRange = mainCityPlayerAvatarEntity.GetViewRange();
		float num = viewRange * 1.2f;
		foreach (MainCityNormalEntity item in mainCityPlayerAvatarEntity.entitiesInSight)
		{
			if (!item.dynNormalEntity.isAvailable && !item.isPlayingDieAnimation)
			{
				_tempQueryEntities.Add(item);
			}
			else if ((position - item.unityPosOfData).sqrMagnitude >= num * num)
			{
				_tempQueryEntities.Add(item);
			}
		}
		for (int i = 0; i < _tempQueryEntities.Count; i++)
		{
			MainCityBaseEntity mainCityBaseEntity = _tempQueryEntities.get_Item(i);
			if (mainCityPlayerAvatarEntity.entitiesInSight.Remove((MainCityNormalEntity)mainCityBaseEntity))
			{
				mainCityBaseEntity.OnOutofPlayersView();
			}
		}
		_tempQueryEntities.Clear();
		float num2 = viewRange;
		float num3 = num2 * 2f;
		QTQueryObjects(area: new Rect(position.x - num2, position.z - num2, num3, num3), returnObjects: _tempQueryEntities);
		foreach (MainCityNormalEntity tempQueryEntity in _tempQueryEntities)
		{
			if ((tempQueryEntity.dynNormalEntity.isAvailable || tempQueryEntity.isPlayingDieAnimation) && (position - tempQueryEntity.unityPosOfData).sqrMagnitude < viewRange * viewRange && mainCityPlayerAvatarEntity.entitiesInSight.Add(tempQueryEntity))
			{
				UniTask uniTask = tempQueryEntity.OnEnterPlayersView();
				if (preloadTasks != null)
				{
					preloadTasks.Add(uniTask);
				}
				else
				{
					uniTask.Forget();
				}
			}
		}
		_tempQueryEntities.Clear();
	}

	public async UniTask ShowEntityDrop(int srcEntityId, List<ItemShowPOD> items)
	{
		Vector3 vector;
		if (srcEntityId != 0 && entities.TryGetValue(srcEntityId, out var value))
		{
			vector = ((!(value is MainCityNormalEntity { isSuccessfullyLoaded: not false })) ? value.unityPosOfData : value.GetComponent<EntityBindPointComponent>(ETComponentType.EntityBindPoint).GetBindPoint(EntityBindPointCommonType.Middle).position);
		}
		else
		{
			TransformAgent transform = playerAvatarEntity.transform;
			vector = transform.position + transform.forward;
			vector.y += 0.5f;
		}
		List<Vector3> landPoints = ListPool<Vector3>.Get();
		List<UniTask> tasks = ListPool<UniTask>.Get();
		GameScenePlayUtil.GetRandomPointInCircleOnGround(vector, 0.8f, items.Count, landPoints);
		for (int i = 0; i < items.Count; i++)
		{
			ItemShowPOD itemShowPOD = items.get_Item(i);
			MainCityDropItemPlay mainCityDropItemPlay = ClassPool<MainCityDropItemPlay>.Get();
			_dropItemPlays.Add(mainCityDropItemPlay);
			tasks.Add(mainCityDropItemPlay.Show(itemShowPOD.cid, itemShowPOD.num, vector, landPoints.get_Item(i)));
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

	public MainCityBaseEntity GetEntityById(int id)
	{
		if (entities.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public MainCityBaseEntity GetEntityByMcid(int mcid)
	{
		return GetEntityById(mcid);
	}

	public void QTQueryObjects(List<MainCityBaseEntity> returnObjects, Vector3 centerPos, float range = 5f)
	{
		Rect rectRangeV = GameMathUtil.GetRectRangeV2(centerPos, range);
		QTQueryObjects(returnObjects, rectRangeV);
	}

	public void QTQueryObjects(List<MainCityBaseEntity> returnObjects, Rect area)
	{
		_entityQuadTree.RetrieveObjects(returnObjects, area);
	}

	private void NotifyQuestAdd(List<QuestPOD> list)
	{
		foreach (MainCityBaseEntity value in entities.Values)
		{
			if (value is MainCityNormalEntity normalEntity)
			{
				UpdateEntityShowByQuestChange(normalEntity);
				value.RefreshQuestState();
			}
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
		foreach (MainCityBaseEntity value in entities.Values)
		{
			if (value is MainCityNormalEntity normalEntity)
			{
				UpdateEntityShowByQuestChange(normalEntity);
				value.RefreshQuestState();
			}
		}
	}

	private void OnQuestChange(QuestPOD questPOD)
	{
		foreach (MainCityBaseEntity value in entities.Values)
		{
			if (value is MainCityNormalEntity normalEntity)
			{
				UpdateEntityShowByQuestChange(normalEntity);
			}
		}
	}

	private void UpdateEntityShowByQuestChange(MainCityNormalEntity normalEntity)
	{
		bool isAvailable = normalEntity.dynNormalEntity.isAvailable;
		if (normalEntity.dynNormalEntity.entityConfig.paramMap.TryGetValue(MainCityEntityDynParamType.ShowCondition, out var value))
		{
			int generalShowCondition = (value as MainCityDynParamShowCondition).generalShowCondition;
			if (generalShowCondition > 0)
			{
				bool item = ConditionSystemUtil.Check(generalShowCondition).Item1;
				normalEntity.dynNormalEntity.meetShowCondition = item;
			}
		}
		normalEntity.RefreshIsVisibleInLayer();
		ChangeEntityDeadOrAlive(normalEntity, isAvailable);
	}

	private void OnClockTimeChange()
	{
		foreach (MainCityBaseEntity value2 in entities.Values)
		{
			if (value2 is MainCityNormalEntity mainCityNormalEntity && mainCityNormalEntity.dynNormalEntity.entityConfig.paramMap.TryGetValue(MainCityEntityDynParamType.ShowCondition, out var value))
			{
				int generalShowCondition = (value as MainCityDynParamShowCondition).generalShowCondition;
				if (generalShowCondition > 0)
				{
					bool isAvailable = mainCityNormalEntity.dynNormalEntity.isAvailable;
					bool item = Singleton<MainCityModule>.Instance.CheckCondition(generalShowCondition, mainCityNormalEntity).Item1;
					mainCityNormalEntity.dynNormalEntity.meetShowCondition = item;
					ChangeEntityDeadOrAlive(mainCityNormalEntity, isAvailable);
				}
			}
		}
		GameScenePlayUtil.RefreshEntityTrack().Forget();
	}

	private void NotifyQuestStartTrack()
	{
		GameScenePlayUtil.RefreshEntityTrack().Forget();
	}

	private void OnSomeFormationChanged(FormationData formationData)
	{
		playerAvatarEntity?.RefreshAvatarModel().Forget();
	}

	private void OnDefaultFormationChanged()
	{
		playerAvatarEntity?.RefreshAvatarModel().Forget();
	}

	public void RefreshEntityQuestState()
	{
		foreach (KeyValuePair<int, MainCityBaseEntity> entity in entities)
		{
			if (entity.Value is MainCityNormalEntity { isSuccessfullyLoaded: not false } mainCityNormalEntity)
			{
				mainCityNormalEntity.RefreshQuestState();
			}
		}
	}

	public void AdjustAllExistedEntityPos()
	{
		foreach (KeyValuePair<int, MainCityBaseEntity> entity in entities)
		{
			entity.Deconstruct(out var _, out var value);
			if (value is MainCityNormalEntity mainCityNormalEntity)
			{
				mainCityNormalEntity.AdjustPos2GroundCollider();
			}
		}
	}

	protected override void OnDispose()
	{
		_isNpcDataReady = false;
		MsgDispatcher.RemoveListener<List<QuestPOD>>(MsgEventType.QuestAdd, NotifyQuestAdd);
		MsgDispatcher.RemoveListener<List<int>>(MsgEventType.QuestCommit, OnNotifyQuestCommit);
		MsgDispatcher.RemoveListener(MsgEventType.QuestGiveUp, OnNotifyQuestGiveUp);
		MsgDispatcher.RemoveListener(MsgEventType.QuestTrackUpdate, NotifyQuestStartTrack);
		MsgDispatcher.RemoveListener<QuestPOD>(MsgEventType.QuestStateChange, OnQuestChange);
		MsgDispatcher.RemoveListener<FormationData>(MsgEventType.FormationChanged, OnSomeFormationChanged);
		MsgDispatcher.RemoveListener(MsgEventType.FormationDefaultChanged, OnDefaultFormationChanged);
		MsgDispatcher.RemoveListener(MsgEventType.ClockTimeChanged, OnClockTimeChange);
		foreach (DropItemPlay dropItemPlay in _dropItemPlays)
		{
			dropItemPlay.Release();
		}
		_dropItemPlays.Clear();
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
		_entityQuadTree = null;
		playerAvatarEntity?.Free();
		playerAvatarEntity = null;
		_tempQueryEntities.Clear();
		foreach (KeyValuePair<int, MainCityBaseEntity> entity in entities)
		{
			entity.Value.Free();
		}
		entities.Clear();
		ManagerCenter.Entity.DisableGroup(8);
	}
}
