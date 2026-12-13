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

	public void Init(GameObject _1)
	{
		m_itemObj = _1;
		m_itemPool.Setup(m_itemObj, m_itemRoot);
	}

	public void UpdateItem(int _1, int _1)
	{
		m_text.SetTextSafely(UIUtility.GetComplexChineseNumber(_1 + 1));
		m_itemPool.Deactive();
		ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(_1);
		if (configDataWishJewelryPoolInfo == null)
		{
			return;
		}
		WishJewelryPoolInfo poolInfo = WishJewelryUIUtil.GetPoolInfo(_1);
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataWishJewelryGroupInfo(configDataWishJewelryPoolInfo.CoreGroupID).Items)
		{
			bool _2 = false;
			WishJewelrySelectItemUIController wishJewelrySelectItemUIController = m_itemPool.Allocate(out _2);
			if (_2)
			{
				wishJewelrySelectItemUIController.InitItem(OnRewardItemClick);
			}
			wishJewelrySelectItemUIController.UpdateItem(item);
			wishJewelrySelectItemUIController.RefreshItem(_1: false, _1: false, poolInfo.SelectedCoreItemIds.Contains(item));
			_1++;
		}
	}

	private void OnRewardItemClick(GameObject _1, int _1)
	{
		if (EventOnRewardItemClick != null)
		{
			EventOnRewardItemClick(_1, _1);
		}
	}
}
