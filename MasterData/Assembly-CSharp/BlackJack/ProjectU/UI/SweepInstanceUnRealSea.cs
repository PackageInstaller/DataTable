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

	public SweepInstanceUnRealSea(int p1, int p2, ItemGetApproachData p3)
		: base(p3)
	{
		m_activityId = p1;
		m_levelId = p2;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
		if (!GameStaticVar.gamePlayer._0024xae(m_activityId, m_levelId, out var p3))
		{
			if (p2 != null)
			{
				p2(p3);
			}
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_levelId);
		UnRealSeaBattleSweepReqNetTask netTask = new UnRealSeaBattleSweepReqNetTask(m_activityId, configDataUnrealSeaLevelInfo);
		netTask.EventOnUnrealSeaDlgRecRewardAck = (int num, int num2, List<BagItem> list) =>
		{
			if (num == 0 && p1 != null)
			{
				p1.CollectFromTaskAfterReceive(netTask);
			}
			if (p2 != null)
			{
				p2(num);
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
		return GameStaticVar.gamePlayer._0024Sud(configDataUnrealSeaLevelInfo.ItemId, ItemType.ItemType_Item);
	}

	public override int GetTotalEnergyNeeded(int p1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_levelId);
		if (configDataUnrealSeaLevelInfo == null)
		{
			return 0;
		}
		return p1 * Math.Max(configDataUnrealSeaLevelInfo.EnergySuccess, configDataUnrealSeaLevelInfo.EnergyFail);
	}
}
