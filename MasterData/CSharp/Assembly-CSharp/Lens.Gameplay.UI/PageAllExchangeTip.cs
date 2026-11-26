using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageAllExchangeTip")]
public class PageAllExchangeTip : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	private const string SUB_TEXT = "subText";

	private const string LIST_ITEM = "list_item";

	private LRichTextBinderWrap<string> m_subText;

	private LListBinderModuleWrap<CellIconBag> m_listItem;

	private const string MODULE_COMMON_TIP_MEDIUM = "moduleCommonTipMedium";

	private RectTransform m_moduleCommonTipMedium;

	private ModuleCommonTip m_moduleCommonTip;

	private List<CellIconBag.CellIconBagParams> m_itemList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTipMedium = bind.GetComponent<RectTransform>("moduleCommonTipMedium");
		m_subText = new LRichTextBinderWrap<string>("subText", bind);
		m_listItem = new LListBinderModuleWrap<CellIconBag>("list_item", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listItem.Dispose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_itemList = new List<CellIconBag.CellIconBagParams>();
	}

	public override void Created()
	{
		m_moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, m_moduleCommonTipMedium.gameObject);
		m_listItem.SetOnAddAction(OnCellTransformAddItem);
	}

	public override void OnOpen()
	{
		Refresh();
	}

	private void OnCellTransformAddItem(GameObject go, int index, bool isNew, CellIconBag item)
	{
		if (index >= 0 && index <= m_itemList.Count)
		{
			CellIconBag.CellIconBagParams cellIconBagParams = m_itemList.get_Item(index);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNum", cellIconBagParams.itemNum);
			item.scriptObject.DoAction("setDataContent", cellIconBagParams.itemType, 0, cellIconBagParams.itemId, luaTable);
		}
	}

	private void Refresh()
	{
		if (!(options is PageAllExchangeTipParams pageAllExchangeTipParams))
		{
			return;
		}
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_homefurniture_shop_allbuy");
		m_moduleCommonTip.InitModule(pageCommonTipParams);
		m_subText.Value = pageAllExchangeTipParams.subDesc;
		m_itemList.Clear();
		if (pageAllExchangeTipParams.itemList != null && pageAllExchangeTipParams.itemList.Count > 0)
		{
			foreach (PageAllExchangeTipParams.ExchangeItemData item in pageAllExchangeTipParams.itemList)
			{
				CellIconBag.CellIconBagParams cellIconBagParams = new CellIconBag.CellIconBagParams();
				cellIconBagParams.itemId = item.itemId;
				cellIconBagParams.itemType = item.itemType;
				cellIconBagParams.itemNum = item.itemNum;
				m_itemList.Add(cellIconBagParams);
			}
		}
		m_listItem.Count = m_itemList.Count;
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickConfirm:
			Confirm();
			break;
		case EModuleCommonTipEvent.ClickCancel:
			ClosePage();
			break;
		case EModuleCommonTipEvent.ClickClose:
			ClosePage();
			break;
		case EModuleCommonTipEvent.ClickBg:
			ClosePage();
			break;
		}
	}

	private void ClosePage()
	{
		UIManager.Close<PageAllExchangeTip>();
	}

	private void Confirm()
	{
		if (options is PageAllExchangeTipParams pageAllExchangeTipParams)
		{
			int num = LuaShitManager.L_PlayerStore.DoFunc<int, int>("getCurrencyNum", pageAllExchangeTipParams.currencyId);
			if (pageAllExchangeTipParams.totalPrice > num)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_homefurniture_shop_nomoney"));
				return;
			}
			if (pageAllExchangeTipParams.confirmCallback != null && pageAllExchangeTipParams.itemList != null)
			{
				pageAllExchangeTipParams.confirmCallback(pageAllExchangeTipParams.itemList);
			}
		}
		UIManager.Close<PageAllExchangeTip>();
	}
}
