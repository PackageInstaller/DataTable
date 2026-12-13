using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildLogDataContainerBase : IGuildLogDataContainerBase
{
	private GuildLogDataSectionBase _0024zf;

	public void _0024xG(GuildLogDataSectionBase _1)
	{
		_0024zf = _1;
	}

	public void _0024YCC(GuildLogInfo _1)
	{
		_0024zf._0024fh(_1);
	}

	public void _0024zCC()
	{
		_0024zf._0024Fh();
	}

	public IEnumerable<GuildLogInfo> _0024ZCC()
	{
		return _0024zf.m_guildLogs;
	}
}
