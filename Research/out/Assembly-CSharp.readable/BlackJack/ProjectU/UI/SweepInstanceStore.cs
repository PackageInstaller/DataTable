using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceStore : SweepInstanceBase
{
	private int m_storeId;

	public SweepInstanceStore(int p1, ItemGetApproachData p2)
		: base(p2)
	{
		m_storeId = p1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
		if (!GameStaticVar.gamePlayer._0024VtD(m_storeId, out var p3))
		{
			if (p2 != null)
			{
				p2(p3);
			}
			return;
		}
		StoreSweepNetTask storeSweepNetTask = new StoreSweepNetTask(m_storeId);
		storeSweepNetTask.EventOnStop += (Task task) =>
		{
			StoreSweepNetTask storeSweepNetTask2 = task as StoreSweepNetTask;
			if (storeSweepNetTask2 != null)
			{
				p1.CollectFromTaskAfterReceive(storeSweepNetTask2);
				p1.AddGoldItem();
			}
			if (p2 != null)
			{
				p2(storeSweepNetTask2?.Result ?? (-99));
			}
		};
		storeSweepNetTask.Start();
	}

	public override int GetTotalEnergyNeeded(int p1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(m_storeId);
		ConfigDataStoreSweepInfo configDataStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataStoreSweepInfo(configDataStoreInfo.SweepId);
		if (configDataStoreSweepInfo == null)
		{
			return int.MaxValue;
		}
		return configDataStoreSweepInfo.UseEnergy * p1;
	}
}
