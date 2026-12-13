using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceUnRealSea : SweepInstanceBase
{
	private int m_activityId;

	private int m_levelId;

	public SweepInstanceUnRealSea(int _1, int _1, ItemGetApproachData _1)
		: base(_1)
	{
		m_activityId = _1;
		m_levelId = _1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
		if (!GameStaticVar.gamePlayer._0024vzD(m_activityId, m_levelId, out var _2))
		{
			if (_1 != null)
			{
				_1(_2);
			}
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_levelId);
		UnRealSeaBattleSweepReqNetTask netTask = new UnRealSeaBattleSweepReqNetTask(m_activityId, configDataUnrealSeaLevelInfo);
		netTask.EventOnUnrealSeaDlgRecRewardAck = (int num, int num2, List<BagItem> list) =>
		{
			if (num == 0 && _1 != null)
			{
				_1.CollectFromTaskAfterReceive(netTask);
			}
			if (_1 != null)
			{
				_1(num);
			}
		};
		netTask.Start();
	}

	protected override int GetSweepDailyLimitLeft()
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_levelId);
		if (configDataUnrealSeaLevelInfo == null || configDataUnrealSeaLevelInfo.ItemId == 0)
		{
			return base.GetSweepDailyLimitLeft();
		}
		return GameStaticVar.gamePlayer._0024Qtd(configDataUnrealSeaLevelInfo.ItemId, ItemType.ItemType_Item);
	}

	public override int GetTotalEnergyNeeded(int _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_levelId);
		if (configDataUnrealSeaLevelInfo == null)
		{
			return 0;
		}
		return _1 * Math.Max(configDataUnrealSeaLevelInfo.EnergySuccess, configDataUnrealSeaLevelInfo.EnergyFail);
	}
}
