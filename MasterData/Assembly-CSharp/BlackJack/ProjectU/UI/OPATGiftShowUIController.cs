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

	public void UpdateView(ConfigDataGiftStoreItemInfo _1, ulong _1)
	{
		m_activity = GameStaticVar.gamePlayer._0024DTD(_1);
		m_storeItemcfg = _1;
		m_discountPercentText.text = _1.Discount.ToString();
		m_giftTitle.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		bool flag = _1.StoreItemRefreshParam == 1;
		int num = GameStaticVar.gamePlayer._0024TTD(_1.ID)?.BoughtNum ?? 0;
		int count = _1.Count;
		m_remainBuyTimeText.text = $"（{num}/{count}）";
		string format = ((!flag) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_BuyLimit) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_DayBuyLimit));
		m_buyLimitText.text = string.Format(format, count);
		bool flag2 = num >= count;
		m_state.SetToUIStateExtra(flag2 ? "SoldOUt" : "Normal");
		ShowPrice(_1);
		ShowInternalItems(_1.ID, _1.Reward, flag2);
		DateTime dateTime = ((_1.ShowEndDateTime == DateTime.MaxValue) ? m_activity._0024gCe() : _1.ShowEndDateTime);
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
		double num2 = Math.Ceiling((dateTime - GameStaticVar.gamePlayer._0024Jpd()).TotalDays);
		m_remainDayText.text = num2 + text;
	}

	private void ShowPrice(ConfigDataGiftStoreItemInfo _1)
	{
		bool flag = _1.Discount != 0.0;
		m_priceAfterDiscount.text = _1.Price.ToString("0.##");
		double num;
		if (!flag)
		{
			num = _1.Price;
		}
		else
		{
			double num2 = _1.Discount / 10.0;
			num = Mathf.CeilToInt((float)(_1.Price / num2));
		}
		m_priceBeforeDiscount.text = num.ToString();
		TryShowVoucher(_1);
		m_discountRoot.SetActiveSafely(flag);
		m_priceLineImage.SetActiveSafely(flag);
		m_priceBeforeDiscount.SetActiveSafely(flag);
	}

	private void TryShowVoucher(ConfigDataGiftStoreItemInfo _1)
	{
		bool flag = false;
		int num = GameDoPay.PDSDKGetGoods().FindIndex((GameDoPay.PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == _1.GoodsRegisterId);
		if (num >= 0)
		{
			GameDoPay.PDSDKGetGoods().get_Item(num);
		}
		m_currencyTypeState.SetToUIStateExtra(flag ? "Cash" : "Number", true);
	}

	private void ShowInternalItems(int _1, List<ItemInfo> _1, bool _1)
	{
		int count = _1.Count;
		m_threeeItemRoot.SetActiveSafely(_1: false);
		m_twoItemRoot.SetActiveSafely(_1: false);
		m_oneItemRoot.SetActiveSafely(_1: false);
		m_moreLabel.SetActiveSafely(_1: false);
		switch (count)
		{
		case 0:
			Debug.LogError("No item configured in storeItemInfo id {0}", _1);
			break;
		case 1:
			m_oneItemRoot.SetActiveSafely(_1: true);
			GenerateRewardItems(_1, m_oneItemRoot, _1);
			break;
		case 2:
			m_twoItemRoot.SetActiveSafely(_1: true);
			GenerateRewardItems(_1, m_twoItemRoot, _1);
			break;
		case 3:
			m_threeeItemRoot.SetActiveSafely(_1: true);
			GenerateRewardItems(_1, m_threeeItemRoot, _1);
			break;
		default:
			m_threeeItemRoot.SetActiveSafely(_1: true);
			m_moreLabel.SetActiveSafely(_1: true);
			m_moreLabelState.SetToUIStateExtra(_1 ? "Soldout" : "Normal");
			GenerateRewardItems(_1, m_threeeItemRoot, _1);
			break;
		}
	}

	private void GenerateRewardItems(List<ItemInfo> _1, GameObject _1, bool _1)
	{
		for (int i = 0; i < _1.transform.childCount; i++)
		{
			if (i < _1.Count)
			{
				Transform child = _1.transform.GetChild(i);
				ItemInfo itemInfo = _1.get_Item(i);
				CommonItemIconUIController commonItemIconUIController = ((child.childCount != 0) ? child.GetComponentInChildren<CommonItemIconUIController>() : CommonItemIconUIController.CreateItemIcon(child, null));
				commonItemIconUIController.SetItemInfo(itemInfo);
				commonItemIconUIController.RegisterDefaultItemClick();
				commonItemIconUIController.SetDark(_1);
			}
		}
	}
}
