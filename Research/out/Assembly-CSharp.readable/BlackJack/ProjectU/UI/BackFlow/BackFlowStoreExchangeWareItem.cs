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

	public override void FillItem(ExchangeStoreItem p1)
	{
		base.FillItem(p1);
		FillGoods(p1);
		FillLimit(p1);
	}

	private void FillGoods(ExchangeStoreItem p1)
	{
		m_exchangeItem = p1;
		ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = p1._0024NHb();
		UIUtility.SetItemIcon(m_goodsItemIconImage, configDataExchangeStoreItemInfo.ItemId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataExchangeStoreItemInfo.ItemId);
		UIUtility.SetRareImg(m_goodsItemQulity, configDataItemInfo.Rarity);
		m_goodsItemName.SetTextSafely(ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey));
		if (configDataExchangeStoreItemInfo.NeedItems.Count > 0)
		{
			m_itemPrice.SetTextSafely(configDataExchangeStoreItemInfo.NeedItems.get_Item(0).Count);
		}
		else
		{
			m_itemPrice.SetTextSafely(string.Empty);
		}
		m_goodsNum.SetTextSafely(configDataExchangeStoreItemInfo.Count);
		m_stateCtrl.SetToUIStateExtra(p1._0024RHb() ? "Seldout" : "Normal");
	}

	private void FillLimit(ExchangeStoreItem p1)
	{
		m_limitGroup.SetActiveSafely(p1._0024PHb() > 0);
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_BuyLimit);
		if (!string.IsNullOrEmpty(text))
		{
			m_limitTitleText.SetTextSafely(string.Format(text, p1._0024PHb()));
			m_limitValueText.SetTextSafely($"({p1._0024pHb()}/{p1._0024PHb()})");
		}
	}

	private void OnBuyBtnClick()
	{
		if (!m_exchangeItem._0024RHb() && ActionOnItemClick != null)
		{
			ActionOnItemClick(m_data);
		}
	}
}
