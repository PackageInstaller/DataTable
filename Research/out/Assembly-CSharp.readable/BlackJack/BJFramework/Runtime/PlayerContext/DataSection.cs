using System;
using System.Runtime.Serialization;

namespace BlackJack.BJFramework.Runtime.PlayerContext;

[Serializable]
public class DataSection
{
	[NonSerialized]
	protected ushort m_version;

	protected ushort m_persistentVersion;

	public ushort Version => m_version;

	public ushort PersistentVersion => m_persistentVersion;

	public virtual void InitWithPersistentVersion(ushort p1)
	{
		m_persistentVersion = p1;
		m_version = m_persistentVersion;
	}

	public void SetVersion(ushort p1)
	{
		m_version = p1;
	}

	public void SetDirty()
	{
		m_version++;
	}

	public virtual bool NeedFlushPersistent()
	{
		return m_persistentVersion != m_version;
	}

	public virtual void OnFlushed()
	{
		m_persistentVersion = m_version;
	}

	public virtual void ClearPersistentVersion()
	{
		m_persistentVersion = 0;
	}

	[OnDeserialized]
	private void OnDeserialized(StreamingContext p1)
	{
		InitWithPersistentVersion(m_persistentVersion);
	}
}
