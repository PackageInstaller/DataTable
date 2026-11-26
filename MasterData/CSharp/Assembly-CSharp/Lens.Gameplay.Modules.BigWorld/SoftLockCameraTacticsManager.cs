using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Cinemachine;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SoftLockCameraTacticsManager : NewCameraTacticsBase
{
	public enum EFollowTargetType
	{
		Explicit,
		MainControl
	}

	private Transform m_FollowTarget;

	private EFollowTargetType m_FollowTargetType;

	private bool m_MainControlEventRegistered;

	private Transform m_SoftLockTarget;

	private float m_MaxDeflectionAngle = 30f;

	private Transform m_RealFollow;

	private Transform m_RealLookAt;

	private Vector3 m_FollowSmoothVelocity;

	private Vector3 m_LookAtSmoothVelocity;

	private float m_NodeSmoothTime = 0.05f;

	private bool m_IsSwitching;

	private float m_SwitchElapsed;

	private float m_SwitchDuration;

	private Transform m_PendingTarget;

	private float m_SwitchStartH;

	private float m_SwitchStartV;

	private float m_SwitchStartMaxDeflection;

	private float m_SwitchTargetMaxDeflection;

	private CinemachineBlendDefinition.Style m_SwitchEaseStyle = CinemachineBlendDefinition.Style.EaseOut;

	private Vector3 m_TargetOffset;

	private Vector3 m_BaseTrackedOffset;

	private bool m_BaseOffsetCached;

	private const float MinFollowToLookAtDistance = 0.05f;

	private float m_OrigVerticalMin;

	private float m_OrigVerticalMax;

	private bool m_OrigHorizontalWrap;

	private float m_ContinuousConstraintCenterH;

	private bool m_HasContinuousConstraintCenterH;

	private bool m_IsPaused;

	private bool m_IsInputForbidden;

	private bool m_IsExplicitExiting;

	private bool m_IsTemporarilyCovered;

	private CinemachineBlendDefinition m_SavedBrainBlendBeforeSoftLock;

	private bool m_HasSavedBrainBlend;

	private int m_AutoExitTimerId;

	private int m_SessionVersion;

	private float m_PendingAutoExitDuration;

	private float m_PendingAutoExitBlendTime;

	private bool m_HasPendingAutoExit;

	public bool IsAutoExitTimerActive
	{
		get
		{
			if (m_AutoExitTimerId == 0)
			{
				return m_HasPendingAutoExit;
			}
			return true;
		}
	}

	public int SessionVersion => m_SessionVersion;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		DefaultCameraPriorityType = ECameraPriorityType.MainCamera;
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		m_HasSavedBrainBlend = mainCameraBrain != null;
		if (m_HasSavedBrainBlend)
		{
			m_SavedBrainBlendBeforeSoftLock = mainCameraBrain.m_DefaultBlend;
		}
	}

	protected override void InitializeComponent()
	{
		base.InitializeComponent();
		inputProvider = cinemachineCameraPrefab.GetOrAddComponent<VirtualCameraInputProvider>();
	}

	public void Enter(Transform followTarget, EFollowTargetType followTargetType, Transform realFollow, Transform realLookAt, Transform softLockTarget, float maxDeflectionAngle, Vector3 targetOffset = default(Vector3), float fov = 0f)
	{
		m_SessionVersion++;
		StopAutoExitTimer();
		m_IsPaused = false;
		m_IsInputForbidden = false;
		m_IsExplicitExiting = false;
		m_IsTemporarilyCovered = false;
		UnregisterMainControlEvent();
		m_FollowTarget = followTarget;
		m_FollowTargetType = followTargetType;
		m_RealFollow = realFollow;
		m_RealLookAt = realLookAt;
		m_SoftLockTarget = softLockTarget;
		m_MaxDeflectionAngle = maxDeflectionAngle;
		m_TargetOffset = targetOffset;
		m_HasContinuousConstraintCenterH = false;
		RegisterMainControlEvent();
		cineMachineCamera.Follow = m_RealFollow;
		cineMachineCamera.LookAt = m_RealLookAt;
		if (m_FollowTarget != null)
		{
			m_RealLookAt.position = ((m_SoftLockTarget != null) ? m_SoftLockTarget.position : m_FollowTarget.position);
			m_RealFollow.position = CalculateFollowPosition();
			m_RealFollow.rotation = m_FollowTarget.rotation;
		}
		m_FollowSmoothVelocity = Vector3.zero;
		m_LookAtSmoothVelocity = Vector3.zero;
		CameraManager.CopyCameraParam(ECameraType.NewWorld, ECameraType.SoftLock, onlyPov: false);
		if (fov > 0f)
		{
			SetCameraFov(fov);
		}
		AlignPovToSoftLockTarget();
		m_BaseTrackedOffset = ((transposer != null) ? transposer.m_TrackedObjectOffset : Vector3.zero);
		m_BaseOffsetCached = true;
		ApplyTargetOffsetY();
		SetEnabled(isEnable: true);
		if (pov != null)
		{
			m_OrigVerticalMin = pov.m_VerticalAxis.m_MinValue;
			m_OrigVerticalMax = pov.m_VerticalAxis.m_MaxValue;
			m_OrigHorizontalWrap = pov.m_HorizontalAxis.m_Wrap;
			pov.m_HorizontalAxis.m_Wrap = false;
		}
		UpdateDeflectionLimits();
	}

	public void Exit(float blendTime = -1f)
	{
		StopAutoExitTimer();
		m_IsPaused = false;
		m_IsExplicitExiting = true;
		m_IsTemporarilyCovered = false;
		UnregisterMainControlEvent();
		blendDefinitionCustom = new BlendDefinitionCustom
		{
			m_Style = ((blendTime > 0f) ? CinemachineBlendDefinition.Style.Linear : CinemachineBlendDefinition.Style.Cut),
			m_Time = ((blendTime > 0f) ? blendTime : 0f),
			IsValid = true
		};
		if (pov != null)
		{
			pov.m_VerticalAxis.m_MinValue = m_OrigVerticalMin;
			pov.m_VerticalAxis.m_MaxValue = m_OrigVerticalMax;
			pov.m_HorizontalAxis.m_Wrap = m_OrigHorizontalWrap;
		}
		CameraManager.CopyCameraParam(ECameraType.SoftLock, ECameraType.NewWorld, onlyPov: true, copyDefaultParam: false);
		SetEnabled(isEnable: false);
		TryCompleteExplicitExit();
	}

	public override void OnSwitchExit()
	{
		base.OnSwitchExit();
		if (!m_IsExplicitExiting && !(cineMachineCamera == null) && cineMachineCamera.enabled)
		{
			m_IsTemporarilyCovered = true;
			NewCameraTacticsBase tactics = CameraManager.GetTactics();
			if (ShouldCutTemporaryTransition(tactics))
			{
				tactics.cineMachineCamera.CancelDamping(updateNow: true);
			}
		}
	}

	public override void OnSwitchEnter()
	{
		bool isTemporarilyCovered = m_IsTemporarilyCovered;
		m_IsTemporarilyCovered = false;
		base.OnSwitchEnter();
		if (isTemporarilyCovered)
		{
			cineMachineCamera.CancelDamping(updateNow: true);
		}
	}

	public override void OnSwitchEnterFinish()
	{
		base.OnSwitchEnterFinish();
		AzurWorld.WorldCameraMgr.Dispatch(EWorlcCameraEvent.CameraChangeFinished);
		StartPendingAutoExitTimerIfAny();
		if (m_IsPaused || m_IsInputForbidden)
		{
			inputProvider?.SetEnable(enable: false);
		}
	}

	public override bool TryOverrideOutgoingBlend(NewCameraTacticsBase incomingTactics, out CinemachineBlendDefinition blend)
	{
		if (!m_IsExplicitExiting && cineMachineCamera != null && cineMachineCamera.enabled && ShouldCutTemporaryTransition(incomingTactics))
		{
			blend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f);
			return true;
		}
		blend = default;
		return false;
	}

	public override bool TryOverrideIncomingBlend(NewCameraTacticsBase outgoingTactics, out CinemachineBlendDefinition blend)
	{
		if (!m_IsExplicitExiting && m_IsTemporarilyCovered && ShouldCutTemporaryTransition(outgoingTactics))
		{
			blend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f);
			return true;
		}
		blend = default;
		return false;
	}

	private bool ShouldCutTemporaryTransition(NewCameraTacticsBase otherTactics)
	{
		if (otherTactics != null && otherTactics != this)
		{
			return otherTactics.cineMachineCamera != null;
		}
		return false;
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		if (m_IsTemporarilyCovered && !m_IsExplicitExiting && cineMachineCamera != null && cineMachineCamera.enabled)
		{
			enable = true;
		}
		else if (m_IsExplicitExiting)
		{
			CompleteExplicitExit();
		}
		else
		{
			CameraManager.RemoveTactics(this);
		}
	}

	private bool TryCompleteExplicitExit()
	{
		if (!m_IsExplicitExiting || CameraManager.GetTactics() == this)
		{
			return false;
		}
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		if (mainCameraBrain != null && cineMachineCamera != null && mainCameraBrain.IsLiveInBlend(cineMachineCamera))
		{
			return false;
		}
		CompleteExplicitExit();
		return true;
	}

	private void CompleteExplicitExit()
	{
		CameraManager.RemoveTactics(this);
		AzurWorld.WorldCameraMgr.Dispatch(EWorlcCameraEvent.CameraExit);
	}

	public override void OnReset()
	{
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		if (m_HasSavedBrainBlend && mainCameraBrain != null)
		{
			mainCameraBrain.m_DefaultBlend = m_SavedBrainBlendBeforeSoftLock;
		}
		m_HasSavedBrainBlend = false;
		m_SavedBrainBlendBeforeSoftLock = default;
		StopAutoExitTimer();
		m_SessionVersion++;
		UnregisterMainControlEvent();
		base.OnReset();
		m_FollowTarget = null;
		m_FollowTargetType = EFollowTargetType.Explicit;
		m_SoftLockTarget = null;
		m_RealFollow = null;
		m_RealLookAt = null;
		m_IsSwitching = false;
		m_PendingTarget = null;
		m_SwitchElapsed = 0f;
		m_TargetOffset = Vector3.zero;
		m_BaseTrackedOffset = Vector3.zero;
		m_BaseOffsetCached = false;
		m_IsPaused = false;
		m_IsExplicitExiting = false;
		m_IsTemporarilyCovered = false;
		m_ContinuousConstraintCenterH = 0f;
		m_HasContinuousConstraintCenterH = false;
		if (pov != null)
		{
			pov.m_HorizontalAxis.m_Wrap = m_OrigHorizontalWrap;
		}
	}

	public void StartAutoExitTimer(float duration, float exitBlendTime, bool anchorToSwitchEnd = false)
	{
		StopAutoExitTimer();
		if (!(duration <= 0f))
		{
			if (anchorToSwitchEnd)
			{
				m_PendingAutoExitDuration = duration;
				m_PendingAutoExitBlendTime = exitBlendTime;
				m_HasPendingAutoExit = true;
			}
			else
			{
				StartTimer(duration, exitBlendTime);
			}
		}
	}

	private void StartPendingAutoExitTimerIfAny()
	{
		if (m_HasPendingAutoExit)
		{
			m_HasPendingAutoExit = false;
			StartTimer(m_PendingAutoExitDuration, m_PendingAutoExitBlendTime);
		}
	}

	private void StartTimer(float duration, float exitBlendTime)
	{
		Timer timer = AzurWorld.Instance?.worldTimer;
		if (timer == null)
		{
			return;
		}
		int session = m_SessionVersion;
		m_AutoExitTimerId = timer.Once((float _) =>
		{
			m_AutoExitTimerId = 0;
			if (m_SessionVersion == session && !m_IsExplicitExiting && !(cineMachineCamera == null) && cineMachineCamera.enabled)
			{
				AzurWorld.WorldCameraMgr.ExitCamera(exitBlendTime, null, WorldCameraConst.EBlendStyle.Linear);
			}
		}, duration, "SoftLockAutoExit");
	}

	public void StopAutoExitTimer()
	{
		m_HasPendingAutoExit = false;
		if (m_AutoExitTimerId != 0)
		{
			AzurWorld.Instance?.worldTimer?.Stop(m_AutoExitTimerId);
			m_AutoExitTimerId = 0;
		}
	}

	public override void Update()
	{
		if (!TryCompleteExplicitExit())
		{
			base.Update();
		}
	}

	public override void UpdateNode()
	{
		RestoreRuntimeTargets();
		UpdateLookAtNode();
		UpdateFollowNode();
		if (!m_IsPaused && !m_IsSwitching)
		{
			UpdateDeflectionLimits();
		}
	}

	public void RestoreRuntimeTargets()
	{
		RefreshMainControlFollowTarget();
		if (!(cineMachineCamera == null))
		{
			if (m_RealFollow != null && cineMachineCamera.Follow != m_RealFollow)
			{
				cineMachineCamera.Follow = m_RealFollow;
			}
			if (m_RealLookAt != null && cineMachineCamera.LookAt != m_RealLookAt)
			{
				cineMachineCamera.LookAt = m_RealLookAt;
			}
		}
	}

	public override void BindCameraTargetsForImmediateUpdate(Transform follow, Transform lookAt)
	{
		RestoreRuntimeTargets();
	}

	public override void LateUpdate()
	{
		if (!m_IsPaused)
		{
			base.LateUpdate();
			if (m_IsSwitching)
			{
				UpdateSwitch();
			}
		}
	}

	private void UpdateDeflectionLimits()
	{
		if (pov == null || m_SoftLockTarget == null || m_RealFollow == null || m_MaxDeflectionAngle <= 0f)
		{
			return;
		}
		Vector3 vector = m_SoftLockTarget.position - m_RealFollow.position;
		if (!(vector.sqrMagnitude < 0.001f))
		{
			vector.Normalize();
			float num = (0f - Mathf.Asin(Mathf.Clamp(vector.y, -1f, 1f))) * 57.29578f;
			pov.m_VerticalAxis.m_MinValue = num - m_MaxDeflectionAngle;
			pov.m_VerticalAxis.m_MaxValue = num + m_MaxDeflectionAngle;
			float target = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			if (!m_HasContinuousConstraintCenterH)
			{
				m_ContinuousConstraintCenterH = pov.m_HorizontalAxis.Value + Mathf.DeltaAngle(pov.m_HorizontalAxis.Value, target);
				m_HasContinuousConstraintCenterH = true;
			}
			else
			{
				m_ContinuousConstraintCenterH += Mathf.DeltaAngle(m_ContinuousConstraintCenterH, target);
			}
			pov.m_HorizontalAxis.m_MinValue = m_ContinuousConstraintCenterH - m_MaxDeflectionAngle;
			pov.m_HorizontalAxis.m_MaxValue = m_ContinuousConstraintCenterH + m_MaxDeflectionAngle;
		}
	}

	private void AlignPovToSoftLockTarget()
	{
		if (!(pov == null) && !(m_SoftLockTarget == null) && !(m_RealFollow == null))
		{
			Vector3 vector = m_SoftLockTarget.position - m_RealFollow.position;
			if (!(vector.sqrMagnitude < 0.0001f))
			{
				vector.Normalize();
				float target = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
				float value = (0f - Mathf.Asin(Mathf.Clamp(vector.y, -1f, 1f))) * 57.29578f;
				float value2 = pov.m_HorizontalAxis.Value;
				pov.m_HorizontalAxis.Value = value2 + Mathf.DeltaAngle(value2, target);
				pov.m_VerticalAxis.Value = value;
				pov.m_HorizontalAxis.m_InputAxisValue = 0f;
				pov.m_VerticalAxis.m_InputAxisValue = 0f;
			}
		}
	}

	public override void UpdateFollowNode()
	{
		if (!m_IsPaused && !(m_FollowTarget == null) && !(m_RealFollow == null))
		{
			m_RealFollow.position = Vector3.SmoothDamp(m_RealFollow.position, CalculateFollowPosition(), ref m_FollowSmoothVelocity, m_NodeSmoothTime);
			m_RealFollow.rotation = m_FollowTarget.rotation;
		}
	}

	private Vector3 CalculateFollowPosition()
	{
		Vector3 position = m_FollowTarget.position;
		Vector3 vector;
		if (m_RealLookAt != null)
		{
			vector = m_RealLookAt.position;
		}
		else
		{
			vector = ((m_SoftLockTarget != null) ? m_SoftLockTarget.position : position);
		}
		Vector3 vector2 = vector - position;
		Vector3 vector3 = new Vector3(m_TargetOffset.x, 0f, m_TargetOffset.z);
		if (vector2.sqrMagnitude < 0.0001f)
		{
			return position;
		}
		float magnitude = vector2.magnitude;
		float num = Mathf.Max(0f, magnitude - 0.05f);
		float magnitude2 = vector3.magnitude;
		if (magnitude2 > num && magnitude2 > 0.0001f)
		{
			vector3 *= num / magnitude2;
		}
		Quaternion quaternion = Quaternion.LookRotation(vector2.normalized, Vector3.up);
		return position + quaternion * vector3;
	}

	private void RegisterMainControlEvent()
	{
		if (m_FollowTargetType == EFollowTargetType.MainControl && !m_MainControlEventRegistered && AzurWorld.playerMgr != null)
		{
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
			m_MainControlEventRegistered = true;
		}
	}

	private void RefreshMainControlFollowTarget()
	{
		if (m_FollowTargetType != EFollowTargetType.MainControl)
		{
			return;
		}
		Transform transform = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
		if (!(transform == null) && !(m_FollowTarget == transform))
		{
			m_FollowTarget = transform;
			m_FollowSmoothVelocity = Vector3.zero;
			m_LookAtSmoothVelocity = Vector3.zero;
			if (!m_IsPaused && m_RealFollow != null)
			{
				m_RealFollow.position = CalculateFollowPosition();
				m_RealFollow.rotation = transform.rotation;
			}
		}
	}

	private void UnregisterMainControlEvent()
	{
		if (m_MainControlEventRegistered)
		{
			AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
			m_MainControlEventRegistered = false;
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		if (m_FollowTargetType == EFollowTargetType.MainControl)
		{
			RestoreRuntimeTargets();
		}
	}

	public override void UpdateLookAtNode()
	{
		if (!m_IsPaused && !(m_RealLookAt == null))
		{
			Transform transform = ((m_SoftLockTarget != null) ? m_SoftLockTarget : m_FollowTarget);
			if (!(transform == null))
			{
				m_RealLookAt.position = Vector3.SmoothDamp(m_RealLookAt.position, transform.position, ref m_LookAtSmoothVelocity, m_NodeSmoothTime);
			}
		}
	}

	public void SetPaused(bool isPaused)
	{
		if (m_IsPaused != isPaused)
		{
			m_IsPaused = isPaused;
			m_FollowSmoothVelocity = Vector3.zero;
			m_LookAtSmoothVelocity = Vector3.zero;
			if (isPaused)
			{
				inputProvider?.SetEnable(enable: false);
			}
			else if (CameraManager.GetTactics() == this && !p_isBlending && !m_IsInputForbidden)
			{
				inputProvider?.SetEnable(enable: true);
			}
		}
	}

	public void SetInputForbidden(bool forbidden)
	{
		if (m_IsInputForbidden != forbidden)
		{
			m_IsInputForbidden = forbidden;
			if (forbidden)
			{
				inputProvider?.SetEnable(enable: false);
			}
			else if (CameraManager.GetTactics() == this && !p_isBlending && !m_IsPaused)
			{
				inputProvider?.SetEnable(enable: true);
			}
		}
	}

	public void SetFollowTarget(Transform target)
	{
		SetFollowTarget(target, m_FollowTargetType);
	}

	public void SetFollowTarget(Transform target, EFollowTargetType followTargetType)
	{
		if (m_FollowTargetType != followTargetType)
		{
			UnregisterMainControlEvent();
			m_FollowTargetType = followTargetType;
		}
		RegisterMainControlEvent();
		m_FollowTarget = target;
		m_FollowSmoothVelocity = Vector3.zero;
		m_LookAtSmoothVelocity = Vector3.zero;
	}

	public void SetSoftLockTarget(Transform target)
	{
		m_SoftLockTarget = target;
	}

	public void SetMaxDeflectionAngle(float angle)
	{
		m_MaxDeflectionAngle = angle;
	}

	public void SetTargetOffset(Vector3 offset)
	{
		m_TargetOffset = offset;
		if (!m_BaseOffsetCached)
		{
			m_BaseTrackedOffset = ((transposer != null) ? transposer.m_TrackedObjectOffset : Vector3.zero);
			m_BaseOffsetCached = true;
		}
		ApplyTargetOffsetY();
		if (m_FollowTarget != null && m_RealFollow != null)
		{
			m_RealFollow.position = CalculateFollowPosition();
			m_FollowSmoothVelocity = Vector3.zero;
		}
	}

	private void ApplyTargetOffsetY()
	{
		Vector3 baseTrackedOffset = m_BaseTrackedOffset;
		baseTrackedOffset.y += m_TargetOffset.y;
		SetCameraTrackedObjectOffset(baseTrackedOffset);
	}

	public void SwitchSoftLockTarget(Transform newTarget, float newMaxDeflectionAngle, float duration, CinemachineBlendDefinition.Style easeStyle)
	{
		if (!(newTarget == null))
		{
			if (duration <= 0f || pov == null || m_RealFollow == null)
			{
				m_SoftLockTarget = newTarget;
				m_MaxDeflectionAngle = newMaxDeflectionAngle;
				m_IsSwitching = false;
				m_PendingTarget = null;
				return;
			}
			m_PendingTarget = newTarget;
			m_SwitchDuration = duration;
			m_SwitchElapsed = 0f;
			m_SwitchStartH = pov.m_HorizontalAxis.Value;
			m_SwitchStartV = pov.m_VerticalAxis.Value;
			m_SwitchStartMaxDeflection = m_MaxDeflectionAngle;
			m_SwitchTargetMaxDeflection = newMaxDeflectionAngle;
			m_SwitchEaseStyle = easeStyle;
			m_IsSwitching = true;
		}
	}

	private void UpdateSwitch()
	{
		if (pov == null || m_PendingTarget == null || m_RealFollow == null)
		{
			FinishSwitch();
			return;
		}
		m_SwitchElapsed += Time.deltaTime;
		float num = ((m_SwitchDuration > 0f) ? Mathf.Clamp01(m_SwitchElapsed / m_SwitchDuration) : 1f);
		float t = Ease(num, m_SwitchEaseStyle);
		Vector3 vector = m_PendingTarget.position - m_RealFollow.position;
		if (vector.sqrMagnitude > 0.0001f)
		{
			vector.Normalize();
			float b = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			float b2 = (0f - Mathf.Asin(Mathf.Clamp(vector.y, -1f, 1f))) * 57.29578f;
			pov.m_HorizontalAxis.Value = Mathf.LerpAngle(m_SwitchStartH, b, t);
			pov.m_VerticalAxis.Value = Mathf.Lerp(m_SwitchStartV, b2, t);
		}
		m_MaxDeflectionAngle = Mathf.Lerp(m_SwitchStartMaxDeflection, m_SwitchTargetMaxDeflection, t);
		if (num >= 1f)
		{
			FinishSwitch();
		}
	}

	private void FinishSwitch()
	{
		if (m_PendingTarget != null)
		{
			m_SoftLockTarget = m_PendingTarget;
		}
		m_MaxDeflectionAngle = m_SwitchTargetMaxDeflection;
		m_PendingTarget = null;
		m_IsSwitching = false;
	}

	private static float Ease(float t, CinemachineBlendDefinition.Style style)
	{
		t = Mathf.Clamp01(t);
		return style switch
		{
			CinemachineBlendDefinition.Style.Cut => 1f, 
			CinemachineBlendDefinition.Style.Linear => t, 
			CinemachineBlendDefinition.Style.EaseIn => t * t, 
			CinemachineBlendDefinition.Style.EaseOut => 1f - (1f - t) * (1f - t), 
			_ => Mathf.SmoothStep(0f, 1f, t), 
		};
	}
}
