namespace BlackJack.ProjectU.UI;

public class SBSectAttackCityStartNetTask : PeakArenaNetTaskBase<SBSectAttackCityStartNetTask>
{
	public int m_cityId { get; private set; }

	public SBSectAttackCityStartNetTask(int p1)
	{
		m_cityId = p1;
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

	private void OnSBSectAttackCityStartAck(int p1, int p2)
	{
		if (m_cityId == p2)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
