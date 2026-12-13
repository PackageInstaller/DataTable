namespace BlackJack.ProjectU.UI;

public class SBSectPVPMatchConfirmNetTask : NetWorkTaskBase
{
	private ulong m_matchInstId;

	private bool m_agree;

	public SBSectPVPMatchConfirmNetTask(ulong _1, bool _1)
	{
		m_matchInstId = _1;
		m_agree = _1;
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

	private void OnSBSectBattleMatchConfirmAck(int _1, ulong _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
