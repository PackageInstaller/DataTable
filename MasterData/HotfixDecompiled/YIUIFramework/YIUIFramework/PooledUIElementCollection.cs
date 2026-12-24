namespace YIUIFramework
{
	public sealed class PooledUIElementCollection<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IDisposable, IManagedPooledCollection where T : UIBase
	{
		private readonly Func<CancellationToken, ValueTask<PooledObject<T>>> _acquireAsync;

		private readonly List<PooledObject<T>> _items = new List<PooledObject<T>>();

		private readonly YIUIAsyncMatchState _matchState = new YIUIAsyncMatchState();

		private Action<IManagedPooledCollection> _unregister;

		private UIBase _owner;

		private bool _disposed;

		public int Count
		{
			get
			{
				ThrowIfDisposed();
				return _items.Count;
			}
		}

		public int MaxConcurrentAcquisitions { get; } = 1;

		public T this[int index]
		{
			get
			{
				ThrowIfDisposed();
				return _items[index].Instance;
			}
		}

		Type IManagedPooledCollection.ElementType => typeof(T);

		internal PooledUIElementCollection(Func<CancellationToken, ValueTask<PooledObject<T>>> acquireAsync, Action<IManagedPooledCollection> unregister, UIBase owner)
		{
			_acquireAsync = acquireAsync;
			_unregister = unregister;
			_owner = owner;
			_owner.RegisterDestroyCallback(Dispose);
		}

		internal PooledUIElementCollection(Func<CancellationToken, ValueTask<PooledObject<T>>> acquireAsync, Action<IManagedPooledCollection> unregister, UIBase owner, int maxConcurrentAcquisitions)
			: this(acquireAsync, unregister, owner)
		{
			if (maxConcurrentAcquisitions < 1)
			{
				Log.LogError($"最大并发获取数量必须大于 0，当前值：{maxConcurrentAcquisitions}");
			}
			else
			{
				MaxConcurrentAcquisitions = maxConcurrentAcquisitions;
			}
		}

		public void Clear()
		{
			ThrowIfDisposed();
			_matchState.CancelCurrent();
			ReleaseAll();
		}

		public void Dispose()
		{
			DisposeCore(unregister: true);
		}

		public IEnumerator<T> GetEnumerator()
		{
			ThrowIfDisposed();
			for (int i = 0; i < _items.Count; i++)
			{
				yield return _items[i].Instance;
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		internal AsyncMatchRequest BeginMatch(CancellationToken cancellationToken)
		{
			ThrowIfDisposed();
			return _matchState.Begin(cancellationToken);
		}

		internal ValueTask<PooledObject<T>> AcquireAsync(CancellationToken cancellationToken)
		{
			ThrowIfDisposed();
			return _acquireAsync(cancellationToken);
		}

		internal void Commit(List<PooledObject<T>> additions, int targetCount)
		{
			ThrowIfDisposed();
			List<PooledObject<T>> list = null;
			if (_items.Count > targetCount)
			{
				int count = _items.Count - targetCount;
				list = _items.GetRange(targetCount, count);
				_items.RemoveRange(targetCount, count);
			}
			if (additions.Count > 0)
			{
				_items.AddRange(additions);
				additions.Clear();
			}
			if (list != null)
			{
				ReleaseItems(list);
			}
		}

		void IManagedPooledCollection.CancelPendingMatchFromManager()
		{
			if (!_disposed)
			{
				_matchState.CancelCurrent();
			}
		}

		void IManagedPooledCollection.ReleaseAllFromManager()
		{
			if (!_disposed)
			{
				ReleaseAll();
			}
		}

		void IManagedPooledCollection.DisposeFromManager()
		{
			DisposeCore(unregister: false);
		}

		private void DisposeCore(bool unregister)
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
			UIBase owner = _owner;
			_owner = null;
			owner?.UnregisterDestroyCallback(Dispose);
			Action<IManagedPooledCollection> unregister2 = _unregister;
			_unregister = null;
			try
			{
				_matchState.Dispose();
				ReleaseAll();
			}
			finally
			{
				if (unregister)
				{
					unregister2?.Invoke(this);
				}
			}
		}

		private void ReleaseAll()
		{
			if (_items.Count != 0)
			{
				PooledObject<T>[] items = _items.ToArray();
				_items.Clear();
				ReleaseItems(items);
			}
		}

		private static void ReleaseItems(IReadOnlyList<PooledObject<T>> items)
		{
			for (int i = 0; i < items.Count; i++)
			{
				items[i].Release();
			}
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
