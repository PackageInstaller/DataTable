using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildSelfDataSectionBase : DataSectionBase, IGuildSelfDataSectionBase
{
	public abstract GuildDataSectionId _0024ReC();

	public int _0024veC()
	{
		return ClientVersion;
	}

	public virtual void _0024VeC()
	{
		m_clientVersion++;
		m_clientVersion = (ushort)((m_clientVersion == 0) ? 1 : m_clientVersion);
	}

	public virtual bool _0024weC(int p1)
	{
		if (p1 == 0 || ClientVersion != p1)
		{
			return true;
		}
		return false;
	}
}
