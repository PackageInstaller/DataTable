using System;

namespace BlackJack.ProjectU.UI;

[Flags]
public enum BattleCardUIMask
{
	None = 0,
	InvokeBtn = 1,
	HandUI = 2,
	CardHistoryBtn = 4,
	HideCardTips = 8,
	HideCardHistoryTips = 0x10
}
