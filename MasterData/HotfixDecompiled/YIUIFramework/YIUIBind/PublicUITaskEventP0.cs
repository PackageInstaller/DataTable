namespace YIUIBind
{
	public static class PublicUITaskEventP0
	{
		public static readonly YIUIFramework.ObjectPool<UITaskEventHandleP0> HandlerPool = new YIUIFramework.ObjectPool<UITaskEventHandleP0>(null, (UITaskEventHandleP0 handler) =>
		{
			handler.Dispose();
		});
	}
}
