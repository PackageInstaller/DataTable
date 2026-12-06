using System;
using Cinemachine;
using DG.Tweening;
using UnityEngine;

public class AutomateCameraCtrl : HotBehaviour
{
	public class ShotData
	{
		public float distance;

		public Vector3 rotation;

		public float fov;

		public Vector3 offset;

		public ShotData(float distance, Vector3 rotation, float fov)
		{
			this.distance = distance;
			this.rotation = rotation;
			this.fov = fov;
		}

		public ShotData(ShotData shotData)
		{
			distance = shotData.distance;
			rotation = shotData.rotation;
			fov = shotData.fov;
			offset = shotData.offset;
		}

		public ShotData(CinemachineVirtualCamera shot)
		{
			CinemachineFramingTransposer cinemachineComponent = shot.GetCinemachineComponent<CinemachineFramingTransposer>();
			distance = cinemachineComponent.m_CameraDistance;
			rotation = shot.transform.localEulerAngles;
			fov = shot.m_Lens.FieldOfView;
			offset = cinemachineComponent.m_TrackedObjectOffset;
		}
	}

	public const float DEFAULT_DISTANCE = 11f;

	public Transform focusSign;

	public CinemachineVirtualCamera aerialViewShot;

	public CinemachineVirtualCamera actionShot;

	public CinemachineVirtualCamera actionShotAir;

	public CinemachineVirtualCamera actionShotFull;

	public CinemachineVirtualCamera actionShotBoss;

	public CinemachineVirtualCamera closeUpShot;

	public CinemachineVirtualCamera awModelShot;

	public Vector2 screenRatio = new Vector2(1920f, 1080f);

	public Vector2 referenceMin = -Vector2.one;

	public Vector2 referenceMax = Vector2.one;

	public Vector2 boundsOffsetW = Vector2.one * 0.1f;

	public Vector2 boundsOffsetH = Vector2.one * 0.1f;

	public Vector2 widthRange = new Vector2(5f, 9f);

	public Vector2 distanceRange = new Vector2(9f, 16f);

	public Vector2 widthRangeX = new Vector2(5f, 9f);

	public Vector2 distanceRangeX = new Vector2(9f, 16f);

	public float durationMove;

	public float durationFocus;

	public float durationAWFocus;

	public float durationTakeAction;

	public float durationCloseUp;

	private CinemachineFramingTransposer _aerialViewTransposer;

	private ShotData _actionShotData;

	private ShotData _actionShotAirData;

	private ShotData _actionShotFullScreenData;

	private ShotData _actionShotBossData;

	private ShotData _closeUpShotData1;

	private ShotData _closeUpShotData2;

	private ShotData _topCloseUpShotData;

	private ShotData _topInitialShotData;

	private ShotData _awModelShotData;

	private ShotData _standardShotData;

	private ShotData _initialShotData;

	private ShotData _lastShotData;

	private float _standardRatio;

	private float _initialRatio;

	private float _lastRatio;

	private float _closeupProgress;

	private bool _isTop;

	private GameCamera.CameraTypeInBattleSetting _mode;

	private Bounds _referenceBounds;

	private Bounds _offsetBounds;

	private Bounds _moveBounds;

	private Bounds _middlewareBounds;

	private bool _forbidDoShot;

	private bool _forbidFocus;

	private bool _disable;

	private Vector3 _cacheVector3 = Vector3.zero;

	private SkillShowType _lastSkillShowType;

	private void DebugDrawLine(Color color, Bounds bounds)
	{
		float y = focusSign.position.y;
		Vector3 vector = new Vector3(bounds.min.x, y, bounds.min.z);
		Vector3 vector2 = new Vector3(bounds.min.x, y, bounds.max.z);
		Vector3 vector3 = new Vector3(bounds.max.x, y, bounds.max.z);
		Vector3 vector4 = new Vector3(bounds.max.x, y, bounds.min.z);
		Vector3 vector5 = new Vector3(bounds.min.x, 5f, bounds.min.z);
		Vector3 vector6 = new Vector3(bounds.min.x, 5f, bounds.max.z);
		Vector3 vector7 = new Vector3(bounds.max.x, 5f, bounds.max.z);
		Vector3 vector8 = new Vector3(bounds.max.x, 5f, bounds.min.z);
		Debug.DrawLine(vector, vector2, color);
		Debug.DrawLine(vector2, vector3, color);
		Debug.DrawLine(vector3, vector4, color);
		Debug.DrawLine(vector4, vector, color);
		Debug.DrawLine(vector, vector5, color);
		Debug.DrawLine(vector2, vector6, color);
		Debug.DrawLine(vector3, vector7, color);
		Debug.DrawLine(vector4, vector8, color);
		Debug.DrawLine(vector5, vector6, color);
		Debug.DrawLine(vector6, vector7, color);
		Debug.DrawLine(vector7, vector8, color);
		Debug.DrawLine(vector8, vector5, color);
	}

	private void Awake()
	{
		_aerialViewTransposer = aerialViewShot.GetCinemachineComponent<CinemachineFramingTransposer>();
		_standardShotData = new ShotData(aerialViewShot);
		_standardRatio = screenRatio.x / screenRatio.y;
	}

	private void Initialize()
	{
		_moveBounds = _offsetBounds;
		_middlewareBounds = _offsetBounds;
		_closeupProgress = 0f;
		_isTop = false;
		aerialViewShot.transform.localEulerAngles = _standardShotData.rotation;
		aerialViewShot.m_Lens.FieldOfView = _standardShotData.fov;
		_aerialViewTransposer.m_CameraDistance = _standardShotData.distance;
		_initialShotData = new ShotData(_standardShotData);
		_lastShotData = new ShotData(_standardShotData);
		_initialRatio = _standardRatio;
		_lastRatio = _initialRatio;
	}

	private void SetupShotData()
	{
		_actionShotData = new ShotData(actionShot);
		_actionShotAirData = new ShotData(actionShotAir);
		_actionShotFullScreenData = new ShotData(actionShotFull);
		_actionShotBossData = new ShotData(actionShotBoss);
		_closeUpShotData1 = new ShotData(closeUpShot);
		_closeUpShotData2 = new ShotData(_initialShotData);
		_closeUpShotData2.distance = _closeUpShotData1.distance;
		_topInitialShotData = new ShotData(_initialShotData);
		_topInitialShotData.rotation.x = 90f;
		_topCloseUpShotData = new ShotData(_topInitialShotData);
		_topCloseUpShotData.distance = _closeUpShotData1.distance;
		_awModelShotData = new ShotData(awModelShot);
	}

	public void SetBounds(Vector2 mapBoundsMin, Vector2 mapBoundsMax)
	{
		referenceMin = mapBoundsMin;
		referenceMax = mapBoundsMax;
		SetReferenceBounds(ref referenceMin, ref referenceMax);
		SetupRangeOffset();
		Initialize();
	}

	private void SetReferenceBounds(ref Vector2 min, ref Vector2 max)
	{
		max.x = Mathf.Clamp(max.x, min.x, float.MaxValue);
		max.y = Mathf.Clamp(max.y, min.y, float.MaxValue);
		_referenceBounds.SetMinMax(new Vector3(min.x, 0f, min.y), new Vector3(max.x, 0f, max.y));
	}

	private void SetupRangeOffset()
	{
		boundsOffsetW.x = Mathf.Clamp(boundsOffsetW.x, 0f, _referenceBounds.extents.x);
		boundsOffsetW.y = Mathf.Clamp(boundsOffsetW.y, 0f, _referenceBounds.extents.x);
		boundsOffsetH.x = Mathf.Clamp(boundsOffsetH.x, 0f, _referenceBounds.extents.z);
		boundsOffsetH.y = Mathf.Clamp(boundsOffsetH.y, 0f, _referenceBounds.extents.z);
		float x = _referenceBounds.min.x + boundsOffsetW.x;
		float x2 = _referenceBounds.max.x - boundsOffsetW.y;
		float z = _referenceBounds.max.z - boundsOffsetH.x;
		float z2 = _referenceBounds.min.z + boundsOffsetH.y;
		_offsetBounds.SetMinMax(new Vector3(x, 0f, z2), new Vector3(x2, 0f, z));
	}

	public void SetAerialViewDistance(float distance)
	{
		_aerialViewTransposer.m_CameraDistance = distance;
		_initialShotData.distance = distance;
		SetupShotData();
	}

	public override void LateUpdate()
	{
		if (!_disable)
		{
			AdaptMoveBounds();
			ClampMovePos();
		}
	}

	private Vector3 GetVector3(float x, float y, float z)
	{
		_cacheVector3.x = x;
		_cacheVector3.y = y;
		_cacheVector3.z = z;
		return _cacheVector3;
	}

	private void AdaptMoveBounds()
	{
		float num = (float)Screen.width / (float)Screen.height;
		ShotData shotData = new ShotData(aerialViewShot);
		float num2 = shotData.distance - _lastShotData.distance;
		float num3 = num2 * Mathf.Tan((float)Math.PI / 360f * _lastShotData.fov);
		float num4 = num3 * num;
		float num5 = shotData.distance * Mathf.Tan((float)Math.PI / 360f * shotData.fov);
		float num6 = shotData.distance * Mathf.Tan((float)Math.PI / 360f * _lastShotData.fov);
		float num7 = num5 - num6;
		float num8 = num7 * num;
		float num9 = num5 * num;
		float num10 = num5 * _lastRatio;
		float num11 = num9 - num10;
		num3 += num7;
		num4 += num8 + num11;
		_middlewareBounds.center = _offsetBounds.center;
		_middlewareBounds.extents -= GetVector3(num4, 0f, num3);
		_moveBounds = _middlewareBounds;
		if (_moveBounds.extents.x < 0f)
		{
			_moveBounds.extents = GetVector3(0f, 0f, _moveBounds.extents.z);
		}
		if (_moveBounds.extents.z < 0f)
		{
			_moveBounds.extents = GetVector3(_moveBounds.extents.x, 0f, 0f);
		}
		_lastShotData = shotData;
		_lastRatio = num;
	}

	public void Focus(GameObject go, CallbackVoid cb = null)
	{
		Vector3 position = go.transform.position;
		Focus(position);
	}

	public void Focus(Vector3 pos, CallbackVoid cb = null)
	{
		if (_forbidFocus)
		{
			WMTimer.Delay(durationFocus, () =>
			{
				cb?.Invoke();
			});
			return;
		}
		pos.y = focusSign.position.y;
		focusSign.DOMove(pos, durationFocus).SetEase(Ease.OutQuart);
		WMTimer.Delay(durationFocus, () =>
		{
			cb?.Invoke();
		});
	}

	public void AdvancedWarsFocus(Vector3 pos, CallbackVoid cb = null)
	{
		pos.y = focusSign.position.y;
		focusSign.DOMove(pos, durationAWFocus).SetEase(Ease.OutQuart);
		WMTimer.Delay(durationAWFocus, () =>
		{
			cb?.Invoke();
		});
	}

	public void Move(Vector2 deltaVec)
	{
		Vector3 position = focusSign.transform.position;
		position += new Vector3(deltaVec.x, 0f, deltaVec.y) / (_lastRatio / _standardRatio);
		focusSign.DOMove(position, durationMove).SetEase(Ease.OutQuart);
	}

	public void CloseUp(float delta)
	{
		_closeupProgress += delta;
		if (!_disable)
		{
			_closeupProgress = Mathf.Clamp01(_closeupProgress);
			if (FormationCtrl.inst.IsInFormation)
			{
				_closeupProgress = Mathf.Clamp(_closeupProgress, 0f, GetProcessByDistance(11f));
			}
		}
		ChangeDistanceByProgress(_closeupProgress);
	}

	public void ChangeDistanceByProgress(float closeupProgress)
	{
		ShotData initShotData = GetInitShotData();
		ShotData closeUpShotData = GetCloseUpShotData();
		Vector3 rotation = Vector3.Lerp(initShotData.rotation, closeUpShotData.rotation, closeupProgress);
		float fov = Mathf.Lerp(initShotData.fov, closeUpShotData.fov, closeupProgress);
		float distance = ((!_disable) ? Mathf.Lerp(initShotData.distance, closeUpShotData.distance, closeupProgress) : (initShotData.distance + (closeUpShotData.distance - initShotData.distance) * closeupProgress));
		ShotData shotData = new ShotData(distance, rotation, fov);
		DoShot(shotData, durationCloseUp);
	}

	public void ChangeDistanceDirectly(float distance)
	{
		if (_mode != GameCamera.CameraTypeInBattleSetting.Mode3)
		{
			_closeupProgress = GetProcessByDistance(distance);
			ChangeDistanceByProgress(_closeupProgress);
		}
	}

	private ShotData GetInitShotData()
	{
		return (!_isTop) ? _initialShotData : _topInitialShotData;
	}

	private ShotData GetCloseUpShotData()
	{
		ShotData result;
		if (_isTop)
		{
			result = _topCloseUpShotData;
		}
		else
		{
			result = ((_mode != GameCamera.CameraTypeInBattleSetting.Mode1 || FormationCtrl.inst.IsInFormation) ? _closeUpShotData2 : _closeUpShotData1);
		}
		return result;
	}

	private float GetProcessByDistance(float distance)
	{
		float distance2 = GetCloseUpShotData().distance;
		float distance3 = GetInitShotData().distance;
		float value = 1f - (distance - distance2) / (distance3 - distance2);
		return Mathf.Clamp01(value);
	}

	public void TakeActionShot(SkillShowType skillShowType)
	{
		_lastSkillShowType = skillShowType;
		switch (skillShowType)
		{
		case SkillShowType.Normal:
			DoShot(_actionShotData, durationTakeAction);
			break;
		case SkillShowType.Air:
			DoShot(_actionShotAirData, durationTakeAction);
			break;
		case SkillShowType.FullScreen:
			DoShot(_actionShotFullScreenData, durationTakeAction);
			break;
		case SkillShowType.Boss:
			DoShot(_actionShotBossData, durationTakeAction);
			break;
		}
	}

	public void ResetShotForce()
	{
		_lastSkillShowType = SkillShowType.None;
		CloseUp(0f);
	}

	public void ResetShot()
	{
		if (_lastSkillShowType != SkillShowType.Boss)
		{
			ResetShotForce();
		}
	}

	public void SetAerialViewTop(bool isTop)
	{
		_isTop = isTop;
		ResetShot();
	}

	private void DoShot(ShotData shotData, float duration)
	{
		if (!_forbidDoShot)
		{
			DOTween.To(() => aerialViewShot.transform.localEulerAngles, (Vector3 value) =>
			{
				aerialViewShot.transform.localEulerAngles = value;
			}, shotData.rotation, duration).SetEase(Ease.OutQuart);
			DOTween.To((float value) =>
			{
				aerialViewShot.m_Lens.FieldOfView = value;
			}, aerialViewShot.m_Lens.FieldOfView, shotData.fov, duration).SetEase(Ease.OutQuart);
			DOTween.To((float value) =>
			{
				_aerialViewTransposer.m_CameraDistance = value;
			}, _aerialViewTransposer.m_CameraDistance, shotData.distance, duration).SetEase(Ease.OutQuart);
			DOTween.To(() => _aerialViewTransposer.m_TrackedObjectOffset, (Vector3 value) =>
			{
				_aerialViewTransposer.m_TrackedObjectOffset = value;
			}, shotData.offset, duration).SetEase(Ease.OutQuart);
		}
	}

	public void SetMode(GameCamera.CameraTypeInBattleSetting mode)
	{
		_mode = mode;
		ResetShot();
	}

	private void ClampMovePos()
	{
		Vector3 position = focusSign.position;
		position.x = Mathf.Clamp(position.x, _moveBounds.min.x, _moveBounds.max.x);
		position.z = Mathf.Clamp(position.z, _moveBounds.min.z, _moveBounds.max.z);
		focusSign.position = position;
	}

	public void SetEnable(bool enable)
	{
		_disable = !enable;
	}

	public void DoAdvancedWarsShot()
	{
		DoShot(_awModelShotData, durationTakeAction);
	}

	public void SetForbidDoShot(bool forbid)
	{
		_forbidDoShot = forbid;
	}

	public void SetForbidFocus(bool forbid)
	{
		_forbidFocus = forbid;
	}
}
