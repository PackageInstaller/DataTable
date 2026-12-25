using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceRift : SweepInstanceBase
{
	private readonly int m_sectionId;

	public SweepInstanceRift(int p1, ItemGetApproachData p2)
		: base(p2)
	{
		m_sectionId = p1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
		if (!GameStaticVar.gamePlayer._0024QXD(m_sectionId, 1, out var p3))
		{
			if (p2 != null)
			{
				p2(p3);
			}
			return;
		}
		RiftBattleSectionRaidNetTask riftBattleSectionRaidNetTask = new RiftBattleSectionRaidNetTask(m_sectionId, 1);
		riftBattleSectionRaidNetTask.EventOnStop += (Task task) =>
		{
			RiftBattleSectionRaidNetTask riftBattleSectionRaidNetTask2 = task as RiftBattleSectionRaidNetTask;
			if (riftBattleSectionRaidNetTask2.Result == 0 && p1 != null)
			{
				p1.CollectFromTaskAfterReceive(riftBattleSectionRaidNetTask2);
				p1.AddGoldItem();
			}
			if (p2 != null)
			{
				p2(riftBattleSectionRaidNetTask2.Result);
			}
		};
		riftBattleSectionRaidNetTask.Start();
	}

	public override int GetTotalEnergyNeeded(int p1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(m_sectionId);
		if (configDataRiftSectionInfo == null || configDataRiftSectionInfo.RiftLevelInfo == null)
		{
			return int.MaxValue;
		}
		return configDataRiftSectionInfo.RiftLevelInfo.EnergySuccess * p1;
	}
}
