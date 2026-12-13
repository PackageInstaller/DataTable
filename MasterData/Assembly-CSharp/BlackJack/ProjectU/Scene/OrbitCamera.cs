using System;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using Cinemachine.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class OrbitCamera : ManualCamera
{
	private OrbitCameraSettings m_orbitSetting;

	private GameObject m_orbitRoot;

	private GameObject m_orbitAim;

	private float m_orbitDistance;

	private float m_orbitRotateYaw;

	private float m_timeScale = 1f;

	private OrbitCameraMoveMode m_cameraMoveMode;

	private GameObject m_upDownRoot;

	private Vector3 m_minWorldPos;

	private Vector3 m_maxWorldPos;

	private Quaternion m_startOribtRotation;

	private Quaternion m_targetOribtRotation;

	private Vector3 m_targetUpDownPosition;

	private Vector3 m_startUpDownPosition;

	private CameraConditionShake m_cameraShake;

	protected float OrbitRotateSpeed
	{
		get
		{
			if (!(null != m_orbitSetting))
			{
				return 20f;
			}
			return m_orbitSetting.m_oribtSpeed;
		}
	}

	protected float UpDownSpeed
	{
		get
		{
			if (!(null != m_orbitSetting))
			{
				return 0.2f;
			}
			return m_orbitSetting.m_upDownSpeed;
		}
	}

	public OrbitCamera(GameObject _1)
		: base(_1)
	{
		m_orbitSetting = _1.GetComponentInChildren<OrbitCameraSettings>();
		m_orbitRoot = ((null != m_orbitSetting && null != m_orbitSetting.m_oribtRoot) ? m_orbitSetting.m_oribtRoot.gameObject : m_root);
		m_orbitAim = ((null != m_orbitSetting && null != m_orbitSetting.m_oribtAimTrans) ? m_orbitSetting.m_oribtAimTrans.gameObject : ((m_virtualCamera.LookAt != null) ? m_virtualCamera.LookAt.gameObject : m_root));
		m_orbitDistance = Vector3.Distance(m_orbitRoot.transform.position, m_orbitAim.transform.position);
		m_orbitDistance = ((m_orbitDistance < 0.1f) ? 10f : m_orbitDistance);
		m_orbitRotateYaw = m_orbitRoot.transform.eulerAngles.y;
		m_upDownRoot = ((null != m_orbitSetting && null != m_orbitSetting.m_upDownRoot) ? m_orbitSetting.m_upDownRoot.gameObject : m_root);
		m_minWorldPos = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		m_maxWorldPos = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		if (null != m_orbitSetting && null != m_orbitSetting.m_upDownPathTran)
		{
			CinemachineSmoothPath component = m_orbitSetting.m_upDownPathTran.GetComponent<CinemachineSmoothPath>();
			if (component != null)
			{
				Vector3 vector = component.EvaluatePosition(component.MinPos);
				Vector3 vector2 = component.EvaluatePosition(component.MaxPos);
				m_minWorldPos = ((vector.y < vector2.y) ? vector : vector2);
				m_maxWorldPos = ((vector.y > vector2.y) ? vector : vector2);
			}
		}
		m_cameraShake = m_root.GetComponent<CameraConditionShake>();
	}

	public override void Initialize()
	{
		base.Initialize();
		m_cameraFollowMode = CameraFollowMode.Default;
		InitializeDefaultValue();
	}

	public override void InitializeDefaultValue()
	{
		m_cameraZoomDollyCart = m_virtualCamera.GetCinemachineComponent<CinemachineTrackedDolly>();
		if (null != m_cameraZoomDollyCart)
		{
			m_minZoomValue = 1f;
			m_maxZoomValue = 2f;
			float num = (m_cameraZoomDollyCart.m_PathPosition - m_cameraZoomDollyCart.m_Path.MinPos) / (m_cameraZoomDollyCart.m_Path.MaxPos - m_cameraZoomDollyCart.m_Path.MinPos);
			m_defaultZoomValue = (m_currentZoomValue = 1f + num);
			m_cameraZoomDollyCart.m_PositionUnits = CinemachinePathBase.PositionUnits.Normalized;
		}
		float fieldOfView = m_virtualCamera.m_Lens.FieldOfView;
		float num2 = 1.7777778f;
		float num3 = fieldOfView * ((float)Math.PI / 180f);
		float num4 = 2f * Mathf.Atan(Mathf.Tan(num3 / 2f) * num2);
		float num5 = (float)Screen.width / (float)Screen.height;
		float num6 = Mathf.Tan(num4 / 2f);
		float b = 2f * Mathf.Atan(num6 / num5) * 57.29578f;
		float a = Mathf.Max(fieldOfView, 40f);
		m_cameraFieldOfView = Mathf.Max(Mathf.Min(a, b), fieldOfView);
		m_virtualCamera.m_Lens.FieldOfView = m_cameraFieldOfView;
		m_cameraRight = Vector3.right;
		m_cameraForward = Vector3.up;
		m_position = m_root.transform.localPosition;
		m_manualMoveSpeedFactor = CameraConstDefine.m_sceneCameraManualMoveSpeedFactor;
		m_autoMoveSpeed = CameraConstDefine.m_sceneCameraAutoMoveSpeed;
		m_startRotation = (m_targetRotation = (m_currentRotation = (m_defaultRotation = CameraConstDefine.m_sceneCameraDefaultRotation)));
	}

	public override void Enable()
	{
		m_root.SetActiveSafely(_1: true);
	}

	public override void Disable()
	{
		m_root.SetActiveSafely(_1: false);
	}

	public override void Tick(float _1)
	{
		if (IsSmoothOrbitMoving())
		{
			SmoothUpdateFaceTarget(_1);
		}
		else if (IsDampMoving())
		{
			DampUpdateFaceTarget(_1);
		}
		else
		{
			Vector3 position = m_position;
			UpdateTouch(_1);
			Vector3 vector = m_position - position;
			UpdateCameraPosition(vector);
		}
		if (MainCamera != null)
		{
			AudioPlayUtility.Set3DListener(MainCamera.transform.position, MainCamera.transform.rotation);
		}
	}

	public void OrbitCameraFaceTarget(GameObject _1, Action _1 = null)
	{
		if (null == _1)
		{
			return;
		}
		m_cameraMoveEndAction = _1;
		m_currentSmoothMoveTime = 0f;
		Vector3 vector = -_1.transform.forward;
		vector.y = m_orbitRoot.transform.forward.y;
		vector = vector.normalized;
		m_targetOribtRotation = Quaternion.LookRotation(vector);
		GameObject gameObject = ((m_virtualCamera.LookAt != null) ? m_virtualCamera.LookAt.gameObject : m_orbitAim);
		float num = _1.transform.position.y - gameObject.transform.position.y;
		Vector3 position = m_upDownRoot.transform.position;
		m_targetUpDownPosition = ClampUpDownToTargetY(position.y + num);
		if (m_cameraMoveMode == OrbitCameraMoveMode.Smooth)
		{
			float num2 = 180f;
			float num3 = 5f;
			m_startOribtRotation = m_orbitRoot.transform.rotation;
			float a = Mathf.Abs(Quaternion.Angle(m_targetOribtRotation, m_startOribtRotation)) / num2;
			m_startUpDownPosition = position;
			float b = Mathf.Abs(num / num3);
			m_smoothMoveTotalTime = Mathf.Max(a, b);
			if (!IsSmoothOrbitMoving())
			{
				MoveEnd();
			}
		}
		else
		{
			m_smoothMoveTotalTime = 5f;
			if (!IsDampMoving())
			{
				MoveEnd();
			}
		}
	}

	public override void UpdateCameraNoise()
	{
		if (null != m_cameraShake)
		{
			m_cameraShake.UpdateNoise();
		}
	}

	public void OrbitSetting(OrbitCameraMoveMode _1, float _1)
	{
		m_cameraMoveMode = _1;
		m_timeScale = _1;
	}

	protected void UpdateCameraPosition(Vector3 _1)
	{
		float num = 0f;
		if (null != m_cameraZoomDollyCart)
		{
			num = Mathf.Abs(m_cameraZoomDollyCart.m_PathPosition - CurrentZoomValue);
			m_cameraZoomDollyCart.m_PathPosition = CurrentZoomValue;
		}
		if (Mathf.Abs(_1.x) > Mathf.Abs(_1.y))
		{
			m_orbitRotateYaw -= _1.x * OrbitRotateSpeed;
			Vector3 eulerAngles = m_orbitRoot.transform.eulerAngles;
			m_orbitRoot.transform.rotation = Quaternion.Euler(eulerAngles.x, m_orbitRotateYaw, eulerAngles.z);
			m_orbitRoot.transform.position = m_orbitRoot.transform.rotation * new Vector3(0f, 0f, 0f - m_orbitDistance) + m_orbitAim.transform.position;
		}
		else if (Mathf.Abs(_1.y) > float.Epsilon)
		{
			Vector3 position = m_upDownRoot.transform.position;
			m_upDownRoot.transform.position = ClampUpDownToTargetY(position.y + _1.y * UpDownSpeed);
		}
		if (num > 0.1f || Mathf.Abs(_1.x) > 0.1f || Mathf.Abs(_1.y) > 0.1f)
		{
			UpdateCameraNoise();
		}
	}

	protected Vector3 ClampUpDownToTargetY(float _1)
	{
		Vector3 position = m_upDownRoot.transform.position;
		position.y = Mathf.Clamp(_1, m_minWorldPos.y, m_maxWorldPos.y);
		return position;
	}

	protected void SmoothUpdateFaceTarget(float _1)
	{
		m_currentSmoothMoveTime += _1 * m_timeScale;
		float t = Easing.Sinusoidal.InOut(Mathf.Clamp01(m_currentSmoothMoveTime / m_smoothMoveTotalTime));
		m_orbitRoot.transform.rotation = Quaternion.Lerp(m_startOribtRotation, m_targetOribtRotation, t);
		m_orbitRoot.transform.position = m_orbitRoot.transform.rotation * new Vector3(0f, 0f, 0f - m_orbitDistance) + m_orbitAim.transform.position;
		m_orbitRotateYaw = m_orbitRoot.transform.eulerAngles.y;
		m_upDownRoot.transform.position = Vector3.Lerp(m_startUpDownPosition, m_targetUpDownPosition, t);
		if (!IsSmoothOrbitMoving())
		{
			MoveEnd();
		}
	}

	protected void DampUpdateFaceTarget(float _1)
	{
		_1 *= m_timeScale;
		float num = 0.25f;
		float num2 = _1 / num;
		float t = num2 - num2 * num2 / 2f;
		m_orbitRoot.transform.rotation = Quaternion.Slerp(m_orbitRoot.transform.rotation, m_targetOribtRotation, t);
		m_orbitRoot.transform.position = m_orbitRoot.transform.rotation * new Vector3(0f, 0f, 0f - m_orbitDistance) + m_orbitAim.transform.position;
		m_orbitRotateYaw = m_orbitRoot.transform.eulerAngles.y;
		Vector3 position = m_upDownRoot.transform.position;
		float num3 = Damper.Damp(m_targetUpDownPosition.y - position.y, num, _1);
		position.y += num3;
		m_upDownRoot.transform.position = position;
		if (!IsDampMoving())
		{
			MoveEnd();
		}
	}

	protected bool IsDampMoving()
	{
		if (m_smoothMoveTotalTime > 0f)
		{
			bool flag = Mathf.Abs(Quaternion.Dot(m_orbitRoot.transform.rotation, m_targetOribtRotation)) >= 0.999f;
			bool flag2 = Mathf.Abs(m_upDownRoot.transform.position.y - m_targetUpDownPosition.y) <= 0.001f;
			if (flag)
			{
				return !flag2;
			}
			return true;
		}
		return false;
	}

	protected bool IsSmoothOrbitMoving()
	{
		if (m_cameraMoveMode == OrbitCameraMoveMode.Smooth)
		{
			return IsSmoothMoving();
		}
		return false;
	}

	protected void MoveEnd()
	{
		m_currentSmoothMoveTime = 0f;
		m_smoothMoveTotalTime = 0f;
		m_orbitRoot.transform.rotation = m_targetOribtRotation;
		m_orbitRoot.transform.position = m_orbitRoot.transform.rotation * new Vector3(0f, 0f, 0f - m_orbitDistance) + m_orbitAim.transform.position;
		m_orbitRotateYaw = m_orbitRoot.transform.eulerAngles.y;
		m_upDownRoot.transform.position = m_targetUpDownPosition;
		CameraMoveEnd();
	}
}
