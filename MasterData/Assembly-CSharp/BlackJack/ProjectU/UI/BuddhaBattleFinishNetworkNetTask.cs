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

	public BuddhaBattleFinishNetworkNetTask(int p1, BattleRecord p2)
	{
		m_levelId = p1;
		m_record = p2;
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

	private void OnBuddhaBattleFinish(BuddhaBattleResult p1, int p2, int p3)
	{
		m_battleResult = p1;
		m_oldHighestScore = p2;
		m_newHighestScore = p3;
		m_result = p1.Result;
		OnTransactionComplete();
	}
}
