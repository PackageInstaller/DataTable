using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildMomentDataContainerBase
{
	bool _0024odC(GuildMomentInfo _1);

	GuildMomentInfo _0024OdC(ulong _1);

	bool _0024pdC(ulong _1);

	List<GuildMomentInfo> _0024PdC();

	void _0024qdC();

	void _0024QdC(ulong _1, string _1);

	void _0024rdC(ulong _1, string _1);
}
