namespace YIUIFramework
{
	public sealed class YIUIAsyncPooledObjectLifecycle<T> : IAsyncPooledObjectLifecycle<T> where T : UIBase
	{
		private readonly RectTransform _idleParent;

		public YIUIAsyncPooledObjectLifecycle(RectTransform idleParent)
		{
			_idleParent = idleParent;
		}

		public async ValueTask<T> CreateAsync()
		{
			T val = await YIUIFactory.InstantiateAsync<T>(_idleParent);
			val.OwnerGameObject.SetActive(value: false);
			return val;
		}

		public void OnAcquire(T instance)
		{
			instance.OwnerGameObject.SetActive(value: true);
		}

		public bool OnRelease(T instance)
		{
			if (!IsValid(instance))
			{
				return false;
			}
			if (instance is IUIBasePoolable iUIBasePoolable)
			{
				iUIBasePoolable.OnRelease();
			}
			if (!IsValid(instance))
			{
				return false;
			}
			instance.OwnerGameObject.SetActive(value: false);
			if (_idleParent != null)
			{
				instance.OwnerRectTransform.SetParent(_idleParent, worldPositionStays: false);
			}
			return IsValid(instance);
		}

		public void Destroy(T instance)
		{
			if (instance != null && instance.OwnerGameObject != null)
			{
				UnityEngine.Object.Destroy(instance.OwnerGameObject);
			}
		}

		private static bool IsValid(T instance)
		{
			if (instance != null && instance.OwnerGameObject != null)
			{
				return instance.OwnerRectTransform != null;
			}
			return false;
		}
	}
}
