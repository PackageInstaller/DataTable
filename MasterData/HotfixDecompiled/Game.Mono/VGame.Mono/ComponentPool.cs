namespace VGame.Mono
{
	public class ComponentPool<T> where T : UnityEngine.Component, IComponentPoolable
	{
		[PoolManualRelease("由 ComponentPool 统一 Get/Release 维护")]
		private UnityEngine.Pool.ObjectPool<T> pool;

		private string _resPath;

		private Transform _parrent;

		public ComponentPool(string textPath, Transform parrent, int defaultCout = 10, int maxCount = 10000)
		{
			_resPath = textPath;
			_parrent = parrent;
			pool = new UnityEngine.Pool.ObjectPool<T>(OnCreateFunc, OnGet, OnRelease, OnDestroy, (byte)(0) != 0, defaultCout, maxCount);
		}

		public T Get()
		{
			return pool.Get();
		}

		public void Release(T item)
		{
			if ((UnityEngine.Object)(item))
			{
				pool.Release(item);
			}
		}

		public void ReleaseResetParrent(T item)
		{
			if ((UnityEngine.Object)(item))
			{
				((Transform)(((UnityEngine.Component)(item)).transform)).SetParent((Transform)(_parrent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				pool.Release(item);
			}
		}

		public void Destroy()
		{
			pool.Dispose();
		}

		private T OnCreateFunc()
		{
			GameObject gameObject = GameObjectPoolHelper.GetObjectFromPool((string)(_resPath), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0));
			if (!(UnityEngine.Object)(gameObject))
			{
				GameObject gameObject2 = AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(_resPath));
				if (!(UnityEngine.Object)(gameObject2))
				{
					Log.Debug((string)("加载资源失败:" + _resPath));
					return null;
				}
				gameObject = UnityEngine.Object.Instantiate((GameObject)(gameObject2), (Transform)(_parrent), (((byte)(0))) != 0);
				if (!(UnityEngine.Object)(gameObject))
				{
					Log.Debug((string)("实例化失败:" + _resPath));
					return null;
				}
			}
			else
			{
				((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(_parrent), (((byte)(0))) != 0);
			}
			return gameObject.GetComponent<T>();
		}

		private void OnGet(T item)
		{
			if ((UnityEngine.Object)(item))
			{
				((IComponentPoolable)(item)).OnGet();
			}
		}

		private void OnRelease(T item)
		{
			if ((UnityEngine.Object)(item))
			{
				((IComponentPoolable)(item)).OnRelease();
			}
		}

		private void OnDestroy(T item)
		{
			if ((UnityEngine.Object)(item))
			{
				UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(item)).gameObject));
			}
		}
	}
}
