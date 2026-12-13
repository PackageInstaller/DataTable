using System;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildTalent : IGuildTalentBase
{
	bool CheckTalentLevelFull(int _1);

	bool CheckTalentPrerequestsFilled(int _1);

	void UpdateTalentLevelExp(int _1, int _1, int _1, string _1, bool _1);

	int GetTalentTodayItem();

	DateTime GetTalentTodayItemNextRefreshTime();

	void ResetTalentTodayItemNextRefreshTime();
}
