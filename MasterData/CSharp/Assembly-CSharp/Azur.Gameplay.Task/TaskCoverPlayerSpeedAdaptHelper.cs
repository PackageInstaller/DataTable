using Azur.Gameplay.Core.Play;
using Azur.Gameplay.FunctionModuleForbid;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskCoverPlayerSpeedAdaptHelper
{
	private const float SectorFovDegree = 180f;

	private const float NpcStoppedSpeedEpsilon = 0.01f;

	private const float AheadMinSpeedScale = 0.1f;

	private const float MountDisableExtraRadius = 5f;

	private const float InputInterruptDuration = 0.1f;

	private const string MountForbidReasonKey = "TaskCoverPlayerSpeedAdapt_Mount";

	private const string MountForbidToastKey = "notice_transform_07";

	private readonly SectorRangeChecker m_SectorChecker = new SectorRangeChecker();

	private bool m_IsSpeedAdapting;

	private bool m_IsWalkLocked;

	private bool m_HasCachedWalkMoveLock;

	private bool m_CachedWalkMoveLock;

	private bool m_IsEvadeIgnored;

	private bool m_HasCachedEvadeIgnore;

	private bool m_CachedEvadeIgnore;

	private int m_EvadeIgnoreHandle;

	private bool m_IsMountForbidden;

	private bool m_MountReasonRegistered;

	private bool m_HasCachedMaxWalkSpeed;

	private float m_CachedMaxWalkSpeed;

	private int m_CachedHeroEntityId;

	private bool m_HasAppliedWalkState;

	private bool m_AppliedWalkState;

	private float m_AppliedMaxWalkSpeed;

	private Timer m_InputInterruptTimerOwner;

	private int m_InputInterruptTimer;

	private bool m_HasInputInterrupt;

	public void Tick(TaskCoverTBPData coverData, AliveEntity npcEntity)
	{
		if (!CanAdapt(coverData, npcEntity))
		{
			RestorePlayerMove();
			ClearMountForbid();
			return;
		}
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer == null || !mainPlayer.IsValid())
		{
			RestorePlayerMove();
			ClearMountForbid();
			return;
		}
		if (!(mainPlayer.entity is PlayerEntity playerEntity) || !playerEntity.IsValid())
		{
			RestorePlayerMove();
			ClearMountForbid();
			return;
		}
		AliveEntity aliveEntity = ResolvePositionEntity(playerEntity);
		if (aliveEntity == null)
		{
			RestorePlayerMove();
			ClearMountForbid();
			return;
		}
		UpdateMountForbid(coverData, npcEntity, aliveEntity);
		if (!TryGetControlHero(playerEntity, out var heroEntity))
		{
			RestorePlayerMove();
		}
		else
		{
			UpdateMoveAdapt(coverData, npcEntity, playerEntity, heroEntity);
		}
	}

	public void RestoreAll()
	{
		RestorePlayerMove();
		ClearMountForbid();
	}

	private bool CanAdapt(TaskCoverTBPData coverData, AliveEntity npcEntity)
	{
		if (coverData == null)
		{
			return false;
		}
		if (!coverData.adaptivePlayerMoveSpeed)
		{
			return false;
		}
		if (coverData.overrideAI == 0)
		{
			return false;
		}
		if (npcEntity == null || !npcEntity.IsValid())
		{
			return false;
		}
		if (coverData.adaptiveRadius <= 0f)
		{
			return false;
		}
		return true;
	}

	private AliveEntity ResolvePositionEntity(PlayerEntity playerEntity)
	{
		EntityHandle controllingEntity = playerEntity.data.controllingEntity;
		if (controllingEntity != null && controllingEntity.IsValid() && controllingEntity.entity is AliveEntity aliveEntity && aliveEntity.IsValid())
		{
			return aliveEntity;
		}
		return null;
	}

	private bool TryGetControlHero(PlayerEntity playerEntity, out AliveEntity heroEntity)
	{
		heroEntity = null;
		EntityHandle controllingEntity = playerEntity.data.controllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return false;
		}
		heroEntity = controllingEntity.entity as AliveEntity;
		if (heroEntity == null || !heroEntity.IsValid())
		{
			return false;
		}
		if (heroEntity.data.entityType == EEntityType.Mount)
		{
			return false;
		}
		return true;
	}

	private void UpdateMoveAdapt(TaskCoverTBPData coverData, AliveEntity npcEntity, PlayerEntity playerEntity, AliveEntity heroEntity)
	{
		if (IsNpcStopped(npcEntity))
		{
			RestorePlayerMove();
			return;
		}
		float npcCurMoveSpeed = GetNpcCurMoveSpeed(npcEntity);
		if (IsAheadOfNpc(npcEntity, heroEntity, out var aheadDistance))
		{
			bool wantWalk = true;
			float num = npcCurMoveSpeed;
			float t = Mathf.Clamp01(aheadDistance / coverData.adaptiveRadius);
			num *= Mathf.Lerp(1f, 0.1f, t);
			ApplyPlayerMove(playerEntity, heroEntity, wantWalk, num);
			m_IsSpeedAdapting = true;
		}
		else if (!IsBehindSector(coverData, npcEntity, heroEntity))
		{
			RestorePlayerMove();
		}
		else
		{
			bool wantWalk2 = IsNpcWalking(npcEntity);
			ApplyPlayerMove(playerEntity, heroEntity, wantWalk2, npcCurMoveSpeed);
			m_IsSpeedAdapting = true;
		}
	}

	private bool IsBehindSector(TaskCoverTBPData coverData, AliveEntity npcEntity, AliveEntity heroEntity)
	{
		Vector3 logicPosition = npcEntity.LogicPosition;
		Vector3 forward = -npcEntity.LogicForward;
		m_SectorChecker.Init(coverData.adaptiveRadius, 180f);
		m_SectorChecker.Refresh(logicPosition, forward);
		return m_SectorChecker.IsInRange(heroEntity.LogicPosition);
	}

	private bool IsAheadOfNpc(AliveEntity npcEntity, AliveEntity heroEntity, out float aheadDistance)
	{
		Vector3 lhs = heroEntity.LogicPosition - npcEntity.LogicPosition;
		lhs.y = 0f;
		Vector3 logicForward = npcEntity.LogicForward;
		logicForward.y = 0f;
		if (logicForward.sqrMagnitude < 0.0001f)
		{
			aheadDistance = 0f;
			return false;
		}
		logicForward.Normalize();
		aheadDistance = Vector3.Dot(lhs, logicForward);
		return aheadDistance > 0f;
	}

	private bool IsNpcStopped(AliveEntity npcEntity)
	{
		return GetNpcCurMoveSpeed(npcEntity) <= 0.01f;
	}

	private float GetNpcCurMoveSpeed(AliveEntity npcEntity)
	{
		return npcEntity.data.moveProperty.CurMoveSpeed;
	}

	private bool IsNpcWalking(AliveEntity npcEntity)
	{
		return npcEntity.state.globalData.npcMoveInteger == 2;
	}

	private void ApplyPlayerMove(PlayerEntity playerEntity, AliveEntity heroEntity, bool wantWalk, float targetMaxWalkSpeed)
	{
		if (!m_IsSpeedAdapting)
		{
			BeginInputInterrupt(playerEntity);
		}
		if (m_HasCachedMaxWalkSpeed && m_CachedHeroEntityId != heroEntity.data.entityId)
		{
			RestoreCachedHeroSpeed();
			m_HasCachedMaxWalkSpeed = false;
			m_CachedMaxWalkSpeed = 0f;
			m_CachedHeroEntityId = 0;
			m_AppliedMaxWalkSpeed = 0f;
			m_HasAppliedWalkState = false;
		}
		ApplyWalkState(playerEntity, heroEntity, wantWalk);
		if (!m_HasCachedMaxWalkSpeed)
		{
			m_CachedMaxWalkSpeed = heroEntity.data.characterControlProperty.maxWalkSpeed;
			m_CachedHeroEntityId = heroEntity.data.entityId;
			m_HasCachedMaxWalkSpeed = true;
		}
		if (!Mathf.Approximately(m_AppliedMaxWalkSpeed, targetMaxWalkSpeed))
		{
			heroEntity.data.characterControlProperty.maxWalkSpeed = targetMaxWalkSpeed;
			m_AppliedMaxWalkSpeed = targetMaxWalkSpeed;
		}
		if (!m_HasCachedWalkMoveLock)
		{
			m_CachedWalkMoveLock = playerEntity.data.playerWalkMoveManualLock;
			m_HasCachedWalkMoveLock = true;
		}
		if (!m_IsWalkLocked)
		{
			playerEntity.data.SetPlayerWalkMoveLock(isLock: true);
			m_IsWalkLocked = true;
		}
		ApplyEvadeIgnore(playerEntity);
	}

	private void ApplyWalkState(PlayerEntity playerEntity, AliveEntity heroEntity, bool isWalk)
	{
		playerEntity.data.SetOnWalk(isWalk);
		bool onWalk = heroEntity.data.onWalk;
		if (!m_HasAppliedWalkState || m_AppliedWalkState != onWalk)
		{
			if (heroEntity.data.animator != null)
			{
				heroEntity.data.animator.SetBool(AnimParamHash.Walk, onWalk);
			}
			GroundIKClothConstraintTransmitArgs groundIKClothConstraintTransmitArgs = ClassManager.Get<GroundIKClothConstraintTransmitArgs>();
			groundIKClothConstraintTransmitArgs.active = onWalk;
			heroEntity.Transmit(ETransmitType.GroundIKClothConstraint, groundIKClothConstraintTransmitArgs);
			groundIKClothConstraintTransmitArgs.Free();
			HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
			heroSetIKWeightTransmitArgs.weight = (onWalk ? 1f : 0f);
			heroEntity.Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
			heroSetIKWeightTransmitArgs.Free();
			m_HasAppliedWalkState = true;
			m_AppliedWalkState = onWalk;
		}
	}

	private void RestorePlayerMove()
	{
		ReleaseInputInterrupt();
		if (!m_IsSpeedAdapting && !m_IsWalkLocked && !m_HasCachedWalkMoveLock && !m_HasCachedMaxWalkSpeed && !m_IsEvadeIgnored && !m_HasCachedEvadeIgnore)
		{
			return;
		}
		RestoreCachedHeroSpeed();
		if (TryGetPlayerAndHero(out var playerEntity, out var heroEntity))
		{
			ApplyWalkState(playerEntity, heroEntity, isWalk: false);
			RestorePlayerWalkMoveLock(playerEntity);
			RestoreEvadeIgnore(playerEntity);
		}
		else
		{
			EntityHandle mainPlayer = EntityManager.MainPlayer;
			if (mainPlayer != null && mainPlayer.IsValid())
			{
				if (mainPlayer.entity is PlayerEntity playerEntity2)
				{
					playerEntity2.data.SetOnWalk(onWalk: false);
					RestorePlayerWalkMoveLock(playerEntity2);
					RestoreEvadeIgnore(playerEntity2);
				}
				else
				{
					ClearEvadeIgnoreLocalState();
				}
			}
			else
			{
				ClearEvadeIgnoreLocalState();
			}
		}
		m_IsWalkLocked = false;
		m_HasCachedWalkMoveLock = false;
		m_CachedWalkMoveLock = false;
		m_IsSpeedAdapting = false;
		m_HasCachedMaxWalkSpeed = false;
		m_CachedMaxWalkSpeed = 0f;
		m_CachedHeroEntityId = 0;
		m_AppliedMaxWalkSpeed = 0f;
		m_HasAppliedWalkState = false;
		m_AppliedWalkState = false;
	}

	private void BeginInputInterrupt(PlayerEntity playerEntity)
	{
		m_InputInterruptTimerOwner = AzurWorld.Instance.worldTimer;
		m_HasInputInterrupt = true;
		InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.SwitchWalkMove);
		playerEntity.Transmit(ETransmitType.CastInput, null);
		m_InputInterruptTimer = m_InputInterruptTimerOwner.Once(OnInputInterruptEnd, 0.1f);
	}

	private void OnInputInterruptEnd(float deltaTime)
	{
		m_InputInterruptTimer = 0;
		ReleaseInputInterrupt();
	}

	private void ReleaseInputInterrupt()
	{
		if (m_InputInterruptTimer != 0)
		{
			m_InputInterruptTimerOwner.Stop(m_InputInterruptTimer);
			m_InputInterruptTimer = 0;
		}
		m_InputInterruptTimerOwner = null;
		if (m_HasInputInterrupt)
		{
			m_HasInputInterrupt = false;
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.SwitchWalkMove);
		}
	}

	private void ApplyEvadeIgnore(PlayerEntity playerEntity)
	{
		if (!m_HasCachedEvadeIgnore)
		{
			m_CachedEvadeIgnore = !playerEntity.data.CanPlayerSkillInput(EPlayerInputType.ignoreEvade);
			m_HasCachedEvadeIgnore = true;
		}
		if (!m_CachedEvadeIgnore && !m_IsEvadeIgnored)
		{
			m_EvadeIgnoreHandle = playerEntity.data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreEvade);
			m_IsEvadeIgnored = true;
		}
	}

	private void RestoreEvadeIgnore(PlayerEntity playerEntity)
	{
		if (m_IsEvadeIgnored || m_HasCachedEvadeIgnore)
		{
			if (m_IsEvadeIgnored)
			{
				playerEntity.data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreEvade, m_EvadeIgnoreHandle);
			}
			ClearEvadeIgnoreLocalState();
		}
	}

	private void ClearEvadeIgnoreLocalState()
	{
		m_IsEvadeIgnored = false;
		m_HasCachedEvadeIgnore = false;
		m_CachedEvadeIgnore = false;
		m_EvadeIgnoreHandle = 0;
	}

	private void RestoreCachedHeroSpeed()
	{
		if (m_HasCachedMaxWalkSpeed && m_CachedHeroEntityId > 0 && EntityManager.GetEntity(m_CachedHeroEntityId)?.entity is AliveEntity aliveEntity && aliveEntity.IsValid())
		{
			aliveEntity.data.characterControlProperty.maxWalkSpeed = m_CachedMaxWalkSpeed;
		}
	}

	private void RestorePlayerWalkMoveLock(PlayerEntity playerEntity)
	{
		if (m_IsWalkLocked)
		{
			bool playerWalkMoveLock = m_HasCachedWalkMoveLock && m_CachedWalkMoveLock;
			playerEntity.data.SetPlayerWalkMoveLock(playerWalkMoveLock);
		}
	}

	private bool TryGetPlayerAndHero(out PlayerEntity playerEntity, out AliveEntity heroEntity)
	{
		playerEntity = null;
		heroEntity = null;
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer == null || !mainPlayer.IsValid())
		{
			return false;
		}
		playerEntity = mainPlayer.entity as PlayerEntity;
		if (playerEntity == null || !playerEntity.IsValid())
		{
			return false;
		}
		return TryGetControlHero(playerEntity, out heroEntity);
	}

	private void UpdateMountForbid(TaskCoverTBPData coverData, AliveEntity npcEntity, AliveEntity positionEntity)
	{
		if (IsInMountDisableRange(coverData, npcEntity, positionEntity))
		{
			ApplyMountForbid();
		}
		else
		{
			ClearMountForbid();
		}
	}

	private bool IsInMountDisableRange(TaskCoverTBPData coverData, AliveEntity npcEntity, AliveEntity positionEntity)
	{
		float num = coverData.adaptiveRadius + 5f;
		return (positionEntity.LogicPosition - npcEntity.LogicPosition).sqrMagnitude <= num * num;
	}

	private void ApplyMountForbid()
	{
		EnsureMountForbidReasonRegistered();
		if (!m_IsMountForbidden)
		{
			bool playerIsRidingMount = AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount();
			AzurWorld.FunctionModuleForbidMgr.Forbid(EForbidModuleType.Mount, "TaskCoverPlayerSpeedAdapt_Mount");
			m_IsMountForbidden = true;
			if (playerIsRidingMount)
			{
				WorldAdapter.ShowFlyMsg("notice_transform_07", isWordsKey: true);
			}
		}
	}

	private void ClearMountForbid()
	{
		if (m_IsMountForbidden)
		{
			AzurWorld.FunctionModuleForbidMgr.EndForbid(EForbidModuleType.Mount, "TaskCoverPlayerSpeedAdapt_Mount");
			m_IsMountForbidden = false;
		}
	}

	private void EnsureMountForbidReasonRegistered()
	{
		if (m_MountReasonRegistered)
		{
			return;
		}
		if (AzurWorld.FunctionModuleForbidMgr.TryGetForbidReason(isCustomReason: true, EForbidReasonType.Common, "TaskCoverPlayerSpeedAdapt_Mount", out var _))
		{
			m_MountReasonRegistered = true;
			return;
		}
		ForbidReasonBuilder reasonBuilder = AzurWorld.FunctionModuleForbidMgr.reasonBuilder;
		reasonBuilder.StartBuild(isCustomReason: true, EForbidReasonType.Common, "TaskCoverPlayerSpeedAdapt_Mount");
		reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.Mount, "notice_transform_07");
		LeaveMountAction action = ClassManager.Get<LeaveMountAction>();
		reasonBuilder.AddForbidAction(EForbidModuleType.Mount, action);
		ForbidReason forbidReason = reasonBuilder.FinishBuild();
		if (!AzurWorld.FunctionModuleForbidMgr.TryRegisterForbidReason(forbidReason))
		{
			ClassManager.Free(forbidReason);
		}
		m_MountReasonRegistered = true;
	}
}
