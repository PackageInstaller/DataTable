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
		ToggleItem.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, _1 ? "Open" : "Close"));
	}

	public void UpdatePanel(RankingListType _1, RankingListInfo _1)
	{
		UpdateRankingList(_1, _1);
		UpdateTabToggle(_1);
	}

	public void UpdateRankingList(RankingListType _1, RankingListInfo _1)
	{
		ShowRankingList(_1, _1);
		UpdateOtherInfo(_1);
	}

	public void UpdateTabToggle(RankingListType _1)
	{
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)_1);
		RankingListNameText.text = ((configDataRankingListInfo != null) ? ConfigDataUtils._0024MGb(configDataRankingListInfo.NameStrKey) : string.Empty);
	}

	public void UpdateTabToggle(RankingListType _1, int _1, List<RankingListType> _1, List<int> _1)
	{
		m_togglePool.Deactive();
		List<CommonRankingToggleUIController> list = new List<CommonRankingToggleUIController>();
		for (int i = 0; i < _1.Count; i++)
		{
			CommonRankingToggleUIController commonRankingToggleUIController = m_togglePool.Allocate(out var _2);
			if (_2)
			{
				commonRankingToggleUIController.InitToggle();
				commonRankingToggleUIController.EventOnToggleClick += OnTabToggleClick;
			}
			commonRankingToggleUIController.UpdateItem(_1.get_Item(i), (_1.Count > i) ? _1.get_Item(i) : 0);
			list.Add(commonRankingToggleUIController);
		}
		if (_1 == RankingListType.RankingListType_CliqueChallengeEnergyAct)
		{
			int num = _1.IndexOf(_1);
			for (int j = 0; j < list.Count; j++)
			{
				list.get_Item(j).RefreshToggle(j == num);
			}
		}
		else
		{
			int num2 = _1.IndexOf(_1);
			for (int k = 0; k < list.Count; k++)
			{
				list.get_Item(k).RefreshToggle(k == num2);
			}
		}
	}

	public virtual void UpdateOtherInfo(RankingListType _1)
	{
	}

	private void OnTabToggleClick(RankingListType _1, int _1)
	{
		if (EventOnTabToggleClick != null)
		{
			EventOnTabToggleClick(_1, _1);
		}
	}
}
