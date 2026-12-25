using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WishJewelryRewardPreviewGroupUIController : UIControllerBase
{
	private GameObject m_itemObj;

	private GameObjectPool<WishJewelrySelectItemUIController> m_itemPool = new GameObjectPool<WishJewelrySelectItemUIController>();

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./ItemScrollView/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	public event Action<GameObject, int> EventOnRewardItemClick;

	public void Init(GameObject p1)
	{
		m_itemObj = p1;
		m_itemPool.Setup(m_itemObj, m_itemRoot);
	}

	public void UpdateItem(int p1, int p2)
	{
		m_text.SetTextSafely(UIUtility.GetComplexChineseNumber(p1 + 1));
		m_itemPool.Deactive();
		ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(p2);
		if (configDataWishJewelryPoolInfo == null)
		{
			return;
		}
		WishJewelryPoolInfo poolInfo = WishJewelryUIUtil.GetPoolInfo(p2);
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataWishJewelryGroupInfo(configDataWishJewelryPoolInfo.CoreGroupID).Items)
		{
			bool p3 = false;
			WishJewelrySelectItemUIController wishJewelrySelectItemUIController = m_itemPool.Allocate(out p3);
			if (p3)
			{
				wishJewelrySelectItemUIController.InitItem(OnRewardItemClick);
			}
			wishJewelrySelectItemUIController.UpdateItem(item);
			wishJewelrySelectItemUIController.RefreshItem(p1: false, p2: false, poolInfo.SelectedCoreItemIds.Contains(item));
			p1++;
		}
	}

	private void OnRewardItemClick(GameObject p1, int p2)
	{
		if (EventOnRewardItemClick != null)
		{
			EventOnRewardItemClick(p1, p2);
		}
	}
}
