namespace BlackJack.ProjectU.UI;

public class SBSectCharEquipSoulReqNetTask : PeakArenaNetTaskBase<SBSectCharEquipSoulReqNetTask>
{
	public int charId { get; private set; }

	public long soulInstanceId { get; private set; }

	public int slotIndex { get; private set; }

	public SBSectCharEquipSoulReqNetTask(int p1, long p2, int p3)
	{
		charId = p1;
		soulInstanceId = p2;
		slotIndex = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectCharEquipSoulReq(charId, soulInstanceId, slotIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectCharEquipSoulAck += OnReqSBSectCharEquipSoulAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectCharEquipSoulAck -= OnReqSBSectCharEquipSoulAck;
	}

	private void OnReqSBSectCharEquipSoulAck(int p1, int p2, long p3, int p4)
	{
		if (p2 == charId && p3 == soulInstanceId && p4 == slotIndex)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
