using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganSurgeryLearnNetTask : NetWorkTaskBase
{
	private int m_organSurgeryId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public SBSectMechanismOrganSurgeryLearnNetTask(int p1)
	{
		m_organSurgeryId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectOrganSurgeryStudyReq(m_organSurgeryId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectOrganSurgeryStudyAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectOrganSurgeryStudyAck -= OnNetAck;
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
