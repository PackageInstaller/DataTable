namespace BlackJack.ProjectU.UI;

public class SBSectCharUnEquipSoulReqNetTask : PeakArenaNetTaskBase<SBSectCharUnEquipSoulReqNetTask>
{
	public int charId { get; private set; }

	public long soulInstanceId { get; private set; }

	public SBSectCharUnEquipSoulReqNetTask(int p1, long p2)
	{
		charId = p1;
		soulInstanceId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectCharUnEquipSoulReq(charId, soulInstanceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectCharUnEquipSoulAck += OnReqSBSectCharUnEquipSoulAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharUnEquipSoulAck -= OnReqSBSectCharUnEquipSoulAck;
	}

	private void OnReqSBSectCharUnEquipSoulAck(int p1, int p2, long p3)
	{
		if (p2 == charId && p3 == soulInstanceId)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
