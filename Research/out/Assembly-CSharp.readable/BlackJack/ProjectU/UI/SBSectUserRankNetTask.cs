using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectUserRankNetTask : NetWorkTaskBase
{
	private string m_userId;

	public int CurRank { get; private set; }

	public SBSectUserRankNetTask(string p1)
	{
		m_userId = p1;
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

	private void OnSBSectUserRankAck(int p1, string p2, int p3)
	{
		Result = p1;
		if (p2 != m_userId)
		{
			Debug.LogError("userId != m_userId: " + p2 + " - " + m_userId);
			Result = int.MinValue;
		}
		CurRank = p3;
		OnTransactionComplete();
	}
}
