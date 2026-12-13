using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultCTriditionalStyle : BattleResultLocal
{
	private int m_entryId;

	private int m_levelId;

	protected override bool canRetry => false;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		m_entryId = gamePlayer._0024DlD();
		m_levelId = gamePlayer._0024elD();
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new CTriditionalStyleBattleFinishNetTask(m_entryId, m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		CTriditionalStyleStartBattleNetTask cTriditionalStyleStartBattleNetTask = new CTriditionalStyleStartBattleNetTask(m_entryId, m_levelId);
		cTriditionalStyleStartBattleNetTask.EventOnStop += OnNetTaskEnd;
		cTriditionalStyleStartBattleNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		CTriditionalStyleStartBattleNetTask cTriditionalStyleStartBattleNetTask = _1 as CTriditionalStyleStartBattleNetTask;
		HandleRestartBattleNetTask(cTriditionalStyleStartBattleNetTask.IsNetworkError, cTriditionalStyleStartBattleNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("EntryId", m_entryId);
	}
}
