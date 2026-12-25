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

	public void FillRewardItemInfo(CatBoxRewardItem p1)
	{
		m_bagItem = p1.RewardBagItem;
		if (p1.RemainAmount <= 0)
		{
			m_remainState.SetToUIStateExtra("LeftOutText");
		}
		else
		{
			m_remainState.SetToUIStateExtra("BottomText");
			string p2 = string.Format(StringTableId.StringTableId_CatBoxRemainAmount.GetString(), p1.RemainAmount);
			m_RemainAmountText.SetTextSafely(p2);
		}
		Sprite sprite = AssetUtility.GetSprite(p1.RewardBagItem.ItemConfig.ItemIcon);
		m_itemImg.SetSpriteSafely(sprite);
		m_countText.SetTextSafely(p1.RewardBagItem.m_count);
	}

	private void OnItemBtnClick()
	{
		if (ActionOnItemClick != null)
		{
			ActionOnItemClick(m_bagItem);
		}
	}
}
