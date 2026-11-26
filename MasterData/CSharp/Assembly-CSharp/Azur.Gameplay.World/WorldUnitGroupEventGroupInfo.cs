using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World;

public class WorldUnitGroupEventGroupInfo : IClass
{
	private struct WorldUnitEventGroupMemberInfo(int eventCacheCapacity)
	{
		public ulong WorldUnitId = 0uL;

		public WorldUnitEventGroupComponent Component = null;

		public readonly Dictionary<EWorldUnitGroupEventType, IWorldUnitGroupEventCache> EventCaches = new Dictionary<EWorldUnitGroupEventType, IWorldUnitGroupEventCache>(eventCacheCapacity);

		public void ClearCaches()
		{
			foreach (IWorldUnitGroupEventCache value in EventCaches.Values)
			{
				ClassManager.Free(value);
			}
			EventCaches.Clear();
		}
	}

	private string m_EventGroupKey;

	private bool m_IsAllMembersNetSync;

	private HashSet<int> m_NonNetSyncMemberIds;

	private bool m_HasNonNetSyncDynamicMember;

	private readonly Dictionary<int, WorldUnitEventGroupMemberInfo> m_WorldMapMembers = new Dictionary<int, WorldUnitEventGroupMemberInfo>(4);

	private readonly Dictionary<ulong, WorldUnitEventGroupMemberInfo> m_WorldUnitMembers = new Dictionary<ulong, WorldUnitEventGroupMemberInfo>(4);

	private readonly Dictionary<ulong, WorldUnitEventGroupComponent> m_WorldUnitComps = new Dictionary<ulong, WorldUnitEventGroupComponent>(4);

	private readonly Dictionary<ulong, int> m_WorldMapIdByWorldUnitId = new Dictionary<ulong, int>(4);

	public bool IsServerDriven => m_IsAllMembersNetSync;

	public string EventGroupKey => m_EventGroupKey;

	public IReadOnlyCollection<ulong> WorldUnitIds => m_WorldUnitComps.Keys;

	public int WorldUnitCount => m_WorldUnitComps.Count;

	public bool CanRecycle
	{
		get
		{
			if (m_WorldMapMembers.Count == 0 && m_WorldUnitMembers.Count == 0)
			{
				return m_WorldUnitComps.Count == 0;
			}
			return false;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(string eventGroupKey)
	{
		m_EventGroupKey = eventGroupKey;
	}

	public void SetMemberNetSync(int worldMapId, bool needNetSync)
	{
		if (worldMapId <= 0)
		{
			return;
		}
		if (!needNetSync)
		{
			if (m_NonNetSyncMemberIds == null)
			{
				m_NonNetSyncMemberIds = new HashSet<int>();
			}
			m_NonNetSyncMemberIds.Add(worldMapId);
		}
		else
		{
			m_NonNetSyncMemberIds?.Remove(worldMapId);
		}
		RefreshAllMembersNetSync();
	}

	public void SetDynamicMemberNetSync(ulong worldUnitId)
	{
		if (worldUnitId != 0L)
		{
			m_HasNonNetSyncDynamicMember = true;
			RefreshAllMembersNetSync();
		}
	}

	private void RefreshAllMembersNetSync()
	{
		m_IsAllMembersNetSync = (m_NonNetSyncMemberIds == null || m_NonNetSyncMemberIds.Count == 0) && !m_HasNonNetSyncDynamicMember;
	}

	public void OnReset()
	{
		m_EventGroupKey = string.Empty;
		m_IsAllMembersNetSync = false;
		m_NonNetSyncMemberIds?.Clear();
		m_HasNonNetSyncDynamicMember = false;
		foreach (WorldUnitEventGroupMemberInfo value in m_WorldMapMembers.Values)
		{
			value.ClearCaches();
		}
		foreach (WorldUnitEventGroupMemberInfo value2 in m_WorldUnitMembers.Values)
		{
			value2.ClearCaches();
		}
		m_WorldMapMembers.Clear();
		m_WorldUnitMembers.Clear();
		m_WorldUnitComps.Clear();
		m_WorldMapIdByWorldUnitId.Clear();
	}

	public void RegisterWorldMapId(int worldMapId)
	{
		if (worldMapId > 0 && !m_WorldMapMembers.ContainsKey(worldMapId))
		{
			m_WorldMapMembers.Add(worldMapId, new WorldUnitEventGroupMemberInfo(1));
		}
	}

	public void RegisterWorldUnitId(ulong worldUnitId)
	{
		if (worldUnitId != 0L && !m_WorldUnitMembers.ContainsKey(worldUnitId))
		{
			m_WorldUnitMembers.Add(worldUnitId, new WorldUnitEventGroupMemberInfo(1));
		}
	}

	public bool RegisterWorldUnit(ulong worldUnitId)
	{
		if (m_WorldUnitComps.ContainsKey(worldUnitId))
		{
			return true;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (worldUnit == null)
		{
			MJLog.LogError("[WorldUnitGroup] Register WorldUnit failed, WorldUnit not found. WorldUnitId: {0}", worldUnitId, ELogModule.WorldUnitGroup);
			return false;
		}
		WorldUnitEventGroupComponent worldUnitEventGroupComponent = worldUnit.GetComponent<WorldUnitEventGroupComponent>();
		if (worldUnitEventGroupComponent == null)
		{
			worldUnitEventGroupComponent = worldUnit.AddComponent<WorldUnitEventGroupComponent>();
		}
		return RegisterWorldUnitOnCreateWorldUnit(worldUnit.WorldMapId, worldUnitId, worldUnitEventGroupComponent);
	}

	public bool RegisterWorldUnitOnCreateWorldUnit(int worldMapId, ulong worldUnitId, WorldUnitEventGroupComponent worldUnitEventGroupComp)
	{
		if (worldUnitId == 0L || worldUnitEventGroupComp == null)
		{
			return false;
		}
		if (!m_WorldUnitComps.ContainsKey(worldUnitId))
		{
			m_WorldUnitComps.Add(worldUnitId, worldUnitEventGroupComp);
		}
		if (worldMapId <= 0)
		{
			RegisterWorldUnitId(worldUnitId);
			WorldUnitEventGroupMemberInfo worldUnitEventGroupMemberInfo = m_WorldUnitMembers.get_Item(worldUnitId);
			worldUnitEventGroupMemberInfo.WorldUnitId = worldUnitId;
			worldUnitEventGroupMemberInfo.Component = worldUnitEventGroupComp;
			m_WorldUnitMembers.set_Item(worldUnitId, worldUnitEventGroupMemberInfo);
			ApplyCachedEvents(worldUnitEventGroupMemberInfo);
			return true;
		}
		RegisterWorldMapId(worldMapId);
		WorldUnitEventGroupMemberInfo worldUnitEventGroupMemberInfo2 = m_WorldMapMembers.get_Item(worldMapId);
		if (worldUnitEventGroupMemberInfo2.WorldUnitId != 0L && worldUnitEventGroupMemberInfo2.WorldUnitId != worldUnitId)
		{
			m_WorldUnitComps.Remove(worldUnitEventGroupMemberInfo2.WorldUnitId);
			m_WorldMapIdByWorldUnitId.Remove(worldUnitEventGroupMemberInfo2.WorldUnitId);
		}
		worldUnitEventGroupMemberInfo2.WorldUnitId = worldUnitId;
		worldUnitEventGroupMemberInfo2.Component = worldUnitEventGroupComp;
		m_WorldMapMembers.set_Item(worldMapId, worldUnitEventGroupMemberInfo2);
		m_WorldMapIdByWorldUnitId.set_Item(worldUnitId, worldMapId);
		ApplyCachedEvents(worldUnitEventGroupMemberInfo2);
		return true;
	}

	public void DeregisterWorldUnit(ulong worldUnitId)
	{
		m_WorldUnitComps.Remove(worldUnitId);
		WorldUnitEventGroupMemberInfo value3;
		if (!m_WorldMapIdByWorldUnitId.Remove(worldUnitId, out var value))
		{
			if (m_WorldUnitMembers.Remove(worldUnitId, out var value2))
			{
				value2.ClearCaches();
			}
		}
		else if (m_WorldMapMembers.TryGetValue(value, out value3))
		{
			value3.WorldUnitId = 0uL;
			value3.Component = null;
			m_WorldMapMembers.set_Item(value, value3);
		}
	}

	public void TriggerEvent(ulong worldUnitId, EWorldUnitGroupEventType eventType, string eventData)
	{
		if (m_IsAllMembersNetSync)
		{
			return;
		}
		List<ulong> list = AzurCollectionPool<List<ulong>, ulong>.Get();
		list.Clear();
		foreach (ulong key in m_WorldUnitComps.Keys)
		{
			if (key != worldUnitId)
			{
				list.Add(key);
			}
		}
		try
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (m_WorldUnitComps.TryGetValue(list.get_Item(i), out var value))
				{
					value.TriggerEvent(eventType, eventData);
				}
			}
		}
		finally
		{
			AzurCollectionPool<List<ulong>, ulong>.Release(list);
		}
		foreach (WorldUnitEventGroupMemberInfo value2 in m_WorldMapMembers.Values)
		{
			if (value2.Component == null)
			{
				AddCachedEvent(value2, eventType, eventData);
			}
		}
		foreach (KeyValuePair<ulong, WorldUnitEventGroupMemberInfo> worldUnitMember in m_WorldUnitMembers)
		{
			if (worldUnitMember.Key != worldUnitId && worldUnitMember.Value.Component == null)
			{
				AddCachedEvent(worldUnitMember.Value, eventType, eventData);
			}
		}
	}

	private static void AddCachedEvent(WorldUnitEventGroupMemberInfo memberInfo, EWorldUnitGroupEventType eventType, string eventData)
	{
		if (!memberInfo.EventCaches.TryGetValue(eventType, out var value))
		{
			value = CreateEventCache(eventType);
			if (value == null)
			{
				return;
			}
			memberInfo.EventCaches.Add(eventType, value);
		}
		value.AddEvent(eventData);
	}

	private static void ApplyCachedEvents(WorldUnitEventGroupMemberInfo memberInfo)
	{
		if (memberInfo.Component == null || memberInfo.EventCaches.Count == 0)
		{
			return;
		}
		List<EWorldUnitGroupEventType> list = new List<EWorldUnitGroupEventType>(memberInfo.EventCaches.Count);
		foreach (KeyValuePair<EWorldUnitGroupEventType, IWorldUnitGroupEventCache> eventCache in memberInfo.EventCaches)
		{
			if (eventCache.Value.ApplyEvent(memberInfo.Component))
			{
				list.Add(eventCache.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			EWorldUnitGroupEventType key = list.get_Item(i);
			if (memberInfo.EventCaches.Remove(key, out var value))
			{
				ClassManager.Free(value);
			}
		}
	}

	private static IWorldUnitGroupEventCache CreateEventCache(EWorldUnitGroupEventType eventType)
	{
		if (eventType == EWorldUnitGroupEventType.ModifyVirtualStateEvent)
		{
			return ClassManager.Get<WorldUnitGroupModifyVirtualStateEventCache>();
		}
		MJLog.LogError("[WorldUnitGroup] Event cache is not implemented. EventType: {0}", eventType, ELogModule.WorldUnitGroup);
		return null;
	}
}
