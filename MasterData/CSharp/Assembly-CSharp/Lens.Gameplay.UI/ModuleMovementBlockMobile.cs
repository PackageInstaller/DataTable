using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMovementBlockMobile : ModuleMovementBlockBase
{
	private class Const
	{
		public const string goControl = "control";

		public const string goControl2 = "control2";

		public const string go_pc_mountJump_spacePic = "go_pc_mountJump_spacePic";

		public const string go_pc_mountJump_flyPic = "go_pc_mountJump_flyPic";

		public const string pconClick_mountJump = "pconClick_mountJump";

		public const string pconClick_mountDodge = "pconClick_mountDodge";

		public const string pconDown_mountattack = "pconDown_mountattack";

		public const string pconDown_flyUp = "pconDown_flyUp";

		public const string pconUp_flyUp = "pconUp_flyUp";

		public const string pconDown_flyDown = "pconDown_flyDown";

		public const string pconUp_flyDown = "pconUp_flyDown";

		public const string pconClick_mountSkillSmallDown = "pconDown_mountSkillSmallDown";

		public const string pconClick_mountSkillSmallUp = "pconDown_mountSkillSmallUp";

		public const string pconClick_mountSkillBigDown = "pconDown_mountSkillBigDown";

		public const string pconClick_mountSkillBigUp = "pconDown_mountSkillBigUp";

		public const string MOUNT_ATTACK_ANIMATION = "mount_attack_animation";

		public const string OnRide_Animation = "anim_MovementBlockMobile_board_in";

		public const string goMountJump = "goMountJump";

		public const string petCatch = "petCatch";

		public const string catchDown = "catchDown";

		public const string catchUp = "catchUp";

		public const string BTN_MOUNT_JUMP = "btnMountJump";

		public const string BTN_MOUNT_DODGE = "btnMountDodge";

		public const string BTN_MOUNT_SKILL_BIG = "btnMountSkillBig";

		public const string BTN_MOUNT_SKILL_SMALL = "btnMountSkillSmall";

		public const string BTN_MOUNT_ATK = "btnMountAtk";

		public const string BTN_MOUNT_FLY_UP = "btnMountFlyUp";

		public const string BTN_MOUNT_FLY_DOWN = "btnMountFlyDown";

		public const string BTN_PET_CATCH = "btnPetCatch";
	}

	private ModuleMountSkillBtn _moduleMountSkillSmall;

	private ModuleMountSkillBtn2 _moduleMountSkillBig;

	private GameObject _MountSkillBtnBigGo;

	private LJoystick _oldJoystick;

	private GameObject _moduleForbidFly;

	private GameObject _moduleForbidFlyUp;

	private GameObject _jumpUpObj;

	private GameObject _clickAreaObj;

	private UIBindingBinderWrap<CellCapturePet> _petCatchBinder;

	private CellCapturePet _cellCapturePet;

	private RectTransform _petCatchBtnRoot;

	private RectTransform _petCatchObj;

	private RectTransform _petCatchHandle;

	private GameObject _go_dragTip;

	private GameObject _vehicleRideTip;

	private LDragButton _mountJump;

	private LDragButton _mountDodge;

	private LButton _mountSkillBig;

	private LButton _mountSkillSmall;

	private LButton _mountAtk;

	private LDragButton _mountFlyUp;

	private LDragButton _mountFlyDown;

	private LButton _petCatch;

	private bool _isRealTimeCatch;

	private bool _isPetCatchInputRegistered;

	private int _activeFingerId = -1;

	private const string MobileDragGuideCompletedKey = "{0}_RealTimePetCatchMobileDragGuideCompleted";

	private const float MobileDragGuideHoldDuration = 2f;

	private const float MobileDragGuideDistance = 20f;

	private int _dragGuideTimerId;

	private bool _isCatchPressing;

	private bool _dragGuideCompleted;

	private bool _hasDragStartPosition;

	private Vector2 _dragStartScreenPosition;

	private float _pressStartTime;

	private float _maxDragDistance;

	private Animation p_mount2AttackAnimation;

	private bool _isFlyUpShortcutFlagShow;

	private bool _isJumpShortcutFlagShow;

	private bool _isPetCatchShortcutFlagShow;

	private Animation m_boardAnimation;

	private bool _hasInitializedCtrlType;

	private EMovementBlockType _lastCtrlType = EMovementBlockType.Default;

	public override void Created()
	{
		base.Created();
		_moduleMountSkillSmall = AddModule<ModuleMountSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transMountSkillSmall").gameObject);
		_moduleMountSkillBig = AddModule<ModuleMountSkillBtn2, GameObject>(this, bind.GetComponent<RectTransform>("transMountSkillBig").gameObject);
		_MountSkillBtnBigGo = bind.GetComponent<RectTransform>("transMountSkillBig")?.gameObject;
		AddModule<ModuleMountDodgeBtn, GameObject>(this, bind.GetComponent<RectTransform>("transMountDodge").gameObject);
		AddModule<ModuleBattlePetSkill, GameObject>(this, bind.GetComponent<RectTransform>("transBtnPetSkill").gameObject);
		_moduleForbidFly = bind.GetComponent<RectTransform>("Handle_forbidfly")?.gameObject;
		_moduleForbidFlyUp = bind.GetComponent<RectTransform>("Handle_forbidfly_Up")?.gameObject;
		_jumpUpObj = bind.GetComponent<RectTransform>("goMountJump").gameObject;
		_clickAreaObj = bind.GetComponent<RectTransform>("ClickArea")?.gameObject;
		_petCatchBtnRoot = bind.GetComponent<RectTransform>("transPetCatchBtnRoot");
		_petCatchObj = bind.GetComponent<RectTransform>("transPetCatch");
		_petCatchHandle = bind.GetComponent<RectTransform>("transPetCatchHandle");
		_go_dragTip = bind.GetComponent<RectTransform>("go_dragTip")?.gameObject;
		_vehicleRideTip = bind.GetComponent<RectTransform>("trans_vehicleRideTip")?.gameObject;
		_mountJump = bind.GetComponent<LDragButton>("btnMountJump");
		_mountDodge = bind.GetComponent<LDragButton>("btnMountDodge");
		_mountSkillBig = bind.GetComponent<LButton>("btnMountSkillBig");
		_mountSkillSmall = bind.GetComponent<LButton>("btnMountSkillSmall");
		_mountAtk = bind.GetComponent<LButton>("btnMountAtk");
		_mountFlyUp = bind.GetComponent<LDragButton>("btnMountFlyUp");
		_mountFlyDown = bind.GetComponent<LDragButton>("btnMountFlyDown");
		_petCatch = bind.GetComponent<LButton>("btnPetCatch");
		_petCatchBinder = new UIBindingBinderWrap<CellCapturePet>("petCatch", bind, this);
		_cellCapturePet = _petCatchBinder.Value;
		if (_cellCapturePet != null)
		{
			_cellCapturePet.SetPcShow(pcCanShow: false);
		}
		bind.SetAction("pconClick_mountJump", DoMountJump);
		bind.SetAction("pconClick_mountDodge", DoDodge);
		bind.SetAction("pconDown_mountattack", DoFireAttackClick);
		bind.SetAction("pconDown_mountSkillSmallDown", DoFireSkillDown);
		bind.SetAction("pconDown_mountSkillSmallUp", DoFireSkillUp);
		bind.SetAction("pconDown_mountSkillBigDown", DoFireSkillDown);
		bind.SetAction("pconDown_mountSkillBigUp", DoFireSkillUp);
		bind.SetAction("pconDown_flyUp", DoMountFlyUpDown);
		bind.SetAction("pconUp_flyUp", DoFireFlyUpUp);
		bind.SetAction("pconDown_flyDown", DoFireFlyFallDown);
		bind.SetAction("pconUp_flyDown", DoFireFlyFallUp);
		bind.SetAction("catchDown", OnDownPetCatch);
		bind.SetAction("catchUp", OnUpPetCatch);
		p_mount2AttackAnimation = bind.GetComponent<Animation>("mount_attack_animation");
		m_boardAnimation = bind.GetComponent<RectTransform>("goBoard")?.GetComponent<Animation>();
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		_petCatchBinder.Dispose();
		_cellCapturePet = null;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (options != null && options is ModuleMovementBlockMobileOption { isHideBoard: not false })
		{
			bind.GetComponent<RectTransform>("goBoard")?.gameObject.SetActive(value: false);
		}
		_btnRects.Clear();
		string[] names = Enum.GetNames(typeof(EMovementBtnType));
		foreach (string text in names)
		{
			Transform transform = bind.GetComponent<RectTransform>("control")?.Find("btn" + text);
			if ((object)transform == null)
			{
				transform = bind.GetComponent<RectTransform>("control2")?.Find("btn" + text);
			}
			if (transform != null)
			{
				if (Enum.TryParse<EMovementBtnType>(text, out var result))
				{
					_btnRects.Add(result, transform);
				}
				else
				{
					MJLog.LogError("InValid key = {0}", text);
				}
			}
		}
		_oldJoystick = JoystickManager.GetPlayerJoystick();
		JoystickManager.SetPlayerJoystick(bind.GetComponent<LJoystick>("joystick"));
		CreateShortKeyFlag();
		AzurWorld.PetCatchManagerMgr?.RegisterEvent(EPetCatchEvent.EnterRealTimeCatch, OnRealTimeCatchStateChanged);
		AzurWorld.PetCatchManagerMgr?.RegisterEvent(EPetCatchEvent.ExitRealTimeCatch, OnRealTimeCatchStateChanged);
		_isRealTimeCatch = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.IsActive == true;
		RefreshRealTimeCatchState();
		LoadDragGuideState();
		_mountJump?.BindInputKeyToSimulateClick(EInputKeyType.EMainJump);
		_mountDodge?.BindInputKeyToSimulateClick(EInputKeyType.EMainFlySprint);
		_mountSkillBig?.BindInputKeyToSimulateClick(EInputKeyType.EMainSkill);
		_mountAtk?.BindInputKeyToSimulateClick(EInputKeyType.EMainAttack);
		_mountFlyUp?.BindInputKeyToSimulateDown(EInputKeyType.EMainFlyUp);
		_mountFlyUp?.BindInputKeyToSimulateUp(EInputKeyType.EMainFlyUp);
		_mountFlyDown?.BindInputKeyToSimulateDown(EInputKeyType.EMainFlyFall);
		_mountFlyDown?.BindInputKeyToSimulateUp(EInputKeyType.EMainFlyFall);
		_petCatch?.BindInputKeyToSimulateClick(EInputKeyType.EMainKiboCatchShoot);
	}

	protected override void InitBtnMap()
	{
		_blockBtnMap.Clear();
		Dictionary<EMovementBtnType, bool> dictionary = new Dictionary<EMovementBtnType, bool>();
		dictionary.Add(EMovementBtnType.MountSkillSmall, value: false);
		dictionary.Add(EMovementBtnType.MountSkillBig, value: false);
		dictionary.Add(EMovementBtnType.MountAtk, value: false);
		dictionary.Add(EMovementBtnType.MountDodge, value: false);
		dictionary.Add(EMovementBtnType.MountJump, value: false);
		dictionary.Add(EMovementBtnType.MountFlyDown, value: false);
		dictionary.Add(EMovementBtnType.MountFlyUp, value: false);
		dictionary.Add(EMovementBtnType.PetSkill, value: false);
		_blockBtnMap.Add(EMovementBlockType.Default, dictionary);
		Dictionary<EMovementBtnType, bool> dictionary2 = new Dictionary<EMovementBtnType, bool>();
		dictionary2.Add(EMovementBtnType.MountSkillSmall, value: false);
		dictionary2.Add(EMovementBtnType.MountSkillBig, value: true);
		dictionary2.Add(EMovementBtnType.MountAtk, value: false);
		dictionary2.Add(EMovementBtnType.MountDodge, value: true);
		dictionary2.Add(EMovementBtnType.MountJump, value: true);
		dictionary2.Add(EMovementBtnType.MountFlyDown, value: false);
		dictionary2.Add(EMovementBtnType.MountFlyUp, value: false);
		dictionary2.Add(EMovementBtnType.PetSkill, value: true);
		_blockBtnMap.Add(EMovementBlockType.Mount, dictionary2);
		Dictionary<EMovementBtnType, bool> dictionary3 = new Dictionary<EMovementBtnType, bool>();
		dictionary3.Add(EMovementBtnType.MountSkillSmall, value: false);
		dictionary3.Add(EMovementBtnType.MountSkillBig, value: true);
		dictionary3.Add(EMovementBtnType.MountAtk, value: false);
		dictionary3.Add(EMovementBtnType.MountDodge, value: true);
		dictionary3.Add(EMovementBtnType.MountJump, value: false);
		dictionary3.Add(EMovementBtnType.MountFlyDown, value: true);
		dictionary3.Add(EMovementBtnType.MountFlyUp, value: true);
		dictionary3.Add(EMovementBtnType.PetSkill, value: true);
		_blockBtnMap.Add(EMovementBlockType.Fly, dictionary3);
	}

	protected override void RefreshCtrlBtnState()
	{
		PlayAnimOnGetRiding();
		RefreshVehicleRideTipState();
		_moduleMountSkillSmall.InitSkillType(3);
		_moduleMountSkillBig.InitSkillType(3);
		ClearTimer();
		if (_ctrlType == EMovementBlockType.Default && _defaultHide)
		{
			foreach (Transform value in _btnRects.Values)
			{
				value.gameObject.ActiveTrans(isActive: false);
			}
			RefreshRealTimeCatchState();
			return;
		}
		foreach (KeyValuePair<EMovementBtnType, Transform> btnRect in _btnRects)
		{
			bool flag = _blockBtnMap.get_Item(_ctrlType).get_Item(btnRect.Key);
			EMovementBtnType key = btnRect.Key;
			bool flag2 = true;
			if (btnRect.Value != null)
			{
				flag2 = flag && GetBtnTypeLock(_ctrlType, btnRect.Key);
				btnRect.Value.gameObject.ActiveTrans(flag2);
			}
			if (key == EMovementBtnType.MountSkillBig)
			{
				RefreshMountSkillBigState();
			}
			else
			{
				_ = 12;
			}
		}
		if (_ctrlType == EMovementBlockType.Mount || _ctrlType == EMovementBlockType.Fly)
		{
			_timer.AddTimer("CheckCanMountJumpToFly", SetTime, 0.1f);
			CheckCanMountJumpToFly();
		}
		if (_ctrlType == EMovementBlockType.Fly)
		{
			PlayMountFlyIconAnim(isShow: true);
		}
		SetFlyUpShortcutFlagVisible(CheckCanFly());
		RefreshRealTimeCatchState();
	}

	private void PlayAnimOnGetRiding()
	{
		bool flag = _ctrlType == EMovementBlockType.Mount || _ctrlType == EMovementBlockType.Fly;
		if (((_hasInitializedCtrlType && _lastCtrlType == EMovementBlockType.Default) & flag) && m_boardAnimation != null)
		{
			m_boardAnimation.Play("anim_MovementBlockMobile_board_in");
		}
		_lastCtrlType = _ctrlType;
		_hasInitializedCtrlType = true;
	}

	private void RefreshVehicleRideTipState()
	{
		bool isActive = !_isRealTimeCatch && MountUtil.IsRidingMountOfType(EMountType.Vehicle);
		_vehicleRideTip?.ActiveTrans(isActive);
	}

	private void OnRealTimeCatchStateChanged(EPetCatchEvent id, VarList args)
	{
		_isRealTimeCatch = id == EPetCatchEvent.EnterRealTimeCatch;
		RefreshVehicleRideTipState();
		RefreshRealTimeCatchState();
	}

	private void RefreshRealTimeCatchState()
	{
		RefreshPetPuzzleBtnState(_isRealTimeCatch);
		bool flag = (_ctrlType == EMovementBlockType.Mount || _ctrlType == EMovementBlockType.Fly) && _isRealTimeCatch;
		_petCatchBtnRoot?.gameObject.ActiveTrans(flag);
		_petCatchObj?.gameObject.ActiveTrans(flag);
		_cellCapturePet?.SetMountRealTimeCatchState(flag);
		RefreshMountSkillBigState();
		SetPetCatchShortcutFlagVisible(flag);
		if (flag)
		{
			EnablePetCatchInput();
		}
		else
		{
			DisablePetCatchInput();
		}
	}

	private void RefreshMountSkillBigState()
	{
		bool value2 = default;
		bool isActive = ((((_ctrlType != EMovementBlockType.Mount && _ctrlType != EMovementBlockType.Fly) || !_isRealTimeCatch) && _blockBtnMap.TryGetValue(_ctrlType, out var value) && value.TryGetValue(EMovementBtnType.MountSkillBig, out value2)) & value2) && GetBtnTypeLock(_ctrlType, EMovementBtnType.MountSkillBig) && MountUtil.IsMountHasSkill(3);
		_MountSkillBtnBigGo?.ActiveTrans(isActive);
	}

	private void EnablePetCatchInput()
	{
		if (!_isPetCatchInputRegistered)
		{
			_isPetCatchInputRegistered = true;
			_cellCapturePet?.RefreshCapPet();
			ScreenTouch.OnUI_DragStart += OnPetCatchDragStart;
			ScreenTouch.OnUI_Drag += OnPetCatchDrag;
			ScreenTouch.OnUI_DragEnd += OnPetCatchDragEnd;
			if (_petCatchObj != null)
			{
				VirtualCameraInputProvider.RegisterCameraRotateArea(_petCatchObj);
			}
		}
	}

	private void DisablePetCatchInput()
	{
		if (_isPetCatchInputRegistered)
		{
			_isPetCatchInputRegistered = false;
			ScreenTouch.OnUI_DragStart -= OnPetCatchDragStart;
			ScreenTouch.OnUI_Drag -= OnPetCatchDrag;
			ScreenTouch.OnUI_DragEnd -= OnPetCatchDragEnd;
			if (_petCatchObj != null)
			{
				VirtualCameraInputProvider.UnregisterCameraRotateArea(_petCatchObj);
			}
		}
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.SetFireButtonHeld(held: false);
		ResetDragGuideGesture();
		ResetPetCatchHandle();
	}

	private void OnDownPetCatch()
	{
		StartDragGuideGesture();
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.SetFireButtonHeld(held: true);
	}

	private void OnUpPetCatch()
	{
		TryCompleteDragGuide();
		ResetDragGuideGesture();
		(AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance())?.SetFireButtonHeld(held: false);
		ResetPetCatchHandle();
	}

	private void OnPetCatchDragStart(Gesture gesture)
	{
		if (_activeFingerId == -1 && !(_petCatchObj == null) && !(gesture.go == null) && (gesture.go == _petCatchObj.gameObject || gesture.go.transform.IsChildOf(_petCatchObj)))
		{
			_activeFingerId = gesture.fingerId;
			_dragStartScreenPosition = gesture.startPosition;
			_hasDragStartPosition = true;
			UpdateDragGuideDistance(gesture.position);
			UpdatePetCatchHandle(gesture);
		}
	}

	private void OnPetCatchDrag(Gesture gesture)
	{
		if (_activeFingerId != -1 && gesture.fingerId == _activeFingerId)
		{
			UpdateDragGuideDistance(gesture.position);
			TryCompleteDragGuide();
			UpdatePetCatchHandle(gesture);
		}
	}

	private void OnPetCatchDragEnd(Gesture gesture)
	{
		if (_activeFingerId == gesture.fingerId)
		{
			ResetPetCatchHandle();
		}
	}

	private void UpdatePetCatchHandle(Gesture gesture)
	{
		if (!(_petCatchObj == null) && !(_petCatchHandle == null) && RectTransformUtility.ScreenPointToLocalPointInRectangle(_petCatchObj, gesture.position, CameraManager.uiCamera, out var localPoint))
		{
			float maxLength = _petCatchObj.rect.width * 0.5f;
			_petCatchHandle.anchoredPosition = Vector2.ClampMagnitude(localPoint, maxLength);
		}
	}

	private void ResetPetCatchHandle()
	{
		_activeFingerId = -1;
		if (_petCatchHandle != null)
		{
			_petCatchHandle.anchoredPosition = Vector2.zero;
		}
	}

	private void LoadDragGuideState()
	{
		_dragGuideCompleted = PlayerPrefsUtility.GetInt(GetDragGuidePrefsKey(), 0, forceNoEncrypt: true) != 0;
		if (_go_dragTip != null)
		{
			if (InputManager.IsEnableGamePad)
			{
				_go_dragTip.SetActive(value: false);
			}
			else
			{
				_go_dragTip.SetActive(!_dragGuideCompleted);
			}
		}
	}

	private string GetDragGuidePrefsKey()
	{
		long num = AzurWorld.playerMgr?.myPlayerId ?? 0;
		return $"{num}_RealTimePetCatchMobileDragGuideCompleted";
	}

	private void StartDragGuideGesture()
	{
		ResetDragGuideGesture();
		if (!_dragGuideCompleted)
		{
			_isCatchPressing = true;
			_pressStartTime = Time.unscaledTime;
			_dragGuideTimerId = TimerMgr.instance.Once((float _) =>
			{
				_dragGuideTimerId = 0;
				TryCompleteDragGuide();
			}, 2f);
		}
	}

	private void UpdateDragGuideDistance(Vector2 screenPosition)
	{
		if (!_dragGuideCompleted && _isCatchPressing && _hasDragStartPosition)
		{
			_maxDragDistance = Mathf.Max(_maxDragDistance, Vector2.Distance(_dragStartScreenPosition, screenPosition));
		}
	}

	private void TryCompleteDragGuide()
	{
		if (!_dragGuideCompleted && _isCatchPressing && !(Time.unscaledTime - _pressStartTime < 2f) && !(_maxDragDistance < 20f))
		{
			_dragGuideCompleted = true;
			PlayerPrefsUtility.SetInt(GetDragGuidePrefsKey(), 1, forceNoEncrypt: true);
			PlayerPrefsUtility.Save();
			if (_go_dragTip != null)
			{
				_go_dragTip.SetActive(value: false);
			}
			StopDragGuideTimer();
		}
	}

	private void ResetDragGuideGesture()
	{
		StopDragGuideTimer();
		_isCatchPressing = false;
		_hasDragStartPosition = false;
		_pressStartTime = 0f;
		_maxDragDistance = 0f;
	}

	private void StopDragGuideTimer()
	{
		if (_dragGuideTimerId != 0)
		{
			TimerMgr.instance.Stop(_dragGuideTimerId);
			_dragGuideTimerId = 0;
		}
	}

	private void DoMountJump()
	{
		if (_ctrlType == EMovementBlockType.Mount && GetCanOperateJumpToFly(EntityManager.ControllingEntity) && !CheckCanFly())
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_notice_mount_fly"));
		}
		else
		{
			DoJump();
		}
	}

	private void DoMountFlyUpDown()
	{
		if (!CheckCanFly())
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_notice_mount_fly"));
		}
		else
		{
			DoFireFlyUpDown();
		}
	}

	private void SetTime(float deltaTime)
	{
		CheckCanMountJumpToFly();
	}

	private void CheckCanMountJumpToFly()
	{
		if (_ctrlType != EMovementBlockType.Mount && _ctrlType != EMovementBlockType.Fly)
		{
			ClearTimer();
			return;
		}
		CheckFlyForbid();
		if (_ctrlType == EMovementBlockType.Fly)
		{
			_jumpUpObj.SetActive(value: false);
			SetJumpShortcutFlagVisible(isVisible: false);
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity?.GetEntity<MountEntity>() == null)
		{
			bind.SetBool("go_pc_mountJump_flyPic", val: false);
			bind.SetBool("go_pc_mountJump_spacePic", val: true);
			SetJumpShortcutFlagVisible(isVisible: true);
			return;
		}
		bool canOperateJumpToFly = GetCanOperateJumpToFly(controllingEntity);
		bind.SetBool("go_pc_mountJump_flyPic", canOperateJumpToFly);
		bool canOperateJump = MountUtil.GetCanOperateJump(controllingEntity);
		if (canOperateJumpToFly)
		{
			bind.SetBool("go_pc_mountJump_spacePic", val: false);
			SetJumpShortcutFlagVisible(CheckCanFly());
		}
		else if (canOperateJump)
		{
			_jumpUpObj.SetActive(value: true);
			bind.SetBool("go_pc_mountJump_spacePic", val: true);
			SetJumpShortcutFlagVisible(isVisible: true);
		}
		else
		{
			_jumpUpObj.SetActive(value: false);
			SetJumpShortcutFlagVisible(CheckCanFly());
		}
	}

	private void CheckFlyForbid()
	{
		bool valueOrDefault = EntityManager.ControllingEntity?.GetEntity<MountEntity>()?.data?.controlProperty?.CanGlide == true;
		_moduleForbidFly?.SetActive(!valueOrDefault && WorldHelper.IsInFlyForbidArea());
		_moduleForbidFlyUp?.SetActive(!valueOrDefault && WorldHelper.IsInFlyForbidArea());
	}

	private new void ClearTimer()
	{
		if (_timer.FindTimer("CheckCanMountJumpToFly"))
		{
			_timer.RemoveTimer("CheckCanMountJumpToFly");
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		_clickAreaObj?.SetActive(!InputManager.IsEnableGamePad);
		_go_dragTip?.SetActive(!InputManager.IsEnableGamePad && !_dragGuideCompleted);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnHide()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		base.OnHide();
		DisablePetCatchInput();
		JoystickManager.ResetJoyState();
	}

	public override void OnClose()
	{
		AzurWorld.PetCatchManagerMgr?.UnregisterEvent(EPetCatchEvent.EnterRealTimeCatch, OnRealTimeCatchStateChanged);
		AzurWorld.PetCatchManagerMgr?.UnregisterEvent(EPetCatchEvent.ExitRealTimeCatch, OnRealTimeCatchStateChanged);
		DisablePetCatchInput();
		base.OnClose();
		if (_oldJoystick != null)
		{
			JoystickManager.SetPlayerJoystick(_oldJoystick);
			_oldJoystick = null;
		}
		ClearTimer();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		_isFlyUpShortcutFlagShow = false;
		_isJumpShortcutFlagShow = false;
		_isPetCatchShortcutFlagShow = false;
		_mountJump?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainJump);
		_mountDodge?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainFlySprint);
		_mountSkillBig?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainSkill);
		_mountAtk?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainAttack);
		_mountFlyUp?.UnbindInputKeyToSimulateUp(EInputKeyType.EMainFlyUp);
		_mountFlyUp?.UnbindInputKeyToSimulateDown(EInputKeyType.EMainFlyUp);
		_mountFlyDown?.UnbindInputKeyToSimulateUp(EInputKeyType.EMainFlyFall);
		_mountFlyDown?.UnbindInputKeyToSimulateDown(EInputKeyType.EMainFlyFall);
		_petCatch?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainKiboCatchShoot);
	}

	private void PlayMountFlyIconAnim(bool isShow)
	{
		if (_timer.FindTimer("hideIcons"))
		{
			_timer.RemoveTimer("hideIcons");
		}
		string animation = (isShow ? "anim_MovementBlockMobile_ToFly" : "anim_MovementBlockMobile_ToBigSkill");
		if (!(p_mount2AttackAnimation == null))
		{
			p_mount2AttackAnimation.Play(animation);
		}
	}

	private void CreateShortKeyFlag()
	{
		RectTransform component = bind.GetComponent<RectTransform>("transMountDodge");
		if (component != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainFlySprint", 8, component, new Vector3(0f, 40f, 0f), 1f, LuaCallMode.Self);
		}
		RectTransform component2 = bind.GetComponent<RectTransform>("transMountSkillBig");
		if (component2 != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainSkill", 8, component2, new Vector3(0f, 20f, 0f), 1f, LuaCallMode.Self);
		}
		RectTransform component3 = bind.GetComponent<RectTransform>("transMountAtk");
		if (component3 != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainAttack", 8, component3, new Vector3(0f, 20f, 0f), 1f, LuaCallMode.Self);
		}
		RectTransform component4 = bind.GetComponent<RectTransform>("Handle_fly_down");
		if (component4 != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainFlyFall", 8, component4, new Vector3(-1f, 0f, 0f), 1f, LuaCallMode.Self);
		}
	}

	private void SetJumpShortcutFlagVisible(bool isVisible)
	{
		if (_isJumpShortcutFlagShow != isVisible)
		{
			RectTransform component = bind.GetComponent<RectTransform>("goMountJump");
			if (component != null)
			{
				SetObjectShortcutFlagVisible(isVisible, component, "MainJump", EAnchorType.Middle, new Vector3(-15f, -65f, 0f));
			}
			_isJumpShortcutFlagShow = isVisible;
		}
	}

	private void SetFlyUpShortcutFlagVisible(bool isVisible)
	{
		if (_isFlyUpShortcutFlagShow != isVisible)
		{
			RectTransform component = bind.GetComponent<RectTransform>("Handle_fly_up");
			if (component != null)
			{
				SetObjectShortcutFlagVisible(isVisible, component, "MainFlyUp", EAnchorType.Middle, new Vector3(-15f, -65f, 0f));
			}
			_isFlyUpShortcutFlagShow = isVisible;
		}
	}

	private void SetObjectShortcutFlagVisible(bool isVisible, RectTransform targetObj, string actionName, EAnchorType anchor, Vector3 offset)
	{
		if (isVisible)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, actionName, (int)anchor, targetObj, offset, 1f, LuaCallMode.Self);
		}
		else
		{
			LuaShitManager.ShortCutManager.DoAction("removeShortKeyFlag", (object)this, actionName, LuaCallMode.Self);
		}
	}

	private void SetPetCatchShortcutFlagVisible(bool isVisible)
	{
		if (_isPetCatchShortcutFlagShow != isVisible)
		{
			if (_petCatchObj != null)
			{
				SetObjectShortcutFlagVisible(isVisible, _petCatchObj, "MainKiboCatchShoot", EAnchorType.Bottom, new Vector3(0f, 0f, 0f));
			}
			_isPetCatchShortcutFlagShow = isVisible;
		}
	}

	private bool CheckCanFly()
	{
		if (EntityManager.ControllingEntity?.GetEntity<MountEntity>()?.data?.controlProperty?.CanGlide != true)
		{
			return !WorldHelper.IsInFlyForbidArea();
		}
		return true;
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		_clickAreaObj?.SetActive(!InputManager.IsEnableGamePad);
		_go_dragTip?.SetActive(!InputManager.IsEnableGamePad && !_dragGuideCompleted);
	}
}
