using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildMomentBase
{
	IEnumerable<GuildMomentInfo> _0024zBC();

	GuildMomentInfo _0024ZBC(ulong _1);

	MomentOfAssistDelegateMission _0024acC(string _1, int _1);

	MomentOfCooperateDelegateMission _0024AcC(string _1, int _1);

	int _0024bcC();

	bool _0024BcC(MomentOfAssistDelegateMission _1);

	bool _0024ccC(string _1, ulong _1, out int _1);

	bool _0024CcC(string _1, ulong _1, int _1, out int _1);

	bool _0024dcC(GuildMomentInfo _1);
}
