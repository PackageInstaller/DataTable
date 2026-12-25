namespace BlackJack.ProjectU.UI;

public class SBSectHuanShouCrystalConfirmSmeltReqNetTask : PeakArenaNetTaskBase<SBSectHuanShouCrystalConfirmSmeltReqNetTask>
{
	public long crystalInstanceId { get; private set; }

	public bool accept { get; private set; }

	public SBSectHuanShouCrystalConfirmSmeltReqNetTask(long p1, bool p2)
	{
		crystalInstanceId = p1;
		accept = p2;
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

	private void OnConfrimSmeltAck(int p1, bool p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
