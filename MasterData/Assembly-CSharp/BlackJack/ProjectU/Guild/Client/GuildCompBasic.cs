using System;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompBasic : GuildCompBasicBase, IGuildCompBasic, IGuildCompBasicBase, IGuildCompBase, IGuildBasicBase, IGuildBasic
{
	public GuildCompBasic(IGuildCompOwner _1, IGuildBasicDataContainer _1, IGuildContextEnv _1)
		: base(_1, _1, _1)
	{
	}

	public override void OnGuildNameModify(string _1)
	{
		m_dcBase._0024Ayc(_1);
		_0024NWc(DateTime.MinValue);
	}
}
