namespace YIUIFramework
{
	public sealed class AsyncKeyedObjectPool<TBase> : IDisposable where TBase : class
	{
		private interface IPoolPartition
		{
			CancellationToken LifetimeToken { get; }

			void Invalidate();

			void DisposePool();
		}

		private sealed class PoolPartition<T> : IPoolPartition where T : class, TBase
		{
			private readonly CancellationTokenSource _lifetimeCancellationSource = new CancellationTokenSource();

			private bool _invalidated;

			internal IAsyncObjectPool<T> Pool { get; }

			public CancellationToken LifetimeToken { get; }

			internal PoolPartition(IAsyncObjectPool<T> pool)
			{
				Pool = pool;
				LifetimeToken = _lifetimeCancellationSource.Token;
			}

			public void Invalidate()
			{
				if (!_invalidated)
				{
					_invalidated = true;
					_lifetimeCancellationSource.Cancel();
					_lifetimeCancellationSource.Dispose();
				}
			}

			public void DisposePool()
			{
				Pool.Dispose();
			}
		}

		private readonly Dictionary<Type, IPoolPartition> _pools = new Dictionary<Type, IPoolPartition>();

		private readonly IAsyncObjectPoolFactory<TBase> _poolFactory;

		private bool _disposed;

		public AsyncKeyedObjectPool(IAsyncObjectPoolFactory<TBase> poolFactory)
		{
			_poolFactory = poolFactory ?? throw new System.ArgumentNullException("poolFactory");
		}

		public ValueTask<PooledObject<T>> AcquireAsync<T>(CancellationToken cancellationToken = default(CancellationToken)) where T : class, TBase
		{
			ThrowIfDisposed();
			cancellationToken.ThrowIfCancellationRequested();
			PoolPartition<T> orCreatePartition = GetOrCreatePartition<T>();
			return AcquireFromPartitionAsync(orCreatePartition, cancellationToken);
		}

		public Task PrewarmAsync<T>(int targetIdleCount, int maxConcurrency, IAsyncCreationGate creationGate, CancellationToken cancellationToken = default(CancellationToken)) where T : class, TBase
		{
			ThrowIfDisposed();
			return GetOrCreatePartition<T>().Pool.PrewarmAsync(targetIdleCount, maxConcurrency, creationGate, cancellationToken);
		}

		public bool Remove<T>() where T : class, TBase
		{
			ThrowIfDisposed();
			if (!_pools.Remove(typeof(T), out var value))
			{
				return false;
			}
			value.Invalidate();
			value.DisposePool();
			return true;
		}

		public void Clear()
		{
			ThrowIfDisposed();
			ClearCore();
		}

		public void Dispose()
		{
			if (!_disposed)
			{
				_disposed = true;
				ClearCore();
			}
		}

		private async ValueTask<PooledObject<T>> AcquireFromPartitionAsync<T>(PoolPartition<T> partition, CancellationToken callerCancellationToken) where T : class, TBase
		{
			using CancellationTokenSource linkedCancellationSource = CancellationTokenSource.CreateLinkedTokenSource(callerCancellationToken, partition.LifetimeToken);
			CancellationToken operationCancellationToken = linkedCancellationSource.Token;
			PooledObject<T> result = await partition.Pool.AcquireAsync(operationCancellationToken);
			if (!operationCancellationToken.IsCancellationRequested && IsCurrentPartition(partition))
			{
				return result;
			}
			result.Release();
			throw new OperationCanceledException(GetCancellationToken(callerCancellationToken, operationCancellationToken));
		}

		private PoolPartition<T> GetOrCreatePartition<T>() where T : class, TBase
		{
			Type typeFromHandle = typeof(T);
			if (_pools.TryGetValue(typeFromHandle, out var value))
			{
				return (PoolPartition<T>)value;
			}
			PoolPartition<T> poolPartition = new PoolPartition<T>(_poolFactory.Create<T>());
			_pools.Add(typeFromHandle, poolPartition);
			return poolPartition;
		}

		private bool IsCurrentPartition<T>(PoolPartition<T> partition) where T : class, TBase
		{
			if (!_disposed && _pools.TryGetValue(typeof(T), out var value))
			{
				return value == partition;
			}
			return false;
		}

		private void ClearCore()
		{
			IPoolPartition[] array = DetachPartitions();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Invalidate();
			}
			for (int j = 0; j < array.Length; j++)
			{
				array[j].DisposePool();
			}
		}

		private IPoolPartition[] DetachPartitions()
		{
			if (_pools.Count == 0)
			{
				return Array.Empty<IPoolPartition>();
			}
			IPoolPartition[] array = new IPoolPartition[_pools.Count];
			_pools.Values.CopyTo(array, 0);
			_pools.Clear();
			return array;
		}

		private static CancellationToken GetCancellationToken(CancellationToken callerCancellationToken, CancellationToken operationCancellationToken)
		{
			if (!callerCancellationToken.IsCancellationRequested)
			{
				return operationCancellationToken;
			}
			return callerCancellationToken;
		}

		private void ThrowIfDisposed()
		{
			if (_disposed)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
		}
	}
}
