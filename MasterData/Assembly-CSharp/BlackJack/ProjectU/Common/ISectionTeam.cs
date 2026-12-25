using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ISectionTeam : ITeam
{
	GameFunctionType FunctionType { get; }

	int SectionId { get; }

	DateTime LeaderKickOutTime { get; set; }

	TeamSetting Setting { get; set; }

	ISectionTeamMember _0024kjd(string p1);

	new IEnumerable<ISectionTeamMember> _0024Djd();

	bool _0024Kjd(string p1);

	void _0024ljd(string p1, bool p2);

	ISectionTeamMember _0024Ljd();

	bool _0024mjd();

	int _0024Mjd();

	void _0024njd(TeamAuthority p1);
}
