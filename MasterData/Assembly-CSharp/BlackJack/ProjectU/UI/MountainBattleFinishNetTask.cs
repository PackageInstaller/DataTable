using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MountainBattleFinishNetTask : ProjectUNetWorkTansactionTask
{
	private bool m_isWin;

	private List<BagItem> m_rewardList;

	private BattleRecord m_record;

	protected override bool needHandleErrorCode => false;

	public bool isWin => m_isWin;

	public List<BagItem> rewardList => m_rewardList;

	public MountainBattleFinishNetTask(BattleRecord p1)
	{
		m_record = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainBattleFinish += OnMountainBattleFinish;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainBattleFinish -= OnMountainBattleFinish;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendMountainBattleFinishReq(m_record);
		}
		return result;
	}

	private void OnMountainBattleFinish(int p1, bool p2, List<BagItem> p3)
	{
		m_result = p1;
		m_isWin = p2;
		m_rewardList = p3;
		OnTransactionComplete();
	}
}
