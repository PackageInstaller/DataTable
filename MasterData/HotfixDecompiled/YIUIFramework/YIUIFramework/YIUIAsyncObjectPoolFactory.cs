namespace YIUIFramework
{
	internal sealed class YIUIAsyncObjectPoolFactory : IAsyncObjectPoolFactory<UIBase>
	{
		private readonly RectTransform _idleParent;

		private readonly int _maximumRetained;

		public YIUIAsyncObjectPoolFactory(RectTransform idleParent, int maximumRetained)
		{
			_idleParent = idleParent;
			_maximumRetained = maximumRetained;
		}

		IAsyncObjectPool<T> IAsyncObjectPoolFactory<UIBase>.Create<T>()
		{
			return new AsyncObjectPool<T>(new YIUIAsyncPooledObjectLifecycle<T>(_idleParent), _maximumRetained);
		}
	}
}
