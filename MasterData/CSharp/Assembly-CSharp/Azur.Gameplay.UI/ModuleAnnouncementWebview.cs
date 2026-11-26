using System;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Azur.Gameplay.UI;

public class ModuleAnnouncementWebview : UIModule, IAnnouncementModule, IUpdateSystem
{
	private const string MODULE_WEBVIEW = "moduleWebview";

	private RectTransform m_moduleWebviewRect;

	private const float GAMEPAD_SCROLL_SPEED = 1000f;

	private WebView m_moduleWebview;

	private Action<string> messageHandler;

	private Vector2 m_gamepadScrollValue;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleWebviewRect = bind.GetComponent<RectTransform>("moduleWebview");
	}

	public override void Created()
	{
		if (m_moduleWebviewRect != null)
		{
			m_moduleWebview = AddModule<WebView, GameObject>(this, m_moduleWebviewRect.gameObject);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		ClearGamepadScroll();
		InputManager.AddAxisListener(InputManager.EInputAxisType.ECommonScrollText, OnGamepadScroll);
	}

	public override void OnHide()
	{
		ClearGamepadScroll();
		base.OnHide();
	}

	public override void OnClose()
	{
		ClearGamepadScroll();
		base.OnClose();
	}

	public void OnUpdate(float time)
	{
		if (!bShow || !InputManager.IsEnableGamePad || !(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || pageAreaState.pageName != GetParentPageName() || pageAreaState.areaName != "Default")
		{
			m_gamepadScrollValue = Vector2.zero;
		}
		else if (m_gamepadScrollValue != Vector2.zero)
		{
			m_moduleWebview?.Scroll(m_gamepadScrollValue * 1000f * time);
		}
	}

	private void OnGamepadScroll(Vector2 axis)
	{
		float defaultDeadzoneMin = InputSystem.settings.defaultDeadzoneMin;
		m_gamepadScrollValue = new Vector2((Mathf.Abs(axis.x) > defaultDeadzoneMin) ? axis.x : 0f, (Mathf.Abs(axis.y) > defaultDeadzoneMin) ? (0f - axis.y) : 0f);
	}

	private void ClearGamepadScroll()
	{
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.ECommonScrollText, OnGamepadScroll);
		m_gamepadScrollValue = Vector2.zero;
	}

	public void refresh()
	{
		m_moduleWebview?.setResolution(1f);
		m_moduleWebview?.showLoading(isShowLoading: false);
		if (messageHandler == null)
		{
			messageHandler = onMessageHandler;
		}
		m_moduleWebview?.setMessageHandler(messageHandler);
	}

	public void InitData(AnnouncementDataBase data)
	{
		string content = data.GetContent();
		if (content.IndexOf(":") == -1)
		{
			int num = content.IndexOf(".");
			if (num == -1 || num <= 1)
			{
				return;
			}
		}
		m_moduleWebview?.setUrl(content);
	}

	private void onMessageHandler(string message)
	{
	}
}
