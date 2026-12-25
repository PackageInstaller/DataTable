using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WishJewelrySelectUIController : UIControllerBase
{
	private List<WishJewelrySelectItemUIController> m_rewardList = new List<WishJewelrySelectItemUIController>();

	private GameObjectPool<WishJewelrySelectItemUIController> m_rewardPool = new GameObjectPool<WishJewelrySelectItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ApplyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Detail/ScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemObj;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/DetailText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	public event Action<GameObject, int> EventOnRewardItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<WishJewelrySelectItemUIController>(m_itemObj);
		m_rewardPool.Setup(m_itemObj, m_itemRoot);
		m_itemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitPanel(int p1, List<int> p2)
	{
		m_rewardPool.Deactive();
		m_rewardList.Clear();
		foreach (int item in p2)
		{
			bool p3 = false;
			WishJewelrySelectItemUIController wishJewelrySelectItemUIController = m_rewardPool.Allocate(out p3);
			if (p3)
			{
				wishJewelrySelectItemUIController.InitItem(OnRewardItemClick);
			}
			wishJewelrySelectItemUIController.UpdateItem(item);
			m_rewardList.Add(wishJewelrySelectItemUIController);
		}
		ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(p1);
		m_descText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_WishJewelrySelectTip), configDataWishJewelryPoolInfo.TrackUpTimes - 1));
	}

	public void UpdatePanel(int p1, int p2)
	{
		WishJewelryPoolInfo poolInfo = WishJewelryUIUtil.GetPoolInfo(p2);
		foreach (WishJewelrySelectItemUIController reward in m_rewardList)
		{
			reward.RefreshItem(poolInfo.CurTrackItemId == reward.ItemId, p1 == reward.ItemId, p3: false);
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
