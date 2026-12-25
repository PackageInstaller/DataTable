using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceSoulAbyssNew : SweepInstanceBase
{
	private int m_roundId;

	public SweepInstanceSoulAbyssNew(int p1, ItemGetApproachData p2)
		: base(p2)
	{
		m_roundId = p1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
		if (!GameStaticVar.gamePlayer._0024IhD(m_roundId, out var p3))
		{
			if (p2 != null)
			{
				p2(p3);
			}
			return;
		}
		AbyssChallengeNewHardSweepNetTask netTask = new AbyssChallengeNewHardSweepNetTask(m_roundId);
		netTask.Send((AbyssChallengeNewHardSweepNetTask abyssChallengeNewHardSweepNetTask) =>
		{
			if (abyssChallengeNewHardSweepNetTask.Result == 0)
			{
				p1.CollectFromTaskAfterReceive(netTask);
			}
			if (p2 != null)
			{
				p2(abyssChallengeNewHardSweepNetTask.Result);
			}
		});
	}

	public override int GetTotalEnergyNeeded(int p1)
	{
		int p2 = GameStaticVar.gamePlayer._0024JhD();
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeSweepInfo(p2).SweepEnergy * p1;
	}

	protected override int GetSweepDailyLimitLeft()
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024EhD();
		return Math.Max(0, ConfigDataAbysslChallengeExtInfo.Default.NewHardSweepNum - abyssChallengeRoundInfo.WeekSweepTimes);
	}
}
