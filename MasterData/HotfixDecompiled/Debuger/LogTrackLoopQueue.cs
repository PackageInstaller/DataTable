public class LogTrackLoopQueue : IDisposable
{
	private bool m_disposed;

	private int m_size;

	private Queue<LogTrackFrame> m_queue;

	public LogTrackLoopQueue(int size)
	{
		m_size = size;
		m_queue = new Queue<LogTrackFrame>(size);
	}

	public void Dispose()
	{
		if (m_disposed)
		{
			return;
		}
		foreach (LogTrackFrame item in m_queue)
		{
			item.args_internal.Dispose();
			item.items_internal.Dispose();
		}
		m_disposed = true;
	}

	public LogTrackFrame GetNext()
	{
		if (m_size > 0 && m_queue.Count >= m_size)
		{
			LogTrackFrame logTrackFrame = m_queue.Dequeue();
			m_queue.Enqueue(logTrackFrame);
			return logTrackFrame;
		}
		LogTrackFrame logTrackFrame2 = new LogTrackFrame();
		m_queue.Enqueue(logTrackFrame2);
		return logTrackFrame2;
	}

	public List<LogTrackFrame> ToList()
	{
		return m_queue.ToList();
	}

	public int GetMemorySize()
	{
		int num = 0;
		foreach (LogTrackFrame item in m_queue)
		{
			num += item.items_internal.GetMemorySize();
			num += item.args_internal.GetMemorySize();
		}
		return num;
	}
}
