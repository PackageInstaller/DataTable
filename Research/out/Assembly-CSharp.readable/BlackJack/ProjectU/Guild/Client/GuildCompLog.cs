using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompLog : GuildCompLogBase, IGuildCompLog, IGuildCompLogBase, IGuildCompBase, IGuildLogBase, IGuildLog
{
	public GuildCompLog(IGuildCompOwner p1, IGuildLogDataContainer p2)
		: base(p1, p2)
	{
	}
}
