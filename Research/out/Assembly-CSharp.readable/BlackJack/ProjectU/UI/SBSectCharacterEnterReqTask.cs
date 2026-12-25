namespace BlackJack.ProjectU.UI;

public class SBSectCharacterEnterReqTask : PeakArenaNetTaskBase<SBSectCharacterEnterReqTask>
{
	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectCharacterEnterReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectCharacterEnterAck += OnReqSBSectCharacterEnterAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectCharacterEnterAck -= OnReqSBSectCharacterEnterAck;
	}

	private void OnReqSBSectCharacterEnterAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
