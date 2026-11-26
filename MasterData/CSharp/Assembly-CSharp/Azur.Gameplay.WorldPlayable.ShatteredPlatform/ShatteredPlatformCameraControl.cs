using System;
using System.Collections.Generic;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.ShatteredPlatform;

public class ShatteredPlatformCameraControl
{
	private float m_PetCatchEnterCameraDuration = 0.5f;

	private Vector3 m_ChangeSelectStarLookPos;

	private Vector3 m_ChangeSelectEndLookPos;

	private Vector3 m_ChangeSelectLerpLookPos;

	private float m_ChangeSelectAngle;

	private Vector3 m_ChangeSelectEndLookDir;

	private Vector3 m_ChangeSelectAxis;

	private float m_ChangeSelectDuration;

	private float m_RotateAngleVelocity = 140f;

	private AnimationCurve m_ChangeSelectRoteAngleCurve;

	private float m_ShootDuration = 0.5f;

	private ESpCameraState m_CurState;

	private float m_MaxPlatformDistance;

	private int m_AimSkill;

	private int m_ShootSkill;

	private ShatteredPlatformTacticsManager m_CameraTactic;

	private TargetSelector m_TargetSelector;

	private List<PlayableObjectBase> m_PlayableObjPieces;

	private Action<int> m_OnTargetChange;

	private bool m_IsEndCamera;

	private float m_Duration;

	private float m_RemainTime;

	private ESpCameraState CurState
	{
		get
		{
			return m_CurState;
		}
		set
		{
			m_CurState = value;
		}
	}

	private HeroData GetHeroData => GetHeroEntity?.GetEntity<HeroEntity>()?.data;

	private EntityHandle GetHeroEntity => EntityManager.ControllingEntity;

	private EntityHandle GetTargetEntityHandle
	{
		get
		{
			if (m_TargetSelector == null || m_PlayableObjPieces == null)
			{
				return null;
			}
			return GetTargetEntityHandleByIndex(m_TargetSelector.CurrentTargetIndex);
		}
	}

	public void Init(IReadOnlyList<Transform> playableObjPiecesTrans, List<PlayableObjectBase> playableObjPieces, int aimSkill, int shootSkill, Vector3 cameraOffset)
	{
		if (playableObjPiecesTrans.Count != 0)
		{
			m_AimSkill = aimSkill;
			m_ShootSkill = shootSkill;
			m_PlayableObjPieces = playableObjPieces;
			InitCameraParams();
			m_CameraTactic = (CameraManager.GetTactics(ECameraType.ShatteredPlatform) as ShatteredPlatformTacticsManager) ?? CameraManager.CreateTactics<ShatteredPlatformTacticsManager>(ECameraType.ShatteredPlatform);
			m_CameraTactic.InitCameraOffset(cameraOffset);
			m_TargetSelector = new TargetSelector(playableObjPiecesTrans, m_CameraTactic.ScreenCircleRatio);
			TargetSelector targetSelector = m_TargetSelector;
			targetSelector.onTargetChanged = (Action<int>)Delegate.Combine(targetSelector.onTargetChanged, new Action<int>(OnTargetChangedInternal));
			m_TargetSelector.SetTargetByIndex(0);
			EnterCameraState();
			RegisterSkillEventHandle();
		}
	}

	public void Reset()
	{
		UnregisterSkillEventHandle();
		if (m_TargetSelector != null)
		{
			TargetSelector targetSelector = m_TargetSelector;
			targetSelector.onTargetChanged = (Action<int>)Delegate.Remove(targetSelector.onTargetChanged, new Action<int>(OnTargetChangedInternal));
		}
		ExitCameraState();
		((IMidiShootStateControl)m_CameraTactic)?.AimStop(GetHeroEntity);
		ResetHeroCamera();
		m_TargetSelector = null;
		m_PlayableObjPieces = null;
	}

	public void RegisterEvent(Action<int> onTargetChange)
	{
		m_OnTargetChange = onTargetChange;
	}

	private void EnterCameraState()
	{
		CurState = ESpCameraState.Enter;
		OnCameraStateEnter();
		InitMaxDistance();
		UpdateAimPoint();
		((IMidiShootStateControl)m_CameraTactic).AimSkillCast(GetHeroEntity, m_AimSkill);
		m_CameraTactic.OnLockDone();
	}

	private void TransitionToIdleState()
	{
		if (CurState != ESpCameraState.Idle)
		{
			CurState = ESpCameraState.Idle;
			m_CameraTactic.OnLockDone();
		}
	}

	private void ChangeTargetState()
	{
		if ((bool)m_TargetSelector.CurrentTarget)
		{
			CurState = ESpCameraState.ChangeSelect;
			m_CameraTactic.EnterLock();
			OnCameraStateChangeSelect();
		}
	}

	public void ExecuteShoot()
	{
		if ((bool)m_TargetSelector.CurrentTarget && CurState != ESpCameraState.Shoot)
		{
			CurState = ESpCameraState.Shoot;
			Vector3 position = m_TargetSelector.CurrentTarget.position;
			EntityHandle getTargetEntityHandle = GetTargetEntityHandle;
			m_CameraTactic.EnterLock();
			((IMidiShootStateControl)m_CameraTactic).SetEntityAimPoint(GetHeroEntity, position, getTargetEntityHandle);
			((IMidiShootStateControl)m_CameraTactic).ShotSkillCast(GetHeroEntity, m_ShootSkill);
			OnCameraStateShoot();
		}
	}

	private void ExitCameraState()
	{
		CurState = ESpCameraState.Exit;
		OnCameraStateExit();
	}

	private void InitMaxDistance()
	{
		Transform transform = CameraManager.mainCamera.transform;
		foreach (Transform allTarget in m_TargetSelector.GetAllTargets())
		{
			if ((bool)allTarget)
			{
				Vector3 vector = transform.position - allTarget.position;
				m_MaxPlatformDistance = Mathf.Max(m_MaxPlatformDistance, vector.sqrMagnitude);
			}
		}
	}

	private void InitCameraParams()
	{
		m_PetCatchEnterCameraDuration = BattleConfigManager.Data.catchBattleToCatchCameraDuration / 1000f;
		m_RotateAngleVelocity = BattleConfigManager.Data.catchCameraRotAngleVelocity;
		m_ChangeSelectRoteAngleCurve = BattleConfigManager.Data.catchCameraSelectChangeCurve.ChangeToAnimationCurve();
		m_ShootDuration = BattleConfigManager.Data.catchFocusOnCameraDuration / 1000f;
	}

	private void ResetHeroCamera()
	{
		if (m_CameraTactic != null)
		{
			m_CameraTactic.OnSwitchExit();
			m_CameraTactic.SetEnabled(isEnable: false);
			CameraManager.RemoveTactics(m_CameraTactic);
			m_CameraTactic = null;
		}
	}

	private void UnregisterSkillEventHandle()
	{
		GetHeroEntity.GetEntity<AliveEntity>().handler.skillEventHandler.RemoveSkillStopHandler(OnSkillEnd);
	}

	private void RegisterSkillEventHandle()
	{
		GetHeroEntity.GetEntity<AliveEntity>().handler.skillEventHandler.RegisterSkillStopHandler(OnSkillEnd);
	}

	private void OnSkillEnd(SkillStopInfo obj)
	{
		if (obj.skillId == m_ShootSkill)
		{
			((IMidiShootStateControl)m_CameraTactic).AimSkillCast(GetHeroEntity, m_AimSkill);
			TransitionToIdleState();
			OnBoardCastEventTarget(GetTargetEntityHandle);
		}
	}

	private void OnBoardCastEventTarget(EntityHandle target)
	{
		if (target != null && target.IsValid())
		{
			CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
			e.intArg = m_ShootSkill;
			e.entityId = GetTargetEntityHandle.entity.data.entityId;
			ExternalManager.DispatchEvent(EExternalEventType.BoardCastElement, e);
			ClassManager.Free(e);
		}
	}

	public void HeroCameraUpdate(float deltaTime)
	{
		if (CurState == ESpCameraState.Idle)
		{
			m_TargetSelector.Update();
		}
		else
		{
			UpdateCameraAnimation(deltaTime);
		}
		UpdateAimPoint();
	}

	private void UpdateAimPoint()
	{
		IMidiShootStateControl cameraTactic = m_CameraTactic;
		if (cameraTactic != null)
		{
			Vector3 mainCameraForwardPos = GetMainCameraForwardPos();
			cameraTactic.SetEntityAimPoint(GetHeroEntity, mainCameraForwardPos, GetTargetEntityHandle);
		}
	}

	private void OnTargetChangedInternal(int targetIndex)
	{
		ChangeTargetState();
		m_OnTargetChange?.Invoke(targetIndex);
	}

	public void OnTargetShoot(int targetIndex)
	{
		m_TargetSelector.MarkTargetUnshootable(targetIndex);
	}

	public void OnTargetRestore(int targetIndex)
	{
		m_TargetSelector.RestoreTarget(targetIndex);
	}

	public void SetTargetDirectly(int index)
	{
		if (!m_CameraTactic.providerLock)
		{
			m_TargetSelector.SetTargetByIndex(index);
		}
	}

	private EntityHandle GetTargetEntityHandleByIndex(int targetIndex)
	{
		if (targetIndex < 0 || targetIndex >= m_PlayableObjPieces.Count)
		{
			return null;
		}
		if (!m_PlayableObjPieces.get_Item(targetIndex).TryGetWorldEntity(out var entityHandle))
		{
			return null;
		}
		return entityHandle;
	}

	private Vector3 CalculateLerpLookAtPoint(float t, Vector3 p0, Vector3 p2, Vector3 p1)
	{
		float num = 1f - t;
		return num * num * p0 + 2f * num * t * p1 + t * t * p2;
	}

	private Vector3 GetMainCameraForwardPos()
	{
		if (m_CameraTactic == null)
		{
			return Vector3.zero;
		}
		CinemachineVirtualCamera cineMachineCamera = m_CameraTactic.cineMachineCamera;
		if (!cineMachineCamera)
		{
			return Vector3.zero;
		}
		Vector3 finalPosition = cineMachineCamera.State.FinalPosition;
		Vector3 vector = cineMachineCamera.State.FinalOrientation * Vector3.forward;
		return finalPosition + vector * 100f;
	}

	private void UpdateCameraAnimation(float deltaTime)
	{
		m_RemainTime -= deltaTime;
		if (CurState == ESpCameraState.ChangeSelect)
		{
			float num = Mathf.Clamp01((m_Duration - m_RemainTime) / m_Duration);
			float per = m_ChangeSelectRoteAngleCurve?.Evaluate(num) ?? num;
			UpdateChangeSelectState(per);
		}
		if (m_RemainTime < 0f)
		{
			ESpCameraState curState = CurState;
			if (curState == ESpCameraState.Enter || curState == ESpCameraState.ChangeSelect)
			{
				TransitionToIdleState();
			}
			else
			{
				CurState = ESpCameraState.None;
			}
			m_RemainTime = 0f;
		}
	}

	private void SetAnimState(float duration)
	{
		m_Duration = duration;
		m_RemainTime = duration;
	}

	private void OnCameraStateEnter()
	{
		m_IsEndCamera = false;
		SetupEnterCameraParams();
		SetAnimState(m_PetCatchEnterCameraDuration);
	}

	private void OnCameraStateChangeSelect()
	{
		SetupChangeSelectCameraParams();
		SetAnimState(m_ChangeSelectDuration);
	}

	private void OnCameraStateShoot()
	{
		SetAnimState(m_ShootDuration);
	}

	private void OnCameraStateExit()
	{
		ExitShatteredPlatformCamera();
	}

	private void UpdateChangeSelectState(float per)
	{
		Vector3 pos = CalculateLerpLookAtPoint(per, m_ChangeSelectStarLookPos, m_ChangeSelectEndLookPos, m_ChangeSelectLerpLookPos);
		m_CameraTactic.ChangeSelectLookAt(pos);
	}

	private void SetupEnterCameraParams()
	{
		AliveEntity entity = GetHeroEntity.GetEntity<AliveEntity>();
		m_CameraTactic.InitFollow(entity.model.GetTransform("Head"), entity.characterMovement.height);
		m_CameraTactic.InitLookAt(m_TargetSelector.CurrentTarget, GetCameraInitForward());
		m_CameraTactic.SetEnabled(isEnable: true);
	}

	private Vector3 GetCameraInitForward()
	{
		IReadOnlyList<Transform> allTargets = m_TargetSelector.GetAllTargets();
		int count = allTargets.Count;
		Vector3 zero = Vector3.zero;
		foreach (Transform item in allTargets)
		{
			zero += item.position;
		}
		return zero / count;
	}

	private void SetupChangeSelectCameraParams()
	{
		if ((bool)m_TargetSelector.CurrentTarget)
		{
			RelativeTransform transform = GetHeroData.transform;
			Vector3 position = m_TargetSelector.CurrentTarget.position;
			m_ChangeSelectStarLookPos = m_CameraTactic.GetLookAt().position;
			m_ChangeSelectEndLookDir = (position - transform.worldPosition).toXZ();
			m_ChangeSelectEndLookPos = position;
			m_ChangeSelectAngle = Quaternion.Angle(transform.rotation, Quaternion.LookRotation(m_ChangeSelectEndLookDir));
			m_ChangeSelectDuration = m_ChangeSelectAngle / m_RotateAngleVelocity;
			m_ChangeSelectDuration = math.clamp(m_ChangeSelectDuration, 0.2f, 0.8f);
			m_ChangeSelectAxis = transform.up;
			if (Vector3.Cross(transform.rotation * Vector3.forward, m_ChangeSelectEndLookDir).y < 0f)
			{
				m_ChangeSelectAxis = -m_ChangeSelectAxis;
			}
			Vector3 vector = (m_ChangeSelectStarLookPos + position) / 2f;
			Vector3 vector2 = transform.rotation * Vector3.forward;
			Vector3 vector3 = Quaternion.AngleAxis(m_ChangeSelectAngle / 2f, m_ChangeSelectAxis) * vector2;
			m_ChangeSelectLerpLookPos = vector + vector3 * (10f * (m_ChangeSelectAngle / 180f));
		}
	}

	private void ExitShatteredPlatformCamera()
	{
		if (!m_IsEndCamera)
		{
			m_IsEndCamera = true;
			m_CameraTactic.SetLookAtNull();
			m_CameraTactic.SetEnabled(isEnable: false);
			CameraManager.GetTactics(ECameraType.NewWorld).pov.m_HorizontalAxis.Value = EntityManager.ControllingEntity.entity.transform.rotation.eulerAngles.y;
			LookAtCameraTacticsManager.SetForbidLockLook(forbid: false, closeLookAt: false);
		}
	}
}
