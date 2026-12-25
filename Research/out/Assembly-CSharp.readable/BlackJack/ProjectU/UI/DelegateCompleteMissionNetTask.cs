using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class DelegateCompleteMissionNetTask : ProjectUNetWorkTansactionTask
{
	private List<BagItem> m_rewardList;

	private List<BagItem> m_bonusRewardList;

	private int m_missionConfigId;

	public List<BagItem> rewardList => m_rewardList;

	public List<BagItem> bonusRewardList => m_bonusRewardList;

	public DelegateCompleteMissionNetTask(int p1)
	{
		m_missionConfigId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnGetCompletedDelegateMissionRewardAck += OnGetCompletedDelegateMissionRewardAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnGetCompletedDelegateMissionRewardAck -= OnGetCompletedDelegateMissionRewardAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendGetCompletedDelegateMissionRewardReq(m_missionConfigId);
		}
		return result;
	}

	private void OnGetCompletedDelegateMissionRewardAck(int p1, List<BagItem> p2, List<BagItem> p3)
	{
		m_result = p1;
		m_rewardList = p2;
		m_bonusRewardList = p3;
		OnTransactionComplete();
	}
}
