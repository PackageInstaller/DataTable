using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompMembers : GuildCompMembersBase, IGuildCompMembers, IGuildCompMembersBase, IGuildCompBase, IGuildMembersBase, IGuildMembers
{
	public GuildCompMembers(IGuildCompOwner p1, IGuildMembersDataContainer p2)
		: base(p1, p2)
	{
	}
}
