using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectSaveCityDefenceInfoReqNetTask : PeakArenaNetTaskBase<SBSectSaveCityDefenceInfoReqNetTask>
{
	public SBSectCityDefenceSimpleInfo DefenceSimpleInfo { get; private set; }

	public SBSectSaveCityDefenceInfoReqNetTask(SBSectCityDefenceSimpleInfo p1)
	{
		DefenceSimpleInfo = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectSaveCityDefenceInfoReq(DefenceSimpleInfo);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectSaveCityDefenceInfoAck += OnReqSBSectSaveCityDefenceInfoAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectSaveCityDefenceInfoAck -= OnReqSBSectSaveCityDefenceInfoAck;
	}

	private void OnReqSBSectSaveCityDefenceInfoAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
