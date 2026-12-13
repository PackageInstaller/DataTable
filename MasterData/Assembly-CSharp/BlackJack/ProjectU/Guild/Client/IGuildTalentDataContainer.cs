using System;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildTalentDataContainer : IGuildTalentDataContainerBase
{
	int GetTodayItemId();

	DateTime GetNextRefreshTime();

	void ResetNextRefreshTime();
}
