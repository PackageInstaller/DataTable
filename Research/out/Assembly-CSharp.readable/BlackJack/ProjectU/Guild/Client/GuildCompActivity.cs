using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompActivity : GuildCompActivityBase, IGuildCompActivity, IGuildCompActivityBase, IGuildCompBase, IGuildActivityBase, IGuildActivity
{
	protected IGuildActivityDataContainer m_dc;

	public GuildCompActivity(IGuildCompOwner p1, IGuildActivityDataContainer p2, IGuildEnv p3, IGuildContextEnv p4)
		: base(p1, p2, p3, p4)
	{
		m_dc = p2;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		return true;
	}

	public void OnGuildMemberExpeditionNtf(string p1, ulong p2, int p3, int p4, IEnumerable<int> p5)
	{
		if (!_0024jBC(p1, p2, p3, p4, p5, out var p6))
		{
			DebugUtility._0024WDb("OnGuildMemberExpeditionNtf Failed, errCode={0}", p6);
		}
	}
}
