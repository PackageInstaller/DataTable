using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Scan;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.Units.World.Utilities;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableObject : AzurUnit, IGraphTarget, IPlayableObject, ICheckScan, IAOIItemRangeCallbacks, IPlayableObjectEntityCallbacks
{
	public enum EnemyGroupStatus
	{
		None,
		EnterBattle,
		LeaveBattle,
		AllEnemyDying,
		AllEnemyRemoved
	}

	private PlayableObjectConfig m_Cfg;

	private EntityHandle m_EntityHandle;

	private int m_WorldEntityAOISID;

	private bool m_IgnoreAOI;

	private PlayableObjectEntityCreateData m_EntityCreateData;

	private GameObject m_AdditionalGo;

	private Dictionary<string, float> m_BlueprintParamFloat;

	public int id { get; private set; }

	public Vector3 Pos { get; private set; }

	public string tag { get; private set; }

	public int SpawnerID => m_Cfg.spawnerId;

	public PlayableObjectConfig Cfg => m_Cfg;

	public PlayableUnit belongUnit { get; private set; }

	public EntityHandle entityHandle => m_EntityHandle;

	public WorldEntity entity => m_EntityHandle?.GetEntity<WorldEntity>();

	public bool isCreating { get; private set; }

	public bool PreloadHide { get; set; }

	public bool EnableGroundCheck { get; set; } = true;

	public int entityId { get; private set; }

	public int worldEntityAoiSid => m_WorldEntityAOISID;

	public EnemyGroupUnit enemyGroup { get; private set; }

	public EnemyGroupStatus enemyGroupStatus { get; private set; }

	public EBattlerServerFinishType enemyGroupFinishType { get; private set; } = EBattlerServerFinishType.None;

	public int enemyGroupLastDeadMonsterId { get; private set; }

	public ELeaveBattleReason enemyGroupLastLeaveBattleReason { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool Complete { get; private set; }

	public int ContainerObjId { get; private set; }

	public int StateStep { get; private set; }

	public bool StateComplete { get; private set; }

	public int CustomDataInt { get; set; }

	public event Action<PlayableObject, EnemyGroupStatus> OnEnemyGroupStatusChange;

	public event Action<PlayableObject> OnEntityCreated;

	public event Action<PlayableObject, int> OnEntityDestroy;

	public event Action<PlayableObject, int> OnEntityDestroyed;

	public event Action<PlayableObject> OnEnemyGroupCreated;

	public event Action<PlayableObject> OnEnemyGroupDestroy;

	internal event Action<PlayableObject> BeforeInstanceDestroyed;

	protected override void OnCreate(VarList varlist = null)
	{
		if (varlist == null)
		{
			MJLog.LogError("创建玩法子对象缺少创建参数！", ELogModule.Playable);
			return;
		}
		id = varlist.GetInt(0);
		belongUnit = (PlayableUnit)varlist.GetObject(1);
		m_Cfg = (PlayableObjectConfig)varlist.GetObject(2);
		tag = m_Cfg.tag;
		Complete = false;
		AddComponent<PlayableObjectCreateDependencyComponent>();
		Pos = belongUnit.Pos + m_Cfg.bornPos;
		if (!IsEnemyGroup())
		{
			AddComponent<InteractStateComponent>();
			AddComponent<PerformStateComponent>();
			AddComponent<LogicStateComponent>();
			AddComponent<EntityStateComponent>();
			AddComponent<BindObjectComponent>();
		}
		AddComponent<TriggerAreaComponent>();
		AddComponent<AliveStateComponent>();
		AddComponent<PlayableObjectGraphComponent>();
		PlayableSubInfo playableSubInfo = (PlayableSubInfo)varlist.GetObject(3);
		if (playableSubInfo != null)
		{
			SetStep((int)playableSubInfo.finishStep);
			SetComplete(playableSubInfo.complete);
		}
		if (m_Cfg.autoGenerate)
		{
			CreateEntity();
		}
		foreach (AzurUnitComponent component in m_Components)
		{
			if (component is PlayableObjectComponent playableObjectComponent)
			{
				playableObjectComponent.Init();
			}
		}
	}

	protected override void OnDispose(VarList varlist = null)
	{
		DestroyEntity();
		id = 0;
		m_Cfg = null;
		tag = null;
		Pos.Set(0f, 0f, 0f);
		belongUnit = null;
		Complete = false;
		StateStep = 0;
		StateComplete = false;
		CustomDataInt = 0;
		enemyGroupStatus = EnemyGroupStatus.None;
		enemyGroupLastDeadMonsterId = 0;
		enemyGroupLastLeaveBattleReason = ELeaveBattleReason.Normal;
		OnEnemyGroupStatusChange = null;
		OnEntityCreated = null;
		OnEntityDestroyed = null;
		OnEntityDestroy = null;
		OnEnemyGroupCreated = null;
		OnEnemyGroupDestroy = null;
		BeforeInstanceDestroyed = null;
		PreloadHide = false;
		EnableGroundCheck = true;
		isCreating = false;
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	private void WorldEntityCreateCallback(EntityHandle entityHandle)
	{
		isCreating = false;
		if (!entityHandle.IsValid())
		{
			return;
		}
		WorldEntity worldEntity = entityHandle.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return;
		}
		if (m_WorldEntityAOISID == 0 || belongUnit.node == null)
		{
			EntityManager.RemoveEntityWithEntityId(worldEntity.data.entityId);
			return;
		}
		if (!m_Cfg.blockDefaultInteract && worldEntity.worldData != null)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldEntity.worldData.spawnerId);
			if (data != null && data.interactOps.Count > 0)
			{
				AzurWorld.InteractMgr.TryAddWorldInteractComponent(entityHandle);
			}
		}
		m_EntityHandle = entityHandle;
		if (worldEntity is NpcEntity)
		{
			HUDComponent.EnsureNamePlate();
		}
		CheckRenderAndEffectComponents(worldEntity);
		AzurWorld.Instance.SetEntityAttachToNode(entityHandle, "[Node-Playable]", setParent: false);
		worldEntity.data.transform.SetParent(belongUnit.node.RootTrans);
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerID);
		if (data2.objectType != 1 && data2.objectType != 2)
		{
			worldEntity.data.SetLocalPosition(m_Cfg.bornPos);
		}
		worldEntity.data.SetLocalScale(m_Cfg.bornScale);
		worldEntity.data.transform.localRotation = m_Cfg.bornRot;
		if (worldEntity is NpcEntity && worldEntity.transform.gameObject.TryGetComponent<CharacterMovement>(out var component))
		{
			component.enableGroundCheck = EnableGroundCheck;
			if (!EnableGroundCheck)
			{
				component.SetNpcPosition(worldEntity.transform.position);
			}
		}
		using BindGraphTargetArgs bindGraphTargetArgs = ClassManager.Get<BindGraphTargetArgs>();
		bindGraphTargetArgs.target = this;
		worldEntity.worldData.PropertyVariable.SetRuntimeData("PlayableUnitId", belongUnit.id);
		worldEntity.worldData.PropertyVariable.SetRuntimeData("PlayableObjectId", id);
		worldEntity.Transmit(ETransmitType.BindGraphTarget, bindGraphTargetArgs);
		OverrideBevTreeParams();
		OverrideBlueprintParams();
		GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
		graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Start;
		graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.flow;
		worldEntity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
		ClassManager.Free(graphOwnerOperateData);
		graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
		graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Start;
		graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
		worldEntity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
		ClassManager.Free(graphOwnerOperateData);
		if (m_Cfg.hasAdditionalPrefab)
		{
			string address = $"Config/World/Playable/Prefab/playable_prefab_{belongUnit.id}_{id}.prefab";
			m_AdditionalGo = PrefabManager.Instance.Instantiate(address, EAssetOperationModule.World, worldEntity.GetTransform());
		}
		if (!m_Cfg.autoGenerate && PreloadHide)
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: false, entityId, EEntityHideSource.PlayablePreloadHide);
		}
		else
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: true, entityId, EEntityHideSource.PlayablePreloadHide);
		}
		if (PlayableUnitHelper.IsAutoHideSuya(m_Cfg.spawnerId))
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: false, entityId, EEntityHideSource.BluePrintCommon_1);
		}
		OnEntityCreated?.Invoke(this);
		DispatchInstanceCreated(worldEntity);
	}

	private void CheckRenderAndEffectComponents(WorldEntity worldEntity)
	{
		if (WorldItemRenderComponent.IsRequired(worldEntity))
		{
			AddComponent<WorldItemRenderComponent>();
		}
		if (WorldItemEffectComponent.IsRequired(worldEntity))
		{
			AddComponent<WorldItemEffectComponent>();
		}
	}

	private void OverrideBevTreeParams()
	{
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		if (!string.IsNullOrEmpty(m_Cfg.overrideAIBoolParam))
		{
			List<KeyValuePair<string, bool>> listKT = new List<KeyValuePair<string, bool>>();
			m_Cfg.overrideAIBoolParam.ToKeyValueList(ref listKT);
			for (int i = 0; i < listKT.Count; i++)
			{
				KeyValuePair<string, bool> keyValuePair = listKT.get_Item(i);
				overrideParamsData.boolOverrideParamDict.set_Item(keyValuePair.Key, keyValuePair.Value);
			}
		}
		if (!string.IsNullOrEmpty(m_Cfg.overrideAIIntParam))
		{
			List<KeyValuePair<string, int>> listKT2 = new List<KeyValuePair<string, int>>();
			m_Cfg.overrideAIIntParam.ToKeyValueList(ref listKT2);
			for (int j = 0; j < listKT2.Count; j++)
			{
				KeyValuePair<string, int> keyValuePair2 = listKT2.get_Item(j);
				overrideParamsData.intOverrideParamDict.set_Item(keyValuePair2.Key, keyValuePair2.Value);
			}
		}
		if (!string.IsNullOrEmpty(m_Cfg.overrideAIFloatParam))
		{
			List<KeyValuePair<string, float>> listKT3 = new List<KeyValuePair<string, float>>();
			m_Cfg.overrideAIFloatParam.ToKeyValueList(ref listKT3);
			for (int k = 0; k < listKT3.Count; k++)
			{
				KeyValuePair<string, float> keyValuePair3 = listKT3.get_Item(k);
				overrideParamsData.floatOverrideParamDict.set_Item(keyValuePair3.Key, keyValuePair3.Value);
			}
		}
		if (!string.IsNullOrEmpty(m_Cfg.overrideAIStrParam))
		{
			List<KeyValuePair<string, string>> listKT4 = new List<KeyValuePair<string, string>>();
			m_Cfg.overrideAIStrParam.ToKeyValueList(ref listKT4);
			for (int l = 0; l < listKT4.Count; l++)
			{
				KeyValuePair<string, string> keyValuePair4 = listKT4.get_Item(l);
				overrideParamsData.stringOverrideParamDict.set_Item(keyValuePair4.Key, keyValuePair4.Value);
			}
		}
		entity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
		ClassManager.Free(overrideParamsData);
	}

	private void OverrideBlueprintParams()
	{
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		if (!string.IsNullOrEmpty(m_Cfg.overrideBlueprintBoolParam))
		{
			List<KeyValuePair<string, bool>> listKT = new List<KeyValuePair<string, bool>>();
			m_Cfg.overrideBlueprintBoolParam.ToKeyValueList(ref listKT);
			for (int i = 0; i < listKT.Count; i++)
			{
				KeyValuePair<string, bool> keyValuePair = listKT.get_Item(i);
				overrideParamsData.boolOverrideParamDict.set_Item(keyValuePair.Key, keyValuePair.Value);
			}
		}
		if (!string.IsNullOrEmpty(m_Cfg.overrideBlueprintIntParam))
		{
			List<KeyValuePair<string, int>> listKT2 = new List<KeyValuePair<string, int>>();
			m_Cfg.overrideBlueprintIntParam.ToKeyValueList(ref listKT2);
			for (int j = 0; j < listKT2.Count; j++)
			{
				KeyValuePair<string, int> keyValuePair2 = listKT2.get_Item(j);
				overrideParamsData.intOverrideParamDict.set_Item(keyValuePair2.Key, keyValuePair2.Value);
			}
		}
		if (!string.IsNullOrEmpty(m_Cfg.overrideBlueprintFloatParam))
		{
			List<KeyValuePair<string, float>> listKT3 = new List<KeyValuePair<string, float>>();
			m_Cfg.overrideBlueprintFloatParam.ToKeyValueList(ref listKT3);
			for (int k = 0; k < listKT3.Count; k++)
			{
				KeyValuePair<string, float> keyValuePair3 = listKT3.get_Item(k);
				overrideParamsData.floatOverrideParamDict.set_Item(keyValuePair3.Key, keyValuePair3.Value);
			}
		}
		if (!string.IsNullOrEmpty(m_Cfg.overrideBlueprintStringParam))
		{
			List<KeyValuePair<string, string>> listKT4 = new List<KeyValuePair<string, string>>();
			m_Cfg.overrideBlueprintStringParam.ToKeyValueList(ref listKT4);
			for (int l = 0; l < listKT4.Count; l++)
			{
				KeyValuePair<string, string> keyValuePair4 = listKT4.get_Item(l);
				overrideParamsData.stringOverrideParamDict.set_Item(keyValuePair4.Key, keyValuePair4.Value);
			}
		}
		entity.Transmit(ETransmitType.OverrideBlueprintParam, overrideParamsData);
		ClassManager.Free(overrideParamsData);
	}

	public bool IsEnemyGroup()
	{
		PlayableObjectConfig cfg = m_Cfg;
		if (cfg == null)
		{
			return false;
		}
		return cfg.dynamicsPropertyType == EPlayableObjectDynamicsPropertyType.EnemyGroup;
	}

	public bool IsForceReset()
	{
		return m_Cfg.forceReset;
	}

	public int CreateEntity()
	{
		PreloadHide = false;
		return TryCreateEntityWithDependency();
	}

	internal int CreateEntityForPreload()
	{
		PreloadHide = true;
		return TryCreateEntityWithDependency();
	}

	private int TryCreateEntityWithDependency()
	{
		PlayableObjectCreateDependencyComponent component = GetComponent<PlayableObjectCreateDependencyComponent>();
		if (component != null && component.TryBlockCreate(ResumeCreateEntity))
		{
			return 0;
		}
		return CreateEntityAfterDependencyCheck();
	}

	private void ResumeCreateEntity()
	{
		CreateEntityAfterDependencyCheck();
	}

	internal int CreateEntityAfterDependencyCheck()
	{
		int result = CreateEntityInternal();
		SetVisible(show: true, EEntityHideSource.PlayablePreloadHide);
		return result;
	}

	internal int CreateEntityInternal()
	{
		if (belongUnit?.node == null)
		{
			return 0;
		}
		if (m_Cfg.dynamicsPropertyType == EPlayableObjectDynamicsPropertyType.EnemyGroup)
		{
			if (enemyGroup == null)
			{
				isCreating = true;
				belongUnit.node.CheckReqMonsterUuids(id, () =>
				{
					if (belongUnit?.node != null && enemyGroup == null)
					{
						CreateEnemyGroup(belongUnit.node.GetMonsterUUids(id));
						if (enemyGroup != null)
						{
							enemyGroup.EventOnAllEnemyCreated.Add(OnAllEnemyEntityCreated);
							enemyGroup.EventOnEnemyCreated.Add(OnEnemyEntityCreated);
						}
						if (enemyGroup != null && belongUnit.node.EnemyGroupNeedAutoEnterBattle())
						{
							if (belongUnit.node.autoEnterBattleAfterAllEnemyCreated)
							{
								enemyGroup.EventOnAllEnemyCreated.Add(AutoEnterBattleAfterEntityCreated);
							}
							else
							{
								enemyGroup.TryEnterBattleWithAround();
							}
						}
					}
				});
			}
			return 0;
		}
		return CreateWorldEntity();
	}

	internal void SetUnitForCache(PlayableUnit unit)
	{
		belongUnit = unit;
	}

	private void OnEnemyEntityCreated(EnemyGroupUnit enemyGroupUnit, int index)
	{
		EntityHandle entityHandle = EntityManager.GetEntity(enemyGroup.GetEnemyUnitByEnemyIndex(index).EntityID);
		if (entityHandle != null && entityHandle.entity != null)
		{
			if (!m_Cfg.autoGenerate && PreloadHide)
			{
				EntityManager.SetEntityHide(entityHandle, EEntityHideSource.PlayablePreloadHide, hide: true);
			}
			else
			{
				EntityManager.SetEntityHide(entityHandle, EEntityHideSource.PlayablePreloadHide, hide: false);
			}
			if (!belongUnit.Visible.visible)
			{
				EntityManager.SetEntityHide(entityHandle, belongUnit.Visible.reason, hide: true);
			}
		}
	}

	private void OnAllEnemyEntityCreated(EnemyGroupUnit enemyGroupUnit)
	{
		isCreating = false;
		if (!m_Cfg.autoGenerate && PreloadHide)
		{
			SetVisible(show: false, EEntityHideSource.PlayablePreloadHide);
		}
		else
		{
			SetVisible(show: true, EEntityHideSource.PlayablePreloadHide);
		}
		if (!belongUnit.Visible.visible)
		{
			SetVisible(show: false, belongUnit.Visible.reason);
		}
		OnEntityCreated?.Invoke(this);
	}

	private void AutoEnterBattleAfterEntityCreated(EnemyGroupUnit enemyGroup)
	{
		if (enemyGroup != null && belongUnit.node != null && belongUnit.node.EnemyGroupNeedAutoEnterBattle())
		{
			enemyGroup.TryEnterBattleWithAround();
		}
	}

	public void SetObjectComplete(PlayableObjectData objData = null)
	{
		if (!Complete)
		{
			Complete = true;
			belongUnit.node.DoObjectComplete(id, objData);
		}
	}

	public void ResetForReplay()
	{
		DestroyEntity();
		isCreating = false;
		Complete = false;
	}

	public void DestroyEntity()
	{
		GetComponent<PlayableObjectCreateDependencyComponent>()?.CancelCreateRequest();
		BeforeInstanceDestroyed?.Invoke(this);
		DestroyEntityInternal();
	}

	internal bool IsInstanceCreatingOrCreated()
	{
		if (!isCreating)
		{
			return IsInstanceCreated();
		}
		return true;
	}

	internal void DestroyByDependency()
	{
		BeforeInstanceDestroyed?.Invoke(this);
		DestroyEntityInternal();
		isCreating = false;
	}

	private bool IsInstanceCreated()
	{
		if (IsEnemyGroup())
		{
			return enemyGroup != null;
		}
		return entity?.IsValid() ?? false;
	}

	internal void RecreateByDependency()
	{
		TryCreateEntityWithDependency();
	}

	private void DestroyEntityInternal()
	{
		if (entity != null && entity.IsValid())
		{
			AzurWorld.InteractMgr.RemoveMonoInteractComponent(entity.data.transform.gameObject);
		}
		SetEntityIgnoreAOI(ignore: false);
		if (m_WorldEntityAOISID != 0)
		{
			m_EntityCreateData.callbacks = null;
			AzurWorld.AOI.RemoveItem(m_WorldEntityAOISID);
			m_WorldEntityAOISID = 0;
		}
		if (entityId != 0)
		{
			DestroyEntityAdditionalGo();
			if (entity != null)
			{
				if (entity.worldData != null)
				{
					entity.worldData.PropertyVariable.SetRuntimeData("PlayableUnitId", -1);
					entity.worldData.PropertyVariable.SetRuntimeData("PlayableObjectId", -1);
				}
				m_EntityHandle = null;
			}
			EntityManager.RemoveEntityWithEntityId(entityId);
			entityId = 0;
		}
		if (enemyGroup != null)
		{
			for (int i = 0; i < enemyGroup.CurrentEnemyCount; i++)
			{
				EnemyUnit enemyUnitBySlotIndex = enemyGroup.GetEnemyUnitBySlotIndex(i);
				AzurWorld.ScanMgr.OnRemoveScanEntity(enemyUnitBySlotIndex.ObjID, enemyUnitBySlotIndex.ObjIndex);
			}
			OnEnemyGroupDestroy?.Invoke(this);
			EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldEnemyGroupStateChange, OnWorldEnemyGroupStateChange);
			enemyGroup.EventOnLastEnemyDying.Remove(OnEnemyGroupLastEnemyDying);
			enemyGroup.EventOnLastEnemyDead.Remove(OnEnemyGroupAllEnemyRemoved);
			enemyGroup.EventOnAllEnemyCreated.Remove(AutoEnterBattleAfterEntityCreated);
			enemyGroup.EventOnAllEnemyCreated.Remove(OnAllEnemyEntityCreated);
			enemyGroup.EventOnEnemyCreated.Remove(OnEnemyEntityCreated);
			enemyGroup.PropertyVariable.SetRuntimeData("PlayableUnitId", -1);
			enemyGroup.PropertyVariable.SetRuntimeData("PlayableObjectId", -1);
			AzurWorld.EnemyGroupMgr.RemoveEnemyGroupUnit(enemyGroup, force: true);
			enemyGroup = null;
		}
	}

	private void DestroyEntityAdditionalGo()
	{
		if (m_AdditionalGo != null)
		{
			PrefabManager.Instance.Destroy(m_AdditionalGo);
			m_AdditionalGo = null;
		}
	}

	public Vector3 GetWorldPosition()
	{
		if (entity != null)
		{
			return entity.transform.position;
		}
		return m_Cfg.bornPos + belongUnit.Pos;
	}

	public T GetTarget<T>() where T : class, IGraphTarget
	{
		return this as T;
	}

	public string GetBlueprintStringParam()
	{
		return m_Cfg?.overrideBlueprintStringParam;
	}

	public string GetBlueprintIntParam()
	{
		return m_Cfg?.overrideBlueprintIntParam;
	}

	public string GetBlueprintFloatParam()
	{
		return m_Cfg?.overrideBlueprintFloatParam;
	}

	public bool GetBlueprintParamFloat(string paramName, out float value)
	{
		value = 0f;
		if (string.IsNullOrEmpty(GetBlueprintFloatParam()))
		{
			return false;
		}
		if (m_BlueprintParamFloat == null)
		{
			m_BlueprintParamFloat = new Dictionary<string, float>();
			GetBlueprintFloatParam().ToDict(ref m_BlueprintParamFloat);
			if (m_BlueprintParamFloat.Count == 0)
			{
				return false;
			}
		}
		return m_BlueprintParamFloat.TryGetValue(paramName, out value);
	}

	public string GetBlueprintBoolParam()
	{
		return m_Cfg?.overrideBlueprintBoolParam;
	}

	private void SetEntityIgnoreAOI(bool ignore)
	{
		if (m_WorldEntityAOISID != 0)
		{
			WorldAOIMgr.SetIgnoreHeight(m_WorldEntityAOISID, ignore);
			AzurWorld.AOI.SetIgnoreRangeCheck(m_WorldEntityAOISID, ignore);
		}
		if (enemyGroup != null)
		{
			int maxEnemyCount = enemyGroup.MaxEnemyCount;
			for (int i = 0; i < maxEnemyCount; i++)
			{
				enemyGroup.GetEnemyUnitByEnemyIndex(i)?.SetIgnoreAOI(ignore, EEnemyIgnoreAOIReason.Playable);
			}
		}
	}

	public void SetIgnoreAoi(bool ignore)
	{
		SetEntityIgnoreAOI(ignore);
		m_IgnoreAOI = ignore;
	}

	private int CreateWorldEntity()
	{
		if (m_WorldEntityAOISID != 0)
		{
			return entityId;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_Cfg.spawnerId);
		if (data == null)
		{
			MJLog.LogError("CreateWorldEntity failed, spawnerId = {0} not found", m_Cfg.spawnerId, ELogModule.Playable);
			return 0;
		}
		isCreating = true;
		WorldInstanceCreationData worldInstanceCreationData = new WorldInstanceCreationData
		{
			guid = id,
			worldUnitId = 0uL,
			spawnerId = m_Cfg.spawnerId,
			pos = Pos,
			scale = m_Cfg.bornScale,
			rot = m_Cfg.bornRot,
			objectType = data.ObjectType,
			dynamic = true,
			onceGameObject = true,
			disableGraphAutoStart = true
		};
		if (m_Cfg.autoGenerate)
		{
			worldInstanceCreationData.loadPriority = AssetLoadPriority.GetPriority("World_PlayableObject_Entrance");
		}
		else
		{
			WorldLoadPriorityUtility.TryGetLoadPriority(0, SpawnerID, isDynamic: true, out var loadPriority);
			worldInstanceCreationData.loadPriority = loadPriority;
		}
		if (m_Cfg.overrideBlueprintId != 0)
		{
			worldInstanceCreationData.blueprintId = m_Cfg.overrideBlueprintId;
		}
		if (m_Cfg.overrideAIId != 0)
		{
			worldInstanceCreationData.aiId = m_Cfg.overrideAIId;
		}
		AOIBaseInfo baseData = new AOIBaseInfo
		{
			pos = Pos,
			isAlways = belongUnit.alwaysShow,
			logicType = EAOILogicType.PlayableObject,
			createSource = EAOIItemCreateSource.Playable,
			aoiRange = data.aoiRange,
			itemRangeCallbacks = this
		};
		m_EntityCreateData = default;
		m_EntityCreateData.unitId = belongUnit.id;
		m_EntityCreateData.worldInstanceCreationData = worldInstanceCreationData;
		m_EntityCreateData.callbacks = this;
		m_WorldEntityAOISID = AzurWorld.AOI.CreatePlayableObjectEntity(baseData, m_EntityCreateData);
		SetIgnoreAoi(m_IgnoreAOI);
		return 0;
	}

	private void AOIEntityStartCreate(int entityId)
	{
		this.entityId = entityId;
		if (!belongUnit.Visible.visible)
		{
			SetVisible(belongUnit.Visible.visible, belongUnit.Visible.reason);
		}
	}

	private void AOIEntityDestroy(EntityHandle entityHandle)
	{
		OnEntityDestroy?.Invoke(this, entityId);
		WorldEntity worldEntity = entityHandle.GetEntity<WorldEntity>();
		if (worldEntity != null && worldEntity.worldData != null)
		{
			worldEntity.worldData.PropertyVariable.SetRuntimeData("PlayableUnitId", -1);
			worldEntity.worldData.PropertyVariable.SetRuntimeData("PlayableObjectId", -1);
		}
		if (worldEntity != entity)
		{
			return;
		}
		DestroyEntityAdditionalGo();
		AzurWorld.Instance.SetEntityDeattach(entityId, "[Node-Playable]");
		if (entityId != 0)
		{
			DestroyEntityAdditionalGo();
			if (entity != null)
			{
				if (entity.worldData != null)
				{
					entity.worldData.PropertyVariable.SetRuntimeData("PlayableUnitId", -1);
					entity.worldData.PropertyVariable.SetRuntimeData("PlayableObjectId", -1);
				}
				m_EntityHandle = null;
			}
			entityId = 0;
		}
		entityId = 0;
		m_EntityHandle = null;
		DispatchInstanceDestroy();
	}

	private void AOIEntityDestroyed(int entityId)
	{
		OnEntityDestroyed?.Invoke(this, entityId);
	}

	private void CreateEnemyGroup(List<ulong> uuids)
	{
		if (enemyGroup == null)
		{
			if (uuids == null)
			{
				MJLog.LogError("CreateEnemyGroup error, uuids is null", ELogModule.Playable);
				return;
			}
			m_Cfg.dynamicsProperty.GetConfigValue<int>("enemyGroupId", out var value);
			m_Cfg.dynamicsProperty.GetConfigValue<string>("enemyGroupSlotCustomName", out var value2);
			IReadOnlyList<EnemyDisplaySlot> playableEnemyGroupSlots = AzurWorld.EnemyGroupMgr.DataManager.GetPlayableEnemyGroupSlots(value2);
			enemyGroup = EnemyGroupUtil.CreateEnemyGroup(uuids, value, m_Cfg.bornPos + belongUnit.Pos, m_Cfg.bornRot, playableEnemyGroupSlots, showLastDeadAnim: true, belongUnit.Config.aoiRange, m_Cfg.spawnerId, new EnemyUnit.CreateLoadPriorityData
			{
				getDynamicPriorityFunc = GetDynamicLoadPriority,
				overrideDefaultPriority = m_Cfg.autoGenerate,
				loadPriority = (m_Cfg.autoGenerate ? AssetLoadPriority.GetPriority("World_PlayableObject_Entrance") : LoadPriority.Low)
			}, !m_Cfg.autoGenerate && PreloadHide, EAOIItemCreateSource.Playable, belongUnit.id, isLocalDirectCreate: true);
			enemyGroup.SetRunTimeVal("PlayableCreateWorldMapId", belongUnit.worldmapId);
			enemyGroup.PropertyVariable.SetRuntimeData("PlayableUnitId", belongUnit.id);
			enemyGroup.PropertyVariable.SetRuntimeData("PlayableObjectId", id);
			SetEnemyGroupStatus(EnemyGroupStatus.None);
			enemyGroupLastDeadMonsterId = 0;
			enemyGroupLastLeaveBattleReason = ELeaveBattleReason.Normal;
			enemyGroup.EventOnLastEnemyDying.Add(OnEnemyGroupLastEnemyDying);
			enemyGroup.EventOnLastEnemyDead.Add(OnEnemyGroupAllEnemyRemoved);
			EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldEnemyGroupStateChange, OnWorldEnemyGroupStateChange);
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldEnemyGroupStateChange, OnWorldEnemyGroupStateChange);
			OnEnemyGroupCreated?.Invoke(this);
			SetIgnoreAoi(m_IgnoreAOI);
		}
	}

	private void OnEnemyGroupLastEnemyDying(EnemyGroupUnit enemyGroupUnit)
	{
		SetEnemyGroupStatus(EnemyGroupStatus.AllEnemyDying);
	}

	private void OnEnemyGroupAllEnemyRemoved(EnemyGroupUnit enemyGroupUnit)
	{
		SetEnemyGroupStatus(EnemyGroupStatus.AllEnemyRemoved);
		SetObjectComplete();
	}

	private void OnWorldEnemyGroupStateChange(EWorldObjectEvent evt, VarList args)
	{
		if (enemyGroup == null)
		{
			return;
		}
		int objId = args.GetInt(0);
		EWorldEnemyState eWorldEnemyState = (EWorldEnemyState)args.GetInt(1);
		int num = args.GetInt(2);
		if (WorldHelper.GetEnemyGroup((FightObjType)args.GetInt(3), objId) != enemyGroup)
		{
			return;
		}
		switch (eWorldEnemyState)
		{
		case EWorldEnemyState.EnteringBattle:
			SetEnemyGroupStatus(EnemyGroupStatus.EnterBattle);
			if (belongUnit.node != null)
			{
				belongUnit.node.SetLastEnterBattleIndex(id);
				belongUnit.node.TrySetBattleWaveMode(waveMode: true);
			}
			break;
		case EWorldEnemyState.LeavingBattle:
			enemyGroupLastDeadMonsterId = num;
			if (enemyGroup.BattleContext != null)
			{
				enemyGroupLastLeaveBattleReason = enemyGroup.BattleContext.LeaveBattleReason;
			}
			SetEnemyGroupStatus(EnemyGroupStatus.LeaveBattle);
			if (enemyGroupLastLeaveBattleReason == ELeaveBattleReason.MonsterLosePatience)
			{
				belongUnit.node?.TrySetBattleWaveMode(waveMode: false);
			}
			break;
		}
	}

	private void SetEnemyGroupStatus(EnemyGroupStatus status)
	{
		enemyGroupStatus = status;
		OnEnemyGroupStatusChange?.Invoke(this, enemyGroupStatus);
	}

	public void SetStep(int step)
	{
		StateStep = step;
	}

	public void SetComplete(bool complete)
	{
		StateComplete = complete;
	}

	public bool DoFade(bool isShow, float fadeTime, Action<PlayableObject, EFadeMode> onComplete = null)
	{
		if (entity != null)
		{
			GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
			graduallyFadeArgs.visible = isShow;
			graduallyFadeArgs.duration = fadeTime;
			graduallyFadeArgs.endCallback = () =>
			{
				onComplete?.Invoke(this, isShow ? EFadeMode.FadeIn : EFadeMode.FadeOut);
			};
			entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
			graduallyFadeArgs.Free();
			return true;
		}
		return false;
	}

	public void SetVisible(bool show, EEntityHideSource reason)
	{
		if (enemyGroup != null)
		{
			for (int i = 0; i < enemyGroup.MaxEnemyCount; i++)
			{
				EntityHandle entityHandle = EntityManager.GetEntity(enemyGroup.GetEntityIDByEnemyIndex(i));
				if (entityHandle != null && entityHandle.IsValid() && entityHandle.GetEntity<MonsterEntity>() != null)
				{
					EntityManager.SetEntityHide(entityHandle, reason, !show);
				}
			}
		}
		else if (entityId > 0)
		{
			AzurWorld.visbleMgr.SetEntityVisible(show, entityId, reason);
		}
	}

	public bool CheckScan()
	{
		if (belongUnit.IsFinish() || belongUnit.CanClaimAllReward())
		{
			EWorldObjectType objectType = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerID).ObjectType;
			if (objectType != EWorldObjectType.Chest && objectType != EWorldObjectType.ChestWooden && objectType != EWorldObjectType.ChestSilver && objectType != EWorldObjectType.ChestIron && objectType != EWorldObjectType.ChestGold && objectType != EWorldObjectType.PuzzleChestItem)
			{
				return false;
			}
		}
		if (Complete)
		{
			return false;
		}
		PlayableScanOverrideConfig playableScanOverrideConfig = Cfg?.scanOverrideConfig;
		if (playableScanOverrideConfig != null)
		{
			return !playableScanOverrideConfig.banScan;
		}
		return true;
	}

	private void OnAOILevelChange(EAOILevel aoiLevel)
	{
		DispatchAOILevelChange(aoiLevel);
	}

	protected virtual (bool, LoadPriority) GetDynamicLoadPriority()
	{
		if (belongUnit == null)
		{
			return (false, LoadPriority.Low);
		}
		return (AzurWorld.PlayableUnitMgr.IsPlayableRunning(belongUnit.id), LoadPriority.High);
	}

	protected virtual void OnAOIEntityCreated(IAOIItem aoiItem)
	{
		if (aoiItem is AOIItemBase aOIItemBase)
		{
			AOIHelper.TryAttachAoiProxyBoxIfNeeded(aOIItemBase.GetUserData(), aOIItemBase.GetDist3D(), aoiItem.GetBounds(), this);
		}
	}

	void IAOIItemRangeCallbacks.OnItemGoInRange(IAOIItem item)
	{
		OnAOIEntityCreated(item);
	}

	void IAOIItemRangeCallbacks.OnItemGoOutOfRange(IAOIItem item)
	{
	}

	void IPlayableObjectEntityCallbacks.OnEntityCreateStart(int entityId)
	{
		AOIEntityStartCreate(entityId);
	}

	void IPlayableObjectEntityCallbacks.OnEntityCreated(EntityHandle entityHandle)
	{
		WorldEntityCreateCallback(entityHandle);
	}

	void IPlayableObjectEntityCallbacks.OnBeforeEntityDestroy(EntityHandle entityHandle)
	{
		AOIEntityDestroy(entityHandle);
	}

	void IPlayableObjectEntityCallbacks.OnEntityDestroyed(int entityId)
	{
		AOIEntityDestroyed(entityId);
	}

	void IPlayableObjectEntityCallbacks.OnAOILevelChange(EAOILevel level)
	{
		OnAOILevelChange(level);
	}

	private void DispatchInstanceCreated(IWorldInstance instance)
	{
		for (int i = 0; i < m_Components.Count; i++)
		{
			if (m_Components.get_Item(i) is IWorldUnitInstanceLifeCycle worldUnitInstanceLifeCycle)
			{
				worldUnitInstanceLifeCycle.OnInstanceCreated(instance);
			}
		}
	}

	private void DispatchInstanceDestroy()
	{
		for (int i = 0; i < m_Components.Count; i++)
		{
			if (m_Components.get_Item(i) is IWorldUnitInstanceLifeCycle worldUnitInstanceLifeCycle)
			{
				worldUnitInstanceLifeCycle.OnInstanceDestroy();
			}
		}
	}

	private void DispatchAOILevelChange(EAOILevel aoiLevel)
	{
		for (int i = 0; i < m_Components.Count; i++)
		{
			if (m_Components.get_Item(i) is IWorldItemAOILevelChange worldItemAOILevelChange)
			{
				worldItemAOILevelChange.OnAOILevelChange(aoiLevel);
			}
		}
	}
}
