using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ActivityRankRewardPanelController : APanelController
{
	private MonoActivityRankRewardPanelController monoData;

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void OnReset()
	{
		base.OnReset();
		RefreshUI();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshUI()
	{
		monoData.scrollRankReward.Clear();
		ModelRank model = ModelFacade4Lobby.GetModel<ModelRank>();
		List<ActivityRankReward> list = new List<ActivityRankReward>();
		list.AddRange(model.m_curRankActData.actRankRewardData.topRewardList);
		list.AddRange(model.m_curRankActData.actRankRewardData.rankRangeRewardList);
		monoData.scrollRankReward.UpdateScrollView(list);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityRankRewardPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
