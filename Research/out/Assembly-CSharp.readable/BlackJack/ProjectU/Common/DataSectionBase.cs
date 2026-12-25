using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class DataSectionBase
{
	protected ushort m_dbVersion = 1;

	protected ushort m_clientVersion = 1;

	protected ushort m_dbCommitedVersion = 1;

	protected ushort m_clientCommitedVersion = 1;

	public ushort DbVersion => m_dbVersion;

	public ushort ClientVersion => m_clientVersion;

	public ushort ClientCommitedVersion => m_clientCommitedVersion;

	public void _0024PCb(ushort p1, ushort p2)
	{
		m_dbVersion = p1;
		m_dbVersion = (ushort)((m_dbVersion == 0) ? 1 : m_dbVersion);
		m_clientVersion = p2;
		m_clientVersion = (ushort)((m_clientVersion == 0) ? 1 : m_clientVersion);
		m_dbCommitedVersion = m_dbVersion;
	}

	public virtual void _0024wHd(bool p1 = true)
	{
		m_dbVersion++;
		m_dbVersion = (ushort)((m_dbVersion == 0) ? 1 : m_dbVersion);
		if (p1)
		{
			m_clientVersion++;
			m_clientVersion = (ushort)((m_clientVersion == 0) ? 1 : m_clientVersion);
		}
	}

	public static ushort _0024qCb(ushort p1)
	{
		if (p1 != ushort.MaxValue)
		{
			return (ushort)(p1 + 1);
		}
		return 1;
	}

	public virtual void _0024WHd()
	{
		m_dbCommitedVersion = m_dbVersion;
	}

	public void _0024QCb(ushort p1)
	{
		m_clientCommitedVersion = p1;
	}

	public bool _0024rCb()
	{
		return true;
	}

	public void _0024RCb()
	{
		m_clientCommitedVersion = m_clientVersion;
	}

	public virtual object _0024xHd()
	{
		return null;
	}

	public virtual List<object> _0024XHd()
	{
		return null;
	}

	public virtual void ClearInitedData()
	{
	}

	public bool _0024sCb()
	{
		return m_dbCommitedVersion != m_dbVersion;
	}
}
