using Azur.Gameplay.Task;
using Cinemachine;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class TaskCameraGazePoseApplier
{
	private const float DIR_EPSILON = 1E-08f;

	private readonly CinemachineVirtualCamera m_Camera;

	private readonly Transform m_AnchorParent;

	private readonly CinemachinePOV m_Pov;

	private readonly CinemachineFramingTransposer m_Transposer;

	private readonly WorldCinemachineCollider m_Collider;

	private GameObject m_LookAtAnchor;

	private bool m_BodyComponentsSuppressed;

	public TaskCameraGazePoseApplier(CinemachineVirtualCamera camera, Transform anchorParent, CinemachinePOV pov, CinemachineFramingTransposer transposer, WorldCinemachineCollider collider)
	{
		m_Camera = camera;
		m_AnchorParent = anchorParent;
		m_Pov = pov;
		m_Transposer = transposer;
		m_Collider = collider;
	}

	public void PrepareSessionStart(TaskCameraGazeSession session)
	{
		ResolveLookAtContext(session);
		session.fixedPlayerRelativeOffset = TaskCameraGazeBoomCalculator.ComputeBoomOffsetByLookAtRay(session.mainTransform, session.lookAtWorld, session.gazeData.boomArmLength, session.gazeData.boomArmHeight, session.gazeData.boomYawDegrees);
		session.hasFixedPlayerRelativeOffset = true;
		CaptureEnterFromPose(session);
		EnsureLookAtAnchor();
		UpdateLookAtAnchor(session);
		Apply(session, 0f);
	}

	public void Apply(TaskCameraGazeSession session, float dt)
	{
		if (!(m_Camera == null) && session.gazeData != null && !(session.mainTransform == null))
		{
			SuppressCinemachineBody();
			ResolveLookAtContext(session);
			UpdateLookAtAnchor(session);
			if (!session.hasFixedPlayerRelativeOffset)
			{
				session.fixedPlayerRelativeOffset = TaskCameraGazeBoomCalculator.ComputeBoomOffsetByLookAtRay(session.mainTransform, session.lookAtWorld, session.gazeData.boomArmLength, session.gazeData.boomArmHeight, session.gazeData.boomYawDegrees);
				session.hasFixedPlayerRelativeOffset = true;
			}
			Vector3 vector = session.mainTransform.position + session.fixedPlayerRelativeOffset;
			Vector3 vector2 = vector - session.lookAtWorld;
			vector2.y = 0f;
			if (vector2.sqrMagnitude <= 1E-08f)
			{
				vector2 = -session.mainTransform.forward;
			}
			float protectRadius = Mathf.Max(0f, session.gazeData.protectRadius);
			Vector3 referenceCameraPos = ((m_Camera != null) ? m_Camera.transform.position : vector);
			Vector3 cameraPosition = TaskCameraGazeProtectRing.Solve(ref session.protect, vector, session.lookAtWorld, protectRadius, referenceCameraPos, vector2.normalized, dt);
			Quaternion cameraRotation = TaskCameraGazeBoomCalculator.ComputeLookAtRotation(cameraPosition, session.lookAtWorld, session.mainTransform.rotation);
			ApplyEnterBlendIfNeeded(session, ref cameraPosition, ref cameraRotation);
			m_Camera.transform.SetPositionAndRotation(cameraPosition, cameraRotation);
		}
	}

	public void EndSession()
	{
		RestoreCinemachineBody();
		DestroyLookAtAnchor();
	}

	public void OnSwitchEnter()
	{
		SuppressCinemachineBody();
	}

	private void CaptureEnterFromPose(TaskCameraGazeSession session)
	{
		if (m_Camera != null && m_Camera.enabled)
		{
			Transform transform = m_Camera.transform;
			session.hasEnterFromPose = true;
			session.enterFromPosition = transform.position;
			session.enterFromRotation = transform.rotation;
		}
		else
		{
			session.hasEnterFromPose = false;
			session.enterFromPosition = default;
			session.enterFromRotation = Quaternion.identity;
		}
	}

	private void ApplyEnterBlendIfNeeded(TaskCameraGazeSession session, ref Vector3 cameraPosition, ref Quaternion cameraRotation)
	{
		if (session.phase == TaskCameraGazePhase.Enter && session.hasEnterFromPose)
		{
			float num = Mathf.Max(0f, session.gazeData.enterDuration);
			if (!(num <= 0f))
			{
				float t = TaskCameraGazeBoomCalculator.EvaluateBlend01(session.phaseElapsed / num, (CinemachineBlendDefinition.Style)session.gazeData.enterBlendStyle);
				cameraPosition = Vector3.LerpUnclamped(session.enterFromPosition, cameraPosition, t);
				cameraRotation = Quaternion.SlerpUnclamped(session.enterFromRotation, cameraRotation, t);
			}
		}
	}

	private void EnsureLookAtAnchor()
	{
		if (!(m_LookAtAnchor != null))
		{
			m_LookAtAnchor = new GameObject("TaskWorldCameraGaze_LookAt");
			if (m_AnchorParent != null)
			{
				m_LookAtAnchor.transform.SetParent(m_AnchorParent, worldPositionStays: false);
			}
		}
	}

	private void UpdateLookAtAnchor(TaskCameraGazeSession session)
	{
		if (!(m_LookAtAnchor == null) && session.gazeData != null)
		{
			if (m_LookAtAnchor.transform.parent == null)
			{
				m_LookAtAnchor.transform.position = session.lookAtWorld;
			}
			session.lookAtWorld = m_LookAtAnchor.transform.position;
		}
	}

	private static bool IsTransformValid(Transform target)
	{
		if (target != null && target.gameObject != null)
		{
			return target.gameObject.activeInHierarchy;
		}
		return false;
	}

	private bool TryResolveLookAtFromCache(TaskCameraGazeSession session, out Vector3 lookAtWorld)
	{
		lookAtWorld = default;
		if (!session.hasFollowTarget)
		{
			return false;
		}
		if (!IsTransformValid(session.followTarget))
		{
			session.ClearFollowTargetCache();
			return false;
		}
		lookAtWorld = session.followTarget.position + Vector3.up * session.followHeightOffset;
		return true;
	}

	private void ResolveLookAtContext(TaskCameraGazeSession session)
	{
		if (session.gazeData == null)
		{
			return;
		}
		Transform followTarget;
		Vector3 lookAtWorld2;
		if (TryResolveLookAtFromCache(session, out var lookAtWorld))
		{
			session.lookAtWorld = lookAtWorld;
			AttachLookAtAnchorToTarget(session.followTarget, session.followHeightOffset);
		}
		else if (TaskCameraGazeLookAtResolver.TryResolveNpcFollowTarget(session.gazeData, session.taskId, session.taskCore, out followTarget, out lookAtWorld2))
		{
			session.followTarget = followTarget;
			session.followHeightOffset = session.gazeData.lookAtHeightOffset;
			session.hasFollowTarget = true;
			session.lookAtWorld = lookAtWorld2;
			AttachLookAtAnchorToTarget(followTarget, session.followHeightOffset);
		}
		else
		{
			session.ClearFollowTargetCache();
			if (TaskCameraGazeLookAtResolver.TryResolveLookAtWorldPosition(session.gazeData, session.taskId, session.taskCore, out lookAtWorld2))
			{
				AttachLookAtAnchorToTarget(null, 0f);
				session.lookAtWorld = lookAtWorld2;
			}
		}
	}

	private void SuppressCinemachineBody()
	{
		if (!m_BodyComponentsSuppressed && !(m_Camera == null))
		{
			m_Camera.Follow = null;
			m_Camera.LookAt = null;
			if (m_Pov != null)
			{
				m_Pov.enabled = false;
			}
			if (m_Transposer != null)
			{
				m_Transposer.enabled = false;
			}
			if (m_Collider != null)
			{
				m_Collider.enabled = false;
			}
			m_BodyComponentsSuppressed = true;
		}
	}

	private void RestoreCinemachineBody()
	{
		if (m_BodyComponentsSuppressed)
		{
			if (m_Pov != null)
			{
				m_Pov.enabled = true;
			}
			if (m_Transposer != null)
			{
				m_Transposer.enabled = true;
			}
			if (m_Collider != null)
			{
				m_Collider.enabled = true;
			}
			m_BodyComponentsSuppressed = false;
		}
	}

	private void DestroyLookAtAnchor()
	{
		if (!(m_LookAtAnchor == null))
		{
			Object.Destroy(m_LookAtAnchor);
			m_LookAtAnchor = null;
		}
	}

	private void AttachLookAtAnchorToTarget(Transform followTarget, float heightOffset)
	{
		if (m_LookAtAnchor == null)
		{
			return;
		}
		if (followTarget == null)
		{
			if (m_LookAtAnchor.transform.parent != null)
			{
				m_LookAtAnchor.transform.SetParent(null, worldPositionStays: true);
			}
			return;
		}
		if (m_LookAtAnchor.transform.parent != followTarget)
		{
			m_LookAtAnchor.transform.SetParent(followTarget, worldPositionStays: false);
		}
		m_LookAtAnchor.transform.localPosition = Vector3.up * heightOffset;
		m_LookAtAnchor.transform.localRotation = Quaternion.identity;
	}
}
