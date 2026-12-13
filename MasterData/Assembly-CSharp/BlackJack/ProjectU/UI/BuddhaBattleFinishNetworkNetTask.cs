using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class BuddhaBattleFinishNetworkNetTask : ProjectUNetWorkTansactionTask
{
	private int m_oldHighestScore;

	private int m_newHighestScore;

	private int m_levelId;

	private BattleRecord m_record;

	private BuddhaBattleResult m_battleResult;

	public BuddhaBattleResult battleResult => m_battleResult;

	public int oldHighestScore => m_oldHighestScore;

	public int newHighestScore => m_newHighestScore;

	public BuddhaBattleFinishNetworkNetTask(int _1, BattleRecord _1)
	{
		m_levelId = _1;
		m_record = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnBuddhaBattleFinish += OnBuddhaBattleFinish;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnBuddhaBattleFinish -= OnBuddhaBattleFinish;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendBuddhaBattleFinish(m_levelId, m_record);
		}
		return result;
	}

	private void OnBuddhaBattleFinish(BuddhaBattleResult _1, int _1, int _1)
	{
		m_battleResult = _1;
		m_oldHighestScore = _1;
		m_newHighestScore = _1;
		m_result = _1.Result;
		OnTransactionComplete();
	}
}
