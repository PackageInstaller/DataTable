using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SBSecthareBattleRecordNetWork : NetWorkTaskBase
{
	private ulong m_challengeReportId;

	private ulong m_cityReportId;

	private int m_destination;

	public SBSecthareBattleRecordNetWork(ulong _1, ulong _1, int _1)
	{
		m_challengeReportId = _1;
		m_cityReportId = _1;
		m_destination = _1;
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

	private void OnAck(int _1, ulong _1, ulong _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
