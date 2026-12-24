namespace YIUIFramework
{
	public sealed class YIUIAsyncObjectPoolManager : IDisposable
	{
		private readonly AsyncKeyedObjectPool<UIBase> _pool;

		private readonly HashSet<IManagedPooledCollection> _collections = new HashSet<IManagedPooledCollection>();

		private readonly YIUIAsyncPrewarmScheduler _prewarmScheduler = new YIUIAsyncPrewarmScheduler(1);

		private bool _clearing;

		private bool _disposed;

		public bool IsDisposed
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2093))
				{
					return WrappersManagerImpl.GetPatch(2093).__Gen_Wrap_21(this);
				}
				return _disposed;
			}
		}

		public YIUIAsyncObjectPoolManager(RectTransform idleParent, int maximumRetained = 32)
		{
			if (idleParent == null)
			{
				throw new System.ArgumentNullException("idleParent");
			}
			if (maximumRetained < 0)
			{
				throw new ArgumentOutOfRangeException("maximumRetained");
			}
			YIUIAsyncObjectPoolFactory poolFactory = new YIUIAsyncObjectPoolFactory(idleParent, maximumRetained);
			_pool = new AsyncKeyedObjectPool<UIBase>(poolFactory);
		}

		public YIUIAsyncObjectPoolManager(RectTransform idleParent, int maximumRetained, int backgroundPrewarmConcurrency)
			: this(idleParent, maximumRetained)
		{
			if (backgroundPrewarmConcurrency < 1)
			{
				Log.LogError($"后台预热最大并发数量必须大于 0，当前值：{backgroundPrewarmConcurrency}");
			}
			else
			{
				_prewarmScheduler = new YIUIAsyncPrewarmScheduler(backgroundPrewarmConcurrency);
			}
		}

		public PooledUIElementCollection<T> CreateCollection<T>(UIBase owner) where T : UIBase
		{
			ThrowIfUnavailable();
			if (owner == null || owner.OwnerGameObject == null)
			{
				throw new System.ArgumentNullException("owner");
			}
			PooledUIElementCollection<T> pooledUIElementCollection = new PooledUIElementCollection<T>(AcquireForCollectionAsync<T>, UnregisterCollection, owner);
			_collections.Add(pooledUIElementCollection);
			return pooledUIElementCollection;
		}

		public PooledUIElementCollection<T> CreateCollection<T>(UIBase owner, int maxConcurrentAcquisitions) where T : UIBase
		{
			ThrowIfUnavailable();
			if (owner == null || owner.OwnerGameObject == null)
			{
				throw new System.ArgumentNullException("owner");
			}
			PooledUIElementCollection<T> pooledUIElementCollection = new PooledUIElementCollection<T>(AcquireForCollectionAsync<T>, UnregisterCollection, owner, maxConcurrentAcquisitions);
			_collections.Add(pooledUIElementCollection);
			return pooledUIElementCollection;
		}

		public async ETTask<PooledObject<T>> AcquireAsync<T>(CancellationToken cancellationToken = default(CancellationToken)) where T : UIBase
		{
			ThrowIfUnavailable();
			return await _pool.AcquireAsync<T>(cancellationToken);
		}

		public async ETTask PrewarmAsync<T>(int targetIdleCount, int maxConcurrency, CancellationToken cancellationToken = default(CancellationToken)) where T : UIBase
		{
			ThrowIfUnavailable();
			await _pool.PrewarmAsync<T>(targetIdleCount, maxConcurrency, null, cancellationToken);
		}

		public async ETTask SchedulePrewarmAsync<T>(int targetIdleCount, int priority = 0, CancellationToken cancellationToken = default(CancellationToken)) where T : UIBase
		{
			ThrowIfUnavailable();
			await _pool.PrewarmAsync<T>(targetIdleCount, 1, _prewarmScheduler.GetGate(priority), cancellationToken);
		}

		public bool Remove<T>() where T : UIBase
		{
			ThrowIfUnavailable();
			_clearing = true;
			try
			{
				IManagedPooledCollection[] collectionSnapshot = GetCollectionSnapshot(typeof(T));
				CancelPendingMatches(collectionSnapshot);
				bool result = _pool.Remove<T>();
				ReleaseCollections(collectionSnapshot);
				return result;
			}
			finally
			{
				_clearing = false;
			}
		}

		public void Clear()
		{
			if (WrappersManagerImpl.IsPatched(2842))
			{
				WrappersManagerImpl.GetPatch(2842).__Gen_Wrap_11(this);
				return;
			}
			ThrowIfDisposed();
			if (_clearing)
			{
				return;
			}
			_clearing = true;
			try
			{
				IManagedPooledCollection[] collectionSnapshot = GetCollectionSnapshot();
				CancelPendingMatches(collectionSnapshot);
				_pool.Clear();
				ReleaseCollections(collectionSnapshot);
			}
			finally
			{
				_clearing = false;
			}
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2098))
			{
				WrappersManagerImpl.GetPatch(2098).__Gen_Wrap_11(this);
			}
			else if (!_disposed)
			{
				_disposed = true;
				IManagedPooledCollection[] collectionSnapshot = GetCollectionSnapshot();
				_collections.Clear();
				CancelPendingMatches(collectionSnapshot);
				_pool.Dispose();
				DisposeCollections(collectionSnapshot);
			}
		}

		private ValueTask<PooledObject<T>> AcquireForCollectionAsync<T>(CancellationToken cancellationToken) where T : UIBase
		{
			ThrowIfUnavailable();
			return _pool.AcquireAsync<T>(cancellationToken);
		}

		private void UnregisterCollection(IManagedPooledCollection collection)
		{
			if (WrappersManagerImpl.IsPatched(2845))
			{
				WrappersManagerImpl.GetPatch(2845).__Gen_Wrap_12(this, collection);
			}
			else
			{
				_collections.Remove(collection);
			}
		}

		private IManagedPooledCollection[] GetCollectionSnapshot(Type elementType = null)
		{
			if (WrappersManagerImpl.IsPatched(2099))
			{
				return WrappersManagerImpl.GetPatch(2099).__Gen_Wrap_369(this, elementType);
			}
			if (_collections.Count == 0)
			{
				return Array.Empty<IManagedPooledCollection>();
			}
			if (elementType == null)
			{
				IManagedPooledCollection[] array = new IManagedPooledCollection[_collections.Count];
				_collections.CopyTo(array);
				return array;
			}
			List<IManagedPooledCollection> list = new List<IManagedPooledCollection>();
			foreach (IManagedPooledCollection collection in _collections)
			{
				if (collection.ElementType == elementType)
				{
					list.Add(collection);
				}
			}
			return list.ToArray();
		}

		private static void CancelPendingMatches(IReadOnlyList<IManagedPooledCollection> collections)
		{
			if (WrappersManagerImpl.IsPatched(2100))
			{
				WrappersManagerImpl.GetPatch(2100).__Gen_Wrap_11(collections);
				return;
			}
			for (int i = 0; i < collections.Count; i++)
			{
				collections[i].CancelPendingMatchFromManager();
			}
		}

		private static void ReleaseCollections(IReadOnlyList<IManagedPooledCollection> collections)
		{
			if (WrappersManagerImpl.IsPatched(2844))
			{
				WrappersManagerImpl.GetPatch(2844).__Gen_Wrap_11(collections);
				return;
			}
			for (int i = 0; i < collections.Count; i++)
			{
				collections[i].ReleaseAllFromManager();
			}
		}

		private static void DisposeCollections(IReadOnlyList<IManagedPooledCollection> collections)
		{
			if (WrappersManagerImpl.IsPatched(2101))
			{
				WrappersManagerImpl.GetPatch(2101).__Gen_Wrap_11(collections);
				return;
			}
			for (int i = 0; i < collections.Count; i++)
			{
				collections[i].DisposeFromManager();
			}
		}

		private void ThrowIfUnavailable()
		{
			if (WrappersManagerImpl.IsPatched(2846))
			{
				WrappersManagerImpl.GetPatch(2846).__Gen_Wrap_11(this);
				return;
			}
			ThrowIfDisposed();
			if (!_clearing)
			{
				return;
			}
			throw new InvalidOperationException("异步 UI 对象池正在清理");
		}

		private void ThrowIfDisposed()
		{
			if (WrappersManagerImpl.IsPatched(2843))
			{
				WrappersManagerImpl.GetPatch(2843).__Gen_Wrap_11(this);
			}
			else if (_disposed)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
		}
	}
}
