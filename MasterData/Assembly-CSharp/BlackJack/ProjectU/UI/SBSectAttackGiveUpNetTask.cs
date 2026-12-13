using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectAttackGiveUpNetTask : NetWorkTaskBase
{
	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendSBSectQuitChallengeReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectQuitChallengeAck += OnSBSectQuitChallenge;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnSBSectQuitChallengeAck -= OnSBSectQuitChallenge;
		base.UnregisterNetworkEvent();
	}

	private void OnSBSectQuitChallenge(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
