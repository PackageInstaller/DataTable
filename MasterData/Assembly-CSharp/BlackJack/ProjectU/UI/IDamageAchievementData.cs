using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public interface IDamageAchievementData
{
	string PanelStateName { get; }

	string TopDamageText { get; }

	bool ShowHistoryTag { get; }

	string TopLevelStateName { get; }

	bool ShowTopLevelState { get; }

	float ScrollNormalizedPosition { get; }

	IList<IDamageAchievementItemData> ItemDataList { get; }
}
