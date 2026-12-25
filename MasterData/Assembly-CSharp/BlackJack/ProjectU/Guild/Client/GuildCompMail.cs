using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompMail : GuildCompBase, IGuildCompMail, IGuildMail, IGuildMailBase, IGuildCompMailBase, IGuildCompBase
{
	public GuildCompMail(IGuildCompOwner p1)
		: base(p1)
	{
	}
}
