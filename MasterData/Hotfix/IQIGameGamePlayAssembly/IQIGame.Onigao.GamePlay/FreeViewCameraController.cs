using System.Collections.Generic;
using Cinemachine;
using IQIGame.Onigao.Framework;
using Lean.Touch;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class FreeViewCameraController : TCameraController
{
	protected const float VcamScaleFactor = 1f;

	protected const float MinCameraDistance = 1.5f;

	protected const float MaxCameraDistance = 10f;

	protected const float DefaultCameraVerticalAngle = 20f;

	protected const float ReverseAngleDuration = 2f;

	protected CinemachinePOV _vcCharCameraPov;

	protected CinemachineFramingTransposer _vcCharCameraBody;

	protected CinemachineCollider _cameraCollider;

	protected override CinemachineVirtualCamera vcCharCamera => vc_Character;

	protected override CinemachinePOV vcCharCameraPov => _vcCharCameraPov;

	protected override CinemachineFramingTransposer vcCharCameraBody => _vcCharCameraBody;

	protected abstract bool isPlayerMoving { get; }

	protected override void PreloadCamera(GameObject cameraRoot)
	{
		cameraRootBinding = cameraRoot.GetComponent<ObjectBinding>();
		InitBinding(cameraRootBinding);
		_vcCharCameraPov = vc_Character.GetCinemachineComponent<CinemachinePOV>();
		_vcCharCameraBody = vc_Character.GetCinemachineComponent<CinemachineFramingTransposer>();
		_cameraCollider = vc_Character.gameObject.AddComponent<CinemachineCollider>();
		_cameraCollider.m_MinimumDistanceFromTarget = 1f;
		_cameraCollider.m_Strategy = CinemachineCollider.ResolutionStrategy.PullCameraForward;
		_cameraCollider.m_CollideAgainst = LayerMask.GetMask("CameraBlock");
		vcMoveTargetPov = vc_MoveTarget.GetCinemachineComponent<CinemachinePOV>();
		vcMoveTargetBody = vc_MoveTarget.GetCinemachineComponent<CinemachineFramingTransposer>();
		IReadOnlyList<float> mainCityCameraDefaultParam = TableCenter.global.MainCityCameraDefaultParam;
		int num;
		float num2;
		if (mainCityCameraDefaultParam != null)
		{
			num = ((mainCityCameraDefaultParam.Count > 0) ? 1 : 0);
			if (num != 0)
			{
				num2 = mainCityCameraDefaultParam.get_Item(0);
				goto IL_00e7;
			}
		}
		else
		{
			num = 0;
		}
		num2 = _vcCharCameraPov.m_VerticalAxis.Value;
		goto IL_00e7;
		IL_00e7:
		float x = num2;
		float defaultCameraCharacterDistance = ((num != 0) ? mainCityCameraDefaultParam.get_Item(1) : _vcCharCameraBody.m_CameraDistance);
		_defaultCameraCharacterRotate = new Vector2(x, _vcCharCameraPov.m_HorizontalAxis.Value);
		_defaultCameraCharRotateMinMax = new Vector2(_vcCharCameraPov.m_HorizontalAxis.m_MinValue, _vcCharCameraPov.m_HorizontalAxis.m_MaxValue);
		_defaultCameraCharacterDistance = defaultCameraCharacterDistance;
		_fixCameraCharacterRotate = _defaultCameraCharacterRotate;
		_fixCameraCharRotateMinMax = _defaultCameraCharRotateMinMax;
		_fixCameraCharacterDistance = _defaultCameraCharacterDistance;
		vcCharCameraBody.m_CameraDistance = _fixCameraCharacterDistance;
		_cameraCollider.m_DistanceLimit = _fixCameraCharacterDistance;
		SetPOV(vcCharCameraPov, _fixCameraCharacterRotate, _fixCameraCharRotateMinMax);
	}

	protected override bool OnTryPinchScaleCamera(List<LeanFinger> fingers)
	{
		float pinchScale = LeanGesture.GetPinchScale(fingers);
		if (pinchScale != 1f)
		{
			TrySwitchCameraToManual();
			float num = pinchScale - 1f;
			float num2 = Mathf.Clamp(_vcCharCameraBody.m_CameraDistance - num * 1f, 1.5f, 10f);
			_vcCharCameraBody.m_CameraDistance = num2;
			_fixCameraCharacterDistance = num2;
			return true;
		}
		return false;
	}

	protected override void OnTryMouseScrollCamera(float delta)
	{
		TrySwitchCameraToManual();
		float num = Mathf.Clamp(_vcCharCameraBody.m_CameraDistance - delta * 1f, 1.5f, 10f);
		_vcCharCameraBody.m_CameraDistance = num;
		_fixCameraCharacterDistance = num;
	}

	protected override void RotateCamera(Vector2 delta)
	{
		_vcCharCameraPov.m_HorizontalAxis.Value += delta.x * 0.2f;
		_vcCharCameraPov.m_VerticalAxis.Value += delta.y * 0.2f * -1f;
	}

	public void SetCameraRotationY(float value)
	{
		_vcCharCameraPov.m_VerticalAxis.Value = _fixCameraCharacterRotate.x;
		_vcCharCameraPov.m_HorizontalAxis.Value = value;
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (cameraState == CameraStateType.FollowCharacter && isPlayerMoving)
		{
			float value = _vcCharCameraPov.m_VerticalAxis.Value;
			_vcCharCameraPov.m_VerticalAxis.Value = Mathf.Lerp(value, 20f, deltaTime / 2f);
		}
		if (_cameraCollider != null && _vcCharCameraBody != null)
		{
			_cameraCollider.m_DistanceLimit = _vcCharCameraBody.m_CameraDistance;
		}
	}
}
