using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MountainBattleStartNetTask : ProjectUNetWorkTansactionTask
{
	private int m_useItemId;

	private BattleBeginInfo m_info;

	public int useItemId => m_useItemId;

	public BattleBeginInfo info => m_info;

	public MountainBattleStartNetTask(int _1)
	{
		m_useItemId = _1;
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

	private void OnMountainBattleStart(int _1, int _1, BattleBeginInfo _1)
	{
		m_result = _1;
		m_useItemId = _1;
		m_info = _1;
		OnTransactionComplete();
	}
}
