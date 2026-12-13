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

	public void _0024Kcb(ushort _1, ushort _1)
	{
		m_dbVersion = _1;
		m_dbVersion = (ushort)((m_dbVersion == 0) ? 1 : m_dbVersion);
		m_clientVersion = _1;
		m_clientVersion = (ushort)((m_clientVersion == 0) ? 1 : m_clientVersion);
		m_dbCommitedVersion = m_dbVersion;
	}

	public virtual void _0024uGd(bool _1 = true)
	{
		m_dbVersion++;
		m_dbVersion = (ushort)((m_dbVersion == 0) ? 1 : m_dbVersion);
		if (_1)
		{
			m_clientVersion++;
			m_clientVersion = (ushort)((m_clientVersion == 0) ? 1 : m_clientVersion);
		}
	}

	public static ushort _0024lcb(ushort _1)
	{
		if (_1 != ushort.MaxValue)
		{
			return (ushort)(_1 + 1);
		}
		return 1;
	}

	public virtual void _0024UGd()
	{
		m_dbCommitedVersion = m_dbVersion;
	}

	public void _0024Lcb(ushort _1)
	{
		m_clientCommitedVersion = _1;
	}

	public bool _0024mcb()
	{
		return true;
	}

	public void _0024Mcb()
	{
		m_clientCommitedVersion = m_clientVersion;
	}

	public virtual object _0024vGd()
	{
		return null;
	}

	public virtual List<object> _0024VGd()
	{
		return null;
	}

	public virtual void ClearInitedData()
	{
	}

	public bool _0024ncb()
	{
		return m_dbCommitedVersion != m_dbVersion;
	}
}
