using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildActivityDataContainerBase : IGuildExpeditionActivityDataContainerBase
{
	List<GuildActivityInfo> _0024ScC();

	bool _0024tcC(GuildActivityInfo _1);

	bool _0024TcC(ulong _1);

	GuildActivityInfo _0024ucC(ulong _1);
}
