using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultBuddha : BattleResultLocal
{
	protected int m_levelId;

	protected List<int> m_ourAffixIds;

	protected List<int> m_enemyAffixIds;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024KKd(0);
		m_ourAffixIds = GameStaticVar.gamePlayer._0024wLD(m_levelId);
		m_enemyAffixIds = GameStaticVar.gamePlayer._0024WLD(m_levelId);
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new BuddhaBattleFinishNetworkNetTask(m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		BuddhaBattleStartNetwork buddhaBattleStartNetwork = new BuddhaBattleStartNetwork(m_levelId, m_ourAffixIds, m_enemyAffixIds);
		buddhaBattleStartNetwork.EventOnStop += OnNetTaskEnd;
		buddhaBattleStartNetwork.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task p1)
	{
		BuddhaBattleStartNetwork buddhaBattleStartNetwork = p1 as BuddhaBattleStartNetwork;
		HandleRestartBattleNetTask(buddhaBattleStartNetwork.IsNetworkError, buddhaBattleStartNetwork.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("levelId", m_levelId);
	}
}
