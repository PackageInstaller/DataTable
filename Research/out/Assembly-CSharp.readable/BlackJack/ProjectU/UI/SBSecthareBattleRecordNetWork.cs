using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SBSecthareBattleRecordNetWork : NetWorkTaskBase
{
	private ulong m_challengeReportId;

	private ulong m_cityReportId;

	private int m_destination;

	public SBSecthareBattleRecordNetWork(ulong p1, ulong p2, int p3)
	{
		m_challengeReportId = p1;
		m_cityReportId = p2;
		m_destination = p3;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return flag;
		}
		return flag & projectUPlayerContext.SendSBSectShareBattleRecordReq(m_challengeReportId, m_cityReportId, m_destination);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectShareBattleRecordAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectShareBattleRecordAck -= OnAck;
		}
	}

	private void OnAck(int p1, ulong p2, ulong p3, int p4)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
