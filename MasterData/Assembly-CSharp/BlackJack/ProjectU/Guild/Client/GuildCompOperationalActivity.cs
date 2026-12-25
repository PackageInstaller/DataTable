using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompOperationalActivity : GuildCompOperationalActivityBase, IGuildCompOperationalActivity, IGuildCompOperationalActivityBase, IGuildCompBase, IGuildOperationalActivityBase, IGuildOperationalActivity
{
	protected IGuildOperationalActivityDataContainer m_dc;

	public GuildCompOperationalActivity(IGuildCompOwner p1, IGuildOperationalActivityDataContainer p2)
		: base(p1, p2)
	{
		m_dc = p2;
	}
}
