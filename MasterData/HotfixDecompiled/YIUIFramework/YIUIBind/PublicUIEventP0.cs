namespace YIUIBind
{
	public static class PublicUIEventP0
	{
		public static readonly YIUIFramework.ObjectPool<UIEventHandleP0> HandlerPool = new YIUIFramework.ObjectPool<UIEventHandleP0>(null, (UIEventHandleP0 handler) =>
		{
			handler.Dispose();
		});
	}
}
