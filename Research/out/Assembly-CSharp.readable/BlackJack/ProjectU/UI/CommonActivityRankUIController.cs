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

public class CommonActivityRankUIController : RankingListUIController
{
	private List<CommonRankingToggleUIController> m_toggleList = new List<CommonRankingToggleUIController>();

	private GameObjectPool<CommonRankingToggleUIController> m_togglePool = new GameObjectPool<CommonRankingToggleUIController>();

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle/ArenaButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text RankingListNameText;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleGroup ToggleRoot;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject ToggleItem;

	public event Action<RankingListType, int> EventOnTabToggleClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<CommonRankingToggleUIController>(ToggleItem);
		m_togglePool.Setup(ToggleItem, ToggleRoot.gameObject);
		ToggleItem.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, p1 ? "Open" : "Close"));
	}

	public void UpdatePanel(RankingListType p1, RankingListInfo p2)
	{
		UpdateRankingList(p1, p2);
		UpdateTabToggle(p1);
	}

	public void UpdateRankingList(RankingListType p1, RankingListInfo p2)
	{
		ShowRankingList(p2, p1);
		UpdateOtherInfo(p1);
	}

	public void UpdateTabToggle(RankingListType p1)
	{
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)p1);
		RankingListNameText.text = ((configDataRankingListInfo != null) ? ConfigDataUtils._0024Shb(configDataRankingListInfo.NameStrKey) : string.Empty);
	}

	public void UpdateTabToggle(RankingListType p1, int p2, List<RankingListType> p3, List<int> p4)
	{
		m_togglePool.Deactive();
		List<CommonRankingToggleUIController> list = new List<CommonRankingToggleUIController>();
		for (int i = 0; i < p3.Count; i++)
		{
			CommonRankingToggleUIController commonRankingToggleUIController = m_togglePool.Allocate(out var p5);
			if (p5)
			{
				commonRankingToggleUIController.InitToggle();
				commonRankingToggleUIController.EventOnToggleClick += OnTabToggleClick;
			}
			commonRankingToggleUIController.UpdateItem(p3.get_Item(i), (p4.Count > i) ? p4.get_Item(i) : 0);
			list.Add(commonRankingToggleUIController);
		}
		if (p1 == RankingListType.RankingListType_CliqueChallengeEnergyAct)
		{
			int num = p4.IndexOf(p2);
			for (int j = 0; j < list.Count; j++)
			{
				list.get_Item(j).RefreshToggle(j == num);
			}
		}
		else
		{
			int num2 = p3.IndexOf(p1);
			for (int k = 0; k < list.Count; k++)
			{
				list.get_Item(k).RefreshToggle(k == num2);
			}
		}
	}

	public virtual void UpdateOtherInfo(RankingListType p1)
	{
	}

	private void OnTabToggleClick(RankingListType p1, int p2)
	{
		if (EventOnTabToggleClick != null)
		{
			EventOnTabToggleClick(p1, p2);
		}
	}
}
