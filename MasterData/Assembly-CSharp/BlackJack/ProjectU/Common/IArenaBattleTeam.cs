using System;

namespace BlackJack.ProjectU.Common;

public interface IArenaBattleTeam : ITeam
{
	DateTime OverdueDateTime { get; set; }

	void _0024Oid();

	IArenaBattleTeamMember _0024pid();

	void _0024Pid(string _1);

	void _0024qid(int _1);
}
