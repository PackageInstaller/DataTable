using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganUpgradeNetTask : NetWorkTaskBase
{
	private int m_organId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public SBSectMechanismOrganUpgradeNetTask(int p1)
	{
		m_organId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectOrganUpgradeReq(m_organId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectOrganUpgradeAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectOrganUpgradeAck -= OnNetAck;
	}

	private void OnNetAck(int p1, int p2)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
