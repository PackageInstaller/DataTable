using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class MoziRoadStoryLevelItemData
{
	public ConfigDataMoziBattleSectionInfo levelConfig;

	public bool isLevelUnlock;

	public bool isCompleted;

	public DateTime unlockTime;

	public bool isUnlock
	{
		get
		{
			if (isLevelUnlock)
			{
				return MoziRoadUtils.IsTimeReach(unlockTime);
			}
			return false;
		}
	}
}
