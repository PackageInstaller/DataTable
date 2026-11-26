using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("PageFarmOneStroke")]
public sealed class PageFarmOneStroke : Page
{
	private const string MODULE_INTERACT = "module_interact";

	private const string POSITION_TIMER = "FarmOneStrokeShovelPosition";

	private const string POSITION_VERIFY_TIMER = "FarmOneStrokeShovelPositionVerify";

	private const string SHOVEL_ICON = "Assets/Arts/UI/Icon/Interact/tex_dungeon_btn_axe.png";

	private readonly List<InteractItemData> m_Items = new List<InteractItemData>(1);

	private UIBindingBinderWrap<ModuleCommonInteract> m_ModuleInteract;

	private TimerComponent m_Timer;

	private bool m_ButtonVisible;

	private bool m_PositionRefreshPending;

	private bool m_LoggedProjectionBlock;

	private int m_PositionRefreshSerial;

	private int m_RequestedGridX = -1;

	private int m_RequestedGridY = -1;

	private PageFarmOneStrokeOptions FarmOptions => options as PageFarmOneStrokeOptions;

	public override void BindComponent()
	{
		base.BindComponent();
		m_ModuleInteract = new UIBindingBinderWrap<ModuleCommonInteract>("module_interact", bind, this);
	}

	public override void UnBindComponent()
	{
		m_ModuleInteract.Dispose();
		base.UnBindComponent();
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_PositionRefreshPending = true;
		m_LoggedProjectionBlock = false;
		ModuleCommonInteract value = m_ModuleInteract.Value;
		PageFarmOneStrokeOptions farmOptions = FarmOptions;
		if (value != null && farmOptions != null)
		{
			m_Items.Clear();
			m_Items.Add(new InteractItemData
			{
				icon = "Assets/Arts/UI/Icon/Interact/tex_dungeon_btn_axe.png",
				txt_content = farmOptions.buttonText,
				noReddot = true
			});
			value.setData(1, 0, m_Items, OnShovelClicked);
			m_ButtonVisible = true;
			SetButtonVisible(visible: false);
			InputManager.AddKeyListener(EInputKeyType.ETriggerPlayableInteraction, OnGamepadShovel);
			m_Timer.AddTimer("FarmOneStrokeShovelPosition", (float _) =>
			{
				RefreshProjection();
			});
		}
	}

	public override void OnClose()
	{
		InputManager.RemoveKeyListener(EInputKeyType.ETriggerPlayableInteraction, OnGamepadShovel);
		m_Timer?.RemoveTimer("FarmOneStrokeShovelPosition");
		m_Timer?.RemoveTimer("FarmOneStrokeShovelPositionVerify");
		m_PositionRefreshPending = false;
		m_LoggedProjectionBlock = false;
		m_RequestedGridX = -1;
		m_RequestedGridY = -1;
		SetButtonVisible(visible: false);
		base.OnClose();
		m_Items.Clear();
	}

	public override void OnHide()
	{
		m_PositionRefreshPending = true;
		m_LoggedProjectionBlock = false;
		SetButtonVisible(visible: false);
		base.OnHide();
	}

	public void HideShovel()
	{
		m_PositionRefreshPending = false;
		SetButtonVisible(visible: false);
	}

	public void RequestShovelPositionRefresh(int gridX, int gridY)
	{
		m_PositionRefreshPending = true;
		m_LoggedProjectionBlock = false;
		m_RequestedGridX = gridX;
		m_RequestedGridY = gridY;
		m_PositionRefreshSerial++;
	}

	private void OnGamepadShovel(bool pressed)
	{
		if (pressed)
		{
			OnShovelClicked(0);
		}
	}

	private void OnShovelClicked(int index)
	{
		if (index == 0 && isShowed)
		{
			PageFarmOneStrokeOptions farmOptions = FarmOptions;
			if (farmOptions != null && farmOptions.canShovel?.Invoke() == true)
			{
				FarmOptions.onShovel?.Invoke();
				RefreshProjection();
			}
		}
	}

	private void RefreshProjection()
	{
		ModuleCommonInteract value = m_ModuleInteract.Value;
		PageFarmOneStrokeOptions farmOptions = FarmOptions;
		Camera mainCamera = CameraManager.mainCamera;
		if (value != null && farmOptions != null && !(mainCamera == null) && isShowed)
		{
			Func<bool> canShovel = farmOptions.canShovel;
			if (canShovel != null && canShovel() && farmOptions.getWorldPosition != null)
			{
				Vector3 worldPosition = farmOptions.getWorldPosition();
				Vector3 vector = mainCamera.WorldToScreenPoint(worldPosition);
				vector.x += farmOptions.horizontalOffsetPixels;
				RectTransform rectTransform = value.gameObject.transform as RectTransform;
				Camera camera = ((canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas.worldCamera);
				if (rectTransform == null || vector.z <= 0f || vector.x < 0f || vector.x > (float)Screen.width || vector.y < 0f || vector.y > (float)Screen.height || !RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, vector, camera, out var localPoint))
				{
					if (m_PositionRefreshPending && !m_LoggedProjectionBlock)
					{
						m_LoggedProjectionBlock = true;
					}
					if (m_ButtonVisible)
					{
						m_PositionRefreshPending = true;
					}
					SetButtonVisible(visible: false);
					return;
				}
				if (m_PositionRefreshPending)
				{
					value.TryGetFirstItemScreenPosition(camera, out var _);
					_ = rectTransform.anchoredPosition;
					if (!value.TrySetFirstItemPosition(localPoint))
					{
						if (!m_LoggedProjectionBlock)
						{
							m_LoggedProjectionBlock = true;
						}
						SetButtonVisible(visible: false);
						return;
					}
					value.TryGetFirstItemScreenPosition(camera, out var _);
					m_PositionRefreshPending = false;
					m_LoggedProjectionBlock = false;
					m_Timer.RemoveTimer("FarmOneStrokeShovelPositionVerify");
					int serial = m_PositionRefreshSerial;
					Vector2 targetScreen = new Vector2(vector.x, vector.y);
					m_Timer.AddTimerOnce("FarmOneStrokeShovelPositionVerify", (float _) =>
					{
						LogPositionVerification(serial, worldPosition, targetScreen);
					}, 0.3f);
				}
				SetButtonVisible(visible: true);
				return;
			}
		}
		if (m_ButtonVisible)
		{
			m_PositionRefreshPending = true;
		}
		SetButtonVisible(visible: false);
	}

	private void LogPositionVerification(int serial, Vector3 worldPosition, Vector2 originalWorldScreen)
	{
		if (serial == m_PositionRefreshSerial)
		{
			ModuleCommonInteract value = m_ModuleInteract.Value;
			Camera mainCamera = CameraManager.mainCamera;
			Camera uiCamera = ((canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas.worldCamera);
			Vector2 screenPosition = Vector2.zero;
			_ = value?.TryGetFirstItemScreenPosition(uiCamera, out screenPosition) ?? false;
			Vector3 vector = ((mainCamera != null) ? mainCamera.WorldToScreenPoint(worldPosition) : Vector3.zero);
			vector.x += FarmOptions?.horizontalOffsetPixels ?? 0f;
		}
	}

	private void SetButtonVisible(bool visible)
	{
		if (m_ButtonVisible != visible)
		{
			m_ButtonVisible = visible;
			m_ModuleInteract.Value?.SetVisible(visible);
		}
	}
}
