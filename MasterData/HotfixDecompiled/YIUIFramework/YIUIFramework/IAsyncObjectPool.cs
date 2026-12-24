namespace YIUIFramework
{
	public interface IAsyncObjectPool<T> : IDisposable where T : class
	{
		bool IsDisposed { get; }

		ValueTask<PooledObject<T>> AcquireAsync(CancellationToken cancellationToken = default(CancellationToken));

		Task PrewarmAsync(int targetIdleCount, int maxConcurrency, IAsyncCreationGate creationGate, CancellationToken cancellationToken = default(CancellationToken));
	}
}
