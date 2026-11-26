using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldAbility.Ecology;

public class KiboFollowManager : BasePlay
{
	private const string DefaultSlotAssetPath = "Config/World/KiboSpecialReaction/Follow/KiboFollowSlot.asset";

	private KiboFollowSlot m_DefaultSlotConfig;

	private AssetOperation m_DefaultSlotOperation;

	private bool m_IsLoading;

	private bool m_Disposed;

	private Dictionary<int, int> m_SlotIndexToEntityIdMap = new Dictionary<int, int>();

	private Dictionary<int, int> m_EntityIdToSlotIndexMap = new Dictionary<int, int>();

	private HashSet<int> m_PendingFollowerEntityIds = new HashSet<int>();

	protected override void OnCreate()
	{
		m_Disposed = false;
		RegisterCallbacksAndListeners();
	}

	protected override void OnDispose()
	{
		m_Disposed = true;
		UnregisterCallbacksAndListeners();
		m_SlotIndexToEntityIdMap.Clear();
		m_EntityIdToSlotIndexMap.Clear();
		m_PendingFollowerEntityIds.Clear();
		if (m_DefaultSlotOperation.IsValid)
		{
			m_DefaultSlotOperation.Dispose();
		}
		m_DefaultSlotOperation = default;
		m_DefaultSlotConfig = null;
		m_IsLoading = false;
	}

	private KiboFollowSlot GetSlotConfig()
	{
		if (m_Disposed)
		{
			return null;
		}
		if (m_DefaultSlotConfig == null && !m_IsLoading)
		{
			m_IsLoading = true;
			m_DefaultSlotOperation = AssetManager.Instance.LoadAssetAsync<KiboFollowSlot>("Config/World/KiboSpecialReaction/Follow/KiboFollowSlot.asset", EAssetOperationModule.World, OnSlotConfigLoaded, AssetLoadPriority.GetPriority("World_Kibo_Follow"));
		}
		return m_DefaultSlotConfig;
	}

	private void OnSlotConfigLoaded(AssetOperation op)
	{
		if (m_Disposed)
		{
			op.Dispose(0f);
			return;
		}
		KiboFollowSlot asset = op.GetAsset<KiboFollowSlot>();
		if (asset == null)
		{
			MJLog.LogError("奇波跟随：点阵配置加载失败 {0}", "Config/World/KiboSpecialReaction/Follow/KiboFollowSlot.asset", ELogModule.World);
			op.Dispose(0f);
			m_DefaultSlotOperation = default;
			m_IsLoading = false;
		}
		else
		{
			m_DefaultSlotConfig = asset;
			m_IsLoading = false;
		}
	}

	public bool CheckCanAddFollower()
	{
		return GetRemainingFollowerCapacity() > 0;
	}

	public bool TryReserveFollowerSlot(int entityId)
	{
		if (m_Disposed)
		{
			return false;
		}
		if (m_EntityIdToSlotIndexMap.ContainsKey(entityId) || m_PendingFollowerEntityIds.Contains(entityId))
		{
			return true;
		}
		if (GetRemainingFollowerCapacity() <= 0)
		{
			return false;
		}
		AddPendingFollower(entityId);
		return true;
	}

	private int GetRemainingFollowerCapacity()
	{
		KiboFollowSlot slotConfig = GetSlotConfig();
		if (slotConfig == null)
		{
			return 0;
		}
		int num = slotConfig.slots.Count - m_EntityIdToSlotIndexMap.Count - m_PendingFollowerEntityIds.Count;
		if (num >= 0)
		{
			return num;
		}
		return 0;
	}

	private void AddPendingFollower(int entityId)
	{
		m_PendingFollowerEntityIds.Add(entityId);
	}

	public void RemovePendingFollower(int entityId)
	{
		m_PendingFollowerEntityIds.Remove(entityId);
	}

	public bool KiboEnterFollowSlot(int entityId)
	{
		RemovePendingFollower(entityId);
		if (m_EntityIdToSlotIndexMap.ContainsKey(entityId))
		{
			return true;
		}
		KiboFollowSlot slotConfig = GetSlotConfig();
		if (slotConfig == null)
		{
			MJLog.LogError("奇波跟随：点阵还未加载，无法获取Slot配置", ELogModule.World);
			return false;
		}
		int count = slotConfig.slots.Count;
		for (int i = 0; i < count; i++)
		{
			if (!m_SlotIndexToEntityIdMap.ContainsKey(i))
			{
				m_SlotIndexToEntityIdMap.Add(i, entityId);
				m_EntityIdToSlotIndexMap.Add(entityId, i);
				return true;
			}
		}
		MJLog.LogError("奇波跟随：Entity-{0}，slot已满，试图加入失败", entityId, ELogModule.World);
		return false;
	}

	public bool KiboLeaveFollowSlot(int entityId)
	{
		RemovePendingFollower(entityId);
		if (!m_EntityIdToSlotIndexMap.TryGetValue(entityId, out var value))
		{
			return true;
		}
		m_EntityIdToSlotIndexMap.Remove(entityId);
		m_SlotIndexToEntityIdMap.Remove(value);
		return true;
	}

	public bool GetKiboFollowPos(int entityId, out Vector3 pos)
	{
		if (!m_EntityIdToSlotIndexMap.TryGetValue(entityId, out var value))
		{
			MJLog.LogError("奇波跟随：Entity-{0}未在跟随队伍中，无法获取跟随目标点", entityId, ELogModule.World);
			pos = default;
			return false;
		}
		return TryGetSlotWorldPos(value, out pos);
	}

	public void RegisterCallbacksAndListeners()
	{
		EntityManager.AddEntityOnRemoveHandler(OnBindedEntityFreed);
		EntityManager.AddOnEntityDeadHandler(OnBindedEntityFreed);
		EntityManager.AddOnEntityDyingHandler(OnBindedEntityFreed);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.MonsterSceneStateChange, OnMonsterSceneStateChange);
	}

	public void UnregisterCallbacksAndListeners()
	{
		EntityManager.RemoveEntityOnRemoveHandler(OnBindedEntityFreed);
		EntityManager.RemoveOnEntityDeadHandler(OnBindedEntityFreed);
		EntityManager.RemoveOnEntityDyingHandler(OnBindedEntityFreed);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.MonsterSceneStateChange, OnMonsterSceneStateChange);
	}

	private void OnBindedEntityFreed(EntityHandle entityHandle)
	{
		int entityId = entityHandle.entity.data.entityId;
		KiboLeaveFollowSlot(entityId);
	}

	private void OnMonsterSceneStateChange(EWorldEvent evt, VarList ed)
	{
		int entityId = ed.GetInt(0);
		if (ed.GetInt(1) == 1)
		{
			KiboLeaveFollowSlot(entityId);
		}
	}

	public bool TryGetSlotWorldPos(int index, out Vector3 pos)
	{
		KiboFollowSlot slotConfig = GetSlotConfig();
		if (slotConfig == null)
		{
			MJLog.LogError("奇波跟随：点阵还未加载，无法获取Slot位置", ELogModule.World);
			pos = default;
			return false;
		}
		if (index < 0 || index >= slotConfig.slots.Count)
		{
			MJLog.LogError("奇波跟随：下标{0}不合法，无法获取Slot位置", index, ELogModule.World);
			pos = default;
			return false;
		}
		Vector2 vector = slotConfig.slots.get_Item(index);
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			MJLog.LogError("奇波跟随：找不到跟随玩家，无法获取跟随目标点", ELogModule.World);
			pos = default;
			return false;
		}
		RelativeTransform relativeTransform = controllingEntity.entity?.transform;
		if (relativeTransform == null)
		{
			MJLog.LogError("奇波跟随：找不到跟随玩家transform，无法获取跟随目标点", ELogModule.World);
			pos = default;
			return false;
		}
		Vector3 position = relativeTransform.position;
		Vector3 vector2 = relativeTransform.rotation * new Vector3(vector.x, 0f, vector.y);
		vector2.y = 0f;
		pos = position + vector2;
		return true;
	}

	public bool TryGetSlotWorldPosList(List<Vector3> posList)
	{
		posList.Clear();
		KiboFollowSlot slotConfig = GetSlotConfig();
		if (slotConfig == null)
		{
			MJLog.LogError("奇波跟随：点阵还未加载，无法获取Slot位置", ELogModule.World);
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			MJLog.LogError("奇波跟随：找不到跟随玩家，无法获取跟随目标点", ELogModule.World);
			return false;
		}
		RelativeTransform relativeTransform = controllingEntity.entity?.transform;
		if (relativeTransform == null)
		{
			MJLog.LogError("奇波跟随：找不到跟随玩家transform，无法获取跟随目标点", ELogModule.World);
			return false;
		}
		Vector3 position = relativeTransform.position;
		Quaternion rotation = relativeTransform.rotation;
		for (int i = 0; i < slotConfig.slots.Count; i++)
		{
			Vector2 vector = slotConfig.slots.get_Item(i);
			Vector3 vector2 = rotation * new Vector3(vector.x, 0f, vector.y);
			vector2.y = 0f;
			posList.Add(position + vector2);
		}
		return true;
	}
}
