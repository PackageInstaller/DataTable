using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.ShatteredPlatform;

public class ShatteredPlatformTacticsManager : NewCameraTacticsBase, IMidiShootStateControl
{
	private ShatteredPlatformCameraConfig m_Config;

	private Transform m_LookAt;

	private Transform m_Follow;

	private float m_RoleHeight;

	private float m_UpLimitCos;

	private float m_DownLimitCos;

	private int m_LockTimer;

	private Vector3 m_InitialForward;

	private bool m_HasInitialForward;

	private Vector3 m_CameraOffset;

	public float ScreenCircleRatio => m_Config.ScreenCircleRatio;

	public bool providerLock { get; private set; }

	private Vector3 CameraOffset
	{
		get
		{
			if (!m_Config)
			{
				return Vector3.zero;
			}
			return m_Config.CameraShoulderOffset;
		}
	}

	protected override void InitializeComponent()
	{
		base.InitializeComponent();
		inputProvider = cinemachineCameraPrefab.GetOrAddComponent<VirtualCameraInputProvider>();
		m_Config = cinemachineCameraPrefab.GetComponent<ShatteredPlatformCameraConfig>();
		m_Config.Init(this, m_CameraOffset);
		if (!m_LookAt)
		{
			GameObject gameObject = new GameObject("ShatteredPlatformLookAtNode");
			gameObject.transform.SetParent(CameraManager.GetCameraNode().transform);
			m_LookAt = gameObject.transform;
		}
		DefaultCameraPriorityType = ECameraPriorityType.PetCatchCamera;
		ApplyConfig();
	}

	public void ApplyConfig()
	{
		m_UpLimitCos = math.cos(m_Config.CameraUpLimit * MathF.PI / 180f);
		m_DownLimitCos = math.cos(m_Config.CameraDownLimit * MathF.PI / 180f);
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		EnterLock();
		cineMachineCamera.Follow = CameraManager.GetFollowNode().transform;
		ApplyConfig();
	}

	public override void OnSwitchExit()
	{
		base.OnSwitchExit();
		m_HasInitialForward = false;
		m_CameraOffset = Vector3.zero;
		ExitLock();
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
		m_Follow = null;
	}

	public override void Dispose()
	{
		base.Dispose();
		CleanupLookAtNode();
	}

	public override void OnReset()
	{
		base.OnReset();
		CleanupLookAtNode();
	}

	private void CleanupLookAtNode()
	{
		TimerMgr.instance.Stop(m_LockTimer);
		m_LockTimer = 0;
		providerLock = false;
		if ((bool)m_LookAt)
		{
			UnityEngine.Object.Destroy(m_LookAt.gameObject);
			m_LookAt = null;
		}
		m_Follow = null;
		m_Config = null;
		m_HasInitialForward = false;
	}

	public void EnterLock()
	{
		TimerMgr.instance.Stop(m_LockTimer);
		m_LockTimer = 0;
		providerLock = true;
	}

	private void ExitLock(float time = 0f)
	{
		TimerMgr.instance.Stop(m_LockTimer);
		m_LockTimer = 0;
		providerLock = false;
	}

	public void OnLockDone()
	{
		if (providerLock)
		{
			m_LockTimer = TimerMgr.instance.Once(ExitLock, m_Config.LockEscapeDuration);
		}
	}

	public void InitCameraOffset(Vector3 cameraOffset)
	{
		m_CameraOffset = cameraOffset;
		m_Config?.Init(this, m_CameraOffset);
	}

	public void InitLookAt(Transform monster, Vector3 cameraInitForward)
	{
		Vector3 position = monster?.position ?? Vector3.zero;
		m_LookAt.position = position;
		cineMachineCamera.LookAt = m_LookAt;
		Vector3 vector = m_Follow.position + Vector3.up * (m_RoleHeight * m_Config.characterHeightWeight);
		cineMachineCamera.transform.position = vector + CameraOffset;
		m_InitialForward = (cameraInitForward - vector).toXZ().normalized;
		m_HasInitialForward = true;
	}

	public void ChangeSelectLookAt(Vector3 pos)
	{
		m_LookAt.position = pos;
		cineMachineCamera.LookAt = m_LookAt;
	}

	public void SetLookAtNull()
	{
		cineMachineCamera.LookAt = null;
	}

	public void InitFollow(Transform follow, float charaHeight)
	{
		m_Follow = follow;
		m_RoleHeight = charaHeight;
	}

	public Transform GetLookAt()
	{
		return m_LookAt;
	}

	void IMidiShootStateControl.SetEntityAimPoint(EntityHandle entity, Vector3 aimPoint, EntityHandle target)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		entity2.data.SetAimPosition(aimPoint);
		entity2.data.SetLockTarget(target);
	}

	void IMidiShootStateControl.AimSkillCast(EntityHandle entity, int skillId)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skillId;
		entity2?.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
	}

	void IMidiShootStateControl.ShotSkillCast(EntityHandle entity, int skillId)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = true;
		skillStopTransmitArgs.nextSkillId = skillId;
		entity2?.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
	}

	void IMidiShootStateControl.AimStop(EntityHandle entity)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		using SkillStopTransmitArgs args = ClassManager.Get<SkillStopTransmitArgs>();
		entity2?.Transmit(ETransmitType.SkillStop, args);
	}

	public override void UpdateNode()
	{
		if (!cineMachineCamera.Follow || !cineMachineCamera.LookAt)
		{
			return;
		}
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		if (CameraManager.showCursor || CameraManager.IsForbidInput)
		{
			UIListenerMiddleware uiListenerMiddleware = UIManager.uiListenerMiddleware;
			if (uiListenerMiddleware == null || !uiListenerMiddleware.CheckCameraLockExcept("pageMidiShoot"))
			{
				InputManager.SetCameraFollowMouse(isFollow: true);
			}
		}
		Vector3 vector = m_Follow.position + Vector3.up * (m_RoleHeight * m_Config.characterHeightWeight);
		cineMachineCamera.Follow.position = aliveEntity.transform.position;
		if (!providerLock)
		{
			float num = inputProvider.GetAxisValue(0);
			float num2 = inputProvider.GetAxisValue(1);
			if (InputManager.IsEnableGamePad)
			{
				num = CameraManager.globalConfig.ConvertToGamepadAxisTacticsValue(num);
				num2 = CameraManager.globalConfig.ConvertToGamepadAxisTacticsValue(num2);
			}
			float num3 = num * m_Config.XSensitive;
			float num4 = num2 * m_Config.YSensitive;
			if (!Mathf.Approximately(num3, 0f) || !Mathf.Approximately(num4, 0f))
			{
				UpdateCameraByInput(num3, num4, vector);
			}
		}
		else
		{
			inputProvider.GetAxisValue(0);
			inputProvider.GetAxisValue(1);
		}
		cineMachineCamera.transform.position = vector + CameraOffset;
	}

	private void UpdateCameraByInput(float deltaXAngle, float deltaYAngle, Vector3 rotateCenter)
	{
		Vector3 vector = cineMachineCamera.LookAt.transform.position - rotateCenter;
		float magnitude = vector.magnitude;
		Vector3 vector2 = vector.toXZ();
		float angle = deltaXAngle;
		if (m_HasInitialForward)
		{
			float num = Vector3.SignedAngle(m_InitialForward, vector2.normalized, Vector3.up);
			angle = Mathf.Clamp(num + deltaXAngle, 0f - m_Config.TurnLeftLimit, m_Config.TurnRightLimit) - num;
		}
		Vector3 vector3 = Quaternion.AngleAxis(angle, cineMachineCamera.Follow.transform.up) * vector2;
		float num2 = Vector3.Dot(vector2.normalized, vector.normalized);
		Vector3 axis = Vector3.Cross(vector2, cineMachineCamera.Follow.transform.up);
		Quaternion quaternion2;
		if (vector.y > 0f && num2 < m_UpLimitCos && deltaYAngle >= 0f)
		{
			Quaternion a = Quaternion.FromToRotation(vector2, vector);
			Quaternion b = Quaternion.AngleAxis(m_Config.CameraUpLimit, axis);
			quaternion2 = Quaternion.Lerp(a, b, 0.3f);
		}
		else if (vector.y < 0f && num2 < m_DownLimitCos && deltaYAngle <= 0f)
		{
			Quaternion a2 = Quaternion.FromToRotation(vector2, vector);
			Quaternion b2 = Quaternion.AngleAxis(0f - m_Config.CameraDownLimit, axis);
			quaternion2 = Quaternion.Lerp(a2, b2, 0.3f);
		}
		else
		{
			Vector3 toDirection = Quaternion.AngleAxis(deltaYAngle, axis) * vector;
			quaternion2 = Quaternion.FromToRotation(vector2, toDirection);
			float num3 = Vector3.Dot(vector2.normalized, toDirection.normalized);
			if (toDirection.y > 0f && num3 < m_UpLimitCos)
			{
				Vector3 toDirection2 = (Quaternion.AngleAxis(m_Config.CameraUpLimit, axis) * vector2).normalized * magnitude;
				quaternion2 = Quaternion.FromToRotation(vector2, toDirection2);
			}
			else if (toDirection.y < 0f && num3 < m_DownLimitCos)
			{
				Vector3 toDirection3 = (Quaternion.AngleAxis(0f - m_Config.CameraDownLimit, axis) * vector2).normalized * magnitude;
				quaternion2 = Quaternion.FromToRotation(vector2, toDirection3);
			}
		}
		Vector3 vector4 = quaternion2 * vector3.normalized * magnitude;
		cineMachineCamera.LookAt.transform.position = vector4 + rotateCenter;
		cineMachineCamera.Follow.rotation = Quaternion.LookRotation(vector4);
	}
}
