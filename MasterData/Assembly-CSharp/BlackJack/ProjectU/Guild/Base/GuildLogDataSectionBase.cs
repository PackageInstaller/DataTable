using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildLogDataSectionBase : GuildSelfDataSectionBase
{
	public readonly Queue<GuildLogInfo> m_guildLogs = new Queue<GuildLogInfo>();

	public override GuildDataSectionId _0024Azc()
	{
		return GuildDataSectionId.LogDS;
	}

	public override void ClearInitedData()
	{
		m_guildLogs.Clear();
	}

	public void _0024Eh(GuildLogInfo _1)
	{
		m_guildLogs.Enqueue(_1);
		_0024scd();
	}

	public void _0024fh()
	{
		m_guildLogs.Dequeue();
		_0024scd();
	}
}
