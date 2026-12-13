using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATRechargeSignGiftUIController : MonoBehaviour
{
	private int m_giftCnfId;

	private int m_weekCnfId;

	private ulong m_instanceId;

	private ActivityParam m_param = new ActivityParam();

	public Text m_nameTxt;

	public Text m_buyCountTxt;

	public Text m_discountTxt;

	public Text m_originPriceTxt;

	public Text m_priceTxt;

	public CommonUIStateController m_buyStateCtrl;

	public CommonUIStateController m_priceCtrl;

	public List<OPATRechargeSignGiftItemUIController> m_dayCtrls = new List<OPATRechargeSignGiftItemUIController>();

	public Action<ILBOperationalActivityBase, ActivityParam> m_onPanelItemClickCb;

	public void Awake()
	{
		m_nameTxt = transform.Find("TopGroup/LeftGroup/TitleText").GetComponent<Text>();
		m_buyCountTxt = transform.Find("TopGroup/LeftGroup/LimitBuyNumText").GetComponent<Text>();
		m_discountTxt = transform.Find("DiscountGroup/Text").GetComponent<Text>();
		m_originPriceTxt = transform.Find("TopGroup/RightGroup/OrigialPriceGroup/PriceGroup/Text").GetComponent<Text>();
		m_priceTxt = transform.Find("TopGroup/RightGroup/FreeButton/PriceGroup/Text").GetComponent<Text>();
		m_buyStateCtrl = transform.Find("TopGroup/RightGroup").GetComponent<CommonUIStateController>();
		m_priceCtrl = transform.Find("TopGroup/RightGroup/FreeButton").GetComponent<CommonUIStateController>();
		string[] array = new string[7] { "Day1", "Day2", "Day3", "Day4", "Day5", "Day6", "Day7" };
		for (int i = 0; i < array.Length; i++)
		{
			OPATRechargeSignGiftItemUIController item = transform.Find(array[i]).gameObject.AddComponent<OPATRechargeSignGiftItemUIController>();
			m_dayCtrls.Add(item);
		}
		transform.Find("TopGroup/RightGroup/FreeButton").GetComponent<ButtonEx>().OnClick.AddListener(OnBuyBtnClick);
	}

	public void UpdateView(ulong _1, int _1, int _1)
	{
		m_instanceId = _1;
		m_giftCnfId = _1;
		m_weekCnfId = _1;
		m_param.P1 = m_giftCnfId;
		m_param.P2 = _1;
		m_param.P3 = 0;
		LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase = OperateActivityUIUtil.GetActivityInfo(_1) as LBRechargeSignOperationalActivityBase;
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		ConfigDataWeekRechargeSignInfo configDataWeekRechargeSignInfo = ConfigDataLoader.Instance.GetConfigDataWeekRechargeSignInfo(_1);
		if (configDataGiftStoreItemInfo != null && configDataWeekRechargeSignInfo != null && lBRechargeSignOperationalActivityBase != null)
		{
			m_nameTxt.text = ConfigDataUtils._0024MGb(configDataGiftStoreItemInfo.NameStrKey);
			double num = (configDataWeekRechargeSignInfo.IsDefaultActive ? 0.0 : configDataGiftStoreItemInfo.Discount);
			m_discountTxt.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_Discount), num.ToString("F1") + "<size=30>") + "</size>";
			m_discountTxt.transform.parent.SetActiveSafely(num > 0.0010000000474974513);
			m_buyStateCtrl.SetToUIStateExtra((!configDataWeekRechargeSignInfo.IsDefaultActive && lBRechargeSignOperationalActivityBase._0024Eje(configDataWeekRechargeSignInfo.ID)) ? "BoughtButton" : "FreeButton");
			if (!m_buyStateCtrl.CheckCurrentUIState("BoughtButton"))
			{
				m_priceCtrl.SetToUIStateExtra(configDataWeekRechargeSignInfo.IsDefaultActive ? "Free" : "Price");
			}
			m_buyCountTxt.text = (lBRechargeSignOperationalActivityBase._0024Eje(configDataWeekRechargeSignInfo.ID) ? "(1/1)" : "(0/1)");
			double price = configDataGiftStoreItemInfo.Price;
			string text = "¥";
			m_priceTxt.text = (IsGiftExpired() ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_Mail_Expired) : (text + " " + price));
			double num2 = ((configDataGiftStoreItemInfo.Discount > 0.0) ? (price * 10.0 / configDataGiftStoreItemInfo.Discount) : price);
			m_originPriceTxt.text = text + " " + Mathf.CeilToInt((float)num2);
			for (int i = 0; i < m_dayCtrls.Count; i++)
			{
				m_dayCtrls.get_Item(i).m_onPanelItemClickCb = m_onPanelItemClickCb;
				m_dayCtrls.get_Item(i).UpdateView(m_instanceId, m_giftCnfId, m_weekCnfId, i + 1);
			}
		}
	}

	private void OnBuyBtnClick()
	{
		LBRechargeSignOperationalActivityBase arg = OperateActivityUIUtil.GetActivityInfo(m_instanceId) as LBRechargeSignOperationalActivityBase;
		ConfigDataWeekRechargeSignInfo configDataWeekRechargeSignInfo = ConfigDataLoader.Instance.GetConfigDataWeekRechargeSignInfo(m_weekCnfId);
		if ((configDataWeekRechargeSignInfo == null || !configDataWeekRechargeSignInfo.IsDefaultActive) && !IsGiftExpired() && m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(arg, m_param);
		}
	}

	private bool IsGiftExpired()
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(m_giftCnfId);
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) || configDataGiftStoreItemInfo == null)
		{
			return false;
		}
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		if (!(currServerTime < configDataGiftStoreItemInfo.ShowStartDateTime))
		{
			return currServerTime >= configDataGiftStoreItemInfo.ShowEndDateTime;
		}
		return true;
	}
}
