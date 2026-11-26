using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PagePTShop")]
public class PagePTShop : Page
{
	private const string TXT_ACT_DATE = "txt_act_date";

	private LTextMeshProUGUIBinderWrap<string> m_txtActDate;

	private const string LIST_GOODS_GROUP = "list_goods_group";

	private const string RECT_MODULE_BIGSHOW = "rect_module_bigshow";

	private LTableView m_listGoodsGroup;

	private RectTransform m_rectModuleBigshow;

	private const string CELL_TITLE = "cellGroupBanner";

	private const string CELL_ROW = "cellGroupContent";

	private const int CELL_COL_NUM = 4;

	private ModulePTShopBigShow m_moduleBigShow;

	private TableComponent<CellPTShopGoodsGroupTitle> m_cellGoodsGroupTitle;

	private TableComponent<CellPTShopGoodsGroupContent> m_cellGoodsGroupContent;

	private List<int> m_shopIdList;

	private List<List<int>> m_goodsList;

	private bool[] m_shopIsUnlockList;

	private int m_ptShopId;

	private int m_currencyId;

	private int m_currencyMax;

	private int m_countdownTimerId = -1;

	private double m_endTime;

	private bool m_isInitialized;

	private bool m_isWaitRefreshList;

	private bool m_isRefreshList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtActDate = new LTextMeshProUGUIBinderWrap<string>("txt_act_date", bind);
		m_listGoodsGroup = bind.GetComponent<LTableView>("list_goods_group");
		m_rectModuleBigshow = bind.GetComponent<RectTransform>("rect_module_bigshow");
	}

	public override void Created()
	{
		m_moduleBigShow = AddModule<ModulePTShopBigShow, GameObject>(this, m_rectModuleBigshow.gameObject);
		m_cellGoodsGroupTitle = AddComponent<TableComponent<CellPTShopGoodsGroupTitle>>();
		m_cellGoodsGroupContent = AddComponent<TableComponent<CellPTShopGoodsGroupContent>>();
		LTableView listGoodsGroup = m_listGoodsGroup;
		listGoodsGroup.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listGoodsGroup.cellOnUseDelegate, new CellOnUseDelegate(OnListAddGoodsGroup));
		m_listGoodsGroup.getCellReuseIdentifierDelegate = GetGoodsGroupReuseIdentifier;
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ScGetListShopItems, OnRefreshShopItems);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyGoods, OnBuyGoods);
	}

	public override void OnClose()
	{
		m_isRefreshList = false;
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ScGetListShopItems, OnRefreshShopItems);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyGoods, OnBuyGoods);
		LTableView listGoodsGroup = m_listGoodsGroup;
		listGoodsGroup.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listGoodsGroup.cellOnUseDelegate, new CellOnUseDelegate(OnListAddGoodsGroup));
		m_shopIdList.Clear();
		m_shopIdList = null;
		m_goodsList.Clear();
		base.OnClose();
		UIManager.Close<PageMallBuyTip>();
		UIManager.Close("pageInfoTip");
	}

	public override void OnPreOpen()
	{
		m_countdownTimerId = TimerMgr.instance.Repeat(RepeatUpdateActTime, 0.2f);
		m_isInitialized = false;
		m_isRefreshList = false;
		InitData();
		GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_Cul_101010_Store");
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_isRefreshList)
		{
			m_isWaitRefreshList = true;
		}
	}

	private void InitData()
	{
		int num = 0;
		bool flag = false;
		if (options is PagePTShopParams pagePTShopParams)
		{
			num = pagePTShopParams.actId;
			flag = pagePTShopParams.isReddot;
		}
		else if (options is LuaUIOptions luaUIOptions)
		{
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable != null)
			{
				if (luaTable.ContainsKey(1))
				{
					num = luaTable.Get<int>(1);
				}
			}
			else
			{
				num = luaUIOptions.Get<int>("actId");
				flag = luaUIOptions.Get<bool>("isReddot");
			}
		}
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(num);
		m_ptShopId = data.ptShopId;
		m_currencyId = data.ptCurrencyId;
		m_currencyMax = data.ptCurrencyMax;
		m_shopIdList = TDShopGroupTable.GetShopIdsByGroupId(m_ptShopId);
		m_goodsList = new List<List<int>>(m_shopIdList.Count);
		m_shopIsUnlockList = new bool[m_shopIdList.Count];
		for (int i = 0; i < m_shopIdList.Count; i++)
		{
			m_goodsList.Add(new List<int>(10));
		}
		TDShop data2 = TDBaseTable<TDShopTable, TDShop, int>.GetData(m_shopIdList.get_Item(0));
		if (AzurWorld.CommonTimeManager.TryGetEndTime(data2.timelimit, out var endTime))
		{
			m_endTime = endTime;
		}
		ShopStore store = StoreManager.GetStore<ShopStore>();
		uint[] array = new uint[m_shopIdList.Count];
		for (int j = 0; j < m_shopIdList.Count; j++)
		{
			array[j] = (uint)m_shopIdList.get_Item(j);
		}
		store.ReqListShopArrayItems(array, OnInitViewFirstTime);
		if (flag)
		{
			TimeUtility.UpdateCrossDay($"IsShowPtShop_{num}");
			LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_Events_PtShop", t2: true);
		}
	}

	private void InitView()
	{
		if (m_shopIdList != null)
		{
			RefreshGoodsGroupList(isUpdate: false);
			RepeatUpdateActTime(0f);
			m_moduleBigShow.OnRefreshData(m_shopIdList);
		}
	}

	private void RepeatUpdateActTime(float _)
	{
		if (m_isWaitRefreshList && UIManager.IsPageInStackTop(name))
		{
			m_isWaitRefreshList = false;
			m_isRefreshList = true;
			RefreshGoodsGroupList(isUpdate: true);
		}
		m_txtActDate.Value = TimeUtility.LeftCountdownShow(m_endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		double nowServer = TimeUtility.NowServer;
		if (m_endTime <= nowServer)
		{
			StopCountdown();
			UIManager.Close(name);
		}
	}

	private void StopCountdown()
	{
		if (m_countdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_countdownTimerId);
			m_countdownTimerId = -1;
		}
	}

	private void RefreshGoodsGroupList(bool isUpdate)
	{
		int num = 0;
		for (int i = 0; i < m_goodsList.Count; i++)
		{
			int shopId = m_shopIdList.get_Item(i);
			List<int> list = m_goodsList.get_Item(i);
			list.Clear();
			foreach (int goods in TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId).goodsList)
			{
				if (OnCheckGoodCanShow(goods, shopId))
				{
					list.Add(goods);
				}
			}
			list.Sort((int a, int b) => StoreManager.GetStore<PTShopStore>().CompareSortGoods(shopId, a, b));
			num++;
			int num2 = Mathf.CeilToInt((float)list.Count * 1f / 4f);
			num += num2;
		}
		if (isUpdate)
		{
			m_listGoodsGroup.ReloadDataAndKeepView(num);
			return;
		}
		m_listGoodsGroup.totalCount = num;
		m_listGoodsGroup.ReloadData();
	}

	private string GetGoodsGroupReuseIdentifier(int index)
	{
		bool flag = false;
		int num = 0;
		for (int i = 0; i < m_goodsList.Count; i++)
		{
			if (index == num)
			{
				flag = true;
				break;
			}
			num++;
			num += Mathf.CeilToInt((float)m_goodsList.get_Item(i).Count * 1f / 4f);
		}
		if (!flag)
		{
			return "cellGroupContent";
		}
		return "cellGroupBanner";
	}

	private void OnListAddGoodsGroup(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		int num = 0;
		int num2 = 0;
		int count = 0;
		bool flag = false;
		int num3 = 0;
		for (int i = 0; i < m_goodsList.Count; i++)
		{
			num = i;
			if (id == num3)
			{
				flag = true;
				break;
			}
			num3++;
			int num4 = Mathf.CeilToInt((float)m_goodsList.get_Item(i).Count * 1f / 4f);
			if (id < num3 + num4)
			{
				num2 = (id - num3) * 4;
				count = Mathf.Min(4, m_goodsList.get_Item(i).Count - num2);
				break;
			}
			num3 += num4;
		}
		GameObject go = cell.gameObject;
		if (flag)
		{
			CellPTShopGoodsGroupTitle cellPTShopGoodsGroupTitle = m_cellGoodsGroupTitle.Spawn(go, id);
			cellPTShopGoodsGroupTitle.OnRefreshData(num, m_shopIdList.get_Item(num));
			m_shopIsUnlockList[num] = cellPTShopGoodsGroupTitle.GetIsUnock();
		}
		else
		{
			bool isShopUnlock = m_shopIsUnlockList[num];
			m_cellGoodsGroupContent.Spawn(go, id).OnRefreshData(num, m_shopIdList.get_Item(num), m_goodsList.get_Item(num), num2, count, isShopUnlock);
		}
	}

	private void OnInitViewFirstTime()
	{
		m_isInitialized = true;
		InitView();
	}

	private void OnRefreshShopItems(EShopEvent id, VarList args)
	{
		if (m_isInitialized)
		{
			InitView();
		}
	}

	private void OnBuyGoods(EShopEvent id, VarList args)
	{
		int num = args.GetInt(0);
		int num2 = args.GetInt(1);
		ShopStore store = StoreManager.GetStore<ShopStore>();
		if (num != store.GetReqShopId() || num2 != store.GetReqBuyGoodsId())
		{
			return;
		}
		for (int i = 0; i < m_goodsList.Count; i++)
		{
			if (m_shopIdList.get_Item(i) != num)
			{
				continue;
			}
			{
				foreach (int item in m_goodsList.get_Item(i))
				{
					if (num2 == item)
					{
						m_isWaitRefreshList = true;
						break;
					}
				}
				break;
			}
		}
	}

	private bool OnCheckGoodCanShow(int goodId, int shopId)
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodId);
		TDShop data2 = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId);
		int maxUnlockTime = GetMaxUnlockTime(data.timelimit, data2.timelimit);
		bool flag = true;
		if (data.launchType == 1)
		{
			flag = true;
		}
		else
		{
			bool flag2 = AzurWorld.CommonTimeManager.TryGetStartTime(maxUnlockTime, out var startTime);
			bool flag3 = AzurWorld.CommonTimeManager.TryGetEndTime(maxUnlockTime, out var endTime);
			if (flag2 & flag3)
			{
				double nowServer = TimeUtility.NowServer;
				flag = nowServer >= (double)startTime && nowServer <= (double)endTime;
			}
		}
		if (flag)
		{
			flag = StoreManager.GetStore<ShopStore>().GetSingleShopItem(shopId, goodId) != null;
		}
		return flag;
	}

	private int GetMaxUnlockTime(int limitTime1, int limitTime2)
	{
		AzurWorld.CommonTimeManager.TryGetStartTime(limitTime1, out var startTime);
		AzurWorld.CommonTimeManager.TryGetStartTime(limitTime2, out var startTime2);
		if (startTime <= startTime2)
		{
			return limitTime2;
		}
		return limitTime1;
	}
}
