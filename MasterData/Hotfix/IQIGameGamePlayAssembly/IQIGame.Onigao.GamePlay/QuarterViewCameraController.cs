using CfgTable;
using Cinemachine;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class QuarterViewCameraController : TCameraController
{
	public const float SwitchTweenDuration = 1f;

	protected CinemachineVirtualCamera vc_CharacterAlternative;

	protected int _characterCameraIndex;

	protected CinemachineVirtualCamera[] _vcCharCameras = new CinemachineVirtualCamera[2];

	protected CinemachinePOV[] _vcCharCameraPovs = new CinemachinePOV[2];

	protected CinemachineFramingTransposer[] _vcCharCameraBodys = new CinemachineFramingTransposer[2];

	protected CinemachineVirtualCamera vc_CharacterMannual;

	protected CinemachinePOV vcMannualPov;

	protected CinemachineFramingTransposer vcMannualBody;

	protected int _execCameraCid;

	protected int _areaCameraCid;

	protected override CinemachineVirtualCamera vcCharCamera => _vcCharCameras[_characterCameraIndex];

	protected override CinemachinePOV vcCharCameraPov => _vcCharCameraPovs[_characterCameraIndex];

	protected override CinemachineFramingTransposer vcCharCameraBody => _vcCharCameraBodys[_characterCameraIndex];

	protected int curCameraCid
	{
		get
		{
			if (_areaCameraCid == 0)
			{
				if (_execCameraCid == 0)
				{
					return 0;
				}
				return _execCameraCid;
			}
			return _areaCameraCid;
		}
	}

	protected abstract int GetSceneDefaultCameraCid();

	protected override void PreloadCamera(GameObject cameraRoot)
	{
		cameraRootBinding = cameraRoot.GetComponent<ObjectBinding>();
		InitBinding(cameraRootBinding);
		_vcCharCameras[0] = vc_Character;
		_vcCharCameraPovs[0] = vc_Character.GetCinemachineComponent<CinemachinePOV>();
		_vcCharCameraBodys[0] = vc_Character.GetCinemachineComponent<CinemachineFramingTransposer>();
		vc_CharacterAlternative = UnityExtension.Instantiate(vc_Character.gameObject, vc_Character.transform.parent).GetComponent<CinemachineVirtualCamera>();
		vc_CharacterAlternative.gameObject.SetActive(value: false);
		vc_CharacterAlternative.gameObject.name = "vc_Character_Alternative";
		_vcCharCameras[1] = vc_CharacterAlternative;
		_vcCharCameraPovs[1] = vc_CharacterAlternative.GetCinemachineComponent<CinemachinePOV>();
		_vcCharCameraBodys[1] = vc_CharacterAlternative.GetCinemachineComponent<CinemachineFramingTransposer>();
		vc_CharacterMannual = UnityExtension.Instantiate(vc_Character.gameObject, vc_Character.transform.parent).GetComponent<CinemachineVirtualCamera>();
		vc_CharacterMannual.gameObject.SetActive(value: false);
		vc_CharacterMannual.gameObject.name = "CameraMotion";
		CinemachineCollider cinemachineCollider = vc_CharacterMannual.gameObject.AddComponent<CinemachineCollider>();
		cinemachineCollider.m_MinimumDistanceFromTarget = 1f;
		cinemachineCollider.m_DistanceLimit = 3f;
		cinemachineCollider.m_Strategy = CinemachineCollider.ResolutionStrategy.PullCameraForward;
		vcMannualPov = vc_CharacterMannual.GetCinemachineComponent<CinemachinePOV>();
		vcMannualBody = vc_CharacterMannual.GetCinemachineComponent<CinemachineFramingTransposer>();
		vcMoveTargetPov = vc_MoveTarget.GetCinemachineComponent<CinemachinePOV>();
		vcMoveTargetBody = vc_MoveTarget.GetCinemachineComponent<CinemachineFramingTransposer>();
		CinemachineCameraOffset component = vc_Character.GetComponent<CinemachineCameraOffset>();
		if (component != null)
		{
			CinemachineCameraOffset cinemachineCameraOffset = vc_MoveTarget.gameObject.AddComponent<CinemachineCameraOffset>();
			cinemachineCameraOffset.m_Offset = component.m_Offset;
			cinemachineCameraOffset.m_ApplyAfter = component.m_ApplyAfter;
			cinemachineCameraOffset.m_PreserveComposition = component.m_PreserveComposition;
		}
		int sceneDefaultCameraCid = GetSceneDefaultCameraCid();
		if (sceneDefaultCameraCid != 0)
		{
			CfgLevelCamera cfgLevelCamera = TableCenter.levelCamera.Get(sceneDefaultCameraCid);
			_defaultCameraCharacterDistance = cfgLevelCamera.Distance.CentimetreToMetre();
			_defaultCameraCharacterRotate = new Vector2(cfgLevelCamera.XAngle, cfgLevelCamera.YAngle);
			_defaultCameraCharRotateMinMax = new Vector2(cfgLevelCamera.YAngleMin, cfgLevelCamera.YAngleMax);
		}
		else
		{
			_defaultCameraCharacterDistance = vcCharCameraBody.m_CameraDistance;
			_defaultCameraCharacterRotate = new Vector2(vcCharCameraPov.m_VerticalAxis.Value, vcCharCameraPov.m_HorizontalAxis.Value);
			_defaultCameraCharRotateMinMax = new Vector2(vcCharCameraPov.m_HorizontalAxis.m_MinValue, vcCharCameraPov.m_HorizontalAxis.m_MaxValue);
		}
		_fixCameraCharacterDistance = _defaultCameraCharacterDistance;
		_fixCameraCharacterRotate = _defaultCameraCharacterRotate;
		_fixCameraCharRotateMinMax = _defaultCameraCharRotateMinMax;
		SetCharacterCameraParam(_fixCameraCharacterRotate, _fixCameraCharRotateMinMax, _fixCameraCharacterDistance);
	}

	public override void CharacterFllowLook(Transform follow, Transform lookat, bool isInstantly = false)
	{
		vc_CharacterAlternative.Follow = follow;
		vc_CharacterAlternative.LookAt = lookat;
		vc_CharacterMannual.Follow = follow;
		vc_CharacterMannual.LookAt = lookat;
		base.CharacterFllowLook(follow, lookat, isInstantly);
	}

	protected void SetCharacterCameraParam(Vector2 axisValue, Vector2 yAngleMinMax, float distance)
	{
		vcCharCameraBody.m_CameraDistance = distance;
		SetPOV(vcCharCameraPov, axisValue, yAngleMinMax);
		vcMoveTargetBody.m_CameraDistance = distance;
		SetPOV(vcMoveTargetPov, axisValue, yAngleMinMax);
	}

	protected override void RotateCamera(Vector2 delta)
	{
		vcMannualPov.m_HorizontalAxis.Value += delta.x * 0.2f;
	}

	protected override void SwitchToManaulVirtualCamera()
	{
		vc_CharacterMannual.gameObject.SetActive(value: true);
		vcCharCamera.gameObject.SetActive(value: false);
		vc_CharacterMannual.transform.position = vcCharCameraPov.transform.position;
		vcMannualBody.m_CameraDistance = _fixCameraCharacterDistance;
		SetPOV(vcMannualPov, _fixCameraCharacterRotate, _fixCameraCharRotateMinMax);
	}

	protected override void ExitCameraOperation()
	{
		vc_CharacterMannual.gameObject.SetActive(value: false);
		vcCharCamera.gameObject.SetActive(value: true);
		base.ExitCameraOperation();
	}

	public void RecoverCameraAfterExitArea()
	{
		_areaCameraCid = 0;
		ResetCharacterCamera();
	}

	public void ExecRecoverCamera()
	{
		_execCameraCid = 0;
		ResetCharacterCamera();
	}

	public void SetCharacterCameraWhenEnterArea(int cameraCid, bool instantly = false)
	{
		_areaCameraCid = cameraCid;
		ChangeCharacterCamera(curCameraCid, instantly);
	}

	public void ExecChangeCharacterCamera(int cameraCid)
	{
		_execCameraCid = cameraCid;
		ChangeCharacterCamera(curCameraCid);
	}

	public void ChangeCharacterCamera(int cameraCid, bool instantly = false)
	{
		if (cameraCid == 0)
		{
			return;
		}
		CfgLevelCamera cfgLevelCamera = TableCenter.levelCamera.Get(cameraCid);
		if (cfgLevelCamera != null)
		{
			_fixCameraCharacterDistance = cfgLevelCamera.Distance.CentimetreToMetre();
			_fixCameraCharacterRotate = new Vector2(cfgLevelCamera.XAngle, cfgLevelCamera.YAngle);
			_fixCameraCharRotateMinMax = new Vector2(cfgLevelCamera.YAngleMin, cfgLevelCamera.YAngleMax);
			if (instantly)
			{
				SetCharacterCameraParam(_fixCameraCharacterRotate, _fixCameraCharRotateMinMax, _fixCameraCharacterDistance);
				ForceRefresh();
			}
			else
			{
				SwitchAndSetCharacterCamera(_fixCameraCharacterRotate, _fixCameraCharRotateMinMax, _fixCameraCharacterDistance);
			}
		}
	}

	public void ResetCharacterCamera()
	{
		if (curCameraCid != 0)
		{
			ChangeCharacterCamera(curCameraCid);
		}
		else
		{
			ResetCharacterCameraToDefault();
		}
	}

	private void ResetCharacterCameraToDefault()
	{
		_fixCameraCharacterDistance = _defaultCameraCharacterDistance;
		_fixCameraCharacterRotate = _defaultCameraCharacterRotate;
		_fixCameraCharRotateMinMax = _defaultCameraCharRotateMinMax;
		SwitchAndSetCharacterCamera(_fixCameraCharacterRotate, _fixCameraCharRotateMinMax, _fixCameraCharacterDistance);
	}

	private void SwitchAndSetCharacterCamera(Vector2 axisValue, Vector2 yAngleMinMax, float distance)
	{
		cinemachineBrain.m_DefaultBlend.m_Time = 1f;
		vcCharCameraPov.transform.parent.gameObject.SetActive(value: false);
		_characterCameraIndex = (_characterCameraIndex + 1) % _vcCharCameraPovs.Length;
		SetCharacterCameraParam(axisValue, yAngleMinMax, distance);
		vcCharCameraPov.transform.parent.gameObject.SetActive(value: true);
	}
}
