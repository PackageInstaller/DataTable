using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFRecPreviewRewardNetTask : NetWorkTaskBase
{
	private readonly int m_recInfoId;

	public List<BagItem> RewardItems { get; private set; }

	public LTBFRecPreviewRewardNetTask(int _1)
		: base(10f, true, false)
	{
		m_recInfoId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBackFlowHeadlinesReceiveRewardAck += OnBackFlowHeadlinesReceiveReward;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBackFlowHeadlinesReceiveRewardAck -= OnBackFlowHeadlinesReceiveReward;
		}
	}

	protected override bool StartNetWorking()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
		{
			return GameStaticVar.playerContext.SendBackFlowHeadlinesReceiveRewardReq(m_recInfoId);
		}
		return false;
	}

	private void OnBackFlowHeadlinesReceiveReward(int _1, List<BagItem> _1)
	{
		Result = _1;
		RewardItems = _1;
		OnTransactionComplete();
	}
}
