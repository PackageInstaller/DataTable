using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioShop")]
public class PageScenarioShop : Page
{
	protected const string LIST_TAB = "list_Tab";

	protected const string TAB_ID = "tab_id";

	protected const string TAB_ON_SELECT = "tab_onSelect";

	protected const string ONCLICK_LEAVE = "onclick_leave";

	protected const string ONCLICK_HELP = "onclick_help";

	protected const string ACTIVE_HELP = "active_help";

	protected const string MODULE_CURRENCY = "module_currency";

	protected const string GO_BG_MASK = "go_bgMask";

	protected LListBinderModuleWrap<CellScenarioShopTab> m_listTab;

	protected LTabGroupBinderWrapInt m_tabId;

	protected LTabGroupBinderWrap<UnityAction<int>> m_tabOnSelect;

	protected LButtonBinderWrap<UnityAction> m_onclickLeave;

	protected LButtonBinderWrap<UnityAction> m_onclickHelp;

	protected GameObjectBinderWrapBool m_activeHelp;

	protected UIBindingBinderWrap<ModuleScenarioCurrency> m_moduleCurrency;

	protected GameObjectBinderWrapBool m_goBgMask;

	protected const string TABLE_GOODS = "table_goods";

	protected LTableView m_tableGoods;

	private const int ROW_NUM = 2;

	private const string CELL_TITLE = "cellScenarioShopGroupTitle";

	private const string CELL_ROW = "cellScenarioGoodsRow";

	private const string TRAVEL_HOST_PAGE_NAME = "PageScenarioTravel_Qiandai";

	private List<int> m_tabs = new List<int>();

	private int m_curShopType = -1;

	private int m_defaultShopType = -1;

	private readonly List<CellScenarioShopParams> m_displayCells = new List<CellScenarioShopParams>();

	private Action _onOpenTransition;

	private Action _onCloseTransition;

	private string m_currencyIcon;

	private bool m_keepScrollPos;

	private TableComponent<CellScenarioShopGroupTitle> m_tableTitle;

	private TableComponent<CellScenarioGoodsRow> m_tableRow;

	private GrowUpShopData ShopData => AzurWorld.scenarioManager.RuntimeData.growUpShopData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tableGoods = bind.GetComponent<LTableView>("table_goods");
		m_listTab = new LListBinderModuleWrap<CellScenarioShopTab>("list_Tab", bind, this);
		m_tabId = new LTabGroupBinderWrapInt("tab_id", bind);
		m_tabOnSelect = new LTabGroupBinderWrap<UnityAction<int>>("tab_onSelect", bind);
		m_onclickLeave = new LButtonBinderWrap<UnityAction>("onclick_leave", bind);
		m_onclickHelp = new LButtonBinderWrap<UnityAction>("onclick_help", bind);
		m_activeHelp = new GameObjectBinderWrapBool("active_help", bind);
		m_moduleCurrency = new UIBindingBinderWrap<ModuleScenarioCurrency>("module_currency", bind, this);
		m_goBgMask = new GameObjectBinderWrapBool("go_bgMask", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTab.Dispose();
		m_moduleCurrency.Dispose();
	}

	public override void Created()
	{
		m_tableTitle = AddComponent<TableComponent<CellScenarioShopGroupTitle>>();
		m_tableRow = AddComponent<TableComponent<CellScenarioGoodsRow>>();
		LTableView tableGoods = m_tableGoods;
		tableGoods.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableGoods.cellOnUseDelegate, new CellOnUseDelegate(OnTableGoodsAddCell));
		m_tableGoods.getCellReuseIdentifierDelegate = GetGoodsCellReuseIdentifier;
		m_listTab.SetOnAddAction(OnAddTabCell);
		m_tabOnSelect.Add = OnTabSelect;
		m_onclickLeave.Add = OnClickLeave;
		m_onclickHelp.Add = OnClickHelp;
		if (options is PageScenarioShopOption pageScenarioShopOption)
		{
			_onOpenTransition = pageScenarioShopOption.OnOpenTransition;
			_onCloseTransition = pageScenarioShopOption.OnCloseTransition;
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVShopDataChange, OnShopDataChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVShopPriceEffectChange, OnShopDataChange);
		m_goBgMask.Value = true;
		RefreshTabs();
	}

	public override void OnShow()
	{
		base.OnShow();
		m_goBgMask.Value = false;
	}

	public override void PlayTransition(EUITransitionType type)
	{
		switch (type)
		{
		case EUITransitionType.Open:
			_onOpenTransition?.Invoke();
			break;
		case EUITransitionType.Close:
			_onCloseTransition?.Invoke();
			break;
		}
		base.PlayTransition(type);
	}

	public override void OnClose()
	{
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVShopDataChange, OnShopDataChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVShopPriceEffectChange, OnShopDataChange);
		LTableView tableGoods = m_tableGoods;
		tableGoods.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(tableGoods.cellOnUseDelegate, new CellOnUseDelegate(OnTableGoodsAddCell));
		m_tableGoods.getCellReuseIdentifierDelegate = null;
		UIPageAreaStateMachine instance = UIPageAreaStateMachine.instance;
		if (instance.CurrentState is PageAreaState pageAreaState && "PageScenarioTravel_Qiandai".Equals(pageAreaState.pageName, StringComparison.OrdinalIgnoreCase))
		{
			instance.Pop();
		}
		base.OnClose();
	}

	private void OnShopDataChange(EScenarioEvent id, VarList args)
	{
		m_keepScrollPos = true;
		RefreshTabs();
		m_keepScrollPos = false;
	}

	public void SetDefaultShopType(int shopTypeId)
	{
		m_defaultShopType = shopTypeId;
	}

	private void RefreshTabs()
	{
		m_tabs.Clear();
		foreach (KeyValuePair<int, GrowUpShopTypeData> shopGood in ShopData.ShopGoods)
		{
			m_tabs.Add(shopGood.Key);
		}
		m_listTab.Count = m_tabs.Count;
		if (m_tabs.Count != 0)
		{
			int shopTypeId;
			if (m_defaultShopType >= 0 && m_tabs.Contains(m_defaultShopType))
			{
				shopTypeId = m_defaultShopType;
			}
			else
			{
				shopTypeId = ((m_curShopType < 0 || !m_tabs.Contains(m_curShopType)) ? m_tabs.get_Item(0) : m_curShopType);
			}
			m_defaultShopType = -1;
			m_curShopType = -1;
			SelectShopType(shopTypeId);
		}
	}

	private void SelectShopType(int shopTypeId)
	{
		m_tabId.Value = shopTypeId;
		SetShopType(shopTypeId);
	}

	private void SetShopType(int shopTypeId)
	{
		if (m_curShopType != shopTypeId)
		{
			m_curShopType = shopTypeId;
			RefreshGoodsList();
			navigationBinding?.ResetCurrentArea();
		}
	}

	private void RefreshGoodsList()
	{
		TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(ShopData.CurrencyId);
		m_currencyIcon = ((data != null && data.iconSmall != null && data.iconSmall.Length != 0) ? data.iconSmall[0] : "");
		m_displayCells.Clear();
		int maxGoodNum = 0;
		List<GrowUpGoodInfo> list = new List<GrowUpGoodInfo>();
		GrowUpShopTypeData value = null;
		if (ShopData.ShopGoods.TryGetValue(m_curShopType, out value))
		{
			maxGoodNum = value.maxGoodNum;
			foreach (GrowUpGoodInfo good in value.goods)
			{
				if (good.state != EGrowUpShopGoodState.OutDay)
				{
					list.Add(good);
				}
			}
			SortGoods(list);
		}
		if (ShopHasSubTypeLimit(list))
		{
			BuildGroupedDisplayCells(list);
		}
		else
		{
			BuildFlatDisplayCells(list, maxGoodNum);
		}
		TDGameEventsCulShoptype data2 = TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetData(m_curShopType);
		m_activeHelp.Value = data2 != null && data2.introductionid != 0;
		SetTableCount(m_displayCells.Count);
	}

	private static void SortGoods(List<GrowUpGoodInfo> goods)
	{
		goods.Sort((GrowUpGoodInfo a, GrowUpGoodInfo b) =>
		{
			int order = TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetData(a.id).order;
			int order2 = TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetData(b.id).order;
			int num = order.CompareTo(order2);
			return (num == 0) ? a.id.CompareTo(b.id) : num;
		});
	}

	private static bool ShopHasSubTypeLimit(List<GrowUpGoodInfo> goods)
	{
		for (int i = 0; i < goods.Count; i++)
		{
			GrowUpGoodInfo growUpGoodInfo = goods.get_Item(i);
			if (growUpGoodInfo == null)
			{
				continue;
			}
			TDGameEventsCulShop data = TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetData(growUpGoodInfo.id);
			if (!(data == null))
			{
				TDGameEventsCulGoodstype data2 = TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>.GetData(data.goodstype);
				if (data2 != null && (data2.limitbyday > 0 || data2.limitbyall > 0))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void BuildGroupedDisplayCells(List<GrowUpGoodInfo> goods)
	{
		Dictionary<int, List<GrowUpGoodInfo>> dictionary = new Dictionary<int, List<GrowUpGoodInfo>>();
		for (int i = 0; i < goods.Count; i++)
		{
			GrowUpGoodInfo growUpGoodInfo = goods.get_Item(i);
			TDGameEventsCulShop data = TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetData(growUpGoodInfo.id);
			int key = ((data != null) ? data.goodstype : 0);
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = new List<GrowUpGoodInfo>();
				dictionary.set_Item(key, value);
			}
			value.Add(growUpGoodInfo);
		}
		List<int> list = new List<int>(dictionary.Keys);
		list.Sort();
		for (int j = 0; j < list.Count; j++)
		{
			int num = list.get_Item(j);
			m_displayCells.Add(new CellScenarioShopParams
			{
				isTitle = true,
				goodsType = num
			});
			List<List<GrowUpGoodInfo>> list2 = SplitGoodsRowList(dictionary.get_Item(num));
			for (int k = 0; k < list2.Count; k++)
			{
				m_displayCells.Add(new CellScenarioShopParams
				{
					isTitle = false,
					goodsRow = list2.get_Item(k)
				});
			}
		}
	}

	private void BuildFlatDisplayCells(List<GrowUpGoodInfo> goods, int maxGoodNum)
	{
		List<GrowUpGoodInfo> list = new List<GrowUpGoodInfo>(goods);
		int num = ((maxGoodNum > 0) ? Mathf.Max(list.Count, maxGoodNum) : list.Count);
		while (list.Count < num)
		{
			list.Add(null);
		}
		List<List<GrowUpGoodInfo>> list2 = SplitGoodsRowList(list);
		for (int i = 0; i < list2.Count; i++)
		{
			m_displayCells.Add(new CellScenarioShopParams
			{
				isTitle = false,
				goodsRow = list2.get_Item(i)
			});
		}
	}

	private static List<List<GrowUpGoodInfo>> SplitGoodsRowList(List<GrowUpGoodInfo> goodsList)
	{
		List<List<GrowUpGoodInfo>> list = new List<List<GrowUpGoodInfo>>();
		if (goodsList == null || goodsList.Count == 0)
		{
			return list;
		}
		List<GrowUpGoodInfo> list2 = new List<GrowUpGoodInfo>();
		for (int i = 0; i < goodsList.Count; i++)
		{
			list2.Add(goodsList.get_Item(i));
			if (list2.Count == 2)
			{
				list.Add(list2);
				list2 = new List<GrowUpGoodInfo>();
			}
		}
		if (list2.Count > 0)
		{
			list.Add(list2);
		}
		return list;
	}

	private void SetTableCount(int count)
	{
		if (m_tableGoods == null)
		{
			return;
		}
		m_tableGoods.IsRefreshType = m_keepScrollPos;
		if (m_keepScrollPos && count > 0 && m_tableGoods.totalCount > 0)
		{
			m_tableGoods.totalCount = count;
			m_tableGoods.RefreshCells();
			return;
		}
		m_tableGoods.totalCount = count;
		m_tableGoods.ReloadData(0, fillViewRect: true, refreshImmediately: true);
		m_tableGoods.StopMovement();
		if (m_tableGoods.content != null && m_tableGoods.direction == LScrollRect.Direction.Vertical)
		{
			Vector2 anchoredPosition = m_tableGoods.content.anchoredPosition;
			anchoredPosition.y = 0f;
			m_tableGoods.content.anchoredPosition = anchoredPosition;
		}
	}

	private void OnTabSelect(int tabId)
	{
		SetShopType(tabId);
	}

	private void OnClickLeave()
	{
		UIManager.Close(name);
	}

	private void OnClickHelp()
	{
		TDGameEventsCulShoptype data = TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetData(m_curShopType);
		if (!(data == null) && data.introductionid != 0)
		{
			TDIntroduction data2 = TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetData(data.introductionid);
			if (!(data2 == null))
			{
				ShowIntroductionPage(data2.groupId);
			}
		}
	}

	private void ShowIntroductionTip(string btnKey, string desc)
	{
		UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
		uITipBubbleParams.bCanTouch = true;
		uITipBubbleParams.bHideArrow = false;
		uITipBubbleParams.alpha = 1f;
		uITipBubbleParams.trans = bind.Get<LButton>(btnKey).gameObject.transform;
		uITipBubbleParams.prefabPath = "UI/Pages/Scenario/Tips/cellRaisingTipText.prefab";
		uITipBubbleParams.moduleType = typeof(CellRaisingTipText);
		uITipBubbleParams.pointTo = 1;
		uITipBubbleParams.posOffset = new Vector3(0f, -15f, 0f);
		uITipBubbleParams.bubbleOffset = new Vector2(0f, -2f);
		uITipBubbleParams.borderDistance = new Vector2(25f, 20f);
		CellRaisingTipTextParams cellRaisingTipTextParams = ClassManager.Get<CellRaisingTipTextParams>();
		cellRaisingTipTextParams.txtDesc = desc;
		uITipBubbleParams.moduleOptions = cellRaisingTipTextParams;
		UIManager.Open<PageTipBubbleNew>(uITipBubbleParams);
	}

	private void ShowIntroductionPage(int groupId)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("groupId", groupId);
		UIManager.Open("pageCommonIntroduction", luaOptions);
	}

	private void OnAddTabCell(GameObject go, int index, bool isReload, CellScenarioShopTab cell)
	{
		if (index >= 0 && index < m_tabs.Count)
		{
			cell.SetData(m_tabs.get_Item(index), isReload);
		}
	}

	private string GetGoodsCellReuseIdentifier(int index)
	{
		if (index < 0 || index >= m_displayCells.Count)
		{
			return "cellScenarioGoodsRow";
		}
		if (!m_displayCells.get_Item(index).isTitle)
		{
			return "cellScenarioGoodsRow";
		}
		return "cellScenarioShopGroupTitle";
	}

	private void OnTableGoodsAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0 && id < m_displayCells.Count)
		{
			CellScenarioShopParams cellScenarioShopParams = m_displayCells.get_Item(id);
			if (cellScenarioShopParams.isTitle)
			{
				m_tableTitle.Spawn(cell.gameObject, id).SetData(cellScenarioShopParams.goodsType);
			}
			else
			{
				m_tableRow.Spawn(cell.gameObject, id).SetData(cellScenarioShopParams.goodsRow, m_currencyIcon, !m_tableGoods.IsRefreshType);
			}
		}
	}
}
