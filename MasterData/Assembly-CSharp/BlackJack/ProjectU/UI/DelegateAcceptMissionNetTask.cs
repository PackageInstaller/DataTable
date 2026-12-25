using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class DelegateAcceptMissionNetTask : ProjectUNetWorkTansactionTask
{
	private int m_missionConfigId;

	private List<int> m_actorList;

	private bool m_isShare;

	public int missionConfigId => m_missionConfigId;

	public DelegateAcceptMissionNetTask(int p1, List<int> p2, bool p3)
	{
		m_missionConfigId = p1;
		m_actorList = p2;
		m_isShare = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnAcceptDelegateMissionAck += OnAcceptDelegateMissionAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnAcceptDelegateMissionAck -= OnAcceptDelegateMissionAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendAcceptDelegateMissionReq(m_missionConfigId, m_actorList, m_isShare);
		}
		return result;
	}

	private void OnAcceptDelegateMissionAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
