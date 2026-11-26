using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.PlayerModule;

public class MountEntityProvider
{
	private class PreloadMountInfo
	{
		public int entityId;

		public EntityCreateStatus createStatus;

		public Action<MountEntity> pendingCallback;
	}

	private readonly PlayerUnitMount m_MountData;

	private readonly Func<int> m_GetHeroEntityId;

	private readonly Func<PlayerEntity> m_GetPlayerEntity;

	private readonly Dictionary<EMountPreloadSlot, ulong> m_SlotToMountId = new Dictionary<EMountPreloadSlot, ulong>();

	private readonly Dictionary<ulong, PreloadMountInfo> m_MountPreloadInfos = new Dictionary<ulong, PreloadMountInfo>();

	public MountEntityProvider(PlayerUnitMount mountData, Func<int> getHeroEntityId, Func<PlayerEntity> getPlayerEntity)
	{
		m_MountData = mountData;
		m_GetHeroEntityId = getHeroEntityId;
		m_GetPlayerEntity = getPlayerEntity;
	}

	public void PreloadMount(EMountPreloadSlot slot, ulong mountId, Action<MountEntity> callback = null)
	{
		if (!MountUtil.CheckSlotCanPreload(slot) || mountId == 0L)
		{
			callback?.Invoke(null);
			return;
		}
		if (m_SlotToMountId.TryGetValue(slot, out var value))
		{
			if (value == mountId)
			{
				if (callback != null)
				{
					RegisterPendingCallback(mountId, callback);
				}
				return;
			}
			m_SlotToMountId.Remove(slot);
			if (!IsMountReferencedByAnySlot(value) && !IsPreloadedMountBeingRidden(value))
			{
				DestroyPreloadedMount(value, slot);
			}
		}
		m_SlotToMountId.set_Item(slot, mountId);
		if (m_MountPreloadInfos.ContainsKey(mountId))
		{
			if (callback != null)
			{
				RegisterPendingCallback(mountId, callback);
			}
		}
		else
		{
			StartPreloadMount(mountId, slot, callback);
		}
	}

	public void GetOrLoadMount(PlayerUnitMount mountData, int heroEntityId, Vector3 position, Quaternion rotation, bool isForceUp, Action<MountEntity> onReady)
	{
		ulong mountGuid = mountData.mountGuid;
		int mountConfigId = mountData.mountConfigId;
		WorldMapPlayerMountStatusType mountStatus = mountData.mountStatus;
		bool flag = MountUtil.IsServerMountGuid(mountGuid);
		if (flag)
		{
			MountEntity validPreloadedMount = GetValidPreloadedMount(mountGuid);
			if (validPreloadedMount != null)
			{
				ActivatePreloadedEntity(validPreloadedMount, heroEntityId, position, rotation);
				onReady?.Invoke(validPreloadedMount);
				return;
			}
		}
		if (flag && MountUtil.CheckSlotCanPreload(EMountPreloadSlot.Default))
		{
			PreloadMount(EMountPreloadSlot.Default, mountGuid, (MountEntity mountEntity) =>
			{
				if (mountEntity != null)
				{
					ActivatePreloadedEntity(mountEntity, heroEntityId, position, rotation);
				}
				onReady?.Invoke(mountEntity);
			});
		}
		else if (flag)
		{
			EntityManager.CreateMountData createData = MountFactory.CreateDataByGuid(heroEntityId, mountGuid, position, rotation, mountStatus);
			createData.isForce = isForceUp;
			CreateMountEntityInternal(createData, onReady);
		}
		else if (mountConfigId != 0)
		{
			int petType = (int)((mountData.petCreateType != EPetCreateType.None) ? mountData.petCreateType : EPetCreateType.BigWorld);
			EntityManager.CreateMountData createData2 = MountFactory.CreateDataByConfigId(heroEntityId, mountConfigId, position, rotation, mountStatus, petType);
			createData2.isForce = isForceUp;
			CreateMountEntityInternal(createData2, onReady);
		}
		else
		{
			onReady?.Invoke(null);
		}
	}

	public void ActivatePreloadedEntity(MountEntity mountEntity, int heroEntityId, Vector3 position, Quaternion rotation)
	{
		AzurWorld.positionMgr.OnEntityCreateSeed(mountEntity.data.entityId, position, rotation);
		ResetMountCameraFade(mountEntity);
		mountEntity.SetPosition(position);
		mountEntity.SetRotation(rotation);
		mountEntity.SetActive(active: true, EntityVisibleData.EEntityVisibleSourceType.PreloadMount);
		mountEntity.SetHeroEntity(EntityManager.GetHero(heroEntityId));
		mountEntity.data.isPreloadMount = false;
	}

	public void CreateMountEntityRaw(ulong mountGuid, int heroEntityId, Vector3 position, Quaternion rotation, WorldMapPlayerMountStatusType mountStatus, bool isForceUp, Action<MountEntity> onReady)
	{
		EntityManager.CreateMountData data = MountFactory.CreateDataByGuid(heroEntityId, mountGuid, position, rotation, mountStatus);
		data.isForce = isForceUp;
		EntityManager.CreateMountEntity(data, (EntityHandle mountEntityHandle) =>
		{
			MountEntity entity = mountEntityHandle.GetEntity<MountEntity>();
			RefreshMountAttributes(entity);
			onReady?.Invoke(entity);
		});
	}

	public bool ReloadPreloadedMount(ulong mountId)
	{
		if (mountId == 0L || !m_MountPreloadInfos.ContainsKey(mountId))
		{
			return false;
		}
		List<EMountPreloadSlot> value;
		using (CollectionPool<List<EMountPreloadSlot>, EMountPreloadSlot>.Get(out value))
		{
			foreach (KeyValuePair<EMountPreloadSlot, ulong> item in m_SlotToMountId)
			{
				if (item.Value == mountId)
				{
					value.Add(item.Key);
				}
			}
			if (value.Count == 0)
			{
				return false;
			}
			foreach (EMountPreloadSlot item2 in value)
			{
				m_SlotToMountId.Remove(item2);
			}
			DestroyPreloadedMount(mountId, value.get_Item(0));
			foreach (EMountPreloadSlot item3 in value)
			{
				PreloadMount(item3, mountId);
			}
			return true;
		}
	}

	public MountEntity GetPreloadedMount(ulong mountId)
	{
		if (!m_MountPreloadInfos.TryGetValue(mountId, out var value))
		{
			return null;
		}
		if (value.createStatus != EntityCreateStatus.Completed || value.entityId == 0)
		{
			return null;
		}
		EntityHandle entity = EntityManager.GetEntity(value.entityId);
		if (entity == null || !entity.IsValid())
		{
			return null;
		}
		return entity.GetEntity<MountEntity>();
	}

	public MountEntity GetValidPreloadedMount(ulong mountId)
	{
		MountEntity preloadedMount = GetPreloadedMount(mountId);
		if (preloadedMount != null && IsMountModelStale(preloadedMount))
		{
			TryRemovePreloadMountByEntityId(preloadedMount.data.entityId, keepEntity: false);
			return null;
		}
		return preloadedMount;
	}

	private bool IsMountModelStale(MountEntity mount)
	{
		if (mount?.data == null || mount.data.UUID == 0L)
		{
			return false;
		}
		Lens.Gameplay.UI.PetData petItem = AzurWorld.petMgr.GetPetItem(mount.data.UUID);
		if (petItem == null || petItem.configId == 0)
		{
			return false;
		}
		return mount.data.configId != petItem.configId;
	}

	public bool IsPreloadedEntity(int entityId)
	{
		if (entityId == 0)
		{
			return false;
		}
		foreach (PreloadMountInfo value in m_MountPreloadInfos.Values)
		{
			if (value.entityId == entityId)
			{
				return true;
			}
		}
		return false;
	}

	public EMountPreloadSlot? GetSlotByMountId(ulong mountId)
	{
		foreach (KeyValuePair<EMountPreloadSlot, ulong> item in m_SlotToMountId)
		{
			if (item.Value == mountId)
			{
				return item.Key;
			}
		}
		return null;
	}

	public void ClearAllPreloadedMounts()
	{
		foreach (KeyValuePair<EMountPreloadSlot, ulong> item in m_SlotToMountId)
		{
			DestroyPreloadedMount(item.Value, item.Key);
		}
		foreach (ulong item2 in new List<ulong>(m_MountPreloadInfos.Keys))
		{
			MJLog.LogError("[坐骑预加载][存在多余预加载坐骑 mountId:{0}]", item2, ELogModule.PlayerUnit);
			DestroyPreloadedMount(item2, EMountPreloadSlot.Default);
		}
		m_SlotToMountId.Clear();
	}

	public void ClearOrResetMount(ulong mountGuid, bool castSkill = false)
	{
		if (mountGuid != 0L && IsMountReferencedByAnySlot(mountGuid))
		{
			ResetPreloadMount(castSkill);
		}
		else
		{
			ClearMountEntity(castSkill);
		}
	}

	public void ClearMountEntity(bool castSkill = false)
	{
		if (m_MountData.mountEntityId != 0)
		{
			if (!TryRemovePreloadMountByEntityId(m_MountData.mountEntityId, castSkill) && !castSkill)
			{
				RemoveMount(m_MountData.mountEntityId);
			}
			m_MountData.mountEntityId = 0;
			m_MountData.riderEntityId = 0;
			AzurWorld.positionMgr.Invalidate(EPosLedgerSource.Mount);
			LuaShitManager.L_PlayerStore.DoAction("call", "refreshMountStatus", t2: false);
		}
		if (m_MountData.mountGuid != 0L || m_MountData.mountConfigId != 0)
		{
			m_MountData.mountEntityCreateStatus = EntityCreateStatus.Waiting;
		}
		else
		{
			m_MountData.mountEntityCreateStatus = EntityCreateStatus.Completed;
		}
	}

	private void ResetPreloadMount(bool castSkill = false)
	{
		if (m_MountData.mountEntityId != 0)
		{
			MountEntity mountEntity = GetCurrentMountEntity();
			if (mountEntity?.data == null)
			{
				mountEntity = EntityManager.GetMount(m_MountData.mountEntityId)?.GetEntity<MountEntity>();
			}
			m_MountData.riderEntityId = 0;
			if (mountEntity?.data != null)
			{
				mountEntity.data.isPreloadMount = true;
				mountEntity.SetHeroEntity(null);
				ResetMountCameraFade(mountEntity);
			}
			if (!castSkill)
			{
				HidePreloadMount(mountEntity);
				AzurWorld.playerMgr.Dispatch(EPlayerEvent.EPlayerOwnedEntityToClear, VarList.Get() < m_MountData.mountEntityId);
				m_MountData.mountEntityId = 0;
				AzurWorld.positionMgr.Invalidate(EPosLedgerSource.Mount);
				LuaShitManager.L_PlayerStore.DoAction("call", "refreshMountStatus", t2: false);
			}
		}
	}

	public void ClearOrHideMount(int entityId)
	{
		MountEntity mountEntity = EntityManager.GetMount(entityId)?.GetEntity<MountEntity>();
		ulong valueOrDefault = (mountEntity?.data?.UUID).GetValueOrDefault();
		if (mountEntity != null && valueOrDefault != 0L && IsMountReferencedByAnySlot(valueOrDefault))
		{
			HidePreloadMount(mountEntity);
			AzurWorld.playerMgr.Dispatch(EPlayerEvent.EPlayerOwnedEntityToClear, VarList.Get() < entityId);
			if (m_MountData.mountEntityId == entityId)
			{
				m_MountData.mountEntityId = 0;
			}
			AzurWorld.positionMgr.Invalidate(EPosLedgerSource.Mount);
		}
		else
		{
			RemoveMount(entityId);
			AzurWorld.positionMgr.Invalidate(EPosLedgerSource.Mount);
		}
	}

	private void HidePreloadMount(MountEntity mount)
	{
		if (mount?.data != null)
		{
			mount.SetActive(active: false, EntityVisibleData.EEntityVisibleSourceType.PreloadMount);
			mount.Transmit(ETransmitType.FreeAllElement, null);
		}
	}

	private void RemoveMount(int mountEntityId)
	{
		LuaShitManager.GetTable("L_PlayerManager").DoAction("disposeCsEntityEnd", mountEntityId);
		AzurWorld.playerMgr.Dispatch(EPlayerEvent.EPlayerOwnedEntityToClear, VarList.Get() < mountEntityId);
		if (m_MountData.mountEntityId == mountEntityId)
		{
			m_MountData.mountEntityId = 0;
		}
		EntityManager.RemoveEntityWithEntityId(mountEntityId);
	}

	private bool TryRemovePreloadMountByEntityId(int entityId, bool keepEntity)
	{
		if (entityId == 0)
		{
			return false;
		}
		ulong num = 0uL;
		foreach (KeyValuePair<ulong, PreloadMountInfo> mountPreloadInfo in m_MountPreloadInfos)
		{
			if (mountPreloadInfo.Value.entityId == entityId)
			{
				num = mountPreloadInfo.Key;
				break;
			}
		}
		if (num == 0L)
		{
			return false;
		}
		RemoveSlotByMountId(num);
		m_MountPreloadInfos.Remove(num);
		if (!keepEntity)
		{
			RemoveMount(entityId);
		}
		return true;
	}

	private MountEntity GetCurrentMountEntity()
	{
		if (m_MountData.mountEntityId != 0 && m_MountData.mountEntityCreateStatus == EntityCreateStatus.Completed)
		{
			EntityHandle entity = EntityManager.GetEntity(m_MountData.mountEntityId);
			if (entity != null && entity.IsValid())
			{
				return entity.GetEntity<MountEntity>();
			}
		}
		return null;
	}

	private bool IsMountReferencedByAnySlot(ulong mountId)
	{
		return GetSlotByMountId(mountId).HasValue;
	}

	private bool IsPreloadedMountBeingRidden(ulong mountId)
	{
		if (!m_MountPreloadInfos.TryGetValue(mountId, out var value))
		{
			return false;
		}
		if (value.entityId != 0)
		{
			return value.entityId == m_MountData.mountEntityId;
		}
		return false;
	}

	private static void RefreshMountAttributes(MountEntity mount)
	{
		if (mount?.data != null && MountUtil.IsServerMountGuid(mount.data.UUID) && mount.data.mountType == EMountType.Kibo)
		{
			Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(mount.data.UUID);
			if (pet != null && pet.attrDict.Count != 0)
			{
				EntityServerDataSyncUtility.SyncAttrDatas(mount.data.entityId, pet.attrInfoCollection.ToList());
				EntityServerDataSyncUtility.SyncServerSkillLevel(mount.data.entityId, pet.skillDic);
			}
		}
	}

	private static void ResetMountCameraFade(MountEntity mount)
	{
		if (mount?.data != null)
		{
			mount.avatarBehaviour?.renderBev.ApplyFade(1f, ERenderLayer.Camera);
			GenericFloatTransmitArgs genericFloatTransmitArgs = ClassManager.Get<GenericFloatTransmitArgs>();
			genericFloatTransmitArgs.value = 1f;
			mount.Transmit(ETransmitType.ChangeWeaponFade, genericFloatTransmitArgs);
			genericFloatTransmitArgs.Free();
		}
	}

	private void RegisterPendingCallback(ulong mountId, Action<MountEntity> callback)
	{
		if (!m_MountPreloadInfos.TryGetValue(mountId, out var value))
		{
			return;
		}
		if (value.createStatus == EntityCreateStatus.Completed)
		{
			MountEntity preloadedMount = GetPreloadedMount(mountId);
			callback(preloadedMount);
		}
		else if (value.createStatus == EntityCreateStatus.Generating)
		{
			Action<MountEntity> prev = value.pendingCallback;
			value.pendingCallback = ((prev == null) ? callback : ((Action<MountEntity>)((MountEntity entity) =>
			{
				prev(entity);
				callback(entity);
			})));
		}
	}

	private void StartPreloadMount(ulong mountId, EMountPreloadSlot slot, Action<MountEntity> callback)
	{
		PreloadMountInfo info = new PreloadMountInfo
		{
			createStatus = EntityCreateStatus.Generating,
			pendingCallback = callback
		};
		m_MountPreloadInfos.set_Item(mountId, info);
		EntityManager.CreateMountData data = MountFactory.CreateDataByGuid(m_GetHeroEntityId(), mountId, Vector3.zero, Quaternion.identity, m_MountData.mountStatus, isPreload: true);
		info.entityId = EntityManager.CreateMountEntity(data, (EntityHandle mountEntityHandle) =>
		{
			if (m_MountPreloadInfos.TryGetValue(mountId, out var value) && value == info)
			{
				MountEntity entity = mountEntityHandle.GetEntity<MountEntity>();
				if (entity == null)
				{
					info.createStatus = EntityCreateStatus.Completed;
					info.entityId = 0;
					Action<MountEntity> pendingCallback = info.pendingCallback;
					info.pendingCallback = null;
					m_MountPreloadInfos.Remove(mountId);
					pendingCallback?.Invoke(null);
				}
				else
				{
					RefreshMountAttributes(entity);
					entity.SetHeroEntity(null);
					ResetMountCameraFade(entity);
					entity.SetActive(active: false, EntityVisibleData.EEntityVisibleSourceType.PreloadMount);
					PlayerEntity playerEntity = m_GetPlayerEntity();
					entity.data.SetPlayerId(playerEntity.data.entityId);
					info.entityId = entity.data.entityId;
					info.createStatus = EntityCreateStatus.Completed;
					Action<MountEntity> pendingCallback2 = info.pendingCallback;
					info.pendingCallback = null;
					pendingCallback2?.Invoke(entity);
				}
			}
		});
	}

	private void CreateMountEntityInternal(EntityManager.CreateMountData createData, Action<MountEntity> onReady)
	{
		m_MountData.mountEntityCreateStatus = EntityCreateStatus.Generating;
		m_MountData.mountEntityId = EntityManager.CreateMountEntity(createData, (EntityHandle mountEntityHandle) =>
		{
			MountEntity entity = mountEntityHandle.GetEntity<MountEntity>();
			RefreshMountAttributes(entity);
			m_MountData.mountEntityId = entity.data.entityId;
			m_GetPlayerEntity().AddMount(mountEntityHandle);
			onReady?.Invoke(entity);
		});
		if (m_MountData.mountEntityId != 0)
		{
			AzurWorld.positionMgr.OnEntityCreateSeed(m_MountData.mountEntityId, createData.position, createData.rotation);
		}
	}

	private void RemoveSlotByMountId(ulong mountId)
	{
		List<EMountPreloadSlot> value;
		using (CollectionPool<List<EMountPreloadSlot>, EMountPreloadSlot>.Get(out value))
		{
			foreach (KeyValuePair<EMountPreloadSlot, ulong> item in m_SlotToMountId)
			{
				if (item.Value == mountId)
				{
					value.Add(item.Key);
				}
			}
			foreach (EMountPreloadSlot item2 in value)
			{
				m_SlotToMountId.Remove(item2);
			}
		}
	}

	private void DestroyPreloadedMount(ulong mountId, EMountPreloadSlot slot)
	{
		if (m_MountPreloadInfos.Remove(mountId, out var value))
		{
			value.pendingCallback = null;
			if (value.entityId != 0)
			{
				RemoveMount(value.entityId);
			}
		}
	}
}
