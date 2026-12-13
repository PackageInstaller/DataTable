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

	public DelegateCompleteMissionNetTask(int _1)
	{
		m_missionConfigId = _1;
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

	private void OnGetCompletedDelegateMissionRewardAck(int _1, List<BagItem> _1, List<BagItem> _1)
	{
		m_result = _1;
		m_rewardList = _1;
		m_bonusRewardList = _1;
		OnTransactionComplete();
	}
}
