using System;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI;

[CSPage("pageCommonClothPainting")]
public class PageCommonClothPainting : Page, IEscSystem, IUISystem, IUpdateSystem
{
	private const string PATH_SPINE = "path_spine";

	private const string ON_CLICK_BG = "onClick_bg";

	private const string ON_CLICK_CLOSE = "onClick_close";

	private const string GO_SPINE = "go_spine";

	private const string IMG_ILLUSTRATION = "img_illustration";

	private const string GO_ILLUSTRATION = "go_illustration";

	private LPaintingScalerBinderWrap<string> m_pathSpine;

	private LButtonBinderWrap<UnityAction> m_onClickBg;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private GameObjectBinderWrapBool m_goSpine;

	private LImageBinderWrap<string> m_imgIllustration;

	private GameObjectBinderWrapBool m_goIllustration;

	private Action m_closeCallback;

	private bool m_isShortcutVisible;

	private float m_lastGamepadActiveTime;

	private float m_updateTimer;

	private const float UPDATE_INTERVAL = 0.2f;

	private const float HIDE_DELAY = 3f;

	private const string MAIN_GROUP = "MainGroup";

	public override void BindComponent()
	{
		base.BindComponent();
		m_pathSpine = new LPaintingScalerBinderWrap<string>("path_spine", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_goSpine = new GameObjectBinderWrapBool("go_spine", bind);
		m_imgIllustration = new LImageBinderWrap<string>("img_illustration", bind);
		m_goIllustration = new GameObjectBinderWrapBool("go_illustration", bind);
	}

	public override void Created()
	{
		m_onClickBg.Add = OnClickClose;
		m_onClickClose.Add = OnClickClose;
		if (options is PageCommonClothPaintingParams pageCommonClothPaintingParams)
		{
			m_closeCallback = pageCommonClothPaintingParams.closeCallback;
			Show(pageCommonClothPaintingParams.clothingId);
		}
		else
		{
			MJLog.LogError("pageCommonClothPainting 参数错误");
			UIManager.Close<PageCommonClothPainting>();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		SingletonMono<InputManager>.Instance.OnGamepadAnyKeyPressed += OnGamepadKeyPressed;
		InitGamepadShortcut();
	}

	public void OnUpdate(float time)
	{
		m_updateTimer += Time.deltaTime;
		if (!(m_updateTimer < 0.2f))
		{
			m_updateTimer = 0f;
			if (m_isShortcutVisible && Time.time - m_lastGamepadActiveTime > 3f)
			{
				m_isShortcutVisible = false;
				inputActionBinding.inputIconEnabled = false;
				DispatchBottomCutsGroup(null);
			}
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		SingletonMono<InputManager>.Instance.OnGamepadAnyKeyPressed -= OnGamepadKeyPressed;
		m_isShortcutVisible = false;
		DispatchBottomCutsGroup(null);
	}

	private void OnGamepadKeyPressed(InputControl control)
	{
		m_lastGamepadActiveTime = Time.time;
		if (!m_isShortcutVisible)
		{
			m_isShortcutVisible = true;
			inputActionBinding.inputIconEnabled = true;
			DispatchBottomCutsGroup("MainGroup");
		}
	}

	private void InitGamepadShortcut()
	{
		m_lastGamepadActiveTime = Time.time;
		m_isShortcutVisible = true;
		inputActionBinding.inputIconEnabled = true;
		DispatchBottomCutsGroup("MainGroup");
	}

	private void DispatchBottomCutsGroup(string groupName)
	{
		if (string.IsNullOrEmpty(groupName))
		{
			ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange);
			return;
		}
		BottomGamepadCutsEventArgs arg = new BottomGamepadCutsEventArgs
		{
			moduleOrPageName = name,
			changeGroupName = groupName
		};
		ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, arg);
	}

	private void OnClickClose()
	{
		if (m_closeCallback != null)
		{
			m_closeCallback();
		}
		UIManager.Close<PageCommonClothPainting>();
	}

	public void Show(int clothingId)
	{
		gameObject.SetActive(value: true);
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
		string value = data.illustrationSpine.SafeGetData(0);
		string value2 = data.illustration.SafeGetData(0);
		if (!string.IsNullOrEmpty(value))
		{
			m_pathSpine.Value = value;
			m_goSpine.Value = true;
			m_goIllustration.Value = false;
		}
		else
		{
			m_imgIllustration.Value = value2;
			m_goSpine.Value = false;
			m_goIllustration.Value = true;
		}
	}

	public void OnEsc()
	{
		OnClickClose();
	}
}
