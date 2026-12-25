using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildMomentDataContainerBase
{
	bool _0024jeC(GuildMomentInfo p1);

	GuildMomentInfo _0024JeC(ulong p1);

	bool _0024keC(ulong p1);

	List<GuildMomentInfo> _0024KeC();

	void _0024leC();

	void _0024LeC(ulong p1, string p2);

	void _0024meC(ulong p1, string p2);
}
