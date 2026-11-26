using System;
using System.Collections.Generic;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.WorldCommonCamera;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DollyTrackComponent : CameraComponent
{
	private struct PassedPoint
	{
		public int index;

		public float distance;
	}

	private CinemachineVirtualCamera m_VCam;

	private CinemachineTrackedDolly m_TrackedDolly;

	private WorldCameraContext m_Ctx;

	private bool m_Enabled;

	private float m_Speed;

	private bool m_DollyCreatedByMe;

	private Type m_PrevBodyType;

	private bool m_TransitionRunning;

	private float m_TransitionTime;

	private float m_TransitionRemain;

	private MyCurve m_TransitionCurve;

	private float m_OPathPosition;

	private float m_TPathPosition;

	private Vector3 m_OPathOffset;

	private Vector3 m_TPathOffset;

	private int m_LastTransitionUpdateFrame = -1;

	private bool m_HasTransitionTarget;

	private float m_ConfigTransitionPathPosition;

	private Vector3 m_ConfigTransitionPathOffset;

	private float m_ConfigTransitionTime = 1f;

	private MyCurve m_ConfigTransitionCurve;

	private int m_TargetPointIndex = -1;

	private readonly List<PassedPoint> m_PassedPoints = new List<PassedPoint>();

	private bool m_HasLastNativePathPosition;

	private float m_LastNativePathPosition;

	private CinemachinePathBase m_LastPath;

	private DollyTrackPath m_DollyTrackPath;

	private GameObject m_LookAtTargetObject;

	private Transform m_LookAtTargetTransform;

	private Vector3 m_CurrentLookAt;

	private bool m_LookAtInitialized;

	private CinemachineHardLookAt m_HardLookAt;

	private bool m_HardLookAtCreatedByMe;

	public CinemachineTrackedDolly trackedDolly => m_TrackedDolly;

	public float speed => m_Speed;

	public event Action onTransitionCompleted;

	public event Action<int> onTargetPointPassed;

	public override void Init(NewCameraTacticsBase owner, object option)
	{
		base.Init(owner, option);
		m_Ctx = option as WorldCameraContext;
		m_VCam = ((m_Ctx != null) ? m_Ctx.CineMachineCamera : (option as CinemachineVirtualCamera));
		if (m_VCam == null && owner != null)
		{
			m_VCam = owner.GetVirtualCamera();
		}
		if (m_VCam != null)
		{
			m_TrackedDolly = m_VCam.GetCinemachineComponent<CinemachineTrackedDolly>();
		}
	}

	public void Bind(DollyTrackPath path)
	{
		EnsureTrackedDolly();
		if (!(m_TrackedDolly == null))
		{
			m_DollyTrackPath = path;
			m_TrackedDolly.m_Path = path;
			m_LookAtInitialized = false;
			ResetTargetPointState();
			InitLookAtFromCurrentView();
		}
	}

	public void SetEnable(bool isEnable)
	{
		m_Enabled = isEnable;
		if (isEnable)
		{
			EnsureTrackedDolly();
			if (m_Ctx != null)
			{
				m_Ctx.TrackOverride = m_TrackedDolly != null;
			}
			return;
		}
		m_TransitionRunning = false;
		if (m_Ctx != null)
		{
			m_Ctx.TrackOverride = false;
		}
		CleanupLookAtTarget();
		RemoveTrackedDollyIfOwned();
	}

	public void SetSpeed(float speed)
	{
		m_Speed = speed;
	}

	public void SetPathPosition(float pathPosition)
	{
		if (!(m_TrackedDolly == null))
		{
			m_TrackedDolly.m_PathPosition = pathPosition;
			ResetTargetPointState();
			SeedCurrentPathPosition();
		}
	}

	public void SnapLookAtToPath()
	{
		InitLookAtFromCurrentView();
	}

	public void SetPositionUnits(CinemachinePathBase.PositionUnits units)
	{
		if (!(m_TrackedDolly == null))
		{
			m_TrackedDolly.m_PositionUnits = units;
			ResetTargetPointState();
		}
	}

	public void SetPathOffset(Vector3 offset)
	{
		if (!(m_TrackedDolly == null))
		{
			m_TrackedDolly.m_PathOffset = offset;
		}
	}

	public void SetDamping(float x, float y, float z)
	{
		if (!(m_TrackedDolly == null))
		{
			m_TrackedDolly.m_XDamping = x;
			m_TrackedDolly.m_YDamping = y;
			m_TrackedDolly.m_ZDamping = z;
		}
	}

	public void SetCameraUp(CinemachineTrackedDolly.CameraUpMode mode)
	{
		if (!(m_TrackedDolly == null))
		{
			m_TrackedDolly.m_CameraUp = mode;
		}
	}

	public void SetAutoDolly(CinemachineTrackedDolly.AutoDolly autoDolly)
	{
		if (!(m_TrackedDolly == null))
		{
			m_TrackedDolly.m_AutoDolly = autoDolly;
		}
	}

	public void SetTransitionTarget(float targetPathPosition, Vector3 targetPathOffset, float time, MyCurve curve = null)
	{
		m_ConfigTransitionPathPosition = targetPathPosition;
		m_ConfigTransitionPathOffset = targetPathOffset;
		m_ConfigTransitionTime = time;
		m_ConfigTransitionCurve = curve;
		m_HasTransitionTarget = true;
	}

	[Obsolete("DollyTrackComponent now reports every passed waypoint automatically. This method only resets pass detection state.")]
	public void SetTargetPointIndex(int targetPointIndex)
	{
		ResetTargetPointState();
		SeedCurrentPathPosition();
	}

	public void ClearTargetPoint()
	{
		m_TargetPointIndex = -1;
		ResetTargetPointState();
	}

	public void StartTransition()
	{
		if (m_HasTransitionTarget)
		{
			StartTransition(m_ConfigTransitionPathPosition, m_ConfigTransitionPathOffset, m_ConfigTransitionTime, m_ConfigTransitionCurve);
		}
	}

	public void StartTransition(float targetPathPosition, Vector3 targetPathOffset, float time, MyCurve curve = null)
	{
		if (!(m_TrackedDolly == null))
		{
			SeedCurrentPathPosition();
			m_TransitionRunning = true;
			m_TransitionTime = Mathf.Max(0.0001f, time);
			m_TransitionRemain = 0f;
			m_TransitionCurve = curve ?? MyCurve.easeInOutSine;
			m_OPathPosition = m_TrackedDolly.m_PathPosition;
			m_TPathPosition = targetPathPosition;
			m_OPathOffset = m_TrackedDolly.m_PathOffset;
			m_TPathOffset = targetPathOffset;
		}
	}

	public void StopTransition()
	{
		m_TransitionRunning = false;
	}

	public override void Update()
	{
		base.Update();
		if (!(m_Owner is WorldCommonCameraTacticsManager))
		{
			UpdateDolly(TimeManager.globalDeltaTime);
		}
	}

	public override void WorldUpdate(float dt)
	{
		base.WorldUpdate(dt);
		UpdateDolly(dt);
	}

	private void UpdateDolly(float dt)
	{
		if (m_LastTransitionUpdateFrame != Time.frameCount)
		{
			m_LastTransitionUpdateFrame = Time.frameCount;
			UpdateSpeed(dt);
			UpdateTransition(dt);
			UpdateLookAt(dt);
			CheckTargetPointPassed();
		}
	}

	private void UpdateSpeed(float dt)
	{
		if (m_Enabled && !m_TransitionRunning && !(m_TrackedDolly == null) && !Mathf.Approximately(m_Speed, 0f))
		{
			float pos = ((m_DollyTrackPath != null) ? m_DollyTrackPath.ToNativePathUnits(m_TrackedDolly.m_PathPosition, m_TrackedDolly.m_PositionUnits) : m_TrackedDolly.m_PathPosition);
			float num = ((m_DollyTrackPath != null) ? m_DollyTrackPath.EvaluateSpeed(pos) : 1f);
			m_TrackedDolly.m_PathPosition += m_Speed * num * dt;
		}
	}

	private void UpdateTransition(float dt)
	{
		if (m_TransitionRunning && !(m_TrackedDolly == null))
		{
			m_TransitionRemain += dt;
			if (m_TransitionRemain >= m_TransitionTime)
			{
				m_TrackedDolly.m_PathPosition = m_TPathPosition;
				m_TrackedDolly.m_PathOffset = m_TPathOffset;
				m_TransitionRunning = false;
				onTransitionCompleted?.Invoke();
			}
			else
			{
				float num = m_TransitionRemain / m_TransitionTime;
				MyFloat myFloat = m_TransitionCurve.Evaluate(num);
				m_TrackedDolly.m_PathPosition = m_OPathPosition + (m_TPathPosition - m_OPathPosition) * myFloat;
				m_TrackedDolly.m_PathOffset = m_OPathOffset + (m_TPathOffset - m_OPathOffset) * myFloat;
			}
		}
	}

	private void CheckTargetPointPassed()
	{
		if (!m_Enabled || m_TrackedDolly == null)
		{
			ResetTargetPointState();
			return;
		}
		if (!TryGetPathPointData(out var path, out var waypointCount, out var maxPosition))
		{
			ResetTargetPointState();
			return;
		}
		if (m_LastPath != path)
		{
			ResetTargetPointState();
			m_LastPath = path;
		}
		float currentNativePathPosition = GetCurrentNativePathPosition(path);
		if (!m_HasLastNativePathPosition)
		{
			m_LastNativePathPosition = currentNativePathPosition;
			m_HasLastNativePathPosition = true;
		}
		else
		{
			DispatchPassedPoints(m_LastNativePathPosition, currentNativePathPosition, waypointCount, maxPosition, path.Looped);
			m_LastNativePathPosition = currentNativePathPosition;
		}
	}

	private bool TryGetPathPointData(out CinemachinePathBase path, out int waypointCount, out float maxPosition)
	{
		path = m_DollyTrackPath;
		waypointCount = ((m_DollyTrackPath != null && m_DollyTrackPath.m_Waypoints != null) ? m_DollyTrackPath.m_Waypoints.Length : 0);
		maxPosition = ((path != null) ? path.MaxPos : 0f);
		if (waypointCount > 0)
		{
			return maxPosition > 0f;
		}
		return false;
	}

	private void DispatchPassedPoints(float from, float to, int waypointCount, float maxPosition, bool looped)
	{
		m_PassedPoints.Clear();
		for (int i = 0; i < waypointCount; i++)
		{
			AddPassedPointCandidates(from, to, i, maxPosition, looped);
		}
		m_PassedPoints.Sort((PassedPoint left, PassedPoint right) => left.distance.CompareTo(right.distance));
		for (int num = 0; num < m_PassedPoints.Count; num++)
		{
			m_TargetPointIndex = m_PassedPoints.get_Item(num).index;
			onTargetPointPassed?.Invoke(m_TargetPointIndex);
		}
	}

	private float GetCurrentNativePathPosition(CinemachinePathBase path)
	{
		return path.ToNativePathUnits(m_TrackedDolly.m_PathPosition, m_TrackedDolly.m_PositionUnits);
	}

	private void AddPassedPointCandidates(float from, float to, int pointIndex, float maxPosition, bool looped)
	{
		if (Mathf.Approximately(from, to))
		{
			return;
		}
		if (!looped)
		{
			AddPassedPointIfBetween(from, to, pointIndex, pointIndex);
			return;
		}
		float num = Mathf.Min(from, to);
		float num2 = Mathf.Max(from, to);
		int num3 = Mathf.FloorToInt((num - (float)pointIndex) / maxPosition) - 1;
		int num4 = Mathf.CeilToInt((num2 - (float)pointIndex) / maxPosition) + 1;
		for (int i = num3; i <= num4; i++)
		{
			AddPassedPointIfBetween(from, to, pointIndex, (float)pointIndex + (float)i * maxPosition);
		}
	}

	private void AddPassedPointIfBetween(float from, float to, int pointIndex, float candidate)
	{
		if (IsBetween(from, to, candidate))
		{
			m_PassedPoints.Add(new PassedPoint
			{
				index = pointIndex,
				distance = Mathf.Abs(candidate - from)
			});
		}
	}

	private static bool IsBetween(float from, float to, float target)
	{
		if (!(from < to))
		{
			if (target < from)
			{
				return target >= to;
			}
			return false;
		}
		if (target > from)
		{
			return target <= to;
		}
		return false;
	}

	private void SeedCurrentPathPosition()
	{
		if (!m_HasLastNativePathPosition && TryGetPathPointData(out var path, out var _, out var _))
		{
			m_LastPath = path;
			m_LastNativePathPosition = GetCurrentNativePathPosition(path);
			m_HasLastNativePathPosition = true;
		}
	}

	private void ResetTargetPointState()
	{
		m_HasLastNativePathPosition = false;
		m_LastNativePathPosition = 0f;
		m_LastPath = null;
	}

	public override void OnExit()
	{
		base.OnExit();
		m_Enabled = false;
		m_TransitionRunning = false;
	}

	public override void Dispose()
	{
		base.Dispose();
		m_Enabled = false;
		m_TransitionRunning = false;
		if (m_Ctx != null)
		{
			m_Ctx.TrackOverride = false;
		}
		RemoveTrackedDollyIfOwned();
		CleanupLookAtTarget();
		m_DollyTrackPath = null;
		m_TrackedDolly = null;
		m_VCam = null;
		m_Ctx = null;
	}

	private void InitLookAtFromCurrentView()
	{
		if (!(m_DollyTrackPath == null) && !(m_TrackedDolly == null))
		{
			float pos = m_DollyTrackPath.ToNativePathUnits(m_TrackedDolly.m_PathPosition, m_TrackedDolly.m_PositionUnits);
			if (!(m_DollyTrackPath.EvaluateLocalLookAt(pos) == Vector3.zero))
			{
				Vector3 currentLookAt = m_DollyTrackPath.EvaluateLookAt(pos);
				m_CurrentLookAt = currentLookAt;
				m_LookAtInitialized = true;
				EnsureLookAtTarget();
				m_LookAtTargetTransform.position = m_CurrentLookAt;
			}
		}
	}

	private void UpdateLookAt(float dt)
	{
		if (m_DollyTrackPath == null || m_TrackedDolly == null || !m_Enabled)
		{
			return;
		}
		float pos = m_DollyTrackPath.ToNativePathUnits(m_TrackedDolly.m_PathPosition, m_TrackedDolly.m_PositionUnits);
		Vector3 vector = m_DollyTrackPath.EvaluateLookAt(pos);
		if (m_DollyTrackPath.EvaluateLocalLookAt(pos) == Vector3.zero)
		{
			DisableLookAt();
			return;
		}
		if (!m_LookAtInitialized)
		{
			m_CurrentLookAt = vector;
			m_LookAtInitialized = true;
		}
		else
		{
			float num = m_DollyTrackPath.EvaluateLookAtSmooth(pos);
			float num2 = ((Mathf.Abs(m_Speed) > 0.0001f) ? Mathf.Abs(m_Speed) : 1f);
			float num3 = num / num2;
			if (num3 <= 0f)
			{
				m_CurrentLookAt = vector;
			}
			else
			{
				float t = 1f - Mathf.Exp((0f - dt) / num3);
				m_CurrentLookAt = Vector3.Lerp(m_CurrentLookAt, vector, t);
			}
		}
		EnsureLookAtTarget();
		m_LookAtTargetTransform.position = m_CurrentLookAt;
	}

	private void EnsureLookAtTarget()
	{
		if (!(m_VCam == null))
		{
			if (m_LookAtTargetTransform == null)
			{
				m_LookAtTargetObject = new GameObject("[DollyTrack-LookAtTarget]");
				m_LookAtTargetObject.hideFlags = HideFlags.HideAndDontSave;
				m_LookAtTargetTransform = m_LookAtTargetObject.transform;
			}
			EnsureAimLookAtComponent();
			if (m_VCam.LookAt != m_LookAtTargetTransform)
			{
				m_VCam.LookAt = m_LookAtTargetTransform;
			}
		}
	}

	private void EnsureAimLookAtComponent()
	{
		if (!(m_HardLookAt != null) && !(m_VCam == null) && !(m_VCam.GetCinemachineComponent(CinemachineCore.Stage.Aim) != null))
		{
			m_HardLookAt = m_VCam.AddCinemachineComponent<CinemachineHardLookAt>();
			m_HardLookAtCreatedByMe = m_HardLookAt != null;
		}
	}

	private void RemoveHardLookAtIfOwned()
	{
		if (!m_HardLookAtCreatedByMe || m_VCam == null)
		{
			m_HardLookAt = null;
			m_HardLookAtCreatedByMe = false;
			return;
		}
		CinemachineHardLookAt cinemachineComponent = m_VCam.GetCinemachineComponent<CinemachineHardLookAt>();
		if (cinemachineComponent != null)
		{
			UnityEngine.Object.Destroy(cinemachineComponent);
		}
		m_HardLookAt = null;
		m_HardLookAtCreatedByMe = false;
	}

	private void DisableLookAt()
	{
		if (m_VCam != null && m_VCam.LookAt == m_LookAtTargetTransform)
		{
			m_VCam.LookAt = null;
		}
	}

	private void CleanupLookAtTarget()
	{
		DisableLookAt();
		m_LookAtInitialized = false;
		RemoveHardLookAtIfOwned();
		if (m_LookAtTargetObject != null)
		{
			UnityEngine.Object.Destroy(m_LookAtTargetObject);
		}
		m_LookAtTargetObject = null;
		m_LookAtTargetTransform = null;
	}

	private void EnsureTrackedDolly()
	{
		if (!(m_TrackedDolly != null) && !(m_VCam == null))
		{
			CinemachineComponentBase cinemachineComponent = m_VCam.GetCinemachineComponent(CinemachineCore.Stage.Body);
			if (cinemachineComponent != null)
			{
				m_PrevBodyType = cinemachineComponent.GetType();
				m_VCam.DestroyCinemachineComponent<CinemachineComponentBase>();
			}
			m_TrackedDolly = m_VCam.AddCinemachineComponent<CinemachineTrackedDolly>();
			m_DollyCreatedByMe = m_TrackedDolly != null;
		}
	}

	private void RemoveTrackedDollyIfOwned()
	{
		if (m_DollyCreatedByMe && !(m_VCam == null))
		{
			CinemachineTrackedDolly cinemachineComponent = m_VCam.GetCinemachineComponent<CinemachineTrackedDolly>();
			if (cinemachineComponent != null)
			{
				UnityEngine.Object.Destroy(cinemachineComponent);
			}
			m_TrackedDolly = null;
			m_DollyCreatedByMe = false;
			if (!(m_PrevBodyType == null))
			{
				m_VCam.gameObject.AddComponent(m_PrevBodyType);
				m_PrevBodyType = null;
			}
		}
	}
}
