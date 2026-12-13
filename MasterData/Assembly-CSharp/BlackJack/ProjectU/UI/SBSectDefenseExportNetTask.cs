using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectDefenseExportNetTask : NetWorkTaskBase
{
	public int CityId { get; private set; }

	public string StringKey { get; private set; }

	public SBSectDefenseExportNetTask(int _1)
	{
		CityId = _1;
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendSBSectCityDefenceExportReq(CityId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectCityDefenceExportAck += OnSBSectCityDefenceExportAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnSBSectCityDefenceExportAck -= OnSBSectCityDefenceExportAck;
		base.UnregisterNetworkEvent();
	}

	private void OnSBSectCityDefenceExportAck(int _1, int _1, string _1)
	{
		Result = _1;
		StringKey = _1;
		OnTransactionComplete();
	}
}
