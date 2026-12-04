using System;
using Cinemachine;
using UnityEngine;

namespace CSnap.Client;

public class CinemachineVirtualCameraHandle : IVirtualCamera
{
	private float maxDistance = 2000f;

	private float? m_minRotateHorizontalAngle;

	private Vector3? m_crosshiarPoint;

	private Vector3? m_aimPoint;

	protected CinemachineVirtualCameraBase _internalVcam;

	protected IVirtualCamera _parent;

	public Transform follow
	{
		get
		{
			return _internalVcam.Follow;
		}
		set
		{
			_internalVcam.Follow = value;
		}
	}

	public Transform lookAt
	{
		get
		{
			return _internalVcam.LookAt;
		}
		set
		{
			_internalVcam.LookAt = value;
		}
	}

	public int priority
	{
		get
		{
			return _internalVcam.Priority;
		}
		set
		{
			_internalVcam.Priority = value;
		}
	}

	public bool isActivated => _internalVcam.isActiveAndEnabled;

	public int m_LayerIndex
	{
		get
		{
			if (_internalVcam is CinemachineStateDrivenCamera cinemachineStateDrivenCamera)
			{
				return cinemachineStateDrivenCamera.m_LayerIndex;
			}
			return -1;
		}
		set
		{
			if (_internalVcam is CinemachineStateDrivenCamera cinemachineStateDrivenCamera)
			{
				cinemachineStateDrivenCamera.m_LayerIndex = value;
			}
		}
	}

	public object proxy => _internalVcam;

	public GameObject vcamGameObj => _internalVcam.gameObject;

	public virtual Vector3 lookAtPos => _internalVcam.State.ReferenceLookAt;

	public virtual Vector3 followPos
	{
		get
		{
			if (_internalVcam is CinemachineVirtualCamera cinemachineVirtualCamera)
			{
				CinemachineFramingTransposer3D cinemachineComponent = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineFramingTransposer3D>();
				if (cinemachineComponent != null)
				{
					return cinemachineComponent.TrackedPoint;
				}
			}
			Transform transform = _internalVcam.Follow;
			if (transform != null)
			{
				return transform.position;
			}
			return Vector3.zero;
		}
	}

	public Vector3? aimPoint
	{
		get
		{
			if (m_aimPoint.HasValue && m_aimPoint.HasValue)
			{
				return m_aimPoint;
			}
			if (_parent != null)
			{
				return _parent.aimPoint;
			}
			return null;
		}
		set
		{
			m_aimPoint = value;
		}
	}

	public Vector3? crosshairHitPoint
	{
		get
		{
			if (m_crosshiarPoint.HasValue && m_crosshiarPoint.HasValue)
			{
				return m_crosshiarPoint;
			}
			if (_parent != null)
			{
				return _parent.crosshairHitPoint;
			}
			return null;
		}
		set
		{
			m_crosshiarPoint = value;
		}
	}

	public virtual ICinemachineCamera activeChild => _internalVcam;

	public virtual float zoomMagnification { get; set; }

	public bool isFreezeRotation { get; set; }

	public event Action<IVirtualCamera, ILogicCamera> onActiveForOutputCamera;

	public void SetCameraDataController(ICameraDataController cameraDataController)
	{
		_internalVcam.CameraDataController = cameraDataController;
	}

	public CinemachineVirtualCameraHandle(CinemachineVirtualCameraBase cmVirtualCam)
	{
		_internalVcam = cmVirtualCam;
	}

	public virtual void Activate()
	{
	}

	public virtual void Deactivate()
	{
	}

	public void ActiveForOutputCamera(ILogicCamera outputCamera, IVirtualCamera vcam = null)
	{
		Action<IVirtualCamera, ILogicCamera> action = onActiveForOutputCamera;
		if (action != null)
		{
			IVirtualCamera arg;
			if (vcam != null)
			{
				arg = vcam;
			}
			else
			{
				arg = this;
			}
			action(arg, outputCamera);
		}
	}

	public virtual void PopulateCameraData(ref CameraData cameraData)
	{
		CameraState state = _internalVcam.State;
		LensSettings lens = state.Lens;
		cameraData.sensorWidth = lens.SensorSize.x;
		cameraData.sensorHeight = lens.SensorSize.y;
		cameraData.fov = lens.FieldOfView;
		cameraData.position = state.FinalPosition;
		cameraData.rotation = state.FinalOrientation;
	}

	public virtual void UpdateCameraState(float dt)
	{
		_internalVcam.UpdateCameraState(Vector3.up, dt);
	}

	public virtual void ForceCameraPosition(Vector3 position, Quaternion rotation)
	{
		_internalVcam.ForceCameraPosition(position, rotation);
	}

	public virtual Vector3 GetSupposedCameraPos()
	{
		return _internalVcam.VirtualCameraGameObject.transform.position;
	}

	public virtual void OnTransitionFromCamera(IVirtualCamera fromCam)
	{
		ICinemachineCamera fromCam2 = fromCam?.proxy as ICinemachineCamera;
		_internalVcam.OnTransitionFromCamera(fromCam2, Vector3.up, 0f);
	}
}
