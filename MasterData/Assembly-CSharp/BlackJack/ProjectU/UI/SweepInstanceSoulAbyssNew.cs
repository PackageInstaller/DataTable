using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceSoulAbyssNew : SweepInstanceBase
{
	private int m_roundId;

	public SweepInstanceSoulAbyssNew(int _1, ItemGetApproachData _1)
		: base(_1)
	{
		m_roundId = _1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
		if (!GameStaticVar.gamePlayer._0024GgD(m_roundId, out var _2))
		{
			if (_1 != null)
			{
				_1(_2);
			}
			return;
		}
		AbyssChallengeNewHardSweepNetTask netTask = new AbyssChallengeNewHardSweepNetTask(m_roundId);
		netTask.Send((AbyssChallengeNewHardSweepNetTask abyssChallengeNewHardSweepNetTask) =>
		{
			if (abyssChallengeNewHardSweepNetTask.Result == 0)
			{
				_1.CollectFromTaskAfterReceive(netTask);
			}
			if (_1 != null)
			{
				_1(abyssChallengeNewHardSweepNetTask.Result);
			}
		});
	}

	public override int GetTotalEnergyNeeded(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024HgD();
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeSweepInfo(num).SweepEnergy * _1;
	}

	protected override int GetSweepDailyLimitLeft()
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024CgD();
		return Math.Max(0, ConfigDataAbysslChallengeExtInfo.Default.NewHardSweepNum - abyssChallengeRoundInfo.WeekSweepTimes);
	}
}
