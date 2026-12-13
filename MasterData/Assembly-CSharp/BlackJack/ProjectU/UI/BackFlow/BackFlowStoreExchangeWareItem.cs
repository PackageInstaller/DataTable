using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class BackFlowStoreExchangeWareItem : StoreItem<ExchangeStoreItem>
{
	public Action<ExchangeStoreItem> ActionOnItemClick;

	private ExchangeStoreItem m_exchangeItem;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyBtn;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_goodsItemQulity;

	[AutoBind("./ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_goodsItemIconImage;

	[AutoBind("./ItemNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_goodsItemName;

	[AutoBind("./ItemValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemPrice;

	[AutoBind("./ItemCount", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_goodsNum;

	[AutoBind("./LimitGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitGroup;

	[AutoBind("./LimitGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitTitleText;

	[AutoBind("./LimitGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitValueText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buyBtn.AddClickListener(OnBuyBtnClick);
	}

	public override void FillItem(ExchangeStoreItem _1)
	{
		base.FillItem(_1);
		FillGoods(_1);
		FillLimit(_1);
	}

	private void FillGoods(ExchangeStoreItem _1)
	{
		m_exchangeItem = _1;
		ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = _1._0024fhb();
		UIUtility.SetItemIcon(m_goodsItemIconImage, configDataExchangeStoreItemInfo.ItemId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataExchangeStoreItemInfo.ItemId);
		UIUtility.SetRareImg(m_goodsItemQulity, configDataItemInfo.Rarity);
		m_goodsItemName.SetTextSafely(ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey));
		if (configDataExchangeStoreItemInfo.NeedItems.Count > 0)
		{
			m_itemPrice.SetTextSafely(configDataExchangeStoreItemInfo.NeedItems.get_Item(0).Count);
		}
		else
		{
			m_itemPrice.SetTextSafely(string.Empty);
		}
		m_goodsNum.SetTextSafely(configDataExchangeStoreItemInfo.Count);
		m_stateCtrl.SetToUIStateExtra(_1._0024jhb() ? "Seldout" : "Normal");
	}

	private void FillLimit(ExchangeStoreItem _1)
	{
		m_limitGroup.SetActiveSafely(_1._0024hhb() > 0);
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_BuyLimit);
		if (!string.IsNullOrEmpty(text))
		{
			m_limitTitleText.SetTextSafely(string.Format(text, _1._0024hhb()));
			m_limitValueText.SetTextSafely($"({_1._0024Ghb()}/{_1._0024hhb()})");
		}
	}

	private void OnBuyBtnClick()
	{
		if (!m_exchangeItem._0024jhb() && ActionOnItemClick != null)
		{
			ActionOnItemClick(m_data);
		}
	}
}
