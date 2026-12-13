using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultJiuRuCompanion : BattleResultLocal
{
	private int m_sectionId;

	private int m_levelId;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024IJd(0);
		ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_levelId);
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new JiuRuCompanionBattleFinishNetTask(m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		JiuRuTowerCompanionStartBattleNetTask jiuRuTowerCompanionStartBattleNetTask = new JiuRuTowerCompanionStartBattleNetTask(m_levelId);
		jiuRuTowerCompanionStartBattleNetTask.EventOnStop += OnNetTaskEnd;
		jiuRuTowerCompanionStartBattleNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		JiuRuTowerCompanionStartBattleNetTask jiuRuTowerCompanionStartBattleNetTask = _1 as JiuRuTowerCompanionStartBattleNetTask;
		HandleRestartBattleNetTask(jiuRuTowerCompanionStartBattleNetTask.IsNetworkError, jiuRuTowerCompanionStartBattleNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
		m_battleEndStepParamMap.Add("BattleFinishNetResult", m_collection.result);
	}
}
