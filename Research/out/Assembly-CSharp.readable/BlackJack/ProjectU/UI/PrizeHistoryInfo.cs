using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class PrizeHistoryInfo
{
	public int PrizeInfoId;

	public int RewardId { get; set; }

	public ItemType RewardType { get; set; }

	public int RewardCount { get; set; }

	public long RewardTime { get; set; }
}
