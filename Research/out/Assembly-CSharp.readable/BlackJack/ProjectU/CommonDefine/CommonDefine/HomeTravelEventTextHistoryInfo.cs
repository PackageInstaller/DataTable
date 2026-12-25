using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class HomeTravelEventTextHistoryInfo
{
	public List<ItemInfo> Reward = new List<ItemInfo>();

	public int TextId { get; set; }

	public int AchievementId { get; set; }

	public bool IsNewAchievement { get; set; }
}
