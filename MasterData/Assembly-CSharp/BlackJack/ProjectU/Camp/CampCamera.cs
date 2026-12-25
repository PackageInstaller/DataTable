using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Camp;

public class CampCamera(GameObject p1) : ManualCamera(p1)
{
	public bool m_isNeedResume;

	public Transform m_aimTransform;

	public Vector3 m_defaultPosition;

	public float m_offsetUp = 0.6f;

	public float m_offsetDown = 0.6f;

	public float m_offsetLeft = 1f;

	public float m_offsetRight = 1f;

	public float m_maxOffset;

	public float m_preDistance;

	public float m_currentSmoothZoomTime;

	public float m_smoothZoomTotalTime;

	public Action m_onCameraZoomEnd;

	public float m_xDamping;

	public float m_yDamping;

	public float m_zDamping;

	public CampCameraSetting m_campCameraSetting;

	public void Init()
	{
		Initialize();
		m_cameraZoomDollyCart = m_virtualCamera.GetCinemachineComponent<CinemachineTrackedDolly>();
		m_xDamping = m_cameraZoomDollyCart.m_XDamping;
		m_yDamping = m_cameraZoomDollyCart.m_YDamping;
		m_zDamping = m_cameraZoomDollyCart.m_ZDamping;
		m_campCameraSetting = m_root.GetOrAddComponent<CampCameraSetting>();
		ReadSettingData();
		m_currentZoomValue = m_defaultZoomValue;
		ApplyCameraZoomValue();
		m_currentSmoothZoomTime = m_smoothZoomTotalTime;
		if (m_aimTransform != null)
		{
			m_defaultPosition = m_campCameraSetting.m_virtualCameraLookAt.localPosition;
			m_position = m_defaultPosition;
			m_smoothMoveTargetPosition = m_defaultPosition;
		}
		float num = 1.7777778f;
		float num2 = 1.3333334f;
		float num3 = Mathf.Clamp((float)Screen.width * 1f / (float)Screen.height, num2, num);
		float num4 = 27f;
		float fieldOfView = 36f - (36f - num4) * (num3 - num2) / (num - num2);
		m_virtualCamera.m_Lens.FieldOfView = fieldOfView;
		Enable();
	}

	public void SetCampCameraDefaultZoomPosition(bool p1 = false, Action p2 = null)
	{
		m_cameraZoomDollyCart.m_XDamping = 0f;
		m_cameraZoomDollyCart.m_YDamping = 0f;
		m_cameraZoomDollyCart.m_ZDamping = 0f;
		if (p1)
		{
			m_currentZoomValue = m_defaultZoomValue;
			m_currentSmoothZoomTime = m_smoothZoomTotalTime;
		}
		else
		{
			m_onCameraZoomEnd = p2;
			m_currentZoomValue = m_minZoomValue;
			m_currentSmoothZoomTime = 0f;
		}
		ApplyCameraZoomValue();
	}

	public void SetCampCameraZoomNormalPosition(float p1, bool p2 = false, Action p3 = null)
	{
		m_cameraZoomDollyCart.m_XDamping = 0f;
		m_cameraZoomDollyCart.m_YDamping = 0f;
		m_cameraZoomDollyCart.m_ZDamping = 0f;
		float currentZoomValue = m_minZoomValue + (m_maxZoomValue - m_minZoomValue) * p1;
		if (p2)
		{
			m_currentZoomValue = currentZoomValue;
			m_currentSmoothZoomTime = m_smoothZoomTotalTime + 1f;
		}
		else
		{
			m_onCameraZoomEnd = p3;
			m_currentZoomValue = m_minZoomValue;
			m_currentSmoothZoomTime = 0f;
		}
		ApplyCameraZoomValue();
	}

	public override void Enable()
	{
		m_cameraRight = Vector3.right;
		m_cameraForward = Vector3.up;
	}

	public override void Reset()
	{
		base.Reset();
		SetCampCameraDefaultZoomPosition(p1: true);
	}

	public override void Tick(float p1)
	{
		if (MainCamera == null || !MainCamera.enabled)
		{
			return;
		}
		UpdateManualMoveSpeedFactor();
		SmoothUpdateCameraZoomValue(p1);
		if (!IsSmoothZooming() && UpdateTouch(p1))
		{
			m_touchMoveVelocity = Vector3.zero;
			RangeCheckAndResume();
		}
		if (m_isNeedResume)
		{
			SmoothUpdateCameraPosition(p1);
		}
		if (m_aimTransform != null)
		{
			m_aimTransform.localPosition = new Vector3(m_position.x, m_position.y, m_defaultPosition.z);
		}
		if (m_cameraZoomDollyCart != null && (double)Mathf.Abs(m_cameraZoomDollyCart.m_PathPosition - m_currentZoomValue + m_minZoomValue) > 1E-05)
		{
			if (!m_isNeedResume)
			{
				m_cameraMoveEndAction = CameraMoveEndAction;
				m_isNeedResume = true;
				m_currentSmoothMoveTime = 0f;
				m_smoothMoveStartPosition = m_position;
			}
			ApplyCameraZoomValue();
			UpdateOffsetRangeValue();
		}
		if (m_campCameraSetting.m_forceUpdate)
		{
			ReadSettingData();
		}
		Transform transform = MainCamera.transform;
		AudioPlayUtility.Set3DListener(transform.position, transform.rotation);
	}

	public void RegisterEvent()
	{
		EventOnTouchTap += OnEventOnTouchTap;
	}

	public void UnRegisterEvent()
	{
		EventOnTouchTap -= OnEventOnTouchTap;
	}

	public void FocusTo(GameObject p1)
	{
		m_currentZoomValue = m_minZoomValue;
	}

	private void ApplyCameraZoomValue()
	{
		m_cameraZoomDollyCart.m_PathPosition = CurrentZoomValue;
	}

	private void UpdateManualMoveSpeedFactor()
	{
		float num = Vector3.Distance(m_position, m_defaultPosition);
		if (num < m_preDistance)
		{
			m_manualMoveSpeedFactor = m_campCameraSetting.m_manualMoveSpeedFactor;
		}
		else
		{
			m_manualMoveSpeedFactor = m_campCameraSetting.m_manualMoveSpeedFactor * Mathf.Max(1f - num / m_maxOffset, 0.15f);
		}
		m_campCameraSetting.m_curManualMoveSpeedFactor = m_manualMoveSpeedFactor;
		m_preDistance = num;
	}

	private void ReadSettingData()
	{
		CinemachineSmoothPath cinemachineSmoothPath = m_campCameraSetting.m_cinemachineSmoothPath;
		m_minZoomValue = m_campCameraSetting.m_manualZoomSpeedFactor;
		m_maxZoomValue = ((cinemachineSmoothPath != null) ? ((float)(cinemachineSmoothPath.m_Waypoints.Length - 1) + m_minZoomValue) : 3f);
		m_defaultZoomValue = m_minZoomValue + (m_maxZoomValue - m_minZoomValue) * m_campCameraSetting.m_defaultZoomPercent;
		UpdateOffsetRangeValue();
		m_smoothMoveTotalTime = m_campCameraSetting.m_resetPositionTotalTime;
		m_smoothZoomTotalTime = m_campCameraSetting.m_smoothZoomTotalTime;
		m_aimTransform = m_campCameraSetting.m_virtualCameraLookAt;
	}

	private void UpdateOffsetRangeValue()
	{
		float zoomAffectOffsetPercent = m_campCameraSetting.m_zoomAffectOffsetPercent;
		float num = zoomAffectOffsetPercent + (1f - zoomAffectOffsetPercent) * (1f - m_currentZoomValue / m_maxZoomValue);
		m_offsetUp = m_campCameraSetting.m_offsetUp * num;
		m_offsetDown = m_campCameraSetting.m_offsetDown * num;
		m_offsetLeft = m_campCameraSetting.m_offsetLeft * num;
		m_offsetRight = m_campCameraSetting.m_offsetRight * num;
		m_maxOffset = Mathf.Max(Mathf.Sqrt(Mathf.Pow(m_offsetUp + m_offsetLeft, 2f)), Mathf.Sqrt(Mathf.Pow(m_offsetUp + m_offsetRight, 2f)), Mathf.Sqrt(Mathf.Pow(m_offsetDown + m_offsetLeft, 2f)), Mathf.Sqrt(Mathf.Pow(m_offsetDown + m_offsetRight, 2f)));
	}

	private void RangeCheckAndResume()
	{
		float num = m_defaultPosition.x - m_position.x;
		if (num > 0f && num > m_offsetLeft)
		{
			m_position.x = m_defaultPosition.x - m_offsetLeft;
		}
		else if (num < 0f && 0f - num > m_offsetRight)
		{
			m_position.x = m_defaultPosition.x + m_offsetRight;
		}
		float num2 = m_defaultPosition.y - m_position.y;
		if (num2 > 0f && num2 > m_offsetDown)
		{
			m_position.y = m_defaultPosition.y - m_offsetDown;
		}
		else if (num2 < 0f && 0f - num2 > m_offsetUp)
		{
			m_position.y = m_defaultPosition.y + m_offsetUp;
		}
	}

	public bool IsSmoothZooming()
	{
		if (m_smoothZoomTotalTime > 0f)
		{
			return m_currentSmoothZoomTime <= m_smoothZoomTotalTime;
		}
		return false;
	}

	protected void SmoothUpdateCameraZoomValue(float p1)
	{
		if (!IsSmoothZooming())
		{
			if (m_onCameraZoomEnd != null)
			{
				Action onCameraZoomEnd = m_onCameraZoomEnd;
				m_onCameraZoomEnd = null;
				onCameraZoomEnd();
			}
			m_cameraZoomDollyCart.m_XDamping = m_xDamping;
			m_cameraZoomDollyCart.m_YDamping = m_yDamping;
			m_cameraZoomDollyCart.m_ZDamping = m_zDamping;
		}
		else
		{
			m_currentSmoothZoomTime += p1;
			float k = Mathf.Clamp01(m_currentSmoothZoomTime / m_smoothZoomTotalTime);
			m_currentZoomValue = Mathf.LerpUnclamped(m_minZoomValue, m_defaultZoomValue, Easing.Sinusoidal.InOut(k));
		}
	}

	private void OnEventOnTouchTap(Vector2 p1)
	{
		Vector3 position = MainCamera.ScreenToViewportPoint(new Vector3(p1.x, p1.y, 0f));
		position.z = MainCamera.nearClipPlane;
		Vector3 normalized = (MainCamera.ViewportToWorldPoint(position) - MainCamera.transform.position).normalized;
		Ray ray = new Ray(MainCamera.transform.position, normalized);
		int num = LayerMask.NameToLayer("Character");
		bool flag = Physics.Raycast(ray, out var hitInfo, 1000f, 1 << num);
		if (!flag)
		{
			num = LayerMask.NameToLayer("Shouban");
			flag = Physics.Raycast(ray, out hitInfo, 1000f, 1 << num);
		}
		if (flag)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.CampCameraClick, hitInfo.transform);
		}
	}

	private void CameraMoveEndAction()
	{
		m_isNeedResume = false;
	}
}
