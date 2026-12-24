namespace YIUIFramework
{
	public static class UIBaseTypePool<T> where T : UIBase, IUIBasePoolable
	{
		private static UnityEngine.Pool.ObjectPool<T> pool;

		private static RectTransform _parrent;

		public static void Init(RectTransform parrent, bool collectionCheck = true, int defaultCapacity = 1, int maxSize = 100)
		{
			_parrent = parrent;
			pool = new UnityEngine.Pool.ObjectPool<T>(OnCreateFunc, OnGet, OnRelease, OnDestroy, collectionCheck, defaultCapacity, maxSize);
		}

		public static T Get()
		{
			return pool.Get();
		}

		public static void Release(T item)
		{
			pool.Release(item);
		}

		public static void ReleaseResetParrent(T item)
		{
			item.OwnerRectTransform.SetParent(_parrent, worldPositionStays: false);
			pool.Release(item);
		}

		public static void Dispose()
		{
			pool.Dispose();
		}

		private static T OnCreateFunc()
		{
			return YIUIFactory.Instantiate<T>(_parrent);
		}

		private static void OnGet(T item)
		{
			item.OwnerGameObject.SetActive(value: true);
		}

		private static void OnRelease(T item)
		{
			item.OnRelease();
			item.OwnerGameObject.SetActive(value: false);
		}

		private static void OnDestroy(T item)
		{
			UnityEngine.Object.Destroy(item.OwnerGameObject);
		}
	}
}
