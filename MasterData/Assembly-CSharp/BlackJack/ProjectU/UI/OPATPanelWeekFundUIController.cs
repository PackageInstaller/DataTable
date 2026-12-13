using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelWeekFundUIController : OPATPanelBaseUIController
{
	private List<ConfigDataFundDailySignRewardInfo> m_fundDayRewards = new List<ConfigDataFundDailySignRewardInfo>();

	private List<ActivityParam> m_fundActivityParams = new List<ActivityParam>();

	public Text m_timeText;

	public Text m_timeTextReward;

	public Text m_priceText;

	public GameObject m_disCountGo;

	public Text m_discountText;

	public Text m_oriPriceText;

	public ButtonEx m_getBtn;

	public List<OPATPanelWeekFundItemUIController> m_items = new List<OPATPanelWeekFundItemUIController>();

	private FundInfo fundInfo
	{
		get
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return null;
			}
			return projectUPlayerContext.GamePlayer._0024dUD();
		}
	}

	private ConfigDataFundInfo fundConfig
	{
		get
		{
			if (fundInfo == null)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataFundInfo(fundInfo.Id);
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_timeText = transform.Find("TextGroup/TimeText").GetComponent<Text>();
		m_timeTextReward = transform.Find("TextGroup/TimeTextReward").GetComponent<Text>();
		m_priceText = transform.Find("GetGroup/CountText").GetComponent<Text>();
		m_disCountGo = transform.Find("Discount").gameObject;
		m_discountText = transform.Find("Discount/DiscountText").GetComponent<Text>();
		m_oriPriceText = transform.Find("Discount/ValueText").GetComponent<Text>();
		m_items.Add(transform.Find("DayItem1").gameObject.AddComponent<OPATPanelWeekFundItemUIController>());
		m_items.Add(transform.Find("DayItem2").gameObject.AddComponent<OPATPanelWeekFundItemUIController>());
		m_items.Add(transform.Find("DayItem3").gameObject.AddComponent<OPATPanelWeekFundItemUIController>());
		m_items.Add(transform.Find("DayItem4").gameObject.AddComponent<OPATPanelWeekFundItemUIController>());
		m_items.Add(transform.Find("DayItem5").gameObject.AddComponent<OPATPanelWeekFundItemUIController>());
		m_items.Add(transform.Find("DayItem6").gameObject.AddComponent<OPATPanelWeekFundItemUIController>());
		m_items.Add(transform.Find("DayItem7").gameObject.AddComponent<OPATPanelWeekFundItemUIController>());
		m_getBtn = transform.Find("GetGroup").GetComponent<ButtonEx>();
		m_getBtn.OnClick.AddListener(OnBuyBtnClick);
		for (int i = 0; i < m_items.Count; i++)
		{
			m_items.get_Item(i).EventOnGetBtnClick += OnDailyItemBtnClick;
		}
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		if (null != m_timeText)
		{
			m_timeText.text = OperateActivityUIUtil.GetTimeStr(_1);
		}
		if (null != m_timeTextReward)
		{
			m_timeTextReward.text = OperateActivityUIUtil.GetRewardTimeStr(_1);
		}
		if (fundInfo == null || fundConfig == null)
		{
			return;
		}
		m_getBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(fundInfo.IsActive ? "Got" : "CountText");
		UpdatePrice();
		if (m_fundDayRewards.Count < 1 || m_fundDayRewards.get_Item(0).FundID != fundInfo.Id)
		{
			m_fundDayRewards.Clear();
			foreach (KeyValuePair<int, ConfigDataFundDailySignRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFundDailySignRewardInfo())
			{
				if (item.Value.FundID == fundInfo.Id)
				{
					m_fundDayRewards.Add(item.Value);
				}
			}
			m_fundDayRewards.Sort((ConfigDataFundDailySignRewardInfo configDataFundDailySignRewardInfo2, ConfigDataFundDailySignRewardInfo configDataFundDailySignRewardInfo3) => configDataFundDailySignRewardInfo2.DailySignCount - configDataFundDailySignRewardInfo3.DailySignCount);
			m_fundActivityParams.Clear();
			for (int num = 0; num < m_fundDayRewards.Count; num++)
			{
				m_fundActivityParams.Add(new ActivityParam
				{
					P1 = m_fundDayRewards.get_Item(num).ID
				});
			}
		}
		int num2 = Mathf.Max(m_items.Count, m_fundDayRewards.Count);
		for (int num3 = 0; num3 < num2; num3++)
		{
			ConfigDataFundDailySignRewardInfo configDataFundDailySignRewardInfo = m_fundDayRewards.get_Item(num3);
			m_items.get_Item(num3).UpdateView(configDataFundDailySignRewardInfo, fundInfo.IsActive && fundInfo.SignDayCount >= configDataFundDailySignRewardInfo.DailySignCount, fundInfo.AlreadyGotRewardIds.Contains(configDataFundDailySignRewardInfo.ID));
		}
		for (int num4 = 0; num4 < m_items.Count; num4++)
		{
			m_items.get_Item(num4).SetActiveSafely(num4 < num2);
		}
	}

	private void OnDailyItemBtnClick(ConfigDataFundDailySignRewardInfo _1)
	{
		int num = m_fundDayRewards.IndexOf(_1);
		if (num >= 0 && num < m_fundActivityParams.Count && m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, m_fundActivityParams.get_Item(num));
		}
	}

	private void OnBuyBtnClick()
	{
		if (fundInfo != null && !fundInfo.IsActive && m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, null);
		}
	}

	private void UpdatePrice()
	{
		m_disCountGo.SetActiveSafely(_1: false);
		if (fundConfig == null)
		{
			return;
		}
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(fundConfig.ActiveGiftStoreItemId);
		if (configDataGiftStoreItemInfo != null)
		{
			double price = configDataGiftStoreItemInfo.Price;
			if (configDataGiftStoreItemInfo.Discount > double.Epsilon)
			{
				m_disCountGo.SetActiveSafely(_1: true);
				double num = price * 10.0 / configDataGiftStoreItemInfo.Discount;
				m_oriPriceText.SetTextSafely(Mathf.CeilToInt((float)num).ToString());
				string format = StringTableId.StringTableId_DiscountInfo.GetString();
				m_discountText.SetTextSafely(string.Format(format, configDataGiftStoreItemInfo.Discount.ToString("0.#")));
			}
		}
	}
}
