namespace BlackJack.ProjectU.UI;

public class SBSectCharEquipScrollReqNetTask : PeakArenaNetTaskBase<SBSectCharEquipScrollReqNetTask>
{
	public int charId { get; private set; }

	public long scrollInstanceId { get; private set; }

	public SBSectCharEquipScrollReqNetTask(int _1, long _1)
	{
		charId = _1;
		scrollInstanceId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectCharEquipScrollReq(charId, scrollInstanceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectCharEquipScrollAck += OnReqSBSectCharEquipScrollAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectCharEquipScrollAck -= OnReqSBSectCharEquipScrollAck;
	}

	private void OnReqSBSectCharEquipScrollAck(int _1, int _1, long _1)
	{
		if (_1 == charId && _1 == scrollInstanceId)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
