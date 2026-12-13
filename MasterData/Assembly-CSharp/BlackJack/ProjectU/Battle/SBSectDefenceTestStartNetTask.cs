using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class SBSectDefenceTestStartNetTask : NetWorkTaskBase
{
	private int m_cityId;

	public SBSectDefenceTestStartNetTask(int _1)
	{
		m_cityId = _1;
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

	private void OnSBSectDefencTestStartAck(int _1, int _1)
	{
		if (m_cityId == _1)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
