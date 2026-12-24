namespace YIUIFramework
{
	public sealed class AsyncObjectPool<T> : IAsyncObjectPool<T>, IDisposable where T : class
	{
		private readonly IAsyncPooledObjectLifecycle<T> _lifecycle;

		private readonly int _maximumRetained;

		private readonly Stack<PoolEntry<T>> _idle = new Stack<PoolEntry<T>>();

		private readonly CancellationTokenSource _lifetimeCancellationSource = new CancellationTokenSource();

		private bool _disposed;

		private long _nextRentalId;

		public bool IsDisposed => _disposed;

		public AsyncObjectPool(IAsyncPooledObjectLifecycle<T> lifecycle, int maximumRetained = 32)
		{
			_lifecycle = lifecycle ?? throw new System.ArgumentNullException("lifecycle");
			if (maximumRetained < 0)
			{
				throw new ArgumentOutOfRangeException("maximumRetained", maximumRetained, "最大保留数量禁止为负值");
			}
			_maximumRetained = maximumRetained;
		}

		public ValueTask<PooledObject<T>> AcquireAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			ThrowIfDisposed();
			cancellationToken.ThrowIfCancellationRequested();
			if (_idle.Count > 0)
			{
				return new ValueTask<PooledObject<T>>(Rent(_idle.Pop(), cancellationToken, cancellationToken));
			}
			CancellationTokenSource linkedCancellationSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _lifetimeCancellationSource.Token);
			return new ValueTask<PooledObject<T>>(CreateRequestAsync(linkedCancellationSource, cancellationToken));
		}

		public async Task PrewarmAsync(int targetIdleCount, int maxConcurrency, IAsyncCreationGate creationGate, CancellationToken cancellationToken = default(CancellationToken))
		{
			ThrowIfDisposed();
			if (maxConcurrency < 1)
			{
				Log.LogError($"预热最大并发数量必须大于 0，当前值：{maxConcurrency}");
				maxConcurrency = 1;
			}
			int targetCount = Math.Min(targetIdleCount, _maximumRetained);
			int remaining = targetCount - _idle.Count;
			if (remaining <= 0)
			{
				return;
			}
			CancellationToken operationCancellationToken;
			int creatingCount;
			using (CancellationTokenSource linkedCancellationSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _lifetimeCancellationSource.Token))
			{
				operationCancellationToken = linkedCancellationSource.Token;
				creatingCount = 0;
				Task[] array = new Task[Math.Min(maxConcurrency, remaining)];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = RunWorkerAsync();
				}
				await Task.WhenAll(array);
			}
			bool CanCreate()
			{
				if (remaining > 0 && !operationCancellationToken.IsCancellationRequested)
				{
					return _idle.Count + creatingCount < targetCount;
				}
				return false;
			}
			async Task RunWorkerAsync()
			{
				while (CanCreate())
				{
					IDisposable disposable = null;
					if (creationGate != null)
					{
						try
						{
							disposable = await creationGate.EnterAsync(operationCancellationToken);
						}
						catch (OperationCanceledException)
						{
							break;
						}
					}
					using (disposable)
					{
						if (!CanCreate())
						{
							break;
						}
						remaining--;
						creatingCount++;
						try
						{
							T instance = await _lifecycle.CreateAsync();
							RetainOrDestroyCreated(instance);
						}
						finally
						{
							creatingCount--;
						}
					}
				}
			}
		}

		public void Dispose()
		{
			if (!_disposed)
			{
				_disposed = true;
				_lifetimeCancellationSource.Cancel();
				_lifetimeCancellationSource.Dispose();
				while (_idle.Count > 0)
				{
					DestroyEntry(_idle.Pop());
				}
			}
		}

		internal void Return(PoolEntry<T> entry, long rentalId)
		{
			if (entry.TryReturn(rentalId))
			{
				bool flag;
				try
				{
					flag = _lifecycle.OnRelease(entry.Instance);
				}
				catch
				{
					DestroyEntry(entry);
					throw;
				}
				if (_disposed || !flag || _idle.Count >= _maximumRetained)
				{
					DestroyEntry(entry);
				}
				else
				{
					_idle.Push(entry);
				}
			}
		}

		private async Task<PooledObject<T>> CreateRequestAsync(CancellationTokenSource linkedCancellationSource, CancellationToken callerCancellationToken)
		{
			using (linkedCancellationSource)
			{
				CancellationToken operationCancellationToken = linkedCancellationSource.Token;
				Task<T> creationTask = _lifecycle.CreateAsync().AsTask();
				TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
				using (operationCancellationToken.Register((object state) =>
				{
					((TaskCompletionSource<bool>)state).TrySetResult(result: true);
				}, taskCompletionSource))
				{
					if (await Task.WhenAny(creationTask, taskCompletionSource.Task) == creationTask)
					{
						T instance = await creationTask;
						if (operationCancellationToken.IsCancellationRequested)
						{
							RetainOrDestroyCreated(instance);
							throw new OperationCanceledException(GetCancellationToken(callerCancellationToken, operationCancellationToken));
						}
						return Rent(new PoolEntry<T>(this, instance), operationCancellationToken, callerCancellationToken);
					}
				}
				ObserveAbandonedCreationAsync(creationTask);
				throw new OperationCanceledException(GetCancellationToken(callerCancellationToken, operationCancellationToken));
			}
		}

		private async Task ObserveAbandonedCreationAsync(Task<T> creationTask)
		{
			try
			{
				RetainOrDestroyCreated(await creationTask);
			}
			catch (Exception exception)
			{
				Log.LogError(exception, "池化对象创建失败，类型：" + typeof(T).FullName);
			}
		}

		private PooledObject<T> Rent(PoolEntry<T> entry, CancellationToken operationCancellationToken, CancellationToken callerCancellationToken)
		{
			long nextRentalId = GetNextRentalId();
			entry.Rent(nextRentalId);
			try
			{
				_lifecycle.OnAcquire(entry.Instance);
			}
			catch
			{
				DestroyEntry(entry);
				throw;
			}
			if (operationCancellationToken.IsCancellationRequested)
			{
				Return(entry, nextRentalId);
				throw new OperationCanceledException(GetCancellationToken(callerCancellationToken, operationCancellationToken));
			}
			if (_disposed)
			{
				Return(entry, nextRentalId);
				throw new ObjectDisposedException(GetType().FullName);
			}
			return new PooledObject<T>(entry, nextRentalId);
		}

		private void RetainOrDestroyCreated(T instance)
		{
			if (!_disposed && _idle.Count < _maximumRetained)
			{
				_idle.Push(new PoolEntry<T>(this, instance));
			}
			else
			{
				_lifecycle.Destroy(instance);
			}
		}

		private void DestroyEntry(PoolEntry<T> entry)
		{
			T instance = entry.Instance;
			entry.Remove();
			_lifecycle.Destroy(instance);
		}

		private static CancellationToken GetCancellationToken(CancellationToken callerCancellationToken, CancellationToken operationCancellationToken)
		{
			if (!callerCancellationToken.IsCancellationRequested)
			{
				return operationCancellationToken;
			}
			return callerCancellationToken;
		}

		private long GetNextRentalId()
		{
			_nextRentalId++;
			if (_nextRentalId == 0L)
			{
				_nextRentalId++;
			}
			return _nextRentalId;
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
