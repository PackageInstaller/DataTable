using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompEventDispatcher : GuildCompEventDispatcherBase, IGuildCompEventDispatcher, IGuildCompEventDispatcherBase, IGuildCompBase, IGuildEventDispatcherBase, IGuildEventDispatcher
{
	public GuildCompEventDispatcher(IGuildCompOwner p1)
		: base(p1)
	{
	}
}
