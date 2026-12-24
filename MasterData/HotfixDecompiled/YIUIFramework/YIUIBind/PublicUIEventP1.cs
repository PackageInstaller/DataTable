namespace YIUIBind
{
	public static class PublicUIEventP1<P1>
	{
		public static readonly YIUIFramework.ObjectPool<UIEventHandleP1<P1>> HandlerPool = new YIUIFramework.ObjectPool<UIEventHandleP1<P1>>(null, (UIEventHandleP1<P1> handler) =>
		{
			handler.Dispose();
		});
	}
}
