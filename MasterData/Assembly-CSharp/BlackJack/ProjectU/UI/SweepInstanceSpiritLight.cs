using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceSpiritLight : SweepInstanceBase
{
	private readonly int m_sectionId;

	protected override bool IsSupportMultiSweep => true;

	public SweepInstanceSpiritLight(int p1, ItemGetApproachData p2)
		: base(p2)
	{
		m_sectionId = p1;
	}

	protected override void SendMultiSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
		SweepSpiritLightNetTask netTask = new SweepSpiritLightNetTask(m_sectionId, SweepTotalCount);
		netTask.EventOnStop += (Task task) =>
		{
			if (netTask.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(netTask.Result);
			}
			else
			{
				if (p1 != null)
				{
					p1.CollectFromTaskAfterReceive(netTask);
				}
				if (p2 != null)
				{
					p2(netTask.Result);
				}
			}
		};
		netTask.Start();
	}

	public override bool ShowBatchSweep()
	{
		return true;
	}

	public override int GetTotalEnergyNeeded(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSpiritLightInfo(m_sectionId).SweepEnergy * p1;
	}
}
