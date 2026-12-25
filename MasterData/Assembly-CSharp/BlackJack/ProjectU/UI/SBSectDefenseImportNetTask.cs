using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectDefenseImportNetTask : NetWorkTaskBase
{
	private string m_stringKey;

	public SBSectDefenceInfo4Export DefenseInfo { get; private set; }

	public SBSectDefenseImportNetTask(string p1)
	{
		m_stringKey = p1;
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

	private void OnSBSectCityDefenceExportAck(int p1, string p2, SBSectDefenceInfo4Export p3)
	{
		Result = p1;
		if (p2 != m_stringKey)
		{
			Debug.LogError("stringKey != m_stringKey:" + p2 + " | " + m_stringKey);
			Result = 13620;
		}
		DefenseInfo = p3;
		OnTransactionComplete();
	}
}
