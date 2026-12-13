using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectDefenseImportNetTask : NetWorkTaskBase
{
	private string m_stringKey;

	public SBSectDefenceInfo4Export DefenseInfo { get; private set; }

	public SBSectDefenseImportNetTask(string _1)
	{
		m_stringKey = _1;
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendSBSectCityDefenceGetReq(m_stringKey);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectCityDefenceGetAck += OnSBSectCityDefenceExportAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnSBSectCityDefenceGetAck -= OnSBSectCityDefenceExportAck;
		base.UnregisterNetworkEvent();
	}

	private void OnSBSectCityDefenceExportAck(int _1, string _1, SBSectDefenceInfo4Export _1)
	{
		Result = _1;
		if (_1 != m_stringKey)
		{
			Debug.LogError("stringKey != m_stringKey:" + _1 + " | " + m_stringKey);
			Result = 13620;
		}
		DefenseInfo = _1;
		OnTransactionComplete();
	}
}
