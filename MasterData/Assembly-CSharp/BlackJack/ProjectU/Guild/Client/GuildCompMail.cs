using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompMail : GuildCompBase, IGuildCompMail, IGuildMail, IGuildMailBase, IGuildCompMailBase, IGuildCompBase
{
	public GuildCompMail(IGuildCompOwner _1)
		: base(_1)
	{
	}
}
