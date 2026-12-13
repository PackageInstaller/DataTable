using System;

namespace BlackJack.ProjectU.Common;

public interface IArenaBattleTeam : ITeam
{
	DateTime OverdueDateTime { get; set; }

	void _0024MDd();

	IArenaBattleTeamMember _0024nDd();

	void _0024NDd(string _1);

	void _0024oDd(int _1);
}
