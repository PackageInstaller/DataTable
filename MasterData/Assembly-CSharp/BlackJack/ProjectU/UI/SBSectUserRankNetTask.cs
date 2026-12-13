using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectUserRankNetTask : NetWorkTaskBase
{
	private string m_userId;

	public int CurRank { get; private set; }

	public SBSectUserRankNetTask(string _1)
	{
		m_userId = _1;
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendSBSectUserRankReq(m_userId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectUserRankAck += OnSBSectUserRankAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnSBSectUserRankAck -= OnSBSectUserRankAck;
		base.UnregisterNetworkEvent();
	}

	private void OnSBSectUserRankAck(int _1, string _1, int _1)
	{
		Result = _1;
		if (_1 != m_userId)
		{
			Debug.LogError("userId != m_userId: " + _1 + " - " + m_userId);
			Result = int.MinValue;
		}
		CurRank = _1;
		OnTransactionComplete();
	}
}
