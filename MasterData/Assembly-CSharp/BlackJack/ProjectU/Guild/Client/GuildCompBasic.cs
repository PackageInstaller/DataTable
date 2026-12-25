using System;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompBasic : GuildCompBasicBase, IGuildCompBasic, IGuildCompBasicBase, IGuildCompBase, IGuildBasicBase, IGuildBasic
{
	public GuildCompBasic(IGuildCompOwner p1, IGuildBasicDataContainer p2, IGuildContextEnv p3)
		: base(p1, p2, p3)
	{
	}

	public override void OnGuildNameModify(string p1)
	{
		m_dcBase._0024RdC(p1);
		_0024EcC(DateTime.MinValue);
	}
}
