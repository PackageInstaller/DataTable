namespace BlackJack.ProjectU.UI;

public class SBSectAttackCityStartNetTask : PeakArenaNetTaskBase<SBSectAttackCityStartNetTask>
{
	public int m_cityId { get; private set; }

	public SBSectAttackCityStartNetTask(int _1)
	{
		m_cityId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectAttackCityStartReq(m_cityId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectAttackCityStartAck += OnSBSectAttackCityStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectAttackCityStartAck -= OnSBSectAttackCityStartAck;
	}

	private void OnSBSectAttackCityStartAck(int _1, int _1)
	{
		if (m_cityId == _1)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
