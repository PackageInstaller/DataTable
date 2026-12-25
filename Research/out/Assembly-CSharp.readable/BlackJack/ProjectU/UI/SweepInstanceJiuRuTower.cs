using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceJiuRuTower : SweepInstanceBase
{
	private JiuruTowerType m_towerType;

	private int m_materialIndex;

	public SweepInstanceJiuRuTower(JiuruTowerType p1, int p2, ItemGetApproachData p3)
		: base(p3)
	{
		m_towerType = p1;
		m_materialIndex = p2;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
		int p3 = 0;
		if (!GameStaticVar.gamePlayer._0024hBe(m_towerType, m_materialIndex, out p3))
		{
			if (p2 != null)
			{
				p2(p3);
			}
			return;
		}
		JiuRuTowerSweepNetTask jiuRuTowerSweepNetTask = new JiuRuTowerSweepNetTask(m_towerType, m_materialIndex);
		jiuRuTowerSweepNetTask.EventOnStop += (Task task) =>
		{
			JiuRuTowerSweepNetTask jiuRuTowerSweepNetTask2 = task as JiuRuTowerSweepNetTask;
			if (jiuRuTowerSweepNetTask2.Result == 0 && p1 != null)
			{
				p1.CollectFromTaskAfterReceive(jiuRuTowerSweepNetTask2);
				p1.AddGoldItem();
			}
			if (p2 != null)
			{
				p2(jiuRuTowerSweepNetTask2.Result);
			}
		};
		jiuRuTowerSweepNetTask.Start();
	}

	protected override bool CanSweepSpecifiedTimes(int p1, out int p2, out string p3)
	{
		p3 = string.Empty;
		p2 = 0;
		return true;
	}

	protected override void SupplementSweepTimes(int p1, Action<bool> p2)
	{
		ConfigDataItemInfo itemInfo = JiuRuTowerUtil.GetAddChallengeTimeItem(m_towerType == JiuruTowerType.JiuruTowerType_Main);
		if (itemInfo != null)
		{
			base.SupplementSweepTimes(p1, p2);
		}
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(itemInfo.ID, itemInfo.ItemType, p1);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			ItemUseNetTask itemUseNetTask2 = task as ItemUseNetTask;
			if (itemUseNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2.Result);
			}
			if (p2 != null)
			{
				p2(itemUseNetTask2.Result == 0);
			}
			if (itemUseNetTask2.Result == 0)
			{
				Singleton<EventManager>.Instance._0024cOb(EventID.Bag_ItemUseSuccess, itemInfo.ID, itemInfo.ItemType);
			}
		};
		itemUseNetTask.Start();
	}

	public override int GetTotalEnergyNeeded(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerSweepEnergyCost) * p1;
	}

	protected override string GetSweepSupplementItemName()
	{
		ConfigDataItemInfo addChallengeTimeItem = JiuRuTowerUtil.GetAddChallengeTimeItem(m_towerType == JiuruTowerType.JiuruTowerType_Main);
		if (addChallengeTimeItem != null)
		{
			base.GetSweepSupplementItemName();
		}
		return ConfigDataUtils._0024Shb(addChallengeTimeItem.ItemNameStrKey);
	}
}
