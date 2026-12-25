using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class HalloweenBattleStartNetTask : ProjectUNetWorkTansactionTask
{
	private int m_levelId;

	public int levelId => m_levelId;

	public HalloweenBattleStartNetTask(int p1)
	{
		m_levelId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnHalloweenBattleStart += OnHalloweenBattleStart;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnHalloweenBattleStart -= OnHalloweenBattleStart;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendHalloweenBattleStartReq(m_levelId);
		}
		return result;
	}

	private void OnHalloweenBattleStart(int p1, int p2)
	{
		m_result = p1;
		m_levelId = p2;
		OnTransactionComplete();
	}
}
