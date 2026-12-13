using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceRift : SweepInstanceBase
{
	private readonly int m_sectionId;

	public SweepInstanceRift(int _1, ItemGetApproachData _1)
		: base(_1)
	{
		m_sectionId = _1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
		if (!GameStaticVar.gamePlayer._0024xrD(m_sectionId, 1, out var _2))
		{
			if (_1 != null)
			{
				_1(_2);
			}
			return;
		}
		RiftBattleSectionRaidNetTask riftBattleSectionRaidNetTask = new RiftBattleSectionRaidNetTask(m_sectionId, 1);
		riftBattleSectionRaidNetTask.EventOnStop += (Task task) =>
		{
			RiftBattleSectionRaidNetTask riftBattleSectionRaidNetTask2 = task as RiftBattleSectionRaidNetTask;
			if (riftBattleSectionRaidNetTask2.Result == 0 && _1 != null)
			{
				_1.CollectFromTaskAfterReceive(riftBattleSectionRaidNetTask2);
				_1.AddGoldItem();
			}
			if (_1 != null)
			{
				_1(riftBattleSectionRaidNetTask2.Result);
			}
		};
		riftBattleSectionRaidNetTask.Start();
	}

	public override int GetTotalEnergyNeeded(int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(m_sectionId);
		if (configDataRiftSectionInfo == null || configDataRiftSectionInfo.RiftLevelInfo == null)
		{
			return int.MaxValue;
		}
		return configDataRiftSectionInfo.RiftLevelInfo.EnergySuccess * _1;
	}
}
