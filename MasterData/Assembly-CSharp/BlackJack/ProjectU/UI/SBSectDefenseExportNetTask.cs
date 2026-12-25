using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectDefenseExportNetTask : NetWorkTaskBase
{
	public int CityId { get; private set; }

	public string StringKey { get; private set; }

	public SBSectDefenseExportNetTask(int p1)
	{
		CityId = p1;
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

	private void OnSBSectCityDefenceExportAck(int p1, int p2, string p3)
	{
		Result = p1;
		StringKey = p3;
		OnTransactionComplete();
	}
}
