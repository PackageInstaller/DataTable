namespace BlackJack.ProjectU.UI;

public class SBSectTuDiChangeReqNetTask : PeakArenaNetTaskBase<SBSectTuDiChangeReqNetTask>
{
	public int slotId { get; private set; }

	public int charId { get; private set; }

	public SBSectTuDiChangeReqNetTask(int p1, int p2)
	{
		slotId = p1;
		charId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectTuDiChangeReq(slotId, charId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectTuDiChangeAck += OnReqSBSectTuDiChangeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectTuDiChangeAck -= OnReqSBSectTuDiChangeAck;
	}

	private void OnReqSBSectTuDiChangeAck(int p1, int p2, int p3)
	{
		if (slotId == p2 && charId == p3)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
