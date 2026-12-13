using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public interface IDamageAchievementItemData
{
	string DamageText { get; }

	string LevelStateName { get; }

	BagItem RewardItem { get; }

	bool IsComplete { get; }

	bool ShowRewardCount { get; }
}
