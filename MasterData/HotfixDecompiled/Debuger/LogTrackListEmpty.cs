internal class LogTrackListEmpty<T> : ILogTrackList<T>, IDisposable where T : struct
{
	public void Add(int item)
	{
	}

	public void Add(ushort item)
	{
	}

	public List<T> ToList()
	{
		return new List<T>();
	}

	public void Clear()
	{
	}

	public void Dispose()
	{
	}

	public int GetMemorySize()
	{
		return 0;
	}
}
