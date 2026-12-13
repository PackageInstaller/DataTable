using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildMembersBase
{
	IEnumerable<GuildMemberInfo> _0024BBC();

	bool _0024cBC();

	IEnumerable<string> _0024CBC();

	bool _0024dBC();

	GuildMemberInfo _0024DBC();

	List<GuildMemberInfo> _0024eBC();

	List<GuildMemberInfo> _0024EBC();

	List<GuildMemberInfo> _0024fBC();

	GuildMemberInfo _0024FBC(string _1);

	bool _0024gBC(string _1);

	void _0024GBC(string _1);

	void _0024hBC();

	bool _0024HBC(string _1, string _1, out int _1);

	bool _0024iBC(string _1, string _1, out int _1);

	bool _0024IBC(string _1, string _1, out int _1);

	void _0024jBC(string _1, UserSummary _1);

	int _0024JBC();

	int _0024kBC();

	bool _0024KBC(string _1);

	void _0024lBC(GuildMemberInfo _1);

	void _0024LBC(string _1, GuildMemberQuitReasonType _1);

	bool _0024mBC(string _1, string _1, out int _1);

	void _0024MBC(string _1, int _1);

	void _0024pBC(int _1);
}
