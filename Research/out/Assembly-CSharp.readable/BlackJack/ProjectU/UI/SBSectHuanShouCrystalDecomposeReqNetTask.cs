using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectHuanShouCrystalDecomposeReqNetTask : PeakArenaNetTaskBase<SBSectHuanShouCrystalDecomposeReqNetTask>
{
	public List<long> decomposeCrystalInsIds { get; private set; }

	public List<BagItem> productItems { get; private set; }

	public SBSectHuanShouCrystalDecomposeReqNetTask(List<long> p1)
	{
		decomposeCrystalInsIds = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectHuanShouCrystalDecomposeReq(decomposeCrystalInsIds);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalDecomposeAck += OnDecomposeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalDecomposeAck -= OnDecomposeAck;
	}

	private void OnDecomposeAck(int p1, List<long> p2, List<BagItem> p3)
	{
		Result = p1;
		productItems = p3;
		OnTransactionComplete();
	}
}
