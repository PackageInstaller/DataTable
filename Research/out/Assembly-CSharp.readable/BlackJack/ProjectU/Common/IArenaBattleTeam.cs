using System;

namespace BlackJack.ProjectU.Common;

public interface IArenaBattleTeam : ITeam
{
	DateTime OverdueDateTime { get; set; }

	void _0024Qjd();

	IArenaBattleTeamMember _0024rjd();

	void _0024Rjd(string p1);

	void _0024sjd(int p1);
}
