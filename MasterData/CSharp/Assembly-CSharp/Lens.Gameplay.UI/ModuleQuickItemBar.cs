using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI;

public class ModuleQuickItemBar : UIModule
{
	private LTableView m_cellQuickItemBarTableView;

	private TableComponent<CellQuickItemBar> m_cellQuickItemBarTableComponent;

	private LButton m_closeBtn;

	private LButton m_bagBtn;

	private UINavigationBinding m_navBinding;

	private PageMainCity m_pageMainCity;

	private int m_addShortKeyFlagTimerId;

	private bool m_inputActionBindingInitialized;

	private bool m_gamepadQuickItemBarInputActive;

	private Dictionary<int, EInputKeyType> m_cellQuickItemIndex2EInputKeyType = new Dictionary<int, EInputKeyType>
	{
		[0] = EInputKeyType.EMainNumber1,
		[1] = EInputKeyType.EMainNumber2,
		[2] = EInputKeyType.EMainNumber3,
		[3] = EInputKeyType.EMainNumber4,
		[4] = EInputKeyType.EMainNumber5,
		[5] = EInputKeyType.EMainNumber6
	};

	private Dictionary<int, InputManager.KeyCallback> m_cellQuickItemIndex2ShortcutKeyCallback = new Dictionary<int, InputManager.KeyCallback>();

	private int m_refreshCellCdViewTimerId = -1;

	public Animation moduleAnim { get; private set; }

	public bool isShow { get; private set; }

	public int hideAnimTimerId { get; private set; } = -1;

	private void InitBindComponents()
	{
		moduleAnim = bind.GetComponent<Animation>("moduleAnim");
		m_navBinding = bind.GetComponent<UINavigationBinding>("navBinding");
		m_cellQuickItemBarTableView = bind.GetComponent<LTableView>("cellQuickItemBarTableView");
		m_cellQuickItemBarTableComponent = AddComponent<TableComponent<CellQuickItemBar>>();
		m_closeBtn = bind.GetComponent<LButton>("closeBtn");
		m_bagBtn = bind.GetComponent<LButton>("bagBtn");
		LTableView cellQuickItemBarTableView = m_cellQuickItemBarTableView;
		cellQuickItemBarTableView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(cellQuickItemBarTableView.cellOnUseDelegate, new CellOnUseDelegate(OnAddCellQuickItemBarTableView));
		m_closeBtn.onClick.AddListener(OnClickCloseBtn);
		m_bagBtn.onClick.AddListener(OnClickBagBtn);
	}

	private void DisposeBindComponents()
	{
		moduleAnim = null;
		m_cellQuickItemBarTableView = null;
		m_cellQuickItemBarTableComponent = null;
		m_closeBtn.onClick.RemoveAllListeners();
		m_bagBtn.onClick.RemoveAllListeners();
	}

	private void InitFields()
	{
		m_pageMainCity = UIManager.GetPage("pageMainCity") as PageMainCity;
		m_addShortKeyFlagTimerId = -1;
		m_inputActionBindingInitialized = false;
	}

	private void DisposeFields()
	{
		m_pageMainCity = null;
		TimerMgr.instance.Stop(m_addShortKeyFlagTimerId);
		m_addShortKeyFlagTimerId = -1;
	}

	public override void Created()
	{
		InitBindComponents();
		InitFields();
		InitRefreshPage();
	}

	public override void OnPreOpen()
	{
		gameObject.TrySetActive(isActive: false);
		RegisterShortCutKey();
		RegisterEvents();
		RefreshPage();
		AddShortKeyFlag();
		m_navBinding.navigationEnabled = false;
		GamepadInputSetIsQuickItemBar(isQuickItemBar: false);
	}

	public override void OnClose()
	{
		HideSelfWithoutAudio();
		UnregisterShortCutKey();
		UnRegisterEvents();
		TimerMgr.instance.Stop(m_addShortKeyFlagTimerId);
		m_addShortKeyFlagTimerId = -1;
	}

	public override void Destroy()
	{
		base.Destroy();
		DisposeBindComponents();
		DisposeFields();
		GamepadInputSetIsQuickItemBar(isQuickItemBar: false);
		AzurWorld.QuickItemMgr?.SetQuickItemBarShown(this, isShown: false);
		DisposeRefreshPage();
	}

	private void RegisterEvents()
	{
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnBagChange);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.ShortcutDataSync, OnShortcutDataSync);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnBagChange);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.ShortcutDataSync, OnShortcutDataSync);
	}

	private void OnBagChange(EBagEvent EBagEvent, VarList varList)
	{
		RefreshPage();
	}

	private void OnShortcutDataSync(EBagEvent EBagEvent, VarList varList)
	{
		RefreshPage();
	}

	private void RegisterShortCutKey()
	{
		foreach (KeyValuePair<int, EInputKeyType> item in m_cellQuickItemIndex2EInputKeyType)
		{
			int cellQuickItemIndex = item.Key;
			m_cellQuickItemIndex2ShortcutKeyCallback.set_Item(cellQuickItemIndex, (InputManager.KeyCallback)((bool isPress) =>
			{
				OnClickCellQuickItemBar(cellQuickItemIndex);
			}));
			EInputKeyType value = item.Value;
			InputManager.KeyCallback callback = m_cellQuickItemIndex2ShortcutKeyCallback.get_Item(cellQuickItemIndex);
			InputManager.AddKeyListener(value, callback);
		}
		InputManager.AddKeyListener(EInputKeyType.EMainQuickItemBar, OnClickMainQuickItemBar);
		InputManager.AddKeyListener(EInputKeyType.EMainNumber7, OnClickQuickItemBagBtn);
	}

	private void UnregisterShortCutKey()
	{
		foreach (KeyValuePair<int, EInputKeyType> item in m_cellQuickItemIndex2EInputKeyType)
		{
			int key = item.Key;
			InputManager.KeyCallback callback = m_cellQuickItemIndex2ShortcutKeyCallback.get_Item(key);
			InputManager.RemoveKeyListener(item.Value, callback);
		}
		InputManager.RemoveKeyListener(EInputKeyType.EMainQuickItemBar, OnClickMainQuickItemBar);
		InputManager.RemoveKeyListener(EInputKeyType.EMainNumber7, OnClickQuickItemBagBtn);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	private void InitRefreshPage()
	{
		m_refreshCellCdViewTimerId = TimerMgr.instance.Repeat((float deltaTime) =>
		{
			UpdateRefreshCellCd();
		}, 0.1f);
	}

	private void DisposeRefreshPage()
	{
		TimerMgr.instance.Stop(m_refreshCellCdViewTimerId);
		m_refreshCellCdViewTimerId = -1;
	}

	private void UpdateRefreshCellCd()
	{
	}

	private void RefreshPage()
	{
		if (m_cellQuickItemBarTableComponent.Count() != 6)
		{
			m_cellQuickItemBarTableView.totalCount = 6;
			m_cellQuickItemBarTableView.ReloadData();
			return;
		}
		foreach (CellQuickItemBar item in m_cellQuickItemBarTableComponent)
		{
			int cellIndex = item.GetCellIndex();
			int quickItemBarShortcut = cellIndex + 1;
			int itemIdOfQuickItemBarByShortcut = AzurWorld.BagMgr.GetItemIdOfQuickItemBarByShortcut(quickItemBarShortcut);
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(itemIdOfQuickItemBarByShortcut);
			item.RefreshCell(cellIndex, itemIdOfQuickItemBarByShortcut, itemNumByItemId, OnClickCellQuickItemBar);
		}
	}

	private void OnAddCellQuickItemBarTableView(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellQuickItemBar cellQuickItemBar = m_cellQuickItemBarTableComponent.Spawn(go, id);
		int quickItemBarShortcut = id + 1;
		int itemIdOfQuickItemBarByShortcut = AzurWorld.BagMgr.GetItemIdOfQuickItemBarByShortcut(quickItemBarShortcut);
		int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(itemIdOfQuickItemBarByShortcut);
		cellQuickItemBar.RefreshCell(id, itemIdOfQuickItemBarByShortcut, itemNumByItemId, OnClickCellQuickItemBar);
	}

	private void AddShortKeyFlag()
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			return;
		}
		m_addShortKeyFlagTimerId = TimerMgr.instance.Repeat((float DeltaTime) =>
		{
			if (m_cellQuickItemBarTableComponent.Count() == m_cellQuickItemBarTableView.totalCount)
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainQuickItemBar", 5, m_closeBtn.gameObject.transform as RectTransform, new Vector2(0f, 50f), LuaCallMode.Self);
				foreach (CellQuickItemBar item in m_cellQuickItemBarTableComponent)
				{
					LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, (item.GetCellIndex() + 1).ToString(), 5, item.gameObject.transform as RectTransform, new Vector2(0f, -87f), LuaCallMode.Self);
				}
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "7", 5, m_bagBtn.gameObject.transform as RectTransform, new Vector2(0f, -67f), LuaCallMode.Self);
				TimerMgr.instance.Stop(m_addShortKeyFlagTimerId);
			}
		}, 0.1f);
	}

	public void ShowSelf()
	{
		gameObject.TrySetActive(isActive: true);
		AzurWorld.QuickItemMgr.AddPageMainCityModuleHideReason(QuickItemManager.EPageMainCityModuleHideReason.ShowModuleQuickItemBar);
		if (!m_inputActionBindingInitialized)
		{
			if (m_pageMainCity != null && m_pageMainCity.inputActionBinding != null)
			{
				m_pageMainCity.inputActionBinding.ResetData();
			}
			m_inputActionBindingInitialized = true;
		}
		m_navBinding.navigationEnabled = true;
		GamepadInputSetIsQuickItemBar(isQuickItemBar: true);
		isShow = true;
		AzurWorld.QuickItemMgr.SetQuickItemBarShown(this, isShown: true);
		AzurWorld.QuickItemMgr.PlayAudio("Play_SFX_System_HotBar_Show");
		ExternalManager.DispatchEvent(EExternalEventType.QuickItemBarShow);
	}

	public void HideSelf()
	{
		HideSelf(playHideAudio: true);
	}

	private void HideSelfWithoutAudio()
	{
		HideSelf(playHideAudio: false);
	}

	private void HideSelf(bool playHideAudio)
	{
		isShow = false;
		m_navBinding.navigationEnabled = false;
		if (hideAnimTimerId > 0)
		{
			GamepadInputSetIsQuickItemBar(isQuickItemBar: false);
			return;
		}
		AzurWorld.QuickItemMgr.SetQuickItemBarShown(this, isShown: false);
		moduleAnim.Play("anim_quickitembar_out");
		hideAnimTimerId = TimerMgr.instance.Once((float deltaTime) =>
		{
			if (gameObject != null)
			{
				gameObject.TrySetActive(isActive: false);
			}
			if (playHideAudio)
			{
				PlayHideAudio();
			}
			AzurWorld.QuickItemMgr.RemovePageMainCityModuleHideReason(QuickItemManager.EPageMainCityModuleHideReason.ShowModuleQuickItemBar);
			hideAnimTimerId = -1;
			GamepadInputSetIsQuickItemBar(isQuickItemBar: false);
		}, 0.167f);
	}

	private void PlayHideAudio()
	{
		AzurWorld.QuickItemMgr.PlayAudio("Play_SFX_System_HotBar_Hide");
	}

	public void RefreshNavigation()
	{
		if (!isShow && m_navBinding.navigationEnabled)
		{
			m_navBinding.navigationEnabled = false;
		}
		else if (isShow && !m_navBinding.navigationEnabled)
		{
			m_navBinding.navigationEnabled = true;
		}
	}

	private void OnClickMainQuickItemBar(bool isPress)
	{
		if (isPress)
		{
			AzurWorld.QuickItemMgr.isClickMainQuickItemBar = true;
		}
	}

	private void OnClickQuickItemBagBtn(bool isPress)
	{
		if (isPress)
		{
			UIManager.Open("PageQuickItemBag");
		}
	}

	private void OnClickCellQuickItemBar(int cellIndex, bool allowGamepad)
	{
		if (isShow && (allowGamepad || !InputManager.IsEnableGamePad))
		{
			int itemIdOfQuickItemBarByShortcut = AzurWorld.BagMgr.GetItemIdOfQuickItemBarByShortcut(cellIndex + 1);
			if (itemIdOfQuickItemBarByShortcut > 0)
			{
				int type = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemIdOfQuickItemBarByShortcut).type;
				AzurWorld.QuickItemMgr.UseQuickItem(type, itemIdOfQuickItemBarByShortcut);
			}
		}
	}

	private void OnClickCellQuickItemBar(int cellIndex)
	{
		OnClickCellQuickItemBar(cellIndex, allowGamepad: false);
	}

	private void OnClickCloseBtn()
	{
		if (!InputManager.IsEnableGamePad || isShow)
		{
			AzurWorld.QuickItemMgr.isClickMainQuickItemBar = true;
			if (UIManager.GetPage(UIPageName.pageMainCity) is PageMainCity pageMainCity)
			{
				pageMainCity.RefreshToggleAnim(open: true);
			}
		}
	}

	private void OnClickBagBtn()
	{
		if (!InputManager.IsEnableGamePad || isShow)
		{
			UIManager.Open("PageQuickItemBag");
		}
	}

	public void OnPageTopChange(bool isTop)
	{
		if (isShow)
		{
			GamepadInputSetIsQuickItemBar(isTop);
		}
	}

	private void GamepadInputSetIsQuickItemBar(bool isQuickItemBar)
	{
		if (UIManager.IsPageShowed(UIPageName.pagePhoto))
		{
			return;
		}
		bool flag = isQuickItemBar && InputManager.IsEnableGamePad;
		if (m_gamepadQuickItemBarInputActive != flag)
		{
			m_gamepadQuickItemBarInputActive = flag;
			InputManager.SetLStickNavigationEnable(!flag);
			if (flag)
			{
				InputManager.AddLeftInsertKeyListener(EInputKeyType.EGamepadUI_DpadUp, OnGamepadDpadInput);
				InputManager.AddLeftInsertKeyListener(EInputKeyType.EGamepadUI_DpadDown, OnGamepadDpadInput);
				InputManager.AddLeftInsertKeyListener(EInputKeyType.EGamepadUI_DpadLeft, OnGamepadDpadInput);
				InputManager.AddLeftInsertKeyListener(EInputKeyType.EGamepadUI_DpadRight, OnGamepadDpadInput);
				InputManager.AddLeftInsertKeyListener(EInputKeyType.EMainQuickItemBarSubmit, OnGamepadClickCell);
				InputManager.AddLeftInsertKeyListener(EInputKeyType.EMainQuickItemBarCancel, OnCancel);
			}
			else
			{
				InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EGamepadUI_DpadUp, OnGamepadDpadInput);
				InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EGamepadUI_DpadDown, OnGamepadDpadInput);
				InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EGamepadUI_DpadLeft, OnGamepadDpadInput);
				InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EGamepadUI_DpadRight, OnGamepadDpadInput);
				InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EMainQuickItemBarSubmit, OnGamepadClickCell);
				InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EMainQuickItemBarCancel, OnCancel);
			}
		}
	}

	private void OnGamepadDpadInput(bool isPressed)
	{
	}

	private void OnCancel(bool isPressed)
	{
		OnClickCloseBtn();
	}

	private void OnGamepadClickCell(bool isPress)
	{
		if (!isShow || UIManager.GetTopPage(EUIGroup.Stack) != m_pageMainCity || EventSystem.current == null)
		{
			return;
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if (currentSelectedGameObject == null)
		{
			return;
		}
		foreach (CellQuickItemBar item in m_cellQuickItemBarTableComponent)
		{
			if (currentSelectedGameObject.transform.IsChildOf(item.gameObject.transform))
			{
				int cellIndex = item.GetCellIndex();
				OnClickCellQuickItemBar(cellIndex, allowGamepad: true);
				break;
			}
		}
	}
}
