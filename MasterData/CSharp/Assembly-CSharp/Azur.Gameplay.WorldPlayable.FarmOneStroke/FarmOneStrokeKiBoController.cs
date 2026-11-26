using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FarmOneStroke;

public sealed class FarmOneStrokeKiBoController
{
	private sealed class KiBoCommand
	{
		public EFarmKiBoCommandType type;

		public Vector3 targetPos;

		public Vector3 faceTargetPos;

		public int2 grid;

		public string timelineName;

		public float fallbackSeconds;

		public Action<bool> onComplete;
	}

	private const float WaterPuzzleMediaPackDuration = 4f;

	private static readonly string[] WaterPuzzleMediaPacks = new string[1] { "21_0007" };

	private FarmOneStrokeKiBoInit m_Init;

	private PlayableUnit m_PlayableUnit;

	private Transform m_PlayerTransform;

	private EntityHandle m_PetEntityHandle;

	private PlayableObjectBase m_PetPlayableObject;

	private readonly Queue<KiBoCommand> m_CommandQueue = new Queue<KiBoCommand>();

	private readonly Queue<int2> m_PendingSowQueue = new Queue<int2>();

	private readonly HashSet<int2> m_PendingSowSet = new HashSet<int2>();

	private readonly List<int> m_SeedToGrowDelayTimerIds = new List<int>();

	private KiBoCommand m_RunningCommand;

	private float m_CommandTimer;

	private bool m_WaitExternalCommandComplete;

	private bool m_Active;

	private bool m_HiddenPlayerPet;

	private int m_SpawnedPetEntityId;

	private bool m_SpawnedByConfigId;

	private bool m_WaitAfterSowQueue;

	private Action m_SowQueueCompleteCallback;

	private float m_MoveSpeed;

	private EFarmKiBoState m_State;

	private int2 m_StartGrid;

	private int2 m_WaitGrid;

	private bool m_HasWaitGrid;

	private bool m_PlayerOnDecorateField;

	private const float MoveAcceleration = 12f;

	private const float MoveDeceleration = 18f;

	private const float MoveMinSpeed = 0.1f;

	private const float MoveSlowDownDistance = 1f;

	private const float MoveArriveDistance = 0.5f;

	public EFarmKiBoState State => m_State;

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

	public void Init(FarmOneStrokeKiBoInit init)
	{
		m_Init = init;
		m_PlayableUnit = init.playableUnit;
		m_PlayerTransform = init.playerTransform;
	}

	public void SetPlayerTransform(Transform playerTransform)
	{
		m_PlayerTransform = playerTransform;
	}

	public void Start()
	{
		if (m_Init.petConfigId > 0 || !string.IsNullOrEmpty(m_Init.petTag))
		{
			m_Active = true;
			m_State = EFarmKiBoState.Follow;
			m_HasWaitGrid = false;
			m_PlayerOnDecorateField = false;
			m_StartGrid = m_Init.getLatestLegalGrid();
			if (m_Init.petConfigId > 0)
			{
				SpawnPetByConfigId();
			}
			else
			{
				SpawnPetByTag();
			}
			HidePlayerPet(hide: true);
		}
	}

	public void Stop()
	{
		if (m_Active || m_SpawnedPetEntityId > 0 || m_PetPlayableObject != null)
		{
			m_Active = false;
			m_SowQueueCompleteCallback = null;
			m_PendingSowQueue.Clear();
			m_PendingSowSet.Clear();
			StopSeedToGrowDelayTimers();
			ClearCommands();
			DestroyFollowPet();
			HidePlayerPet(hide: false);
			m_PetEntityHandle = null;
			m_PetPlayableObject = null;
			m_PlayerTransform = null;
			m_HasWaitGrid = false;
			m_PlayerOnDecorateField = false;
			m_MoveSpeed = 0f;
			m_State = EFarmKiBoState.Follow;
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (!m_Active)
		{
			return;
		}
		if (m_RunningCommand != null)
		{
			TickRunningCommand(deltaTime);
		}
		else if (m_CommandQueue.Count > 0)
		{
			BeginNextCommand();
		}
		else if (m_State == EFarmKiBoState.Follow)
		{
			TickFollow(deltaTime);
		}
		else if (m_State == EFarmKiBoState.Wait)
		{
			TickWait(deltaTime);
		}
		else if (m_State == EFarmKiBoState.Sow)
		{
			TryProcessSowQueue();
			if (!HasPendingSowWork())
			{
				TryInvokeSowQueueCompleteCallback();
			}
		}
	}

	public bool HasPendingSowWork()
	{
		if (m_RunningCommand == null && m_CommandQueue.Count <= 0)
		{
			return m_PendingSowQueue.Count > 0;
		}
		return true;
	}

	public void RunWhenSowQueueComplete(Action onComplete)
	{
		if (!m_Active || onComplete == null)
		{
			onComplete?.Invoke();
			return;
		}
		if (!HasPendingSowWork())
		{
			onComplete();
			return;
		}
		m_SowQueueCompleteCallback = onComplete;
		m_WaitAfterSowQueue = true;
		m_State = EFarmKiBoState.Sow;
		TryProcessSowQueue();
	}

	public void OnFieldSowStarted(int2 grid)
	{
		if (m_Active && m_Init.getPlayerState() == EFarmPlayerActionState.ProcessState && m_PendingSowSet.Add(grid))
		{
			m_PendingSowQueue.Enqueue(grid);
			TryProcessSowQueue();
		}
	}

	public void RemovePendingSow(int2 grid)
	{
		if (!m_PendingSowSet.Remove(grid))
		{
			return;
		}
		int count = m_PendingSowQueue.Count;
		for (int i = 0; i < count; i++)
		{
			int2 int5 = m_PendingSowQueue.Dequeue();
			if (!int5.Equals(grid))
			{
				m_PendingSowQueue.Enqueue(int5);
			}
		}
	}

	public void OnRequireWaitAtLastLegal()
	{
		if (m_Active)
		{
			m_WaitAfterSowQueue = true;
			m_WaitGrid = m_Init.getLatestLegalGrid();
			m_HasWaitGrid = true;
			if (HasPendingSowWork())
			{
				m_State = EFarmKiBoState.Sow;
				TryProcessSowQueue();
			}
			else
			{
				EnterWaitAtLastLegal();
			}
		}
	}

	public void OnPlayerStateChanged(EFarmPlayerActionState from, EFarmPlayerActionState to)
	{
		if (m_Active)
		{
			if (to == EFarmPlayerActionState.WrongState)
			{
				OnRequireWaitAtLastLegal();
			}
			else if (from == EFarmPlayerActionState.WrongState && to == EFarmPlayerActionState.ProcessState)
			{
				TryResumeFollow();
			}
		}
	}

	public void OnDecorateFieldEnter()
	{
		if (m_Active && m_Init.getPlayerState() == EFarmPlayerActionState.ProcessState)
		{
			m_PlayerOnDecorateField = true;
			OnRequireWaitAtLastLegal();
		}
	}

	public void OnDecorateFieldExit()
	{
		if (m_Active)
		{
			m_PlayerOnDecorateField = false;
			TryResumeFollow();
		}
	}

	public void OnShovelTriggered()
	{
		if (m_Active)
		{
			OnRequireWaitAtLastLegal();
		}
	}

	public void ResetFollowState()
	{
		if (m_Active)
		{
			m_State = EFarmKiBoState.Follow;
			m_HasWaitGrid = false;
			m_PlayerOnDecorateField = false;
			m_WaitAfterSowQueue = false;
			m_SowQueueCompleteCallback = null;
			m_PendingSowQueue.Clear();
			m_PendingSowSet.Clear();
			StopSeedToGrowDelayTimers();
			ClearCommands();
			m_MoveSpeed = 0f;
			SnapToFollowPosition();
		}
	}

	private void TryResumeFollow()
	{
		if (m_Init.getPlayerState() == EFarmPlayerActionState.ProcessState && !m_PlayerOnDecorateField && m_RunningCommand == null && m_CommandQueue.Count <= 0)
		{
			m_WaitAfterSowQueue = false;
			m_State = EFarmKiBoState.Follow;
			m_HasWaitGrid = false;
			TryProcessSowQueue();
		}
	}

	private void RefreshStateAfterSow()
	{
		if (m_WaitAfterSowQueue || m_Init.getPlayerState() == EFarmPlayerActionState.WrongState || m_PlayerOnDecorateField)
		{
			m_WaitGrid = m_Init.getLatestLegalGrid();
			m_HasWaitGrid = true;
			if (HasPendingSowWork())
			{
				m_State = EFarmKiBoState.Sow;
				TryProcessSowQueue();
			}
			else if (!TryInvokeSowQueueCompleteCallback())
			{
				EnterWaitAtLastLegal();
			}
		}
		else
		{
			m_State = EFarmKiBoState.Follow;
			TryProcessSowQueue();
		}
	}

	private void TryProcessSowQueue()
	{
		if (m_Active && m_State != EFarmKiBoState.Wait && (m_Init.getPlayerState() == EFarmPlayerActionState.ProcessState || m_WaitAfterSowQueue) && m_RunningCommand == null && m_CommandQueue.Count <= 0 && m_PendingSowQueue.Count > 0)
		{
			int2 int5 = m_PendingSowQueue.Dequeue();
			m_PendingSowSet.Remove(int5);
			m_State = EFarmKiBoState.Sow;
			Vector3 vector = m_Init.getGridCenter(int5);
			Vector3 targetPos = ((int5.Equals(m_StartGrid) && m_PlayerTransform != null) ? GetFollowTargetPosition() : vector);
			EnqueueMove(targetPos, m_Init.sowMoveSpeed, vector);
			EnqueueWaterSkill(int5);
			if (m_RunningCommand == null && m_CommandQueue.Count > 0)
			{
				BeginNextCommand();
			}
		}
	}

	private bool TryInvokeSowQueueCompleteCallback()
	{
		if (m_SowQueueCompleteCallback == null || HasPendingSowWork())
		{
			return false;
		}
		Action sowQueueCompleteCallback = m_SowQueueCompleteCallback;
		m_SowQueueCompleteCallback = null;
		m_WaitAfterSowQueue = false;
		sowQueueCompleteCallback();
		return true;
	}

	private void EnterWaitAtLastLegal()
	{
		m_WaitAfterSowQueue = false;
		m_State = EFarmKiBoState.Wait;
		m_WaitGrid = m_Init.getLatestLegalGrid();
		m_HasWaitGrid = true;
		m_MoveSpeed = 0f;
		SnapToGrid(m_WaitGrid);
	}

	private void HidePlayerPet(bool hide)
	{
		if (hide != m_HiddenPlayerPet)
		{
			EntityHandle controllingPetEntity = EntityManager.ControllingPetEntity;
			if (controllingPetEntity != null && controllingPetEntity.IsValid())
			{
				EntityManager.SetControllingPetEntityHide(201, hide);
				m_HiddenPlayerPet = hide;
			}
		}
	}

	private void SpawnPetByConfigId()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid() || m_PlayerTransform == null)
		{
			MJLog.LogError("[播种一笔画] 奇波创建失败：主控玩家无效", ELogModule.Playable);
			return;
		}
		if (TDBaseTable<TDPetTable, TDPet, int>.GetData(m_Init.petConfigId) == null)
		{
			MJLog.LogError("[播种一笔画] 奇波创建失败：pet表不存在 configId={0}", m_Init.petConfigId, ELogModule.Playable);
			return;
		}
		Vector3 followTargetPosition = GetFollowTargetPosition();
		EntityManager.CreatePetData data = new EntityManager.CreatePetData
		{
			configID = m_Init.petConfigId,
			uid = 0uL,
			playerUid = AzurWorld.playerMgr.myPlayerId,
			position = followTargetPosition,
			rotation = m_PlayerTransform.rotation,
			heroEntityId = controllingEntity.entity.data.entityId,
			petType = 3,
			mounted = false,
			mountStatus = WorldMapPlayerMountStatusType.WmpmstGround,
			playerNetworkState = EPlayerNetworkState.LocalControlled,
			onlineMode = AzurWorld.Instance.OnlineMode
		};
		m_SpawnedByConfigId = true;
		m_SpawnedPetEntityId = EntityManager.CreatePetEntity(data, OnPetEntityCreated);
	}

	private void SpawnPetByTag()
	{
		if (m_PlayableUnit == null || !m_PlayableUnit.TryGetFirstPlayableObject(m_Init.petTag, out m_PetPlayableObject))
		{
			MJLog.LogError("[播种一笔画] 奇波创建失败：找不到tag={0}", m_Init.petTag, ELogModule.Playable);
			return;
		}
		m_PetPlayableObject.RegisterInstanceCreateCallback(OnPetPlayableCreated);
		m_PetPlayableObject.CreateInstance();
	}

	private void OnPetEntityCreated(EntityHandle entityHandle)
	{
		m_PetEntityHandle = entityHandle;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			MJLog.LogError("[播种一笔画] 奇波Entity创建失败 configId={0}", m_Init.petConfigId, ELogModule.Playable);
			return;
		}
		PreparePetEntity(entityHandle);
		SnapToFollowPosition();
	}

	private void OnPetPlayableCreated(AzurUnitInstanceComponentBase _)
	{
		if (m_PetPlayableObject != null)
		{
			m_PetPlayableObject.UnregisterInstanceCreateCallback(OnPetPlayableCreated);
			if (!m_PetPlayableObject.TryGetWorldEntity(out m_PetEntityHandle) || m_PetEntityHandle == null || !m_PetEntityHandle.IsValid())
			{
				MJLog.LogError("[播种一笔画] 奇波Entity获取失败 tag={0}", m_Init.petTag, ELogModule.Playable);
				return;
			}
			PreparePetEntity(m_PetEntityHandle);
			SnapToFollowPosition();
		}
	}

	private void PreparePetEntity(EntityHandle entityHandle)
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

	private void DestroyFollowPet()
	{
		if (m_SpawnedByConfigId && m_SpawnedPetEntityId > 0)
		{
			EntityManager.RemoveEntityWithEntityId(m_SpawnedPetEntityId);
			m_SpawnedPetEntityId = 0;
			m_SpawnedByConfigId = false;
		}
	}

	private void TickFollow(float deltaTime)
	{
		if (HasValidPet)
		{
			Vector3 followTargetPosition = GetFollowTargetPosition();
			Vector3 faceTarget = ((m_PlayerTransform != null) ? m_PlayerTransform.position : followTargetPosition);
			SmoothMovePetTransform(followTargetPosition, faceTarget, m_Init.followMoveSpeed, deltaTime);
		}
	}

	private void TickWait(float deltaTime)
	{
		if (HasValidPet && m_HasWaitGrid)
		{
			Vector3 vector = m_Init.getGridCenter(m_WaitGrid);
			SmoothMovePetTransform(vector, vector, m_Init.followMoveSpeed, deltaTime);
		}
	}

	private Vector3 GetFollowTargetPosition()
	{
		if (m_PlayerTransform == null)
		{
			return Vector3.zero;
		}
		return m_PlayerTransform.position - m_PlayerTransform.forward * m_Init.followDistance;
	}

	private void SnapToFollowPosition()
	{
		if (HasValidPet && !(m_PlayerTransform == null))
		{
			m_MoveSpeed = 0f;
			SetPetPosition(GetFollowTargetPosition());
		}
	}

	private void SnapToGrid(int2 grid)
	{
		if (HasValidPet)
		{
			m_MoveSpeed = 0f;
			SetPetPosition(m_Init.getGridCenter(grid));
		}
	}

	private Vector3 GetGridApproachOffset(int2 grid)
	{
		if (m_PlayerTransform == null)
		{
			return Vector3.zero;
		}
		Vector3 vector = m_PlayerTransform.position - m_Init.getGridCenter(grid);
		vector.y = 0f;
		if (vector.sqrMagnitude < 0.01f)
		{
			return -m_PlayerTransform.forward * 0.8f;
		}
		return -vector.normalized * 0.8f;
	}

	private void EnqueueMove(Vector3 targetPos, float moveSpeed, Vector3 faceTargetPos)
	{
		m_CommandQueue.Enqueue(new KiBoCommand
		{
			type = EFarmKiBoCommandType.MoveToPosition,
			targetPos = targetPos,
			faceTargetPos = faceTargetPos,
			fallbackSeconds = moveSpeed
		});
	}

	private void EnqueueWaterSkill(int2 grid)
	{
		m_CommandQueue.Enqueue(new KiBoCommand
		{
			type = EFarmKiBoCommandType.CastWaterSkillOnGrid,
			grid = grid,
			timelineName = m_Init.waterPuzzleTimelineName,
			fallbackSeconds = m_Init.waterPuzzleFallbackSeconds
		});
	}

	private void BeginNextCommand()
	{
		m_RunningCommand = m_CommandQueue.Dequeue();
		m_CommandTimer = 0f;
		m_WaitExternalCommandComplete = false;
		switch (m_RunningCommand.type)
		{
		case EFarmKiBoCommandType.MoveToPosition:
			if (Vector3.Distance(GetPetPosition(), m_RunningCommand.targetPos) <= 0.5f)
			{
				CompleteRunningCommand(success: true);
			}
			else
			{
				m_MoveSpeed = 0f;
			}
			break;
		case EFarmKiBoCommandType.CastWaterSkillOnGrid:
			BeginWaterSkill(m_RunningCommand);
			break;
		}
	}

	private void TickRunningCommand(float deltaTime)
	{
		switch (m_RunningCommand.type)
		{
		case EFarmKiBoCommandType.MoveToPosition:
			TickMoveCommand(deltaTime);
			break;
		case EFarmKiBoCommandType.CastWaterSkillOnGrid:
			if (!m_WaitExternalCommandComplete)
			{
				TickTimedCommand(deltaTime);
			}
			break;
		}
	}

	private void TickMoveCommand(float deltaTime)
	{
		KiBoCommand runningCommand = m_RunningCommand;
		if (runningCommand == null)
		{
			return;
		}
		Vector3 petPosition = GetPetPosition();
		Vector3 targetPos = runningCommand.targetPos;
		if ((petPosition - targetPos).sqrMagnitude <= 0.25f)
		{
			m_MoveSpeed = 0f;
			CompleteRunningCommand(success: true);
			return;
		}
		float maxSpeed = ((runningCommand.fallbackSeconds > 0f) ? runningCommand.fallbackSeconds : m_Init.sowMoveSpeed);
		SmoothMovePetTransform(targetPos, targetPos, maxSpeed, deltaTime);
		if ((GetPetPosition() - targetPos).sqrMagnitude <= 0.25f)
		{
			m_MoveSpeed = 0f;
			CompleteRunningCommand(success: true);
		}
	}

	private void TickTimedCommand(float deltaTime)
	{
		m_CommandTimer += deltaTime;
		if (m_CommandTimer >= m_RunningCommand.fallbackSeconds)
		{
			CompleteRunningCommand(success: true);
		}
	}

	private void BeginWaterSkill(KiBoCommand command)
	{
		Func<int2, bool> hasSeedPendingWatering = m_Init.hasSeedPendingWatering;
		if (hasSeedPendingWatering != null && !hasSeedPendingWatering(command.grid))
		{
			CompleteRunningCommand(success: false);
			RefreshStateAfterSow();
			return;
		}
		Vector3 gridCenter = m_Init.getGridCenter(command.grid);
		TryPlayTimelineOnPet(command.timelineName);
		float num = PlayFakeWaterPuzzleVfx(command.grid, gridCenter);
		if (num > 0f)
		{
			command.fallbackSeconds = num;
		}
		PlaySeedToGrowVisualParallelDelayed(command.grid);
		CompleteRunningCommand(success: true);
		RefreshStateAfterSow();
	}

	private float PlayFakeWaterPuzzleVfx(int2 grid, Vector3 gridCenter)
	{
		if (!HasValidPet)
		{
			return 0f;
		}
		m_Init.onWateringStarted?.Invoke(GetPetTransform()?.gameObject);
		EntityHandle fieldEntity = m_Init.getFieldEntity?.Invoke(grid);
		PlayWaterPuzzleMediaPacks(fieldEntity, gridCenter);
		return 4f;
	}

	private Vector3 GetWaterPuzzleEffectScale()
	{
		float num = ((m_Init.waterPuzzleEffectScale > 0f) ? m_Init.waterPuzzleEffectScale : 1f);
		return new Vector3(num, num, num);
	}

	private void PlayWaterPuzzleMediaPacks(EntityHandle fieldEntity, Vector3 gridCenter)
	{
		if (fieldEntity != null && fieldEntity.IsValid())
		{
			for (int i = 0; i < WaterPuzzleMediaPacks.Length; i++)
			{
				string mediaPackName = WaterPuzzleMediaPacks[i];
				string empty = string.Empty;
				Vector3 zero = Vector3.zero;
				Vector3? customScale = GetWaterPuzzleEffectScale();
				MediaPackUtility.MediaPackPlay(mediaPackName, fieldEntity, 4f, EEffectBindType.Local, empty, zero, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, customScale);
			}
		}
		else
		{
			for (int j = 0; j < WaterPuzzleMediaPacks.Length; j++)
			{
				string mediaPackName2 = WaterPuzzleMediaPacks[j];
				EntityHandle petEntityHandle = m_PetEntityHandle;
				string empty2 = string.Empty;
				Vector3? customScale = GetWaterPuzzleEffectScale();
				MediaPackUtility.MediaPackPlay(mediaPackName2, petEntityHandle, 4f, EEffectBindType.World, empty2, gridCenter, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, customScale);
			}
		}
	}

	private void PlaySeedToGrowVisualParallelDelayed(int2 grid)
	{
		float num = Mathf.Max(0f, m_Init.seedToGrowDelayAfterWaterSkillSeconds);
		if (num <= 0f)
		{
			PlaySeedToGrowVisualParallel(grid);
			return;
		}
		int timerId = -1;
		timerId = TimerMgr.instance.Once((float _) =>
		{
			m_SeedToGrowDelayTimerIds.Remove(timerId);
			PlaySeedToGrowVisualParallel(grid);
		}, num);
		m_SeedToGrowDelayTimerIds.Add(timerId);
	}

	private void PlaySeedToGrowVisualParallel(int2 grid)
	{
		if (m_Init.onFieldSeedToGrowVisual == null)
		{
			m_Init.onFieldGrowConfirmed?.Invoke(grid);
			return;
		}
		m_Init.onFieldSeedToGrowVisual(grid, (bool success) =>
		{
			if (success)
			{
				m_Init.onFieldGrowConfirmed?.Invoke(grid);
			}
		});
	}

	private void StopSeedToGrowDelayTimers()
	{
		for (int i = 0; i < m_SeedToGrowDelayTimerIds.Count; i++)
		{
			TimerMgr.instance.Stop(m_SeedToGrowDelayTimerIds.get_Item(i));
		}
		m_SeedToGrowDelayTimerIds.Clear();
	}

	private void CompleteRunningCommand(bool success)
	{
		KiBoCommand runningCommand = m_RunningCommand;
		m_RunningCommand = null;
		m_CommandTimer = 0f;
		m_WaitExternalCommandComplete = false;
		runningCommand?.onComplete?.Invoke(success);
	}

	private void ClearCommands()
	{
		m_SowQueueCompleteCallback = null;
		m_CommandQueue.Clear();
		m_RunningCommand = null;
		m_CommandTimer = 0f;
		m_WaitExternalCommandComplete = false;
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

	private void SmoothMovePetTransform(Vector3 target, Vector3 faceTarget, float maxSpeed, float deltaTime)
	{
		maxSpeed = ((maxSpeed > 0f) ? maxSpeed : m_Init.followMoveSpeed);
		AliveEntity aliveEntity = m_PetEntityHandle?.GetEntity<AliveEntity>();
		Vector3 vector = ((aliveEntity != null && aliveEntity.IsValid()) ? aliveEntity.transform.position : GetPetPosition());
		float num = Vector3.Distance(vector, target);
		if (num <= 0.5f)
		{
			m_MoveSpeed = 0f;
			return;
		}
		float num2 = ((num > 1f) ? maxSpeed : Mathf.Max(0.1f, maxSpeed * num / 1f));
		float num3 = ((num2 > m_MoveSpeed) ? 12f : 18f);
		m_MoveSpeed = Mathf.MoveTowards(m_MoveSpeed, num2, num3 * deltaTime);
		Vector3 petPosition = Vector3.MoveTowards(vector, target, m_MoveSpeed * deltaTime);
		SetPetPosition(petPosition);
		FacePetTo(faceTarget);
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

	private bool TryPlayTimelineOnPet(string timelineName)
	{
		if (string.IsNullOrEmpty(timelineName))
		{
			return false;
		}
		Transform petTransform = GetPetTransform();
		if (petTransform == null)
		{
			return false;
		}
		return FarmOneStrokeTimelineHelper.TryPlayTimeline(petTransform, timelineName);
	}
}
