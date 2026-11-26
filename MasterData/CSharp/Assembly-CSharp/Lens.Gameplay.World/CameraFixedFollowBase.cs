using Cinemachine;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.World;

public class CameraFixedFollowBase : MonoBehaviour
{
	protected CinemachineVirtualCamera m_virCamera;

	protected CinemachineFramingTransposer m_virCameraTransposer;

	protected CinemachinePOV m_virCameraPOV;

	public bool canPinch = true;

	public float distanceMax = 20f;

	public float distanceMin = 2f;

	public bool canDrag;

	public float dragSpeed = 30f;

	protected virtual void Awake()
	{
		m_virCamera = GetComponent<CinemachineVirtualCamera>();
		m_virCameraTransposer = m_virCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
		m_virCameraPOV = m_virCamera.GetCinemachineComponent<CinemachinePOV>();
	}

	protected virtual void OnEnable()
	{
		if (canPinch)
		{
			ScreenTouch.On_Pinch += On_PinchHandle;
		}
		if (canDrag)
		{
			ScreenTouch.On_Drag += On_DragHandle;
			ScreenTouch.On_DragEnd += On_DragEndHandle;
		}
	}

	protected virtual void OnDisable()
	{
		ScreenTouch.On_Pinch -= On_PinchHandle;
		ScreenTouch.On_Drag -= On_DragHandle;
		ScreenTouch.On_DragEnd -= On_DragEndHandle;
		ResetPOVInputAxis();
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		ResetPOVInputAxis();
	}

	private void OnApplicationPause(bool pause)
	{
		ResetPOVInputAxis();
	}

	protected void ResetPOVInputAxis()
	{
		if (canDrag && !(m_virCameraPOV == null))
		{
			m_virCameraPOV.m_HorizontalAxis.m_InputAxisValue = 0f;
			m_virCameraPOV.m_VerticalAxis.m_InputAxisValue = 0f;
		}
	}

	protected virtual void Update()
	{
	}

	protected virtual void On_PinchHandle(Gesture gesture)
	{
		if (canPinch)
		{
			float value = m_virCameraTransposer.m_CameraDistance - gesture.deltaPinch;
			m_virCameraTransposer.m_CameraDistance = Mathf.Clamp(value, distanceMin, distanceMax);
		}
	}

	protected virtual void On_DragHandle(Gesture gesture)
	{
		if (!canDrag)
		{
			return;
		}
		if ((bool)gesture.GetCurrentFirstPickedUIElement())
		{
			On_DragEndHandle(gesture);
			return;
		}
		Vector2 deltaPosition = gesture.deltaPosition;
		float num = deltaPosition.x * dragSpeed / (float)Screen.width;
		float num2 = deltaPosition.y * dragSpeed / (float)Screen.height;
		if ((double)Mathf.Abs(num) <= 0.05)
		{
			num = 0f;
		}
		if ((double)Mathf.Abs(num2) <= 0.05)
		{
			num2 = 0f;
		}
		if ((bool)m_virCameraPOV)
		{
			m_virCameraPOV.m_HorizontalAxis.m_InputAxisValue = num;
			m_virCameraPOV.m_VerticalAxis.m_InputAxisValue = num2;
		}
	}

	protected virtual void On_DragEndHandle(Gesture gesture)
	{
		if (canDrag)
		{
			m_virCameraPOV.m_VerticalAxis.m_InputAxisValue = 0f;
			m_virCameraPOV.m_HorizontalAxis.m_InputAxisValue = 0f;
		}
	}

	public bool GetCanPinch()
	{
		return canPinch;
	}

	public void SetCanPinch(bool canPinch)
	{
		this.canPinch = canPinch;
	}

	public void SetEnable(bool enable)
	{
		enabled = enable;
	}
}
