namespace BlackJack.ProjectU.UI;

public class SBSectCharacterLeaveReqNetTask : PeakArenaNetTaskBase<SBSectCharacterLeaveReqNetTask>
{
	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectCharacterLeaveReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectCharacterLeaveAck += OnReqSBSectCharacterLeaveAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectCharacterLeaveAck -= OnReqSBSectCharacterLeaveAck;
	}

	private void OnReqSBSectCharacterLeaveAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
