namespace BlackJack.ProjectU.UI;

public class SBSectTuDiChangeReqNetTask : PeakArenaNetTaskBase<SBSectTuDiChangeReqNetTask>
{
	public int slotId { get; private set; }

	public int charId { get; private set; }

	public SBSectTuDiChangeReqNetTask(int _1, int _1)
	{
		slotId = _1;
		charId = _1;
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

	private void OnReqSBSectTuDiChangeAck(int _1, int _1, int _1)
	{
		if (slotId == _1 && charId == _1)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
