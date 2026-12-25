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

	private void OnPartInit(GameObjectPool.PoolObjHolder p1)
	{
		SweepRewardPartUIController p2 = GameObjectUtility.AddControllerToGameObject<SweepRewardPartUIController>(p1.obj);
		p1.AddComponent(p2);
	}

	public void ShowRewardDetails(SweepInstanceBase p1, ItemGetApproachData p2)
	{
		m_poolPart.ReleaseAll();
		List<BattleResultDataCollection> list = p1.ResultDataCollections().ToList();
		for (int i = 0; i < Enumerable.Count(list); i++)
		{
			BattleResultDataCollection battleResultDataCollection = list.get_Item(i);
			List<SweepRewardItem> list2 = new List<SweepRewardItem>();
			if (p2 != null)
			{
				SortByApproachData(battleResultDataCollection.normalRewardList, p2);
				SortByApproachData(battleResultDataCollection.dailyRewardList, p2);
				SortByApproachData(battleResultDataCollection.newbeeRewardList, p2);
			}
			list2.AddRange(battleResultDataCollection.normalRewardList.Select((BagItem bagItem) => new SweepRewardItem(bagItem, RewardItemWithTagUIController.ERewardState.None, p2 != null && p2.NeedItemId == bagItem.m_itemId)));
			list2.AddRange(battleResultDataCollection.dailyRewardList.Select((BagItem bagItem) => new SweepRewardItem(bagItem, RewardItemWithTagUIController.ERewardState.Daily, p2 != null && p2.NeedItemId == bagItem.m_itemId)));
			list2.AddRange(battleResultDataCollection.newbeeRewardList.Select((BagItem bagItem) => new SweepRewardItem(bagItem, RewardItemWithTagUIController.ERewardState.Newbee, p2 != null && p2.NeedItemId == bagItem.m_itemId)));
			int nthExp = p1.GetNthExp(i + 1);
			int p3 = i + 1;
			m_poolPart.FetchComponent<SweepRewardPartUIController>().UpdateRewardItemsInfo(list2, nthExp, p3);
		}
		m_mainState.SetToUIStateExtra("Show");
	}

	public void Close(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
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

	private void SortByApproachData(List<BagItem> p1, ItemGetApproachData p2)
	{
		BagItem bagItem = p1.Find((BagItem bagItem2) => bagItem2.m_itemId == p2.NeedItemId && bagItem2.m_type == p2.NeedItemType);
		if (bagItem != null)
		{
			p1.Remove(bagItem);
			p1.Insert(0, bagItem);
		}
	}
}
