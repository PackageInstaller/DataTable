using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MountainBattleStartNetTask : ProjectUNetWorkTansactionTask
{
	private int m_useItemId;

	private BattleBeginInfo m_info;

	public int useItemId => m_useItemId;

	public BattleBeginInfo info => m_info;

	public MountainBattleStartNetTask(int p1)
	{
		m_useItemId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainBattleStart += OnMountainBattleStart;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainBattleStart -= OnMountainBattleStart;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendMountainBattleStartReq(m_useItemId);
		}
		return result;
	}

	private void OnMountainBattleStart(int p1, int p2, BattleBeginInfo p3)
	{
		m_result = p1;
		m_useItemId = p2;
		m_info = p3;
		OnTransactionComplete();
	}
}
