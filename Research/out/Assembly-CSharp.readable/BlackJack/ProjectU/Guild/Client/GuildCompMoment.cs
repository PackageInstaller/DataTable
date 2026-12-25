using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompMoment : GuildCompMomentBase, IGuildCompMoment, IGuildCompMomentBase, IGuildCompBase, IGuildMomentBase, IGuildMoment
{
	public GuildCompMoment(IGuildCompOwner p1, IGuildMomentDataContainer p2)
		: base(p1, p2)
	{
	}
}
