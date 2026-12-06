using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.PostProcessing;

public class GameCamera : HotBehaviour, ILitIntensity
{
	public enum CameraTypeInBattleSetting
	{
		Mode1,
		Mode2,
		Mode3
	}

	public Vector3 rotate = new Vector3(48f, 15f, 12f);

	public float rotateDuration = 0.3f;

	public float rotateRevertDuration = 0.3f;

	public bool focus = true;

	public float nearHeight = 7.5f;

	private static GameCamera _inst;

	private MapGridData _mapGridData;

	private ZoomGuesture _zoomCtrl;

	private PostProcessLayer _post;

	private Vector3 _originCameraPos;

	private AutomateCameraCtrl _automateCameraCtrl;

	private Vector3 _uiCameraPos = new Vector3(0f, 8f, -6f);

	private Vector3 _originRotation;

	private float _lastRotateX;

	private float _lastRotateForNormal;

	private float _originHeight;

	private bool _draged;

	private bool _forbidDrag;

	private bool _guideForbidDrag;

	private Vector2 _lastMousePos;

	private const float ZOOMIN_REVERT_DURATION = 0.6f;

	private const float ZOOMIN_Z_OFFSET = 0.3f;

	private bool _inActionShot;

	private Vector2 _leftTop;

	private Vector2 _rightBottom;

	private bool _enableFollow;

	private Transform _followedGO;

	private Vector3 _lastPos;

	private bool _inShake;

	private NoiseSettings _shakeNoiseSettings;

	private CinemachineBasicMultiChannelPerlin _shakeNoise;

	private string CameraLookDown = "CameraLookDown";

	private bool _isLookDown;

	private Vector3 _posBeforeSkill;

	private Vector3 _rotateBeforeSkill;

	private float _fovBeforeSkill;

	private CinemachineBrain _cinemachineBrain;

	private Camera _unitCamera;

	private bool _isInSkillCamera;

	private CameraTypeInBattleSetting _cameraMode;

	private bool _autoFocus = true;

	public Camera camera3D { get; private set; }

	public GridVector originCameraGridPos { get; private set; } = new GridVector(2, 2);

	public static GameCamera inst
	{
		[CompilerGenerated]
		get
		{
			return _inst;
		}
	}

	public BattleLitIntensity litIntensityCtrl { get; private set; }

	public ZoomGuesture zoomGuesture
	{
		[CompilerGenerated]
		get
		{
			return _zoomCtrl;
		}
	}

	public AutomateCameraCtrl automateCameraCtrl
	{
		[CompilerGenerated]
		get
		{
			return _automateCameraCtrl;
		}
	}

	public float fov { get; private set; }

	public Vector3 position { get; private set; }

	public bool isInDrag
	{
		[CompilerGenerated]
		get
		{
			return _draged;
		}
	}

	public bool autoFocus
	{
		[CompilerGenerated]
		get
		{
			return _autoFocus;
		}
	}

	private void Awake()
	{
		_inst = this;
		camera3D = GetComponent<Camera>();
		_zoomCtrl = gameObject.RequireHotComponent<ZoomGuesture>();
		_zoomCtrl.Init(this);
		_cinemachineBrain = GetComponent<CinemachineBrain>();
	}

	private void OnDestroy()
	{
		_inst = null;
	}

	private void OnEnable()
	{
		GuestureCtrl.onPointDownUp = (GuestureCtrl.OnPointerDownUp)Delegate.Combine(GuestureCtrl.onPointDownUp, new GuestureCtrl.OnPointerDownUp(OnScreenDownUp));
		GuestureCtrl.onPointDrag = (GuestureCtrl.OnPointerDrag)Delegate.Combine(GuestureCtrl.onPointDrag, new GuestureCtrl.OnPointerDrag(OnScreenDrag));
	}

	private void OnDisable()
	{
		GuestureCtrl.onPointDownUp = (GuestureCtrl.OnPointerDownUp)Delegate.Remove(GuestureCtrl.onPointDownUp, new GuestureCtrl.OnPointerDownUp(OnScreenDownUp));
		GuestureCtrl.onPointDrag = (GuestureCtrl.OnPointerDrag)Delegate.Remove(GuestureCtrl.onPointDrag, new GuestureCtrl.OnPointerDrag(OnScreenDrag));
	}

	public void Clear()
	{
		if (BattleLitIntensity.inst != null)
		{
			BattleLitIntensity.inst.Clear();
		}
		_zoomCtrl.enableScale = false;
		DisableDepth();
		_post.enabled = false;
		CloseAutoCamera();
		hotRef.enabled = false;
	}

	public void Init()
	{
		hotRef.enabled = true;
		InitAutoCamera();
		MapGridData gridData = MapGridLayout.inst.gridData;
		ForbidDrag();
		if (litIntensityCtrl == null)
		{
			litIntensityCtrl = gameObject.AddHotComponent<BattleLitIntensity>();
		}
		_mapGridData = MapGridLayout.inst.gridData;
		bool lookDown = false;
		if (BattleEditScene.inst == null)
		{
			lookDown = InitLookDownCamera();
		}
		for (int i = 0; i < gridData.lstDatas.Count; i++)
		{
			if (gridData.lstDatas.get_Item(i).isCameraOriginPos)
			{
				originCameraGridPos = gridData.lstDatas.get_Item(i).pos;
				_originCameraPos = RecordOriginCAPos(gridData.lstDatas.get_Item(i).pos, lookDown);
				break;
			}
		}
		LookAt(MapGridLayout.inst.center, lookDown);
		if (_post == null)
		{
			_post = UIRootCtrl.inst.unitCamera.GetComponentInChildren<PostProcessLayer>();
		}
		_post.enabled = true;
		if (BattleEditScene.inst != null)
		{
			CancelForbidDrag();
		}
		KeepCameraFOV keepCameraFOV = UIRootCtrl.inst.unitCamera.gameObject.RequireHotComponent<KeepCameraFOV>();
		keepCameraFOV.gameCamera = camera3D;
	}

	private void InitAutoCamera()
	{
		if (_automateCameraCtrl == null)
		{
			_automateCameraCtrl = LogicUtils.AddChild<AutomateCameraCtrl>(transform.parent, "Battle/BattlePrefabs/AutomateCamera.prefab", -1, string.Empty);
		}
		if (BattleEditScene.inst != null)
		{
			_automateCameraCtrl.gameObject.SetActive(value: false);
			_cinemachineBrain.enabled = false;
			return;
		}
		List<MapGridItemData> lstDatas = MapGridLayout.inst.gridData.lstDatas;
		int count = lstDatas.Count;
		int num = int.MinValue;
		int num2 = int.MinValue;
		int num3 = int.MaxValue;
		int num4 = int.MaxValue;
		for (int i = 0; i < count; i++)
		{
			if (lstDatas.get_Item(i).isAttackRange)
			{
				GridVector pos = lstDatas.get_Item(i).pos;
				if (pos.x > num)
				{
					num = pos.x;
				}
				if (pos.x < num3)
				{
					num3 = pos.x;
				}
				if (pos.y > num2)
				{
					num2 = pos.y;
				}
				if (pos.y < num4)
				{
					num4 = pos.y;
				}
			}
		}
		GridVector gridVector = new GridVector((num + num3) / 2, (num2 + num4) / 2);
		GridVector gridVector2 = gridVector - MapGridLayout.inst.center;
		_automateCameraCtrl.gameObject.SetActive(value: true);
		_cinemachineBrain.enabled = true;
		float distance = GetDistance(num2 - num4 + 1, _automateCameraCtrl.widthRange, _automateCameraCtrl.distanceRange);
		float distance2 = GetDistance(num - num3 + 1, _automateCameraCtrl.widthRangeX, _automateCameraCtrl.distanceRangeX);
		float aerialViewDistance = Mathf.Max(distance, distance2);
		int num5 = (((num + num3) % 2 == 0) ? (-1) : 0);
		int num6 = (((num2 + num4) % 2 == 0) ? (-1) : 0);
		float num7 = (num - num3 + 1) / 2;
		float num8 = (num2 - num4 + 1) / 2;
		_automateCameraCtrl.SetBounds(new Vector2(0f - num7 + (float)gridVector2.x + (float)num5, 0f - num8 + (float)gridVector2.y + (float)num6), new Vector2(num7 + (float)gridVector2.x, num8 + (float)gridVector2.y));
		_automateCameraCtrl.SetAerialViewDistance(aerialViewDistance);
		string s = Cookie.GetPublic("BattleCameraLensSet", "1");
		try
		{
			_cameraMode = (CameraTypeInBattleSetting)int.Parse(s);
		}
		catch
		{
			_cameraMode = CameraTypeInBattleSetting.Mode1;
		}
		_automateCameraCtrl.SetMode(_cameraMode);
		EnableModel3(_cameraMode);
		FakeSky[] fakeSkies = MapCtrl.inst.fakeSkies;
		if (fakeSkies != null)
		{
			for (int j = 0; j < fakeSkies.Length; j++)
			{
				fakeSkies[j].Init();
			}
		}
	}

	private float GetDistance(int width, Vector2 widthRange, Vector2 distanceRange)
	{
		if ((float)width < widthRange.x)
		{
			return distanceRange.x;
		}
		return distanceRange.x + (distanceRange.y - distanceRange.x) * ((float)width - widthRange.x) / (widthRange.y - widthRange.x);
	}

	private void CloseAutoCamera()
	{
		if (_automateCameraCtrl != null)
		{
			_automateCameraCtrl.gameObject.SetActive(value: false);
			_cinemachineBrain.enabled = false;
		}
	}

	public void SetTempPostEnable(bool value)
	{
		GameObject gameObject = camera3D.gameObject.FindChild("CameraUnit");
		if (gameObject != null)
		{
			gameObject.GetComponent<PostProcessLayer>().enabled = value;
		}
	}

	public void SetUIParam()
	{
		SetPosition(_uiCameraPos);
		SetRotate(65f);
		SetFOV(40f);
	}

	public void SetPosition(Vector3 position)
	{
		transform.position = position;
		_originHeight = position.y;
		_lastPos = position;
	}

	public void SetRotate(float rotate)
	{
		_originRotation = new Vector3(rotate, 0f, 0f);
		_lastRotateX = rotate;
		if (!_isLookDown)
		{
			_lastRotateForNormal = rotate;
		}
		transform.localRotation = Quaternion.Euler(_originRotation);
	}

	public void SetFOV(float fov)
	{
		camera3D.fieldOfView = fov;
		Camera[] componentsInChildren = camera3D.GetComponentsInChildren<Camera>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].fieldOfView = fov;
		}
	}

	public void SetClearFlag(CameraClearFlags clearFlags)
	{
		camera3D.clearFlags = clearFlags;
		Camera[] componentsInChildren = camera3D.GetComponentsInChildren<Camera>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].clearFlags = clearFlags;
		}
	}

	private void OnScreenDownUp(PointerEventData eventData, bool isDown)
	{
		if (MapGridLayout.inst == null)
		{
			return;
		}
		MapGridData gridData = MapGridLayout.inst.gridData;
		if (isDown)
		{
			if (Input.touchCount <= 1)
			{
				RefreshBeginDragPos(eventData.position);
			}
			return;
		}
		_draged = false;
		if (Input.touchCount == 2)
		{
			Vector2 touchPosition = ((eventData.pointerId != 0) ? Input.touches[0].position : Input.touches[1].position);
			RefreshBeginDragPos(touchPosition);
		}
	}

	private void RefreshBeginDragPos(Vector2 touchPosition)
	{
		_lastMousePos = touchPosition;
	}

	public GridVector GetCurFocusPos()
	{
		return MapGridLayout.inst.ToGridPos(_automateCameraCtrl.focusSign.transform.position);
	}

	public void OnScreenDrag(PointerEventData eventData)
	{
		if (Input.GetMouseButton(1))
		{
			return;
		}
		_draged = true;
		if (BattleEditScene.inst != null || _inShake)
		{
			return;
		}
		if (_autoFocus)
		{
			if (_forbidDrag || _guideForbidDrag || (MapCtrl.inst.mapData != null && MapCtrl.inst.mapData.battleMode == BattleMode.AdvancedWars) || _enableFollow || (RoundManager.inst.CurCorpsTurn.corpsIndex != -1 && !RoundManager.inst.CurCorpsTurn.CanOperate))
			{
				return;
			}
		}
		else if (!GameCtrl.inst.isInFighting && (_forbidDrag || _guideForbidDrag))
		{
			return;
		}
		if (Input.touchCount > 1 || MapGridLayout.inst == null)
		{
			return;
		}
		MapGridData gridData = MapGridLayout.inst.gridData;
		if (gridData.canDrag && (!(FormationCtrl.inst != null) || !(FormationCtrl.inst.selectedUnit != null)))
		{
			Vector3 mousePosition = Input.mousePosition;
			if (!(mousePosition.x < 0f) && !(mousePosition.y < 0f) && !(mousePosition.x > (float)Screen.width) && !(mousePosition.y > (float)Screen.height) && Input.GetMouseButton(0))
			{
				Vector2 vector = (Vector2)mousePosition - _lastMousePos;
				_automateCameraCtrl.Move(vector * -0.01f);
				_lastMousePos = Input.mousePosition;
			}
		}
	}

	public void ForbidDrag()
	{
		_forbidDrag = true;
		_zoomCtrl.enableScale = false;
	}

	public void CancelForbidDrag()
	{
		_forbidDrag = false;
		_zoomCtrl.enableScale = true;
	}

	public void GuideForbidDrag()
	{
		_guideForbidDrag = true;
		_zoomCtrl.enableScale = false;
	}

	public void GuideCancelForbidDrag()
	{
		_guideForbidDrag = false;
		_zoomCtrl.enableScale = true;
	}

	public void LookAtAndZoomIn(List<GridVector> unitsPos, SkillShowType skillShowType)
	{
		if (skillShowType != SkillShowType.None)
		{
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < unitsPos.Count; i++)
			{
				zero += MapGridLayout.inst.ToWorldPos(unitsPos.get_Item(i));
			}
			if (unitsPos.Count > 0)
			{
				zero /= (float)unitsPos.Count;
				zero.z += 0.3f;
				LookAtAndZoomInInternal(zero, skillShowType);
			}
		}
	}

	public void LookAtAndZoomIn(GridVector pos, SkillShowType skillShowType)
	{
		if (skillShowType != SkillShowType.None)
		{
			Vector3 pos2 = MapGridLayout.inst.ToWorldPos(pos);
			pos2.z += 0.3f;
			LookAtAndZoomInInternal(pos2, skillShowType);
		}
	}

	private void LookAtAndZoomInInternal(Vector3 pos, SkillShowType skillShowType)
	{
		ForbidDrag();
		_automateCameraCtrl.Focus(pos);
		_automateCameraCtrl.TakeActionShot(skillShowType);
		_inActionShot = true;
	}

	private void RevertLookAtAndZoomInInternal(CallbackVoid cb)
	{
		_automateCameraCtrl.ResetShot();
		if (_inActionShot)
		{
			WMTimer.Delay(0.6f, () =>
			{
				cb?.Invoke();
			});
			_inActionShot = false;
		}
		else
		{
			cb?.Invoke();
		}
	}

	public void ForceResetShot()
	{
		_automateCameraCtrl.ResetShotForce();
	}

	public void RevertLookAtAndZoomIn(CallbackVoid cb)
	{
		CancelForbidDrag();
		RevertLookAtAndZoomInInternal(cb);
	}

	public Vector3 ClampPos(Vector3 curPos)
	{
		if (_mapGridData.canDrag)
		{
			curPos.x = Mathf.Clamp(curPos.x, _leftTop.x, _rightBottom.x);
		}
		else
		{
			curPos.x = CalcLookAtPos(_originCameraPos, considerBoundary: false).x;
		}
		if (_mapGridData.canDrag)
		{
			curPos.z = Mathf.Clamp(curPos.z, _rightBottom.y, _leftTop.y);
		}
		else
		{
			curPos.z = CalcLookAtPos(_originCameraPos, considerBoundary: false).z;
		}
		return curPos;
	}

	private bool IsTestScene()
	{
		return false;
	}

	public void Rotate(bool right, Vector3 focusPos, bool fouce)
	{
		if (IsTestScene())
		{
			Vector3 vector = ((!right) ? new Vector3(rotate.x, 0f - rotate.y, 0f - rotate.z) : rotate);
			if ((transform.localEulerAngles - vector).magnitude > 0.01f && rotate != Vector3.zero)
			{
				transform.DOLocalRotate(vector, rotateDuration);
			}
			if (fouce && focus)
			{
				transform.DOMove(CalcLookAtPosWithHeightChange(focusPos, nearHeight), rotateDuration);
			}
		}
	}

	public void RevertRotationY()
	{
		if (IsTestScene() && !((transform.localEulerAngles - _originRotation).magnitude <= 0.01f))
		{
			transform.DOLocalRotate(_originRotation, rotateRevertDuration).OnComplete(() =>
			{
			});
			RevertHeight();
		}
	}

	private void RevertHeight()
	{
		transform.DOLocalMoveY(_originHeight, rotateRevertDuration);
	}

	public override void Update()
	{
		fov = camera3D.fieldOfView;
		position = transform.position;
		if (_enableFollow && _autoFocus)
		{
			if (_followedGO != null)
			{
				LookAt(_followedGO.position);
			}
			else
			{
				_enableFollow = false;
			}
		}
		if (_isInSkillCamera)
		{
			_unitCamera.fieldOfView = camera3D.fieldOfView;
		}
	}

	public void SetFollowGO(Transform follow)
	{
		_followedGO = follow;
		_enableFollow = true;
	}

	public void StopFollow()
	{
		_enableFollow = false;
	}

	private void LookAt(Vector3 pos)
	{
		_lastPos = transform.position;
		LookAtSmooth(pos, null, forceFocus: true);
	}

	private Vector3 RecordOriginCAPos(GridVector grid, bool lookDown)
	{
		Vector3 result = MapGridLayout.inst.ToWorldPos(grid);
		if (!lookDown)
		{
			result.z -= 0.5f;
		}
		return result;
	}

	private Vector3 LookAt(GridVector grid, bool lookDown)
	{
		Vector3 vector = MapGridLayout.inst.ToWorldPos(grid);
		if (!lookDown)
		{
			vector.z -= 0.5f;
		}
		LookAt(vector);
		return vector;
	}

	public void BackToOriginPos(CallbackVoid finished = null)
	{
		LookAtSmoothInternal(_originCameraPos, finished);
	}

	public void LookAtSmooth(Vector3 pos, CallbackVoid onFinished = null, bool forceFocus = false)
	{
		StopFollow();
		if (_autoFocus || forceFocus)
		{
			_automateCameraCtrl.Focus(pos, onFinished);
		}
		else
		{
			onFinished?.Invoke();
		}
	}

	public void AdvancedWarsLookAtSmooth(Vector3 pos, CallbackVoid onFinished = null, bool forceFocus = false)
	{
		StopFollow();
		if (_autoFocus || forceFocus)
		{
			_automateCameraCtrl.AdvancedWarsFocus(pos, onFinished);
		}
		else
		{
			onFinished?.Invoke();
		}
	}

	public void LookAtSmooth(GridVector grid, CallbackVoid onFinished = null, bool forceFocus = false)
	{
		Vector3 pos = MapGridLayout.inst.ToWorldPos(grid);
		LookAtSmooth(pos, onFinished, forceFocus);
	}

	public void LookAtUnitSmooth(GridVector grid, CallbackVoid onFinished = null)
	{
		Vector3 pos = MapGridLayout.inst.ToWorldPos(grid);
		pos.z += 0.3f;
		LookAtSmooth(pos, onFinished);
	}

	private void LookAtSmoothInternal(Vector3 pos, CallbackVoid onFinished)
	{
		_automateCameraCtrl.Focus(pos, onFinished);
	}

	public void LookAtWhenBattleStart(CallbackVoid cb)
	{
		_automateCameraCtrl.SetForbidFocus(forbid: false);
		_automateCameraCtrl.SetForbidDoShot(forbid: false);
		_automateCameraCtrl.Focus(_originCameraPos, cb);
		_automateCameraCtrl.ChangeDistanceDirectly(11f);
	}

	public void SmoothBackToLast()
	{
		LookAtSmooth(_lastPos);
	}

	public Vector3 CalcLookAtPos(Vector3 worldPos, float originHeight, bool considerBoundary)
	{
		if (!_mapGridData.canDrag)
		{
			return transform.position;
		}
		float x = transform.localEulerAngles.x;
		float num = originHeight / Mathf.Sin(x / 180f * (float)Math.PI);
		float z = worldPos.z - Mathf.Sqrt(num * num - originHeight * originHeight);
		Vector3 vector = new Vector3(worldPos.x, originHeight, z);
		if (considerBoundary)
		{
			return ClampPos(vector);
		}
		return vector;
	}

	private Vector3 CalcLookAtPos(Vector3 worldPos, bool considerBoundary = true)
	{
		return CalcLookAtPos(worldPos, transform.position.y, considerBoundary);
	}

	private Vector3 CalcLookAtPosWithHeightChange(Vector3 pos, float newHeight, bool considerBoundary = true)
	{
		float x = transform.localEulerAngles.x;
		float num = newHeight / Mathf.Sin(x / 180f * (float)Math.PI);
		float z = pos.z - Mathf.Sqrt(num * num - newHeight * newHeight);
		Vector3 vector = new Vector3(pos.x, newHeight, z);
		if (considerBoundary)
		{
			return ClampPos(vector);
		}
		return vector;
	}

	public void AddDistance(float forwardDist)
	{
		if (BattleEditScene.inst != null)
		{
			transform.position += transform.forward.normalized * forwardDist;
		}
		else if (RoundManager.inst.CurCorpsTurn.corpsIndex == -1 || RoundManager.inst.CurCorpsTurn.CanOperate)
		{
			_automateCameraCtrl.CloseUp(forwardDist / 10f);
		}
	}

	public void MoveFar()
	{
		_automateCameraCtrl.CloseUp(-2f);
	}

	public void Shake()
	{
		_inShake = true;
		if (_shakeNoise == null)
		{
			_shakeNoise = _automateCameraCtrl.aerialViewShot.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
		}
		if (_shakeNoiseSettings == null)
		{
			_shakeNoiseSettings = WMResources.Load<NoiseSettings>("Battle/other/6DShake.asset");
		}
		_shakeNoise.m_NoiseProfile = _shakeNoiseSettings;
	}

	public void StopShake()
	{
		_inShake = false;
		if (_shakeNoise != null)
		{
			_shakeNoise.m_NoiseProfile = null;
		}
	}

	void ILitIntensity.LitIntensity(float percent)
	{
	}

	void ILitIntensity.Revert()
	{
	}

	public void EnableDepth()
	{
		EditorDebug.Log("开启深度图!");
		camera3D.depthTextureMode |= DepthTextureMode.Depth;
	}

	public void DisableDepth()
	{
		EditorDebug.Log("关闭深度图!");
		camera3D.depthTextureMode = DepthTextureMode.None;
	}

	private bool InitLookDownCamera()
	{
		bool flag = Cookie.GetPublic(CameraLookDown, "0") == "1";
		if (flag)
		{
			LookDown();
		}
		else
		{
			LookNormal();
		}
		return flag;
	}

	private void LookDown()
	{
		_automateCameraCtrl.SetAerialViewTop(isTop: true);
		_isLookDown = true;
	}

	private void LookNormal()
	{
		_automateCameraCtrl.SetAerialViewTop(isTop: false);
		_isLookDown = false;
	}

	public void SwitchCamera()
	{
		if (_isLookDown)
		{
			LookNormal();
		}
		else
		{
			LookDown();
		}
		Cookie.SetPublic(CameraLookDown, (!_isLookDown) ? "0" : "1");
	}

	public void SwitchToSkillPerform()
	{
		_posBeforeSkill = transform.position;
		_rotateBeforeSkill = transform.localEulerAngles;
		_fovBeforeSkill = camera3D.fieldOfView;
		_cinemachineBrain = gameObject.GetComponent<CinemachineBrain>();
		if (_cinemachineBrain == null)
		{
			_cinemachineBrain = gameObject.AddComponent<CinemachineBrain>();
		}
		_cinemachineBrain.enabled = true;
		if (_unitCamera == null)
		{
			_unitCamera = transform.Find("CameraUnit").gameObject.GetComponent<Camera>();
		}
		_isInSkillCamera = true;
		GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.OnSwitchToSkillCamera, null);
	}

	public void RevertAfterSkill()
	{
		_isInSkillCamera = false;
		_cinemachineBrain.enabled = false;
		transform.position = _posBeforeSkill;
		SetFOV(_fovBeforeSkill);
		transform.localEulerAngles = _rotateBeforeSkill;
		GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.OnRevertSkillCamera, null);
	}

	public void SetCameraTemplete(int index)
	{
		Cookie.SetPublic("BattleCameraLensSet", index.ToString());
		_cameraMode = (CameraTypeInBattleSetting)index;
		_automateCameraCtrl.SetMode(_cameraMode);
		EnableModel3(_cameraMode);
	}

	public void SetDragLimit(bool enable)
	{
		_automateCameraCtrl.SetEnable(enable);
	}

	public void SetAutoCamera()
	{
		_autoFocus = !_autoFocus;
	}

	private void EnableModel3(CameraTypeInBattleSetting model)
	{
		_autoFocus = model != CameraTypeInBattleSetting.Mode3;
	}
}
