using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompSummary : GuildCompSummaryBase, IGuildCompSummary, IGuildCompSummaryBase, IGuildCompBase, IGuildSummaryBase, IGuildSummary
{
	public GuildCompSummary(IGuildCompOwner p1)
		: base(p1)
	{
	}
}
