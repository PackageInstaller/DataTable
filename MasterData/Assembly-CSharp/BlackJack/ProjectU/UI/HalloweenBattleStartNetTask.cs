using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class HalloweenBattleStartNetTask : ProjectUNetWorkTansactionTask
{
	private int m_levelId;

	public int levelId => m_levelId;

	public HalloweenBattleStartNetTask(int _1)
	{
		m_levelId = _1;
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

	private void OnHalloweenBattleStart(int _1, int _1)
	{
		m_result = _1;
		m_levelId = _1;
		OnTransactionComplete();
	}
}
