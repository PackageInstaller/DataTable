using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BackFlowActivityDailySignGetRewardNetTask : NetWorkTaskBase
{
	private ConfigDataBackFlowActivity m_activityInfo;

	private ActivityParam m_activityMissionItemInfo;

	public List<BagItem> RewardItems { get; private set; }

	public BackFlowActivityDailySignGetRewardNetTask(ConfigDataBackFlowActivity p1, ActivityParam p2)
		: base(10f, p2: true, p3: false)
	{
		m_activityInfo = p1;
		m_activityMissionItemInfo = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventBackFlowActivityDailySignAck += OnOperationalActivityGainRewardAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventBackFlowActivityDailySignAck -= OnOperationalActivityGainRewardAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		int missionIndex = OperateBackFlowUtil.GetMissionIndex(m_activityInfo, m_activityMissionItemInfo);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		LBBackFlowOperationalActivityBase backFlowActivityBase = OperateBackFlowUtil.GetBackFlowActivityBase();
		if (projectUPlayerContext != null && missionIndex >= 0 && backFlowActivityBase != null)
		{
			flag |= projectUPlayerContext.SendBackFlowActivityDailySignReq(backFlowActivityBase._0024Eke(), missionIndex + 1);
		}
		return flag;
	}

	private void OnOperationalActivityGainRewardAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		RewardItems = p3;
		OnTransactionComplete();
	}
}
