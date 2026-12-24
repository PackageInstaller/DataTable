internal interface ILogTrackList<T> : IDisposable where T : struct
{
	void Add(ushort item);

	void Add(int item);

	List<T> ToList();

	int GetMemorySize();

	void Clear();
}
