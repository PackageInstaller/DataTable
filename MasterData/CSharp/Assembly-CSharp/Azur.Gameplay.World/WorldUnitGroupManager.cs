using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World;

public class WorldUnitGroupManager : BasePlay
{
	private Dictionary<string, WorldUnitGroup> m_WorldUnitGroups = new Dictionary<string, WorldUnitGroup>(10);

	private Dictionary<int, List<WorldUnitGroup>> m_GroupsByMasterWorldMapId = new Dictionary<int, List<WorldUnitGroup>>(10);

	private Dictionary<int, List<WorldUnitGroup>> m_GroupsBySubWorldMapId = new Dictionary<int, List<WorldUnitGroup>>(20);

	private const int C_SUB_UNIT_FOLLOW_UPDATES_PER_FRAME = 1;

	private readonly List<IWorldUnitGroupSubUnitFollowUpdater> m_SubUnitFollowUpdateComponents = new List<IWorldUnitGroupSubUnitFollowUpdater>(20);

	private int m_SubUnitFollowUpdateNextIndex = -1;

	private Transform m_CachedPlayerPlatformTransform;

	private AzurPlayCommonDegradeItem m_degradeItem;

	private Dictionary<string, WorldUnitGroupEventGroupInfo> m_EventGroupInfos = new Dictionary<string, WorldUnitGroupEventGroupInfo>(16);

	private Dictionary<ulong, List<string>> m_EventGroupKeyByWorldUnitId = new Dictionary<ulong, List<string>>(16);

	private Dictionary<string, WorldUnitGroupSwitchGroupInfo> m_SwitchGroupInfos = new Dictionary<string, WorldUnitGroupSwitchGroupInfo>(4);

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		InitCachedPlayerPlatformTransform();
		RegisterWorldUnitCreate();
		RegisterWorldInstanceCreate();
		InitForEventGroup();
		InitForSwitchGroup();
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		ClearCachedPlayerPlatformTransform();
		ClearSubUnitFollowUpdateData();
		ClearData();
		DeregisterWorldUnitCreate();
		DeregisterWorldInstanceCreate();
		ClearForEventGroup();
		ClearForSwitchGroup();
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (!m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime) || m_SubUnitFollowUpdateComponents.Count == 0)
		{
			return;
		}
		int num = Mathf.Min(1, m_SubUnitFollowUpdateComponents.Count);
		if (m_SubUnitFollowUpdateNextIndex < 0 || m_SubUnitFollowUpdateNextIndex >= m_SubUnitFollowUpdateComponents.Count)
		{
			m_SubUnitFollowUpdateNextIndex = m_SubUnitFollowUpdateComponents.Count - 1;
		}
		for (int i = 0; i < num; i++)
		{
			if (m_SubUnitFollowUpdateComponents.Count == 0)
			{
				break;
			}
			if (m_SubUnitFollowUpdateNextIndex >= m_SubUnitFollowUpdateComponents.Count)
			{
				m_SubUnitFollowUpdateNextIndex = m_SubUnitFollowUpdateComponents.Count - 1;
			}
			IWorldUnitGroupSubUnitFollowUpdater worldUnitGroupSubUnitFollowUpdater = m_SubUnitFollowUpdateComponents.get_Item(m_SubUnitFollowUpdateNextIndex);
			if (worldUnitGroupSubUnitFollowUpdater == null)
			{
				m_SubUnitFollowUpdateComponents.RemoveAt(m_SubUnitFollowUpdateNextIndex);
				if (m_SubUnitFollowUpdateComponents.Count == 0)
				{
					m_SubUnitFollowUpdateNextIndex = -1;
					break;
				}
				if (m_SubUnitFollowUpdateNextIndex >= m_SubUnitFollowUpdateComponents.Count)
				{
					m_SubUnitFollowUpdateNextIndex = m_SubUnitFollowUpdateComponents.Count - 1;
				}
			}
			else
			{
				worldUnitGroupSubUnitFollowUpdater.TickFollowByWorldUnitGroupManager(deltaTime);
				m_SubUnitFollowUpdateNextIndex--;
				if (m_SubUnitFollowUpdateNextIndex < 0)
				{
					m_SubUnitFollowUpdateNextIndex = m_SubUnitFollowUpdateComponents.Count - 1;
				}
			}
		}
	}

	private void RegisterWorldUnitCreate()
	{
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitCreate, OnWorldUnitCreate);
	}

	private void DeregisterWorldUnitCreate()
	{
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitCreate, OnWorldUnitCreate);
	}

	private void OnWorldUnitCreate(EWorldObjectEvent eWorldObjectEvent, VarList varlist)
	{
		ulong worldUnitId = varlist.GetUlong(0);
		int num = varlist.GetInt(1);
		if (varlist.GetBool(2))
		{
			if (m_GroupsByMasterWorldMapId.TryGetValue(num, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					value.get_Item(i).OnMasterWorldUnitCreate(num, worldUnitId);
				}
			}
			if (m_GroupsBySubWorldMapId.TryGetValue(num, out var value2))
			{
				for (int j = 0; j < value2.Count; j++)
				{
					value2.get_Item(j).OnSubWorldUnitCreate(num, worldUnitId);
				}
			}
			return;
		}
		if (m_GroupsByMasterWorldMapId.TryGetValue(num, out var value3))
		{
			for (int k = 0; k < value3.Count; k++)
			{
				value3.get_Item(k).OnMasterWorldUnitDestroy(num, worldUnitId);
			}
		}
		if (m_GroupsBySubWorldMapId.TryGetValue(num, out var value4))
		{
			for (int l = 0; l < value4.Count; l++)
			{
				value4.get_Item(l).OnSubWorldUnitDestroy(num, worldUnitId);
			}
		}
	}

	private void RegisterWorldInstanceCreate()
	{
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldInstanceStateChange);
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitActiveStateChange, OnWorldUnitActiveStateChange);
	}

	private void DeregisterWorldInstanceCreate()
	{
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldInstanceStateChange);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitActiveStateChange, OnWorldUnitActiveStateChange);
	}

	private void OnWorldUnitActiveStateChange(EWorldObjectEvent eWorldObjectEvent, VarList varlist)
	{
		if (!varlist.GetBool(2))
		{
			OnWorldInstanceStateChange(eWorldObjectEvent, varlist);
		}
	}

	private void OnWorldInstanceStateChange(EWorldObjectEvent eWorldObjectEvent, VarList varlist)
	{
		ulong unitId = varlist.GetUlong(0);
		int num = varlist.GetInt(1);
		if (varlist.GetBool(2))
		{
			if (AzurWorld.worldUnitMgr.GetWorldUnit(unitId)?.WorldInstance == null)
			{
				return;
			}
			if (m_GroupsByMasterWorldMapId.TryGetValue(num, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					value.get_Item(i).OnMasterInstanceCreate(num);
				}
			}
			if (m_GroupsBySubWorldMapId.TryGetValue(num, out var value2))
			{
				for (int j = 0; j < value2.Count; j++)
				{
					value2.get_Item(j).OnSubInstanceCreate(num);
				}
			}
			return;
		}
		if (m_GroupsByMasterWorldMapId.TryGetValue(num, out var value3))
		{
			for (int k = 0; k < value3.Count; k++)
			{
				value3.get_Item(k).OnMasterInstanceDestroy(num);
			}
		}
		if (m_GroupsBySubWorldMapId.TryGetValue(num, out var value4))
		{
			for (int l = 0; l < value4.Count; l++)
			{
				value4.get_Item(l).OnSubInstanceDestroy(num);
			}
		}
	}

	public void OnExitMap()
	{
		ClearSubUnitFollowUpdateData();
		ClearData();
		ClearForEventGroup();
		ClearForSwitchGroup();
	}

	public void RegisterUnitGroupMaster(string groupName, int worldMapId, EWorldUnitGroupUnitType unitType, bool isPlatform = false)
	{
		if (worldMapId == 0)
		{
			return;
		}
		if (!m_WorldUnitGroups.TryGetValue(groupName, out var value))
		{
			value = ClassManager.Get<WorldUnitGroup>();
			value.Init();
			m_WorldUnitGroups.Add(groupName, value);
		}
		if (value.RegisterMasterUnit(worldMapId, unitType, isPlatform))
		{
			if (!m_GroupsByMasterWorldMapId.TryGetValue(worldMapId, out var value2))
			{
				value2 = AzurCollectionPool<List<WorldUnitGroup>, WorldUnitGroup>.Get();
				m_GroupsByMasterWorldMapId.Add(worldMapId, value2);
			}
			if (!value2.Contains(value))
			{
				value2.Add(value);
			}
		}
	}

	public void RegisterUnitGroupSub(string groupName, int worldMapId, EWorldUnitGroupUnitType unitType)
	{
		if (worldMapId == 0)
		{
			return;
		}
		if (!m_WorldUnitGroups.TryGetValue(groupName, out var value))
		{
			value = ClassManager.Get<WorldUnitGroup>();
			value.Init();
			m_WorldUnitGroups.Add(groupName, value);
		}
		if (value.RegisterSubUnit(worldMapId, unitType))
		{
			if (!m_GroupsBySubWorldMapId.TryGetValue(worldMapId, out var value2))
			{
				value2 = AzurCollectionPool<List<WorldUnitGroup>, WorldUnitGroup>.Get();
				m_GroupsBySubWorldMapId.Add(worldMapId, value2);
			}
			if (!value2.Contains(value))
			{
				value2.Add(value);
			}
		}
	}

	public void RegisterSubUnitFollowUpdate(IWorldUnitGroupSubUnitFollowUpdater component)
	{
		if (component != null && !m_SubUnitFollowUpdateComponents.Contains(component))
		{
			m_SubUnitFollowUpdateComponents.Add(component);
			if (m_SubUnitFollowUpdateNextIndex < 0)
			{
				m_SubUnitFollowUpdateNextIndex = m_SubUnitFollowUpdateComponents.Count - 1;
			}
		}
	}

	public void UnregisterSubUnitFollowUpdate(IWorldUnitGroupSubUnitFollowUpdater component)
	{
		if (component == null)
		{
			return;
		}
		int num = m_SubUnitFollowUpdateComponents.IndexOf(component);
		if (num < 0)
		{
			return;
		}
		m_SubUnitFollowUpdateComponents.RemoveAt(num);
		if (m_SubUnitFollowUpdateComponents.Count == 0)
		{
			m_SubUnitFollowUpdateNextIndex = -1;
			return;
		}
		if (num <= m_SubUnitFollowUpdateNextIndex)
		{
			m_SubUnitFollowUpdateNextIndex--;
		}
		if (m_SubUnitFollowUpdateNextIndex < 0)
		{
			m_SubUnitFollowUpdateNextIndex = m_SubUnitFollowUpdateComponents.Count - 1;
		}
		else if (m_SubUnitFollowUpdateNextIndex >= m_SubUnitFollowUpdateComponents.Count)
		{
			m_SubUnitFollowUpdateNextIndex = m_SubUnitFollowUpdateComponents.Count - 1;
		}
	}

	private void ClearSubUnitFollowUpdateData()
	{
		m_SubUnitFollowUpdateComponents.Clear();
		m_SubUnitFollowUpdateNextIndex = -1;
	}

	private void ClearData()
	{
		foreach (WorldUnitGroup value in m_WorldUnitGroups.Values)
		{
			ClassManager.Free(value);
		}
		m_WorldUnitGroups.Clear();
		foreach (List<WorldUnitGroup> value2 in m_GroupsByMasterWorldMapId.Values)
		{
			AzurCollectionPool<List<WorldUnitGroup>, WorldUnitGroup>.Release(value2);
		}
		foreach (List<WorldUnitGroup> value3 in m_GroupsBySubWorldMapId.Values)
		{
			AzurCollectionPool<List<WorldUnitGroup>, WorldUnitGroup>.Release(value3);
		}
		m_GroupsByMasterWorldMapId.Clear();
		m_GroupsBySubWorldMapId.Clear();
	}

	public void OnAllUnitGroupRegistered()
	{
		OnAllSwitchGroupRegistered();
	}

	private static bool IsWorldMapNetSyncVirtualState(int worldMapId)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return false;
		}
		return data.GetExpandParam("netSyncVirtualState") == "1";
	}

	public bool CanCreateInstance(int worldMapId)
	{
		if (worldMapId == 0)
		{
			return true;
		}
		if (!m_GroupsBySubWorldMapId.TryGetValue(worldMapId, out var value))
		{
			return true;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (!value.get_Item(i).CanCreateSubInstance(worldMapId))
			{
				return false;
			}
		}
		return true;
	}

	public bool TryGetUnitParentPlatformTransform(int worldMapId, out Transform platformTransform)
	{
		platformTransform = null;
		if (m_GroupsBySubWorldMapId.TryGetValue(worldMapId, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).TryGetPlatformTransform(out platformTransform))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool TryGetPlatformWorldUnit(int worldMapId, out WorldUnit platformWorldUnit)
	{
		platformWorldUnit = null;
		int num = 0;
		if (!m_GroupsBySubWorldMapId.TryGetValue(worldMapId, out var value))
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).IsSubUnitWithPlatform(worldMapId))
			{
				num = value.get_Item(i).PlatformUnitWorldMapId;
				break;
			}
		}
		if (num == 0)
		{
			return false;
		}
		platformWorldUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(num);
		return platformWorldUnit != null;
	}

	public void NotifyPlatformAOIChange(int platformWorldMapId)
	{
		if (platformWorldMapId == 0 || !m_GroupsByMasterWorldMapId.TryGetValue(platformWorldMapId, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			WorldUnitGroup worldUnitGroup = value.get_Item(i);
			if (worldUnitGroup.PlatformUnitWorldMapId != platformWorldMapId)
			{
				continue;
			}
			foreach (WorldUnitGroupUnitInfoBase subUnit in worldUnitGroup.SubUnits)
			{
				if (subUnit is WorldUnitGroupWorldUnitInfo)
				{
					AzurWorld.WorldMapMgr.GetWorldMapUnit(subUnit.WorldMapId)?.OnUnitGroupPlatformAOIChanged();
				}
			}
		}
	}

	public bool IsSubUnitWithPlatform(int worldMapId)
	{
		if (!m_GroupsBySubWorldMapId.TryGetValue(worldMapId, out var value))
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).IsSubUnitWithPlatform(worldMapId))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsSubUnitsPlatformInstanceCreated(int worldMapId)
	{
		if (!m_GroupsBySubWorldMapId.TryGetValue(worldMapId, out var value))
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).IsPlatformInstanceCreatedForSubUnit(worldMapId))
			{
				return true;
			}
		}
		return false;
	}

	public bool TryGetSubUnitPlatformOffsetPos(int worldMapId, out Vector3 targetPos)
	{
		targetPos = Vector3.zero;
		if (!m_GroupsBySubWorldMapId.TryGetValue(worldMapId, out var value))
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).TryGetSubUnitPlatformOffsetPos(worldMapId, out targetPos))
			{
				return true;
			}
		}
		return false;
	}

	public bool TryGetSubUnitTargetPose(int worldMapId, out Vector3 targetPos, out Quaternion targetRot)
	{
		targetPos = Vector3.zero;
		targetRot = Quaternion.identity;
		if (!m_GroupsBySubWorldMapId.TryGetValue(worldMapId, out var value))
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).TryGetSubUnitTargetPose(worldMapId, out targetPos, out targetRot))
			{
				return true;
			}
		}
		return false;
	}

	private void InitCachedPlayerPlatformTransform()
	{
		m_CachedPlayerPlatformTransform = null;
	}

	private void ClearCachedPlayerPlatformTransform()
	{
		m_CachedPlayerPlatformTransform = null;
	}

	public void RegisterPlayerPlatformTransform(Transform platformTransform)
	{
		m_CachedPlayerPlatformTransform = platformTransform;
	}

	public void UnregisterPlayerPlatformTransform(Transform platformTransform)
	{
		if (m_CachedPlayerPlatformTransform == platformTransform)
		{
			m_CachedPlayerPlatformTransform = null;
		}
	}

	public bool TryGetControllingEntityRelativeTR2Platform(out Vector3 relativePos, out Quaternion relativeRot, out Transform platformTransform)
	{
		relativePos = Vector3.zero;
		relativeRot = Quaternion.identity;
		platformTransform = null;
		if (!m_CachedPlayerPlatformTransform)
		{
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return false;
		}
		AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return false;
		}
		relativePos = m_CachedPlayerPlatformTransform.InverseTransformPoint(entity.transform.position);
		relativeRot = Quaternion.Inverse(m_CachedPlayerPlatformTransform.rotation) * entity.transform.rotation;
		platformTransform = m_CachedPlayerPlatformTransform;
		return true;
	}

	public bool TryGetWorldTR2RelativeTR(Transform platformTransform, Vector3 relativePos, Quaternion relativeRot, out Vector3 worldPos, out Quaternion worldRot)
	{
		worldPos = Vector3.zero;
		worldRot = Quaternion.identity;
		if (!platformTransform)
		{
			return false;
		}
		worldPos = platformTransform.TransformPoint(relativePos);
		worldRot = platformTransform.rotation * relativeRot;
		return true;
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("WorldUnitGroupManager.OnWorldUpdate", Macro.EWorldDegradeSlot.WorldUnitGroupManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}

	private void InitForEventGroup()
	{
	}

	private void ClearForEventGroup()
	{
		if (m_EventGroupInfos != null)
		{
			List<string> list = AzurCollectionPool<List<string>, string>.Get();
			list.Clear();
			foreach (string key in m_EventGroupInfos.Keys)
			{
				list.Add(key);
			}
			for (int i = 0; i < list.Count; i++)
			{
				RecycleWorldUnitEventGroup(list.get_Item(i));
			}
			AzurCollectionPool<List<string>, string>.Release(list);
		}
		m_EventGroupInfos.Clear();
		m_EventGroupKeyByWorldUnitId.Clear();
	}

	private void RecycleWorldUnitEventGroup(string eventGroupKey)
	{
		if (!m_EventGroupInfos.TryGetValue(eventGroupKey, out var value))
		{
			return;
		}
		foreach (ulong worldUnitId in value.WorldUnitIds)
		{
			RemoveEventGroupKeyByWorldUnitId(worldUnitId, eventGroupKey);
		}
		m_EventGroupInfos.Remove(eventGroupKey);
		ClassManager.Free(value);
	}

	private WorldUnitGroupEventGroupInfo GetOrCreateEventGroupInfo(string eventGroupKey)
	{
		if (m_EventGroupInfos.TryGetValue(eventGroupKey, out var value))
		{
			return value;
		}
		value = ClassManager.Get<WorldUnitGroupEventGroupInfo>();
		value.Init(eventGroupKey);
		m_EventGroupInfos.Add(eventGroupKey, value);
		return value;
	}

	private bool AddEventGroupKeyByWorldUnitId(ulong worldUnitId, string eventGroupKey)
	{
		if (!m_EventGroupKeyByWorldUnitId.TryGetValue(worldUnitId, out var value))
		{
			value = AzurCollectionPool<List<string>, string>.Get();
			value.Clear();
			m_EventGroupKeyByWorldUnitId.Add(worldUnitId, value);
		}
		if (value.Contains(eventGroupKey))
		{
			return false;
		}
		value.Add(eventGroupKey);
		return true;
	}

	private void RemoveEventGroupKeyByWorldUnitId(ulong worldUnitId, string eventGroupKey)
	{
		if (m_EventGroupKeyByWorldUnitId.TryGetValue(worldUnitId, out var value))
		{
			value.Remove(eventGroupKey);
			if (value.Count <= 0)
			{
				AzurCollectionPool<List<string>, string>.Release(value);
				m_EventGroupKeyByWorldUnitId.Remove(worldUnitId);
			}
		}
	}

	public void RegisterEventGroupWorldMapId(string eventGroupKey, int worldMapId)
	{
		if (!string.IsNullOrEmpty(eventGroupKey) && worldMapId > 0)
		{
			WorldUnitGroupEventGroupInfo orCreateEventGroupInfo = GetOrCreateEventGroupInfo(eventGroupKey);
			orCreateEventGroupInfo.RegisterWorldMapId(worldMapId);
			orCreateEventGroupInfo.SetMemberNetSync(worldMapId, IsWorldMapNetSyncVirtualState(worldMapId));
		}
	}

	public void RegisterEventGroupWorldUnitId(string eventGroupKey, ulong worldUnitId)
	{
		if (!string.IsNullOrEmpty(eventGroupKey) && worldUnitId != 0L)
		{
			WorldUnitGroupEventGroupInfo orCreateEventGroupInfo = GetOrCreateEventGroupInfo(eventGroupKey);
			orCreateEventGroupInfo.RegisterWorldUnitId(worldUnitId);
			orCreateEventGroupInfo.SetDynamicMemberNetSync(worldUnitId);
		}
	}

	public void RegisterEventGroup(string eventGroupKey, ulong worldUnitId)
	{
		if (string.IsNullOrEmpty(eventGroupKey) || worldUnitId == 0L)
		{
			return;
		}
		WorldUnitGroupEventGroupInfo orCreateEventGroupInfo = GetOrCreateEventGroupInfo(eventGroupKey);
		bool flag = AddEventGroupKeyByWorldUnitId(worldUnitId, eventGroupKey);
		if (!orCreateEventGroupInfo.RegisterWorldUnit(worldUnitId))
		{
			bool canRecycle = orCreateEventGroupInfo.CanRecycle;
			if (flag | canRecycle)
			{
				RemoveEventGroupKeyByWorldUnitId(worldUnitId, eventGroupKey);
			}
			if (canRecycle)
			{
				RecycleWorldUnitEventGroup(eventGroupKey);
			}
		}
	}

	public void RegisterWorldUnitOnCreateWorldUnit(string eventGroupKey, int worldMapId, ulong worldUnitId, WorldUnitEventGroupComponent worldUnitEventGroupComp)
	{
		if (string.IsNullOrEmpty(eventGroupKey) || worldUnitId == 0L)
		{
			return;
		}
		WorldUnitGroupEventGroupInfo orCreateEventGroupInfo = GetOrCreateEventGroupInfo(eventGroupKey);
		if (worldMapId > 0)
		{
			orCreateEventGroupInfo.SetMemberNetSync(worldMapId, IsWorldMapNetSyncVirtualState(worldMapId));
		}
		else
		{
			orCreateEventGroupInfo.SetDynamicMemberNetSync(worldUnitId);
		}
		bool flag = AddEventGroupKeyByWorldUnitId(worldUnitId, eventGroupKey);
		if (!orCreateEventGroupInfo.RegisterWorldUnitOnCreateWorldUnit(worldMapId, worldUnitId, worldUnitEventGroupComp))
		{
			bool canRecycle = orCreateEventGroupInfo.CanRecycle;
			if (flag | canRecycle)
			{
				RemoveEventGroupKeyByWorldUnitId(worldUnitId, eventGroupKey);
			}
			if (canRecycle)
			{
				RecycleWorldUnitEventGroup(eventGroupKey);
			}
		}
	}

	public void DeregisterEventGroup(string eventGroupKey, ulong worldUnitId)
	{
		if (string.IsNullOrEmpty(eventGroupKey) || worldUnitId == 0L)
		{
			return;
		}
		RemoveEventGroupKeyByWorldUnitId(worldUnitId, eventGroupKey);
		if (m_EventGroupInfos.TryGetValue(eventGroupKey, out var value))
		{
			value.DeregisterWorldUnit(worldUnitId);
			if (value.CanRecycle)
			{
				RecycleWorldUnitEventGroup(eventGroupKey);
			}
		}
	}

	public void TriggerEvent(ulong worldUnitId, EWorldUnitGroupEventType eventType, string eventData)
	{
		if (!m_EventGroupKeyByWorldUnitId.TryGetValue(worldUnitId, out var value))
		{
			return;
		}
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		list.Clear();
		list.AddRange(value);
		try
		{
			for (int i = 0; i < list.Count; i++)
			{
				string key = list.get_Item(i);
				if (m_EventGroupInfos.TryGetValue(key, out var value2))
				{
					value2.TriggerEvent(worldUnitId, eventType, eventData);
				}
			}
		}
		finally
		{
			AzurCollectionPool<List<string>, string>.Release(list);
		}
	}

	private void InitForSwitchGroup()
	{
	}

	private void ClearForSwitchGroup()
	{
		foreach (WorldUnitGroupSwitchGroupInfo value in m_SwitchGroupInfos.Values)
		{
			ClassManager.Free(value);
		}
		m_SwitchGroupInfos.Clear();
	}

	private WorldUnitGroupSwitchGroupInfo GetOrCreateSwitchGroupInfo(string switchGroupName)
	{
		if (m_SwitchGroupInfos.TryGetValue(switchGroupName, out var value))
		{
			return value;
		}
		value = ClassManager.Get<WorldUnitGroupSwitchGroupInfo>();
		value.Init(switchGroupName);
		m_SwitchGroupInfos.Add(switchGroupName, value);
		return value;
	}

	private void OnAllSwitchGroupRegistered()
	{
		foreach (WorldUnitGroupSwitchGroupInfo value in m_SwitchGroupInfos.Values)
		{
			value.OnAllUnitGroupRegistered();
		}
	}

	public void RegisterSwitchGroupSwitch(string switchGroupParams, int worldMapId, bool isOn = false)
	{
		if (!string.IsNullOrEmpty(switchGroupParams) && worldMapId > 0)
		{
			string[] array = switchGroupParams.Split(':');
			if (array.Length != 0)
			{
				string switchGroupName = array[0];
				WorldUnitGroupSwitchGroupInfo orCreateSwitchGroupInfo = GetOrCreateSwitchGroupInfo(switchGroupName);
				orCreateSwitchGroupInfo.RegsiterSwitch(worldMapId, isOn);
				orCreateSwitchGroupInfo.SetMemberNetSync(worldMapId, IsWorldMapNetSyncVirtualState(worldMapId));
			}
		}
	}

	public void RegisterSwitchGroupTargetWorldMapId(string switchGroupParams, int worldMapId)
	{
		if (!string.IsNullOrEmpty(switchGroupParams) && worldMapId > 0 && WorldUnitSwitchTargetConfig.TryParse(switchGroupParams, out var config))
		{
			WorldUnitGroupSwitchGroupInfo orCreateSwitchGroupInfo = GetOrCreateSwitchGroupInfo(config.SwitchGroupName);
			orCreateSwitchGroupInfo.RegisterSwitchTargetWorldMapId(worldMapId, config);
			orCreateSwitchGroupInfo.SetMemberNetSync(worldMapId, IsWorldMapNetSyncVirtualState(worldMapId));
		}
	}

	public void RegisterSwitchGroupSwitchComponent(string switchGroupName, WorldUnitSwitchGroupSwitchComponent component)
	{
		if (!string.IsNullOrEmpty(switchGroupName) && component != null && m_SwitchGroupInfos.TryGetValue(switchGroupName, out var value))
		{
			value.RegisterSwitchComponent(component);
		}
	}

	public void RegisterSwitchGroupTarget(WorldUnitSwitchGroupTargetComponent component)
	{
		string switchGroupName = component.SwitchGroupName;
		if (!string.IsNullOrEmpty(switchGroupName) && m_SwitchGroupInfos.TryGetValue(switchGroupName, out var value))
		{
			value.RegisterSwitchTarget(component.WorldMapId, component.WorldUnitId, component);
		}
	}

	public void DeregisterSwitchGroupTarget(WorldUnitSwitchGroupTargetComponent component)
	{
		if (component != null)
		{
			string switchGroupName = component.SwitchGroupName;
			if (!string.IsNullOrEmpty(switchGroupName) && m_SwitchGroupInfos.TryGetValue(switchGroupName, out var value))
			{
				value.DeregisterSwitchTarget(component.WorldUnitId);
			}
		}
	}

	public void SetSwitchState(string switchGroupName, int worldMapId, bool isOn)
	{
		if (!m_SwitchGroupInfos.TryGetValue(switchGroupName, out var value))
		{
			MJLog.LogError("[WorldUnitGroup] 设置开关组状态失败, 开关组不存在: {0}", switchGroupName, ELogModule.WorldUnitGroup);
		}
		else
		{
			value.SetSwtichState(worldMapId, isOn);
		}
	}

	public bool TryInitializeSwitchState(string switchGroupName, int worldMapId, bool isOn)
	{
		if (!m_SwitchGroupInfos.TryGetValue(switchGroupName, out var value))
		{
			MJLog.LogError("[WorldUnitGroup] 初始化开关组状态失败, 开关组不存在: {0}", switchGroupName, ELogModule.WorldUnitGroup);
			return false;
		}
		return value.TryInitializeSwitchState(worldMapId, isOn);
	}

	public void SetLockAllSwitch(string switchGroupName, bool isLocked)
	{
		if (!m_SwitchGroupInfos.TryGetValue(switchGroupName, out var value))
		{
			MJLog.LogError("[WorldUnitGroup] 设置开关组锁定状态失败, 开关组不存在: {0}", switchGroupName, ELogModule.WorldUnitGroup);
		}
		else
		{
			value.SetLockAllSwitchAfterOn(isLocked);
		}
	}

	internal void ResetSwitchGroup(string switchGroupName)
	{
		if (!m_SwitchGroupInfos.TryGetValue(switchGroupName, out var value))
		{
			MJLog.LogError("[WorldUnitGroup] 重置开关组失败, 开关组不存在: {0}", switchGroupName, ELogModule.WorldUnitGroup);
		}
		else
		{
			value.ResetSwitchGroup();
		}
	}

	public bool IsSwitchGroupAllOn(string switchGroupName)
	{
		if (!m_SwitchGroupInfos.TryGetValue(switchGroupName, out var value))
		{
			MJLog.LogError("[WorldUnitGroup] 检查开关组状态失败, 开关组不存在: {0}", switchGroupName, ELogModule.WorldUnitGroup);
			return false;
		}
		return value.IsAllSwitchOn();
	}

	public bool IsSwitchGroupAnyOn(string switchGroupName)
	{
		if (!m_SwitchGroupInfos.TryGetValue(switchGroupName, out var value))
		{
			MJLog.LogError("[WorldUnitGroup] 检查开关组状态失败, 开关组不存在: {0}", switchGroupName, ELogModule.WorldUnitGroup);
			return false;
		}
		return value.IsAnySwitchOn();
	}
}
