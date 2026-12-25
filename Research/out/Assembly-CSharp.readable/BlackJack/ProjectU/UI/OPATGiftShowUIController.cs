using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATGiftShowUIController : UIControllerBase
{
	public const int m_maxDisplayableCount = 3;

	public int[] mSelIdx = new int[StoreCusGiftBuyUICtrl.sMaxCount];

	private ILBOperationalActivityBase m_activity;

	private ConfigDataGiftStoreItemInfo m_storeItemcfg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./ImageBorder2/StateGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_currencyTypeState;

	[AutoBind("./ImageBorder2/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_currencyTypeText;

	[AutoBind("./ImageBorder2/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_priceAfterDiscount;

	[AutoBind("./ImageBorder2/Text (2)", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_priceBeforeDiscount;

	[AutoBind("./ImageBorder2/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_priceLineImage;

	[AutoBind("./DiscountGroupLeft/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_discountPercentText;

	[AutoBind("./DiscountGroupLeft", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_discountRoot;

	[AutoBind("./ImageBorder/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_giftTitle;

	[AutoBind("./ImageBorder3/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_buyLimitText;

	[AutoBind("./ImageBorder3/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_remainBuyTimeText;

	[AutoBind("./SurplusGroup/SurplusValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_remainDayText;

	[AutoBind("./ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_threeeItemRoot;

	[AutoBind("./ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_twoItemRoot;

	[AutoBind("./ItemGroup/more", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_moreLabelState;

	[AutoBind("./ItemGroup/more", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_moreLabel;

	[AutoBind("./ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_oneItemRoot;

	public event Action<int> EventOnBoxClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(() =>
		{
			if (EventOnBoxClicked != null)
			{
				EventOnBoxClicked(m_storeItemcfg.ID);
			}
		});
	}

	public void UpdateView(ConfigDataGiftStoreItemInfo p1, ulong p2)
	{
		m_activity = GameStaticVar.gamePlayer._0024xZD(p2);
		m_storeItemcfg = p1;
		m_discountPercentText.text = p1.Discount.ToString();
		m_giftTitle.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		bool flag = p1.StoreItemRefreshParam == 1;
		int num = GameStaticVar.gamePlayer._0024nae(p1.ID)?.BoughtNum ?? 0;
		int count = p1.Count;
		m_remainBuyTimeText.text = $"（{num}/{count}）";
		string format = ((!flag) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_BuyLimit) : ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_DayBuyLimit));
		m_buyLimitText.text = string.Format(format, count);
		bool flag2 = num >= count;
		m_state.SetToUIStateExtra(flag2 ? "SoldOUt" : "Normal");
		ShowPrice(p1);
		ShowInternalItems(p1.ID, p1.Reward, flag2);
		DateTime dateTime = ((p1.ShowEndDateTime == DateTime.MaxValue) ? m_activity._0024hke() : p1.ShowEndDateTime);
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
		double num2 = Math.Ceiling((dateTime - GameStaticVar.gamePlayer._0024PUd()).TotalDays);
		m_remainDayText.text = num2 + text;
	}

	private void ShowPrice(ConfigDataGiftStoreItemInfo p1)
	{
		bool flag = p1.Discount != 0.0;
		m_priceAfterDiscount.text = p1.Price.ToString("0.##");
		double num;
		if (!flag)
		{
			num = p1.Price;
		}
		else
		{
			double num2 = p1.Discount / 10.0;
			num = Mathf.CeilToInt((float)(p1.Price / num2));
		}
		m_priceBeforeDiscount.text = num.ToString();
		TryShowVoucher(p1);
		m_discountRoot.SetActiveSafely(flag);
		m_priceLineImage.SetActiveSafely(flag);
		m_priceBeforeDiscount.SetActiveSafely(flag);
	}

	private void TryShowVoucher(ConfigDataGiftStoreItemInfo p1)
	{
		bool flag = false;
		int num = GameDoPay.PDSDKGetGoods().FindIndex((GameDoPay.PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == p1.GoodsRegisterId);
		if (num >= 0)
		{
			GameDoPay.PDSDKGetGoods().get_Item(num);
		}
		m_currencyTypeState.SetToUIStateExtra(flag ? "Cash" : "Number", p2: true);
	}

	private void ShowInternalItems(int p1, List<ItemInfo> p2, bool p3)
	{
		int count = p2.Count;
		m_threeeItemRoot.SetActiveSafely(p2: false);
		m_twoItemRoot.SetActiveSafely(p2: false);
		m_oneItemRoot.SetActiveSafely(p2: false);
		m_moreLabel.SetActiveSafely(p2: false);
		switch (count)
		{
		case 0:
			Debug.LogError("No item configured in storeItemInfo id {0}", p1);
			break;
		case 1:
			m_oneItemRoot.SetActiveSafely(p2: true);
			GenerateRewardItems(p2, m_oneItemRoot, p3);
			break;
		case 2:
			m_twoItemRoot.SetActiveSafely(p2: true);
			GenerateRewardItems(p2, m_twoItemRoot, p3);
			break;
		case 3:
			m_threeeItemRoot.SetActiveSafely(p2: true);
			GenerateRewardItems(p2, m_threeeItemRoot, p3);
			break;
		default:
			m_threeeItemRoot.SetActiveSafely(p2: true);
			m_moreLabel.SetActiveSafely(p2: true);
			m_moreLabelState.SetToUIStateExtra(p3 ? "Soldout" : "Normal");
			GenerateRewardItems(p2, m_threeeItemRoot, p3);
			break;
		}
	}

	private void GenerateRewardItems(List<ItemInfo> p1, GameObject p2, bool p3)
	{
		for (int i = 0; i < p2.transform.childCount; i++)
		{
			if (i < p1.Count)
			{
				Transform child = p2.transform.GetChild(i);
				ItemInfo p4 = p1.get_Item(i);
				CommonItemIconUIController commonItemIconUIController = ((child.childCount != 0) ? child.GetComponentInChildren<CommonItemIconUIController>() : CommonItemIconUIController.CreateItemIcon(child, null));
				commonItemIconUIController.SetItemInfo(p4);
				commonItemIconUIController.RegisterDefaultItemClick();
				commonItemIconUIController.SetDark(p3);
			}
		}
	}
}
