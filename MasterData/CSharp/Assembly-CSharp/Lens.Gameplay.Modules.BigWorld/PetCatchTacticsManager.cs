using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Cinemachine;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchTacticsManager : NewCameraTacticsBase
{
	private GameObject m_petCatchLookAtNode;

	private float m_upOffset;

	private PetCatchCameraConfig m_Config;

	private Transform m_FollowingBone;

	private float m_CharaCterHeight;

	private float VerticalArmFix;

	private float X_SENSITIVE = 0.05f;

	private float Y_SENSITIVE = 0.05f;

	private float Y_UPLIMIT_ANGLE = 35f;

	private float Y_DOWNLIMIT_ANGLE = 30f;

	private float m_UpLimitCos;

	private float m_UpLimitSin;

	private float m_DownLimitCos;

	private float m_DownLimitSin;

	private int m_LockDoneTimerId;

	private float LOCK_ESCAPE_TIME = 1.5f;

	private bool m_ProviderLock;

	private bool m_CameraControlLock;

	public float ScreenCirclePercent => m_Config.ScreenCirclePercent;

	public bool IsProviderLock => m_ProviderLock;

	protected override void InitializeComponent()
	{
		base.InitializeComponent();
		inputProvider = cinemachineCameraPrefab.GetOrAddComponent<VirtualCameraInputProvider>();
		m_Config = cinemachineCameraPrefab.GetComponent<PetCatchCameraConfig>();
		m_Config.Init(this);
		if (m_petCatchLookAtNode == null)
		{
			m_petCatchLookAtNode = new GameObject("PetCatchLookAtNode");
			m_petCatchLookAtNode.transform.SetParent(CameraManager.GetCameraNode().transform);
		}
		DefaultCameraPriorityType = ECameraPriorityType.PetCatchCamera;
		ApplyConfig();
	}

	public void ApplyConfig()
	{
		CalculateVerticalFix(m_FollowingBone, m_CharaCterHeight);
		LOCK_ESCAPE_TIME = m_Config.LockEscapeDuration;
		X_SENSITIVE = m_Config.X_SENSITIVE;
		Y_SENSITIVE = m_Config.Y_SENSITIVE;
		Y_UPLIMIT_ANGLE = m_Config.CameraUpLimit;
		Y_DOWNLIMIT_ANGLE = m_Config.CameraDownLimit;
		m_UpLimitCos = math.cos(Y_UPLIMIT_ANGLE * MathF.PI / 180f);
		m_UpLimitSin = math.sin(Y_UPLIMIT_ANGLE * MathF.PI / 180f);
		m_DownLimitCos = math.cos(Y_DOWNLIMIT_ANGLE * MathF.PI / 180f);
		m_DownLimitSin = math.sin(Y_DOWNLIMIT_ANGLE * MathF.PI / 180f);
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.Follow = followNode.transform;
		ApplyConfig();
		SetTimelineLock(_lock: false);
	}

	public override void OnSwitchExit()
	{
		base.OnSwitchExit();
		EnterLock();
		TimerMgr.instance.Stop(m_LockDoneTimerId);
		m_LockDoneTimerId = 0;
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
		EnterLock();
		TimerMgr.instance.Stop(m_LockDoneTimerId);
		m_LockDoneTimerId = 0;
		m_FollowingBone = null;
	}

	public void SetLookAt(AliveEntity monster, string boneName, float offset)
	{
		m_upOffset = offset;
		Transform transform = monster.model.GetTransform(boneName);
		Vector3 zero = Vector3.zero;
		zero = ((!(transform == null)) ? (transform.position + Vector3.up * offset) : (monster.data.transform.worldPosition + Vector3.up * offset));
		m_petCatchLookAtNode.transform.position = zero;
		cineMachineCamera.LookAt = m_petCatchLookAtNode.transform;
		EnterLock();
	}

	public void SetLookAt(Transform monster, float offset)
	{
		m_upOffset = offset;
		Vector3 position = monster.position + Vector3.up * offset;
		m_petCatchLookAtNode.transform.position = position;
		cineMachineCamera.LookAt = m_petCatchLookAtNode.transform;
		EnterLock();
	}

	public void SetLookAtNull()
	{
		cineMachineCamera.LookAt = null;
	}

	public void EnterLock()
	{
		TimerMgr.instance.Stop(m_LockDoneTimerId);
		m_LockDoneTimerId = 0;
		if (!m_ProviderLock)
		{
			m_ProviderLock = true;
		}
	}

	public void ExitLock(float time)
	{
		TimerMgr.instance.Stop(m_LockDoneTimerId);
		m_LockDoneTimerId = 0;
		if (m_ProviderLock)
		{
			m_ProviderLock = false;
		}
	}

	public void OnLockDone()
	{
		if (m_ProviderLock)
		{
			m_LockDoneTimerId = TimerMgr.instance.Once(ExitLock, LOCK_ESCAPE_TIME);
		}
	}

	public void CalculateVerticalFix(Transform bone, float charaHeight)
	{
		m_FollowingBone = bone;
		m_CharaCterHeight = charaHeight;
		VerticalArmFix = m_CharaCterHeight * m_Config.VerticaldFixed;
	}

	public float GetVerticalArmLength()
	{
		Vector3 followBonePos = GetFollowBonePos();
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("EntityManager.ControllingEntity is null", ELogModule.PetCatch);
			return 0f;
		}
		return followBonePos.y - entity.transform.position.y + VerticalArmFix;
	}

	public void SetCameraDis(float dis)
	{
	}

	public GameObject GetPetCatchLookAtNode()
	{
		return m_petCatchLookAtNode;
	}

	public Vector3 GetPetCatchLookAtPosNoOffset()
	{
		return m_petCatchLookAtNode.transform.position - Vector3.up * m_upOffset;
	}

	public void RemoveBodyCinemachineComponent()
	{
		cineMachineCamera.DestroyCinemachineComponent<Cinemachine3rdPersonFollow>();
	}

	public void AddBodyCinemachineComponent()
	{
	}

	public void SetTimelineLock(bool _lock = true)
	{
		m_CameraControlLock = _lock;
	}

	public override void UpdateNode()
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || cineMachineCamera.Follow == null || cineMachineCamera.LookAt == null)
		{
			return;
		}
		Vector3 vector = GetFollowBonePos() + Vector3.up * VerticalArmFix;
		if (m_ProviderLock || !AzurWorld.PetCatchManagerMgr.IsFrameTaskPetCatchSnapShotDone() || !CheckPetCatchStep())
		{
			UpdateLookAtNode();
			cineMachineCamera.Follow.position = aliveEntity.transform.position;
			cineMachineCamera.Follow.rotation = Quaternion.LookRotation(cineMachineCamera.LookAt.transform.position - vector);
		}
		else
		{
			float num = inputProvider.GetAxisValue(0) * CameraManager.globalConfig.petCatcheSensitivity;
			if (InputManager.IsEnableGamePad)
			{
				num = CameraManager.globalConfig.ConvertToGamepadAxisTacticsValue(num);
			}
			float angle = num * X_SENSITIVE;
			float num2 = inputProvider.GetAxisValue(1) * CameraManager.globalConfig.petCatcheSensitivity;
			if (InputManager.IsEnableGamePad)
			{
				num2 = CameraManager.globalConfig.ConvertToGamepadAxisTacticsValue(num2);
			}
			float num3 = num2 * Y_SENSITIVE;
			if (num != 0f && num2 != 0f)
			{
				AzurWorld.PetCatchManagerMgr.SetPetcatchMoveInputMode(EPetcatchMoveInputMode.MouseMove);
			}
			Vector3 vector2 = cineMachineCamera.LookAt.transform.position - vector;
			float magnitude = vector2.magnitude;
			Vector3 vector3 = vector2.toXZ();
			Vector3 vector4 = Quaternion.AngleAxis(angle, cineMachineCamera.Follow.transform.up) * vector3;
			float num4 = Vector3.Dot(vector3.normalized, vector2.normalized);
			Vector3 axis = Vector3.Cross(vector3, cineMachineCamera.Follow.transform.up);
			Quaternion quaternion2;
			if (vector2.y > 0f && num4 < m_UpLimitCos && num3 >= 0f)
			{
				Quaternion a = Quaternion.FromToRotation(vector3, vector2);
				Quaternion b = Quaternion.AngleAxis(Y_UPLIMIT_ANGLE, axis);
				quaternion2 = Quaternion.Lerp(a, b, 0.3f);
			}
			else if (vector2.y < 0f && num4 < m_DownLimitCos && num3 <= 0f)
			{
				Quaternion a2 = Quaternion.FromToRotation(vector3, vector2);
				Quaternion b2 = Quaternion.AngleAxis(0f - Y_DOWNLIMIT_ANGLE, axis);
				quaternion2 = Quaternion.Lerp(a2, b2, 0.3f);
			}
			else
			{
				if (!(num3 < 0f))
				{
					_ = 0f;
				}
				Vector3 toDirection = Quaternion.AngleAxis(num3, axis) * vector2;
				quaternion2 = Quaternion.FromToRotation(vector3, toDirection);
				float num5 = Vector3.Dot(vector3.normalized, toDirection.normalized);
				if (toDirection.y > 0f && num5 < m_UpLimitCos)
				{
					Vector3 toDirection2 = (Quaternion.AngleAxis(Y_UPLIMIT_ANGLE, axis) * vector3).normalized * magnitude;
					quaternion2 = Quaternion.FromToRotation(vector3, toDirection2);
				}
				else if (toDirection.y < 0f && num5 < m_DownLimitCos)
				{
					Vector3 toDirection3 = (Quaternion.AngleAxis(0f - Y_DOWNLIMIT_ANGLE, axis) * vector3).normalized * magnitude;
					quaternion2 = Quaternion.FromToRotation(vector3, toDirection3);
				}
			}
			Vector3 vector5 = quaternion2 * vector4.normalized * magnitude;
			cineMachineCamera.LookAt.transform.position = vector5 + vector;
			cineMachineCamera.Follow.rotation = Quaternion.LookRotation(vector5);
		}
		if (!m_CameraControlLock)
		{
			cineMachineCamera.transform.position = vector + cineMachineCamera.Follow.rotation * m_Config.CameraShoulderOffset;
		}
	}

	private bool CheckPetCatchStep()
	{
		HeroEntity entity = EntityManager.ControllingEntity.GetEntity<HeroEntity>();
		if (entity == null)
		{
			return false;
		}
		if (entity.data.catchProperty.heroCatchState == HeroCatchState.NoSelect || entity.data.catchProperty.heroCatchState == HeroCatchState.Catching)
		{
			return true;
		}
		return false;
	}

	private Vector3 GetFollowBonePos()
	{
		if (m_FollowingBone != null)
		{
			return m_FollowingBone.position;
		}
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("EntityManager.ControllingEntity is null", ELogModule.PetCatch);
			return Vector3.zero;
		}
		return entity.transform.position + m_CharaCterHeight * Vector3.up;
	}
}
