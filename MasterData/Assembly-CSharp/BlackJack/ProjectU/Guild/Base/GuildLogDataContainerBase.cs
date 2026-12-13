using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildLogDataContainerBase : IGuildLogDataContainerBase
{
	private GuildLogDataSectionBase _0024zf;

	public void _0024WG(GuildLogDataSectionBase _1)
	{
		_0024zf = _1;
	}

	public void _0024CYc(GuildLogInfo _1)
	{
		_0024zf._0024Eh(_1);
	}

	public void _0024dYc()
	{
		_0024zf._0024fh();
	}

	public IEnumerable<GuildLogInfo> _0024DYc()
	{
		return _0024zf.m_guildLogs;
	}
}
