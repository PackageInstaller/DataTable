using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MountainBattleBeforeSelectNetTask : ProjectUNetWorkTansactionTask
{
	private bool m_isAngry;

	private MountainBattleBeforeChoice m_choice;

	private List<BagItem> m_rewardList;

	protected override bool needHandleErrorCode => false;

	public bool isAngry => m_isAngry;

	public MountainBattleBeforeChoice choice => m_choice;

	public List<BagItem> rewardList => m_rewardList;

	public MountainBattleBeforeSelectNetTask(MountainBattleBeforeChoice _1)
	{
		m_choice = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainBattleBeforeSelect += OnMountainBattleBeforeSelect;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainBattleBeforeSelect -= OnMountainBattleBeforeSelect;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendMountainBattleBeforeSelectReq(m_choice);
		}
		return result;
	}

	private void OnMountainBattleBeforeSelect(int _1, bool _1, MountainBattleBeforeChoice _1, List<BagItem> _1)
	{
		m_result = _1;
		m_isAngry = _1;
		m_choice = _1;
		m_rewardList = _1;
		OnTransactionComplete();
	}
}
