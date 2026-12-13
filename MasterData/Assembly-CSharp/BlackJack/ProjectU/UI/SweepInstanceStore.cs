using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceStore : SweepInstanceBase
{
	private int m_storeId;

	public SweepInstanceStore(int _1, ItemGetApproachData _1)
		: base(_1)
	{
		m_storeId = _1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
		if (!GameStaticVar.gamePlayer._0024DnD(m_storeId, out var _2))
		{
			if (_1 != null)
			{
				_1(_2);
			}
			return;
		}
		StoreSweepNetTask storeSweepNetTask = new StoreSweepNetTask(m_storeId);
		storeSweepNetTask.EventOnStop += (Task task) =>
		{
			StoreSweepNetTask storeSweepNetTask2 = task as StoreSweepNetTask;
			if (storeSweepNetTask2 != null)
			{
				_1.CollectFromTaskAfterReceive(storeSweepNetTask2);
				_1.AddGoldItem();
			}
			if (_1 != null)
			{
				_1(storeSweepNetTask2?.Result ?? (-99));
			}
		};
		storeSweepNetTask.Start();
	}

	public override int GetTotalEnergyNeeded(int _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(m_storeId);
		ConfigDataStoreSweepInfo configDataStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataStoreSweepInfo(configDataStoreInfo.SweepId);
		if (configDataStoreSweepInfo == null)
		{
			return int.MaxValue;
		}
		return configDataStoreSweepInfo.UseEnergy * _1;
	}
}
