using Cinemachine;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.World;

public class CameraFixedFollowPhoto : MonoBehaviour
{
	protected CinemachineVirtualCamera m_virCamera;

	protected CinemachineFramingTransposer m_virCameraTransposer;

	protected CinemachinePOV m_virCameraPOV;

	public float distanceMin;

	public float distanceMax;

	protected void Awake()
	{
		m_virCamera = GetComponent<CinemachineVirtualCamera>();
		m_virCameraTransposer = m_virCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
		m_virCameraPOV = m_virCamera.GetCinemachineComponent<CinemachinePOV>();
		if ((bool)m_virCameraPOV)
		{
			m_virCameraPOV.m_VerticalAxis.m_InputAxisName = string.Empty;
			m_virCameraPOV.m_HorizontalAxis.m_InputAxisName = string.Empty;
		}
		BindScreenTouch();
	}

	protected void Update()
	{
	}

	private void OnDestroy()
	{
		UnBindScreenTouch();
	}

	public void BindScreenTouch()
	{
		UnBindScreenTouch();
		ScreenTouch.On_Pinch += On_PinchHandle;
		ScreenTouch.On_Drag += On_DragHandle;
		ScreenTouch.On_DragEnd += On_DragEndHandle;
	}

	public void UnBindScreenTouch()
	{
		ScreenTouch.On_Pinch -= On_PinchHandle;
		ScreenTouch.On_Drag -= On_DragHandle;
		ScreenTouch.On_DragEnd -= On_DragEndHandle;
	}

	public void On_PinchHandle(Gesture gesture)
	{
		float value = m_virCameraTransposer.m_CameraDistance - gesture.deltaPinch;
		m_virCameraTransposer.m_CameraDistance = Mathf.Clamp(value, distanceMin, distanceMax);
	}

	public void On_DragHandle(Gesture gesture)
	{
		if ((bool)gesture.GetCurrentFirstPickedUIElement())
		{
			On_DragEndHandle(gesture);
			return;
		}
		Vector2 deltaPosition = gesture.deltaPosition;
		float num = deltaPosition.x * 30f / (float)Screen.width;
		float num2 = deltaPosition.y * 30f / (float)Screen.height;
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

	public void On_DragEndHandle(Gesture gesture)
	{
		m_virCameraPOV.m_VerticalAxis.m_InputAxisValue = 0f;
		m_virCameraPOV.m_HorizontalAxis.m_InputAxisValue = 0f;
	}
}
