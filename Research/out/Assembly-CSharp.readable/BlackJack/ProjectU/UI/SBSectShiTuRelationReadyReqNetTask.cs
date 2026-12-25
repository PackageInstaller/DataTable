using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class SBSectShiTuRelationReadyReqNetTask : PeakArenaNetTaskBase<SBSectShiTuRelationReadyReqNetTask>
{
	public Dictionary<int, int> slot2CharIdDic { get; private set; }

	public SBSectShiTuRelationReadyReqNetTask(Dictionary<int, int> p1)
	{
		slot2CharIdDic = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectShiTuRelationReadyReq(slot2CharIdDic);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectShiTuRelationReadyAck += OnReqSBSectShiTuRelationReadyAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectShiTuRelationReadyAck -= OnReqSBSectShiTuRelationReadyAck;
	}

	private void OnReqSBSectShiTuRelationReadyAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
