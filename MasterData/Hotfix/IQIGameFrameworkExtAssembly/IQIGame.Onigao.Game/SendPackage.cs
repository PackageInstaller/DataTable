using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class SendPackage : BasePacket, IConcurrentReusableClass
{
	private PackageHeader m_header = new PackageHeader();

	[ClassPoolCheckIgnore]
	private SOutputStream m_outputStream = new SOutputStream();

	private int m_cacheCount;

	internal int CacheCount
	{
		get
		{
			return m_cacheCount;
		}
		set
		{
			m_cacheCount = value;
			if (m_cacheCount == 0 && !m_active)
			{
				ConcurrentClassPool<SendPackage>.Put(this);
			}
		}
	}

	public override bool Active
	{
		get
		{
			return m_active;
		}
		set
		{
			m_active = value;
			if (m_cacheCount == 0 && !m_active)
			{
				ConcurrentClassPool<SendPackage>.Put(this);
			}
		}
	}

	public PackageHeader Header => m_header;

	public SOutputStream OutputStream => m_outputStream;

	public void StartWrite()
	{
		m_outputStream.WriterIndex(m_header.HeaderSize);
	}

	public void FinishWrite()
	{
		m_header.Length = m_outputStream.Size;
		m_outputStream.SetInt(0, m_header.Length);
		m_outputStream.SetInt(4, m_header.Messagid);
		m_outputStream.SetInt(8, m_header.Order);
	}

	public void Dispose()
	{
		m_cacheCount = 0;
		m_active = false;
		m_header = null;
		if (m_outputStream != null)
		{
			m_outputStream.Dispose();
			m_outputStream = null;
		}
	}

	public void OnReset()
	{
		m_cacheCount = 0;
		m_active = false;
		m_header.Clear();
		m_outputStream.Clear();
	}
}
