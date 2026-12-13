using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CatBoxGiftItemUIController : UIControllerBase
{
	public Action<BagItem> ActionOnItemClick;

	private BagItem m_bagItem;

	[AutoBind("./TextSwitch", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_remainState;

	[AutoBind("./ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImg;

	[AutoBind("./ItemImage/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countText;

	[AutoBind("./BottomText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_RemainAmountText;

	[AutoBind("./ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.AddClickListener(OnItemBtnClick);
	}

	public void FillRewardItemInfo(CatBoxRewardItem _1)
	{
		m_bagItem = _1.RewardBagItem;
		if (_1.RemainAmount <= 0)
		{
			m_remainState.SetToUIStateExtra("LeftOutText");
		}
		else
		{
			m_remainState.SetToUIStateExtra("BottomText");
			string text = string.Format(StringTableId.StringTableId_CatBoxRemainAmount.GetString(), _1.RemainAmount);
			m_RemainAmountText.SetTextSafely(text);
		}
		Sprite sprite = AssetUtility.GetSprite(_1.RewardBagItem.ItemConfig.ItemIcon);
		m_itemImg.SetSpriteSafely(sprite);
		m_countText.SetTextSafely(_1.RewardBagItem.m_count);
	}

	private void OnItemBtnClick()
	{
		if (ActionOnItemClick != null)
		{
			ActionOnItemClick(m_bagItem);
		}
	}
}
