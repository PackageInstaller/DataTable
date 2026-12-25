using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeSelectGetRewardUIController : UIControllerBase
{
	public Action ActionOnRewardPanelClose;

	private GameObjectPool<RewardItemWithTagUIController> m_selectRewardItemPool = new GameObjectPool<RewardItemWithTagUIController>();

	private GameObjectPoolIns m_selectRewardBgIconPool = new GameObjectPoolIns();

	private Action m_endAction;

	private bool m_isShowEnd;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCardGetStateCtrl;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_selectCardGetButton;

	[AutoBind("./Detail/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectCardRewardContent;

	[AutoBind("./Detail/ItemListScrollView/Viewport/PointContent", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectCardRewardPointContent;

	[AutoBind("./Detail/ItemListScrollView/Viewport/PointContent/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectCardRewardPoint;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_showEndButton;

	public void ShowAni(Action p1)
	{
		m_endAction = p1;
		m_showEndButton.SetActiveSafely(p2: true);
		m_isShowEnd = true;
		m_selectCardGetStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				EndAction();
			}
		});
		m_selectCardRewardContent.SetActiveSafely(p2: false);
		Singleton<TimerManager>.Instance.Start(2f, () =>
		{
			m_selectCardRewardContent.SetActiveSafely(p2: true);
		});
	}

	public void ShowSelectRecipeRewardView(List<BagItem> p1)
	{
		m_selectCardRewardPointContent.SetActiveSafely(p2: true);
		m_selectRewardItemPool.Deactive();
		m_selectRewardBgIconPool.Deactive();
		for (int i = 0; i < p1.Count; i++)
		{
			RewardItemWithTagUIController rewardItemWithTagUIController = m_selectRewardItemPool.Allocate(out var _);
			rewardItemWithTagUIController.SetItemInfo(p1.get_Item(i));
			rewardItemWithTagUIController.ItemCtrl.RegisterDefaultItemClick();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_selectCardRewardContent.transform, worldPositionStays: false);
		m_selectRewardItemPool.Setup(gameObject, m_selectCardRewardContent);
		gameObject.SetActive(value: false);
		m_selectCardRewardPoint.SetActive(value: false);
		m_selectRewardBgIconPool.Setup(m_selectCardRewardPoint, m_selectCardRewardPointContent);
		m_selectCardGetButton.onClick.AddListener(OnSelectCardGetCb);
		m_showEndButton.onClick.AddListener(OnShowEndCb);
	}

	private void EndAction()
	{
		if (m_endAction != null)
		{
			m_endAction();
		}
		m_showEndButton.SetActiveSafely(p2: false);
		m_isShowEnd = false;
		m_endAction = null;
	}

	private void OnSelectCardGetCb()
	{
		m_selectCardGetStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			if (p1 && ActionOnRewardPanelClose != null)
			{
				ActionOnRewardPanelClose();
			}
		});
	}

	private void OnShowEndCb()
	{
		m_showEndButton.SetActiveSafely(p2: false);
		m_selectCardRewardContent.SetActiveSafely(p2: true);
		m_selectCardGetStateCtrl.StopStateChanging(p1: true);
		m_selectCardGetStateCtrl.SetToUIStateExtra("Show", p2: true, p3: true, (bool p1) =>
		{
			EndAction();
		});
	}
}
