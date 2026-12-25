using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WishJewelryRewardPreviewPanelUIController : UIControllerBase
{
	private GameObjectPool<WishJewelryRewardPreviewGroupUIController> m_itemPool = new GameObjectPool<WishJewelryRewardPreviewGroupUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ScrollView/Viewport/Content/ItemBigGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupItemObj;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupRoot;

	[AutoBind("./Prefab/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemObj;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	public event Action<GameObject, int> EventOnRewardItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<WishJewelrySelectItemUIController>(m_rewardItemObj);
		GameObjectUtility.AddControllerToGameObject<WishJewelryRewardPreviewGroupUIController>(m_groupItemObj);
		m_itemPool.Setup(m_groupItemObj, m_groupRoot);
		m_groupItemObj.SetActiveSafely(p2: false);
		m_rewardItemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1)
	{
		ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = GameStaticVar.gamePlayer._0024Iee(p1);
		m_itemPool.Deactive();
		int num = 0;
		foreach (int poolId in configDataWishJewelryOperationalInfo.PoolIds)
		{
			bool p2 = false;
			WishJewelryRewardPreviewGroupUIController wishJewelryRewardPreviewGroupUIController = m_itemPool.Allocate(out p2);
			if (p2)
			{
				wishJewelryRewardPreviewGroupUIController.Init(m_rewardItemObj);
				wishJewelryRewardPreviewGroupUIController.EventOnRewardItemClick += OnRewardItemClick;
			}
			wishJewelryRewardPreviewGroupUIController.UpdateItem(num, poolId);
			num++;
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
