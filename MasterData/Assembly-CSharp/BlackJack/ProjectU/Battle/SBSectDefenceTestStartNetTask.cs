using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class SBSectDefenceTestStartNetTask : NetWorkTaskBase
{
	private int m_cityId;

	public SBSectDefenceTestStartNetTask(int p1)
	{
		m_cityId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectDefenceTestBattleStartReq(m_cityId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectDefenceTestBattleStartAck += OnSBSectDefencTestStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectDefenceTestBattleStartAck -= OnSBSectDefencTestStartAck;
	}

	private void OnSBSectDefencTestStartAck(int p1, int p2)
	{
		if (m_cityId == p2)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
