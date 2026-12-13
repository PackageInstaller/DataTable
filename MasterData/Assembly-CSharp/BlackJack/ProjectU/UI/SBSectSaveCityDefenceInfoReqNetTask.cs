using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectSaveCityDefenceInfoReqNetTask : PeakArenaNetTaskBase<SBSectSaveCityDefenceInfoReqNetTask>
{
	public SBSectCityDefenceSimpleInfo DefenceSimpleInfo { get; private set; }

	public SBSectSaveCityDefenceInfoReqNetTask(SBSectCityDefenceSimpleInfo _1)
	{
		DefenceSimpleInfo = _1;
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

	private void OnReqSBSectSaveCityDefenceInfoAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
