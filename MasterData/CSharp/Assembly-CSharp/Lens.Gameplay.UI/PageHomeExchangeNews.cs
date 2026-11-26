using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeExchangeNews")]
public class PageHomeExchangeNews : Page
{
	protected const string LEFT_PIC = "left_pic";

	protected const string NEWS_TITLE = "newsTitle";

	protected const string NEWS_CONTENT = "newsContent";

	protected const string PRODUCTS = "products";

	protected const string HISTORY_ONCLICK = "historyOnclick";

	protected const string NEXT_TITLE = "nextTitle";

	protected const string NEXT_NEWS_CONTENT = "nextNewsContent";

	protected const string CLOSE_ONCLICK = "closeOnclick";

	protected const string EMPTY_ON_CLICK = "emptyOnClick";

	protected const string NEXT_NEWS_ACTIVE = "nextNewsActive";

	protected LImageBinderWrap<string> m_leftPic;

	protected LTextMeshProUGUIBinderWrap<string> m_newsTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_newsContent;

	protected LListBinderModuleWrap<CellHomeExchangeNewsProductItem> m_products;

	protected LButtonBinderWrap<UnityAction> m_historyOnclick;

	protected LTextMeshProUGUIBinderWrap<string> m_nextTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_nextNewsContent;

	protected LButtonBinderWrap<UnityAction> m_closeOnclick;

	protected LButtonBinderWrap<UnityAction> m_emptyOnClick;

	protected GameObjectBinderWrapBool m_nextNewsActive;

	public static readonly string PageName = "PageHomeExchangeNews";

	private int SpecialEventId = 10001;

	private HomeExchangeInfoData m_data;

	private TimerComponent m_timer;

	private List<int> tagIdList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_leftPic = new LImageBinderWrap<string>("left_pic", bind);
		m_newsTitle = new LTextMeshProUGUIBinderWrap<string>("newsTitle", bind);
		m_newsContent = new LTextMeshProUGUIBinderWrap<string>("newsContent", bind);
		m_products = new LListBinderModuleWrap<CellHomeExchangeNewsProductItem>("products", bind, this);
		m_historyOnclick = new LButtonBinderWrap<UnityAction>("historyOnclick", bind);
		m_nextTitle = new LTextMeshProUGUIBinderWrap<string>("nextTitle", bind);
		m_nextNewsContent = new LTextMeshProUGUIBinderWrap<string>("nextNewsContent", bind);
		m_closeOnclick = new LButtonBinderWrap<UnityAction>("closeOnclick", bind);
		m_emptyOnClick = new LButtonBinderWrap<UnityAction>("emptyOnClick", bind);
		m_nextNewsActive = new GameObjectBinderWrapBool("nextNewsActive", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_products.Dispose();
	}

	public override void Created()
	{
		m_closeOnclick.Add = Close;
		m_emptyOnClick.Add = Close;
		m_historyOnclick.Add = OpenHistory;
		IReadOnlyList<int> listVal = TDGameTable.GetData("HOME_EXCHANGE_FIRST").listVal;
		SpecialEventId = listVal.SafeGetData(2, 10001);
	}

	public override void OnOpen()
	{
		HomeStoreModule_Exchange exchangeModule = StoreManager.GetStore<HomeStore>().ExchangeModule;
		exchangeModule.RecordNewsPanelOpenTime();
		m_data = exchangeModule.ExchangeInfoData;
		m_products.SetOnAddAction(OnProductAdd);
		m_timer = AddComponent<TimerComponent>();
		m_timer.AddTimer("SecondCountDown", CountDownRefresh, 1f);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeExchangeInfoRefresh, OnExchangeInfoRefresh);
		Refresh();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer?.ClearTimer();
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeExchangeInfoRefresh, OnExchangeInfoRefresh);
	}

	public void Refresh()
	{
		TDHomeExchangeEvent data = TDBaseTable<TDHomeExchangeEventTable, TDHomeExchangeEvent, int>.GetData(m_data.NowEventId);
		TDHomeExchangeEvent data2 = TDBaseTable<TDHomeExchangeEventTable, TDHomeExchangeEvent, int>.GetData(m_data.NextEventId);
		m_newsContent.Value = data.eventDesc.value;
		m_nextNewsContent.Value = data2.eventForeshowDesc.value;
		CountDownRefresh();
		GetTagIdList();
		m_products.Count = ((tagIdList != null) ? tagIdList.Count : 0);
	}

	private void GetTagIdList()
	{
		if (m_data != null)
		{
			tagIdList = tagIdList ?? new List<int>();
			tagIdList.Clear();
			for (int i = 0; i < m_data.riseTags.Count; i++)
			{
				int item = m_data.riseTags.get_Item(i);
				tagIdList.Add(item);
			}
		}
	}

	private void CountDownRefresh(float dt = 0f)
	{
	}

	private void OnExchangeInfoRefresh(EHomeStoreEvent id, VarList data)
	{
		HomeStoreModule_Exchange exchangeModule = StoreManager.GetStore<HomeStore>().ExchangeModule;
		m_data = exchangeModule.ExchangeInfoData;
		Refresh();
	}

	private void OnProductAdd(GameObject go, int idx, bool isAnim, CellHomeExchangeNewsProductItem cell)
	{
		int data = tagIdList.get_Item(idx);
		cell.SetData(data);
	}

	private void OpenHistory()
	{
		StoreManager.GetStore<HomeStore>().ExchangeModule.OpenHistoyPanel(needTip: true, (bool open) =>
		{
			if (open)
			{
				Close();
			}
		});
	}

	public void Close()
	{
		UIManager.Close("PageHomeExchangeNews");
	}
}
