using System;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Gameplay.Modules.HomeDorm;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeDormRoleWipePlay")]
public class PageHomeDormRoleWipePlay : Page, IEscSystem, IUISystem
{
	private const string WipePageName = "PageHomeDormRoleWipePlay";

	private const string MaskPageName = "pageMask";

	private bool m_restoreVirtualMouseEnable;

	private bool m_restoreVirtualCursorVisible;

	private bool m_pageMaskShowing;

	private bool m_isWipeUiHidden;

	private InputAction m_gamepadWipeAction;

	private bool IsPreEnterWipePlay => homeDormWipePlayCtrl.wipePlayStatus == HomeDormWipePlayCtrl.WipePlayStatus.PreEnterWipePlay;

	public RectTransform interactPointRect { get; private set; }

	public LButton interactPointBtn { get; private set; }

	public LButton exitBtn { get; private set; }

	public LImage towelImg { get; private set; }

	public Animation towelAnim { get; private set; }

	public LImage untowelImg { get; private set; }

	public Animation untowelAnim { get; private set; }

	public RectTransform fx1Rect { get; private set; }

	public RectTransform fx2Rect { get; private set; }

	public HomeDormWipePlayCtrl homeDormWipePlayCtrl { get; private set; }

	public bool isMouseOnWipeBox { get; private set; }

	public int updateTimerId { get; private set; }

	public bool isDragging { get; private set; }

	public Vector2 lastCursorLocalPos { get; private set; }

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
		InitEvents();
		InitUIBind();
		InitPage();
		InitInteract();
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_Option, OnOption);
	}

	public override void OnClose()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_Option, OnOption);
		SetWipeUiVisible(visible: true);
		DisposeInteract();
		DisposePage();
		DisposeUIBind();
		DisposeEvents();
	}

	public void OnEsc()
	{
		if (UIManager.GetPage("PageHomeDormRoleInteraction") is PageHomeDormRoleInteraction pageHomeDormRoleInteraction && pageHomeDormRoleInteraction.m_btnHideHud != null && pageHomeDormRoleInteraction.m_btnHideHud.gameObject.activeSelf && !pageHomeDormRoleInteraction.m_btnHideHud.gameObject.activeInHierarchy)
		{
			pageHomeDormRoleInteraction.TryShowHud();
		}
		else if (m_isWipeUiHidden)
		{
			SetWipeUiVisible(visible: true);
		}
		else if (homeDormWipePlayCtrl.wipePlayStatus == HomeDormWipePlayCtrl.WipePlayStatus.InWipePlay)
		{
			homeDormWipePlayCtrl.SetWipePlayStatus(HomeDormWipePlayCtrl.WipePlayStatus.PreEnterWipePlay);
		}
	}

	private void OnOption(bool isPress)
	{
		SetWipeUiVisible(visible: false);
	}

	private void SetWipeUiVisible(bool visible)
	{
		if (m_isWipeUiHidden != !visible && (visible || !m_pageMaskShowing))
		{
			m_isWipeUiHidden = !visible;
			gameObject.GetComponent<UIInputActionBinding>().inputIconEnabled = visible;
			if (UIManager.GetPage("PageHomeDormRoleInteraction") is PageHomeDormRoleInteraction pageHomeDormRoleInteraction && pageHomeDormRoleInteraction.m_btnHideHud != null)
			{
				pageHomeDormRoleInteraction.m_btnHideHud.gameObject.SetActive(visible);
			}
			RefreshGamepadVirtualMouse();
		}
	}

	private void InitUIBind()
	{
		interactPointRect = bind.GetComponent<RectTransform>("interactPointRect");
		interactPointBtn = interactPointRect.GetComponent<LButton>();
		exitBtn = bind.GetComponent<LButton>("exitBtn");
		towelImg = bind.GetComponent<LImage>("towelImg");
		towelAnim = bind.GetComponent<Animation>("towelAnim");
		untowelImg = bind.GetComponent<LImage>("untowelImg");
		untowelAnim = bind.GetComponent<Animation>("untowelAnim");
		fx1Rect = bind.GetComponent<RectTransform>("fx1Rect");
		fx2Rect = bind.GetComponent<RectTransform>("fx2Rect");
	}

	private void DisposeUIBind()
	{
		fx2Rect = null;
		fx1Rect = null;
		untowelAnim = null;
		untowelImg = null;
		towelAnim = null;
		towelImg = null;
		interactPointRect = null;
		interactPointBtn = null;
		exitBtn = null;
	}

	private void InitEvents()
	{
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		UIManager.RegisterEvent(EUIStatus.Showed, OnUiPageShowed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnUiPageHide);
	}

	private void DisposeEvents()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnUiPageShowed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnUiPageHide);
	}

	private void OnUiPageShowed(EUIStatus status, VarList args)
	{
		string text = args.GetString(0);
		if (text == "PageHomeDormRoleWipePlay")
		{
			m_pageMaskShowing = UIManager.IsPageShowed("pageMask");
			RefreshGamepadVirtualMouse();
		}
		else if (base.status == EUIStatus.Showed && string.Equals(text, "pageMask", StringComparison.OrdinalIgnoreCase))
		{
			m_pageMaskShowing = true;
			StopDrag();
			SetGamepadVirtualMouseActive(active: false);
		}
	}

	private void OnUiPageHide(EUIStatus status, VarList args)
	{
		string text = args.GetString(0);
		if (text == "PageHomeDormRoleWipePlay")
		{
			StopDrag();
			m_pageMaskShowing = false;
			SetGamepadVirtualMouseActive(active: false);
		}
		else if (base.status == EUIStatus.Showed && string.Equals(text, "pageMask", StringComparison.OrdinalIgnoreCase))
		{
			m_pageMaskShowing = false;
			RefreshGamepadVirtualMouse();
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		StopDrag();
		if (!m_pageMaskShowing && status == EUIStatus.Showed)
		{
			RefreshGamepadVirtualMouse();
		}
	}

	private void InitPage()
	{
		homeDormWipePlayCtrl = AzurWorld.HomeDormPlayMgr.GetAddDormPlayCtrl(typeof(HomeDormWipePlayCtrl)) as HomeDormWipePlayCtrl;
		isMouseOnWipeBox = false;
		InitGamepadVirtualMouse();
		InitUpdateTimer();
	}

	private void DisposePage()
	{
		DisposeUpdateTimer();
		RestoreGamepadVirtualMouse();
		m_pageMaskShowing = false;
		m_isWipeUiHidden = false;
		isMouseOnWipeBox = false;
		homeDormWipePlayCtrl = null;
	}

	private void InitGamepadVirtualMouse()
	{
		m_restoreVirtualMouseEnable = InputManager.IsEnableVirtualMouse;
		m_restoreVirtualCursorVisible = SingletonMono<InputManager>.Instance?.VirtualMouseInput?.isShowCursor == true;
		m_pageMaskShowing = UIManager.IsPageShowed("pageMask");
		RefreshGamepadVirtualMouse();
	}

	private void RefreshGamepadVirtualMouse()
	{
		if (!m_pageMaskShowing)
		{
			if (m_isWipeUiHidden && IsPreEnterWipePlay)
			{
				InputManager.SetVirtualMouseEnable(InputManager.IsEnableGamePad);
				InputManager.SetVirtualCursorVisible(isEnable: false);
				SetCursorVisible(visible: false);
			}
			else
			{
				SetGamepadVirtualMouseActive(InputManager.IsEnableGamePad);
				SetCursorVisible(!towelImg.gameObject.activeSelf && !untowelImg.gameObject.activeSelf);
			}
		}
	}

	private void RestoreGamepadVirtualMouse()
	{
		if (!UIManager.IsPageShowed("pageMask"))
		{
			bool num = InputManager.IsEnableGamePad && m_restoreVirtualMouseEnable;
			InputManager.SetVirtualMouseEnable(num);
			InputManager.SetVirtualCursorVisible(num && m_restoreVirtualCursorVisible);
		}
	}

	private void SetGamepadVirtualMouseActive(bool active)
	{
		InputManager.SetVirtualMouseEnable(active);
		InputManager.SetVirtualCursorVisible(active);
	}

	private Vector2 GetCursorScreenPosition()
	{
		if (InputManager.IsEnableGamePad && InputManager.IsEnableVirtualMouse)
		{
			return InputManager.GetVirtualMousePosition();
		}
		return Input.mousePosition;
	}

	private void InitUpdateTimer()
	{
		updateTimerId = TimerMgr.instance.Repeat((float deltaTime) =>
		{
			OnUpdate(deltaTime);
		}, 0f);
	}

	private void DisposeUpdateTimer()
	{
		TimerMgr.instance.Stop(updateTimerId);
		updateTimerId = 0;
	}

	private void OnUpdate(float deltaTime)
	{
		if (!m_pageMaskShowing && status == EUIStatus.Showed)
		{
			RefreshIsMouseOnWipeBox();
			RefreshInteractPointLocalPos();
			RefreshTowelImgLocalPos();
			if (InputManager.IsEnableGamePad && isDragging)
			{
				OnDrag(null);
			}
			if (!isDragging)
			{
				RefreshNormalCursorState();
			}
		}
	}

	private void RefreshIsMouseOnWipeBox()
	{
		RaycastHit hit;
		if (homeDormWipePlayCtrl.wipeBoxGo == null)
		{
			isMouseOnWipeBox = false;
		}
		else if (!CameraManager.mainCamera.ScreenRaycastByLayer(GetCursorScreenPosition(), "CharacterHit", out hit) || hit.collider.gameObject != homeDormWipePlayCtrl.wipeBoxGo)
		{
			isMouseOnWipeBox = false;
		}
		else
		{
			isMouseOnWipeBox = true;
		}
	}

	private void RefreshInteractPointLocalPos()
	{
		if (!(homeDormWipePlayCtrl.wipeInteractPointGo == null))
		{
			Vector3 vector = CameraManager.mainCamera.WorldToScreenPoint(homeDormWipePlayCtrl.wipeInteractPointGo.transform.position);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(gameObject.GetComponent<RectTransform>(), vector, CameraManager.uiCamera, out var localPoint);
			interactPointRect.anchoredPosition = localPoint;
		}
	}

	private void RefreshTowelImgLocalPos()
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(gameObject.GetComponent<RectTransform>(), GetCursorScreenPosition(), CameraManager.uiCamera, out var localPoint);
		towelImg.rectTransform.anchoredPosition = localPoint;
		untowelImg.rectTransform.anchoredPosition = localPoint + new Vector2(125f, 0f);
	}

	private void RefreshNormalCursorState()
	{
		if (homeDormWipePlayCtrl.wipePlayStatus == HomeDormWipePlayCtrl.WipePlayStatus.PreEnterWipePlay)
		{
			homeDormWipePlayCtrl.SetCursorState(HomeDormWipePlayCtrl.ECursorState.Normal);
		}
		else if (isMouseOnWipeBox)
		{
			homeDormWipePlayCtrl.SetCursorState(HomeDormWipePlayCtrl.ECursorState.LoosenTowel);
		}
		else
		{
			homeDormWipePlayCtrl.SetCursorState(HomeDormWipePlayCtrl.ECursorState.Normal);
		}
	}

	public void SetExitBtnActive(bool isActive)
	{
		exitBtn.transform.ActiveTrans(isActive);
	}

	public void SetInteractPointActive(bool isActive)
	{
		interactPointRect.ActiveTrans(isActive);
	}

	public void SetCursorVisible(bool visible)
	{
		if (!(m_isWipeUiHidden & visible) || !IsPreEnterWipePlay)
		{
			if (InputManager.IsEnableGamePad)
			{
				Cursor.visible = false;
				SingletonMono<InputManager>.Instance.VirtualMouseInput.cursorGraphic.enabled = visible;
			}
			else
			{
				Cursor.visible = visible;
			}
		}
	}

	private void InitInteract()
	{
		interactPointBtn.onClick.AddListener(OnClickInteractPoint);
		exitBtn.onClick.AddListener(OnClickExitBtn);
		ScreenTouch.OnUI_DragStart += OnDragStart;
		ScreenTouch.OnUI_Drag += OnDrag;
		ScreenTouch.OnUI_DragEnd += OnDragEnd;
		m_gamepadWipeAction = SingletonMono<InputManager>.Instance.VirtualMouseInput.leftButtonAction.action;
		m_gamepadWipeAction.started += OnGamepadWipeStarted;
		m_gamepadWipeAction.canceled += OnGamepadWipeCanceled;
	}

	private void DisposeInteract()
	{
		StopDrag();
		interactPointBtn.onClick.RemoveListener(OnClickInteractPoint);
		exitBtn.onClick.RemoveListener(OnClickExitBtn);
		ScreenTouch.OnUI_DragStart -= OnDragStart;
		ScreenTouch.OnUI_Drag -= OnDrag;
		ScreenTouch.OnUI_DragEnd -= OnDragEnd;
		m_gamepadWipeAction.started -= OnGamepadWipeStarted;
		m_gamepadWipeAction.canceled -= OnGamepadWipeCanceled;
		m_gamepadWipeAction = null;
	}

	private void OnClickInteractPoint()
	{
		homeDormWipePlayCtrl.SetWipePlayStatus(HomeDormWipePlayCtrl.WipePlayStatus.InWipePlay);
		SetWipeUiVisible(visible: true);
	}

	private void OnClickExitBtn()
	{
		homeDormWipePlayCtrl.OnPageClickExit();
	}

	private void OnGamepadWipeStarted(InputAction.CallbackContext context)
	{
		if (status == EUIStatus.Showed && !m_pageMaskShowing && InputManager.IsEnableGamePad && InputManager.IsEnableVirtualMouse)
		{
			OnDragStart(null);
		}
	}

	private void OnGamepadWipeCanceled(InputAction.CallbackContext context)
	{
		StopDrag();
	}

	public void StopDrag()
	{
		OnDragEnd(null);
	}

	private void OnDragStart(Gesture gesture)
	{
		if (!m_pageMaskShowing && status == EUIStatus.Showed && homeDormWipePlayCtrl.wipePlayStatus != HomeDormWipePlayCtrl.WipePlayStatus.PreEnterWipePlay && !isDragging)
		{
			isDragging = true;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(gameObject.GetComponent<RectTransform>(), GetCursorScreenPosition(), CameraManager.uiCamera, out var localPoint);
			lastCursorLocalPos = localPoint;
			homeDormWipePlayCtrl.PlayWipeAudio("Play_SFX_Dorm_Towel_Wipe");
		}
	}

	private void OnDrag(Gesture gesture)
	{
		if (isDragging)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(gameObject.GetComponent<RectTransform>(), GetCursorScreenPosition(), CameraManager.uiCamera, out var localPoint);
			RefreshNpcEyesOpenStatus();
			RefreshDragCursorState();
			RefreshWipeDistance(localPoint);
			lastCursorLocalPos = localPoint;
		}
	}

	private void OnDragEnd(Gesture gesture)
	{
		if (isDragging)
		{
			homeDormWipePlayCtrl.PlayWipeAudio("Stop_Dorm_Towel_Wipe");
			homeDormWipePlayCtrl.SetNpcEyesOpenStatus(isOpen: true);
			homeDormWipePlayCtrl.SetCursorState(HomeDormWipePlayCtrl.ECursorState.LoosenTowel);
			isDragging = false;
		}
	}

	private void RefreshNpcEyesOpenStatus()
	{
		if (isMouseOnWipeBox)
		{
			homeDormWipePlayCtrl.SetNpcEyesOpenStatus(isOpen: false);
		}
		else
		{
			homeDormWipePlayCtrl.SetNpcEyesOpenStatus(isOpen: true);
		}
	}

	private void RefreshDragCursorState()
	{
		if (isMouseOnWipeBox)
		{
			homeDormWipePlayCtrl.SetCursorState(HomeDormWipePlayCtrl.ECursorState.WipeTowel);
		}
		else
		{
			homeDormWipePlayCtrl.SetCursorState(HomeDormWipePlayCtrl.ECursorState.Normal);
		}
		if (towelImg.gameObject.activeSelf && !towelAnim.isPlaying)
		{
			towelAnim.Play("anim_WipePlaytowel_loop");
		}
	}

	private void RefreshWipeDistance(Vector2 localPos)
	{
		if (isMouseOnWipeBox)
		{
			float screenDeltaDistance = Mathf.Abs(localPos.x - lastCursorLocalPos.x) + Mathf.Abs(localPos.y - lastCursorLocalPos.y);
			homeDormWipePlayCtrl.AddWipeDistance(screenDeltaDistance);
		}
	}
}
