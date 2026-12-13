using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultJiuRuTower : BattleResultLocal
{
	private int m_sectionId;

	private JiuruTowerType m_towerType;

	private int m_levelId;

	private int m_subLevelId;

	private bool m_attackLastLevel;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_towerType = (JiuruTowerType)GameStaticVar.gamePlayer._0024IJd(0);
		m_levelId = GameStaticVar.gamePlayer._0024IJd(1);
		m_subLevelId = GameStaticVar.gamePlayer._0024IJd(2);
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_levelId);
		m_attackLastLevel = configDataJiuruTowerLevelInfo.Level > GameStaticVar.gamePlayer._0024gAe(m_towerType);
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		if (!JiuRuTowerUtil.IsLevelClear(m_levelId))
		{
			return new JiuRuTowerBattleFinishNetTask(m_towerType, m_levelId, m_subLevelId, m_record);
		}
		return null;
	}

	protected override bool SendStartBattleNetTask()
	{
		if (!JiuRuTowerUtil.IsLevelClear(m_levelId))
		{
			JiuRuTowerStartBattleNetTask jiuRuTowerStartBattleNetTask = new JiuRuTowerStartBattleNetTask(m_towerType, m_levelId, m_subLevelId);
			jiuRuTowerStartBattleNetTask.EventOnStop += OnNetTaskEnd;
			jiuRuTowerStartBattleNetTask.Start();
			return true;
		}
		return false;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		JiuRuTowerStartBattleNetTask jiuRuTowerStartBattleNetTask = _1 as JiuRuTowerStartBattleNetTask;
		HandleRestartBattleNetTask(jiuRuTowerStartBattleNetTask.IsNetworkError, jiuRuTowerStartBattleNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("TowerType", m_towerType);
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
		m_battleEndStepParamMap.Add("SubLevelId", m_subLevelId);
		m_battleEndStepParamMap.Add("BattleFinishNetResult", m_collection.result);
		m_battleEndStepParamMap.Add("AttackLastLevel", m_attackLastLevel);
	}
}
