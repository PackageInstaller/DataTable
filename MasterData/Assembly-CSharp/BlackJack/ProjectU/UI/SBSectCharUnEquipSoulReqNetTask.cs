namespace BlackJack.ProjectU.UI;

public class SBSectCharUnEquipSoulReqNetTask : PeakArenaNetTaskBase<SBSectCharUnEquipSoulReqNetTask>
{
	public int charId { get; private set; }

	public long soulInstanceId { get; private set; }

	public SBSectCharUnEquipSoulReqNetTask(int _1, long _1)
	{
		charId = _1;
		soulInstanceId = _1;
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

	private void OnReqSBSectCharUnEquipSoulAck(int _1, int _1, long _1)
	{
		if (_1 == charId && _1 == soulInstanceId)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
