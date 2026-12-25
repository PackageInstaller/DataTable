namespace BlackJack.ProjectU.UI;

public class SBSectPVPMatchConfirmNetTask : NetWorkTaskBase
{
	private ulong m_matchInstId;

	private bool m_agree;

	public SBSectPVPMatchConfirmNetTask(ulong p1, bool p2)
	{
		m_matchInstId = p1;
		m_agree = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectBattleMatchConfirmReq(m_matchInstId, m_agree);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectBattleMatchConfirmAck += OnSBSectBattleMatchConfirmAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnSBSectBattleMatchConfirmAck -= OnSBSectBattleMatchConfirmAck;
		base.UnregisterNetworkEvent();
	}

	private void OnSBSectBattleMatchConfirmAck(int p1, ulong p2, bool p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
