using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ShowRewardListUIItemController : UIControllerBase
{
	private GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	[AutoBind("./RewardTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardTitleText;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./ReceivedState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_receivedState;

	public void UpdateView(ShowRewardListInfo p1)
	{
		m_rewardTitleText.text = p1.m_title;
		List<BagItem> showItems = p1.m_showItems;
		m_itemPool.Deactive();
		for (int i = 0; i < showItems.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out var _);
			commonItemIconUIController.SetItemInfo(showItems.get_Item(i));
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		m_receivedState.SetToUIStateExtra(p1.m_isReceive ? "Received" : "Normal");
	}

	protected override void OnBindFiledsCompleted()
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemPool.Setup(asset, m_itemGroup);
	}
}
