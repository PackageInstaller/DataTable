using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class PeakPVPGetDanReachRwdNetTask : NetWorkTaskBase
{
	public List<BagItem> m_rwdItems;

	private int m_dan;

	public PeakPVPGetDanReachRwdNetTask(int _1)
	{
		m_dan = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventPeakArenaGradeRewardAck += OnGetDanReachRwdAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventPeakArenaGradeRewardAck -= OnGetDanReachRwdAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPeakArenaGradeRewardReq(m_dan);
	}

	protected void OnGetDanReachRwdAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_rwdItems = _1;
		OnTransactionComplete();
	}
}
