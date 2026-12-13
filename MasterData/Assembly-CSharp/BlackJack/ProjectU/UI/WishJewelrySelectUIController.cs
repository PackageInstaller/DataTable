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
		m_itemObj.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel(int _1, List<int> _1)
	{
		m_rewardPool.Deactive();
		m_rewardList.Clear();
		foreach (int item in _1)
		{
			bool _2 = false;
			WishJewelrySelectItemUIController wishJewelrySelectItemUIController = m_rewardPool.Allocate(out _2);
			if (_2)
			{
				wishJewelrySelectItemUIController.InitItem(OnRewardItemClick);
			}
			wishJewelrySelectItemUIController.UpdateItem(item);
			m_rewardList.Add(wishJewelrySelectItemUIController);
		}
		ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(_1);
		m_descText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_WishJewelrySelectTip), configDataWishJewelryPoolInfo.TrackUpTimes - 1));
	}

	public void UpdatePanel(int _1, int _1)
	{
		WishJewelryPoolInfo poolInfo = WishJewelryUIUtil.GetPoolInfo(_1);
		foreach (WishJewelrySelectItemUIController reward in m_rewardList)
		{
			reward.RefreshItem(poolInfo.CurTrackItemId == reward.ItemId, _1 == reward.ItemId, _1: false);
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
