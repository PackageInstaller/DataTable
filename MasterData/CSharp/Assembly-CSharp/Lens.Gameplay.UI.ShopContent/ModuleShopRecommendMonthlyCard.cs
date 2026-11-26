using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using MJUnionSDK;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendMonthlyCard : MoudleShopRecommendBase
{
	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_DESC = "txt_desc";

	protected const string ON_CLICK_BUY = "onClick_buy";

	protected const string TXT_REMAIN_TIME = "txt_remainTime";

	protected const string TXT_REWARD = "txt_reward";

	protected const string TXT_REWARD_BUFF = "txt_rewardBuff";

	protected const string TXT_REWARD_DAILY = "txt_rewardDaily";

	protected const string TXT_REMAIN_TIME_BUFF = "txt_remainTimeBuff";

	protected const string TXT_MAX_DAY_COUNT = "txt_maxDayCount";

	protected const string TXT_BUY = "txt_buy";

	protected const string GO_ALREADY_GET = "go_alreadyGet";

	protected const string GO_REMAIN_TIME = "go_remainTime";

	protected const string GO_REMAIN_TIME_BUFF = "go_remainTimeBuff";

	protected const string GO_MAX_DAY_COUNT = "go_maxDayCount";

	protected const string ON_CLICK_QUESTION = "onClick_question";

	protected const string TXT_PRICE = "txt_price";

	protected const string TXT_REWARD_BUFF_NUM = "txt_rewardBuffNum";

	protected const string TXT_REMAIN_TIME_BUFF_DAY = "txt_remainTimeBuffDay";

	protected const string TXT_REMAIN_TIME_BUFF_HOUR = "txt_remainTimeBuffHour";

	protected const string TXT_REMAIN_TIME_BUFF_MINUTE = "txt_remainTimeBuffMinute";

	protected const string TXT_REMAIN_TIME_BUFF_SECOND = "txt_remainTimeBuffSecond";

	protected const string GO_REMAIN_TIME_BUFF_DAY = "go_remainTimeBuffDay";

	protected const string GO_REMAIN_TIME_BUFF_HOUR = "go_remainTimeBuffHour";

	protected const string GO_REMAIN_TIME_BUFF_MINUTE = "go_remainTimeBuffMinute";

	protected const string GO_REMAIN_TIME_BUFF_SECOND = "go_remainTimeBuffSecond";

	protected const string GO_ROOT = "go_root";

	protected const string ON_POINT_ENTER_BUY = "onPointEnter_buy";

	protected const string ON_POINT_EXIT_BUY = "onPointExit_buy";

	protected const string GO_BLOCK_HIT = "go_blockHit";

	protected const string TXT_CLOUD_GAME_DAY_REWARD = "txt_cloudGameDayReward";

	protected const string GO_CLOUD_GAME_DAY_REWARD = "go_cloudGameDayReward";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LButtonBinderWrap<UnityAction> m_onClickBuy;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRemainTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtReward;

	protected LRichTextBinderWrap<string> m_txtRewardBuff;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardDaily;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRemainTimeBuff;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMaxDayCount;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuy;

	protected GameObjectBinderWrapBool m_goAlreadyGet;

	protected GameObjectBinderWrapBool m_goRemainTime;

	protected GameObjectBinderWrapBool m_goRemainTimeBuff;

	protected GameObjectBinderWrapBool m_goMaxDayCount;

	protected LButtonBinderWrap<UnityAction> m_onClickQuestion;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPrice;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardBuffNum;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRemainTimeBuffDay;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRemainTimeBuffHour;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRemainTimeBuffMinute;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRemainTimeBuffSecond;

	protected GameObjectBinderWrapBool m_goRemainTimeBuffDay;

	protected GameObjectBinderWrapBool m_goRemainTimeBuffHour;

	protected GameObjectBinderWrapBool m_goRemainTimeBuffMinute;

	protected GameObjectBinderWrapBool m_goRemainTimeBuffSecond;

	protected GameObjectBinderWrapBool m_goRoot;

	protected LButtonBinderWrap<UnityAction> m_onPointEnterBuy;

	protected LButtonBinderWrap<UnityAction> m_onPointExitBuy;

	protected GameObjectBinderWrapBool m_goBlockHit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCloudGameDayReward;

	protected GameObjectBinderWrapBool m_goCloudGameDayReward;

	protected const string L_LIST_DAY_REWARD = "lList_dayReward";

	protected const string MODULE_REWARD = "moduleReward";

	protected const string LAYOUT_BUFF_TIP = "layout_buffTip";

	protected const string MODULE_SHOP_RECOMMEND_MONTHLY_CARD = "moduleShopRecommendMonthlyCard";

	protected LGridView m_lListDayReward;

	protected RectTransform m_moduleReward;

	protected RectTransform m_layoutBuffTip;

	protected Animation m_moduleShopRecommendMonthlyCard;

	private TimerComponent m_TimerComponent;

	private List<RewardData> m_dayRewardList = new List<RewardData>();

	private CellMonthlyCardDailyReward m_ModuleReward;

	private int MONTHLYCARD_PURCHASEID = TDMallGameExtend.intVal(TDMallGameTable.GetData("MONTHLY_CADR_PURCHASE_SDK_ID"));

	private MJSDKProductInfo m_monthlyCardInfo;

	private TDMonthlyCard m_conf;

	private TableComponent<CellMonthlyCardDailyReward> m_tableComponent;

	private bool m_hasInitPlayed;

	private const int SYSTEMID_MONTHCARD = 64;

	private MonthCardStore m_MonthCardStore => StoreManager.GetStore<MonthCardStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_lListDayReward = bind.GetComponent<LGridView>("lList_dayReward");
		m_moduleReward = bind.GetComponent<RectTransform>("moduleReward");
		m_layoutBuffTip = bind.GetComponent<RectTransform>("layout_buffTip");
		m_moduleShopRecommendMonthlyCard = bind.GetComponent<Animation>("moduleShopRecommendMonthlyCard");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_onClickBuy = new LButtonBinderWrap<UnityAction>("onClick_buy", bind);
		m_txtRemainTime = new LTextMeshProUGUIBinderWrap<string>("txt_remainTime", bind);
		m_txtReward = new LTextMeshProUGUIBinderWrap<string>("txt_reward", bind);
		m_txtRewardBuff = new LRichTextBinderWrap<string>("txt_rewardBuff", bind);
		m_txtRewardDaily = new LTextMeshProUGUIBinderWrap<string>("txt_rewardDaily", bind);
		m_txtRemainTimeBuff = new LTextMeshProUGUIBinderWrap<string>("txt_remainTimeBuff", bind);
		m_txtMaxDayCount = new LTextMeshProUGUIBinderWrap<string>("txt_maxDayCount", bind);
		m_txtBuy = new LTextMeshProUGUIBinderWrap<string>("txt_buy", bind);
		m_goAlreadyGet = new GameObjectBinderWrapBool("go_alreadyGet", bind);
		m_goRemainTime = new GameObjectBinderWrapBool("go_remainTime", bind);
		m_goRemainTimeBuff = new GameObjectBinderWrapBool("go_remainTimeBuff", bind);
		m_goMaxDayCount = new GameObjectBinderWrapBool("go_maxDayCount", bind);
		m_onClickQuestion = new LButtonBinderWrap<UnityAction>("onClick_question", bind);
		m_txtPrice = new LTextMeshProUGUIBinderWrap<string>("txt_price", bind);
		m_txtRewardBuffNum = new LTextMeshProUGUIBinderWrap<string>("txt_rewardBuffNum", bind);
		m_txtRemainTimeBuffDay = new LTextMeshProUGUIBinderWrap<string>("txt_remainTimeBuffDay", bind);
		m_txtRemainTimeBuffHour = new LTextMeshProUGUIBinderWrap<string>("txt_remainTimeBuffHour", bind);
		m_txtRemainTimeBuffMinute = new LTextMeshProUGUIBinderWrap<string>("txt_remainTimeBuffMinute", bind);
		m_txtRemainTimeBuffSecond = new LTextMeshProUGUIBinderWrap<string>("txt_remainTimeBuffSecond", bind);
		m_goRemainTimeBuffDay = new GameObjectBinderWrapBool("go_remainTimeBuffDay", bind);
		m_goRemainTimeBuffHour = new GameObjectBinderWrapBool("go_remainTimeBuffHour", bind);
		m_goRemainTimeBuffMinute = new GameObjectBinderWrapBool("go_remainTimeBuffMinute", bind);
		m_goRemainTimeBuffSecond = new GameObjectBinderWrapBool("go_remainTimeBuffSecond", bind);
		m_goRoot = new GameObjectBinderWrapBool("go_root", bind);
		m_onPointEnterBuy = new LButtonBinderWrap<UnityAction>("onPointEnter_buy", bind);
		m_onPointExitBuy = new LButtonBinderWrap<UnityAction>("onPointExit_buy", bind);
		m_goBlockHit = new GameObjectBinderWrapBool("go_blockHit", bind);
		m_txtCloudGameDayReward = new LTextMeshProUGUIBinderWrap<string>("txt_cloudGameDayReward", bind);
		m_goCloudGameDayReward = new GameObjectBinderWrapBool("go_cloudGameDayReward", bind);
	}

	public override void Created()
	{
		base.Created();
		m_onClickBuy.Add = OnClickBuy;
		m_onPointEnterBuy.Add = onPointEnterBuy;
		m_onPointExitBuy.Add = onPointExitBuy;
		m_onClickQuestion.Add = OnClickQuestion;
		LGridView lListDayReward = m_lListDayReward;
		lListDayReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(lListDayReward.cellOnUseDelegate, new CellOnUseDelegate(OnAddDayRewardCell));
		m_TimerComponent = AddComponent<TimerComponent>();
		EventAdapter<EMonthCardEvents>.instance?.Listen(EMonthCardEvents.BuyMonthCard, OnBuyMonthcard);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.EnterShopMove, PlayEnterAnim);
		m_ModuleReward = AddModule<CellMonthlyCardDailyReward, GameObject>(this, m_moduleReward?.gameObject);
		m_tableComponent = AddComponent<TableComponent<CellMonthlyCardDailyReward>>();
		InitView();
		RefreshView();
		InitTimer();
		StoreManager.GetStore<ShopStore>().EnterMonthlyCardStaticPoint();
		m_goRoot.Value = false;
	}

	public override void RefreshModule()
	{
		RefreshView();
	}

	private void InitTimer()
	{
		m_TimerComponent.AddTimer("ModuleShopMonthlyCard", (float SetTime) =>
		{
			RefreshView();
		}, 1f);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshDayChange, OnDayChange);
	}

	public override void OnClose()
	{
		m_onClickBuy.Remove = OnClickBuy;
		m_onPointEnterBuy.Remove = onPointEnterBuy;
		m_onPointExitBuy.Remove = onPointExitBuy;
		m_onClickQuestion.Remove = OnClickQuestion;
		m_TimerComponent.ClearTimer();
		EventAdapter<EMonthCardEvents>.instance?.Cancel(EMonthCardEvents.BuyMonthCard, OnBuyMonthcard);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshDayChange, OnDayChange);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.EnterShopMove, PlayEnterAnim);
		base.OnClose();
	}

	public override void OnSumTabChanged(int sumTabId)
	{
		base.OnSumTabChanged(sumTabId);
		if (m_shopStore.m_shopModelLoaded)
		{
			m_goRoot.Value = true;
			m_hasInitPlayed = true;
			m_moduleShopRecommendMonthlyCard.Rewind("anim_shop_monthlycard_in");
			m_moduleShopRecommendMonthlyCard.Play("anim_shop_monthlycard_in");
			m_goBlockHit.Value = true;
			m_TimerComponent.AddTimerOnce("anim_shop_monthlycard_in_wait", (float t) =>
			{
				m_goBlockHit.Value = false;
			}, 1.5f);
			GameAudioManager.PlaySound("Play_SFX_System_UI_MonthlyPass_Signing_Open");
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_hasInitPlayed && m_shopStore.m_currentRecommendId == m_recommendId)
		{
			m_goRoot.Value = true;
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		m_TimerComponent?.RemoveTimer("anim_shop_monthlycard_in");
		m_TimerComponent?.RemoveTimer("anim_shop_monthlycard_in_wait");
		if (!(m_moduleShopRecommendMonthlyCard == null) && !(m_moduleShopRecommendMonthlyCard.clip == null))
		{
			AnimationState animationState = m_moduleShopRecommendMonthlyCard.get_Item(m_moduleShopRecommendMonthlyCard.clip.name);
			if (!(animationState == null))
			{
				animationState.enabled = true;
				animationState.time = animationState.length;
				m_moduleShopRecommendMonthlyCard.Sample();
				m_moduleShopRecommendMonthlyCard.Stop();
			}
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void OnBuyMonthcard(EMonthCardEvents id, VarList varList)
	{
		RefreshView();
	}

	public void InitView()
	{
		m_conf = TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetData(1);
		List<RewardData> list = DataUtil.ParseRewardConfig(m_conf.reward);
		m_ModuleReward.SetGeneralContent(list.get_Item(0));
		m_dayRewardList = DataUtil.ParseRewardConfig(m_conf.dailyReward);
		if (m_lListDayReward != null)
		{
			m_lListDayReward.totalCount = m_dayRewardList.Count;
			m_lListDayReward.ReloadData();
		}
		m_txtTitle.Value = TDWordsTable.GetValue("ui_monthlycard_name");
		m_txtDesc.Value = TDWordsTable.GetValue("ui_monthlycard_claimed");
		m_txtReward.Value = TDWordsTable.GetValue("ui_monthlycard_purchase_get");
		m_goCloudGameDayReward.Value = MJSDKManager.GetChannelCode() != "C001";
		m_txtCloudGameDayReward.Value = TDWordsTable.GetValue("monetization_Cloud_Gaming_01");
		IReadOnlyList<IReadOnlyList<int>> readOnlyList = TDMallGameTable.GetData("MONTHLY_CADR_HOME_BUFF_ITEM").listListVal();
		string arg = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", readOnlyList.get_Item(0).get_Item(0), readOnlyList.get_Item(0).get_Item(1)).Get<string, string>("icon");
		IReadOnlyList<int> readOnlyList2 = TDMallGameExtend.listVal(TDMallGameTable.GetData("MONTHLY_CADR_HOME_BUFF_VALUE"));
		string arg2 = $"<p={arg} w=50.4 h=50.4/>";
		int num = readOnlyList2.get_Item(0) / 100;
		m_txtRewardBuff.Value = TDWordsTable.Get("ui_monthlycard_desc_homeexchange", arg2, "");
		m_txtRewardBuffNum.Value = $"{num}%";
		m_txtRewardDaily.Value = TDWordsTable.GetValue("ui_monthlycard_desc");
		m_txtMaxDayCount.Value = TDWordsTable.GetValue("ui_monthlycard_purchase_limit");
		m_txtBuy.Value = TDWordsTable.GetValue("ui_monthlycard_btn");
		MJSDKProductInfo nonMallGoodsSDKProductInfo = StoreManager.GetStore<ShopStore>().GetNonMallGoodsSDKProductInfo(MONTHLYCARD_PURCHASEID);
		m_txtPrice.Value = ((nonMallGoodsSDKProductInfo == null) ? TDWordsTable.GetValue("ui_mallshop_not_sdk_btntext") : nonMallGoodsSDKProductInfo.priceDisplay);
		TDPurchaseSdk monthlyCardSdkCfg = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(MONTHLYCARD_PURCHASEID);
		List<int> purchaseSdkIdList = new List<int> { MONTHLYCARD_PURCHASEID };
		StoreManager.GetStore<ShopStore>().GetNoneMallSDKProductInfo(purchaseSdkIdList, (List<MJSDKProductInfo> sdkDataList) =>
		{
			if (sdkDataList.Count <= 0)
			{
				MJLog.LogError("未能成功获取月卡(purchase id = {0})的SDKProductInfo", MONTHLYCARD_PURCHASEID, ELogModule.Shop);
				return;
			}
			foreach (MJSDKProductInfo sdkData in sdkDataList)
			{
				if (monthlyCardSdkCfg != null && sdkData.itemId == monthlyCardSdkCfg.itemId)
				{
					m_monthlyCardInfo = sdkData;
					m_txtPrice.Value = m_monthlyCardInfo.priceDisplay;
					break;
				}
			}
		});
	}

	public void RefreshView()
	{
		TDMonthlyCard data = TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetData(1);
		m_goMaxDayCount.Value = m_MonthCardStore.GetMonthCardRemainDay() >= data.maxDay;
		int monthCardRemainDay = m_MonthCardStore.GetMonthCardRemainDay();
		m_goRemainTime.Value = true;
		m_goRemainTimeBuff.Value = m_MonthCardStore.GetHasMonthCard();
		m_txtRemainTimeBuff.Value = TDWordsTable.GetValue("ui_monthlycard_homeexchange_bufftime");
		m_MonthCardStore.GetMonthCardRemainBuffTime();
		m_goRemainTimeBuffDay.Value = false;
		m_goRemainTimeBuffHour.Value = false;
		m_goRemainTimeBuffMinute.Value = false;
		m_goRemainTimeBuffSecond.Value = false;
		if (m_MonthCardStore.GetMonthCardRemainDay() > 0)
		{
			m_goRemainTimeBuffDay.Value = true;
			m_goRemainTimeBuffHour.Value = true;
			m_txtRemainTimeBuffDay.Value = m_MonthCardStore.GetMonthCardRemainDay().ToString();
			m_txtRemainTimeBuffHour.Value = m_MonthCardStore.GetMonthCardRemainHour().ToString();
		}
		else if (m_MonthCardStore.GetMonthCardRemainMinute() > 0 || m_MonthCardStore.GetMonthCardRemainHour() > 0)
		{
			m_goRemainTimeBuffHour.Value = true;
			m_goRemainTimeBuffMinute.Value = true;
			m_txtRemainTimeBuffHour.Value = m_MonthCardStore.GetMonthCardRemainHour().ToString();
			m_txtRemainTimeBuffMinute.Value = m_MonthCardStore.GetMonthCardRemainMinute().ToString();
		}
		else
		{
			m_goRemainTimeBuffMinute.Value = true;
			m_goRemainTimeBuffSecond.Value = true;
			m_txtRemainTimeBuffMinute.Value = m_MonthCardStore.GetMonthCardRemainMinute().ToString();
			m_txtRemainTimeBuffSecond.Value = m_MonthCardStore.GetMonthCardRemainSecond().ToString();
		}
		m_goAlreadyGet.Value = m_MonthCardStore.GetHasOpenedMonthCardPage();
		if (m_MonthCardStore.GetHasMonthCard())
		{
			if (monthCardRemainDay > 0)
			{
				string arg = TDWordsTable.Get("ui_timeUtil_08", $"{monthCardRemainDay}");
				m_txtRemainTime.Value = string.Format("{0}{1}", TDWordsTable.GetValue("ui_monthlycard_remain_days_caption"), arg);
			}
			else
			{
				m_txtRemainTime.Value = TDWordsTable.GetValue("ui_monthlycard_less_day_desc");
			}
		}
		else
		{
			m_txtRemainTime.Value = TDWordsTable.GetValue("ui_monthlycard_not__desc");
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_layoutBuffTip);
	}

	private void OnAddDayRewardCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellMonthlyCardDailyReward cellMonthlyCardDailyReward = m_tableComponent.Spawn(cell.gameObject, id);
		if (id < m_dayRewardList.Count)
		{
			cellMonthlyCardDailyReward.SetGeneralContent(m_dayRewardList.get_Item(id));
		}
		m_lListDayReward.SetTableComponent(bAdd: true, id, cellMonthlyCardDailyReward);
	}

	private void OnDayChange(EPlayerEvent id, VarList args)
	{
		if (m_MonthCardStore.GetHasMonthCard() && m_moduleShopRecommendMonthlyCard.gameObject.activeInHierarchy)
		{
			string value = TDWordsTable.GetValue("tips_common_refresh");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			UIManager.BackToRoot();
		}
	}

	private void PlayEnterAnim(EShopEvent id, VarList args)
	{
		m_TimerComponent.AddTimerOnce("anim_shop_monthlycard_in", (float t) =>
		{
			m_goRoot.Value = true;
			m_moduleShopRecommendMonthlyCard.Play("anim_shop_monthlycard_in");
			m_goBlockHit.Value = true;
			m_TimerComponent.AddTimerOnce("anim_shop_monthlycard_in_wait", (float num) =>
			{
				m_goBlockHit.Value = false;
			}, 1.5f);
			GameAudioManager.PlaySound("Play_SFX_System_UI_MonthlyPass_Signing_Open");
			m_hasInitPlayed = true;
		}, 0.5f);
	}

	private void OnClickBuy()
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckBanSystemAndTip(64) && m_shopStore.IsShopRecommendSystemOpen() && !m_MonthCardStore.CheckAndShowPurchaseLimit())
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_MonthlyPass_Signing_Comfirm");
			TDMonthlyCard data = TDBaseTable<TDMonthlyCardTable, TDMonthlyCard, int>.GetData(MONTHLYCARD_PURCHASEID);
			StoreManager.GetStore<ShopStore>().BuyNoneMallPurchaseGoods(MONTHLYCARD_PURCHASEID, data.name.value, 1, () =>
			{
				GameUtil.LogClientADEvent("purchase_month_card");
				EventAdapter<EMonthCardEvents>.instance.Dispatch(EMonthCardEvents.BuyMonthCard);
			});
		}
	}

	private void onPointEnterBuy()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_MonthlyPass_Signing_Hover_Stay");
	}

	private void onPointExitBuy()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_MonthlyPass_Signing_Hover_Leave");
	}

	private void OnClickQuestion()
	{
		int introductionId = m_tdShopRecommend.introductionId;
		if (introductionId != 0)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("groupId", introductionId);
			UIManager.Open("pageCommonIntroduction", luaOptions);
		}
	}

	public override void SetTimeTxt(string txt)
	{
		_ = bind;
	}
}
