namespace YIUIFramework
{
	public readonly struct PooledObject<T> : IDisposable where T : class
	{
		private readonly PoolEntry<T> _entry;

		private readonly long _rentalId;

		public T Instance { get; }

		internal PooledObject(PoolEntry<T> entry, long rentalId)
		{
			_entry = entry;
			_rentalId = rentalId;
			Instance = entry.Instance;
		}

		public void Release()
		{
			_entry?.Release(_rentalId);
		}

		public void Dispose()
		{
			Release();
		}
	}
}
