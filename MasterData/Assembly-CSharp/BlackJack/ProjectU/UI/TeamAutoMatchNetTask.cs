using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class TeamAutoMatchNetTask : ProjectUNetWorkTansactionTask
{
	private GameFunctionType m_functionType;

	private int m_sectionId;

	protected override bool needHandleErrorCode => false;

	public TeamAutoMatchNetTask(GameFunctionType _1, int _1)
	{
		m_functionType = _1;
		m_sectionId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamAutoMatchAck += OnTeamAutoMatchAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamAutoMatchAck -= OnTeamAutoMatchAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamAutoMatchReq(m_functionType, m_sectionId);
		}
		return result;
	}

	private void OnTeamAutoMatchAck(int _1)
	{
		m_result = _1;
		OnTransactionComplete();
	}
}
