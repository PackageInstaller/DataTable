using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceBossChallengeEx : SweepInstanceBase
{
	private int m_levelId;

	public SweepInstanceBossChallengeEx(int _1, ItemGetApproachData _1)
		: base(_1)
	{
		m_levelId = _1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024ekD(m_levelId, out _2))
		{
			return;
		}
		NewBossChallengeSweepNetTask newBossChallengeSweepNetTask = new NewBossChallengeSweepNetTask(m_levelId);
		newBossChallengeSweepNetTask.EventOnStop += (Task task) =>
		{
			NewBossChallengeSweepNetTask newBossChallengeSweepNetTask2 = task as NewBossChallengeSweepNetTask;
			if (newBossChallengeSweepNetTask2.Result == 0 && _1 != null)
			{
				_1.CollectFromTaskAfterReceive(newBossChallengeSweepNetTask2);
				_1.AddGoldItem();
			}
			if (_1 != null)
			{
				_1(newBossChallengeSweepNetTask2.Result);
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
			BossChallengeExEntryInfo bossChallengeExEntryInfo = GameStaticVar.gamePlayer._0024gkD(entryId);
			return configDataBossChallengeExEntryInfo.DailySweepTime - bossChallengeExEntryInfo.SweepTimes;
		}
		return base.GetSweepDailyLimitLeft();
	}

	public override int GetTotalEnergyNeeded(int _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(m_levelId);
		if (configDataBossChallengeExLevelInfo == null)
		{
			return int.MaxValue;
		}
		return configDataBossChallengeExLevelInfo.EnergySuccess * _1;
	}
}
