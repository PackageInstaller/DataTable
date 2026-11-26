using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageCommonTip")]
public class PageCommonTip : Page, IEscSystem, IUISystem, IModuleEventSystem<EModuleCommonTipEvent>
{
	protected class Const
	{
		public static string go_content = "go_content";

		public static string txt_content = "txt_content";

		public static string go_subContent = "go_subContent";

		public static string txt_subContent = "txt_subContent";

		public static string go_bottomSubContent = "go_bottomSubContent";

		public static string txt_bottomSubContent = "txt_bottomSubContent";

		public static string go_showNoMoreOption = "go_showNoMoreOption";

		public static string txt_showNoMoreOption = "txt_showNoMoreOption";

		public static string go_showNoMore = "go_showNoMore";

		public static string sortingOrder_page = "sortingOrder_page";

		public static string go_listItem = "go_listItem";

		public static string list_item = "list_item";

		public static string rect_moduleCommonTipSmall = "rect_moduleCommonTipSmall";

		public static string blurbackground = "blurbackground";

		public static string tsf_content = "tsf_content";

		public static string onClick_noMoreShow = "onClick_noMoreShow";
	}

	private bool m_noMoreShow;

	private bool m_bagEventsRegistered;

	private ModuleCommonTip m_CommonTipModule;

	private TableComponent<CellIconBag> m_ItemList;

	private TextMeshProUGUI m_txtOption;

	private RectTransform tsf_content;

	private ScrollRect m_contentScroll;

	private bool m_hasItemList;

	private bool m_isEscAlwaysPressed;

	private const string BOTTOM_GROUP_INSPECT = "Inspect";

	private const string BOTTOM_GROUP_NOBTNBACK = "NoBtnBack";

	public override void Created()
	{
		m_CommonTipModule = AddModule<ModuleCommonTip, GameObject>(this, bind.GetComponent<RectTransform>(Const.rect_moduleCommonTipSmall).gameObject);
		m_ItemList = AddComponent<TableComponent<CellIconBag>>();
		m_txtOption = bind.GetComponent<LTextMeshProUGUI>(Const.txt_showNoMoreOption);
		tsf_content = bind.GetComponent<RectTransform>(Const.tsf_content);
		m_contentScroll = tsf_content.GetComponentInParent<ScrollRect>(includeInactive: true);
		bind.SetBool(Const.go_content, val: false);
		bind.SetBool(Const.go_subContent, val: false);
		bind.SetBool(Const.go_bottomSubContent, val: false);
		bind.SetBool(Const.go_showNoMoreOption, val: false);
		bind.SetBool(Const.go_listItem, val: false);
		m_noMoreShow = false;
		bind.SetBool(Const.go_showNoMore, m_noMoreShow);
	}

	public override void OnPreOpen()
	{
		RefreshPage();
		bind.SetAction(Const.onClick_noMoreShow, onClick_NoMoreShow);
		InputManager.SetGamepadUIInputMap("PageCommonTip", isEnable: true);
		InputAction action = InputManager.GetAction("UI/Cancel");
		action.started += OnCancelActionStateChange;
		action.canceled += OnCancelActionStateChange;
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshContentLayout();
	}

	public override void OnClose()
	{
		UnregisterBagEvents();
		if (options is PageCommonTipParams { pageClosedCallback: { } pageClosedCallback })
		{
			pageClosedCallback();
		}
		OnCloseCallback();
		InputManager.SetGamepadUIInputMap("PageCommonTip", isEnable: false);
		InputAction action = InputManager.GetAction("UI/Cancel");
		action.started -= OnCancelActionStateChange;
		action.canceled -= OnCancelActionStateChange;
	}

	public override void Destroy()
	{
		UnregisterBagEvents();
		m_CommonTipModule = null;
		m_ItemList?.Clear();
		m_ItemList = null;
		base.Destroy();
	}

	public void OnEsc()
	{
		if (!InputManager.IsEnableGamePad)
		{
			OnClick_Close();
		}
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			RefreshPage();
		}
	}

	private void RefreshPage()
	{
		if (options is PageCommonTipParams pageCommonTipParams)
		{
			m_CommonTipModule.InitModule(options as CommonTipParams);
			bool flag = !string.IsNullOrEmpty(pageCommonTipParams.txtContent);
			bind.SetBool(Const.go_content, flag);
			if (flag)
			{
				bind.SetString(Const.txt_content, pageCommonTipParams.txtContent);
			}
			bool flag2 = !string.IsNullOrEmpty(pageCommonTipParams.txtSubContent);
			bind.SetBool(Const.go_subContent, flag2);
			if (flag2)
			{
				bind.SetString(Const.txt_subContent, pageCommonTipParams.txtSubContent);
			}
			bool flag3 = !string.IsNullOrEmpty(pageCommonTipParams.txtBottomSubContent);
			bind.SetBool(Const.go_bottomSubContent, flag3);
			if (flag3)
			{
				bind.SetString(Const.txt_bottomSubContent, pageCommonTipParams.txtBottomSubContent);
			}
			bool flag4 = pageCommonTipParams.showNoMoreType != EShowNoMoreType.None;
			bind.SetBool(Const.go_showNoMoreOption, flag4);
			if (flag4)
			{
				m_noMoreShow = pageCommonTipParams.showNoMoreDefaultValue;
				bind.SetBool(Const.go_showNoMore, m_noMoreShow);
				m_txtOption.fontSize = (AppConfigManager.IsPcPlatformForUI ? 18 : 22);
				if (!string.IsNullOrEmpty(pageCommonTipParams.customTips))
				{
					bind.SetString(Const.txt_showNoMoreOption, pageCommonTipParams.customTips);
				}
				else
				{
					switch (pageCommonTipParams.showNoMoreType)
					{
					case EShowNoMoreType.CurLogin:
						bind.SetString(Const.txt_showNoMoreOption, TDWordsTable.GetValue("ui_plot_skip_noprompts"));
						break;
					case EShowNoMoreType.Today:
						bind.SetString(Const.txt_showNoMoreOption, TDWordsTable.GetValue("ui_systemMessage_07"));
						break;
					case EShowNoMoreType.Custom:
						bind.SetString(Const.txt_showNoMoreOption, pageCommonTipParams.customTips);
						break;
					}
				}
			}
			if (pageCommonTipParams.overrideSortingOrder > 0)
			{
				bind.SetInt(Const.sortingOrder_page, pageCommonTipParams.overrideSortingOrder);
			}
			bool flag5 = pageCommonTipParams.itemList != null && pageCommonTipParams.itemList.Count > 0;
			bind.SetBool(Const.go_listItem, flag5);
			if (flag5)
			{
				LList lList = bind.Get<LList>(Const.list_item);
				lList.onAddHandler = OnList_AddCell;
				lList.onRefreshHandler = OnList_AddCell;
				lList.totalCount = pageCommonTipParams.itemList.Count;
				lList.ReloadData();
			}
			UpdateBagEventRegistration();
			m_hasItemList = flag5;
			if ((bool)inputActionBinding)
			{
				if (m_hasItemList)
				{
					inputActionBinding.SetBottomCutsGroupInitName("Inspect", "Default", bDispatchEvent: true);
				}
				else if (pageCommonTipParams.hideCancel && pageCommonTipParams.hideConfirm && pageCommonTipParams.hideExtra)
				{
					inputActionBinding.SetBottomCutsGroupInitName("NoBtnBack", "Default", bDispatchEvent: true);
				}
			}
			LBlurBackground component = bind.GetComponent<LBlurBackground>(Const.blurbackground);
			if ((bool)component)
			{
				component.RuntimeUpdateStaticBackgroundState(pageCommonTipParams.useStaticBackGround);
			}
		}
		RefreshContentLayout();
	}

	public void SetRuntimeContent(string content)
	{
		if (bind != null)
		{
			if (options is PageCommonTipParams pageCommonTipParams)
			{
				pageCommonTipParams.txtContent = content;
			}
			bool flag = !string.IsNullOrEmpty(content);
			bind.SetBool(Const.go_content, flag);
			if (flag)
			{
				bind.SetString(Const.txt_content, content);
			}
			RefreshContentLayout();
		}
	}

	private void RefreshContentLayout()
	{
		if (!(m_contentScroll == null) && !(m_contentScroll.content == null))
		{
			m_contentScroll.StopMovement();
			RectTransform content = m_contentScroll.content;
			RectTransform rectTransform = ((m_contentScroll.viewport != null) ? m_contentScroll.viewport : tsf_content);
			LayoutRebuilder.ForceRebuildLayoutImmediate(content);
			float y = ((content.rect.height > rectTransform.rect.height) ? 1f : 0.5f);
			Vector2 anchorMin = content.anchorMin;
			Vector2 anchorMax = content.anchorMax;
			Vector2 pivot = content.pivot;
			anchorMin.y = y;
			anchorMax.y = y;
			pivot.y = y;
			content.anchorMin = anchorMin;
			content.anchorMax = anchorMax;
			content.pivot = pivot;
			content.anchoredPosition = Vector2.zero;
		}
	}

	private void OnList_AddCell(GameObject go, int index, bool isAnim)
	{
		if (options is PageCommonTipParams pageCommonTipParams)
		{
			CellIconBag.CellIconBagParams cellIconBagParams = pageCommonTipParams.itemList.get_Item(index);
			CellIconBag cellIconBag = m_ItemList.Spawn(go, index);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNum", cellIconBagParams.itemNum);
			luaTable.Set("itemNumTxt", cellIconBagParams.itemNumTxt);
			cellIconBag.scriptObject.DoAction("setGeneralContent", cellIconBagParams.itemType, cellIconBagParams.itemId, luaTable);
			luaTable.Dispose();
		}
	}

	private void UpdateBagEventRegistration()
	{
		bool flag = options is PageCommonTipParams { refreshItemNumFromBag: not false, itemList: not null } pageCommonTipParams && pageCommonTipParams.itemList.Count > 0;
		if (flag != m_bagEventsRegistered)
		{
			if (flag)
			{
				AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESyncBagInfo, OnItemOrCurrencyRefresh);
				AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnItemOrCurrencyRefresh);
			}
			else
			{
				AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESyncBagInfo, OnItemOrCurrencyRefresh);
				AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnItemOrCurrencyRefresh);
			}
			m_bagEventsRegistered = flag;
		}
	}

	private void UnregisterBagEvents()
	{
		if (m_bagEventsRegistered)
		{
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESyncBagInfo, OnItemOrCurrencyRefresh);
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnItemOrCurrencyRefresh);
			m_bagEventsRegistered = false;
		}
	}

	private void OnItemOrCurrencyRefresh(EPlayerEvent id, VarList args)
	{
		if (bind == null || !(options is PageCommonTipParams { refreshItemNumFromBag: not false, itemList: not null } pageCommonTipParams) || pageCommonTipParams.itemList.Count <= 0)
		{
			return;
		}
		if (pageCommonTipParams.onItemNumRefresh != null)
		{
			pageCommonTipParams.onItemNumRefresh(pageCommonTipParams.itemList);
		}
		else
		{
			foreach (CellIconBag.CellIconBagParams item in pageCommonTipParams.itemList)
			{
				item.itemNum = AzurWorld.ItemMgr.GetItemNum(item.itemType, item.itemId);
			}
		}
		LList lList = bind.Get<LList>(Const.list_item);
		for (int i = 0; i < pageCommonTipParams.itemList.Count; i++)
		{
			lList.RefreshItemByIndex(i);
		}
	}

	private void OnClick_Close()
	{
		CheckSaveNoMoreOption();
		if (options is PageCommonTipParams { closeCallback: { } closeCallback })
		{
			closeCallback();
		}
		UIManager.Close(name);
	}

	private void OnClick_Confirm()
	{
		bool flag = true;
		if (options is PageCommonTipParams pageCommonTipParams)
		{
			flag = pageCommonTipParams.autoClose;
			bool flag2 = true;
			if (pageCommonTipParams.showNoMoreType != EShowNoMoreType.None)
			{
				switch (pageCommonTipParams.showNoMoreType)
				{
				case EShowNoMoreType.CurLogin:
					if (!string.IsNullOrEmpty(pageCommonTipParams.showNoMoreKey))
					{
						AzurWorld.uiCommonDataMgr.CommonTipShowNoMoreRecord.set_Item(pageCommonTipParams.showNoMoreKey, m_noMoreShow);
					}
					break;
				case EShowNoMoreType.Today:
					if (m_noMoreShow)
					{
						PlayerPrefsUtility.SetInt(pageCommonTipParams.showNoMoreKey, (int)TimeUtility.TimestampOfNextDailyRefresh());
					}
					break;
				case EShowNoMoreType.Custom:
					flag2 = false;
					if (m_noMoreShow)
					{
						pageCommonTipParams.customClosedCallBack?.Invoke();
					}
					else
					{
						pageCommonTipParams.confirmCallback?.Invoke();
					}
					break;
				}
			}
			if (flag2)
			{
				pageCommonTipParams.confirmCallback?.Invoke();
			}
		}
		if (flag)
		{
			UIManager.Close(name);
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickConfirm:
			OnClick_Confirm();
			break;
		case EModuleCommonTipEvent.ClickCancel:
			OnClick_Cancel();
			break;
		case EModuleCommonTipEvent.ClickClose:
			OnClick_Close();
			break;
		case EModuleCommonTipEvent.ClickBg:
			OnClick_Close();
			break;
		case EModuleCommonTipEvent.ClickExtra:
			OnClick_Extra();
			break;
		}
	}

	private void onClick_NoMoreShow()
	{
		m_noMoreShow = !m_noMoreShow;
		bind.SetBool(Const.go_showNoMore, m_noMoreShow);
	}

	private void OnClick_Extra()
	{
		if (options is PageCommonTipParams { extraCallback: { } extraCallback })
		{
			extraCallback();
		}
		UIManager.Close(name);
	}

	private void OnClick_Cancel()
	{
		if (!InputManager.IsEnableGamePad || !m_isEscAlwaysPressed)
		{
			CheckSaveNoMoreOption();
			if (options is PageCommonTipParams { cancelCallback: { } cancelCallback })
			{
				cancelCallback();
			}
			UIManager.Close(name);
		}
	}

	private void CheckSaveNoMoreOption()
	{
		if (options == null || !(options is PageCommonTipParams { showNoMoreType: >EShowNoMoreType.None } pageCommonTipParams))
		{
			return;
		}
		switch (pageCommonTipParams.showNoMoreType)
		{
		case EShowNoMoreType.CurLogin:
			if (!string.IsNullOrEmpty(pageCommonTipParams.showNoMoreKey))
			{
				AzurWorld.uiCommonDataMgr.CommonTipShowNoMoreRecord.set_Item(pageCommonTipParams.showNoMoreKey, m_noMoreShow);
			}
			break;
		case EShowNoMoreType.Today:
			if (m_noMoreShow)
			{
				PlayerPrefsUtility.SetInt(pageCommonTipParams.showNoMoreKey, (int)TimeUtility.TimestampOfNextDailyRefresh());
			}
			break;
		case EShowNoMoreType.Custom:
			break;
		}
	}

	private void OnKeyEventCommonTipShowItemDetail(bool isPress)
	{
		if (!isPress || !m_hasItemList)
		{
			return;
		}
		GameObject currentSelectedGameObject = GamepadUtility.GetCurrentSelectedGameObject();
		if (!(currentSelectedGameObject != null))
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellIconBag> cell in m_ItemList.GetCells())
		{
			if (currentSelectedGameObject.transform.IsChildOf(cell.Key.transform))
			{
				cell.Value.scriptObject.DoAction("doClickAction");
				break;
			}
		}
	}

	private void OnCancelActionStateChange(InputAction.CallbackContext context)
	{
		if (InputManager.IsEnableGamePad)
		{
			if (context.started)
			{
				m_isEscAlwaysPressed = !(context.control is ButtonControl buttonControl) || !buttonControl.wasPressedThisFrame;
			}
			else if (context.canceled)
			{
				m_isEscAlwaysPressed = false;
			}
		}
		else
		{
			m_isEscAlwaysPressed = false;
		}
	}
}
