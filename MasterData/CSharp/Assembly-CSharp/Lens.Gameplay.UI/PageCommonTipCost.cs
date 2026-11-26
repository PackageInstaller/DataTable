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
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageCommonTipCost")]
public class PageCommonTipCost : Page, IEscSystem, IUISystem, IModuleEventSystem<EModuleCommonTipEvent>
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

		public static string onClick_noMoreShow = "onClick_noMoreShow";
	}

	private bool m_noMoreShow;

	private ModuleCommonTip m_CommonTipModule;

	private TableComponent<CellIconBag> m_ItemList;

	private TextMeshProUGUI m_txtOption;

	public override void Created()
	{
		m_CommonTipModule = AddModule<ModuleCommonTip, GameObject>(this, bind.GetComponent<RectTransform>(Const.rect_moduleCommonTipSmall).gameObject);
		m_ItemList = AddComponent<TableComponent<CellIconBag>>();
		m_txtOption = bind.GetComponent<LTextMeshProUGUI>(Const.txt_showNoMoreOption);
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
	}

	public override void OnClose()
	{
		m_ItemList?.Clear();
		if (options is PageCommonTipCostParams { pageClosedCallback: { } pageClosedCallback })
		{
			pageClosedCallback();
		}
		OnCloseCallback();
	}

	public override void Destroy()
	{
		m_CommonTipModule = null;
		m_ItemList = null;
		base.Destroy();
	}

	public void OnEsc()
	{
		OnClick_Close();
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
		if (!(options is PageCommonTipCostParams pageCommonTipCostParams))
		{
			return;
		}
		m_CommonTipModule.InitModule(options as CommonTipParams);
		bool flag = !string.IsNullOrEmpty(pageCommonTipCostParams.txtContent);
		bind.SetBool(Const.go_content, flag);
		if (flag)
		{
			bind.SetString(Const.txt_content, pageCommonTipCostParams.txtContent);
		}
		bool flag2 = !string.IsNullOrEmpty(pageCommonTipCostParams.txtSubContent);
		bind.SetBool(Const.go_subContent, flag2);
		if (flag2)
		{
			bind.SetString(Const.txt_subContent, pageCommonTipCostParams.txtSubContent);
		}
		bool flag3 = !string.IsNullOrEmpty(pageCommonTipCostParams.txtBottomSubContent);
		bind.SetBool(Const.go_bottomSubContent, flag3);
		if (flag3)
		{
			bind.SetString(Const.txt_bottomSubContent, pageCommonTipCostParams.txtBottomSubContent);
		}
		bool flag4 = pageCommonTipCostParams.showNoMoreType != EShowNoMoreType.None;
		bind.SetBool(Const.go_showNoMoreOption, flag4);
		if (flag4)
		{
			m_noMoreShow = pageCommonTipCostParams.showNoMoreDefaultValue;
			bind.SetBool(Const.go_showNoMore, m_noMoreShow);
			m_txtOption.fontSize = (AppConfigManager.IsPcPlatformForUI ? 18 : 22);
			switch (pageCommonTipCostParams.showNoMoreType)
			{
			case EShowNoMoreType.CurLogin:
				bind.SetString(Const.txt_showNoMoreOption, TDWordsTable.GetValue("ui_plot_skip_noprompts"));
				break;
			case EShowNoMoreType.Today:
				bind.SetString(Const.txt_showNoMoreOption, TDWordsTable.GetValue("ui_systemMessage_07"));
				break;
			case EShowNoMoreType.Custom:
				bind.SetString(Const.txt_showNoMoreOption, pageCommonTipCostParams.customTips);
				break;
			}
		}
		if (pageCommonTipCostParams.overrideSortingOrder > 0)
		{
			bind.SetInt(Const.sortingOrder_page, pageCommonTipCostParams.overrideSortingOrder);
		}
		bool flag5 = pageCommonTipCostParams.itemList != null && pageCommonTipCostParams.itemList.Count > 0;
		bind.SetBool(Const.go_listItem, flag5);
		if (flag5)
		{
			LList lList = bind.Get<LList>(Const.list_item);
			lList.onAddHandler = OnList_AddCell;
			lList.totalCount = pageCommonTipCostParams.itemList.Count;
			lList.ReloadData();
		}
		LBlurBackground component = bind.GetComponent<LBlurBackground>(Const.blurbackground);
		if ((bool)component)
		{
			component.RuntimeUpdateStaticBackgroundState(pageCommonTipCostParams.useStaticBackGround);
		}
	}

	private void OnList_AddCell(GameObject go, int index, bool isAnim)
	{
		if (options is PageCommonTipCostParams pageCommonTipCostParams)
		{
			CellIconBag.CellIconBagParams cellIconBagParams = pageCommonTipCostParams.itemList.get_Item(index);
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
		if (options is PageCommonTipCostParams { closeCallback: { } closeCallback })
		{
			closeCallback();
		}
		UIManager.Close(name);
	}

	private void OnClick_Confirm()
	{
		if (options is PageCommonTipCostParams pageCommonTipCostParams)
		{
			bool flag = true;
			if (pageCommonTipCostParams.showNoMoreType != EShowNoMoreType.None)
			{
				switch (pageCommonTipCostParams.showNoMoreType)
				{
				case EShowNoMoreType.CurLogin:
					if (!string.IsNullOrEmpty(pageCommonTipCostParams.showNoMoreKey))
					{
						AzurWorld.uiCommonDataMgr.CommonTipShowNoMoreRecord.set_Item(pageCommonTipCostParams.showNoMoreKey, m_noMoreShow);
					}
					break;
				case EShowNoMoreType.Today:
					if (m_noMoreShow)
					{
						PlayerPrefsUtility.SetInt(pageCommonTipCostParams.showNoMoreKey, (int)TimeUtility.TimestampOfNextDailyRefresh());
					}
					break;
				case EShowNoMoreType.Custom:
					flag = false;
					if (m_noMoreShow)
					{
						pageCommonTipCostParams.customClosedCallBack?.Invoke();
					}
					else
					{
						pageCommonTipCostParams.confirmCallback?.Invoke();
					}
					break;
				}
			}
			if (flag)
			{
				pageCommonTipCostParams.confirmCallback?.Invoke();
			}
		}
		UIManager.Close(name);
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
		}
	}

	private void onClick_NoMoreShow()
	{
		m_noMoreShow = !m_noMoreShow;
		bind.SetBool(Const.go_showNoMore, m_noMoreShow);
	}

	private void OnClick_Cancel()
	{
		CheckSaveNoMoreOption();
		if (options is PageCommonTipCostParams { cancelCallback: { } cancelCallback })
		{
			cancelCallback();
		}
		UIManager.Close(name);
	}

	private void CheckSaveNoMoreOption()
	{
		if (options == null || !(options is PageCommonTipCostParams { showNoMoreType: >EShowNoMoreType.None } pageCommonTipCostParams))
		{
			return;
		}
		switch (pageCommonTipCostParams.showNoMoreType)
		{
		case EShowNoMoreType.CurLogin:
			if (!string.IsNullOrEmpty(pageCommonTipCostParams.showNoMoreKey))
			{
				AzurWorld.uiCommonDataMgr.CommonTipShowNoMoreRecord.set_Item(pageCommonTipCostParams.showNoMoreKey, m_noMoreShow);
			}
			break;
		case EShowNoMoreType.Today:
			if (m_noMoreShow)
			{
				PlayerPrefsUtility.SetInt(pageCommonTipCostParams.showNoMoreKey, (int)TimeUtility.TimestampOfNextDailyRefresh());
			}
			break;
		case EShowNoMoreType.Custom:
			break;
		}
	}
}
