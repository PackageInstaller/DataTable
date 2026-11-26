using System.Collections.Generic;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class Fake2DCameraTacticsManager : NewCameraTacticsBase
{
	private List<Vector3> m_bounds;

	private bool m_lock;

	private bool m_isRight;

	private bool m_isFusion;

	private float m_remainTime;

	private float m_maxTime;

	private float m_oFov;

	private float m_tFov;

	private float m_oCameraDistance;

	private float m_tCameraDistance;

	private MyCurve m_curves;

	private float m_defaultFov;

	private float m_defaultCameraDistance;

	private Vector3 m_defaultOffset;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = true)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.LookAt = lookAtNode.transform;
		cineMachineCamera.Follow = followNode.transform;
		DefaultCameraPriorityType = ECameraPriorityType.UltimateSkillCamera;
		m_bounds = new List<Vector3>();
		m_curves = MyCurve.liner;
		m_defaultFov = cineMachineCamera.m_Lens.FieldOfView;
		m_defaultCameraDistance = transposer.m_CameraDistance;
		m_defaultOffset = transposer.m_TrackedObjectOffset;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_bounds.Clear();
		m_lock = false;
		m_isRight = false;
		m_isFusion = false;
		m_remainTime = 0f;
		m_maxTime = 0f;
		m_oFov = 0f;
		m_tFov = 0f;
		m_oCameraDistance = 0f;
		m_tCameraDistance = 0f;
		m_defaultFov = 0f;
		m_defaultCameraDistance = 0f;
		m_defaultOffset = Vector3.zero;
	}

	public override void Update()
	{
		base.Update();
		if (m_bounds.Count <= 0)
		{
			return;
		}
		if (!m_lock)
		{
			foreach (Vector3 bound in m_bounds)
			{
				Vector3 vector = CameraManager.mainCamera.WorldToViewportPoint(bound);
				if (vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f && vector.z > 0f)
				{
					m_lock = true;
					m_isRight = vector.x > 0.5f;
					transposer.m_DeadZoneWidth = 2f;
					transposer.m_DeadZoneHeight = 2f;
					transposer.m_SoftZoneWidth = 2f;
					transposer.m_SoftZoneHeight = 2f;
					break;
				}
			}
		}
		else
		{
			Vector3 position = CameraManager.GetFollowNode().transform.position + transposer.m_TrackedObjectOffset;
			Vector3 vector2 = CameraManager.mainCamera.WorldToViewportPoint(position);
			if ((m_isRight && vector2.x < 0.5f) || (!m_isRight && vector2.x > 0.5f))
			{
				m_lock = false;
				transposer.m_DeadZoneWidth = 0f;
				transposer.m_DeadZoneHeight = 0f;
				transposer.m_SoftZoneWidth = 0f;
				transposer.m_SoftZoneHeight = 0f;
			}
		}
		if (m_isFusion)
		{
			ChangeParamUpdate();
		}
	}

	private void ChangeParamUpdate()
	{
		m_remainTime += TimeManager.globalDeltaTime;
		if (m_remainTime >= m_maxTime)
		{
			SetCameraFov(m_tFov);
			SetCameraDis(m_tCameraDistance);
			m_isFusion = false;
			return;
		}
		float num = m_remainTime / m_maxTime;
		MyFloat myFloat = m_curves.Evaluate(num);
		MyFloat myFloat2 = m_oFov + (m_tFov - m_oFov) * myFloat;
		SetCameraFov(myFloat2);
		MyFloat myFloat3 = m_oCameraDistance + (m_tCameraDistance - m_oCameraDistance) * myFloat;
		SetCameraDis(myFloat3);
	}

	public override void UpdateLookAtNode()
	{
		Transform followTransform = CameraManager.GetFollowTransform();
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		if (followTransform == null)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null)
			{
				lookAtNode.transform.position = Vector3.SmoothDamp(lookAtNode.transform.position, controllingEntity.entity.transform.position, ref m_LookAtSmoothSpeed, CameraManager.lookAtLerpSpeed);
			}
		}
		else
		{
			lookAtNode.transform.position = followTransform.position;
		}
	}

	public override void UpdateFollowNode()
	{
		Transform followTransform = CameraManager.GetFollowTransform();
		GameObject followNode = CameraManager.GetFollowNode();
		if (followTransform == null)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null)
			{
				_ = Vector3.zero;
				followNode.transform.position = Vector3.SmoothDamp(followNode.transform.position, controllingEntity.entity.transform.position, ref m_FollowSmoothSpeed, CameraManager.lookAtLerpSpeed);
			}
		}
		else
		{
			followNode.transform.position = followTransform.position;
		}
	}

	public static void EnterFake2DCamera(float angle = 0f, float distance = 0f, float fov = 0f)
	{
		Fake2DCameraTacticsManager fake2DCameraTacticsManager = (CameraManager.GetTactics(ECameraType.Fake2D) as Fake2DCameraTacticsManager) ?? CameraManager.CreateTactics<Fake2DCameraTacticsManager>(ECameraType.Fake2D);
		if (fov > 0f)
		{
			fake2DCameraTacticsManager.SetCameraFov(fov);
		}
		if (distance > 0f)
		{
			fake2DCameraTacticsManager.SetCameraDis(distance);
		}
		if (angle != 0f)
		{
			fake2DCameraTacticsManager.rotation = Quaternion.Euler(0f, angle, 0f);
		}
		fake2DCameraTacticsManager.SetEnabled(isEnable: true);
	}

	public static void ExitFake2DCamera()
	{
		(CameraManager.GetTactics(ECameraType.Fake2D) as Fake2DCameraTacticsManager)?.SetEnabled(isEnable: false);
	}

	public static void ChangeFake2DParam(float fov = 0f, float distance = 0f, float time = 0f)
	{
		(CameraManager.GetTactics(ECameraType.Fake2D) as Fake2DCameraTacticsManager)?.ChangeCameraParam(fov, distance, time);
	}

	public static void ResetFake2DParam(float time = 0f)
	{
		if (CameraManager.GetTactics(ECameraType.Fake2D) is Fake2DCameraTacticsManager fake2DCameraTacticsManager)
		{
			fake2DCameraTacticsManager.ChangeCameraParam(fake2DCameraTacticsManager.m_defaultFov, fake2DCameraTacticsManager.m_defaultCameraDistance, time);
		}
	}

	public static void ChangeFake2DOffset(Vector3 offset)
	{
		(CameraManager.GetTactics(ECameraType.Fake2D) as Fake2DCameraTacticsManager)?.ChangeOffset(offset);
	}

	private void ChangeCameraParam(float fov = 0f, float distance = 0f, float time = 0f)
	{
		if (fov != 0f || distance != 0f)
		{
			if (fov > 0f)
			{
				m_tFov = fov;
				m_oFov = cineMachineCamera.m_Lens.FieldOfView;
			}
			if (distance > 0f)
			{
				m_tCameraDistance = distance;
				m_oCameraDistance = transposer.m_CameraDistance;
			}
			m_maxTime = time;
			m_isFusion = true;
		}
	}

	private void ChangeOffset(Vector3 offset)
	{
		transposer.m_TrackedObjectOffset = offset;
	}

	public static void AddBoundsPoint(Vector3 position)
	{
		(CameraManager.GetTactics(ECameraType.Fake2D) as Fake2DCameraTacticsManager)?.AddLockPoint(position);
	}

	public static void RemoveBoundsPoint(Vector3 position)
	{
		(CameraManager.GetTactics(ECameraType.Fake2D) as Fake2DCameraTacticsManager)?.RemoveLockPoint(position);
	}

	private void AddLockPoint(Vector3 position)
	{
		if (!m_bounds.Contains(position))
		{
			m_bounds.Add(position);
		}
	}

	private void RemoveLockPoint(Vector3 position)
	{
		m_bounds.Remove(position);
		if (!m_lock)
		{
			return;
		}
		if (m_bounds.Count <= 0)
		{
			m_lock = false;
			transposer.m_DeadZoneWidth = 0f;
			transposer.m_DeadZoneHeight = 0f;
			transposer.m_SoftZoneWidth = 0f;
			transposer.m_SoftZoneHeight = 0f;
			return;
		}
		bool flag = false;
		foreach (Vector3 bound in m_bounds)
		{
			Vector3 vector = CameraManager.mainCamera.WorldToViewportPoint(bound);
			if (vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f && vector.z > 0f)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_lock = false;
			transposer.m_DeadZoneWidth = 0f;
			transposer.m_DeadZoneHeight = 0f;
			transposer.m_SoftZoneWidth = 0f;
			transposer.m_SoftZoneHeight = 0f;
		}
	}
}
