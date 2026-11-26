using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeExchangeIncomeHistory")]
public class PageHomeExchangeIncomeHistory : Page
{
	protected const string PIC = "pic";

	protected const string CHRAT_LIST = "chratList";

	protected const string INCOME_YESTERDAY = "incomeYesterday";

	protected const string REWARDS_ACTIVE = "rewardsActive";

	protected const string REWARDS_LIST = "rewardsList";

	protected const string EMPTY_CLICK = "emptyClick";

	protected const string UP_ACTIVE = "upActive";

	protected const string DOWN_ACTIVE = "downActive";

	protected const string EXTRA_DESC_CLICK = "extraDescClick";

	protected const string COMFIRM_CLICK = "comfirmClick";

	protected const string CLOSE_CLICK = "closeClick";

	protected const string ACTIVE_CHANGE_MARK = "activeChangeMark";

	protected LImageBinderWrap<string> m_pic;

	protected LListBinderModuleWrap<CellHomeExchangeChartBar> m_chratList;

	protected LTextMeshProUGUIBinderWrap<string> m_incomeYesterday;

	protected GameObjectBinderWrapBool m_rewardsActive;

	protected LListBinderModuleWrap<CellHomeExchangeHistoryReward> m_rewardsList;

	protected LButtonBinderWrap<UnityAction> m_emptyClick;

	protected GameObjectBinderWrapBool m_upActive;

	protected GameObjectBinderWrapBool m_downActive;

	protected LButtonBinderWrap<UnityAction> m_extraDescClick;

	protected LButtonBinderWrap<UnityAction> m_comfirmClick;

	protected LButtonBinderWrap<UnityAction> m_closeClick;

	protected GameObjectBinderWrapBool m_activeChangeMark;

	protected const string TXT_PRICE = "txt_Price";

	protected const string ANIMA = "anima";

	protected LTextMeshProUGUI m_txtPrice;

	protected Animation m_anima;

	public static readonly string PageName = "PageHomeExchangeIncomeHistory";

	private HomeExchangeHistoryData m_data;

	private TimerComponent m_timer;

	private int m_maxIncomeRecently;

	private List<HomeExchangeHistoryDayData> m_historyDataList;

	private double m_lastUpdateTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtPrice = bind.GetComponent<LTextMeshProUGUI>("txt_Price");
		m_anima = bind.GetComponent<Animation>("anima");
		m_pic = new LImageBinderWrap<string>("pic", bind);
		m_chratList = new LListBinderModuleWrap<CellHomeExchangeChartBar>("chratList", bind, this);
		m_incomeYesterday = new LTextMeshProUGUIBinderWrap<string>("incomeYesterday", bind);
		m_rewardsActive = new GameObjectBinderWrapBool("rewardsActive", bind);
		m_rewardsList = new LListBinderModuleWrap<CellHomeExchangeHistoryReward>("rewardsList", bind, this);
		m_emptyClick = new LButtonBinderWrap<UnityAction>("emptyClick", bind);
		m_upActive = new GameObjectBinderWrapBool("upActive", bind);
		m_downActive = new GameObjectBinderWrapBool("downActive", bind);
		m_extraDescClick = new LButtonBinderWrap<UnityAction>("extraDescClick", bind);
		m_comfirmClick = new LButtonBinderWrap<UnityAction>("comfirmClick", bind);
		m_closeClick = new LButtonBinderWrap<UnityAction>("closeClick", bind);
		m_activeChangeMark = new GameObjectBinderWrapBool("activeChangeMark", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_chratList.Dispose();
		m_rewardsList.Dispose();
	}

	public static bool Check()
	{
		HomeStoreModule_Exchange exchangeModule = StoreManager.GetStore<HomeStore>().ExchangeModule;
		if (exchangeModule.ExchangeHistoryData.IsValid && exchangeModule.ExchangeHistoryData.historyList.Count > 0)
		{
			return exchangeModule.ExchangeHistoryData.GetLastDaysHistory(7).FindIndex((HomeExchangeHistoryDayData v) => v.profit != 0) >= 0;
		}
		return false;
	}

	public override void Created()
	{
		m_emptyClick.Add = Close;
		m_closeClick.Add = Close;
		m_comfirmClick.Add = Close;
		m_extraDescClick.Add = () =>
		{
			UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
			uITipBubbleParams.prefabPath = "UI/CommonModules/moduleCommonTipBubbleText.prefab";
			uITipBubbleParams.moduleType = typeof(ModuleCommonTipBubbleText);
			uITipBubbleParams.trans = bind.Get<LButton>("extraDescClick").transform;
			uITipBubbleParams.pointTo = 1;
			uITipBubbleParams.bCanTouch = true;
			uITipBubbleParams.alpha = 1f;
			uITipBubbleParams.borderDistance = new Vector2(20f, 20f);
			uITipBubbleParams.transSize = new Vector2(0f, -10f);
			uITipBubbleParams.posOffset = new Vector3(0f, 30f, 0f);
			uITipBubbleParams.bHideArrow = false;
			CommonTipBubbleTextParams commonTipBubbleTextParams = ClassManager.Get<CommonTipBubbleTextParams>();
			commonTipBubbleTextParams.txtDesc = TDWordsTable.Get("ui_exchange_extrareward_desc");
			commonTipBubbleTextParams.width = 500;
			uITipBubbleParams.moduleOptions = commonTipBubbleTextParams;
			UIManager.Open("pageTipBubbleNew", uITipBubbleParams);
		};
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_rewardsActive.Value = false;
	}

	public override void OnOpen()
	{
		HomeStoreModule_Exchange exchangeModule = StoreManager.GetStore<HomeStore>().ExchangeModule;
		m_data = exchangeModule.ExchangeHistoryData;
		exchangeModule.RecordIncomeHistoryPanelOpenTime();
		m_timer = AddComponent<TimerComponent>();
		m_chratList.SetOnAddAction(OnChartBarAdd);
		m_rewardsList.SetOnAddAction(OnRewardAdd);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeExchangeHistoryRefresh, OnHistoryRefresh);
		m_activeChangeMark.Value = false;
		Refresh();
		AzurWorld.JumpMgr.LockJumpByCommon(name);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer?.ClearTimer();
		AzurWorld.JumpMgr.UnlockJumpByCommon(name);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeExchangeHistoryRefresh, OnHistoryRefresh);
	}

	private void CountDownRefresh(float dt = 0f)
	{
	}

	private void OnHistoryRefresh(EHomeStoreEvent id, VarList data)
	{
		Refresh();
	}

	public void Refresh()
	{
		m_historyDataList = m_data.GetLastDaysHistory(7);
		uint profit = m_historyDataList.get_Item(m_historyDataList.Count - 1).profit;
		uint profit2 = m_historyDataList.get_Item(m_historyDataList.Count - 2).profit;
		uint settleNum = m_historyDataList.get_Item(m_historyDataList.Count - 1).settleNum;
		int num = 1;
		if (profit == 0)
		{
			num = 1;
		}
		else if (profit > profit2)
		{
			num = 3;
		}
		else if (settleNum <= profit2)
		{
			num = 2;
		}
		m_pic.Value = $"Assets/Arts/UI/Icon/HomeExchangeIcon/tex_icon_exchange_titi_0{num}.png";
		m_maxIncomeRecently = 1;
		foreach (HomeExchangeHistoryDayData historyData in m_historyDataList)
		{
			m_maxIncomeRecently = Mathf.Max(m_maxIncomeRecently, (int)historyData.profit);
		}
		m_chratList.Count = m_historyDataList.Count;
		m_upActive.Value = profit > profit2;
		m_downActive.Value = profit < profit2;
		m_rewardsActive.Value = false;
	}

	private void OnChartBarAdd(GameObject go, int idx, bool isAnim, CellHomeExchangeChartBar cell)
	{
		HomeExchangeHistoryDayData homeExchangeHistoryDayData = m_historyDataList.get_Item(idx);
		cell.Refresh((int)homeExchangeHistoryDayData.profit, (int)homeExchangeHistoryDayData.extraProfit, homeExchangeHistoryDayData.date, m_maxIncomeRecently);
	}

	private void OnRewardAdd(GameObject go, int idx, bool isAnim, CellHomeExchangeHistoryReward cell)
	{
		cell.Refresh(m_data.rewardList.get_Item(idx));
	}

	public void SetIncomeText(int num)
	{
		m_txtPrice.SetText("{0}", num);
	}

	public void SetIncomeChangeMark(bool show)
	{
		m_activeChangeMark.Value = show;
	}

	public void Close()
	{
		UIManager.Close(PageName);
	}
}
