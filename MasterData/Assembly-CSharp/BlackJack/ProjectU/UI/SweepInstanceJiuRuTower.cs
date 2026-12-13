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

	public SweepInstanceJiuRuTower(JiuruTowerType _1, int _1, ItemGetApproachData _1)
		: base(_1)
	{
		m_towerType = _1;
		m_materialIndex = _1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024NvD(m_towerType, m_materialIndex, out _2))
		{
			if (_1 != null)
			{
				_1(_2);
			}
			return;
		}
		JiuRuTowerSweepNetTask jiuRuTowerSweepNetTask = new JiuRuTowerSweepNetTask(m_towerType, m_materialIndex);
		jiuRuTowerSweepNetTask.EventOnStop += (Task task) =>
		{
			JiuRuTowerSweepNetTask jiuRuTowerSweepNetTask2 = task as JiuRuTowerSweepNetTask;
			if (jiuRuTowerSweepNetTask2.Result == 0 && _1 != null)
			{
				_1.CollectFromTaskAfterReceive(jiuRuTowerSweepNetTask2);
				_1.AddGoldItem();
			}
			if (_1 != null)
			{
				_1(jiuRuTowerSweepNetTask2.Result);
			}
		};
		jiuRuTowerSweepNetTask.Start();
	}

	protected override bool CanSweepSpecifiedTimes(int _1, out int _1, out string _1)
	{
		_1 = string.Empty;
		_1 = 0;
		return true;
	}

	protected override void SupplementSweepTimes(int _1, Action<bool> _1)
	{
		ConfigDataItemInfo itemInfo = JiuRuTowerUtil.GetAddChallengeTimeItem(m_towerType == JiuruTowerType.JiuruTowerType_Main);
		if (itemInfo != null)
		{
			base.SupplementSweepTimes(_1, _1);
		}
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(itemInfo.ID, itemInfo.ItemType, _1);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			ItemUseNetTask itemUseNetTask2 = task as ItemUseNetTask;
			if (itemUseNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2.Result);
			}
			if (_1 != null)
			{
				_1(itemUseNetTask2.Result == 0);
			}
			if (itemUseNetTask2.Result == 0)
			{
				Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemUseSuccess, itemInfo.ID, itemInfo.ItemType);
			}
		};
		itemUseNetTask.Start();
	}

	public override int GetTotalEnergyNeeded(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerSweepEnergyCost) * _1;
	}

	protected override string GetSweepSupplementItemName()
	{
		ConfigDataItemInfo addChallengeTimeItem = JiuRuTowerUtil.GetAddChallengeTimeItem(m_towerType == JiuruTowerType.JiuruTowerType_Main);
		if (addChallengeTimeItem != null)
		{
			base.GetSweepSupplementItemName();
		}
		return ConfigDataUtils._0024kGb(addChallengeTimeItem.ItemNameStrKey);
	}
}
