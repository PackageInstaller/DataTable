using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectHuanShouCrystalSmeltReqNetTask : PeakArenaNetTaskBase<SBSectHuanShouCrystalSmeltReqNetTask>
{
	public long crystalInstanceId { get; private set; }

	public int slotIndex { get; private set; }

	public SBSectHuanShouCrystalTermInfo termInfo { get; private set; }

	public SBSectHuanShouCrystalSmeltReqNetTask(long p1, int p2)
	{
		crystalInstanceId = p1;
		slotIndex = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectHuanShouCrystalReforgeReq(crystalInstanceId, slotIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalReforgeAck += OnReqSmeltAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalReforgeAck -= OnReqSmeltAck;
	}

	private void OnReqSmeltAck(int p1, long p2, SBSectHuanShouCrystalTermInfo p3)
	{
		Result = p1;
		termInfo = p3;
		OnTransactionComplete();
	}
}
