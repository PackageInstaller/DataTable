using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceBossChallengeEx : SweepInstanceBase
{
	private int m_levelId;

	public SweepInstanceBossChallengeEx(int p1, ItemGetApproachData p2)
		: base(p2)
	{
		m_levelId = p1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
		int p3 = 0;
		if (!GameStaticVar.gamePlayer._0024glD(m_levelId, out p3))
		{
			return;
		}
		NewBossChallengeSweepNetTask newBossChallengeSweepNetTask = new NewBossChallengeSweepNetTask(m_levelId);
		newBossChallengeSweepNetTask.EventOnStop += (Task task) =>
		{
			NewBossChallengeSweepNetTask newBossChallengeSweepNetTask2 = task as NewBossChallengeSweepNetTask;
			if (newBossChallengeSweepNetTask2.Result == 0 && p1 != null)
			{
				p1.CollectFromTaskAfterReceive(newBossChallengeSweepNetTask2);
				p1.AddGoldItem();
			}
			if (p2 != null)
			{
				p2(newBossChallengeSweepNetTask2.Result);
			}
		};
		newBossChallengeSweepNetTask.Start();
	}

	protected override int GetSweepDailyLimitLeft()
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(m_levelId);
		if (configDataBossChallengeExLevelInfo == null)
		{
			return base.GetSweepDailyLimitLeft();
		}
		int entryId = configDataBossChallengeExLevelInfo.EntryId;
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(entryId);
		if (configDataBossChallengeExEntryInfo == null)
		{
			return base.GetSweepDailyLimitLeft();
		}
		if (configDataBossChallengeExEntryInfo.DailySweepTime != -1)
		{
			BossChallengeExEntryInfo bossChallengeExEntryInfo = GameStaticVar.gamePlayer._0024ilD(entryId);
			return configDataBossChallengeExEntryInfo.DailySweepTime - bossChallengeExEntryInfo.SweepTimes;
		}
		return base.GetSweepDailyLimitLeft();
	}

	public override int GetTotalEnergyNeeded(int p1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(m_levelId);
		if (configDataBossChallengeExLevelInfo == null)
		{
			return int.MaxValue;
		}
		return configDataBossChallengeExLevelInfo.EnergySuccess * p1;
	}
}
