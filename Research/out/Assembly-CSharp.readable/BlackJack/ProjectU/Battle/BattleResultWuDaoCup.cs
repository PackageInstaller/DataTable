using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultWuDaoCup : BattleResultLocal
{
	private int m_entryId;

	private int m_levelId;

	private int m_oldProsperityLevel;

	protected override int sectionId => m_levelId;

	protected override bool needSendNetTaskOnLose => true;

	protected override void OnInit()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		m_levelId = gamePlayer._0024KKd(0);
		m_entryId = gamePlayer._0024KKd(2);
		m_oldProsperityLevel = WuDaoCupUtility.GetProsperityLevel(m_entryId);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new WuDaoCupBattleFinishNetTask(m_entryId, m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		WuDaoCupBattleStartNetTask wuDaoCupBattleStartNetTask = new WuDaoCupBattleStartNetTask(m_entryId, m_levelId);
		wuDaoCupBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		wuDaoCupBattleStartNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task p1)
	{
		WuDaoCupBattleStartNetTask wuDaoCupBattleStartNetTask = p1 as WuDaoCupBattleStartNetTask;
		HandleRestartBattleNetTask(wuDaoCupBattleStartNetTask.IsNetworkError, wuDaoCupBattleStartNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("EntryId", m_entryId);
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
		if (WuDaoCupUtility.GetProsperityLevel(m_entryId) > m_oldProsperityLevel)
		{
			m_battleEndStepParamMap.Add("prosperityUp", true);
		}
	}
}
