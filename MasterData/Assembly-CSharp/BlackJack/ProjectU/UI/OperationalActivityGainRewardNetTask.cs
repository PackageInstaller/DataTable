using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class OperationalActivityGainRewardNetTask : NetWorkTaskBase
{
	private ILBOperationalActivityBase m_activityInfo;

	private ActivityParam m_activityMissionItemInfo;

	private int m_selectedRewardId;

	public List<BagItem> RewardItems { get; private set; }

	public OperationalActivityGainRewardNetTask(ILBOperationalActivityBase p1, ActivityParam p2, int p3 = 0)
	{
		m_activityInfo = p1;
		m_activityMissionItemInfo = p2;
		m_selectedRewardId = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnOperationalActivityGainRewardAck += OnOperationalActivityGainRewardAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnOperationalActivityGainRewardAck -= OnOperationalActivityGainRewardAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		int missionIndex = OperateActivityUIUtil.GetMissionIndex(m_activityInfo, m_activityMissionItemInfo);
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && missionIndex >= 0)
		{
			flag |= projectUPlayerContext.SendOperationalActivityGainRewardReq(m_activityInfo._0024Eke(), missionIndex, m_selectedRewardId);
		}
		return flag;
	}

	private void OnOperationalActivityGainRewardAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		RewardItems = p2;
		OnTransactionComplete();
	}
}
