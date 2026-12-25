using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildMembersBase
{
	IEnumerable<GuildMemberInfo> _0024WcC();

	bool _0024xcC();

	IEnumerable<string> _0024XcC();

	bool _0024ycC();

	GuildMemberInfo _0024YcC();

	List<GuildMemberInfo> _0024zcC();

	List<GuildMemberInfo> _0024ZcC();

	List<GuildMemberInfo> _0024aCC();

	GuildMemberInfo _0024ACC(string p1);

	bool _0024bCC(string p1);

	void _0024BCC(string p1);

	void _0024cCC();

	bool _0024CCC(string p1, string p2, out int p3);

	bool _0024dCC(string p1, string p2, out int p3);

	bool _0024DCC(string p1, string p2, out int p3);

	void _0024eCC(string p1, UserSummary p2);

	int _0024ECC();

	int _0024fCC();

	bool _0024FCC(string p1);

	void _0024gCC(GuildMemberInfo p1);

	void _0024GCC(string p1, GuildMemberQuitReasonType p2);

	bool _0024hCC(string p1, string p2, out int p3);

	void _0024HCC(string p1, int p2);

	void _0024kCC(int p1);
}
