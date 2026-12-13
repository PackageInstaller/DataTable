using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FestivalGiftBoxUIController : UIControllerBase
{
	public ConfigDataGiftStoreItemInfo m_giftCfg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./DiscountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_discountText;

	[AutoBind("./DiscountGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_discountGroup;

	[AutoBind("./ImageBorder/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./SurplusGroup/SurplusValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_remainDayText;

	[AutoBind("./ImageBorder2/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_currencyType;

	[AutoBind("./ImageBorder2/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_priceAfterDiscount;

	[AutoBind("./ImageBorder2/Text (2)", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_priceBeforeDiscount;

	[AutoBind("./ImageBorder2/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_priceLineImage;

	[AutoBind("./ImageBorder3/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_buyLimitText;

	[AutoBind("./ImageBorder3/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_remainBuyTimeText;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_giftImage;

	public event Action<int> EventOnBoxClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(() =>
		{
			if (EventOnBoxClicked != null)
			{
				EventOnBoxClicked(m_giftCfg.ID);
			}
		});
	}

	public void UpdateView(ConfigDataGiftStoreItemInfo _1, E_Discount_Pos _1, E_Discount_Color _1, ILBOperationalActivityBase _1)
	{
		m_giftCfg = _1;
		m_discountText.text = _1.Discount.ToString();
		m_titleText.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		m_giftImage.sprite = AssetUtility.GetSprite(_1.BigAdvertisingImage);
		int num = GameStaticVar.gamePlayer._0024TTD(_1.ID)?.BoughtNum ?? 0;
		int count = _1.Count;
		m_remainBuyTimeText.text = $"（{num}/{count}）";
		string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_BuyLimit);
		m_buyLimitText.text = string.Format(format, count);
		string text = ((num >= count) ? "SoldOut" : "Normal");
		m_state.SetToUIStateExtra(text);
		UpdatePrice(_1);
		DateTime dateTime = ((_1.ShowEndDateTime == DateTime.MaxValue) ? _1._0024gCe() : _1.ShowEndDateTime);
		string text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
		double num2 = Math.Ceiling((dateTime - GameStaticVar.gamePlayer._0024Jpd()).TotalDays);
		m_remainDayText.text = num2 + text2;
	}

	private void UpdatePrice(ConfigDataGiftStoreItemInfo _1)
	{
		m_priceBeforeDiscount.SetActiveSafely(_1: true);
		m_priceLineImage.SetActiveSafely(_1: true);
		m_discountGroup.SetActiveSafely(_1: true);
		m_priceAfterDiscount.text = _1.Price.ToString("0.##");
		double num;
		if (_1.Discount == 0.0)
		{
			num = _1.Price;
			m_priceBeforeDiscount.SetActiveSafely(_1: false);
			m_priceLineImage.SetActiveSafely(_1: false);
			m_discountGroup.SetActiveSafely(_1: false);
		}
		else
		{
			double num2 = _1.Discount / 10.0;
			num = Mathf.CeilToInt((float)(_1.Price / num2));
		}
		m_priceBeforeDiscount.text = num.ToString();
	}

	private void UpdateDiscountState(bool _1)
	{
	}
}
