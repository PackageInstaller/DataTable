using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.STP;

public class STPUnit : AzurUnit
{
	private class TriggeredEntityInfo : IClass
	{
		public int entityId;

		public int gameplayTagContainerListenerId;

		public float triggerTime = float.MinValue;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			entityId = 0;
			gameplayTagContainerListenerId = 0;
			triggerTime = float.MinValue;
		}
	}

	private class TriggeredWorldUnitInfo : IClass
	{
		public ulong worldUnitId;

		public int gameplayTagContainerListenerId;

		public float triggerTime = float.MinValue;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			worldUnitId = 0uL;
			gameplayTagContainerListenerId = 0;
			triggerTime = float.MinValue;
		}
	}

	private STPBehavior m_STPBehavior;

	private STPAsset m_STPAsset;

	private GameplayTag m_STPTag;

	private GameplayTag m_NeedTag;

	private int m_WorldConditionID;

	private int m_AOIItemSID;

	private Dictionary<int, TriggeredEntityInfo> m_TriggeredEntityInfoMap = new Dictionary<int, TriggeredEntityInfo>(1);

	private Dictionary<ulong, TriggeredWorldUnitInfo> m_TriggeredWorldUnitInfoMap = new Dictionary<ulong, TriggeredWorldUnitInfo>(1);

	private const string GO_HOME_TAG = "STP.GoHome";

	private bool m_IsGoHomeSTP;

	private bool m_IsActive;

	private bool m_EnablePrecisePosition;

	private Action<GameplayTagContainer.GameplayTagChangeParam> m_OnEntityTagChange;

	private Action<GameplayTagContainer.GameplayTagChangeParam> m_OnWorldUnitTagChange;

	private readonly Dictionary<int, STPPreBookHandle> m_EntityPreBooks = new Dictionary<int, STPPreBookHandle>(1);

	private readonly Dictionary<ulong, STPPreBookHandle> m_WorldUnitPreBooks = new Dictionary<ulong, STPPreBookHandle>(1);

	private ulong m_PreBookSerial;

	public int ConfigID { get; private set; }

	public TDWorldStp Config { get; private set; }

	public Vector3 Position { get; private set; }

	public float AOIRange { get; private set; }

	public Quaternion Rotation { get; private set; }

	public bool IsActive => m_IsActive;

	public bool IsLoaded
	{
		get
		{
			if (m_STPBehavior != null)
			{
				return m_STPAsset != null;
			}
			return false;
		}
	}

	public STPBehavior STPBehavior => m_STPBehavior;

	public STPAsset STPAsset => m_STPAsset;

	public bool EnablePrecisePosition => m_EnablePrecisePosition;

	public int TriggeredCount => m_TriggeredEntityInfoMap.Count + m_TriggeredWorldUnitInfoMap.Count;

	public int SetTargetCount => m_EntityPreBooks.Count + m_WorldUnitPreBooks.Count;

	protected override void OnCreate(VarList varlist = null)
	{
		ConfigID = varlist.GetInt(0);
		Config = TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetData(ConfigID);
		Position = Config.Position;
		AOIRange = Config.aoiRange;
		Rotation = Quaternion.Euler(Config.Rotation);
		m_STPTag = new GameplayTag(Config.stpTag);
		m_IsGoHomeSTP = Config.stpTag == "STP.GoHome";
		m_NeedTag = new GameplayTag(Config.needTag);
		m_EnablePrecisePosition = Config.precisePosition == 1;
		if (Config.STPCondtionData != null)
		{
			IBaseCond baseCond = AzurWorld.ConditionMgr.CreateCond(Config.STPCondtionData, OnConditionChange);
			m_WorldConditionID = baseCond.GetId();
			OnConditionChange(m_WorldConditionID);
		}
		else
		{
			CreatePoint();
		}
	}

	protected override void OnDispose(VarList varlist = null)
	{
		AzurWorld.ConditionMgr.Free(m_WorldConditionID);
		m_WorldConditionID = 0;
		RemovePoint();
		InternalUnloadSTPAsset();
		InternalDestroySTPBehavior();
		m_TriggeredEntityInfoMap.Clear();
		m_TriggeredWorldUnitInfoMap.Clear();
		m_EntityPreBooks.Clear();
		m_WorldUnitPreBooks.Clear();
		ConfigID = 0;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if ((bool)m_STPBehavior)
		{
			m_STPBehavior.OnUpdate();
		}
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	public void ClearLastTriggerTimeForEntity(int entityId)
	{
		if (m_TriggeredEntityInfoMap.TryGetValue(entityId, out var value))
		{
			value.triggerTime = 0f;
		}
	}

	public void ClearLastTriggerTimeForWorldUnit(ulong worldUnitId)
	{
		if (m_TriggeredWorldUnitInfoMap.TryGetValue(worldUnitId, out var value))
		{
			value.triggerTime = 0f;
		}
	}

	private int GetTriggeredCountWithEntityId(int entityId)
	{
		int num = SetTargetCount;
		if (m_EntityPreBooks.ContainsKey(entityId))
		{
			num--;
		}
		return num + TriggeredCount;
	}

	public bool CanTrigger(int entityID)
	{
		if (!IsActive)
		{
			return false;
		}
		if (m_TriggeredEntityInfoMap.TryGetValue(entityID, out var value))
		{
			return false;
		}
		if (GetTriggeredCountWithEntityId(entityID) >= Config.capacity)
		{
			return false;
		}
		EntityHandle entity = EntityManager.GetEntity(entityID);
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		WorldEntity entity2 = entity.GetEntity<WorldEntity>();
		if (entity2 == null)
		{
			return false;
		}
		if (!m_NeedTag.IsEmpty() && !entity2.data.gameplayTagContainer.HasTag(m_NeedTag))
		{
			return false;
		}
		float num = value?.triggerTime ?? float.MinValue;
		if (Time.time - num < Config.coolTime)
		{
			return false;
		}
		IReadOnlyList<int> value2;
		if (entity2.worldData.worldMapId > 0)
		{
			TDWorldmap data = TDWorldmapTable.GetData(entity2.worldData.worldMapId, entity2.worldData.worldId);
			if (data != null)
			{
				return data.GetCommonTagList.Contains(Config.commonTag);
			}
		}
		else if (entity2.worldData.PropertyVariable.GetRuntimeValue<IReadOnlyList<int>>("STPCommonTagList", out value2))
		{
			return value2.Contains(Config.commonTag);
		}
		return false;
	}

	private int GetTriggeredCountWithWorldUnitId(ulong worldUnitId)
	{
		int num = SetTargetCount;
		if (m_WorldUnitPreBooks.ContainsKey(worldUnitId))
		{
			num--;
		}
		return num + TriggeredCount;
	}

	public bool CanTriggerWorldUnit(ulong worldUnitId)
	{
		if (!IsActive)
		{
			return false;
		}
		if (m_TriggeredWorldUnitInfoMap.TryGetValue(worldUnitId, out var value))
		{
			return false;
		}
		if (GetTriggeredCountWithWorldUnitId(worldUnitId) >= Config.capacity)
		{
			return false;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (worldUnit == null)
		{
			return false;
		}
		if (!m_NeedTag.IsEmpty() && !worldUnit.gameplayTagContainer.HasTag(m_NeedTag))
		{
			return false;
		}
		float num = value?.triggerTime ?? float.MinValue;
		if (Time.time - num < Config.coolTime)
		{
			return false;
		}
		if (worldUnit.WorldMapId > 0)
		{
			TDWorldmap data = TDWorldmapTable.GetData(worldUnit.WorldMapId, AzurWorld.Instance.CurWorldId);
			if (data != null)
			{
				return data.GetCommonTagList.Contains(Config.commonTag);
			}
			return false;
		}
		return false;
	}

	private bool TriggerItem(int entityID)
	{
		if (!CanTrigger(entityID))
		{
			return false;
		}
		if (!m_STPAsset || !m_STPBehavior)
		{
			return false;
		}
		EntityHandle entity = EntityManager.GetEntity(entityID);
		if (entity == null || entity.entity == null)
		{
			return false;
		}
		if (!(entity.entity is WorldItemEntity worldItemEntity))
		{
			return false;
		}
		ulong worldUnitId = worldItemEntity.worldData.worldUnitId;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (worldUnit == null)
		{
			return false;
		}
		MoveVehicleComponent component = worldUnit.GetComponent<MoveVehicleComponent>();
		if (component == null)
		{
			return false;
		}
		worldItemEntity.worldData.PropertyVariable.SetRuntimeData("STPID", ConfigID);
		component.SetActionList(ConfigID, m_STPAsset.stpActionList);
		return true;
	}

	public bool TriggerEntity(int entityID)
	{
		if (!CanTrigger(entityID))
		{
			return false;
		}
		if (!m_STPAsset || !m_STPBehavior)
		{
			return false;
		}
		NpcEntity npcEntity = EntityManager.GetEntity(entityID)?.GetEntity<NpcEntity>();
		if (npcEntity == null)
		{
			return false;
		}
		if (!npcEntity.data.hasReachedSTPPos)
		{
			return false;
		}
		if (!npcEntity.IsIdle())
		{
			return false;
		}
		if (npcEntity.worldData.PropertyVariable.GetRuntimeValue<bool>("isInSTPState", out var value) & value)
		{
			return false;
		}
		OnTriggerEntity(npcEntity);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("isFirstSpecialSTP", value: false);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("isInSTPState", value: true);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("STPID", ConfigID);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("ActionDataList", m_STPAsset.stpActionList);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("ActionMinPlayTime", m_STPAsset.minPlayTime);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("IsRandomAction", m_STPAsset.isRandomAction);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("STPRotation", m_STPBehavior.transform.eulerAngles);
		return true;
	}

	public bool TriggerEntityFirstSpecialSTP(int entityID)
	{
		if (!CanTrigger(entityID))
		{
			return false;
		}
		NpcEntity npcEntity = EntityManager.GetEntity(entityID)?.GetEntity<NpcEntity>();
		if (npcEntity == null)
		{
			return false;
		}
		if (!npcEntity.data.hasReachedSTPPos)
		{
			return false;
		}
		if (!npcEntity.IsIdle())
		{
			return false;
		}
		if (npcEntity.worldData.PropertyVariable.GetRuntimeValue<bool>("isInSTPState", out var value) & value)
		{
			return false;
		}
		EnsureSTPAssetFromConfig();
		if (m_STPAsset == null || m_STPAsset.stpActionList == null)
		{
			MJLog.LogError("首次特殊STP触发失败, STP数据未准备完成, EntityId: {0}, STPId: {1}", entityID, ConfigID, ELogModule.STP);
			return false;
		}
		npcEntity.worldData.PropertyVariable.SetRuntimeData("isFirstSpecialSTP", value: true);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("isInSTPState", value: true);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("STPID", ConfigID);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("STPRotation", Config.Rotation);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("ActionDataList", m_STPAsset.stpActionList);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("ActionMinPlayTime", m_STPAsset.minPlayTime);
		npcEntity.worldData.PropertyVariable.SetRuntimeData("IsRandomAction", m_STPAsset.isRandomAction);
		OnTriggerEntity(npcEntity);
		return true;
	}

	public bool TriggerWorldUnit(ulong worldUnitId)
	{
		if (!m_STPAsset || !m_STPBehavior)
		{
			return false;
		}
		if (m_TriggeredWorldUnitInfoMap.TryGetValue(worldUnitId, out var _))
		{
			return false;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (!(worldUnit is WorldNpc worldNpc))
		{
			return false;
		}
		if (!worldNpc.GetIsReachSTPPos())
		{
			return false;
		}
		if (worldNpc.IsMovingForSimplifiedNPC())
		{
			return false;
		}
		if (!CanTriggerWorldUnit(worldUnitId))
		{
			return false;
		}
		if (worldUnit.PropertyVariable.GetRuntimeValue<bool>("isInSTPState", out var value2) & value2)
		{
			return false;
		}
		OnTriggerWorldUnit(worldNpc);
		worldNpc.PropertyVariable.SetRuntimeData("isFirstSpecialSTP", value: false);
		worldNpc.PropertyVariable.SetRuntimeData("STPID", ConfigID);
		worldNpc.PropertyVariable.SetRuntimeData("ActionDataList", m_STPAsset.stpActionList);
		worldNpc.PropertyVariable.SetRuntimeData("ActionMinPlayTime", m_STPAsset.minPlayTime);
		worldNpc.PropertyVariable.SetRuntimeData("IsRandomAction", m_STPAsset.isRandomAction);
		worldNpc.PropertyVariable.SetRuntimeData("STPRotation", Config.Rotation);
		return true;
	}

	public bool TriggerWorldUnitFirstSpecialSTP(ulong worldUnitId)
	{
		if (m_TriggeredWorldUnitInfoMap.TryGetValue(worldUnitId, out var _))
		{
			return false;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (!(worldUnit is WorldNpc worldNpc))
		{
			return false;
		}
		if (!worldNpc.GetIsReachSTPPos())
		{
			return false;
		}
		if (worldNpc.IsMovingForSimplifiedNPC())
		{
			return false;
		}
		if (!CanTriggerWorldUnit(worldUnitId))
		{
			return false;
		}
		if (worldUnit.PropertyVariable.GetRuntimeValue<bool>("isInSTPState", out var value2) & value2)
		{
			return false;
		}
		EnsureSTPAssetFromConfig();
		if (m_STPAsset == null || m_STPAsset.stpActionList == null)
		{
			MJLog.LogError("首次特殊STP触发失败, STP数据未准备完成, WorldUnitId: {0}, STPId: {1}", worldUnitId, ConfigID, ELogModule.STP);
			return false;
		}
		worldNpc.PropertyVariable.SetRuntimeData("isFirstSpecialSTP", value: true);
		worldNpc.PropertyVariable.SetRuntimeData("STPID", ConfigID);
		worldNpc.PropertyVariable.SetRuntimeData("STPRotation", Config.Rotation);
		worldNpc.PropertyVariable.SetRuntimeData("ActionDataList", m_STPAsset.stpActionList);
		worldNpc.PropertyVariable.SetRuntimeData("ActionMinPlayTime", m_STPAsset.minPlayTime);
		worldNpc.PropertyVariable.SetRuntimeData("IsRandomAction", m_STPAsset.isRandomAction);
		OnTriggerWorldUnit(worldNpc);
		return true;
	}

	public bool HasTag(GameplayTag tag)
	{
		return m_STPTag.HasTag(tag);
	}

	public IReadOnlyCollection<int> GetTriggeredEntityList()
	{
		return m_TriggeredEntityInfoMap.Keys;
	}

	private void CreatePoint()
	{
		m_IsActive = true;
		if (!m_IsGoHomeSTP && m_AOIItemSID == 0)
		{
			m_AOIItemSID = AzurWorld.AOI.CreateStp(ConfigID, Position, AOIRange, OnCreateSTPBehavior, OnDestroySTPBehavior);
		}
	}

	private void RemovePoint()
	{
		if (m_AOIItemSID > 0)
		{
			AzurWorld.AOI.RemoveItem(m_AOIItemSID);
			m_AOIItemSID = 0;
		}
		m_IsActive = false;
		CheckSTPIsStillValid();
		ClearTriggerEntity();
		ClearTriggerWorldUnit();
	}

	private void OnTriggerEntity(NpcEntity npcEntity)
	{
		int entityId = npcEntity.data.entityId;
		TriggeredEntityInfo triggeredEntityInfo = ClassManager.Get<TriggeredEntityInfo>();
		triggeredEntityInfo.entityId = entityId;
		triggeredEntityInfo.triggerTime = Time.time;
		if (m_OnEntityTagChange == null)
		{
			m_OnEntityTagChange = OnEntityTagChange;
		}
		triggeredEntityInfo.gameplayTagContainerListenerId = npcEntity.data.gameplayTagContainer?.AddTagChangedListener(new GameplayTagContainer.GameplayTagChangeParam(entityId, m_OnEntityTagChange)) ?? 0;
		m_TriggeredEntityInfoMap.Add(entityId, triggeredEntityInfo);
		RemoveEntitySetThisSTPAsTarget(entityId);
		ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
		moduleToEntityTagAbilityChange.abilityPath = "stp";
		moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Stp;
		npcEntity.Transmit(ETransmitType.ModuleToEntityAddTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		CheckSTPIsStillValid();
	}

	private void RemoveTriggerEntity(int entityId)
	{
		if (m_TriggeredEntityInfoMap.TryGetValue(entityId, out var value))
		{
			ClassManager.Free(value);
			m_TriggeredEntityInfoMap.Remove(entityId);
		}
	}

	private void OnEntityTagChange(GameplayTagContainer.GameplayTagChangeParam param)
	{
		int entityId = param.EntityId;
		if (!m_TriggeredEntityInfoMap.TryGetValue(param.EntityId, out var _))
		{
			return;
		}
		NpcEntity npcEntity = EntityManager.GetEntity(entityId)?.GetEntity<NpcEntity>();
		if (npcEntity != null)
		{
			if (!npcEntity.data.gameplayTagContainer.HasTag("State.STP"))
			{
				RemoveTriggerEntity(entityId);
			}
		}
		else
		{
			RemoveTriggerEntity(entityId);
		}
	}

	private void OnTriggerWorldUnit(WorldNpc worldNpc)
	{
		ulong id = worldNpc.id;
		TriggeredWorldUnitInfo triggeredWorldUnitInfo = ClassManager.Get<TriggeredWorldUnitInfo>();
		triggeredWorldUnitInfo.worldUnitId = id;
		triggeredWorldUnitInfo.triggerTime = Time.time;
		if (m_OnWorldUnitTagChange == null)
		{
			m_OnWorldUnitTagChange = OnWorldUnitTagChange;
		}
		triggeredWorldUnitInfo.gameplayTagContainerListenerId = worldNpc.gameplayTagContainer?.AddTagChangedListener(new GameplayTagContainer.GameplayTagChangeParam(id, m_OnWorldUnitTagChange)) ?? 0;
		m_TriggeredWorldUnitInfoMap.Add(id, triggeredWorldUnitInfo);
		RemoveWorldUnitSetThisSTPAsTarget(id);
		worldNpc.ModuleAddTagAbility(new TagAbilityComponent.ModuleToUnitTagAbilityChange
		{
			abilityPath = "stp",
			module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Stp
		});
		CheckSTPIsStillValid();
	}

	private void RemoveTriggerWorldUnit(ulong worldUnitId)
	{
		if (m_TriggeredWorldUnitInfoMap.TryGetValue(worldUnitId, out var value))
		{
			ClassManager.Free(value);
			m_TriggeredWorldUnitInfoMap.Remove(worldUnitId);
		}
	}

	private void OnWorldUnitTagChange(GameplayTagContainer.GameplayTagChangeParam param)
	{
		ulong worldUnitId = param.WorldUnitId;
		if (m_TriggeredWorldUnitInfoMap.TryGetValue(worldUnitId, out var _) && AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId) is WorldNpc worldNpc && !worldNpc.gameplayTagContainer.HasTag("State.STP"))
		{
			RemoveTriggerWorldUnit(worldUnitId);
		}
	}

	private void InternalCreateSTPBehavior()
	{
		if (!m_STPBehavior)
		{
			EnsureSTPAssetFromConfig();
			CreateSTPBehaviorInternal();
		}
	}

	private void EnsureSTPAssetFromConfig()
	{
		if (!(m_STPAsset != null))
		{
			m_STPAsset = ScriptableObject.CreateInstance<STPAsset>();
			m_STPAsset.minPlayTime = Config.minPlayTime;
			m_STPAsset.isRandomAction = Config.IsRandomAction;
			m_STPAsset.stpActionList = Config.ParseStpActionList();
			m_STPAsset.useSpecialPrecisePosition = Config.UseSpecialPrecisePosition;
			m_STPAsset.specialPrecisePosition = Config.SpecialPrecisePosition;
			m_STPAsset.specialPreciseTransitionTime = Config.specialPreciseTransitionTime;
		}
	}

	private void CreateSTPBehaviorInternal()
	{
		if (!m_STPBehavior && !(m_STPAsset == null))
		{
			m_STPBehavior = AzurWorld.STPMgr.BehaviorPool.Get();
			AzurWorld.Instance.SetGameObjectAttachToNode(m_STPBehavior.gameObject, "[Node-STPNode]");
			m_STPBehavior.Init(Config, m_STPAsset);
			m_STPBehavior.SetTriggerEnterCallback(OnTriggerEnter, OnCollisionProbeEnter);
		}
	}

	private void InternalDestroySTPBehavior()
	{
		if ((bool)m_STPBehavior)
		{
			AzurWorld.STPMgr.BehaviorPool.Free(m_STPBehavior);
			m_STPBehavior = null;
		}
	}

	private void InternalUnloadSTPAsset()
	{
		if (m_STPAsset != null)
		{
			UnityEngine.Object.Destroy(m_STPAsset);
			m_STPAsset = null;
		}
	}

	private void ClearTriggerEntity()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.AddRange(m_TriggeredEntityInfoMap.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			int entityId = list.get_Item(i);
			RemoveTriggerEntity(entityId);
			EntityHandle entity = EntityManager.GetEntity(entityId);
			if (entity != null && entity.entity != null)
			{
				WorldEntity obj = entity.entity as WorldEntity;
				ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
				moduleToEntityTagAbilityChange.abilityPath = "stp";
				moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Stp;
				obj.Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
				moduleToEntityTagAbilityChange.OnReset();
				PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
				obj.worldData.PropertyVariable.SetRuntimeData("ActionPassTime", 0);
			}
		}
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	private void ClearTriggerWorldUnit()
	{
		List<ulong> list = AzurCollectionPool<List<ulong>, ulong>.Get();
		list.AddRange(m_TriggeredWorldUnitInfoMap.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			ulong num = list.get_Item(i);
			RemoveTriggerWorldUnit(num);
			if (AzurWorld.worldUnitMgr.GetWorldUnit(num) is WorldNpc worldNpc)
			{
				TagAbilityComponent.ModuleToUnitTagAbilityChange args = new TagAbilityComponent.ModuleToUnitTagAbilityChange
				{
					abilityPath = "stp",
					module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Stp
				};
				worldNpc.ModuleRemoveTagAbility(in args);
				worldNpc.PropertyVariable.SetRuntimeData("ActionPassTime", 0);
			}
		}
		AzurCollectionPool<List<ulong>, ulong>.Release(list);
	}

	private void OnCreateSTPBehavior(int aoiSID, int stpID)
	{
		if (aoiSID != m_AOIItemSID)
		{
			MJLog.LogError("AOI创建错误回调了 {0} {1}", aoiSID, m_AOIItemSID);
		}
		else
		{
			InternalCreateSTPBehavior();
		}
	}

	private void OnDestroySTPBehavior(int aoiSID, int stpID)
	{
		if (aoiSID != m_AOIItemSID)
		{
			MJLog.LogError("AOI销毁错误回调了 {0} {1}", aoiSID, m_AOIItemSID);
			return;
		}
		InternalUnloadSTPAsset();
		InternalDestroySTPBehavior();
	}

	private void OnConditionChange(int conditionID)
	{
		if (AzurWorld.ConditionMgr.CheckCond(conditionID))
		{
			CreatePoint();
		}
		else
		{
			RemovePoint();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.TryGetComponent<ModelControl>(out var component) && EntityManager.GetEntity(component.entityId) != null)
		{
			TriggerEntity(component.entityId);
		}
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		if (probe is IEntityCollisionProbe entityCollisionProbe)
		{
			if (entityCollisionProbe.entityHandle == null || !entityCollisionProbe.entityHandle.IsValid())
			{
				return;
			}
			if (entityCollisionProbe.entityHandle.GetEntity<WorldItemEntity>() != null)
			{
				TriggerItem(entityCollisionProbe.entityHandle.entity.data.entityId);
				return;
			}
			NpcEntity entity = entityCollisionProbe.entityHandle.GetEntity<NpcEntity>();
			if (AzurWorld.worldNpcMgr.IsVATNPC(entity.worldData.worldId, entity.worldData.worldMapId))
			{
				TriggerWorldUnit(entity.worldData.worldUnitId);
			}
			else
			{
				TriggerEntity(entityCollisionProbe.entityHandle.entity.data.entityId);
			}
		}
		else if (probe is IWorldInstanceCollisionProbe worldInstanceCollisionProbe && (bool)worldInstanceCollisionProbe.worldInstance)
		{
			TriggerWorldUnit(worldInstanceCollisionProbe.worldInstance.worldUnitID);
		}
	}

	internal bool TryPreBook(STPPreBookComponent owner, int entityId, ulong worldUnitId, out STPPreBookHandle handle)
	{
		handle = default;
		if (owner == null || entityId == 0 == (worldUnitId == 0))
		{
			return false;
		}
		if (entityId != 0)
		{
			if (m_EntityPreBooks.ContainsKey(entityId) || !CanTrigger(entityId))
			{
				return false;
			}
		}
		else if (m_WorldUnitPreBooks.ContainsKey(worldUnitId) || !CanTriggerWorldUnit(worldUnitId))
		{
			return false;
		}
		m_PreBookSerial++;
		if (m_PreBookSerial == 0L)
		{
			m_PreBookSerial++;
		}
		handle = new STPPreBookHandle(this, owner, m_PreBookSerial, entityId, worldUnitId);
		if (entityId != 0)
		{
			m_EntityPreBooks.Add(entityId, handle);
		}
		else
		{
			m_WorldUnitPreBooks.Add(worldUnitId, handle);
		}
		return true;
	}

	internal bool IsPreBookValid(in STPPreBookHandle handle)
	{
		if ((handle.EntityId != 0) ? m_EntityPreBooks.TryGetValue(handle.EntityId, out var value) : m_WorldUnitPreBooks.TryGetValue(handle.WorldUnitId, out value))
		{
			return value.Matches(in handle);
		}
		return false;
	}

	internal void ReleasePreBook(in STPPreBookHandle handle, STPPreBookReleaseReason reason)
	{
		if (IsPreBookValid(in handle))
		{
			if (handle.EntityId != 0)
			{
				m_EntityPreBooks.Remove(handle.EntityId);
			}
			else
			{
				m_WorldUnitPreBooks.Remove(handle.WorldUnitId);
			}
			handle.Owner.OnPreBookReleased(in handle);
		}
	}

	private void RemoveEntitySetThisSTPAsTarget(int entityId)
	{
		if (m_EntityPreBooks.TryGetValue(entityId, out var value))
		{
			ReleasePreBook(in value, STPPreBookReleaseReason.Triggered);
		}
	}

	private void RemoveWorldUnitSetThisSTPAsTarget(ulong worldUnitId)
	{
		if (m_WorldUnitPreBooks.TryGetValue(worldUnitId, out var value))
		{
			ReleasePreBook(in value, STPPreBookReleaseReason.Triggered);
		}
	}

	private void CheckSTPIsStillValid()
	{
		if (!m_IsActive)
		{
			InformSTPInvalid();
		}
		if (TriggeredCount >= Config.capacity)
		{
			InformSTPInvalid();
		}
	}

	private void InformSTPInvalid()
	{
		List<STPPreBookHandle> list = AzurCollectionPool<List<STPPreBookHandle>, STPPreBookHandle>.Get();
		list.AddRange(m_EntityPreBooks.Values);
		list.AddRange(m_WorldUnitPreBooks.Values);
		try
		{
			foreach (STPPreBookHandle item in list)
			{
				STPPreBookHandle handle = item;
				if (IsPreBookValid(in handle))
				{
					ReleasePreBook(in handle, STPPreBookReleaseReason.TargetInvalid);
					if (handle.EntityId != 0)
					{
						(EntityManager.GetEntity(handle.EntityId)?.GetEntity<NpcEntity>())?.data.PropertyVariable.SetRuntimeData("IsSTPStillValid", value: false);
					}
					else
					{
						(AzurWorld.worldUnitMgr.GetWorldUnit(handle.WorldUnitId) as WorldNpc)?.PropertyVariable.SetRuntimeData("IsSTPStillValid", value: false);
					}
				}
			}
		}
		finally
		{
			AzurCollectionPool<List<STPPreBookHandle>, STPPreBookHandle>.Release(list);
		}
	}
}
