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

	ISectionTeamMember _0024iid(string _1);

	new IEnumerable<ISectionTeamMember> _0024Bid();

	bool _0024Iid(string _1);

	void _0024jid(string _1, bool _1);

	ISectionTeamMember _0024Jid();

	bool _0024kid();

	int _0024Kid();

	void _0024lid(TeamAuthority _1);
}
