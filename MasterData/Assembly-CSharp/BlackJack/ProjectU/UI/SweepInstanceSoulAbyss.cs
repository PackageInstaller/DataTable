using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceSoulAbyss : SweepInstanceBase
{
	private readonly int m_levelId;

	protected override bool IsSupportMultiSweep => true;

	public SweepInstanceSoulAbyss(int p1, ItemGetApproachData p2)
		: base(p2)
	{
		m_levelId = p1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
	}

	protected override void SendMultiSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
		if (!GameStaticVar.gamePlayer._0024AhD(m_levelId, SweepTotalCount, out var p3))
		{
			if (p2 != null)
			{
				p2(p3);
			}
			return;
		}
		SoulAbyssSweepNetTask netTask = new SoulAbyssSweepNetTask(m_levelId, SweepTotalCount);
		netTask.EventOnStop += (Task task) =>
		{
			if (task is SoulAbyssSweepNetTask soulAbyssSweepNetTask)
			{
				if (soulAbyssSweepNetTask.Result == 0)
				{
					p1.CollectFromTaskAfterReceive(netTask);
				}
				if (p2 != null)
				{
					p2(soulAbyssSweepNetTask.Result);
				}
			}
		};
		netTask.Start();
	}

	public override int GetTotalEnergyNeeded(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(m_levelId).SweepEnergy * p1;
	}
}
