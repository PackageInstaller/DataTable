using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildSelfDataSectionBase : DataSectionBase, IGuildSelfDataSectionBase
{
	public abstract GuildDataSectionId _0024WdC();

	public int _0024aDC()
	{
		return ClientVersion;
	}

	public virtual void _0024ADC()
	{
		m_clientVersion++;
		m_clientVersion = (ushort)((m_clientVersion == 0) ? 1 : m_clientVersion);
	}

	public virtual bool _0024bDC(int _1)
	{
		if (_1 == 0 || ClientVersion != _1)
		{
			return true;
		}
		return false;
	}
}
