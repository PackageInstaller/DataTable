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

	public void ShowAni(Action _1)
	{
		m_endAction = _1;
		m_showEndButton.SetActiveSafely(_1: true);
		m_isShowEnd = true;
		m_selectCardGetStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				EndAction();
			}
		});
		m_selectCardRewardContent.SetActiveSafely(_1: false);
		Singleton<TimerManager>.Instance.Start(2f, () =>
		{
			m_selectCardRewardContent.SetActiveSafely(_1: true);
		});
	}

	public void ShowSelectRecipeRewardView(List<BagItem> _1)
	{
		m_selectCardRewardPointContent.SetActiveSafely(_1: true);
		m_selectRewardItemPool.Deactive();
		m_selectRewardBgIconPool.Deactive();
		for (int i = 0; i < _1.Count; i++)
		{
			RewardItemWithTagUIController rewardItemWithTagUIController = m_selectRewardItemPool.Allocate(out var _);
			rewardItemWithTagUIController.SetItemInfo(_1.get_Item(i));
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
		m_showEndButton.SetActiveSafely(_1: false);
		m_isShowEnd = false;
		m_endAction = null;
	}

	private void OnSelectCardGetCb()
	{
		m_selectCardGetStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && ActionOnRewardPanelClose != null)
			{
				ActionOnRewardPanelClose();
			}
		});
	}

	private void OnShowEndCb()
	{
		m_showEndButton.SetActiveSafely(_1: false);
		m_selectCardRewardContent.SetActiveSafely(_1: true);
		m_selectCardGetStateCtrl.StopStateChanging(true, true);
		m_selectCardGetStateCtrl.SetToUIStateExtra("Show", _1: true, _1: true, delegate
		{
			EndAction();
		});
	}
}
