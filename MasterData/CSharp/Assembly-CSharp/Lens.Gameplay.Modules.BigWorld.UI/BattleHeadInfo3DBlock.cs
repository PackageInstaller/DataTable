using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BattleHeadInfo3DBlock : MonoBehaviour, IBlock
{
	public Transform head_root;

	public Canvas canvas;

	private Dictionary<int, BattleHeadInfo3DComponent> m_headInfoMap = new Dictionary<int, BattleHeadInfo3DComponent>();

	private Dictionary<int, FloatingBarManager.EPrefabType> m_headInfoPrefabTypeMap = new Dictionary<int, FloatingBarManager.EPrefabType>();

	private List<int> m_recycleEntityIds = new List<int>();

	private HashSet<int> m_hiddenHeadInfoSet = new HashSet<int>();

	private HashSet<int> m_hiddenMainScreenSpecialKiboHudSet = new HashSet<int>();

	private HashSet<int> m_pendingSpawnEntityIds = new HashSet<int>();

	public void Initialize()
	{
		if (head_root == null)
		{
			head_root = transform;
		}
		FloatingBarManager.SetHead(head_root);
	}

	public void OnStart()
	{
		canvas.worldCamera = CameraManager.mainCamera;
		FloatingBarManager.RegisterFloatingBarHandle = (Action<EFloatingBarType, EntityHandle>)Delegate.Combine(FloatingBarManager.RegisterFloatingBarHandle, new Action<EFloatingBarType, EntityHandle>(RegisterFloatingBar));
		FloatingBarManager.UnregisterFloatingBarHandle = (Action<EFloatingBarType, EntityHandle>)Delegate.Combine(FloatingBarManager.UnregisterFloatingBarHandle, new Action<EFloatingBarType, EntityHandle>(UnregisterFloatingBar));
		FloatingBarManager.SetFloatingBarVisibleHandle = (Action<int, bool>)Delegate.Combine(FloatingBarManager.SetFloatingBarVisibleHandle, new Action<int, bool>(SetHeadInfoVisible));
	}

	public void OnUpdate()
	{
	}

	public void MonoUpdate()
	{
		m_recycleEntityIds.Clear();
		foreach (KeyValuePair<int, BattleHeadInfo3DComponent> item in m_headInfoMap)
		{
			EntityHandle entity = EntityManager.GetEntity(item.Key);
			if (item.Value == null || entity == null || !entity.IsValid())
			{
				m_recycleEntityIds.Add(item.Key);
			}
			else
			{
				item.Value.MonoUpdate();
			}
		}
		for (int i = 0; i < m_recycleEntityIds.Count; i++)
		{
			int num = m_recycleEntityIds.get_Item(i);
			if (m_headInfoMap.TryGetValue(num, out var value) && value != null)
			{
				RecycleHeadInfo(num, ResolvePrefabType(num, value));
				continue;
			}
			m_headInfoMap.Remove(num);
			m_headInfoPrefabTypeMap.Remove(num);
			m_hiddenHeadInfoSet.Remove(num);
			m_hiddenMainScreenSpecialKiboHudSet.Remove(num);
		}
		m_recycleEntityIds.Clear();
	}

	public void OnReset()
	{
		ReleaseAllFloatingBars();
		m_hiddenHeadInfoSet.Clear();
		m_hiddenMainScreenSpecialKiboHudSet.Clear();
		m_pendingSpawnEntityIds.Clear();
		FloatingBarManager.RegisterFloatingBarHandle = (Action<EFloatingBarType, EntityHandle>)Delegate.Remove(FloatingBarManager.RegisterFloatingBarHandle, new Action<EFloatingBarType, EntityHandle>(RegisterFloatingBar));
		FloatingBarManager.UnregisterFloatingBarHandle = (Action<EFloatingBarType, EntityHandle>)Delegate.Remove(FloatingBarManager.UnregisterFloatingBarHandle, new Action<EFloatingBarType, EntityHandle>(UnregisterFloatingBar));
		FloatingBarManager.SetFloatingBarVisibleHandle = (Action<int, bool>)Delegate.Remove(FloatingBarManager.SetFloatingBarVisibleHandle, new Action<int, bool>(SetHeadInfoVisible));
	}

	public void Dispose()
	{
		OnReset();
	}

	public void RegisterFloatingBar(EFloatingBarType type, EntityHandle entityHandle)
	{
		Entity entity = entityHandle.entity;
		int entityId = entity.data.entityId;
		FloatingBarManager.EPrefabType prefabType = GetPrefabType(entity);
		if (m_headInfoMap.TryGetValue(entityId, out var value) && value == null)
		{
			m_headInfoMap.Remove(entityId);
			m_headInfoPrefabTypeMap.Remove(entityId);
			m_hiddenMainScreenSpecialKiboHudSet.Remove(entityId);
		}
		if (!m_headInfoMap.TryGetValue(entityId, out var value2))
		{
			m_pendingSpawnEntityIds.Add(entityId);
			FloatingBarManager.GetBattleHead(prefabType, (BattleHeadInfo3DComponent head) =>
			{
				if (!(head == null))
				{
					if (!m_pendingSpawnEntityIds.Remove(entityId))
					{
						FloatingBarManager.RecycleBattleHead(head, prefabType);
					}
					else
					{
						EntityHandle entity2 = EntityManager.GetEntity(entityId);
						if (entity2 == null || !entity2.IsValid() || (entity2.GetData<AliveData>().aliveState != EEntityAliveState.Alive && entity2.GetData<AliveData>().aliveState != EEntityAliveState.Reborn))
						{
							FloatingBarManager.RecycleBattleHead(head, prefabType);
						}
						else
						{
							SetupBar(head, entityHandle);
							m_headInfoMap.set_Item(entityId, head);
							m_headInfoPrefabTypeMap.set_Item(entityId, prefabType);
							if (m_hiddenHeadInfoSet.Contains(entityId) && head.gameObject != null)
							{
								head.gameObject.SetActive(value: false);
							}
						}
					}
				}
			});
		}
		else
		{
			value2.Release();
			SetupBar(value2, entityHandle);
			m_headInfoMap.set_Item(entityId, value2);
			m_headInfoPrefabTypeMap.set_Item(entityId, prefabType);
			if (m_hiddenHeadInfoSet.Contains(entityId) && value2.gameObject != null)
			{
				value2.gameObject.SetActive(value: false);
			}
		}
	}

	private void SetupBar(BattleHeadInfo3DComponent bar, EntityHandle entityHandle)
	{
		bar.SetEntity(entityHandle);
		int valueOrDefault = (entityHandle?.entity?.data?.entityId).GetValueOrDefault();
		if (valueOrDefault != 0 && m_hiddenMainScreenSpecialKiboHudSet.Contains(valueOrDefault))
		{
			bar.SetMainScreenSpecialHudVisible(visible: false);
		}
		bar.Init(null);
	}

	public void UnregisterFloatingBar(EFloatingBarType type, EntityHandle entityHandle)
	{
		int entityId = entityHandle.entity.data.entityId;
		m_pendingSpawnEntityIds.Remove(entityId);
		m_hiddenMainScreenSpecialKiboHudSet.Remove(entityId);
		if (m_headInfoMap.TryGetValue(entityId, out var value))
		{
			FloatingBarManager.EPrefabType type2 = ResolvePrefabType(entityId, value);
			m_headInfoMap.Remove(entityId);
			m_headInfoPrefabTypeMap.Remove(entityId);
			m_hiddenHeadInfoSet.Remove(entityId);
			if (value != null)
			{
				FloatingBarManager.RecycleBattleHead(value, type2);
			}
		}
	}

	public void ReleaseFloatingBars(FloatingBarManager.EPrefabType prefabType)
	{
		m_recycleEntityIds.Clear();
		foreach (KeyValuePair<int, BattleHeadInfo3DComponent> item in m_headInfoMap)
		{
			if (ResolvePrefabType(item.Key, item.Value) == prefabType)
			{
				m_recycleEntityIds.Add(item.Key);
			}
		}
		for (int i = 0; i < m_recycleEntityIds.Count; i++)
		{
			RecycleHeadInfo(m_recycleEntityIds.get_Item(i), prefabType);
		}
		m_recycleEntityIds.Clear();
	}

	public void ReleaseAllFloatingBars()
	{
		m_recycleEntityIds.Clear();
		m_recycleEntityIds.AddRange(m_headInfoMap.Keys);
		for (int i = 0; i < m_recycleEntityIds.Count; i++)
		{
			int num = m_recycleEntityIds.get_Item(i);
			if (m_headInfoMap.TryGetValue(num, out var value))
			{
				RecycleHeadInfo(num, ResolvePrefabType(num, value));
			}
		}
		m_recycleEntityIds.Clear();
		m_headInfoPrefabTypeMap.Clear();
	}

	private void RecycleHeadInfo(int entityId, FloatingBarManager.EPrefabType prefabType)
	{
		if (m_headInfoMap.TryGetValue(entityId, out var value))
		{
			m_headInfoMap.Remove(entityId);
			m_headInfoPrefabTypeMap.Remove(entityId);
			m_hiddenHeadInfoSet.Remove(entityId);
			m_hiddenMainScreenSpecialKiboHudSet.Remove(entityId);
			if (value != null)
			{
				FloatingBarManager.RecycleBattleHead(value, prefabType);
			}
		}
	}

	private FloatingBarManager.EPrefabType ResolvePrefabType(int entityId, BattleHeadInfo3DComponent bar)
	{
		if (m_headInfoPrefabTypeMap.TryGetValue(entityId, out var value))
		{
			return value;
		}
		Entity entity = EntityManager.GetEntity(entityId)?.entity;
		if (entity?.data != null)
		{
			return GetPrefabType(entity);
		}
		if (bar != null && bar.GetComponentInChildren<KiBoVersusRestrainComponent3D>(includeInactive: true) != null)
		{
			return FloatingBarManager.EPrefabType.HEAD_INFO_BAR_KIBO;
		}
		return FloatingBarManager.EPrefabType.HEAD_INFO_BAR_NORMAL;
	}

	private static FloatingBarManager.EPrefabType GetPrefabType(Entity unit)
	{
		if (unit.data.entityType == EEntityType.KiBo || unit.data.entityType == EEntityType.KiBoMonster || unit.data.entityType == EEntityType.DefenseTower || unit.data.entityType == EEntityType.BaseTower)
		{
			return FloatingBarManager.EPrefabType.HEAD_INFO_BAR_KIBO;
		}
		bool flag = unit is MonsterEntity monsterEntity && monsterEntity.data.monsterType == EMonsterType.Elite;
		if (unit is PetEntity petEntity)
		{
			flag = petEntity.data.EnemyType == 1;
		}
		if (!flag)
		{
			return FloatingBarManager.EPrefabType.HEAD_INFO_BAR_NORMAL;
		}
		return FloatingBarManager.EPrefabType.HEAD_INFO_BAR_ELITE;
	}

	public void SetHeadInfoVisible(int entityId, bool visible)
	{
		if (visible)
		{
			m_hiddenHeadInfoSet.Remove(entityId);
		}
		else
		{
			m_hiddenHeadInfoSet.Add(entityId);
		}
		if (m_headInfoMap.TryGetValue(entityId, out var value) && value != null && value.gameObject != null)
		{
			value.gameObject.SetActive(visible);
		}
	}

	public void SetMainScreenSpecialKiboHudVisible(int entityId, bool visible)
	{
		if (entityId != 0)
		{
			if (visible)
			{
				m_hiddenMainScreenSpecialKiboHudSet.Remove(entityId);
			}
			else
			{
				m_hiddenMainScreenSpecialKiboHudSet.Add(entityId);
			}
			if (m_headInfoMap.TryGetValue(entityId, out var value) && value != null)
			{
				value.SetMainScreenSpecialHudVisible(visible);
			}
		}
	}
}
