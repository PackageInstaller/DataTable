using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SweepResultDetailUIController : UIControllerBase
{
	public GameObjectPool m_poolPart;

	public Action actionOnDetailPanelClose;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/DescScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_singleSweepResultPartRoot;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_singleSweepResultPart;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnClose.AddClickListener(OnCloseBtnClick);
		m_poolPart = m_singleSweepResultPartRoot.GetOrAddComponent<GameObjectPool>();
		m_poolPart.Init(m_singleSweepResultPart, OnPartInit, null, null);
	}

	private void OnPartInit(GameObjectPool.PoolObjHolder _1)
	{
		SweepRewardPartUIController sweepRewardPartUIController = GameObjectUtility.AddControllerToGameObject<SweepRewardPartUIController>(_1.obj);
		_1.AddComponent(sweepRewardPartUIController);
	}

	public void ShowRewardDetails(SweepInstanceBase _1, ItemGetApproachData _1)
	{
		m_poolPart.ReleaseAll();
		List<BattleResultDataCollection> list = _1.ResultDataCollections().ToList();
		for (int i = 0; i < Enumerable.Count(list); i++)
		{
			BattleResultDataCollection battleResultDataCollection = list.get_Item(i);
			List<SweepRewardItem> list2 = new List<SweepRewardItem>();
			if (_1 != null)
			{
				SortByApproachData(battleResultDataCollection.normalRewardList, _1);
				SortByApproachData(battleResultDataCollection.dailyRewardList, _1);
				SortByApproachData(battleResultDataCollection.newbeeRewardList, _1);
			}
			list2.AddRange(battleResultDataCollection.normalRewardList.Select((BagItem bagItem) => new SweepRewardItem(bagItem, RewardItemWithTagUIController.ERewardState.None, _1 != null && _1.NeedItemId == bagItem.m_itemId)));
			list2.AddRange(battleResultDataCollection.dailyRewardList.Select((BagItem bagItem) => new SweepRewardItem(bagItem, RewardItemWithTagUIController.ERewardState.Daily, _1 != null && _1.NeedItemId == bagItem.m_itemId)));
			list2.AddRange(battleResultDataCollection.newbeeRewardList.Select((BagItem bagItem) => new SweepRewardItem(bagItem, RewardItemWithTagUIController.ERewardState.Newbee, _1 != null && _1.NeedItemId == bagItem.m_itemId)));
			int nthExp = _1.GetNthExp(i + 1);
			int num = i + 1;
			m_poolPart.FetchComponent<SweepRewardPartUIController>().UpdateRewardItemsInfo(list2, nthExp, num);
		}
		m_mainState.SetToUIStateExtra("Show");
	}

	public void Close(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (actionOnDetailPanelClose != null)
		{
			actionOnDetailPanelClose();
		}
	}

	private void SortByApproachData(List<BagItem> _1, ItemGetApproachData _1)
	{
		BagItem bagItem = _1.Find((BagItem bagItem2) => bagItem2.m_itemId == _1.NeedItemId && bagItem2.m_type == _1.NeedItemType);
		if (bagItem != null)
		{
			_1.Remove(bagItem);
			_1.Insert(0, bagItem);
		}
	}
}
