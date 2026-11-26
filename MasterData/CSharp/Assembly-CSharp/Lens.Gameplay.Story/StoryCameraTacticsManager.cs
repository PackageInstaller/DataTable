using System;
using Cinemachine;
using DG.Tweening;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class StoryCameraTacticsManager : NewCameraTacticsBase
{
	private GameObject LookAtPoint;

	private Action currCallback;

	private bool cameraDragActive;

	private const float GAMEPAD_ROTATE_SPEED = 150f;

	private const float MOUSE_DRAG_DEGREES_PER_WIDTH = 120f;

	private const float MOUSE_DRAG_DEGREES_PER_HEIGHT = 60f;

	private Tween m_MoveTween;

	private Tween m_RotateTween;

	private Tween m_ShakeTween;

	private bool isPendingRecycle;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		if (!LookAtPoint)
		{
			LookAtPoint = new GameObject("pre_LookAtPoint");
			LookAtPoint.transform.position = Vector3.zero;
		}
	}

	public override void Update()
	{
	}

	public override void LateUpdate()
	{
	}

	public override void Dispose()
	{
		KillTween();
		if ((bool)LookAtPoint)
		{
			UnityEngine.Object.Destroy(LookAtPoint);
		}
	}

	public Vector3 GetCameraPos()
	{
		return cineMachineCamera.transform.position;
	}

	public void SetCameraPos(Vector3 pos)
	{
		KillTween();
		cineMachineCamera.transform.position = pos;
	}

	public Vector3 GetCameraEuler()
	{
		return cineMachineCamera.transform.eulerAngles;
	}

	public void SetCameraEuler(Vector3 euler)
	{
		KillTween();
		cineMachineCamera.transform.eulerAngles = euler;
	}

	public Quaternion GetCameraQua()
	{
		return cineMachineCamera.transform.rotation;
	}

	public void SetCameraQua(Quaternion qua)
	{
		KillTween();
		cineMachineCamera.transform.rotation = qua;
	}

	public void SetCameraDragActive(bool isActive)
	{
		cameraDragActive = isActive;
	}

	public bool GetCameraDragIsActive()
	{
		return cameraDragActive;
	}

	public void SetCameraActive(bool isActive)
	{
		cineMachineCamera.gameObject.SetActive(isActive);
	}

	public void SetCameraPosQua(Vector3 pos, Quaternion qua)
	{
		KillTween();
		if (Vector3.Distance(pos, Vector3.zero) > 0f)
		{
			cineMachineCamera.transform.position = pos;
		}
		if (Quaternion.Angle(qua, Quaternion.identity) > 0f)
		{
			cineMachineCamera.transform.rotation = qua;
		}
	}

	public void SetCameraInputDrag(float x, float y)
	{
		if (cameraDragActive)
		{
			float num = x * 120f / (float)Screen.width;
			float num2 = y * 60f / (float)Screen.height;
			if ((double)Mathf.Abs(num) <= 0.08)
			{
				num = 0f;
			}
			if ((double)Mathf.Abs(num2) <= 0.08)
			{
				num2 = 0f;
			}
			ApplyRotateDelta(num, num2);
		}
	}

	private void ApplyRotateDelta(float deltaX, float deltaY)
	{
		if (cameraDragActive && !(pov == null))
		{
			float rawBaseSensitivity = CameraManager.globalConfig.RawBaseSensitivity;
			pov.m_HorizontalAxis.Value += deltaX * rawBaseSensitivity;
			pov.m_VerticalAxis.Value += deltaY * rawBaseSensitivity;
		}
	}

	public void ApplyGamepadRotate(float stickX, float stickY)
	{
		if (cameraDragActive && !(pov == null))
		{
			if (CameraManager.PadCameraHorizontalFlip)
			{
				stickX = 0f - stickX;
			}
			if (CameraManager.PadCameraVerticalFlip)
			{
				stickY = 0f - stickY;
			}
			float deltaTime = Time.deltaTime;
			float deltaX = stickX * Mathf.Abs(stickX) * 150f * deltaTime;
			float deltaY = stickY * Mathf.Abs(stickY) * 150f * deltaTime;
			ApplyRotateDelta(deltaX, deltaY);
		}
	}

	public void SetCameraVHByPos(Vector3 centerPos, Vector3 playerPos, Vector3 cameraPos)
	{
		centerPos.y++;
		Vector2 vector = new Vector2(centerPos.x, centerPos.z);
		Vector2 vector2 = new Vector2(playerPos.x, playerPos.z);
		Vector2 vector3 = new Vector2(cameraPos.x, cameraPos.z);
		Vector2 vector4 = vector2 - vector;
		Vector2 to = vector3 - vector;
		float magnitude = to.magnitude;
		float num = Vector2.Angle(vector4, to);
		bool flag = Vector3.Cross(playerPos - centerPos, cameraPos - centerPos).y < 0f;
		if (num > 145f)
		{
			num = 145f;
		}
		else if (num < 45f)
		{
			num = 45f;
		}
		Vector3 vector5 = Quaternion.AngleAxis(flag ? (0f - num) : num, Vector3.up) * new Vector3(vector4.x, 0f, vector4.y).normalized * magnitude + new Vector3(centerPos.x, 0f, centerPos.z);
		cameraPos = new Vector3(vector5.x, cameraPos.y, vector5.z);
		Vector3 vector6 = centerPos - cameraPos;
		Vector3 vector7 = new Vector3(centerPos.x, 0f, centerPos.z) - vector5;
		float value = Vector3.Angle(vector6, vector7) * (float)((cameraPos.y > centerPos.y) ? 1 : (-1));
		float value2 = Vector3.Angle(Vector3.forward, vector7) * (float)((!(Vector3.Cross(Vector3.forward, vector7).y < 0f)) ? 1 : (-1));
		pov.m_HorizontalAxis.Value = value2;
		pov.m_VerticalAxis.Value = value;
	}

	public void CopyFramingTransposerTransposerValue(CinemachineFramingTransposer framingTransposer)
	{
		if (!(framingTransposer == null))
		{
			transposer.m_TrackedObjectOffset = framingTransposer.m_TrackedObjectOffset;
			transposer.m_CameraDistance = framingTransposer.m_CameraDistance;
		}
	}

	public void CopyCinemachineVirtualCameraValue(CinemachineVirtualCamera virtualCamera)
	{
		if (!(virtualCamera == null))
		{
			cineMachineCamera.Follow = virtualCamera.Follow;
			cineMachineCamera.LookAt = virtualCamera.LookAt;
			cineMachineCamera.m_Lens = virtualCamera.m_Lens;
		}
	}

	public void CopyCinemachinePOVValue(CinemachinePOV cinemachinePOV)
	{
		if (!(cinemachinePOV == null))
		{
			pov.m_HorizontalAxis.Value = cinemachinePOV.m_HorizontalAxis.Value;
			pov.m_VerticalAxis.Value = cinemachinePOV.m_VerticalAxis.Value;
		}
	}

	public void ResetLookAt()
	{
		cineMachineCamera.Follow = LookAtPoint.transform;
		cineMachineCamera.LookAt = LookAtPoint.transform;
	}

	public void KillTween()
	{
		currCallback?.Invoke();
		currCallback = null;
		if (m_MoveTween != null && m_MoveTween.active)
		{
			m_MoveTween.Kill(complete: true);
		}
		if (m_RotateTween != null && m_RotateTween.active)
		{
			m_RotateTween.Kill(complete: true);
		}
		if (m_ShakeTween != null && m_ShakeTween.active)
		{
			m_ShakeTween.Kill(complete: true);
		}
	}

	public void PlayShake(float time, float strength = 20f, Action callback = null)
	{
		KillTween();
		currCallback = callback;
		m_ShakeTween = cineMachineCamera.transform.DORelativeShakePosition(time, strength, 20, 90f, snapping: false, fadeOut: false);
		m_ShakeTween.onComplete = () =>
		{
			currCallback?.Invoke();
			currCallback = null;
		};
	}

	public void SetTargetPosQua(Vector3 targetPos, Quaternion targetQua, float durationTime, int tweenStyle, Action callback)
	{
		KillTween();
		currCallback = callback;
		bool flag = false;
		if (Vector3.Distance(targetPos, Vector3.zero) > 0f)
		{
			m_MoveTween = cineMachineCamera.transform.DORelativeMove(targetPos, durationTime).SetEase((Ease)tweenStyle);
			flag = true;
			Tween moveTween = m_MoveTween;
			moveTween.onComplete = (TweenCallback)Delegate.Combine(moveTween.onComplete, (TweenCallback)(() =>
			{
				KillTween();
			}));
			m_MoveTween.Play();
		}
		if (Quaternion.Angle(targetQua, Quaternion.identity) > 0f)
		{
			m_RotateTween = cineMachineCamera.transform.DORotateQuaternion(targetQua, durationTime).SetEase((Ease)tweenStyle);
			flag = true;
			Tween rotateTween = m_RotateTween;
			rotateTween.onComplete = (TweenCallback)Delegate.Combine(rotateTween.onComplete, (TweenCallback)(() =>
			{
				KillTween();
			}));
			m_RotateTween.Play();
		}
		if (!flag)
		{
			KillTween();
		}
	}

	public void SetFreeRotationCamera(float offsetY, float cameraDis, float verticalAxisMax, float verticalAxisMin)
	{
		CinemachineFramingTransposer cinemachineFramingTransposer = cineMachineCamera.AddCinemachineComponent<CinemachineFramingTransposer>();
		CinemachinePOV cinemachinePOV = cineMachineCamera.AddCinemachineComponent<CinemachinePOV>();
		cinemachineFramingTransposer.m_TrackedObjectOffset.y = offsetY;
		cinemachineFramingTransposer.m_CameraDistance = cameraDis;
		cinemachinePOV.m_HorizontalAxis.m_InputAxisName = "";
		cinemachinePOV.m_VerticalAxis.m_InputAxisName = "";
		cinemachinePOV.m_VerticalAxis.m_MaxValue = verticalAxisMax;
		cinemachinePOV.m_VerticalAxis.m_MinValue = verticalAxisMin;
		cineMachineCamera.Follow = LookAtPoint.transform;
		cineMachineCamera.LookAt = LookAtPoint.transform;
		pov = cineMachineCamera.GetCinemachineComponent<CinemachinePOV>();
		transposer = cineMachineCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
	}

	public void SetLookAtPosition(Vector3 position)
	{
		LookAtPoint.transform.position = position;
	}

	public void SetCameraVerticalLimits(float maxValue, float minValue)
	{
		if (!(pov == null))
		{
			pov.m_VerticalAxis.m_MaxValue = maxValue;
			pov.m_VerticalAxis.m_MinValue = minValue;
		}
	}

	public Transform GetLookAtTransfrom()
	{
		return LookAtPoint.transform;
	}

	public override void OnReset()
	{
		base.OnReset();
		isPendingRecycle = false;
	}

	public void DeactivateAfterBlend()
	{
		isPendingRecycle = true;
		SetEnabled(isEnable: false);
	}

	public override void SetEnabled(bool isEnable)
	{
		if (isEnable)
		{
			isPendingRecycle = false;
		}
		base.SetEnabled(isEnable);
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		if (isPendingRecycle)
		{
			isPendingRecycle = false;
			Dispose();
			CameraManager.RemoveTactics(this);
		}
	}
}
