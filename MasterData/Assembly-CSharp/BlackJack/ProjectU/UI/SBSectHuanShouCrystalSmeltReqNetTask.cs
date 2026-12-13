using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectHuanShouCrystalSmeltReqNetTask : PeakArenaNetTaskBase<SBSectHuanShouCrystalSmeltReqNetTask>
{
	public long crystalInstanceId { get; private set; }

	public int slotIndex { get; private set; }

	public SBSectHuanShouCrystalTermInfo termInfo { get; private set; }

	public SBSectHuanShouCrystalSmeltReqNetTask(long _1, int _1)
	{
		crystalInstanceId = _1;
		slotIndex = _1;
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

	private void OnReqSmeltAck(int _1, long _1, SBSectHuanShouCrystalTermInfo _1)
	{
		Result = _1;
		termInfo = _1;
		OnTransactionComplete();
	}
}
