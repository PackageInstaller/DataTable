using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceSpiritLight : SweepInstanceBase
{
	private readonly int m_sectionId;

	protected override bool IsSupportMultiSweep => true;

	public SweepInstanceSpiritLight(int _1, ItemGetApproachData _1)
		: base(_1)
	{
		m_sectionId = _1;
	}

	protected override void SendMultiSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
		SweepSpiritLightNetTask netTask = new SweepSpiritLightNetTask(m_sectionId, SweepTotalCount);
		netTask.EventOnStop += delegate
		{
			if (netTask.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(netTask.Result);
			}
			else
			{
				if (_1 != null)
				{
					_1.CollectFromTaskAfterReceive(netTask);
				}
				if (_1 != null)
				{
					_1(netTask.Result);
				}
			}
		};
		netTask.Start();
	}

	public override bool ShowBatchSweep()
	{
		return true;
	}

	public override int GetTotalEnergyNeeded(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSpiritLightInfo(m_sectionId).SweepEnergy * _1;
	}
}
