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

	public SweepInstanceSoulAbyss(int _1, ItemGetApproachData _1)
		: base(_1)
	{
		m_levelId = _1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
	}

	protected override void SendMultiSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
		if (!GameStaticVar.gamePlayer._0024abD(m_levelId, SweepTotalCount, out var _2))
		{
			if (_1 != null)
			{
				_1(_2);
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
					_1.CollectFromTaskAfterReceive(netTask);
				}
				if (_1 != null)
				{
					_1(soulAbyssSweepNetTask.Result);
				}
			}
		};
		netTask.Start();
	}

	public override int GetTotalEnergyNeeded(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(m_levelId).SweepEnergy * _1;
	}
}
