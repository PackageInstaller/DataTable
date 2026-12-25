using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildLogDataContainerBase : IGuildLogDataContainerBase
{
	private GuildLogDataSectionBase _0024zf;

	public void _0024xG(GuildLogDataSectionBase p1)
	{
		_0024zf = p1;
	}

	public void _0024TDC(GuildLogInfo p1)
	{
		_0024zf._0024fh(p1);
	}

	public void _0024uDC()
	{
		_0024zf._0024Fh();
	}

	public IEnumerable<GuildLogInfo> _0024UDC()
	{
		return _0024zf.m_guildLogs;
	}
}
