using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultBossChallenge : BattleResultLocal
{
	protected int m_levelId;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024IJd(0);
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new BossChallengeBattleFinishReq(m_levelId, m_record);
	}

	protected override void OnStartResult()
	{
		m_collection.needShowOldRegionResult = true;
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(m_levelId);
		if (ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(configDataBossChallengeLevelInfo.EntryId).IsChineseStyle())
		{
			m_collection.needShowOldRegionResult = false;
			m_collection.SetIntParam("levelId", m_levelId);
		}
		else
		{
			m_collection.needShowOldRegionResult = true;
		}
		base.OnStartResult();
	}

	protected override void OnLoadingEndAction()
	{
		base.OnLoadingEndAction();
	}

	protected override bool SendStartBattleNetTask()
	{
		BossChallengeBattleStartNetTask bossChallengeBattleStartNetTask = new BossChallengeBattleStartNetTask(m_levelId);
		bossChallengeBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		bossChallengeBattleStartNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		BossChallengeBattleStartNetTask bossChallengeBattleStartNetTask = _1 as BossChallengeBattleStartNetTask;
		HandleRestartBattleNetTask(bossChallengeBattleStartNetTask.IsNetworkError, bossChallengeBattleStartNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("levelId", m_levelId);
	}
}
