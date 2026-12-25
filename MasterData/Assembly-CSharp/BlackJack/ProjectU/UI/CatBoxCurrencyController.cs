using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CatBoxCurrencyController : UIControllerBase
{
	public Action<int> AvtionOnCostItemClick;

	private int m_costItemId;

	[AutoBind("./Currency1/ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickAreaBtn;

	[AutoBind("./Currency1/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_costImg;

	[AutoBind("./Currency1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_coinCount;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickAreaBtn.AddClickListener(OnCoinAreaClick);
	}

	public void FillContent(BagItem p1)
	{
		m_costItemId = p1.m_itemId;
		Sprite sprite = AssetUtility.GetSprite(p1.ItemConfig.ItemIcon);
		m_costImg.SetSpriteSafely(sprite);
		m_coinCount.SetTextSafely(p1.m_count);
	}

	private void OnCoinAreaClick()
	{
		if (AvtionOnCostItemClick != null)
		{
			AvtionOnCostItemClick(m_costItemId);
		}
	}
}
