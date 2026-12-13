using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompOperationalActivity : GuildCompOperationalActivityBase, IGuildCompOperationalActivity, IGuildCompOperationalActivityBase, IGuildCompBase, IGuildOperationalActivityBase, IGuildOperationalActivity
{
	protected IGuildOperationalActivityDataContainer m_dc;

	public GuildCompOperationalActivity(IGuildCompOwner _1, IGuildOperationalActivityDataContainer _1)
		: base(_1, _1)
	{
		m_dc = _1;
	}
}
