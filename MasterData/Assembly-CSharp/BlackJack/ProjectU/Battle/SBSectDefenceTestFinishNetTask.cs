using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class SBSectDefenceTestFinishNetTask : NetWorkTaskBase
{
	private int m_cityId;

	public SBSectDefenceTestFinishNetTask(int _1)
	{
		m_cityId = _1;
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

	private void OnSBSectDefenceTestFinishAck(int _1, int _1)
	{
		if (m_cityId == _1)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
