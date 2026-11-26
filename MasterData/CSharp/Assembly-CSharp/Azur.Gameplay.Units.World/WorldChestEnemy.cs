using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World.Utilities;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.WorldElapse;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class WorldChestEnemy : WorldUnit, IServerPresenceStateHandler
{
	private const int ChestSpawnerId = 50100;

	private EnemyGroupSync m_SyncData;

	private int m_EnemyGroupId;

	private ulong m_EnemyGroupUUID;

	private bool m_IsFlashKiboPause;

	private bool m_ChestDissolved;

	private bool m_EnemyGroupDissolved;

	private readonly Dictionary<ulong, ServerPresenceData> m_PendingServerPresenceStates = new Dictionary<ulong, ServerPresenceData>();

	public override string ClassName => "WorldChestEnemy";

	public EnemyGroupUnit Group { get; private set; }

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, OnResumeWorld);
		MapObjSyncComponent component = GetComponent<MapObjSyncComponent>();
		component.onRefresh = OnGroupDataRefresh;
		component.onObjectControlRefresh = OnObjectControlChange;
		m_SyncData = component.GetSyncData<EnemyGroupSync>();
		m_EnemyGroupId = m_CreateDataCache.expandId;
		if (m_EnemyGroupId != 0)
		{
			m_EnemyGroupUUID = EntityManager.GetMonsterUUID(WorldMapId, 0);
		}
	}

	protected override void OnDispose(VarList varlist = null)
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, OnResumeWorld);
		base.OnDispose(varlist);
		DisposeCurGroup();
		m_SyncData = null;
		m_ChestDissolved = false;
		m_EnemyGroupDissolved = false;
		m_PendingServerPresenceStates.Clear();
	}

	private void OnResumeWorld(EWorldEvent eWorldEvent, VarList args)
	{
		if (m_IsFlashKiboPause && !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.Monster))
		{
			m_IsFlashKiboPause = false;
			if (AzurWorld.service.map.GetServerData(WorldMapId) != null)
			{
				RefreshStateDataInternal();
			}
		}
	}

	public override bool TryGetAOIObjectCreateData(out AOIBaseInfo aoiCreateData, out WorldInstanceCreationData creationData)
	{
		aoiCreateData = default;
		creationData = m_CreateDataCache.ParseEntityCreateData();
		if (BasicType == EWorldBasicType.None)
		{
			return false;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(50100);
		aoiCreateData.pos = BornPos;
		aoiCreateData.createSource = EAOIItemCreateSource.WorldMap;
		aoiCreateData.isAlways = m_CreateDataCache.alwaysShow;
		aoiCreateData.itemRangeCallbacks = this;
		aoiCreateData.aoiRange = data.aoiRange;
		aoiCreateData.ignoreAoiHeightLimit = data.aoiHeight;
		switch (BasicType)
		{
		case EWorldBasicType.Item:
			aoiCreateData.logicType = EAOILogicType.Item;
			break;
		case EWorldBasicType.NPC:
			aoiCreateData.logicType = EAOILogicType.Npc;
			break;
		}
		if (WorldObjectDefine.aoiLogicMap.TryGetValue(ObjectType, out var value))
		{
			aoiCreateData.logicType = value;
		}
		WorldLoadPriorityUtility.TryGetLoadPriority(WorldMapId, SpawnerId, Dynamic, out var loadPriority);
		creationData.loadPriority = loadPriority;
		creationData.worldUnitId = id;
		creationData.objectType = ObjectType;
		creationData.basicType = BasicType;
		creationData.dynamic = Dynamic;
		creationData.callback = this;
		return true;
	}

	protected override void OnWorldInstanceCreated(IWorldInstance iWorldInstance)
	{
		if (iWorldInstance is WorldItemEntity { model: ItemModelControl model } && model.worldItemDataAggregate != null)
		{
			model.worldItemDataAggregate.SetWorldUnitId(id);
		}
		base.OnWorldInstanceCreated(iWorldInstance);
	}

	protected override void OnAOIEntityCreated(IAOIItem aoiItem)
	{
		base.OnAOIEntityCreated(aoiItem);
		if (Group == null)
		{
			CreateEnemyGroup();
		}
	}

	protected override void OnAOIItemGoOutOfRange(IAOIItem aoiItem)
	{
		base.OnAOIItemGoOutOfRange(aoiItem);
		AzurWorld.visbleMgr.SetEnemyGroupVisible(show: true, m_EnemyGroupUUID, EEntityHideSource.ChestEnemy);
		if (Group != null)
		{
			Group.EventOnAllEnemyDissolved.Remove(OnAllEnemyDissolved);
			Group.EventOnLastEnemyDying.Remove(OnEnemyGroupLastEnemyDying);
			AzurWorld.EnemyGroupMgr.RemoveEnemyGroupUnit(Group, force: true);
			Group = null;
		}
		m_ChestDissolved = false;
		m_EnemyGroupDissolved = false;
	}

	public void OnChestTriggered()
	{
		if (m_EnemyGroupId != 0)
		{
			AzurWorld.visbleMgr.SetEnemyGroupVisible(show: true, m_EnemyGroupUUID, EEntityHideSource.ChestEnemy);
		}
	}

	public void OnEnterChestEnemyState()
	{
		m_ChestDissolved = false;
		m_EnemyGroupDissolved = false;
		if (WorldInstance != null && WorldInstance is WorldItemEntity worldItemEntity)
		{
			worldItemEntity.SetUpdatePriority(enable: true);
			worldItemEntity.PlaySolveEffect(1f, 0f, show: false, null, OnDissolveEnd);
			worldItemEntity.Transmit(ETransmitType.HideAllHud, null);
		}
		else
		{
			m_ChestDissolved = true;
		}
		if (Group != null)
		{
			Group.DissolveAllEnemy();
		}
		else
		{
			m_EnemyGroupDissolved = true;
		}
		TryFinishDissolve();
	}

	private void OnDissolveEnd()
	{
		m_ChestDissolved = true;
		TryFinishDissolve();
	}

	private void OnAllEnemyDissolved(EnemyGroupUnit enemyGroupUnit)
	{
		m_EnemyGroupDissolved = true;
		TryFinishDissolve();
	}

	private void OnEnemyGroupLastEnemyDying(EnemyGroupUnit enemyGroupUnit)
	{
		if (WorldInstance == null || !(WorldInstance is WorldItemEntity worldItemEntity))
		{
			return;
		}
		if (worldItemEntity.model is ICollider collider)
		{
			List<Collider> list = new List<Collider>();
			collider.GetAllColliders(list);
			if (list.Count != 0)
			{
				foreach (Collider item in list)
				{
					if (item.gameObject.activeSelf)
					{
						item.gameObject.SetActive(value: false);
					}
				}
			}
		}
		worldItemEntity.SetUpdatePriority(enable: true);
		worldItemEntity.PlaySolveEffect(1f, 0f, show: false);
		worldItemEntity.Transmit(ETransmitType.HideAllHud, null);
		AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(worldItemEntity.data.entityId);
	}

	private void TryFinishDissolve()
	{
		if (m_ChestDissolved && m_EnemyGroupDissolved)
		{
			DestroyAOIObject();
			if (Group != null)
			{
				Group.EventOnAllEnemyDissolved.Remove(OnAllEnemyDissolved);
				Group.EventOnLastEnemyDying.Remove(OnEnemyGroupLastEnemyDying);
				AzurWorld.EnemyGroupMgr.RemoveEnemyGroupUnit(Group, force: true);
				Group = null;
			}
			GenAOIObjectData();
		}
	}

	private void CreateEnemyGroup()
	{
		AzurWorld.visbleMgr.SetEnemyGroupVisible(show: false, m_EnemyGroupUUID, EEntityHideSource.ChestEnemy);
		EnemyGroupCreateArgs enemyGroupCreateArgs = ClassManager.Get<EnemyGroupCreateArgs>();
		enemyGroupCreateArgs.objType = FightObjType.FOMonster;
		enemyGroupCreateArgs.objID = WorldMapId;
		enemyGroupCreateArgs.worldID = AzurWorld.Instance.CurWorldId;
		enemyGroupCreateArgs.groupID = m_EnemyGroupId;
		enemyGroupCreateArgs.position = BornPos;
		enemyGroupCreateArgs.rotation = BornRot;
		enemyGroupCreateArgs.slots = AzurWorld.EnemyGroupMgr.DataManager.GetWorldEnemyGroupSlots(AzurWorld.Instance.CurWorldId, WorldMapId, TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(m_EnemyGroupId).displayCount);
		Group = AzurWorld.EnemyGroupMgr.CreateEnemyGroupUnit(enemyGroupCreateArgs);
		ClassManager.Free(enemyGroupCreateArgs);
		Group.EventOnAllEnemyDissolved.Add(OnAllEnemyDissolved);
		Group.EventOnLastEnemyDying.Add(OnEnemyGroupLastEnemyDying);
		FillGroupDisplaySlot();
	}

	private void DisposeCurGroup()
	{
		AzurWorld.visbleMgr.SetEnemyGroupVisible(show: true, m_EnemyGroupUUID, EEntityHideSource.ChestEnemy);
		if (Group != null)
		{
			Group.EventOnAllEnemyDissolved.Remove(OnAllEnemyDissolved);
			Group.EventOnLastEnemyDying.Remove(OnEnemyGroupLastEnemyDying);
			AzurWorld.EnemyGroupMgr.RemoveEnemyGroupUnit(Group, force: true);
			Group = null;
		}
		m_EnemyGroupId = 0;
		m_EnemyGroupUUID = 0uL;
	}

	public void SetServerPresenceState(ulong agentUid, ESvrObjPresenceState state, int objIndex = -1)
	{
		if (agentUid != 0L && state != ESvrObjPresenceState.None)
		{
			if (Group == null)
			{
				ServerPresenceData value = new ServerPresenceData
				{
					state = state,
					svrObjIndex = objIndex
				};
				m_PendingServerPresenceStates.set_Item(agentUid, value);
			}
			else
			{
				Group.SetServerPresenceState(agentUid, state, objIndex);
			}
		}
	}

	private void FillGroupDisplaySlot(bool alternate = false)
	{
		List<int> assignOrder = null;
		int specialIndex = -1;
		int specialType = 0;
		int specialColor = 0;
		int colorfulId = 0;
		if (m_SyncData != null)
		{
			assignOrder = m_SyncData.VisibleEnemies;
			specialIndex = m_SyncData.SpecialIndex;
			specialType = m_SyncData.SpecialType;
			specialColor = m_SyncData.SpecialValue;
			colorfulId = m_SyncData.ColorfulId;
		}
		if (Group != null && Group.CanFillDisplaySlot && m_PendingServerPresenceStates.Count > 0)
		{
			foreach (KeyValuePair<ulong, ServerPresenceData> pendingServerPresenceState in m_PendingServerPresenceStates)
			{
				Group.SetServerPresenceState(pendingServerPresenceState.Key, pendingServerPresenceState.Value.state, pendingServerPresenceState.Value.svrObjIndex);
			}
			m_PendingServerPresenceStates.Clear();
		}
		Group?.SetSpecialParam(specialIndex, specialType, specialColor, colorfulId);
		Group?.FillDisplaySlot(assignOrder, alternate);
	}

	private void OnGroupDataRefresh(ObjectServerData serverData)
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.Monster))
		{
			m_IsFlashKiboPause = true;
		}
		else
		{
			RefreshStateDataInternal();
		}
	}

	private void RefreshStateDataInternal()
	{
		MapObjSyncComponent component = GetComponent<MapObjSyncComponent>();
		m_SyncData = component.GetSyncData<EnemyGroupSync>();
		FillGroupDisplaySlot(alternate: true);
	}

	private void OnObjectControlChange(bool isControl)
	{
		Group?.RefreshObjectControlState();
		Group?.OnValid();
	}

	public override string ToString()
	{
		string text = ((Group != null) ? Group.ToString() : "group is null");
		string text2 = ((m_SyncData != null && m_SyncData.VisibleEnemies != null) ? string.Join(",", m_SyncData.VisibleEnemies) : string.Empty);
		return $"worldChestEnemy ObjectType: {ObjectType} m_EnemyGroupId: {m_EnemyGroupId} groupInfo: {text} syncInfo: {text2} worldmapId: {WorldMapId}";
	}
}
