using System;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Cinemachine;
using Cysharp.Text;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.BlackMask;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

public abstract class PagePhotograph : Page, ICheckable
{
	public class Const
	{
		public const string ACTIVE_MAIN = "main";

		public const string ACTIVE_GO_WHITE_CUT = "goWhiteCut";

		public const string ACTIVE_PHOTO = "photo";

		public const string ACTIVE_PLAYER_INFO = "playerInfo";

		public const string TXT_PLAYER_ID = "playerId";

		public const string TXT_PLAYER_NAME = "playerName";

		public const string TXT_IN_RANGE_TIP = "txt_inRangeTip";

		public const string TXT_OUT_RANGE_TIP = "txt_outRangeTip";

		public const string ACTIVE_DIM = "dim";

		public const string FLOAT_ANGLE = "angle";

		public const string ACTIVE_TARGET_SEARCH_TIP_NODE = "targetSearchTipNode";

		public const string ACTIVE_TARGET_ANI = "targetAniActive";

		public const string ACTIVE_JOYSTICK_CAMERA = "joystickCamera";

		public const string TOGGLE_ON_SEARCH = "searchActive";

		public const string MODULE_COMMON_TIP = "moduleCommonTop";

		public const string TXT_MUL = "txt_mul";

		public const string TXT_FOCAL = "txt_focal";

		public const string ACTIVE_TXT_FOCAL_ACTIVE = "txt_focal_active";

		public const string TXT_TITLE = "txt_title";

		public const string ACTIVE_TXT_LEFT_MM = "txt_left_mm";

		public const string ACTIVE_TXT_MID_MM = "txt_mid_mm";

		public const string ACTIVE_TXT_RIGHT_MM = "txt_right_mm";

		public const string RECT_MODULE_COMMON_TIP = "rect_moduleCommonTop";

		public const string RECT_MAIN = "main";

		public const string JOYSTICK_CAMERA = "joystickCamera";

		public const string SLIDER_FOV = "sliderFov";

		public const string RECT_IMG_BLUR = "img_blur_trans";

		public const string RECT_IMG_1_LITTLE = "img_1_little";

		public const string RECT_IMG_2_BIG = "img_2_big";

		public const string RECT_TXT_MUL = "txt_mul";

		public const string RECT_TXT_LEFT = "txt_left";

		public const string RECT_TXT_MID = "txt_mid";

		public const string RECT_TXT_RIGHT = "txt_right";

		public const string ON_CLICK_SCREEN_CAPTURE = "onClick_screenCapture";

		public const string ON_CLICK_CLOSE_PHOTO = "onClick_closePhoto";

		public const string ON_CLICK_SAVE_PHOTO = "onClick_savePhoto";

		public const string ON_CLICK_PRE_BTN = "onClick_preBtn";

		public const string ON_CLICK_NEXT_BTN = "onClick_nextBtn";

		public const string ON_VALUE_CHANGED_SLIDER = "onValuedChanged_slider";

		public const string ON_BEGIN_DRAG_SLIDER = "onBeginDrag_slider";

		public const string ON_END_DRAG_SLIDER = "onEndDrag_slider";
	}

	public const int FIGHT_PROHIBIT_PHOTOGRAPH_ID = 1009;

	public const int PHOTO_EXPLORE_SPAWNER_ID = 30127;

	public const string CAMERA_JOYSTICK_TIMER = "cameraJoystickTimer";

	protected ModuleCommonTop m_ModuleCommonTop;

	private RectTransform m_RectCommonTop;

	private TimerComponent m_Timer;

	private bool m_ShowPlayerInfo = true;

	protected Vector3 m_TargetPos;

	protected float m_MaxOffset;

	protected float m_FovRange;

	protected float m_Angle;

	private Vector3 m_XNormalized;

	private Vector3 m_YNormalized;

	private Vector3 m_ZNormalized;

	private float m_CameraRotateSpeed = 3f;

	private float m_CameraMoveSpeed = 0.1f;

	private CinemachineVirtualCamera m_VirtualCamera;

	private CinemachineVirtualCamera m_PhotographCamera;

	private Vector3 m_OriPos;

	private Vector3 m_OriForward;

	private float m_OriFov;

	private float m_XOffset;

	private float m_YOffset;

	private bool m_IsSliderDragging;

	private bool m_IsTouchMain;

	private string m_KeyTitle;

	private RectTransform m_MainRectTrans;

	private RectTransform m_LeftTxtRectTrans;

	private RectTransform m_MidTxtRectTrans;

	private RectTransform m_RightTxtRectTrans;

	private RectTransform m_MulTxtRectTrans;

	private RectTransform m_BlurImgRectTrans;

	private RectTransform m_Img1LittleRectTrans;

	private RectTransform m_Img2BigRectTrans;

	private LJoystick m_JoystickCamera;

	private LSlider m_SliderFov;

	private bool m_IsL2Pressed;

	private bool m_IsR2Pressed;

	private Vector2 m_GamepadRStick;

	private Vector2 m_GamepadLStick;

	private bool m_GamepadLStickActive;

	private const string GAMEPAD_TIMER = "gamepadInputTimer";

	private const float GAMEPAD_ZOOM_SPEED = 0.6f;

	private const float GAMEPAD_ROTATE_SPEED = 15f;

	public virtual string pageName => name;

	protected virtual int m_ViewIndex { get; }

	protected float OriginalFov => m_OriFov;

	protected Camera MainCamera => CameraManager.mainCamera;

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		SetUpBind();
		m_CameraRotateSpeed = 3f;
		m_CameraMoveSpeed = 0.1f;
		m_ShowPlayerInfo = true;
		bind.SetString("playerId", AzurWorld.playerMgr.myPlayerId.ToString());
		bind.SetString("playerName", AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName);
		LuaShitManager.ShortCutManager.DoAction("registerPageMainShortCut");
		CameraManager.ActivateTactics(ECameraType.Photo);
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.StopIdleBehavior(isOn: true);
		if (options is PagePhotographOption pagePhotographOption)
		{
			m_KeyTitle = pagePhotographOption.keyTitle;
			m_TargetPos = pagePhotographOption.targetPos;
			if (pagePhotographOption.cameraRotateSpeed > 0f)
			{
				m_CameraRotateSpeed = pagePhotographOption.cameraRotateSpeed;
			}
			if (pagePhotographOption.cameraMoveSpeed > 0f)
			{
				m_CameraMoveSpeed = pagePhotographOption.cameraMoveSpeed;
			}
		}
		UpdateCameraPos();
		BindScreenTouch();
		AzurWorld.HomeMgr.LockAllEffect(isLock: true);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		string value = TDWordsTable.GetValue(m_KeyTitle ?? "notice_pageBigMap_02");
		luaTable.Set("name", value);
		luaTable.Set("helpBtnBool", value: false);
		luaTable.Set("mainBtnBool", value: false);
		luaTable.Set<string, Action>("closeCurPage", OnCommonTopCloseBtnClick);
		luaTable.Set<string, Action>("helpBtn", OnCommonTopHelpBtnClick);
		luaTable.Set<string, Action>("mainBtn", OnCommonTopMainBtnClick);
		m_ModuleCommonTop.InitModule(luaTable);
		luaTable.Dispose();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnEnterPhotograph);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		InputManager.AddSingleAxisListener(InputManager.EInputSingleAxisType.EMainMouseScroll, OnMouseScrollWheelValueChanged);
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
		m_RectCommonTop = bind.GetComponent<RectTransform>("rect_moduleCommonTop");
		m_ModuleCommonTop = AddModule<ModuleCommonTop, GameObject>(this, m_RectCommonTop.gameObject);
		m_MainRectTrans = bind.GetComponent<RectTransform>("main");
		m_LeftTxtRectTrans = bind.GetComponent<RectTransform>("txt_left");
		m_MidTxtRectTrans = bind.GetComponent<RectTransform>("txt_mid");
		m_RightTxtRectTrans = bind.GetComponent<RectTransform>("txt_right");
		m_MulTxtRectTrans = bind.GetComponent<RectTransform>("txt_mul");
		m_BlurImgRectTrans = bind.GetComponent<RectTransform>("img_blur_trans");
		m_Img1LittleRectTrans = bind.GetComponent<RectTransform>("img_1_little");
		m_Img2BigRectTrans = bind.GetComponent<RectTransform>("img_2_big");
		m_JoystickCamera = bind.GetComponent<LJoystick>("joystickCamera");
		m_SliderFov = bind.GetComponent<LSlider>("sliderFov");
	}

	public override void Destroy()
	{
		base.Destroy();
		m_Timer = null;
		m_ModuleCommonTop = null;
		m_RectCommonTop = null;
		m_MainRectTrans = null;
		m_LeftTxtRectTrans = null;
		m_MidTxtRectTrans = null;
		m_RightTxtRectTrans = null;
		m_MulTxtRectTrans = null;
		m_BlurImgRectTrans = null;
		m_Img1LittleRectTrans = null;
		m_Img2BigRectTrans = null;
		m_JoystickCamera = null;
		m_SliderFov = null;
	}

	public bool Check(UIOptions args)
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			WorldAdapter.ShowFlyMsg(LuaShitManager.BattleDataManager.DoFunc<ulong, string>("getBattleBlockTips", 1009uL));
			return false;
		}
		if (!(args is PagePhotographPointOption))
		{
			BlackMaskManager.Instance.Play(BlackMaskHelper.CreateWorldAdapterPro(0f, 0f, 0.9f, forbidInput: true, pauseTime: true, completeClose: true, ELuaBlackMaskType.FadeOut));
		}
		return true;
	}

	public override void OnClose()
	{
		UnregisterGamepadInput();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnExitPhotograph);
		UnbindCameraJoystick();
		if (m_Timer.FindTimer("cameraJoystickTimer"))
		{
			m_Timer.RemoveTimer("cameraJoystickTimer");
		}
		DisableCurVirCam();
		m_VirtualCamera = null;
		m_PhotographCamera = null;
		AzurWorld.HomeMgr.LockAllEffect(isLock: false);
		UnBindScreenTouch();
		CameraManager.DeactivateTactics(ECameraType.Photo);
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.StopIdleBehavior(isOn: false);
		InputManager.RemoveSingleAxisListener(InputManager.EInputSingleAxisType.EMainMouseScroll, OnMouseScrollWheelValueChanged);
		m_TargetPos = Vector3.zero;
		m_Angle = 0f;
		m_IsSliderDragging = false;
		m_IsTouchMain = false;
		m_KeyTitle = null;
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		m_ModuleCommonTop.ShowAnimation();
		BindCameraJoystick();
		RegisterGamepadInput();
	}

	public override void OnHide()
	{
		UnregisterGamepadInput();
		base.OnHide();
	}

	private void SetUpBind()
	{
		bind.SetBool("main", val: true);
		bind.SetBool("goWhiteCut", val: false);
		bind.SetBool("photo", val: false);
		bind.SetBool("playerInfo", val: true);
		bind.SetString("playerId", string.Empty);
		bind.SetString("playerName", string.Empty);
		bind.SetString("txt_inRangeTip", string.Empty);
		bind.SetString("txt_outRangeTip", string.Empty);
		bind.SetBool("dim", val: false);
		bind.SetFloat("angle", 0f);
		bind.SetBool("targetSearchTipNode", val: false);
		bind.SetBool("joystickCamera", val: true);
		bind.SetBool("targetAniActive", val: false);
		bind.SetBool("searchActive", val: false);
		bind.SetString("txt_mul", "1x");
		bind.SetString("txt_focal", "26mm");
		bind.SetBool("txt_focal_active", val: false);
		bind.SetString("txt_title", TDWordsTable.GetValue("residual_code_pagephotograph_01"));
		bind.SetBool("txt_left_mm", val: true);
		bind.SetBool("txt_mid_mm", val: true);
		bind.SetBool("txt_right_mm", val: true);
		bind.SetAction("onClick_screenCapture", OnScreenCaptureClick);
		bind.SetAction("onClick_closePhoto", OnClosePhotoClick);
		bind.SetAction("onClick_savePhoto", OnSavePhotoClick);
		bind.SetAction("onClick_preBtn", OnPreBtnClick);
		bind.SetAction("onClick_nextBtn", OnNextBtnClick);
		bind.SetActionFloat("onValuedChanged_slider", OnSliderValuedChanged);
		bind.SetAction("onBeginDrag_slider", OnSliderBeginDrag);
		bind.SetAction("onEndDrag_slider", OnSliderEndDrag);
		m_MainRectTrans = bind.GetComponent<RectTransform>("main");
	}

	protected virtual void OnScreenCaptureClick()
	{
	}

	protected virtual void OnClosePhotoClick()
	{
	}

	protected virtual void OnSavePhotoClick()
	{
	}

	protected virtual void OnPreBtnClick()
	{
		SetPreCameraPos();
	}

	protected virtual void OnNextBtnClick()
	{
		SetNextCameraPos();
	}

	protected virtual void OnSliderValuedChanged(float value)
	{
		_ = m_IsSliderDragging;
		LensSettings lens = m_VirtualCamera.m_Lens;
		float num = ReverseScrollValue(CalculateScrollValue(m_SliderFov.value));
		lens.FieldOfView = Mathf.Max(0.1f, m_FovRange * (0.5f - num) * 2f + m_OriFov);
		m_VirtualCamera.m_Lens = lens;
		Quaternion localRotation = CalculateCoronaRotation(num);
		m_BlurImgRectTrans.localRotation = localRotation;
		string val = ZString.Concat(CalculateMulNum(num), 'x');
		bind.SetString("txt_mul", val);
		string val2 = ZString.Concat(CalculateFocalNum(num), "mm");
		bind.SetString("txt_focal", val2);
		CalculateNumsScale();
		RotateGear(num);
	}

	protected virtual void OnSliderBeginDrag()
	{
		m_IsSliderDragging = true;
	}

	protected virtual void OnSliderEndDrag()
	{
		m_IsSliderDragging = false;
	}

	protected virtual void OnCommonTopCloseBtnClick()
	{
		UIManager.Close(pageName);
	}

	protected virtual void OnCommonTopHelpBtnClick()
	{
	}

	protected virtual void OnCommonTopMainBtnClick()
	{
		UIManager.BackToRoot();
	}

	protected virtual void UpdateCameraPos()
	{
		m_VirtualCamera = null;
		Transform camTargetTrans = GetCamTargetTrans();
		if ((bool)camTargetTrans)
		{
			m_OriForward = camTargetTrans.forward;
			m_OriPos = camTargetTrans.position;
			m_VirtualCamera = camTargetTrans.GetComponent<CinemachineVirtualCamera>();
			m_OriFov = m_VirtualCamera.m_Lens.FieldOfView;
			m_ZNormalized = new Vector3(m_OriForward.x, 0f, m_OriForward.z).normalized;
			m_XNormalized = Vector3.Cross(m_ZNormalized, Vector3.up);
			if (m_XNormalized == Vector3.zero)
			{
				m_XNormalized = Vector3.Cross(m_ZNormalized, Vector3.right);
			}
			m_XNormalized = m_XNormalized.normalized;
			m_YNormalized = Vector3.Cross(m_XNormalized, m_ZNormalized).normalized;
			m_XOffset = 0f;
			m_YOffset = 0f;
		}
		m_PhotographCamera = CameraManager.GetTactics(ECameraType.Photo)?.GetVirtualCamera();
		if ((bool)m_VirtualCamera)
		{
			m_VirtualCamera.enabled = true;
			CopyVirtualCamera(m_VirtualCamera, m_PhotographCamera);
		}
	}

	protected abstract Transform GetCamTargetTrans();

	protected virtual void SetPreCameraPos()
	{
		if (OnSetPreCameraPos())
		{
			UpdateViewText();
			UpdateCameraPos();
		}
	}

	protected virtual void SetNextCameraPos()
	{
		if (OnSetNextCameraPos())
		{
			UpdateViewText();
			UpdateCameraPos();
		}
	}

	protected abstract bool OnSetPreCameraPos();

	protected abstract bool OnSetNextCameraPos();

	protected virtual void DisableCurVirCam()
	{
		if ((bool)m_VirtualCamera)
		{
			m_VirtualCamera.enabled = false;
			m_VirtualCamera.transform.position = m_OriPos;
			m_VirtualCamera.transform.forward = m_OriForward;
			LensSettings lens = m_VirtualCamera.m_Lens;
			lens.FieldOfView = m_OriFov;
			m_VirtualCamera.m_Lens = lens;
			m_SliderFov.value = 0.5f;
		}
		m_XNormalized = Vector3.zero;
		m_YNormalized = Vector3.zero;
		m_ZNormalized = Vector3.zero;
		m_OriForward = Vector3.zero;
		m_OriPos = Vector3.zero;
		m_OriFov = 0f;
		m_FovRange = 0f;
		m_MaxOffset = 0f;
		m_XOffset = 0f;
		m_YOffset = 0f;
	}

	private void CopyVirtualCamera(CinemachineVirtualCamera source, CinemachineVirtualCamera target)
	{
		target.transform.position = source.transform.position;
		target.m_Lens = source.m_Lens;
		float x = source.transform.localEulerAngles.x;
		float y = source.transform.localEulerAngles.y;
		target.GetCinemachineComponent(CinemachineCore.Stage.Body);
		CinemachinePOV cinemachineComponent = target.GetCinemachineComponent<CinemachinePOV>();
		if ((bool)cinemachineComponent)
		{
			AxisState verticalAxis = cinemachineComponent.m_VerticalAxis;
			verticalAxis.m_MinValue = x - 10f;
			verticalAxis.m_MaxValue = x + 10f;
			verticalAxis.Value = x;
			cinemachineComponent.m_VerticalAxis = verticalAxis;
			AxisState horizontalAxis = cinemachineComponent.m_HorizontalAxis;
			horizontalAxis.m_MinValue = y - 10f;
			horizontalAxis.m_MaxValue = y + 10f;
			horizontalAxis.Value = y;
			cinemachineComponent.m_HorizontalAxis = horizontalAxis;
		}
	}

	protected virtual void UpdateViewText()
	{
		TDWordsTable.GetData("");
		string text = null;
		int num = m_ViewIndex + 1;
		text = ((num < 10) ? StringTool.Format(TDWordsTable.GetValue("ui_take_photo_1"), string.Concat(0, num)) : StringTool.Format(TDWordsTable.GetValue("ui_take_photo_1"), num));
		if (!string.IsNullOrEmpty(text))
		{
			bind.SetString("txt_title", text);
		}
	}

	private void MoveCamera(float x, float y)
	{
		if ((bool)m_VirtualCamera)
		{
			m_XOffset += x;
			m_YOffset += y;
			m_XOffset = Mathf.Clamp(m_XOffset, 0f - m_MaxOffset, m_MaxOffset);
			m_YOffset = Mathf.Clamp(m_YOffset, 0f - m_MaxOffset, m_MaxOffset);
			m_VirtualCamera.transform.position = m_OriPos + m_XOffset * m_XNormalized + m_YOffset * m_YNormalized;
		}
	}

	private float ReverseScrollValue(float value)
	{
		return 1f - value;
	}

	protected float GetCurrentCameraFov()
	{
		if (m_SliderFov == null)
		{
			return m_OriFov;
		}
		float num = ReverseScrollValue(CalculateScrollValue(m_SliderFov.value));
		return Mathf.Max(0.1f, m_FovRange * (0.5f - num) * 2f + m_OriFov);
	}

	private float CalculateScrollValue(float value, float k = 2f, float m = 2f)
	{
		value = Mathf.Clamp01(value);
		if ((double)value <= 0.5)
		{
			return 2f * Mathf.Pow(value, k);
		}
		return 1f - 2f * Mathf.Pow(1f - value, m);
	}

	private Quaternion CalculateCoronaRotation(float value)
	{
		float num = 90f;
		float num2 = 0f;
		value = Mathf.Clamp01(value);
		num2 = ((!(value <= 0.5f)) ? ((value - 0.5f) * 173.4f) : (value * 111.4f - 55.7f));
		return Quaternion.Euler(0f, 0f, num2 + num);
	}

	private float CalculateMulNum(float value)
	{
		float num = 1f;
		value = Mathf.Clamp01(value);
		num = ((!(value <= 0.5f)) ? ((value - 0.5f) * 4f + 1f) : (value * 1f + 0.5f));
		return Mathf.Floor(num * 10f + 0.5f) / 10f;
	}

	private float CalculateFocalNum(float value)
	{
		float num = 26f;
		value = Mathf.Clamp01(value);
		num = ((!((double)value <= 0.5)) ? ((value - 0.5f) * 102f + 26f) : (value * 26f + 13f));
		return Mathf.Floor(num + 0.5f);
	}

	private void CalculateNumsScale()
	{
		Vector3 position = m_MulTxtRectTrans.position;
		Vector3 position2 = m_LeftTxtRectTrans.position;
		Vector3 position3 = m_MidTxtRectTrans.position;
		Vector3 position4 = m_RightTxtRectTrans.position;
		float num = Vector3.Distance(position, position2);
		if (num <= 1f)
		{
			Vector3 localScale = new Vector3(num, num, 1f);
			m_LeftTxtRectTrans.localScale = localScale;
			if (num <= 0.45f)
			{
				bind.SetBool("txt_focal_active", val: true);
				bind.SetBool("txt_left_mm", val: false);
				m_LeftTxtRectTrans.localScale = Vector3.zero;
			}
			else
			{
				bind.SetBool("txt_focal_active", val: false);
				bind.SetBool("txt_left_mm", val: true);
			}
		}
		else
		{
			bind.SetBool("txt_left_mm", val: true);
			m_LeftTxtRectTrans.localScale = Vector3.one;
		}
		num = Vector3.Distance(position, position3);
		if (num <= 1f)
		{
			Vector3 localScale2 = new Vector3(num, num, 1f);
			m_MidTxtRectTrans.localScale = localScale2;
			if (num <= 0.45f)
			{
				bind.SetBool("txt_focal_active", val: true);
				bind.SetBool("txt_mid_mm", val: false);
				m_MidTxtRectTrans.localScale = Vector3.zero;
			}
			else
			{
				bind.SetBool("txt_focal_active", val: false);
				bind.SetBool("txt_mid_mm", val: true);
			}
		}
		else
		{
			bind.SetBool("txt_mid_mm", val: true);
			m_MidTxtRectTrans.localScale = Vector3.one;
		}
		num = Vector3.Distance(position, position4);
		if (num <= 1f)
		{
			Vector3 localScale3 = new Vector3(num, num, 1f);
			m_RightTxtRectTrans.localScale = localScale3;
			if (num <= 0.65f)
			{
				bind.SetBool("txt_focal_active", val: true);
				bind.SetBool("txt_right_mm", val: false);
				m_RightTxtRectTrans.localScale = Vector3.zero;
			}
			else
			{
				bind.SetBool("txt_focal_active", val: false);
				bind.SetBool("txt_right_mm", val: true);
			}
		}
		else
		{
			bind.SetBool("txt_right_mm", val: true);
			m_RightTxtRectTrans.localScale = Vector3.one;
		}
	}

	private void RotateGear(float value)
	{
		float num = 0f;
		float num2 = 16f;
		float num3 = 24f;
		float num4 = 0f;
		value = Mathf.Clamp01(value);
		num4 = ((!(value <= 0.5f)) ? ((0.5f - value) / 0.5f * -720f) : ((value - 0.5f) / 0.5f * 720f));
		Quaternion localRotation = Quaternion.Euler(0f, 0f, num4 + num);
		Quaternion localRotation2 = Quaternion.Euler(0f, 0f, (0f - num4) * num2 / num3 + num);
		m_Img1LittleRectTrans.localRotation = localRotation2;
		m_Img2BigRectTrans.localRotation = localRotation;
	}

	private void BindScreenTouch()
	{
		ScreenTouch.OnUI_DragStart += OnTouchDragStart;
		ScreenTouch.OnUI_Drag += OnTouchDrag;
		ScreenTouch.OnUI_DragEnd += OnTouchDragEnd;
	}

	private void UnBindScreenTouch()
	{
		ScreenTouch.OnUI_DragStart -= OnTouchDragStart;
		ScreenTouch.OnUI_Drag -= OnTouchDrag;
		ScreenTouch.OnUI_DragEnd -= OnTouchDragEnd;
	}

	private void OnTouchDragStart(Gesture gesture)
	{
		m_IsTouchMain = gesture.go == m_MainRectTrans.gameObject;
	}

	private void OnTouchDrag(Gesture gesture)
	{
		if (m_IsTouchMain && (bool)m_VirtualCamera)
		{
			Vector3 forward = m_VirtualCamera.transform.forward;
			Vector3 eulerAngles = m_VirtualCamera.transform.eulerAngles;
			m_VirtualCamera.transform.eulerAngles = new Vector3(eulerAngles.x - 360f * m_CameraRotateSpeed * gesture.deltaTime * (gesture.deltaPosition.y / (float)Screen.height), eulerAngles.y + 360f * m_CameraRotateSpeed * gesture.deltaTime * (gesture.deltaPosition.x / (float)Screen.width), 0f);
			if (Vector3.Angle(m_OriForward, m_VirtualCamera.transform.forward) > m_Angle)
			{
				m_VirtualCamera.transform.forward = forward;
			}
		}
	}

	private void OnTouchDragEnd(Gesture gesture)
	{
		m_IsTouchMain = false;
	}

	private void OnMouseScrollWheelValueChanged(float dv)
	{
		m_SliderFov.value -= dv / 2400f;
	}

	private void BindCameraJoystick()
	{
		m_JoystickCamera.onPointerDownHandler = OnCameraJoystickDragStart;
		m_JoystickCamera.onPointerUpHandler = OnCameraJoystickDragEnd;
	}

	private void UnbindCameraJoystick()
	{
		m_JoystickCamera.onPointerDownHandler = null;
		m_JoystickCamera.onPointerUpHandler = null;
	}

	private void OnCameraJoystickDragStart()
	{
		if (!m_Timer.FindTimer("cameraJoystickTimer"))
		{
			m_Timer.AddTimer("cameraJoystickTimer", OnCameraJoystickTimer);
		}
		else
		{
			m_Timer.ResumeTimer("cameraJoystickTimer");
		}
	}

	private void OnCameraJoystickTimer(float deltaTime)
	{
		MoveCamera((0f - m_JoystickCamera.Horizontal) * m_CameraMoveSpeed, m_JoystickCamera.Vertical * m_CameraMoveSpeed);
	}

	private void OnCameraJoystickDragEnd(bool _)
	{
		if (m_Timer.FindTimer("cameraJoystickTimer"))
		{
			m_Timer.PauseTimer("cameraJoystickTimer");
		}
	}

	private void RegisterGamepadInput()
	{
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L2_Down, OnGamepadL2Down);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L2_Up, OnGamepadL2Up);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R2_Down, OnGamepadR2Down);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R2_Up, OnGamepadR2Up);
		InputManager.AddAxisListener(InputManager.EInputAxisType.ECommonRStickMove, OnGamepadRStick);
		InputManager.AddAxisListener(InputManager.EInputAxisType.ECommonLStickMove, OnGamepadLStick);
		if (!m_Timer.FindTimer("gamepadInputTimer"))
		{
			m_Timer.AddTimer("gamepadInputTimer", OnGamepadTimer);
		}
	}

	private void UnregisterGamepadInput()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L2_Down, OnGamepadL2Down);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L2_Up, OnGamepadL2Up);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R2_Down, OnGamepadR2Down);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R2_Up, OnGamepadR2Up);
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.ECommonRStickMove, OnGamepadRStick);
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.ECommonLStickMove, OnGamepadLStick);
		if (m_Timer.FindTimer("gamepadInputTimer"))
		{
			m_Timer.RemoveTimer("gamepadInputTimer");
		}
		m_IsL2Pressed = false;
		m_IsR2Pressed = false;
		m_GamepadRStick = Vector2.zero;
		m_GamepadLStick = Vector2.zero;
		m_GamepadLStickActive = false;
		JoystickManager.SetJoystickHandlePosition(m_JoystickCamera, Vector2.zero);
	}

	private void OnGamepadL2Down(bool isPress)
	{
		if (isPress)
		{
			m_IsL2Pressed = true;
		}
	}

	private void OnGamepadL2Up(bool isPress)
	{
		m_IsL2Pressed = false;
	}

	private void OnGamepadR2Down(bool isPress)
	{
		if (isPress)
		{
			m_IsR2Pressed = true;
		}
	}

	private void OnGamepadR2Up(bool isPress)
	{
		m_IsR2Pressed = false;
	}

	private void OnGamepadRStick(Vector2 value)
	{
		m_GamepadRStick = value;
	}

	private void OnGamepadLStick(Vector2 value)
	{
		m_GamepadLStick = value;
	}

	private void OnGamepadTimer(float deltaTime)
	{
		if (m_VirtualCamera == null)
		{
			return;
		}
		if (m_IsL2Pressed)
		{
			m_SliderFov.value += 0.6f * deltaTime;
		}
		if (m_IsR2Pressed)
		{
			m_SliderFov.value -= 0.6f * deltaTime;
		}
		if (m_GamepadRStick.sqrMagnitude > 0.001f)
		{
			Vector3 eulerAngles = m_VirtualCamera.transform.eulerAngles;
			float num = 15f * m_CameraRotateSpeed;
			m_VirtualCamera.transform.eulerAngles = new Vector3(eulerAngles.x - num * deltaTime * m_GamepadRStick.y, eulerAngles.y + num * deltaTime * m_GamepadRStick.x, 0f);
			if (Vector3.Angle(m_OriForward, m_VirtualCamera.transform.forward) > m_Angle)
			{
				ClampRotationToLimit();
			}
		}
		bool flag = m_GamepadLStick.sqrMagnitude > 0.001f;
		if (flag)
		{
			MoveCamera((0f - m_GamepadLStick.x) * m_CameraMoveSpeed, m_GamepadLStick.y * m_CameraMoveSpeed);
			JoystickManager.SetJoystickHandlePosition(m_JoystickCamera, m_GamepadLStick);
		}
		if (m_GamepadLStickActive && !flag)
		{
			JoystickManager.SetJoystickHandlePosition(m_JoystickCamera, Vector2.zero);
		}
		m_GamepadLStickActive = flag;
	}

	private void ClampRotationToLimit()
	{
		Vector3 forward = Vector3.RotateTowards(m_OriForward, m_VirtualCamera.transform.forward, m_Angle * (MathF.PI / 180f), 0f);
		m_VirtualCamera.transform.forward = forward;
	}
}
