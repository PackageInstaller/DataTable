using System;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public interface IGuildTalent : IGuildTalentBase
{
	bool CheckTalentLevelFull(int p1);

	bool CheckTalentPrerequestsFilled(int p1);

	void UpdateTalentLevelExp(int p1, int p2, int p3, string p4, bool p5);

	int GetTalentTodayItem();

	DateTime GetTalentTodayItemNextRefreshTime();

	void ResetTalentTodayItemNextRefreshTime();
}
