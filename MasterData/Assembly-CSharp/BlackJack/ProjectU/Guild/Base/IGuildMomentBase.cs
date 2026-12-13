using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildMomentBase
{
	IEnumerable<GuildMomentInfo> _0024dXc();

	GuildMomentInfo _0024DXc(ulong _1);

	MomentOfAssistDelegateMission _0024eXc(string _1, int _1);

	MomentOfCooperateDelegateMission _0024EXc(string _1, int _1);

	int _0024fXc();

	bool _0024FXc(MomentOfAssistDelegateMission _1);

	bool _0024gXc(string _1, ulong _1, out int _1);

	bool _0024GXc(string _1, ulong _1, int _1, out int _1);

	bool _0024hXc(GuildMomentInfo _1);
}
