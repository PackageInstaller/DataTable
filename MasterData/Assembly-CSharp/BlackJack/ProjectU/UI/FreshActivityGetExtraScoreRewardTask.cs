using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FreshActivityGetExtraScoreRewardTask : NetWorkTaskBase
{
	private int m_rwdStage;

	private int m_igrpId;

	public FreshActivityGetExtraScoreRewardTask(int _1, int _1)
	{
		m_rwdStage = _1;
		m_igrpId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnNoviceMissionReceiveExtraRewardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnNoviceMissionReceiveExtraRewardAck -= OnAck;
		}
	}

	protected void OnAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendNoviceMissionReceiveExtraRewardReq(m_igrpId, m_rwdStage);
	}
}
