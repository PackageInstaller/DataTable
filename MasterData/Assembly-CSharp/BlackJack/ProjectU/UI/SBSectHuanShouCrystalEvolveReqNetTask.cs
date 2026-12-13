using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectHuanShouCrystalEvolveReqNetTask : PeakArenaNetTaskBase<SBSectHuanShouCrystalEvolveReqNetTask>
{
	public long crystalInstanceId { get; private set; }

	public List<int> removeTerms { get; private set; }

	public SBSectHuanShouCrystalTermInfo termInfo { get; private set; }

	public SBSectHuanShouCrystalEvolveReqNetTask(long _1, List<int> _1)
	{
		crystalInstanceId = _1;
		removeTerms = _1;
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

	private void OnReqEvolveAck(int _1, long _1, SBSectHuanShouCrystalTermInfo _1)
	{
		Result = _1;
		termInfo = _1;
		OnTransactionComplete();
	}
}
