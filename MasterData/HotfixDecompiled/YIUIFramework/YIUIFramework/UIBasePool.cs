namespace YIUIFramework
{
	public class UIBasePool<T> where T : UIBase, IUIBasePoolable
	{
		private UnityEngine.Pool.ObjectPool<T> pool;

		private Transform _parrent;

		private string _assPath;

		public UIBasePool(Transform parrent, string assPath, bool collectionCheck = true, int defaultCapacity = 1, int maxSize = 100)
		{
			_parrent = parrent;
			_assPath = assPath;
			pool = new UnityEngine.Pool.ObjectPool<T>(OnCreateFunc, OnGet, OnRelease, OnDestroy, collectionCheck, defaultCapacity, maxSize);
		}

		public T Get()
		{
			return pool.Get();
		}

		public void Release(T item)
		{
			pool.Release(item);
		}

		public void ReleaseResetParrent(T item)
		{
			item.OwnerRectTransform.SetParent(_parrent, worldPositionStays: false);
			pool.Release(item);
		}

		public void Destroy()
		{
			pool.Dispose();
		}

		private T OnCreateFunc()
		{
			return YIUIFactory.CreateCommon<T>(YIUILoader.Instance.InstantiateGameObject(_assPath));
		}

		private void OnGet(T item)
		{
			item.OwnerGameObject.SetActive(value: true);
		}

		private void OnRelease(T item)
		{
			item.OnRelease();
			item.OwnerGameObject.SetActive(value: false);
		}

		private void OnDestroy(T item)
		{
			UnityEngine.Object.Destroy(item.OwnerGameObject);
		}
	}
}
