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

	public BackFlowActivityDailySignGetRewardNetTask(ConfigDataBackFlowActivity _1, ActivityParam _1)
		: base(10f, true, false)
	{
		m_activityInfo = _1;
		m_activityMissionItemInfo = _1;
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
			flag |= projectUPlayerContext.SendBackFlowActivityDailySignReq(backFlowActivityBase._0024DCe(), missionIndex + 1);
		}
		return flag;
	}

	private void OnOperationalActivityGainRewardAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		RewardItems = _1;
		OnTransactionComplete();
	}
}
