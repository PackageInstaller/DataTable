#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Main.Client;
using Model;
using UnityEngine;
using UnityEngine.Playables;
using XInputTouch;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsGoController : MonoBehaviour
{
	private struct WeaponStopEffectDotweenList
	{
		public TweenerCore<Vector3, Vector3, VectorOptions> doMove;

		public TweenerCore<Quaternion, Vector3, QuaternionOptions> doRotate;

		public TweenerCore<Vector3, Vector3, VectorOptions> doScale;
	}

	private int _tbFCameraId;

	private FormationCamera _rolePosData;

	private FormationCamera _cameraPosData;

	private bool _isDoubleTouchMode;

	private float _interpolateSize;

	private FormationCamera _cameraPosStart;

	private FormationCamera _cameraPosEnd;

	private static RoleDetailsGoController _instance;

	[SerializeField]
	public float fRoleRotateVelocity = 0.25f;

	private static bool _isInit = false;

	private int _roleId;

	private bool _isOverGui;

	private bool _rayCastHit;

	private bool _enableRot = true;

	private RaycastHit _raycastHitInfo;

	private int _controlGoType;

	private float goRotationFactor = -1f;

	private bool isRotating;

	private uint _rotTimer;

	private LobbyRoleAvatarDecorationInfo _decorationInfo;

	private Vector3 _adFollowVelocity;

	private float _adFollowTime;

	private int _roleSkinId;

	private int _roleWeaponVariantId;

	private LobbyMemberGObjInfo _gObjInfo;

	private LobbySkinAnimOverride _lobbyCustomGesture;

	private Vector3[] _aryTRPosition = new Vector3[100];

	private float _trPositionTime;

	[SerializeField]
	private float _teSpeed = 10f;

	public bool bLoadRoleAsync = true;

	private long _lStartLoadTime;

	private uint m_brokenTimer;

	private SO_AnimCurve roleSkinAnimCurve;

	private LobbyVFXGObjInfo _roleBrokenVFXInfo;

	private uint iPlayTimelineCount;

	private bool bPlayTimelineHideUI;

	private bool bPlayTimelineShowScene;

	private bool bIsGM;

	private bool doTimelineCamera = true;

	private int _weaponSkinId;

	private TableUtils.WeaponSkinsLocationType _weaponLocationType = TableUtils.WeaponSkinsLocationType.DefaultLocation;

	private TableUtils.WeaponSkinsLocationType _weaponOffsetPointLocationType = TableUtils.WeaponSkinsLocationType.DefaultRotary;

	private GameObject _rotOffsetPoint;

	private LobbyWeaponGObjInfo _weaponGObjInfo;

	private LobbyWeaponSkinStageEffectInfo _effect3D;

	private LobbyWeaponSkinStageEffectInfo _effect2D;

	private Animation m_effectAnim;

	private PlayableDirector m_effectDirector;

	private List<LobbyVFXGObjInfo> lobbyVFXGObjInfo = new List<LobbyVFXGObjInfo>();

	private uint m_effectTimer;

	private Vector3 _weaponRotation;

	private bool _showWeaponEffect;

	private bool _showWeaponStreakKillEffect;

	private bool isGetNewWeaponSkin;

	private Action callback;

	private List<DOTween> _weaponStopEffectDotweenList;

	public static int streakKillPhase = 3;

	private WeaponStopEffectDotweenList _weaponStopEffectDoTween;

	public FormationCamera CameraPosData => _cameraPosData;

	public static RoleDetailsGoController Instance
	{
		get
		{
			if (_instance == null)
			{
				OnInit();
			}
			return _instance;
		}
	}

	public bool IsOverGui => _isOverGui;

	public bool RayCastHit => _rayCastHit;

	public bool EnableRot => _enableRot;

	public RaycastHit RaycastHitInfo => _raycastHitInfo;

	public GameObject RayCastHitAvatar
	{
		get
		{
			if (!_raycastHitInfo.Equals(null) && _raycastHitInfo.collider != null && _raycastHitInfo.collider.transform.parent != null)
			{
				return _raycastHitInfo.collider.transform.parent.gameObject;
			}
			return null;
		}
	}

	public int ControlGoType
	{
		get
		{
			return _controlGoType;
		}
		set
		{
			if (_controlGoType != value)
			{
				_controlGoType = value;
			}
		}
	}

	public LobbyMemberGObjInfo GObjInfo => _gObjInfo;

	public LobbySkinAnimOverride LobbyCustomGesture
	{
		get
		{
			if (_lobbyCustomGesture == null)
			{
				_lobbyCustomGesture = AssetFacade4Lobby.LoadAsset<LobbySkinAnimOverride>("LobbyCustomGesture");
			}
			return _lobbyCustomGesture;
		}
	}

	public LobbyWeaponGObjInfo WeaponGObjInfo
	{
		get
		{
			return _weaponGObjInfo;
		}
		set
		{
			_weaponGObjInfo = value;
		}
	}

	private void InitCamera()
	{
		if (_rolePosData == null)
		{
			_rolePosData = TbFormationCamera.Instance.GetSkinRoleAvatarData();
		}
	}

	private void UpdateRoleCameraPos(FormationCamera tbData, float duration)
	{
		_interpolateSize = 0f;
		_isDoubleTouchMode = false;
		_cameraPosData = tbData;
		_cameraPosStart = null;
		_cameraPosEnd = null;
		if (duration > 0f)
		{
			UIUtils.DoCamera(_cameraPosData, duration > 0f, duration);
		}
		else
		{
			UIUtils.DoCamera(_cameraPosData, isTween: false, 0f);
		}
		SetRotAndScaleEnable(bValue: true);
	}

	private void UpdateCameraScale(bool isOpen, FormationCamera start, FormationCamera end)
	{
		_isDoubleTouchMode = isOpen;
		if (isOpen)
		{
			_cameraPosStart = start;
			_cameraPosEnd = end;
		}
	}

	private void OnLobbyCameraChanged()
	{
		SetRotAndScaleEnable(bValue: false);
	}

	public static void OnInit()
	{
		new GameObject("RoleDetailsControlGoItem", typeof(RoleDetailsGoController));
	}

	protected void Awake()
	{
		if (_instance != null)
		{
			Debug.LogError("RoleDetailsControlGoItem Not Null");
			return;
		}
		_instance = this;
		InitCamera();
		InitControl();
	}

	protected void Update()
	{
		UpdateLobbyMemberInfo();
	}

	protected void OnDestroy()
	{
		Dispose();
	}

	public void SetCameraPos(FormationCamera tbData, float duration)
	{
		UpdateRoleCameraPos(tbData, duration);
		SetCameraScale(isOpen: false, null, null);
	}

	public void SetCameraData(FormationCamera tbData)
	{
		_cameraPosData = tbData;
	}

	public void SetCameraScale(bool isOpen, FormationCamera start, FormationCamera end)
	{
		UpdateCameraScale(isOpen, start, end);
	}

	public void ChangeLobbyCamera()
	{
		OnLobbyCameraChanged();
	}

	public void InitControl()
	{
		if (!_isInit)
		{
			XInputTouchManager.OnTouchDown = (Action<XTouchInfo>)Delegate.Combine(XInputTouchManager.OnTouchDown, new Action<XTouchInfo>(OnScreenDown));
			XInputTouchManager.OnTouchSet = (Action<XTouchInfo>)Delegate.Combine(XInputTouchManager.OnTouchSet, new Action<XTouchInfo>(OnScreenSet));
			XInputTouchManager.OnTouchUp = (Action<XTouchInfo>)Delegate.Combine(XInputTouchManager.OnTouchUp, new Action<XTouchInfo>(OnScreenUp));
			XInputTouchManager.OnTouchTap = (Action<XTouchInfo>)Delegate.Combine(XInputTouchManager.OnTouchTap, new Action<XTouchInfo>(OnScreenTap));
			XInputTouchManager.OnGesture = (Action<List<XTouchInfo>>)Delegate.Combine(XInputTouchManager.OnGesture, new Action<List<XTouchInfo>>(OnScreenGesture));
			Signals.Get<TimelinePlayStart>().AddListener(OnTimelineStart);
			Signals.Get<TimelinePlayInterrupt>().AddListener(OnTimelineInterrupt);
			Signals.Get<TimelinePlayStop>().AddListener(OnTimelineStop);
			Signals.Get<RolePlayGestureSignal>().AddListener(OnRolePlayGestureSignal);
			Signals.Get<LobbyRoleAnimChanged>().AddListener(OnLobbyRoleAnimChanged);
			Signals.Get<RoleDetailADEquipChange>().AddListener(OnRoleDetailADEquipChangeSignal);
			Signals.Get<RoleDetailWeaponStreakKillChanged>().AddListener(UpdateWeaponStreakKillAnim);
			Signals.Get<SwitchWeaponSkinSignal>().AddListener(OnSwitchWeaponSkinSignal);
			_gObjInfo = null;
			_weaponGObjInfo = null;
			_rotOffsetPoint = new GameObject();
			_rotOffsetPoint.name = "WeaponRotOffsetPoint";
			_isInit = true;
			GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(17009);
			if (gameConst != null && gameConst.FloatArray != null && gameConst.FloatArray.Count >= 3)
			{
				_adFollowVelocity = new Vector3(gameConst.FloatArray.get_Item(0), gameConst.FloatArray.get_Item(1), gameConst.FloatArray.get_Item(2));
			}
			_lobbyCustomGesture = AssetFacade4Lobby.LoadAsset<LobbySkinAnimOverride>("LobbyCustomGesture");
		}
	}

	public static bool HasInstance()
	{
		return _isInit;
	}

	protected void Dispose()
	{
		_isInit = false;
		XInputTouchManager.OnTouchDown = (Action<XTouchInfo>)Delegate.Remove(XInputTouchManager.OnTouchDown, new Action<XTouchInfo>(OnScreenDown));
		XInputTouchManager.OnTouchSet = (Action<XTouchInfo>)Delegate.Remove(XInputTouchManager.OnTouchSet, new Action<XTouchInfo>(OnScreenSet));
		XInputTouchManager.OnTouchUp = (Action<XTouchInfo>)Delegate.Remove(XInputTouchManager.OnTouchUp, new Action<XTouchInfo>(OnScreenUp));
		XInputTouchManager.OnTouchTap = (Action<XTouchInfo>)Delegate.Remove(XInputTouchManager.OnTouchTap, new Action<XTouchInfo>(OnScreenTap));
		XInputTouchManager.OnGesture = (Action<List<XTouchInfo>>)Delegate.Remove(XInputTouchManager.OnGesture, new Action<List<XTouchInfo>>(OnScreenGesture));
		Signals.Get<TimelinePlayStart>().RemoveListener(OnTimelineStart);
		Signals.Get<TimelinePlayInterrupt>().RemoveListener(OnTimelineInterrupt);
		Signals.Get<TimelinePlayStop>().RemoveListener(OnTimelineStop);
		Signals.Get<RolePlayGestureSignal>().RemoveListener(OnRolePlayGestureSignal);
		Signals.Get<LobbyRoleAnimChanged>().RemoveListener(OnLobbyRoleAnimChanged);
		Signals.Get<RoleDetailWeaponStreakKillChanged>().RemoveListener(UpdateWeaponStreakKillAnim);
		Signals.Get<SwitchWeaponSkinSignal>().RemoveListener(OnSwitchWeaponSkinSignal);
		Signals.Get<RoleDetailADEquipChange>().RemoveListener(OnRoleDetailADEquipChangeSignal);
		ClearAll();
		UnityEngine.Object.Destroy(_rotOffsetPoint);
		_controlGoType = 0;
	}

	public void ClearAll()
	{
		DestroyRotTimer();
		ClearRoleObj();
		ClearWeapon();
		ClearAD();
		_roleId = (_tbFCameraId = 0);
	}

	public void SetRotAndScaleEnable(bool bValue)
	{
		SetRotEnable(bValue);
		_isDoubleTouchMode = bValue;
	}

	public void SetRotEnable(bool bValue)
	{
		_enableRot = bValue;
		_isDoubleTouchMode = false;
	}

	public bool CanPlayBySetting(int type)
	{
		string key = ((type == 0) ? XGameSettingDefine.KXGame_RoleSkinAnim : XGameSettingDefine.KXGame_WeaponSkinAnim);
		return CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(key, getDefault: false) == 0;
	}

	private void OnScreenDown(XTouchInfo xTouchInfo)
	{
		_isOverGui = xTouchInfo.IsOverGui;
		Ray ray = Camera.main.ScreenPointToRay(xTouchInfo.ScreenPosition);
		_rayCastHit = Physics.Raycast(ray, out _raycastHitInfo, 1000f, 1 << UIUtils.s_LayerPawn);
	}

	private void OnGMRoleGoRotation(float factor)
	{
		goRotationFactor = factor;
	}

	private void OnScreenSet(XTouchInfo xTouchInfo)
	{
		if (_enableRot && !_isOverGui && XInputTouchManager.Touches.Count <= 1 && xTouchInfo.LastScreenPosition != xTouchInfo.ScreenPosition)
		{
			OnScreenSet_Role(xTouchInfo);
			OnScreenSet_Weapon(xTouchInfo);
			Signals.Get<RoleUITransparentChanged>().Dispatch(arg1: false, 0.5f);
		}
	}

	private void OnScreenSet_Internal(float factor)
	{
		OnScreenSet_Role(factor);
		OnScreenSet_Weapon(factor);
	}

	private void OnScreenUp(XTouchInfo xTouchInfo)
	{
		if (_enableRot)
		{
			Signals.Get<RoleUITransparentChanged>().Dispatch(arg1: true, 0.5f);
			OnScreenUp_Weapon(xTouchInfo);
		}
	}

	private void DestroyRotTimer()
	{
		if (_rotTimer != 0)
		{
			CSnap.Core.MonoSingleton<TimerManager>.Instance.RemoveTimer(_rotTimer);
			_rotTimer = 0u;
			isRotating = false;
		}
	}

	private void OnScreenTap(XTouchInfo touch)
	{
		if (_rayCastHit)
		{
			_ = _isOverGui;
		}
	}

	private void ClearDoubleTouchMode()
	{
		if (_interpolateSize > 0f)
		{
			_interpolateSize = 0f;
			if (_cameraPosStart != null)
			{
				Camera.main.transform.localPosition = new Vector3(_cameraPosStart.Position[0], _cameraPosStart.Position[1], _cameraPosStart.Position[2]);
			}
			Signals.Get<RoleUITransparentChanged>().Dispatch(arg1: true, 0.5f);
		}
	}

	private void OnScreenGesture(List<XTouchInfo> list)
	{
		if (_enableRot && _isDoubleTouchMode && _cameraPosEnd != null)
		{
			float pinchScale = XInputGesture.GetPinchScale();
			if (pinchScale != 1f)
			{
				Signals.Get<RoleUITransparentChanged>().Dispatch(arg1: false, 0.5f);
				_interpolateSize = _interpolateSize + pinchScale - 1f;
				_interpolateSize = Mathf.Clamp01(_interpolateSize);
				float[] array = Interpolate(_cameraPosStart.Position, _cameraPosEnd.Position, _interpolateSize);
				Camera.main.transform.localPosition = new Vector3(array[0], array[1], array[2]);
				Camera.main.fieldOfView = Mathf.Lerp(_cameraPosData.Fov, _cameraPosEnd.Fov, _interpolateSize);
			}
		}
	}

	public static float[] Interpolate(float[] start, float[] end, float t)
	{
		float[] array = new float[start.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Mathf.Lerp(start[i], end[i], t);
		}
		return array;
	}

	public void RefreshAvatarDecoration(int id, List<float> tbFC)
	{
		ClearAll();
		_decorationInfo = CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopRoleAvatarDecorationInfo(id, null, new Vector3(tbFC.get_Item(0), tbFC.get_Item(1), tbFC.get_Item(2)), new Vector3(tbFC.get_Item(3), tbFC.get_Item(4), tbFC.get_Item(5)), new Vector3(tbFC.get_Item(6), tbFC.get_Item(7), tbFC.get_Item(8)));
	}

	private void ClearAD()
	{
		CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleRoleAvatarDecoration(ref _decorationInfo);
		_decorationInfo = default;
	}

	public void OnRoleDetailADChangeRoleSignal(int roleId, int partId, Action roleLoadedCb = null)
	{
		switch ((DecorationSocket)partId)
		{
		case DecorationSocket.DecorationSocket_Head:
		{
			FormationCamera aDHeadRolePos2 = TbFormationCamera.Instance.GetADHeadRolePos();
			UpdateCameraScale(isOpen: false, null, null);
			RefreshRoleInfo(roleId, 0, 0, 0, aDHeadRolePos2, () =>
			{
				if (roleLoadedCb != null)
				{
					roleLoadedCb();
				}
				if (!(_gObjInfo.role.animatorState == null))
				{
					_gObjInfo.role.animatorState.SetRandomIdleStatus(isRandom: false);
				}
			}, loadRoleSubpackage: false);
			break;
		}
		case DecorationSocket.DecorationSocket_Shoulder:
		{
			FormationCamera aDShoulderRolePos = TbFormationCamera.Instance.GetADShoulderRolePos();
			UpdateCameraScale(isOpen: false, null, null);
			RefreshRoleInfo(roleId, 0, 0, 0, aDShoulderRolePos, () =>
			{
				if (roleLoadedCb != null)
				{
					roleLoadedCb();
				}
				if (!(_gObjInfo.role.animatorState == null))
				{
					_gObjInfo.role.animatorState.SetRandomIdleStatus(isRandom: false);
				}
			}, loadRoleSubpackage: false);
			break;
		}
		case DecorationSocket.DecorationSocket_Back:
		{
			FormationCamera aDBackRolePos = TbFormationCamera.Instance.GetADBackRolePos();
			UpdateCameraScale(isOpen: false, null, null);
			RefreshRoleInfo(roleId, 0, 0, 0, aDBackRolePos, () =>
			{
				if (roleLoadedCb != null)
				{
					roleLoadedCb();
				}
				if (!(_gObjInfo.role.animatorState == null))
				{
					_gObjInfo.role.animatorState.SetRandomIdleStatus(isRandom: false);
				}
			}, loadRoleSubpackage: false);
			break;
		}
		case DecorationSocket.DecorationSocket_None:
		{
			FormationCamera aDHeadRolePos = TbFormationCamera.Instance.GetADHeadRolePos();
			UpdateCameraScale(isOpen: false, null, null);
			RefreshRoleInfo(roleId, 0, 0, 0, aDHeadRolePos, () =>
			{
				if (roleLoadedCb != null)
				{
					roleLoadedCb();
				}
				if (!(_gObjInfo.role.animatorState == null))
				{
					_gObjInfo.role.animatorState.SetRandomIdleStatus(isRandom: false);
				}
			}, loadRoleSubpackage: false);
			break;
		}
		}
	}

	public void OnRoleDetailADChangeSignal(int adId, int partId)
	{
		partId = PbConfigManager.GetTables().TbAvatarDecoration.Get(adId).GetADPartId();
		if (_gObjInfo != null && _gObjInfo.IsRoleLoaded())
		{
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleRoleAD(_gObjInfo);
			_gObjInfo.headAD = default;
			_gObjInfo.shoulderAD = default;
			_gObjInfo.backAD = default;
			switch ((DecorationSocket)partId)
			{
			case DecorationSocket.DecorationSocket_Head:
			{
				_gObjInfo.headAD = RefreshRoleAvatarDecoration(adId, partId);
				UIUtils.DoCamera(TbFormationCamera.Instance.GetADHeadCameraPos(), isTween: true, 0.2f);
				FormationCamera aDHeadRolePos = TbFormationCamera.Instance.GetADHeadRolePos();
				DoADRolePos(aDHeadRolePos);
				break;
			}
			case DecorationSocket.DecorationSocket_Shoulder:
			{
				_gObjInfo.shoulderAD = RefreshRoleAvatarDecoration(adId, partId);
				UIUtils.DoCamera(TbFormationCamera.Instance.GetADShoulderCameraPos(), isTween: true, 0.2f);
				FormationCamera aDShoulderRolePos = TbFormationCamera.Instance.GetADShoulderRolePos();
				DoADRolePos(aDShoulderRolePos);
				break;
			}
			case DecorationSocket.DecorationSocket_Back:
			{
				_gObjInfo.backAD = RefreshRoleAvatarDecoration(adId, partId);
				UIUtils.DoCamera(TbFormationCamera.Instance.GetADBackCameraPos(), isTween: true, 0.2f);
				FormationCamera aDBackRolePos = TbFormationCamera.Instance.GetADBackRolePos();
				DoADRolePos(aDBackRolePos);
				break;
			}
			}
			_gObjInfo.BindFollower();
			SetRotAndScaleEnable(bValue: true);
			UpdateCameraScale(isOpen: false, null, null);
		}
	}

	private LobbyRoleAvatarDecorationInfo RefreshRoleAvatarDecoration(int adId, int partId)
	{
		if (adId != 0 && _gObjInfo.role.gObj != null)
		{
			TransformSocketMap component = _gObjInfo.role.gObj.GetComponent<TransformSocketMap>();
			if (component != null)
			{
				SerializableDictionary<string, Transform> socketMap = component.m_SocketMap;
				DecorationSocket decorationSocket = (DecorationSocket)partId;
				socketMap.TryGetValue(decorationSocket.ToString(), out var value);
				return CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopRoleAvatarDecorationInfo(adId, partId, value, triggerDownload: true);
			}
		}
		return default;
	}

	public void OnRoleDetailADSocketChangeSignal(int partId)
	{
		switch ((DecorationSocket)partId)
		{
		case DecorationSocket.DecorationSocket_Head:
			UIUtils.DoCamera(TbFormationCamera.Instance.GetADHeadCameraPos(), isTween: true, 0.2f);
			break;
		case DecorationSocket.DecorationSocket_Shoulder:
			UIUtils.DoCamera(TbFormationCamera.Instance.GetADShoulderCameraPos(), isTween: true, 0.2f);
			break;
		case DecorationSocket.DecorationSocket_Back:
			UIUtils.DoCamera(TbFormationCamera.Instance.GetADBackCameraPos(), isTween: true, 0.2f);
			break;
		}
		SetRotAndScaleEnable(bValue: true);
	}

	public void OnRoleDetailTEChangeRoleSignal(int roleId, Action roleLoadedCb = null)
	{
		RefreshRoleInfo(roleId, 0, 0, 0, TbFormationCamera.Instance.GetTERolePos(), roleLoadedCb, loadRoleSubpackage: false);
		UIUtils.DoCamera(TbFormationCamera.Instance.GetTECameraData());
	}

	public void OnRoleDetailTEChangeSignal(int teId)
	{
		if (HasRoleGObj())
		{
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleTrailingEffectInfo(_gObjInfo.trailingInfo);
			_gObjInfo.trailingInfo = default;
			if (teId != 0)
			{
				_gObjInfo.trailingInfo = CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopTrailingEffectInfo(teId, _gObjInfo.role.socketMap);
			}
			SetRotAndScaleEnable(bValue: false);
		}
	}

	public void OnRoleDetailTEPlaySpeedySignal(int teId)
	{
		_gObjInfo.trailingInfo.PlaySpeedy();
	}

	private void DoADRolePos(FormationCamera tbFC)
	{
		if (_gObjInfo.role.gObj != null)
		{
			Vector3 pos = Vector3.zero;
			if (tbFC.Position != null && tbFC.Position.Length >= 3)
			{
				pos = new Vector3(tbFC.Position[0], tbFC.Position[1], tbFC.Position[2]);
			}
			Vector3 rot = Vector3.zero;
			if (tbFC.Rotation != null && tbFC.Rotation.Length >= 3)
			{
				rot = new Vector3(tbFC.Rotation[0], tbFC.Rotation[1], tbFC.Rotation[2]);
			}
			Vector3 scale = Vector3.one;
			if (tbFC.Scale != null && tbFC.Scale.Length >= 3)
			{
				scale = new Vector3(tbFC.Scale[0], tbFC.Scale[1], tbFC.Scale[2]);
			}
			_gObjInfo.role.ResetTransform(pos, rot, scale);
		}
	}

	private void OnRoleDetailADEquipChangeSignal(int adId, int partId)
	{
		OnRoleDetailADChangeSignal(adId, partId);
	}

	public bool HasRoleGObj()
	{
		if (_gObjInfo != null)
		{
			return _gObjInfo.IsRoleLoaded();
		}
		return false;
	}

	public void ChangeRoleSkinWithoutSubpackage(int roleId, int skinId = 0, FormationCamera tbCamera = null, Action roleLoadedCallBack = null)
	{
		if (roleId != 0)
		{
			RefreshRoleInfo(roleId, skinId, 0, 0, tbCamera, roleLoadedCallBack, loadRoleSubpackage: false);
		}
	}

	public void ChangeRoleSkin(int roleId, int skinId = 0, FormationCamera tbCamera = null, Action roleLoadedCallBack = null, bool loadRoleSubpackage = true, bool loadWeaponSubpackage = false)
	{
		if (roleId != 0)
		{
			RefreshRoleInfo(roleId, skinId, 0, 0, tbCamera, roleLoadedCallBack, loadRoleSubpackage, loadWeaponSubpackage);
		}
	}

	public void ChangeRoleSkin(int roleId, int skinId, int weaponSkinId, FormationCamera tbCamera = null, Action roleLoadedCallBack = null, bool loadRoleSubpackage = true, bool loadWeaponSubpackage = false)
	{
		if (roleId != 0)
		{
			RefreshRoleInfo(roleId, skinId, weaponSkinId, 0, tbCamera, roleLoadedCallBack, loadRoleSubpackage, loadWeaponSubpackage);
		}
	}

	public void ChangeRoleSkin(int roleId, int skinId, int weaponSkinId, int weaponVariantId, FormationCamera tbCamera = null, Action roleLoadedCallBack = null, bool loadRoleSubpackage = true, bool loadWeaponSubpackage = false)
	{
		if (roleId != 0)
		{
			RefreshRoleInfo(roleId, skinId, weaponSkinId, weaponVariantId, tbCamera, roleLoadedCallBack, loadRoleSubpackage, loadWeaponSubpackage);
		}
	}

	public void SetRoleShow(bool bIsShow)
	{
		if (_gObjInfo != null)
		{
			_gObjInfo.SetLobbyMemberShow(bIsShow);
		}
	}

	public void ChangeRoleShowSkin(int roleId, int skinId, FormationCamera tbCamera, Action roleLoadedCallBack = null)
	{
		int weaponSkinId = ((_gObjInfo != null && _gObjInfo.weapon_1 != null) ? _gObjInfo.weapon_1.weaponSkinId : 0);
		RefreshRoleInfo(roleId, skinId, weaponSkinId, 0, tbCamera, roleLoadedCallBack);
	}

	public void ChangeWeaponShowSkin(int weaponSkinId, Action<LobbyWeaponGObjInfo> weaponLoadedCallBacl = null)
	{
		if (_gObjInfo != null && _gObjInfo.IsWeaponLoaded())
		{
			RefreshRoleInfo(_gObjInfo.role.roleBaseId, _gObjInfo.role.roleSkinId, weaponSkinId, 0, _rolePosData, () =>
			{
				weaponLoadedCallBacl(_gObjInfo.weapon_1);
			}, loadRoleSubpackage: false, loadWeaponSubpackage: true);
		}
	}

	private void OnRoleSkinSwitch(int roleId, int skinId)
	{
		if (_gObjInfo == null || _gObjInfo.role == null || _gObjInfo.role.roleBaseId != roleId || _gObjInfo.role.roleSkinId != skinId)
		{
			RefreshRoleInfo(roleId, skinId, 0, 0);
		}
	}

	public void PlayRoleAnim(string animName)
	{
		if (_gObjInfo != null && _gObjInfo.role != null)
		{
			_gObjInfo.role.PlayAnim(animName);
		}
	}

	public void PlayRoleIdleAnim()
	{
		if (_gObjInfo != null && _gObjInfo.role != null)
		{
			_gObjInfo.role.PlayIdleAnim();
			if (_gObjInfo.weapon_1 != null)
			{
				_gObjInfo.weapon_1.SetGOActive(bIsActive: true);
			}
		}
	}

	public void PlayRoleMoveAnim()
	{
		if (_gObjInfo != null && !(_gObjInfo.role.gObj == null))
		{
			_gObjInfo.role.PlayMoveAnim();
		}
	}

	public void PlayRoleAvatarIdleAnim()
	{
		if (_gObjInfo != null && !(_gObjInfo.role.gObj == null))
		{
			if (_gObjInfo.weapon_1 != null)
			{
				_gObjInfo.weapon_1.SetGOActive(bIsActive: false);
			}
			_gObjInfo.role.PlayAnim(_gObjInfo.role.animationAvatarIdle);
		}
	}

	public void SetRoleRandomAnim(bool triggerRandom)
	{
		if (_gObjInfo != null && _gObjInfo.IsRoleLoaded())
		{
			_gObjInfo.role.animatorState.SetRandomIdleStatus(triggerRandom);
			_gObjInfo.role.PlayIdleAnim();
		}
	}

	private void OnSwitchWeaponSkinSignal(int roleId, int skinId)
	{
		if (_gObjInfo != null && _gObjInfo.role != null && _gObjInfo.role.roleBaseId == roleId)
		{
			_ = _roleId;
			int roleSkinId = _roleSkinId;
			_ = _tbFCameraId;
			_roleId = (_roleSkinId = 0);
			RefreshRoleInfo(roleId, roleSkinId, skinId, 0, null, null, loadRoleSubpackage: false, loadWeaponSubpackage: true);
		}
	}

	public bool ChangeRoleLoadMode()
	{
		bLoadRoleAsync = !bLoadRoleAsync;
		return bLoadRoleAsync;
	}

	private void RefreshRoleInfo(int roleId, int skinId, int weaponSkinId, int weaponVariantId, FormationCamera tbFC = null, Action roleLoadedCallBack = null, bool loadRoleSubpackage = true, bool loadWeaponSubpackage = false)
	{
		if (skinId == 0)
		{
			skinId = ModelFacade4All.GetModel<ModelRole>().GetDefaultRoleSkin(roleId);
		}
		if (weaponSkinId == 0)
		{
			weaponSkinId = ModelFacade4All.GetModel<ModelRole>().GetDefaultWeaponSkin(roleId);
		}
		_roleWeaponVariantId = weaponVariantId;
		bool flag = NeedReloadRole(roleId, skinId, weaponSkinId, weaponVariantId, loadRoleSubpackage, loadWeaponSubpackage);
		if (tbFC == null)
		{
			tbFC = _rolePosData;
		}
		else
		{
			_rolePosData = tbFC;
		}
		_tbFCameraId = tbFC?.Id ?? _tbFCameraId;
		if (flag)
		{
			ClearAll();
			ClearDoubleTouchMode();
			_roleId = roleId;
			_roleSkinId = skinId;
			_weaponSkinId = weaponSkinId;
			ControlGoType = 0;
			float[] position = tbFC.Position;
			Vector3 position2 = ((position != null && position.Length >= 3) ? new Vector3(tbFC.Position[0], tbFC.Position[1], tbFC.Position[2]) : Vector3.zero);
			position = tbFC.Rotation;
			Vector3 rotation = ((position != null && position.Length >= 3) ? new Vector3(tbFC.Rotation[0], tbFC.Rotation[1], tbFC.Rotation[2]) : Vector3.zero);
			position = tbFC.Scale;
			Vector3 scale = ((position != null && position.Length >= 3) ? new Vector3(tbFC.Scale[0], tbFC.Scale[1], tbFC.Scale[2]) : Vector3.one);
			_lStartLoadTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			if (bLoadRoleAsync)
			{
				_gObjInfo = CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopLobbyGobjAsync(roleId, skinId, weaponSkinId, position2, rotation, scale, (LobbyMemberGObjInfo info) =>
				{
					CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopAllRoleAD(info);
					info.SetADShow(isShow: true);
					OnRoleWithWeaponGobjPopComplete(info);
					Physics.SyncTransforms();
					if (roleLoadedCallBack != null)
					{
						roleLoadedCallBack();
					}
				}, loadRoleSubpackage, loadWeaponSubpackage);
			}
			else
			{
				OnRoleWithWeaponGobjPopComplete(CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopLobbyGobj(roleId, skinId, weaponSkinId, position2, rotation, scale));
				if (roleLoadedCallBack != null)
				{
					roleLoadedCallBack();
				}
			}
		}
		else if (_gObjInfo != null && _gObjInfo.IsRoleLoaded() && _gObjInfo.IsWeaponLoaded())
		{
			if (_gObjInfo.role.roleSkinIdLoaded != skinId)
			{
				_gObjInfo.role.ChangeMaterials(loadRoleSubpackage);
			}
			if (_gObjInfo.weapon_1.weaponSkinLoadedId != weaponSkinId)
			{
				_gObjInfo.weapon_1.ChangeMaterials(loadWeaponSubpackage);
			}
			SetRoleShow(bIsShow: true);
			ClearTimelineCount();
			if (_gObjInfo.role.IsTimelinePlaying())
			{
				StopRoleTimeline();
			}
			_gObjInfo.DoReset();
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleRoleAD(_gObjInfo);
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopAllRoleAD(_gObjInfo);
			_gObjInfo.SetADShow(isShow: true);
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleRoleTE(_gObjInfo);
			DoPlayerLobbyRoleTransform(tbFC);
			RefreshRoleWeaponVariant(weaponVariantId);
			_gObjInfo.role.SetMagicaBoneClothReset();
			if (roleLoadedCallBack != null)
			{
				roleLoadedCallBack();
			}
		}
	}

	private bool NeedReloadRole(int roleId, int skinId, int weaponSkinId, int weaponVariantId, bool loadRoleSubpackage = true, bool loadWeaponSubpackage = false)
	{
		if (_roleId != roleId || _roleSkinId != skinId || (_gObjInfo != null && _gObjInfo.role != null && ((_gObjInfo.role.roleSkinIdLoaded != skinId) & loadRoleSubpackage) && _gObjInfo.role.CanAssetLoad()) || ((_gObjInfo.role.loadSubpackage != loadRoleSubpackage) & loadRoleSubpackage))
		{
			_ = 1;
		}
		else if (_gObjInfo != null && _gObjInfo.weapon_1 != null && ((_gObjInfo.weapon_1.weaponSkinLoadedId != weaponSkinId) & loadRoleSubpackage) && _gObjInfo.weapon_1.CanAssetLoad())
		{
			_ = 1;
		}
		else
			_ = (_gObjInfo.weapon_1.loadSubpackage != loadWeaponSubpackage) & loadWeaponSubpackage;
		if (_roleId != roleId)
		{
			return true;
		}
		if (_roleSkinId != skinId)
		{
			return true;
		}
		if ((_gObjInfo == null || _gObjInfo.role == null || _gObjInfo.role.roleSkinIdLoaded != skinId) && ((loadRoleSubpackage && _gObjInfo.role.CanAssetLoad()) || _gObjInfo.role.loadSubpackage != loadRoleSubpackage))
		{
			return true;
		}
		if (_weaponSkinId != weaponSkinId)
		{
			return true;
		}
		if ((_gObjInfo == null || _gObjInfo.weapon_1 == null || _gObjInfo.weapon_1.weaponSkinLoadedId != weaponSkinId) && ((loadWeaponSubpackage && _gObjInfo.weapon_1.CanAssetLoad()) || _gObjInfo.weapon_1.loadSubpackage != loadWeaponSubpackage))
		{
			return true;
		}
		return false;
	}

	private void OnRoleWithWeaponGobjPopComplete(LobbyMemberGObjInfo info)
	{
		if (_gObjInfo != null && (_gObjInfo.role != null || _gObjInfo.weapon_1 != null) && (_roleId != info.role.roleBaseId || _roleSkinId != info.role.roleSkinId || _weaponSkinId != info.weapon_1.weaponSkinId))
		{
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleLobbyGobj(_gObjInfo);
			return;
		}
		_gObjInfo = info;
		if (_gObjInfo != null)
		{
			_roleId = _gObjInfo.role.roleBaseId;
			_roleSkinId = _gObjInfo.role.roleSkinId;
			if (_roleWeaponVariantId != 0 && _roleWeaponVariantId != info.weapon_1.weaponVariantId)
			{
				RefreshRoleWeaponVariant(_roleWeaponVariantId);
			}
			if (_gObjInfo.role.fakeShadow != null)
			{
				ModelFacade4Lobby.GetModel<ModelLobby>()?.SetScenePrefabFakeShadowShow(E_LobbyScene_Type.Lobby, showFakeShadow: true);
			}
			else
			{
				ModelFacade4Lobby.GetModel<ModelLobby>()?.SetScenePrefabFakeShadowShow(E_LobbyScene_Type.Lobby, showFakeShadow: false);
			}
			_gObjInfo.role.SetVoiceAvailable();
			if (iPlayTimelineCount != 0)
			{
				iPlayTimelineCount--;
				PlayRoleTimeline("", bPlayTimelineHideUI, bPlayTimelineShowScene);
			}
			Signals.Get<RoleDetailChangeCompleteSignal>().Dispatch();
		}
	}

	private void OnRolePlayGestureSignal(uint userId, int decorationId, int animId)
	{
		if (ModelFacade4All.GetModel<ModelPlayer>().UserData.userId == userId)
		{
			PlayGesture(_gObjInfo, animId);
		}
	}

	public void UpdateRolePos(FormationCamera tbData)
	{
		_rolePosData = tbData;
		if (_gObjInfo != null)
		{
			Vector3 pos = new Vector3(tbData.Position[0], tbData.Position[1], tbData.Position[2]);
			Vector3 rot = new Vector3(tbData.Rotation[0], tbData.Rotation[1], tbData.Rotation[2]);
			Vector3 scale = Vector3.one;
			if (tbData.Scale.Any((float x) => x != 0f))
			{
				scale = new Vector3(tbData.Scale[0], tbData.Scale[1], tbData.Scale[2]);
			}
			_gObjInfo.role.ResetTransform(pos, rot, scale);
			Physics.SyncTransforms();
		}
	}

	public void ResetRolePos()
	{
		FormationCamera rolePosData = _rolePosData;
		if (_gObjInfo != null && _gObjInfo.IsRoleLoaded())
		{
			Vector3 pos = new Vector3(rolePosData.Position[0], rolePosData.Position[1], rolePosData.Position[2]);
			Vector3 rot = new Vector3(rolePosData.Rotation[0], rolePosData.Rotation[1], rolePosData.Rotation[2]);
			Vector3 scale = Vector3.one;
			if (rolePosData.Scale.Any((float x) => x != 0f))
			{
				scale = new Vector3(rolePosData.Scale[0], rolePosData.Scale[1], rolePosData.Scale[2]);
			}
			_gObjInfo.role.ResetTransform(pos, rot, scale);
			Physics.SyncTransforms();
		}
	}

	public void PopPlayerLobbyRole(int roleBaseId, FormationCamera tbCamera)
	{
		RefreshRoleInfo(roleBaseId, 0, 0, 0, tbCamera, null, loadRoleSubpackage: false);
	}

	public void PopPlayerLobbyRole(int roleBaseId, int weaponVariantId, FormationCamera tbCamera)
	{
		RefreshRoleInfo(roleBaseId, 0, 0, weaponVariantId, tbCamera, null, loadRoleSubpackage: false);
	}

	public void DoRoleGObjTransform(Vector3 pos, Vector3 rot)
	{
		GObjInfo.role.ResetTransform(pos, rot, Vector3.one);
	}

	public void DoPlayerLobbyRoleTransform(FormationCamera tbCamera)
	{
		if (tbCamera != null && GObjInfo != null)
		{
			Vector3 pos = ((tbCamera.Position != null && tbCamera.Position.Length >= 3) ? new Vector3(tbCamera.Position[0], tbCamera.Position[1], tbCamera.Position[2]) : transform.localPosition);
			Vector3 rot = ((tbCamera.Rotation != null && tbCamera.Rotation.Length >= 3) ? new Vector3(tbCamera.Rotation[0], tbCamera.Rotation[1], tbCamera.Rotation[2]) : transform.localEulerAngles);
			Vector3 scale = ((tbCamera.Scale != null && tbCamera.Scale.Length >= 3) ? new Vector3(tbCamera.Scale[0], tbCamera.Scale[1], tbCamera.Scale[2]) : transform.localScale);
			if (tbCamera.Scale != null && tbCamera.Scale.Length >= 3)
			{
				GObjInfo.role.ResetTransform(pos, rot, scale);
			}
			else
			{
				GObjInfo.role.ResetTransform(pos, rot, Vector3.one);
			}
		}
	}

	public void RefreshRoleWeaponVariant(int weaponVariantId)
	{
		if (HasRoleGObj() && weaponVariantId != 0)
		{
			_roleWeaponVariantId = weaponVariantId;
			WeaponSkinVariant tbVariant = ModelFacade4All.GetModel<ModelSkin>().GetSkinVariantData(_gObjInfo.weapon_1.weaponSkinId, weaponVariantId).tbVariant;
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RefreshWeaponSkinVariant(tbVariant.Subarea.ToArray(), tbVariant.VariantPlan.ToArray(), _gObjInfo.weapon_1, _gObjInfo.weapon_1.weaponSkinId);
		}
	}

	private void OnLobbyRoleAnimChanged(string animName)
	{
		if (_gObjInfo != null && _gObjInfo.role != null && _gObjInfo.role.animatorState.bPostVoice && PbConfigManager.GetTables().TbRoleSkin.Get(_gObjInfo.role.roleSkinIdLoaded) != null)
		{
			List<string> list = CollectionPool<List<string>, string>.Get();
			list.Add(animName);
			_gObjInfo.role.PostVOByType(RoleVoiceType.Animation, list);
			CollectionPool<List<string>, string>.Release(list);
		}
	}

	public void ClearRoleObj()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
		{
			ModelFacade4Lobby.GetModel<ModelLobby>()?.SetScenePrefabFakeShadowShow(E_LobbyScene_Type.Lobby, showFakeShadow: false);
		}
		iPlayTimelineCount = 0u;
		StopBrokenTimer();
		if (_gObjInfo != null && _gObjInfo.IsRoleLoaded())
		{
			_gObjInfo.role.StopVO();
		}
		CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleLobbyGobj(_gObjInfo);
		_gObjInfo = null;
		_roleSkinId = 0;
		_roleWeaponVariantId = 0;
	}

	public void ChangeRoleAnimatorType(ERoleAnimatorType eNewRoleType, string animatorPath = "")
	{
		if (GObjInfo != null && GObjInfo.IsRoleLoaded())
		{
			GObjInfo.role.ChangeRoleAnimatorType(eNewRoleType, animatorPath);
		}
	}

	public void SetBrokenState(bool isSpecial, bool useCurve)
	{
		if (_gObjInfo.role.gObj == null)
		{
			return;
		}
		StopBrokenTimer();
		if (useCurve)
		{
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_roleSkinId);
			if (roleSkin == null)
			{
				return;
			}
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleSkin.AvatarId);
			if (roleAvatarConfig != null && roleAvatarConfig.AnimCurve != "")
			{
				roleSkinAnimCurve = AssetFacadeAdapter.LoadAsset<SO_AnimCurve>(roleAvatarConfig.AnimCurve);
			}
		}
		EAnimCurveType curveType = (isSpecial ? EAnimCurveType.EnterClothBroken : EAnimCurveType.ExitClothBroken);
		bool num = (roleSkinAnimCurve != null) & useCurve;
		int num2 = (isSpecial ? 1 : 0);
		if (!num)
		{
			_gObjInfo.role.SetBrokenProgress(num2);
			if (!isSpecial)
			{
				return;
			}
			RoleSkin roleSkin2 = PbConfigManager.GetTables().TbRoleSkin.Get(_roleSkinId);
			Vector3 pos = ((roleSkin2.VFXLobbyTransform.Count >= 3) ? new Vector3(roleSkin2.VFXLobbyTransform.get_Item(0), roleSkin2.VFXLobbyTransform.get_Item(1), roleSkin2.VFXLobbyTransform.get_Item(2)) : Vector3.zero);
			Vector3 rot = ((roleSkin2.VFXLobbyTransform.Count >= 6) ? new Vector3(roleSkin2.VFXLobbyTransform.get_Item(3), roleSkin2.VFXLobbyTransform.get_Item(4), roleSkin2.VFXLobbyTransform.get_Item(5)) : Vector3.zero);
			if (!_gObjInfo.role.socketMap.m_SocketMap.TryGetValue("SpecialForm", out var value))
			{
				return;
			}
			_roleBrokenVFXInfo = CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopVFXGObj(roleSkin2.SpecialVFX, value, pos, rot, Vector3.one);
			if (!(_roleBrokenVFXInfo.vfxBase != null))
			{
				return;
			}
			float totalTime = _roleBrokenVFXInfo.vfxBase.RootParticleSystem.main.duration;
			float elapsedTime = 0f;
			m_brokenTimer = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				elapsedTime += Time.deltaTime;
				if (elapsedTime >= totalTime)
				{
					elapsedTime = 0f;
					StopBrokenTimer();
				}
			}, 0f, -1);
			return;
		}
		float elapsedTime2 = 0f;
		float totalTime2 = ((Dictionary<EAnimCurveType, AnimationCurve>)roleSkinAnimCurve.AnimationCurveMap).get_Item(curveType).length;
		if (isSpecial)
		{
			RoleSkin roleSkin3 = PbConfigManager.GetTables().TbRoleSkin.Get(_roleSkinId);
			Vector3 pos2 = ((roleSkin3.VFXLobbyTransform.Count >= 3) ? new Vector3(roleSkin3.VFXLobbyTransform.get_Item(0), roleSkin3.VFXLobbyTransform.get_Item(1), roleSkin3.VFXLobbyTransform.get_Item(2)) : Vector3.zero);
			Vector3 rot2 = ((roleSkin3.VFXLobbyTransform.Count >= 6) ? new Vector3(roleSkin3.VFXLobbyTransform.get_Item(3), roleSkin3.VFXLobbyTransform.get_Item(4), roleSkin3.VFXLobbyTransform.get_Item(5)) : Vector3.zero);
			if (_gObjInfo.role.socketMap.m_SocketMap.TryGetValue("SpecialForm", out var value2))
			{
				_roleBrokenVFXInfo = CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopVFXGObj(roleSkin3.SpecialVFX, value2, pos2, rot2, Vector3.one);
			}
		}
		m_brokenTimer = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			elapsedTime2 += Time.deltaTime;
			float brokenProgress = ((Dictionary<EAnimCurveType, AnimationCurve>)roleSkinAnimCurve.AnimationCurveMap).get_Item(curveType).Evaluate(elapsedTime2);
			if (elapsedTime2 >= totalTime2)
			{
				elapsedTime2 = 0f;
				StopBrokenTimer();
				_gObjInfo.role.SetBrokenProgress(brokenProgress);
			}
			else
			{
				_gObjInfo.role.SetBrokenProgress(brokenProgress);
			}
		}, 0f, -1);
	}

	private void StopBrokenTimer()
	{
		if (m_brokenTimer != 0)
		{
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleVFXGObj(_roleBrokenVFXInfo);
			CSnap.Core.MonoSingleton<TimerManager>.Instance.RemoveTimer(m_brokenTimer);
			m_brokenTimer = 0u;
		}
	}

	public void PlayRoleTimelineGM()
	{
		bIsGM = true;
		if (_gObjInfo.role.directorData != null)
		{
			_gObjInfo.role.directorData.ClearData();
			AssetFacade4Lobby.DestroyGameObject(_gObjInfo.role.directorData.m_director.gameObject);
			_gObjInfo.role.directorData = null;
		}
		PlayRoleTimeline();
	}

	public void PlayRoleTimeline(string timelineName = "", bool hideUI = true, bool showTimelineScene = true)
	{
		iPlayTimelineCount++;
		bPlayTimelineHideUI = hideUI;
		bPlayTimelineShowScene = showTimelineScene;
		if (_gObjInfo == null || _gObjInfo.role == null || _gObjInfo.role.gObj == null || !_gObjInfo.role.bLoadFinished || _gObjInfo.role.roleSkinId != _gObjInfo.role.roleSkinIdLoaded || iPlayTimelineCount == 0)
		{
			return;
		}
		iPlayTimelineCount--;
		if (_gObjInfo.role.RoleHasTimeline())
		{
			ResetRolePos();
			doTimelineCamera = true;
			if (timelineName.Equals(""))
			{
				_gObjInfo.role.PlayEnterTimeline(showTimelineScene);
			}
			else
			{
				_gObjInfo.role.PlayTimeline(timelineName, showTimelineScene);
			}
		}
		bPlayTimelineHideUI = hideUI;
		bPlayTimelineShowScene = showTimelineScene;
	}

	public void StopRoleTimeline()
	{
		iPlayTimelineCount = 0u;
		if (_gObjInfo != null && _gObjInfo.role != null && !(_gObjInfo.role.gObj == null))
		{
			_gObjInfo.role.StopTimeline();
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.SetSceneObjActive(active: false);
		}
	}

	private void ClearTimelineCount()
	{
		if (iPlayTimelineCount != 0)
		{
			iPlayTimelineCount = 0u;
		}
	}

	private void OnTimelineInterrupt()
	{
		doTimelineCamera = false;
	}

	private void OnTimelineStart()
	{
		Signals.Get<SetRoleSkinUIHide>().Dispatch(bPlayTimelineHideUI);
		SetRotAndScaleEnable(bValue: false);
	}

	private void OnTimelineStop()
	{
		Signals.Get<SetRoleSkinUIShow>().Dispatch();
		SetRotAndScaleEnable(bValue: true);
	}

	private void UpdateLobbyMemberInfo()
	{
		float deltaTime = Time.deltaTime;
		if (_gObjInfo == null || _gObjInfo.role == null)
		{
			return;
		}
		if (_enableRot)
		{
			_adFollowTime += deltaTime;
			Vector3 velocit = Vector3.Lerp(_adFollowVelocity, Vector3.zero, _adFollowTime / 1f);
			_gObjInfo.DoUpdateDecoration(velocit, deltaTime);
		}
		_gObjInfo.DoUpdate(deltaTime);
		if (_gObjInfo == null || !_gObjInfo.IsRoleLoaded() || _gObjInfo.trailingInfo.listVFXInfo == null)
		{
			return;
		}
		_trPositionTime += deltaTime;
		Vector3 vector = _gObjInfo.role.gObj.transform.localRotation * Vector3.back * _teSpeed * deltaTime;
		foreach (LobbyVFXGObjInfo item in _gObjInfo.trailingInfo.listVFXInfo)
		{
			if (item.gObj != null && item.vfxBase != null && item.vfxBase.RootParticleSystem != null && item.vfxBase.RootParticleSystem.main.customSimulationSpace != null)
			{
				Vector3 translation = vector;
				AvatarTrailingEffect tbATE = _gObjInfo.trailingInfo.tbATE;
				if (tbATE != null && tbATE.SimulationDirection.TryGetValue(item.vfxId, out var value) && value.Count >= 3)
				{
					translation = _gObjInfo.role.gObj.transform.localRotation * new Vector3(value.get_Item(0), value.get_Item(1), value.get_Item(2)) * _teSpeed * deltaTime;
				}
				item.vfxBase.RootParticleSystem.main.customSimulationSpace.Translate(translation, Space.World);
			}
			if (item.vfxBase != null && item.vfxBase.Renderers != null)
			{
				Renderer[] renderers = item.vfxBase.Renderers;
				for (int i = 0; i < renderers.Length; i++)
				{
					if (!(renderers[i] is TrailRenderer trailRenderer))
					{
						continue;
					}
					if (trailRenderer.positionCount == 0)
					{
						trailRenderer.AddPosition(vector);
						continue;
					}
					if (trailRenderer.positionCount < 10)
					{
						Vector3 position = trailRenderer.GetPosition(trailRenderer.positionCount - 1);
						trailRenderer.AddPosition(position + vector);
						continue;
					}
					trailRenderer.GetPositions(_aryTRPosition);
					int j = 0;
					for (int positionCount = trailRenderer.positionCount; j < positionCount; j++)
					{
						if (j < _aryTRPosition.Length)
						{
							Vector3 vector2 = _aryTRPosition[j];
							trailRenderer.SetPosition(j, vector2 += vector);
						}
					}
				}
			}
			if (item.gObj != null && item.parent != null)
			{
				Matrix4x4 worldToLocalMatrix = item.parent.worldToLocalMatrix;
				item.gObj.transform.localPosition = worldToLocalMatrix.MultiplyPoint3x4(item.startWorldPos);
				Quaternion rotation = item.parent.rotation;
				item.gObj.transform.localRotation = Quaternion.Inverse(rotation) * item.startWorldRot;
			}
		}
		if (_trPositionTime > 0.25f)
		{
			_trPositionTime -= 0.25f;
		}
	}

	private void OnScreenSet_Role(XTouchInfo xTouchInfo)
	{
		if (_gObjInfo != null && _gObjInfo.IsRoleLoaded())
		{
			_adFollowTime = 0f;
			_gObjInfo.role.gObj.transform.localEulerAngles += new Vector3(0f, (xTouchInfo.LastScreenPosition.x - xTouchInfo.ScreenPosition.x) * fRoleRotateVelocity, 0f);
		}
	}

	private void OnScreenSet_Role(float factor)
	{
		if (_gObjInfo != null && _gObjInfo.IsRoleLoaded())
		{
			_gObjInfo.role.gObj.transform.localEulerAngles += new Vector3(0f, factor * fRoleRotateVelocity, 0f);
		}
	}

	public void PlayGesture(int animId)
	{
		PlayGesture(_gObjInfo, animId);
	}

	public void PlayGesture(LobbyMemberGObjInfo info, int animId)
	{
		if (info == null || !(info.role.animator != null) || !(LobbyCustomGesture != null))
		{
			return;
		}
		EmotesAnimations emotesAnimations = PbConfigManager.GetTables().TbEmotesAnimations.Get(animId);
		if (emotesAnimations == null)
		{
			return;
		}
		foreach (AnimationClip item in LobbyCustomGesture.listSorceAnimClip)
		{
			if (item == null)
			{
				CSnapLogInstance.Error("[CurtomGesture] LobbyCustomGesture SorceAnim Null");
			}
			else if (item.name == emotesAnimations.LobbyEmotesAnim)
			{
				info.PlayGesture(item);
				break;
			}
		}
	}

	public void CreateModel(int roleId, int skinId, bool isBroken, int weaponSkinId_1, int weaponSkinId_2, FormationCamera tbFC, Action<LobbyMemberGObjInfo> callback = null, WeaponSkinData weaponSkin = null)
	{
		CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopRoleWithWeaponGobjAsync(roleId, new Vector3(tbFC.Position[0], tbFC.Position[1], tbFC.Position[2]), new Vector3(tbFC.Rotation[0], tbFC.Rotation[1], tbFC.Rotation[2]), new Vector3(tbFC.Scale[0], tbFC.Scale[1], tbFC.Scale[2]), skinId, isBroken, weaponSkinId_1, weaponSkinId_2, (LobbyMemberGObjInfo info) =>
		{
			if (weaponSkin != null)
			{
				CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RefreshWeaponSkinVariant(info.weapon_1, weaponSkin);
			}
			callback(info);
		});
	}

	public void GetNewWeaponInfo(int roleId, int skinId)
	{
		isGetNewWeaponSkin = true;
		RefreshWeaponInfo(roleId, skinId, isShowEffect: true, playKillEffect: true);
	}

	public void RefreshWeaponInfo(int roleId, int skinId, bool isShowEffect, bool playKillEffect, Action callback = null)
	{
		ClearAll();
		ControlGoType = 1;
		_weaponSkinId = skinId;
		_showWeaponEffect = isShowEffect;
		_showWeaponStreakKillEffect = playKillEffect;
		this.callback = callback;
		if (isShowEffect && !UIUtils.GetPathTweenComplete())
		{
			UIUtils.SetPathTweenCallBack(_refreshWeaponInfo);
		}
		else
		{
			_refreshWeaponInfo();
		}
	}

	private void _refreshWeaponInfo()
	{
		ClearDoubleTouchMode();
		UpdateWeaponVFX(null);
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_weaponSkinId);
		WeaponSkinsLocation data = PbConfigManager.GetTables().TbWeaponSkinsLocation.Get(_weaponSkinId);
		Vector3 weaponSkinsLocation = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Pos);
		Vector3 weaponSkinsLocation2 = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Rot);
		Vector3 weaponSkinsLocation3 = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Scale);
		_weaponGObjInfo = CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopWeaponGObjInfo(weaponSkin.Id, weaponSkinsLocation, weaponSkinsLocation2, weaponSkinsLocation3, bLoadDual: false, (LobbyWeaponGObjInfo weaponInfo) =>
		{
			_weaponGObjInfo = weaponInfo;
			UpdateWeaponOffsetPointPos();
			if (_weaponGObjInfo.weaponSkinId == _weaponGObjInfo.weaponSkinLoadedId)
			{
				if (_showWeaponEffect && _weaponGObjInfo != null && _weaponGObjInfo.HasTimeLine())
				{
					ShowWeaponEffect();
				}
				else
				{
					Instance.StopWeaponStageEffect();
				}
				isGetNewWeaponSkin = false;
				if (callback != null)
				{
					callback();
				}
			}
		});
	}

	public void ShowWeaponEffect(bool hideUI = true)
	{
		StopEffectTimer();
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_weaponSkinId);
		WeaponSkinsLocation data = PbConfigManager.GetTables().TbWeaponSkinsLocation.Get(_weaponSkinId);
		bool flag = false;
		TableUtils.WeaponSkinsLocationType type = (isGetNewWeaponSkin ? TableUtils.WeaponSkinsLocationType.FifthLocation : TableUtils.WeaponSkinsLocationType.FourthLocation);
		Vector3 weaponSkinsLocation = data.GetWeaponSkinsLocation(type, TableUtils.WeaponSkinsLocationV3Type.Pos);
		_effect3D = CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopWeaponSkinStageEffect(weaponSkin.Id, 0, weaponSkinsLocation);
		if (_effect3D.gObj != null && _weaponGObjInfo != null)
		{
			_effect3D.gObj.transform.localEulerAngles = data.GetWeaponSkinsLocation(type, TableUtils.WeaponSkinsLocationV3Type.Rot);
			Transform transform = _effect3D.gObj.transform.Find("Weapon");
			if (transform != null && _weaponGObjInfo.mainWeapon != null)
			{
				_weaponGObjInfo.mainWeapon.gObj.transform.SetParent(transform);
				_weaponGObjInfo.mainWeapon.gObj.transform.localPosition = Vector3.zero;
				_weaponGObjInfo.mainWeapon.gObj.transform.localEulerAngles = Vector3.zero;
				_weaponGObjInfo.mainWeapon.gObj.transform.localScale = data.GetWeaponSkinsLocation(type, TableUtils.WeaponSkinsLocationV3Type.Scale);
			}
			m_effectAnim = _effect3D.anim;
			m_effectDirector = _effect3D.director;
			flag = true;
		}
		_effect2D = CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopWeaponSkinStageEffect(weaponSkin.Id, 1, Vector3.zero);
		if (_effect2D.gObj != null)
		{
			_effect2D.gObj.transform.SetParent(CSnap.Core.MonoSingleton<UIViewManager>.Instance.UIFrame.transform);
			_effect2D.gObj.transform.localPosition = Vector3.zero;
			_effect2D.gObj.transform.localEulerAngles = Vector3.zero;
			_effect2D.gObj.transform.localScale = Vector3.one;
			m_effectAnim = _effect2D.anim;
			m_effectDirector = _effect2D.director;
			flag = true;
		}
		if (flag)
		{
			Signals.Get<SetRoleSkinUIHide>().Dispatch(hideUI);
			SetRotAndScaleEnable(bValue: false);
			if (m_effectAnim != null || m_effectDirector != null)
			{
				m_effectTimer = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(OnTimerEffectFinish, 0f, -1, 0.03f);
			}
		}
		else
		{
			Instance.StopWeaponStageEffect();
		}
	}

	public void StopWeaponStageEffect()
	{
		StopEffectTimer();
		Signals.Get<SetRoleSkinUIShow>().Dispatch();
		if ((m_effectAnim != null || m_effectDirector != null) && _weaponGObjInfo != null && _weaponGObjInfo.mainWeapon != null)
		{
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleWeaponSkinStageEffect(_effect3D);
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleWeaponSkinStageEffect(_effect2D);
			_weaponGObjInfo.mainWeapon.gObj.transform.SetParent(null);
			WeaponSkinsLocation data = PbConfigManager.GetTables().TbWeaponSkinsLocation.Get(_weaponSkinId);
			Vector3 weaponSkinsLocation = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Pos);
			Vector3 weaponSkinsLocation2 = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Rot);
			Vector3 weaponSkinsLocation3 = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Scale);
			_weaponGObjInfo.mainWeapon.gObj.transform.localPosition = weaponSkinsLocation;
			_weaponGObjInfo.mainWeapon.gObj.transform.localScale = weaponSkinsLocation3;
			_weaponGObjInfo.mainWeapon.gObj.transform.localEulerAngles = weaponSkinsLocation2;
		}
		CheckPlayStreakKillEffect();
	}

	private void CheckPlayStreakKillEffect()
	{
		if (!_showWeaponStreakKillEffect)
		{
			return;
		}
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_weaponSkinId);
		if (weaponSkin == null || !weaponSkin.Property.Contains(30004))
		{
			return;
		}
		int num = weaponSkin.Property.FindIndex((int id) => id == 30004);
		if (num == -1 || weaponSkin.PerformanceList.Count <= num)
		{
			return;
		}
		List<int> list = weaponSkin.PerformanceList.get_Item(num);
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			int key = list.get_Item(num2);
			WeaponSkinsPerformance weaponSkinsPerformance = PbConfigManager.GetTables().TbWeaponSkinsPerformance.Get(key);
			if (weaponSkinsPerformance != null && weaponSkinsPerformance.Type == 5)
			{
				if ((_weaponGObjInfo != null && _weaponGObjInfo.mainWeapon.animator != null) || weaponSkinsPerformance.KillPhases.Count > 0)
				{
					PlayStreakKillEffect(weaponSkinsPerformance);
				}
				break;
			}
		}
	}

	private void PlayStreakKillEffect(WeaponSkinsPerformance performanceCfg)
	{
		List<int> effectList = new List<int>();
		foreach (KeyValuePair<int, Dictionary<int, string>> killPhase in performanceCfg.KillPhases)
		{
			effectList.Add(killPhase.Key);
		}
		int index = 0;
		if (!(performanceCfg.CyclingCD > 0f))
		{
			return;
		}
		StopEffectTimer();
		m_effectTimer = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			if (index < effectList.Count)
			{
				int key = effectList.get_Item(index);
				Instance.UpdateWeaponVFX(performanceCfg.KillPhases.get_Item(key));
				if (_weaponGObjInfo != null)
				{
					_weaponGObjInfo.SetVFXShow(bValue: false);
				}
			}
			Signals.Get<RoleDetailWeaponStreakKillChanged>().Dispatch(index);
			index++;
			if (index >= streakKillPhase)
			{
				index = 0;
			}
		}, 0f, -1, performanceCfg.CyclingCD);
	}

	private void OnTimerEffectFinish()
	{
		if (m_effectAnim != null || m_effectDirector != null)
		{
			if (IsEffectAnimPlaying() || IsEffectDirectorPlaying())
			{
				return;
			}
			StopEffectTimer();
			if (_weaponGObjInfo != null && _weaponGObjInfo.mainWeapon != null)
			{
				_weaponGObjInfo.mainWeapon.gObj.transform.SetParent(null);
				WeaponSkinsLocation data = PbConfigManager.GetTables().TbWeaponSkinsLocation.Get(_weaponSkinId);
				Vector3 weaponSkinsLocation = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Pos);
				Vector3 weaponSkinsLocation2 = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Rot);
				Vector3 weaponSkinsLocation3 = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Scale);
				_weaponStopEffectDoTween = default;
				_weaponStopEffectDoTween.doMove = _weaponGObjInfo.mainWeapon.gObj.transform.DOMove(weaponSkinsLocation, 0.5f);
				_weaponStopEffectDoTween.doScale = _weaponGObjInfo.mainWeapon.gObj.transform.DOScale(weaponSkinsLocation3, 0.5f);
				_weaponStopEffectDoTween.doRotate = _weaponGObjInfo.mainWeapon.gObj.transform.DOLocalRotate(weaponSkinsLocation2, 0.5f);
				m_effectTimer = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(() =>
				{
					Instance.StopWeaponStageEffect();
				}, 0.5f);
			}
		}
		else
		{
			StopEffectTimer();
			Instance.StopWeaponStageEffect();
		}
	}

	private bool IsEffectAnimPlaying()
	{
		if (m_effectAnim != null)
		{
			return m_effectAnim.isPlaying;
		}
		return false;
	}

	private bool IsEffectDirectorPlaying()
	{
		if (m_effectDirector != null)
		{
			if (m_effectDirector.state != PlayState.Playing)
			{
				return Mathf.Approximately((float)m_effectDirector.time, (float)m_effectDirector.duration);
			}
			return true;
		}
		return false;
	}

	private void StopEffectTimer()
	{
		CSnap.Core.MonoSingleton<TimerManager>.Instance.RemoveTimer(m_effectTimer);
		m_effectTimer = 0u;
		SetRotAndScaleEnable(bValue: true);
		ClearWeaponStopEffectDotween();
	}

	private void ClearWeaponStopEffectDotween()
	{
		if (_weaponStopEffectDoTween.doMove != null)
		{
			_weaponStopEffectDoTween.doMove.Kill();
		}
		if (_weaponStopEffectDoTween.doScale != null)
		{
			_weaponStopEffectDoTween.doScale.Kill();
		}
		if (_weaponStopEffectDoTween.doRotate != null)
		{
			_weaponStopEffectDoTween.doRotate.Kill();
		}
	}

	public void SetWeaponOffsetPointType(int locationType)
	{
		_weaponOffsetPointLocationType = (TableUtils.WeaponSkinsLocationType)locationType;
		UpdateWeaponOffsetPointPos();
	}

	private void UpdateWeaponOffsetPointPos()
	{
		if (_weaponSkinId > 0)
		{
			WeaponSkinsLocation weaponSkinsLocation = PbConfigManager.GetTables().TbWeaponSkinsLocation.Get(_weaponSkinId);
			if (weaponSkinsLocation != null)
			{
				Vector3 weaponSkinsLocation2 = weaponSkinsLocation.GetWeaponSkinsLocation(_weaponOffsetPointLocationType, TableUtils.WeaponSkinsLocationV3Type.Pos);
				Vector3 weaponSkinsLocation3 = weaponSkinsLocation.GetWeaponSkinsLocation(_weaponOffsetPointLocationType, TableUtils.WeaponSkinsLocationV3Type.Rot);
				_rotOffsetPoint.transform.localPosition = weaponSkinsLocation2;
				_rotOffsetPoint.transform.localEulerAngles = weaponSkinsLocation3;
			}
		}
	}

	public void RefreshPureWeaponInfo(int roleId, int skinId)
	{
		ControlGoType = 1;
		ClearAll();
		ClearDoubleTouchMode();
		_weaponSkinId = skinId;
		UpdateWeaponVFX(null);
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(skinId);
		WeaponSkinsLocation data = PbConfigManager.GetTables().TbWeaponSkinsLocation.Get(skinId);
		Vector3 weaponSkinsLocation = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Pos);
		Vector3 weaponSkinsLocation2 = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Rot);
		Vector3 weaponSkinsLocation3 = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Scale);
		_weaponGObjInfo = CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopPureWeaponGobjInfo(weaponSkin.Id, weaponSkinsLocation, weaponSkinsLocation2, weaponSkinsLocation3, bLoadDual: false);
		UpdateWeaponOffsetPointPos();
	}

	public void RefreshWeaponVariantInfo(WeaponVariantData data)
	{
		if (data == null)
		{
			return;
		}
		WeaponSkinVariant tbVariant = data.tbVariant;
		if (tbVariant.Type == 0)
		{
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RefreshWeaponSkinVariant(tbVariant.Subarea.ToArray(), tbVariant.VariantPlan.ToArray(), _weaponGObjInfo, data.weaponId);
		}
		else if (tbVariant.Type == 1)
		{
			if (!data.bUnlock)
			{
				ModelSkin model = ModelFacade4All.GetModel<ModelSkin>();
				List<WeaponVariantData> list = new List<WeaponVariantData>();
				model.GetSkinVariantList(_weaponSkinId, ref list);
				data = list.get_Item(0);
			}
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RefreshWeaponSkinVariant(tbVariant.Subarea.ToArray(), data.variantPlan.ToArray(), _weaponGObjInfo, data.weaponId);
		}
	}

	public void UpdateWeaponPos(int locationType)
	{
		_weaponLocationType = (TableUtils.WeaponSkinsLocationType)locationType;
		if (_weaponGObjInfo != null && _weaponGObjInfo.mainWeapon != null)
		{
			WeaponSkinsLocation data = PbConfigManager.GetTables().TbWeaponSkinsLocation.Get(_weaponSkinId);
			Vector3 weaponSkinsLocation = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Pos);
			Vector3 weaponSkinsLocation2 = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Rot);
			Vector3 weaponSkinsLocation3 = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Scale);
			_weaponGObjInfo.mainWeapon.gObj.transform.localPosition = weaponSkinsLocation;
			_weaponGObjInfo.mainWeapon.gObj.transform.localEulerAngles = weaponSkinsLocation2;
			_weaponGObjInfo.mainWeapon.gObj.transform.localScale = weaponSkinsLocation3;
			_weaponGObjInfo.InitTransform(weaponSkinsLocation, weaponSkinsLocation2, weaponSkinsLocation3);
		}
	}

	public void WeaponVFXPlay()
	{
		if (lobbyVFXGObjInfo.Count != 0)
		{
			for (int i = 0; i < lobbyVFXGObjInfo.Count; i++)
			{
				lobbyVFXGObjInfo.get_Item(i).gObj.GetComponent<VFXBase>().ReplayVFX();
			}
		}
	}

	public void UpdateWeaponVFX(Dictionary<int, string> vfxList, bool showNormalVfx = true)
	{
		ClearVFXObj();
		if (vfxList == null || vfxList.Count == 0)
		{
			return;
		}
		if (_weaponGObjInfo != null)
		{
			_weaponGObjInfo.SetVFXShow(showNormalVfx);
		}
		foreach (KeyValuePair<int, string> vfx in vfxList)
		{
			if (vfx.Key == 0)
			{
				break;
			}
			LobbyWeaponGObjInfo weaponGObjInfo = _weaponGObjInfo;
			if (weaponGObjInfo.mainWeapon.socketMap.m_SocketMap.Count != 0 && weaponGObjInfo.mainWeapon.socketMap.m_SocketMap.ContainsKey(vfx.Value))
			{
				Transform parent = ((Dictionary<string, Transform>)weaponGObjInfo.mainWeapon.socketMap.m_SocketMap).get_Item(vfx.Value);
				LobbyVFXGObjInfo item = CSnap.Core.MonoSingleton<LobbyFactory>.Instance.PopVFXGObj(vfx.Key);
				item.gObj.transform.SetParent(parent);
				item.gObj.transform.localPosition = Vector3.zero;
				item.gObj.transform.localEulerAngles = Vector3.zero;
				item.gObj.transform.localScale = Vector3.one;
				lobbyVFXGObjInfo.Add(item);
			}
		}
	}

	private void ClearVFXObj()
	{
		if (_weaponGObjInfo != null)
		{
			_weaponGObjInfo.SetVFXShow(bValue: true);
		}
		for (int i = 0; i < lobbyVFXGObjInfo.Count; i++)
		{
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleVFXGObj(lobbyVFXGObjInfo.get_Item(i));
		}
		lobbyVFXGObjInfo.Clear();
		UpdateWeaponStreakKillAnim(0);
	}

	private void UpdateWeaponStreakKillAnim(int streakState)
	{
		int value = streakState * 2;
		if (_weaponGObjInfo != null && !(_weaponGObjInfo.mainWeapon.animator == null))
		{
			_weaponGObjInfo.mainWeapon.animator?.SetInteger(WeaponAnimationConst.KillStreakCount, value);
		}
	}

	public void DoWeaponGObjTransform(Vector3 pos)
	{
		if (WeaponGObjInfo.mainWeapon != null)
		{
			WeaponGObjInfo.mainWeapon.gObj.transform.localPosition = pos;
		}
	}

	public void DoWeaponGObjTransform(Vector3 pos, Vector3 rot)
	{
		if (WeaponGObjInfo.mainWeapon != null)
		{
			WeaponGObjInfo.mainWeapon.gObj.transform.localPosition = pos;
			WeaponGObjInfo.mainWeapon.gObj.transform.localEulerAngles = rot;
		}
	}

	public void DoWeaponGObjTransform(Vector3 pos, Vector3 rot, Vector3 scale)
	{
		if (WeaponGObjInfo.mainWeapon != null)
		{
			WeaponGObjInfo.mainWeapon.gObj.transform.localPosition = pos;
			WeaponGObjInfo.mainWeapon.gObj.transform.localEulerAngles = rot;
			WeaponGObjInfo.mainWeapon.gObj.transform.localScale = scale;
		}
	}

	public void ClearWeapon()
	{
		_showWeaponEffect = false;
		_showWeaponStreakKillEffect = false;
		callback = null;
		StopWeaponStageEffect();
		ClearVFXObj();
		CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleWeaponSkinStageEffect(_effect3D);
		CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleWeaponSkinStageEffect(_effect2D);
		CSnap.Core.MonoSingleton<LobbyFactory>.Instance.RecycleWeaponGobj(_weaponGObjInfo);
		_weaponGObjInfo = null;
		_effect3D = default;
		_effect2D = default;
		if (m_effectTimer != 0)
		{
			StopEffectTimer();
		}
		_weaponSkinId = 0;
	}

	private void OnScreenSet_Weapon(float factor)
	{
		if ((ControlGoType == 1 || ControlGoType == 2) && _rotOffsetPoint != null && _weaponGObjInfo.mainWeapon != null)
		{
			_weaponGObjInfo.mainWeapon.gObj.transform.RotateAround(_rotOffsetPoint.transform.position, Vector3.up, factor);
		}
	}

	private void OnScreenSet_Weapon(XTouchInfo xTouchInfo)
	{
		if ((ControlGoType == 1 || ControlGoType == 2) && _rotOffsetPoint != null && _weaponGObjInfo != null && _weaponGObjInfo.mainWeapon != null)
		{
			isRotating = true;
			_weaponGObjInfo.mainWeapon.gObj.transform.RotateAround(_rotOffsetPoint.transform.position, Vector3.up, -360f / (float)Screen.width * (xTouchInfo.ScreenPosition.x - xTouchInfo.LastScreenPosition.x));
		}
	}

	private void OnScreenUp_Weapon(XTouchInfo xTouchInfo)
	{
		if ((ControlGoType != 1 && ControlGoType != 2) || !(_rotOffsetPoint != null) || _weaponGObjInfo == null || _weaponGObjInfo.mainWeapon == null || !isRotating)
		{
			return;
		}
		WeaponSkinsLocation data = PbConfigManager.GetTables().TbWeaponSkinsLocation.Get(_weaponSkinId);
		Vector3 rot = data.GetWeaponSkinsLocation(_weaponLocationType, TableUtils.WeaponSkinsLocationV3Type.Rot);
		isRotating = false;
		if (System.Math.Abs(_weaponGObjInfo.mainWeapon.gObj.transform.localEulerAngles.y - rot.y) < 0.1f)
		{
			return;
		}
		float targetAngle = rot.y;
		float startAngle = _weaponGObjInfo.mainWeapon.gObj.transform.localEulerAngles.y;
		float currentAngle = startAngle;
		float elapsedTime = 0f;
		float totalTime = 0.28f;
		DestroyRotTimer();
		_rotTimer = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			if (elapsedTime >= totalTime || System.Math.Abs(_weaponGObjInfo.mainWeapon.gObj.transform.localEulerAngles.y - rot.y) < 0.1f)
			{
				DestroyRotTimer();
			}
			elapsedTime += Time.deltaTime;
			float t = Mathf.Clamp01(elapsedTime / totalTime);
			float t2 = Mathf.SmoothStep(0f, 1f, t);
			currentAngle = Mathf.LerpAngle(startAngle, targetAngle, t2);
			_weaponGObjInfo.mainWeapon.gObj.transform.RotateAround(_rotOffsetPoint.transform.position, Vector3.up, currentAngle - _weaponGObjInfo.mainWeapon.gObj.transform.localEulerAngles.y);
		}, 0f, -1);
	}
}
