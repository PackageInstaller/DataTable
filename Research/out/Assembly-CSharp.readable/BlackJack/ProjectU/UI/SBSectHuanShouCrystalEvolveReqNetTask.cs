using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectHuanShouCrystalEvolveReqNetTask : PeakArenaNetTaskBase<SBSectHuanShouCrystalEvolveReqNetTask>
{
	public long crystalInstanceId { get; private set; }

	public List<int> removeTerms { get; private set; }

	public SBSectHuanShouCrystalTermInfo termInfo { get; private set; }

	public SBSectHuanShouCrystalEvolveReqNetTask(long p1, List<int> p2)
	{
		crystalInstanceId = p1;
		removeTerms = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectHuanShouCrystalEvolveReq(crystalInstanceId, removeTerms);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalUpgradeAck += OnReqEvolveAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectHuanShouCrystalUpgradeAck -= OnReqEvolveAck;
	}

	private void OnReqEvolveAck(int p1, long p2, SBSectHuanShouCrystalTermInfo p3)
	{
		Result = p1;
		termInfo = p3;
		OnTransactionComplete();
	}
}
