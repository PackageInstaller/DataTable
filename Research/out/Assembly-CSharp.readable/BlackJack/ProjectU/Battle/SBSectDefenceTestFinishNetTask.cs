using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class SBSectDefenceTestFinishNetTask : NetWorkTaskBase
{
	private int m_cityId;

	public SBSectDefenceTestFinishNetTask(int p1)
	{
		m_cityId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectDefenceTestBattleFinishReq(m_cityId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectDefenceTestBattleFinishAck += OnSBSectDefenceTestFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectDefenceTestBattleFinishAck -= OnSBSectDefenceTestFinishAck;
	}

	private void OnSBSectDefenceTestFinishAck(int p1, int p2)
	{
		if (m_cityId == p2)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
