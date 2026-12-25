using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class PeakPVPGetDanReachRwdNetTask : NetWorkTaskBase
{
	public List<BagItem> m_rwdItems;

	private int m_dan;

	public PeakPVPGetDanReachRwdNetTask(int p1)
	{
		m_dan = p1;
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

	protected void OnGetDanReachRwdAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		m_rwdItems = p3;
		OnTransactionComplete();
	}
}
