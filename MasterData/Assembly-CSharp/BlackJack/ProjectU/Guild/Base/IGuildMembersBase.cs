using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildMembersBase
{
	IEnumerable<GuildMemberInfo> _0024Fxc();

	bool _0024gxc();

	IEnumerable<string> _0024Gxc();

	bool _0024hxc();

	GuildMemberInfo _0024Hxc();

	List<GuildMemberInfo> _0024ixc();

	List<GuildMemberInfo> _0024Ixc();

	List<GuildMemberInfo> _0024jxc();

	GuildMemberInfo _0024Jxc(string _1);

	bool _0024kxc(string _1);

	void _0024Kxc(string _1);

	void _0024lxc();

	bool _0024Lxc(string _1, string _1, out int _1);

	bool _0024mxc(string _1, string _1, out int _1);

	bool _0024Mxc(string _1, string _1, out int _1);

	void _0024nxc(string _1, UserSummary _1);

	int _0024Nxc();

	int _0024oxc();

	bool _0024Oxc(string _1);

	void _0024pxc(GuildMemberInfo _1);

	void _0024Pxc(string _1, GuildMemberQuitReasonType _1);

	bool _0024qxc(string _1, string _1, out int _1);

	void _0024Qxc(string _1, int _1);

	void _0024txc(int _1);
}
