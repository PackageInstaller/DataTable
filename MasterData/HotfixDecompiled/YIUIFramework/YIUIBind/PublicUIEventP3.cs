namespace YIUIBind
{
	public static class PublicUIEventP3<P1, P2, P3>
	{
		public static readonly YIUIFramework.ObjectPool<UIEventHandleP3<P1, P2, P3>> HandlerPool = new YIUIFramework.ObjectPool<UIEventHandleP3<P1, P2, P3>>(null, (UIEventHandleP3<P1, P2, P3> handler) =>
		{
			handler.Dispose();
		});
	}
}
