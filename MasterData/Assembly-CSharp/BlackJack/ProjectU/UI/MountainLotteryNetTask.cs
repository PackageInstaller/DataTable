using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MountainLotteryNetTask : ProjectUNetWorkTansactionTask
{
	private List<BagItem> m_rewardList;

	public List<BagItem> rewardList => m_rewardList;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainLottery += OnMountainLottery;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainLottery -= OnMountainLottery;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendMountainLottery();
		}
		return result;
	}

	private void OnMountainLottery(int _1, List<BagItem> _1)
	{
		m_result = _1;
		m_rewardList = _1;
		OnTransactionComplete();
	}
}
