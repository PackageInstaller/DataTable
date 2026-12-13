using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATLinearGiftUnitUIController : MonoBehaviour
{
	private int m_giftCnfId;

	private ulong m_instanceId;

	private ActivityParam m_param = new ActivityParam();

	public Text m_discountTxt;

	public Text m_originPriceTxt;

	public Text m_priceTxt;

	public CommonUIStateController m_buyStateCtrl;

	public CommonUIStateController m_discountCtrl;

	public Transform m_itemGroup;

	public GameObject m_voucherImage;

	public GameObject m_voucherText;

	public Action<ILBOperationalActivityBase, ActivityParam> m_onPanelItemClickCb;

	public void Awake()
	{
		m_discountTxt = transform.Find("Sale/TextNum").GetComponent<Text>();
		m_originPriceTxt = transform.Find("SaleNum/Text").GetComponent<Text>();
		m_priceTxt = transform.Find("GetButton/Text").GetComponent<Text>();
		m_voucherImage = transform.Find("GetButton/VoucherImage").gameObject;
		m_voucherText = transform.Find("GetButton/TextGroup").gameObject;
		m_buyStateCtrl = transform.Find("GetButton").GetComponent<CommonUIStateController>();
		m_discountCtrl = transform.Find("Sale").GetComponent<CommonUIStateController>();
		m_itemGroup = transform.Find("ItemGroup");
		transform.Find("GetButton").GetComponent<ButtonEx>().OnClick.AddListener(OnBuyBtnClick);
	}

	public void UpdateView(ulong _1, LinearGiftItem _1)
	{
		m_instanceId = _1;
		m_giftCnfId = _1.GiftId;
		LBLinearGiftOperationalActivityBase lBLinearGiftOperationalActivityBase = OperateActivityUIUtil.GetActivityInfo(_1) as LBLinearGiftOperationalActivityBase;
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(m_giftCnfId);
		if (configDataGiftStoreItemInfo == null || lBLinearGiftOperationalActivityBase == null)
		{
			return;
		}
		m_param.P1 = _1.GiftId;
		m_param.P2 = (_1.IsFree ? 1 : 0);
		double num = (_1.IsFree ? 0.0 : configDataGiftStoreItemInfo.Discount);
		bool flag = OperateActivityUIUtil.IsGiftExpired(m_giftCnfId);
		m_discountTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Discount), num.ToString("F1"));
		m_discountCtrl.SetToUIStateExtra(_1.IsFree ? "Free" : "Normal");
		CommonUIStateController buyStateCtrl = m_buyStateCtrl;
		string text;
		if (_1.HasBought)
		{
			text = "Got";
		}
		else if (flag)
		{
			text = "Grey";
		}
		else if (_1.IsFree)
		{
			text = "CanGet";
		}
		else
		{
			text = (_1.IsUnlocked ? "Normal" : "Grey");
		}
		buyStateCtrl.SetToUIStateExtra(text);
		if (!_1.HasBought && !_1.IsFree && !flag)
		{
			bool flag2 = GameDoPay.HaveVoucher(configDataGiftStoreItemInfo);
			m_voucherImage.SetActiveSafely(flag2);
			m_voucherText.SetActiveSafely(flag2);
		}
		List<LinearGiftItem> list = lBLinearGiftOperationalActivityBase._0024rCe();
		bool flag3 = list.get_Item(0) == _1;
		bool flag4 = list.get_Item(list.Count - 1) == _1;
		int num2 = list.IndexOf(_1);
		Transform transform = base.transform.Find("Item0");
		Transform transform2 = base.transform.Find("Item1");
		Transform transform3 = base.transform.Find("Item2");
		Transform transform4 = base.transform.Find("Item3");
		transform.SetActiveSafely(_1: false);
		transform2.SetActiveSafely(_1: false);
		transform3.SetActiveSafely(_1: false);
		transform4.SetActiveSafely(_1: false);
		Transform transform5;
		if (flag4)
		{
			transform5 = transform4;
		}
		else if (flag3)
		{
			transform5 = transform;
		}
		else
		{
			transform5 = ((num2 % 2 == 0) ? transform2 : transform3);
		}
		transform5.SetActiveSafely(_1: true);
		if (null != transform5)
		{
			CommonUIStateController component = transform5.GetComponent<CommonUIStateController>();
			string text2;
			if (_1.HasBought)
			{
				text2 = "Light";
			}
			else
			{
				text2 = (_1.IsUnlocked ? "Canget" : "Normal");
			}
			component.SetToUIStateExtra(text2);
			transform5.Find("Text").GetComponent<Text>().text = (num2 + 1).ToString();
		}
		OperateActivityUIUtil.SetItemGroup(m_itemGroup, configDataGiftStoreItemInfo.Reward);
		double price = configDataGiftStoreItemInfo.Price;
		string text3 = "¥";
		m_priceTxt.text = (flag ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_Mail_Expired) : $"<size=40>{text3}</size>{price}");
		double num3 = ((configDataGiftStoreItemInfo.Discount > 0.0) ? (price * 10.0 / configDataGiftStoreItemInfo.Discount) : price);
		m_originPriceTxt.text = text3 + " " + Mathf.CeilToInt((float)num3);
	}

	private void OnBuyBtnClick()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(m_instanceId);
		if (!OperateActivityUIUtil.IsGiftExpired(m_giftCnfId) && m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(activityInfo, m_param);
		}
	}
}
