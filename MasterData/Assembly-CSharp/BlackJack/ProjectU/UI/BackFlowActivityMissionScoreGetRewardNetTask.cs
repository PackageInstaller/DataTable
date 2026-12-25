using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BackFlowActivityMissionScoreGetRewardNetTask : NetWorkTaskBase
{
	private int m_index;

	public List<BagItem> RewardItems { get; private set; }

	public BackFlowActivityMissionScoreGetRewardNetTask(int p1)
		: base(10f, p2: true, p3: false)
	{
		m_index = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventBackFlowActivityMissionRewardAck += OnOperationalActivityGainRewardAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventBackFlowActivityMissionRewardAck -= OnOperationalActivityGainRewardAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		LBBackFlowOperationalActivityBase backFlowActivityBase = OperateBackFlowUtil.GetBackFlowActivityBase();
		if (projectUPlayerContext != null && backFlowActivityBase != null)
		{
			flag |= projectUPlayerContext.SendBackFlowActivityMissionRewardReq(backFlowActivityBase._0024Eke(), m_index);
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
