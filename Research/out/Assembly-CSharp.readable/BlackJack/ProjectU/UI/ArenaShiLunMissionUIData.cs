using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class ArenaShiLunMissionUIData
{
	public ILBGamePlayerProcessingMissionBase Mission;

	public ConfigDataMissionInfo Config;

	public DateTime RewardLockTime;

	public bool IsReceived;

	public bool IsRewardLocked(DateTime p1)
	{
		return RewardLockTime > p1;
	}
}
