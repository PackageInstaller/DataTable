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

	ISectionTeamMember _0024gDd(string _1);

	new IEnumerable<ISectionTeamMember> _0024Zdd();

	bool _0024GDd(string _1);

	void _0024hDd(string _1, bool _1);

	ISectionTeamMember _0024HDd();

	bool _0024iDd();

	int _0024IDd();

	void _0024jDd(TeamAuthority _1);
}
