using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.UI;

public class PeakPVPWaitingForOpponentNetTask : NetWorkTaskBase
{
	private int m_mode;

	private bool m_enableRankProtection;

	public int BanMinu;

	private int m_battleTypeExt;

	public int ExpectedWaitingTime { get; private set; }

	public PeakPVPWaitingForOpponentNetTask(int p1, bool p2, int p3 = 0)
	{
		m_mode = p1;
		m_enableRankProtection = p2;
		m_battleTypeExt = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventPeakArenaMatchingAck += OnRealTimePVPWaitingForOpponentAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventPeakArenaMatchingAck -= OnRealTimePVPWaitingForOpponentAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPeakArenaMatchingReq(m_mode, m_enableRankProtection, m_battleTypeExt);
	}

	protected void OnRealTimePVPWaitingForOpponentAck(int p1, List<ProBattleTypeMatchingStatus> p2, int p3)
	{
		Result = p1;
		if (!p2.IsNullOrEmpty())
		{
			int count = p2.Count;
			ProBattleTypeMatchingStatus proBattleTypeMatchingStatus = p2.get_Item(0);
			if (proBattleTypeMatchingStatus.Status != 1)
			{
				for (int i = 1; i < count; i++)
				{
					ProBattleTypeMatchingStatus proBattleTypeMatchingStatus2 = p2.get_Item(i);
					if (proBattleTypeMatchingStatus2.Status != 3 && proBattleTypeMatchingStatus2.Status != 2)
					{
						if (proBattleTypeMatchingStatus.Status == 3 || proBattleTypeMatchingStatus.Status == 2)
						{
							proBattleTypeMatchingStatus = proBattleTypeMatchingStatus2;
						}
						else if (proBattleTypeMatchingStatus.ExpectedWaiting > p2.get_Item(i).ExpectedWaiting)
						{
							proBattleTypeMatchingStatus = proBattleTypeMatchingStatus2;
						}
					}
				}
			}
			ExpectedWaitingTime = proBattleTypeMatchingStatus.ExpectedWaiting;
		}
		BanMinu = p3;
		OnTransactionComplete();
	}
}
