namespace BlackJack.ProjectU.UI;

public class SBSectHuanShouCrystalConfirmSmeltReqNetTask : PeakArenaNetTaskBase<SBSectHuanShouCrystalConfirmSmeltReqNetTask>
{
	public long crystalInstanceId { get; private set; }

	public bool accept { get; private set; }

	public SBSectHuanShouCrystalConfirmSmeltReqNetTask(long _1, bool _1)
	{
		crystalInstanceId = _1;
		accept = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectHuanShouCrystalReforgeConfirmReq(crystalInstanceId, accept);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalReforgeConfirmAck += OnConfrimSmeltAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalReforgeConfirmAck -= OnConfrimSmeltAck;
	}

	private void OnConfrimSmeltAck(int _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
