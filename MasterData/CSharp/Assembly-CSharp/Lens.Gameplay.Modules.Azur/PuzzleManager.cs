using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PuzzleManager : BasePlay
{
	private bool m_puzzleRequestPending;

	private HashSet<int> m_puzzleEntityIdSet = new HashSet<int>();

	private Dictionary<ulong, List<int>> m_uidToEntityIds = new Dictionary<ulong, List<int>>();

	private List<int> m_TriggeringPuzzle = new List<int>();

	private const float CHECK_TRIGGER_PUZZLE_INTERNAL = 0.16f;

	private float m_CheckTriggerPuzzlePassTime;

	private int m_CanTriggerPuzzleEntityID;

	private AzurPlayCommonDegradeItem m_degradeItem;

	public bool IsPetPuzzleRequestPending => m_puzzleRequestPending;

	public static void SetTriggerPuzzle(EntityHandle triggerEntity)
	{
		AzurWorld.PuzzleMgr.AddTriggerPuzzle(triggerEntity);
	}

	public static bool HaveCanTriggerPuzzle()
	{
		return AzurWorld.PuzzleMgr.m_CanTriggerPuzzleEntityID > 0;
	}

	public static bool IsInPetPuzzle()
	{
		if (EntityManager.ControllingPetEntity != null)
		{
			PetEntity entity = EntityManager.ControllingPetEntity.GetEntity<PetEntity>();
			if (entity != null && entity.data?.petState == 1)
			{
				return true;
			}
		}
		return EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.HaveDecryptPetEntity() == true;
	}

	public static int GetCanTriggerPuzzle()
	{
		return AzurWorld.PuzzleMgr.m_CanTriggerPuzzleEntityID;
	}

	public static bool IsInPuzzleBySpawnerId(int spawnerId)
	{
		if (EntityManager.ControllingPetEntity != null)
		{
			PetEntity entity = EntityManager.ControllingPetEntity.GetEntity<PetEntity>();
			if (entity != null && entity != null && entity.data?.petState == 1)
			{
				WorldItemEntity entity2 = EntityManager.GetAliveEntity(entity.data.puzzleTargetId).GetEntity<WorldItemEntity>();
				if (entity2 != null && entity2.data.spawnerId == spawnerId)
				{
					return true;
				}
			}
		}
		foreach (int decryptPetEntityID in EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.GetDecryptPetEntityIDList())
		{
			if (EntityManager.GetPetEntity(decryptPetEntityID)?.entity is PetEntity { data: not null } petEntity)
			{
				WorldItemEntity worldItemEntity = EntityManager.GetAliveEntity(petEntity.data.puzzleTargetId)?.GetEntity<WorldItemEntity>();
				if (worldItemEntity != null && worldItemEntity.data.spawnerId == spawnerId)
				{
					return true;
				}
			}
		}
		WorldItemEntity worldItemEntity2 = EntityManager.GetEntity(GetCanTriggerPuzzle())?.GetEntity<WorldItemEntity>();
		if (worldItemEntity2 != null && worldItemEntity2.data.spawnerId == spawnerId)
		{
			return true;
		}
		return false;
	}

	public static bool SetTriggerPuzzleData(EntityHandle handle)
	{
		PetEntity entity = handle.GetEntity<PetEntity>();
		PuzzleManager puzzleMgr = AzurWorld.PuzzleMgr;
		int canTriggerPuzzleEntityID = puzzleMgr.m_CanTriggerPuzzleEntityID;
		if (EntityManager.GetEntity(canTriggerPuzzleEntityID) == null)
		{
			puzzleMgr.CheckTriggerPuzzle(force: true);
			canTriggerPuzzleEntityID = puzzleMgr.m_CanTriggerPuzzleEntityID;
		}
		if (canTriggerPuzzleEntityID > 0)
		{
			entity.data.SetPetState(1);
			entity.data.puzzleTargetId = canTriggerPuzzleEntityID;
			entity.data.puzzleFinishPending = false;
			return true;
		}
		entity.data.puzzleTargetId = 0;
		return false;
	}

	public static void ClearTriggerPuzzle(EntityHandle triggerEntity)
	{
		AzurWorld.PuzzleMgr.RemoveTriggerPuzzle(triggerEntity);
	}

	public static void CastPetDecryptSkill(ulong uid)
	{
		if (AzurWorld.PetCatchManagerMgr.IsRealTimePetCatchActive)
		{
			return;
		}
		PuzzleManager manager = AzurWorld.PuzzleMgr;
		UIBattleDataManager battle = AzurWorld.UIBattleDataMgr;
		if (manager.m_puzzleRequestPending || battle.CheckPetPuzzleInCD() || (battle.GetPetPuzzleDoing() && !battle.CheckPetPuzzleOutMaxCD()))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_puzzle_cd_tips"));
			return;
		}
		manager.CheckTriggerPuzzle(force: true);
		if (!CanStartPetPuzzle(uid))
		{
			return;
		}
		int entityId = manager.ResolveEntityForPuzzle(uid);
		EntityHandle petEntity = EntityManager.GetPetEntity(entityId);
		if (petEntity != null && petEntity.GetEntity<PetEntity>()?.data.fluentBehaviorType == EFluentBehaviorType.PetUltimate)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_pet_puzzla_roulette06"));
			return;
		}
		manager.m_puzzleRequestPending = true;
		Action<EntityHandle, bool> callBack = ((petEntity != null && petEntity.IsValid() && petEntity.GetEntity<PetEntity>().data.PetType != 3) ? new Action<EntityHandle, bool>(battle.OnPetDecryptRouletteWithEntity) : new Action<EntityHandle, bool>(battle.OnPetDecryptRouletteeWithoutEntity));
		EntityManager.PetDecryptRouletteByEntityId(entityId, uid, callBack, (bool started) =>
		{
			manager.m_puzzleRequestPending = false;
			if (started)
			{
				battle.SetPetPuzzleDoing(isDoing: true);
				battle.RecordPetPuzzleMaxTime();
				battle.RecordPetPuzzleTime();
				battle.TransmitCommandPetUltraSkill();
			}
		});
	}

	public static bool CanStartPetPuzzle(ulong uid)
	{
		if (AzurWorld.PetCatchManagerMgr.IsRealTimePetCatchActive)
		{
			return false;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid() || AzurWorld.HomeMgr.isInHome || BattleManager.IsInBattle(controllingHeroEntity))
		{
			return false;
		}
		ulong rideMountId = AzurWorld.mountMgr.GetRideMountId();
		if (AzurWorld.mountMgr.IsRidingAnyMount() && AzurWorld.mountMgr.GetRideMountType() == EMountType.Kibo && MountUtil.IsServerMountGuid(rideMountId) && rideMountId == uid)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_pet_puzzle_current_mount"));
			return false;
		}
		return true;
	}

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		RemoveListener();
		AddListener();
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		RemoveListener();
		m_puzzleEntityIdSet.Clear();
		m_puzzleRequestPending = false;
		m_uidToEntityIds.Clear();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			m_CheckTriggerPuzzlePassTime += deltaTime;
			CheckTriggerPuzzle();
		}
	}

	public bool IsTriggerPuzzle(EntityHandle triggerEntity)
	{
		if (triggerEntity != null && triggerEntity.IsValid())
		{
			return m_puzzleEntityIdSet.Contains(triggerEntity.entity.data.entityId);
		}
		return false;
	}

	public void AddTriggerPuzzle(EntityHandle triggerEntity)
	{
		if (triggerEntity != null && triggerEntity.IsValid())
		{
			m_puzzleEntityIdSet.Add(triggerEntity.entity.data.entityId);
		}
	}

	public void RemoveTriggerPuzzle(EntityHandle triggerEntity)
	{
		if (triggerEntity != null && triggerEntity.IsValid())
		{
			m_puzzleEntityIdSet.Remove(triggerEntity.entity.data.entityId);
		}
	}

	private int GetTriggerPuzzleEntityId(EntityHandle heroEntity)
	{
		if (heroEntity == null || !heroEntity.IsValid())
		{
			return 0;
		}
		Vector3 position = heroEntity.entity.transform.position;
		int result = 0;
		float num = float.MaxValue;
		if (!CameraManager.mainCamera)
		{
			return 0;
		}
		foreach (int item in m_puzzleEntityIdSet)
		{
			EntityHandle entity = EntityManager.GetEntity(item);
			if (entity == null || entity.entity == null || !entity.entity.IsValid() || !AzurWorld.visbleMgr.IsEntityVisible(entity))
			{
				continue;
			}
			Vector3 position2 = entity.entity.transform.position;
			if (CheckEntityIsInScreen(entity))
			{
				float sqrMagnitude = (position2 - position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = item;
				}
			}
		}
		return result;
	}

	public bool CheckEntityIsInScreen(EntityHandle aliveEntityHandle)
	{
		AliveEntity entity = aliveEntityHandle.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return false;
		}
		if (!(entity.model is ICollider collider))
		{
			return false;
		}
		List<Collider> list = AzurCollectionPool<List<Collider>, Collider>.Get();
		list.Clear();
		bool result = false;
		collider.GetAllColliders(list);
		for (int i = 0; i < list.Count; i++)
		{
			Collider collider2 = list.get_Item(i);
			TriggerCallback component = collider2.GetComponent<TriggerCallback>();
			if ((bool)component && component.canAttack && collider2.gameObject.activeInHierarchy && collider2.enabled && CheckBoundsIsInScreen(collider2.bounds))
			{
				result = true;
				break;
			}
		}
		list.Clear();
		AzurCollectionPool<List<Collider>, Collider>.Release(list);
		return result;
	}

	public int ResolveEntityForPuzzle(ulong uid)
	{
		EntityHandle controllingPetEntity = EntityManager.ControllingPetEntity;
		if (controllingPetEntity != null && controllingPetEntity.IsValid())
		{
			PetEntity entity = controllingPetEntity.GetEntity<PetEntity>();
			if (entity != null && entity.data.UUID == uid)
			{
				AddUidEntityMapping(uid, entity.data.entityId);
				return entity.data.entityId;
			}
		}
		EntityHandle petByUUID = EntityManager.GetPetByUUID(uid);
		if (petByUUID != null && petByUUID.IsValid() && petByUUID.entity is PetEntity)
		{
			AddUidEntityMapping(uid, petByUUID.entity.data.entityId);
			return petByUUID.entity.data.entityId;
		}
		if (m_uidToEntityIds.TryGetValue(uid, out var value))
		{
			for (int num = value.Count - 1; num >= 0; num--)
			{
				EntityHandle petEntity = EntityManager.GetPetEntity(value.get_Item(num));
				if (petEntity == null || !petEntity.IsValid())
				{
					value.RemoveAt(num);
				}
				else if (petEntity.entity is PetEntity petEntity2 && petEntity2.data.UUID == uid)
				{
					return value.get_Item(num);
				}
			}
		}
		foreach (EntityHandle allPet in EntityManager.GetAllPets())
		{
			if (allPet != null && allPet.IsValid() && allPet.entity is PetEntity petEntity3 && petEntity3.data.UUID == uid)
			{
				AddUidEntityMapping(uid, petEntity3.data.entityId);
				return petEntity3.data.entityId;
			}
		}
		return 0;
	}

	public void AddUidEntityMapping(ulong uid, int entityId)
	{
		if (!m_uidToEntityIds.TryGetValue(uid, out var value))
		{
			value = new List<int>();
			m_uidToEntityIds.set_Item(uid, value);
		}
		if (!value.Contains(entityId))
		{
			value.Add(entityId);
		}
	}

	public void RemoveEntityFromMapping(ulong uid, int entityId)
	{
		if (m_uidToEntityIds.TryGetValue(uid, out var value))
		{
			value.Remove(entityId);
			if (value.Count == 0)
			{
				m_uidToEntityIds.Remove(uid);
			}
		}
	}

	public bool CheckBoundsIsInScreen(Bounds bounds)
	{
		Camera mainCamera = CameraManager.mainCamera;
		if (!mainCamera)
		{
			return false;
		}
		Vector3 vector = mainCamera.WorldToViewportPoint(bounds.center);
		if (vector.z <= 0f)
		{
			return false;
		}
		if (vector.x > 0f && vector.x < 1f && vector.y > 0f)
		{
			return vector.y < 1f;
		}
		return false;
	}

	private void AddListener()
	{
		EntityManager.AddEntityOnRemoveHandler(OnEntityRemove);
		EventManager.AddEvent(EEventType.SwitchHeroEntityStart, OnSwitchHeroEntityStart);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, IsNetConnected);
	}

	private void RemoveListener()
	{
		EntityManager.RemoveEntityOnRemoveHandler(OnEntityRemove);
		EventManager.RemoveEvent(EEventType.SwitchHeroEntityStart, OnSwitchHeroEntityStart);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, IsNetConnected);
	}

	private void OnSwitchHeroEntityStart(EEventType eventType, BaseEventArgs args)
	{
		if (!(args is CommonTwoIntEventArgs { int2Arg: >0 } e) || e.int1Arg == e.int2Arg)
		{
			return;
		}
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity?.data != null && heroEntity.data.entityId == e.int1Arg)
		{
			PetEntity petEntity = heroEntity.data.petEntity?.GetEntity<PetEntity>();
			if (petEntity?.data != null && petEntity.data.puzzleVisibilityOwned)
			{
				EntityManager.PetDecryptFinish(petEntity.data.entityId, isForced: true);
				petEntity.Transmit(ETransmitType.SkillStop, null);
				petEntity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
				petEntity.ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl);
				petEntity.SetDisappear();
			}
		}
	}

	private void OnEntityRemove(EntityHandle entityHandle)
	{
		if (entityHandle.entity == null)
		{
			return;
		}
		int entityId = entityHandle.entity.data.entityId;
		m_puzzleEntityIdSet.Remove(entityId);
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.Clear();
		foreach (EntityHandle allPet in EntityManager.GetAllPets())
		{
			PetEntity petEntity = allPet?.GetEntity<PetEntity>();
			if (petEntity?.data != null && petEntity.data.puzzleVisibilityOwned && petEntity.data.puzzleTargetId == entityId)
			{
				list.Add(petEntity.data.entityId);
			}
		}
		foreach (int item in list)
		{
			EntityManager.PetDecryptFinish(item, isForced: true);
		}
		AzurCollectionPool<List<int>, int>.Release(list);
		if (entityHandle.entity is PetEntity petEntity2)
		{
			RemoveEntityFromMapping(petEntity2.data.UUID, petEntity2.data.entityId);
			if (petEntity2.data.puzzleVisibilityOwned)
			{
				petEntity2.data.puzzleVisibilityOwned = false;
				EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data.RemoveDecryptPetEntityID(entityId);
				AzurWorld.UIBattleDataMgr.OnPetDecryptRouletteWithEntity(entityHandle, isSuccess: false);
			}
		}
	}

	private void CheckTriggerPuzzle(bool force = false)
	{
		if (force || !(m_CheckTriggerPuzzlePassTime < 0.16f))
		{
			m_CheckTriggerPuzzlePassTime = 0f;
			int cacheTriggerPuzzleEntityID = 0;
			EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
			if (controllingHeroEntity != null && controllingHeroEntity.IsValid())
			{
				cacheTriggerPuzzleEntityID = GetTriggerPuzzleEntityId(controllingHeroEntity);
			}
			SetCacheTriggerPuzzleEntityID(cacheTriggerPuzzleEntityID);
		}
	}

	private void SetCacheTriggerPuzzleEntityID(int puzzleEntityID)
	{
		if (m_CanTriggerPuzzleEntityID != puzzleEntityID)
		{
			int canTriggerPuzzleEntityID = m_CanTriggerPuzzleEntityID;
			m_CanTriggerPuzzleEntityID = puzzleEntityID;
			if (canTriggerPuzzleEntityID > 0 != puzzleEntityID > 0)
			{
				bool flag = puzzleEntityID > 0;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.EHaveCanTriggerPuzzleStateChange, VarList.Get() < flag);
			}
		}
	}

	public void SaveSuccessData(int worldMapId)
	{
		m_TriggeringPuzzle.Add(worldMapId);
	}

	public void DeleteSuccessData(int dataWorldMapId)
	{
		m_TriggeringPuzzle.Remove(dataWorldMapId);
	}

	private void IsNetConnected(EGameConnectStatus id, VarList args)
	{
		if (m_TriggeringPuzzle.Count > 0)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.EHaveTriggerInPuzzle);
			m_TriggeringPuzzle.Clear();
		}
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("PuzzleManager.OnUpdate", Macro.EWorldDegradeSlot.PuzzleManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}
}
