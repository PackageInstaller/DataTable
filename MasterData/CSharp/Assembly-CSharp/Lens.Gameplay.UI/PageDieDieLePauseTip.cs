using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageDieDieLePauseTip")]
public class PageDieDieLePauseTip : Page, IEscSystem, IUISystem, IModuleEventSystem<EModuleCommonTipEvent>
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

		public static string txt_restart = "txt_restart";

		public static string onClick_restart = "onClick_restart";

		public static string txt_quit = "txt_quit";

		public static string onClick_quit = "onClick_quit";

		public static string txt_continue = "txt_continue";

		public static string onClick_continue = "onClick_continue";
	}

	private bool m_noMoreShow;

	private ModuleCommonTip m_CommonTipModule;

	private TableComponent<CellIconBag> m_ItemList;

	private TextMeshProUGUI m_txtOption;

	private RectTransform tsf_content;

	public override void Created()
	{
		m_CommonTipModule = AddModule<ModuleCommonTip, GameObject>(this, bind.GetComponent<RectTransform>(Const.rect_moduleCommonTipSmall).gameObject);
		m_ItemList = AddComponent<TableComponent<CellIconBag>>();
		m_txtOption = bind.GetComponent<LTextMeshProUGUI>(Const.txt_showNoMoreOption);
		tsf_content = bind.GetComponent<RectTransform>(Const.tsf_content);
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
		bind.SetAction(Const.onClick_restart, OnClick_Restart);
		bind.SetAction(Const.onClick_quit, OnClick_Quit);
		bind.SetAction(Const.onClick_continue, OnClick_Continue);
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	private void onClick_NoMoreShow()
	{
		m_noMoreShow = !m_noMoreShow;
		bind.SetBool(Const.go_showNoMore, m_noMoreShow);
	}

	public override void OnClose()
	{
		if (options is PageDieDieLePauseTipParams { pageClosedCallback: { } pageClosedCallback })
		{
			pageClosedCallback();
		}
		OnCloseCallback();
	}

	public void OnEsc()
	{
		if (!InputManager.IsEnableGamePad)
		{
			OnClick_Close();
		}
	}

	public override void Destroy()
	{
		m_CommonTipModule = null;
		m_ItemList?.Clear();
		m_ItemList = null;
		base.Destroy();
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
		if (options is PageDieDieLePauseTipParams pageDieDieLePauseTipParams)
		{
			tsf_content.anchoredPosition = Vector2.zero;
			m_CommonTipModule.InitModule(options as CommonTipParams);
			bool flag = !string.IsNullOrEmpty(pageDieDieLePauseTipParams.txtContent);
			bind.SetBool(Const.go_content, flag);
			if (flag)
			{
				bind.SetString(Const.txt_content, pageDieDieLePauseTipParams.txtContent);
			}
			bool flag2 = !string.IsNullOrEmpty(pageDieDieLePauseTipParams.txtSubContent);
			bind.SetBool(Const.go_subContent, flag2);
			if (flag2)
			{
				bind.SetString(Const.txt_subContent, pageDieDieLePauseTipParams.txtSubContent);
			}
			bool flag3 = !string.IsNullOrEmpty(pageDieDieLePauseTipParams.txtBottomSubContent);
			bind.SetBool(Const.go_bottomSubContent, flag3);
			if (flag3)
			{
				bind.SetString(Const.txt_bottomSubContent, pageDieDieLePauseTipParams.txtBottomSubContent);
			}
			bool flag4 = pageDieDieLePauseTipParams.showNoMoreType != EShowNoMoreType.None;
			bind.SetBool(Const.go_showNoMoreOption, flag4);
			if (flag4)
			{
				m_noMoreShow = pageDieDieLePauseTipParams.showNoMoreDefaultValue;
				bind.SetBool(Const.go_showNoMore, m_noMoreShow);
				m_txtOption.fontSize = (AppConfigManager.IsPcPlatformForUI ? 18 : 22);
				switch (pageDieDieLePauseTipParams.showNoMoreType)
				{
				case EShowNoMoreType.CurLogin:
					bind.SetString(Const.txt_showNoMoreOption, TDWordsTable.GetValue("ui_plot_skip_noprompts"));
					break;
				case EShowNoMoreType.Today:
					bind.SetString(Const.txt_showNoMoreOption, TDWordsTable.GetValue("ui_systemMessage_07"));
					break;
				case EShowNoMoreType.Custom:
					bind.SetString(Const.txt_showNoMoreOption, pageDieDieLePauseTipParams.customTips);
					break;
				}
			}
			if (pageDieDieLePauseTipParams.overrideSortingOrder > 0)
			{
				bind.SetInt(Const.sortingOrder_page, pageDieDieLePauseTipParams.overrideSortingOrder);
			}
			bool flag5 = pageDieDieLePauseTipParams.itemList != null && pageDieDieLePauseTipParams.itemList.Count > 0;
			bind.SetBool(Const.go_listItem, flag5);
			if (flag5)
			{
				LList lList = bind.Get<LList>(Const.list_item);
				lList.onAddHandler = OnList_AddCell;
				lList.totalCount = pageDieDieLePauseTipParams.itemList.Count;
				lList.ReloadData();
			}
			LBlurBackground component = bind.GetComponent<LBlurBackground>(Const.blurbackground);
			if ((bool)component)
			{
				component.RuntimeUpdateStaticBackgroundState(pageDieDieLePauseTipParams.useStaticBackGround);
			}
			bind.SetString(Const.txt_restart, pageDieDieLePauseTipParams.txtRestart);
			bind.SetString(Const.txt_quit, pageDieDieLePauseTipParams.txtQuit);
			bind.SetString(Const.txt_continue, pageDieDieLePauseTipParams.txtContinue);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(tsf_content);
	}

	private void OnList_AddCell(GameObject go, int index, bool isAnim)
	{
		if (options is PageDieDieLePauseTipParams pageDieDieLePauseTipParams)
		{
			CellIconBag.CellIconBagParams cellIconBagParams = pageDieDieLePauseTipParams.itemList.get_Item(index);
			CellIconBag cellIconBag = m_ItemList.Spawn(go, index);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNum", cellIconBagParams.itemNum);
			luaTable.Set("itemNumTxt", cellIconBagParams.itemNumTxt);
			cellIconBag.scriptObject.DoAction("setGeneralContent", cellIconBagParams.itemType, cellIconBagParams.itemId, luaTable);
			luaTable.Dispose();
		}
	}

	private void OnClick_Close()
	{
		CheckSaveNoMoreOption();
		if (options is PageDieDieLePauseTipParams { closeCallback: { } closeCallback })
		{
			closeCallback();
		}
		UIManager.Close(name);
	}

	private void OnClick_Confirm()
	{
		if (options is PageDieDieLePauseTipParams pageDieDieLePauseTipParams)
		{
			bool flag = true;
			if (pageDieDieLePauseTipParams.showNoMoreType != EShowNoMoreType.None)
			{
				switch (pageDieDieLePauseTipParams.showNoMoreType)
				{
				case EShowNoMoreType.CurLogin:
					if (!string.IsNullOrEmpty(pageDieDieLePauseTipParams.showNoMoreKey))
					{
						AzurWorld.uiCommonDataMgr.CommonTipShowNoMoreRecord.set_Item(pageDieDieLePauseTipParams.showNoMoreKey, m_noMoreShow);
					}
					break;
				case EShowNoMoreType.Today:
					if (m_noMoreShow)
					{
						PlayerPrefsUtility.SetInt(pageDieDieLePauseTipParams.showNoMoreKey, (int)TimeUtility.TimestampOfNextDailyRefresh());
					}
					break;
				case EShowNoMoreType.Custom:
					flag = false;
					if (m_noMoreShow)
					{
						pageDieDieLePauseTipParams.customClosedCallBack?.Invoke();
					}
					else
					{
						pageDieDieLePauseTipParams.confirmCallback?.Invoke();
					}
					break;
				}
			}
			if (flag)
			{
				pageDieDieLePauseTipParams.confirmCallback?.Invoke();
			}
		}
		UIManager.Close(name);
	}

	private void OnClick_Cancel()
	{
		CheckSaveNoMoreOption();
		if (options is PageDieDieLePauseTipParams { cancelCallback: { } cancelCallback })
		{
			cancelCallback();
		}
		UIManager.Close(name);
	}

	private void OnClick_Restart()
	{
		if (options is PageDieDieLePauseTipParams { restartCallback: { } restartCallback })
		{
			restartCallback();
		}
		UIManager.Close(name);
	}

	private void OnClick_Continue()
	{
		if (options is PageDieDieLePauseTipParams { continueCallback: { } continueCallback })
		{
			continueCallback();
		}
		UIManager.Close(name);
	}

	private void OnClick_Quit()
	{
		if (options is PageDieDieLePauseTipParams { quitCallback: { } quitCallback })
		{
			quitCallback();
		}
		UIManager.Close(name);
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args = null)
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
		}
	}

	private void CheckSaveNoMoreOption()
	{
		if (options == null || !(options is PageDieDieLePauseTipParams { showNoMoreType: >EShowNoMoreType.None } pageDieDieLePauseTipParams))
		{
			return;
		}
		switch (pageDieDieLePauseTipParams.showNoMoreType)
		{
		case EShowNoMoreType.CurLogin:
			if (!string.IsNullOrEmpty(pageDieDieLePauseTipParams.showNoMoreKey))
			{
				AzurWorld.uiCommonDataMgr.CommonTipShowNoMoreRecord.set_Item(pageDieDieLePauseTipParams.showNoMoreKey, m_noMoreShow);
			}
			break;
		case EShowNoMoreType.Today:
			if (m_noMoreShow)
			{
				PlayerPrefsUtility.SetInt(pageDieDieLePauseTipParams.showNoMoreKey, (int)TimeUtility.TimestampOfNextDailyRefresh());
			}
			break;
		case EShowNoMoreType.Custom:
			break;
		}
	}
}
