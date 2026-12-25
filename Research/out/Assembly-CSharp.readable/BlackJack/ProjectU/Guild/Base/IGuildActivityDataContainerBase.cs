using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildActivityDataContainerBase : IGuildExpeditionActivityDataContainerBase
{
	List<GuildActivityInfo> _0024NdC();

	bool _0024odC(GuildActivityInfo p1);

	bool _0024OdC(ulong p1);

	GuildActivityInfo _0024pdC(ulong p1);
}
