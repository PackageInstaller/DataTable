using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildMomentBase
{
	IEnumerable<GuildMomentInfo> _0024uCC();

	GuildMomentInfo _0024UCC(ulong p1);

	MomentOfAssistDelegateMission _0024vCC(string p1, int p2);

	MomentOfCooperateDelegateMission _0024VCC(string p1, int p2);

	int _0024wCC();

	bool _0024WCC(MomentOfAssistDelegateMission p1);

	bool _0024xCC(string p1, ulong p2, out int p3);

	bool _0024XCC(string p1, ulong p2, int p3, out int p4);

	bool _0024yCC(GuildMomentInfo p1);
}
