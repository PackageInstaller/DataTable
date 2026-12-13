using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class DelegateAcceptMissionNetTask : ProjectUNetWorkTansactionTask
{
	private int m_missionConfigId;

	private List<int> m_actorList;

	private bool m_isShare;

	public int missionConfigId => m_missionConfigId;

	public DelegateAcceptMissionNetTask(int _1, List<int> _1, bool _1)
	{
		m_missionConfigId = _1;
		m_actorList = _1;
		m_isShare = _1;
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

	private void OnAcceptDelegateMissionAck(int _1)
	{
		m_result = _1;
		OnTransactionComplete();
	}
}
