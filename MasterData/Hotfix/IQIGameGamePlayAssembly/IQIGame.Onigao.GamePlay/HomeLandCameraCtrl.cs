using System;
using System.Collections.Generic;
using Cinemachine;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using Lean.Touch;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandCameraCtrl : TCameraController
{
	private const float VcamScaleFactor = 1f;

	private const float MinCameraDistance = 1.5f;

	private const float MaxCameraDistance = 10f;

	private const float PillarEditMinCameraDistance = 5f;

	private const float PillarEditMaxCameraDistance = 30f;

	private const float PillarEditDefaultCameraDistance = 20f;

	private const float PillarEditVerticalAngle = 90f;

	private const float PillarEditHorizontalAngle = 0f;

	private const float DefaultCameraVerticalAngle = 20f;

	private const float ReverseAngleDuration = 2f;

	private CinemachinePOV _vcCharCameraPov;

	private CinemachineFramingTransposer _vcCharCameraBody;

	public bool isDirty;

	private Vector3 _lastFollowPos;

	private Vector3 _lastCameraDirection;

	private Vector3 _lastCameraPosition;

	private Vector2 _resetCameraCharacterRotate;

	private bool _pillarEditMode;

	private Transform _cameraFollowBeforePillarEdit;

	private Transform _cameraLookAtBeforePillarEdit;

	private Vector2 _cameraRotateBeforePillarEdit;

	private float _cameraDistanceBeforePillarEdit;

	protected override CinemachineVirtualCamera vcCharCamera => vc_Character;

	protected override CinemachinePOV vcCharCameraPov => _vcCharCameraPov;

	protected override CinemachineFramingTransposer vcCharCameraBody => _vcCharCameraBody;

	private HomeLandMainCtrl MainCtrl => parent as HomeLandMainCtrl;

	public override Action<Func<UniTask>> AddPreloadAfterScene => MainCtrl.sceneController.AddPreloadAfterScene;

	public bool IsPillarEditMode => _pillarEditMode;

	public Vector3 PillarEditFocusPosition => MainCtrl.FakerPlayer.unityPosOfData;

	protected bool isPlayerMoving => MainCtrl.gamepadCtrl.isMoving;

	public override PlayerSightFocus.Priority sightPriority => PlayerSightFocus.Priority.MainScene;

	protected override Transform GetPlayerEntityTransform()
	{
		return MainCtrl.FakerPlayer.transform;
	}

	protected override IHouseWall CreateHouseWall(GameObject wallGo)
	{
		return null;
	}

	protected override void OnSceneLoaded()
	{
		base.OnSceneLoaded();
		SetCameraTouchEnable(isEnable: true);
	}

	protected override void PreloadCamera(GameObject cameraRoot)
	{
		cameraRootBinding = cameraRoot.GetComponent<ObjectBinding>();
		InitBinding(cameraRootBinding);
		_vcCharCameraPov = vc_Character.GetCinemachineComponent<CinemachinePOV>();
		_vcCharCameraBody = vc_Character.GetCinemachineComponent<CinemachineFramingTransposer>();
		vcMoveTargetPov = vc_MoveTarget.GetCinemachineComponent<CinemachinePOV>();
		vcMoveTargetBody = vc_MoveTarget.GetCinemachineComponent<CinemachineFramingTransposer>();
		IReadOnlyList<float> mainCityCameraDefaultParam = TableCenter.global.MainCityCameraDefaultParam;
		float x = ((mainCityCameraDefaultParam != null && mainCityCameraDefaultParam.Count > 0) ? mainCityCameraDefaultParam.get_Item(0) : _vcCharCameraPov.m_VerticalAxis.Value);
		_defaultCameraCharacterRotate = new Vector2(x, _vcCharCameraPov.m_HorizontalAxis.Value);
		_defaultCameraCharRotateMinMax = new Vector2(_vcCharCameraPov.m_HorizontalAxis.m_MinValue, _vcCharCameraPov.m_HorizontalAxis.m_MaxValue);
		_defaultCameraCharacterDistance = 11f;
		_fixCameraCharacterRotate = _defaultCameraCharacterRotate;
		_fixCameraCharRotateMinMax = _defaultCameraCharRotateMinMax;
		_fixCameraCharacterDistance = _defaultCameraCharacterDistance;
		vcCharCameraBody.m_CameraDistance = _fixCameraCharacterDistance;
		SetPOV(vcCharCameraPov, _fixCameraCharacterRotate, _fixCameraCharRotateMinMax);
		_resetCameraCharacterRotate = _defaultCameraCharacterRotate;
	}

	protected override bool OnTryPinchScaleCamera(List<LeanFinger> fingers)
	{
		float pinchScale = LeanGesture.GetPinchScale(fingers);
		if (pinchScale != 1f)
		{
			float delta = pinchScale - 1f;
			ApplyCameraZoom(delta);
			return true;
		}
		return false;
	}

	protected override void OnTryMouseScrollCamera(float delta)
	{
		ApplyCameraZoom(delta);
	}

	protected override bool OnTryDragCamera(List<LeanFinger> fingers)
	{
		if (!_pillarEditMode)
		{
			return base.OnTryDragCamera(fingers);
		}
		return LeanGesture.GetScreenDelta(fingers) != Vector2.zero;
	}

	protected override void RotateCamera(Vector2 delta)
	{
		_vcCharCameraPov.m_HorizontalAxis.Value += delta.x * 0.2f;
		_vcCharCameraPov.m_VerticalAxis.Value += delta.y * 0.2f * -1f;
		isDirty = true;
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!_pillarEditMode && MainCtrl.wallShowMode == WallShowMode.Auto && mainCamera != null)
		{
			Vector3 position = mainCamera.transform.position;
			Vector3 forward = mainCamera.transform.forward;
			if ((position - _lastCameraPosition).sqrMagnitude > 0.0025f || (forward - _lastCameraDirection).sqrMagnitude > 1E-05f)
			{
				_lastCameraPosition = position;
				_lastCameraDirection = forward;
				isDirty = true;
			}
		}
		if (_pillarEditMode)
		{
			if (_lastFollowPos != MainCtrl.FakerPlayer.transform.position)
			{
				_lastFollowPos = MainCtrl.FakerPlayer.transform.position;
				isDirty = true;
			}
		}
		else if (cameraState == CameraStateType.FollowCharacter && isPlayerMoving)
		{
			float value = _vcCharCameraPov.m_VerticalAxis.Value;
			_vcCharCameraPov.m_VerticalAxis.Value = Mathf.Lerp(value, 20f, deltaTime / 2f);
			if (_lastFollowPos != vc_Character.Follow.position)
			{
				_lastFollowPos = vc_Character.Follow.position;
				isDirty = true;
			}
		}
	}

	public void ResetCamera()
	{
		SetPOV(vcCharCameraPov, _resetCameraCharacterRotate, _fixCameraCharRotateMinMax);
		vcCharCamera.m_Lens.FieldOfView = 45f;
		CharacterFllowLook(MainCtrl.FakerPlayer.transform, MainCtrl.FakerPlayer.transform);
		isDirty = true;
	}

	public void SetPillarEditMode(bool enabled)
	{
		if (_pillarEditMode != enabled && !(_vcCharCameraPov == null) && !(_vcCharCameraBody == null))
		{
			_pillarEditMode = enabled;
			if (enabled)
			{
				_cameraFollowBeforePillarEdit = vcCharCamera.Follow;
				_cameraLookAtBeforePillarEdit = vcCharCamera.LookAt;
				_cameraRotateBeforePillarEdit = new Vector2(_vcCharCameraPov.m_VerticalAxis.Value, _vcCharCameraPov.m_HorizontalAxis.Value);
				_cameraDistanceBeforePillarEdit = _vcCharCameraBody.m_CameraDistance;
				SetPOV(_vcCharCameraPov, new Vector2(90f, 0f), new Vector2(0f, 0f));
				_vcCharCameraBody.m_CameraDistance = 20f;
				CharacterFllowLook(MainCtrl.FakerPlayer.transform, MainCtrl.FakerPlayer.transform, isInstantly: true);
			}
			else
			{
				Transform transform = ((_cameraFollowBeforePillarEdit != null) ? _cameraFollowBeforePillarEdit : ((Transform)MainCtrl.FakerPlayer.transform));
				Transform lookat = ((_cameraLookAtBeforePillarEdit != null) ? _cameraLookAtBeforePillarEdit : transform);
				SetPOV(_vcCharCameraPov, _cameraRotateBeforePillarEdit, _fixCameraCharRotateMinMax);
				_vcCharCameraBody.m_CameraDistance = _cameraDistanceBeforePillarEdit;
				CharacterFllowLook(transform, lookat, isInstantly: true);
				_cameraFollowBeforePillarEdit = null;
				_cameraLookAtBeforePillarEdit = null;
			}
			isDirty = true;
		}
	}

	private void ApplyCameraZoom(float delta)
	{
		if (!_pillarEditMode)
		{
			TrySwitchCameraToManual();
		}
		float min = (_pillarEditMode ? 5f : 1.5f);
		float max = (_pillarEditMode ? 30f : 10f);
		_vcCharCameraBody.m_CameraDistance = Mathf.Clamp(_vcCharCameraBody.m_CameraDistance - delta * 1f, min, max);
		isDirty = true;
	}

	public void NewCameraGesture(List<LeanFinger> fingers)
	{
		if (MainCtrl.editCtrl.IsEdit)
		{
			return;
		}
		_tempFingers.Clear();
		foreach (LeanFinger finger in fingers)
		{
			if (!finger.StartedOverGui && !finger.Up)
			{
				_tempFingers.Add(finger);
				noStartGuiFingers.Add(finger);
			}
		}
		if (_tempFingers.Count != 0 && !OnTryPinchScaleCamera(_tempFingers))
		{
			OnTryDragCamera(_tempFingers);
		}
	}

	public void SetCameraTouchEnable(bool isEnable)
	{
		MainCtrl.gamepadCtrl.onTouchGesture -= NewCameraGesture;
		MainCtrl.gamepadCtrl.onTouchUp -= CameraTouchUp;
		MainCtrl.gamepadCtrl.onTouchTap -= CameraTouchTap;
		if (isEnable)
		{
			MainCtrl.gamepadCtrl.onTouchGesture += NewCameraGesture;
			MainCtrl.gamepadCtrl.onTouchUp += CameraTouchUp;
			MainCtrl.gamepadCtrl.onTouchTap += CameraTouchTap;
		}
	}

	protected override void OnDispose()
	{
		_cameraFollowBeforePillarEdit = null;
		_cameraLookAtBeforePillarEdit = null;
		base.OnDispose();
	}
}
