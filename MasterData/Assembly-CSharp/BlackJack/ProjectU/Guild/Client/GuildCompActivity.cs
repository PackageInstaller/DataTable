using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildCompActivity : GuildCompActivityBase, IGuildCompActivity, IGuildCompActivityBase, IGuildCompBase, IGuildActivityBase, IGuildActivity
{
	protected IGuildActivityDataContainer m_dc;

	public GuildCompActivity(IGuildCompOwner _1, IGuildActivityDataContainer _1, IGuildEnv _1, IGuildContextEnv _1)
		: base(_1, _1, _1, _1)
	{
		m_dc = _1;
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

	public void OnGuildMemberExpeditionNtf(string _1, ulong _1, int _1, int _1, IEnumerable<int> _1)
	{
		if (!_0024swc(_1, _1, _1, _1, _1, out var _2))
		{
			DebugUtility._0024Pdb("OnGuildMemberExpeditionNtf Failed, errCode={0}", _2);
		}
	}
}
