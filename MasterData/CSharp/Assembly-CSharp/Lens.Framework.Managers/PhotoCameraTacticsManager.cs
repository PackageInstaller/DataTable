using Azur.Gameplay.Table;
using Cinemachine;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Framework.Managers;

public class PhotoCameraTacticsManager : NewCameraTacticsBase
{
	public const string CAMERA_PREFAB_PATH = "Program/Camera/pre_photoCamera.prefab";

	private CameraFixedFollow m_FixedFollow;

	private float m_MaxDistance = 10f;

	private float m_MinDistance = 1f;

	private Entity m_rideEntity;

	private NewCameraTacticsBase m_PreviousTactics;

	private CinemachineVirtualCamera m_PreviousCamera;

	private CinemachineVirtualCameraBase.StandbyUpdateMode m_PreviousStandbyUpdate;

	private CameraFixedFollowBase m_PreviousFixedFollow;

	private bool m_PreviousFixedFollowWasEnabled;

	private bool m_IsPreviousCameraSuspended;

	private Transform m_CommonFollowTransform;

	private Vector3 m_CommonFollowNodePosition;

	private Quaternion m_CommonFollowNodeRotation;

	private Vector3 m_CommonLookAtNodePosition;

	private Quaternion m_CommonLookAtNodeRotation;

	private bool m_HasCommonFollowSnapshot;

	public CameraFixedFollow FixedFollow => m_FixedFollow;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = true)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		m_FixedFollow = cineMachineCamera.GetComponent<CameraFixedFollow>();
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.LookAt = lookAtNode.transform;
		cineMachineCamera.Follow = followNode.transform;
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		m_rideEntity = null;
	}

	public override void SetEnabled(bool isEnable)
	{
		if (isEnable)
		{
			CaptureCommonFollowState();
			SuspendPreviousCameraUpdate();
		}
		base.SetEnabled(isEnable);
	}

	public void OnExitCleanup()
	{
		RestoreCommonFollowState();
		RestorePreviousCameraUpdate();
		m_rideEntity?.state?.onStateEnterHandler.Remove(OnEnterIdle);
		m_rideEntity = null;
		RefreshRotation(0f, isAbsolute: true);
	}

	public void RefreshRotation(float angle, bool isAbsolute = false)
	{
		if (!(cineMachineCamera == null))
		{
			Transform parent = cineMachineCamera.transform.parent;
			if (isAbsolute)
			{
				parent.localRotation = Quaternion.Euler(angle, angle, angle);
				return;
			}
			parent.localRotation = Quaternion.identity;
			Quaternion quaternion = Quaternion.Euler(pov.m_VerticalAxis.Value, pov.m_HorizontalAxis.Value, 0f);
			Vector3 axis = parent.TransformDirection(quaternion * Vector3.forward);
			Vector3 position = parent.position;
			parent.RotateAround(position, axis, angle);
		}
	}

	public void ResetDistanceLimit()
	{
		if (m_FixedFollow != null)
		{
			m_FixedFollow.distanceMax = m_MaxDistance;
			m_FixedFollow.distanceMin = m_MinDistance;
		}
	}

	public void RefreshFixedFollow()
	{
		if (m_FixedFollow != null)
		{
			m_FixedFollow.SwitchControllingEntity(EEventType.SwitchControlEntity, null);
		}
		CheckRideState();
		ApplySettings();
	}

	public void CheckRideState()
	{
		if (EntityManager.ControllingEntity != null)
		{
			Entity entity = EntityManager.ControllingEntity.entity;
			if (entity.data.entityType == EEntityType.Mount && (entity.state.currentFsmStateType != EFsmStateType.FlyIdle || entity.state.currentFsmStateType != EFsmStateType.Idle))
			{
				m_rideEntity = entity;
				entity.state.onStateEnterHandler.Add(OnEnterIdle);
			}
		}
	}

	public void OnEnterIdle(int stateType)
	{
		if ((stateType == 53 || stateType == 2) && m_FixedFollow != null)
		{
			m_FixedFollow.SwitchControllingEntity(EEventType.SwitchControlEntity, null);
			m_rideEntity?.state?.onStateEnterHandler.Remove(OnEnterIdle);
			m_rideEntity = null;
		}
	}

	private void ApplySettings()
	{
		if (!(cineMachineCamera == null) && !(cineMachineCamera.Follow == null))
		{
			int num = TDGameClientTable.GetData("PHOTO_CAMERA_SNAPSHOT").listVal.get_Item(1);
			SetCameraPOVHorizontal(cineMachineCamera.Follow.rotation.eulerAngles.y + 180f);
			SetCameraPOVVertical(0f);
			SetCameraFov(60f);
			SetCameraDis(num);
		}
	}

	private void CaptureCommonFollowState()
	{
		if (!m_HasCommonFollowSnapshot)
		{
			GameObject followNode = CameraManager.GetFollowNode();
			GameObject lookAtNode = CameraManager.GetLookAtNode();
			if (!(followNode == null) && !(lookAtNode == null))
			{
				m_CommonFollowTransform = CameraManager.GetFollowTransform();
				m_CommonFollowNodePosition = followNode.transform.position;
				m_CommonFollowNodeRotation = followNode.transform.rotation;
				m_CommonLookAtNodePosition = lookAtNode.transform.position;
				m_CommonLookAtNodeRotation = lookAtNode.transform.rotation;
				m_HasCommonFollowSnapshot = true;
			}
		}
	}

	private void RestoreCommonFollowState()
	{
		if (m_HasCommonFollowSnapshot)
		{
			CameraManager.SetFollowTarget(m_CommonFollowTransform);
			GameObject followNode = CameraManager.GetFollowNode();
			if (followNode != null)
			{
				followNode.transform.SetPositionAndRotation(m_CommonFollowNodePosition, m_CommonFollowNodeRotation);
			}
			GameObject lookAtNode = CameraManager.GetLookAtNode();
			if (lookAtNode != null)
			{
				lookAtNode.transform.SetPositionAndRotation(m_CommonLookAtNodePosition, m_CommonLookAtNodeRotation);
			}
			m_CommonFollowTransform = null;
			m_HasCommonFollowSnapshot = false;
		}
	}

	private void SuspendPreviousCameraUpdate()
	{
		if (m_IsPreviousCameraSuspended)
		{
			return;
		}
		m_PreviousTactics = CameraManager.GetTactics();
		if (m_PreviousTactics != null && m_PreviousTactics != this)
		{
			m_IsPreviousCameraSuspended = true;
			m_PreviousCamera = m_PreviousTactics.cineMachineCamera;
			if (m_PreviousCamera != null)
			{
				m_PreviousStandbyUpdate = m_PreviousCamera.m_StandbyUpdate;
				m_PreviousCamera.m_StandbyUpdate = CinemachineVirtualCameraBase.StandbyUpdateMode.Never;
				m_PreviousFixedFollow = m_PreviousCamera.GetComponent<CameraFixedFollowBase>();
			}
			if (m_PreviousFixedFollow != null)
			{
				m_PreviousFixedFollowWasEnabled = m_PreviousFixedFollow.enabled;
				m_PreviousFixedFollow.SetEnable(enable: false);
			}
		}
	}

	private void RestorePreviousCameraUpdate()
	{
		if (m_IsPreviousCameraSuspended)
		{
			if (m_PreviousCamera != null)
			{
				m_PreviousCamera.m_StandbyUpdate = m_PreviousStandbyUpdate;
			}
			if (m_PreviousFixedFollow != null && m_PreviousFixedFollowWasEnabled)
			{
				m_PreviousFixedFollow.SetEnable(enable: true);
			}
			m_PreviousTactics = null;
			m_PreviousCamera = null;
			m_PreviousFixedFollow = null;
			m_PreviousFixedFollowWasEnabled = false;
			m_IsPreviousCameraSuspended = false;
		}
	}

	public override void Dispose()
	{
		RestoreCommonFollowState();
		RestorePreviousCameraUpdate();
		RefreshRotation(0f, isAbsolute: true);
		m_rideEntity?.state?.onStateEnterHandler.Remove(OnEnterIdle);
		m_rideEntity = null;
		base.Dispose();
	}
}
