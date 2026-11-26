using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FarmOneStroke;

public sealed class FarmOneStrokeWoodKiBoController
{
	private const float WoodPuzzleSingleMediaPackDuration = 1f;

	private const float WoodPuzzleTotalMediaPackDuration = 3f;

	private const string WoodPuzzleFirstMediaPack = "21_0024";

	private const string WoodPuzzleSecondMediaPack = "21_0025";

	private FarmOneStrokeWoodKiBoInit m_Init;

	private EntityHandle m_PetEntityHandle;

	private int m_SpawnedPetEntityId;

	private bool m_Active;

	private int m_FinalSkillTimerId = -1;

	private int m_SecondWoodMediaPackTimerId = -1;

	private Vector3 m_PendingSpawnPos;

	private Quaternion m_PendingSpawnRot;

	public bool HasValidPet
	{
		get
		{
			if (m_PetEntityHandle != null)
			{
				return m_PetEntityHandle.IsValid();
			}
			return false;
		}
	}

	public void Init(FarmOneStrokeWoodKiBoInit init)
	{
		m_Init = init;
	}

	public void Start()
	{
		if (m_Init.petConfigId > 0)
		{
			if (TDBaseTable<TDPetTable, TDPet, int>.GetData(m_Init.petConfigId) == null)
			{
				MJLog.LogError("[播种一笔画] 木系奇波创建失败：pet表不存在 configId={0}", m_Init.petConfigId, ELogModule.Playable);
				return;
			}
			if (!TryGetSpawnTransform(out m_PendingSpawnPos, out m_PendingSpawnRot))
			{
				MJLog.LogError("[播种一笔画] 木系奇波创建失败：找不到interact Tag实体，无法计算NPC相对位置", ELogModule.Playable);
				return;
			}
			m_Active = true;
			SpawnPet();
		}
	}

	public void Stop()
	{
		StopFinalSkillTimer();
		StopSecondWoodMediaPackTimer();
		DestroyPet();
		m_Active = false;
		m_PetEntityHandle = null;
		m_PendingSpawnPos = default;
		m_PendingSpawnRot = Quaternion.identity;
	}

	public void PlayFinalWoodSkill(Action<bool> onComplete)
	{
		if (!m_Active || !HasValidPet)
		{
			onComplete?.Invoke(obj: true);
			return;
		}
		EnsurePetVisibleForPerform();
		Vector3 vector = m_Init.getTargetWorldPos();
		FacePetTo(vector);
		GetPetPosition();
		m_Init.onFinalSkillStarted?.Invoke(GetPetTransform()?.gameObject);
		float interval = PlayFakeWoodPuzzleVfx(vector);
		StopFinalSkillTimer();
		m_FinalSkillTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_FinalSkillTimerId = -1;
			onComplete?.Invoke(obj: true);
		}, interval);
	}

	private void SpawnPet()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			MJLog.LogError("[播种一笔画] 木系奇波创建失败：主控玩家无效", ELogModule.Playable);
			return;
		}
		EntityManager.CreatePetData data = new EntityManager.CreatePetData
		{
			configID = m_Init.petConfigId,
			uid = 0uL,
			playerUid = AzurWorld.playerMgr.myPlayerId,
			position = m_PendingSpawnPos,
			rotation = m_PendingSpawnRot,
			heroEntityId = controllingEntity.entity.data.entityId,
			petType = 3,
			mounted = false,
			mountStatus = WorldMapPlayerMountStatusType.WmpmstGround,
			playerNetworkState = EPlayerNetworkState.LocalControlled,
			onlineMode = AzurWorld.Instance.OnlineMode
		};
		m_SpawnedPetEntityId = EntityManager.CreatePetEntity(data, OnPetEntityCreated);
	}

	private void OnPetEntityCreated(EntityHandle entityHandle)
	{
		m_PetEntityHandle = entityHandle;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			MJLog.LogError("[播种一笔画] 木系奇波Entity创建失败 configId={0}", m_Init.petConfigId, ELogModule.Playable);
			return;
		}
		PreparePetEntity(entityHandle);
		ApplySpawnTransform();
	}

	private void ApplySpawnTransform()
	{
		if (!TryGetSpawnTransform(out var spawnPosition, out var spawnRotation))
		{
			spawnPosition = m_PendingSpawnPos;
			spawnRotation = m_PendingSpawnRot;
		}
		SetPetPosition(spawnPosition);
		SetPetRotation(spawnRotation);
	}

	private bool TryGetSpawnTransform(out Vector3 spawnPosition, out Quaternion spawnRotation)
	{
		spawnRotation = Quaternion.Euler(0f, m_Init.spawnRotationY, 0f);
		Transform transform = m_Init.getSpawnAnchor?.Invoke();
		if (transform == null)
		{
			spawnPosition = default;
			return false;
		}
		spawnPosition = transform.TransformPoint(m_Init.spawnLocalOffset);
		return true;
	}

	private static void PreparePetEntity(EntityHandle entityHandle)
	{
		PetEntity entity = entityHandle.GetEntity<PetEntity>();
		if (entity != null)
		{
			entity.data.isManualAi = true;
			entity.data.SetIsManualStopBT(isStop: true);
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("reason", WorldHudDefine.EHudHideReason.Blueprint);
			entityHandle.entity?.Transmit(ETransmitType.HideAllHud, commonArgs);
			ClassManager.Free(commonArgs);
		}
	}

	private void DestroyPet()
	{
		if (m_SpawnedPetEntityId > 0)
		{
			EntityManager.RemoveEntityWithEntityId(m_SpawnedPetEntityId);
			m_SpawnedPetEntityId = 0;
		}
	}

	private void StopFinalSkillTimer()
	{
		if (m_FinalSkillTimerId > 0)
		{
			TimerMgr.instance.Stop(m_FinalSkillTimerId);
			m_FinalSkillTimerId = -1;
		}
	}

	private void StopSecondWoodMediaPackTimer()
	{
		if (m_SecondWoodMediaPackTimerId > 0)
		{
			TimerMgr.instance.Stop(m_SecondWoodMediaPackTimerId);
			m_SecondWoodMediaPackTimerId = -1;
		}
	}

	private float PlayFakeWoodPuzzleVfx(Vector3 targetCenter)
	{
		if (!HasValidPet)
		{
			return 0f;
		}
		EntityHandle fieldEntity = m_Init.getTargetEntity?.Invoke();
		PlayWoodPuzzleMediaPack("21_0024", fieldEntity, targetCenter);
		StopSecondWoodMediaPackTimer();
		m_SecondWoodMediaPackTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_SecondWoodMediaPackTimerId = -1;
			PlayWoodPuzzleMediaPack("21_0025", fieldEntity, targetCenter);
		}, 1f);
		return 3f;
	}

	private void PlayWoodPuzzleMediaPack(string mediaPackName, EntityHandle fieldEntity, Vector3 targetCenter)
	{
		if (fieldEntity != null && fieldEntity.IsValid())
		{
			string empty = string.Empty;
			Vector3 zero = Vector3.zero;
			Vector3? customScale = new Vector3(2f, 2f, 2f);
			MediaPackUtility.MediaPackPlay(mediaPackName, fieldEntity, 1f, EEffectBindType.Local, empty, zero, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, customScale);
		}
		else
		{
			MediaPackUtility.MediaPackPlay(mediaPackName, m_PetEntityHandle, 1f, EEffectBindType.World, string.Empty, targetCenter);
		}
	}

	private void EnsurePetVisibleForPerform()
	{
		AliveEntity aliveEntity = m_PetEntityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			aliveEntity.SetActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
		}
	}

	private Transform GetPetTransform()
	{
		return m_PetEntityHandle?.entity?.transform?.GetRawTransform();
	}

	private Vector3 GetPetPosition()
	{
		Transform petTransform = GetPetTransform();
		if (!(petTransform != null))
		{
			return Vector3.zero;
		}
		return petTransform.position;
	}

	private void SetPetPosition(Vector3 pos)
	{
		AliveEntity aliveEntity = m_PetEntityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			aliveEntity.SetPosition(pos);
			return;
		}
		Transform petTransform = GetPetTransform();
		if (petTransform != null)
		{
			petTransform.position = pos;
		}
	}

	private void SetPetRotation(Quaternion rotation)
	{
		AliveEntity aliveEntity = m_PetEntityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			aliveEntity.SetRotation(rotation);
			return;
		}
		Transform petTransform = GetPetTransform();
		if (petTransform != null)
		{
			petTransform.rotation = rotation;
		}
	}

	private void FacePetTo(Vector3 worldPos)
	{
		Transform petTransform = GetPetTransform();
		if (!(petTransform == null))
		{
			Vector3 vector = worldPos - petTransform.position;
			vector.y = 0f;
			if (!(vector.sqrMagnitude < 0.0001f))
			{
				petTransform.rotation = Quaternion.LookRotation(vector.normalized, Vector3.up);
			}
		}
	}
}
