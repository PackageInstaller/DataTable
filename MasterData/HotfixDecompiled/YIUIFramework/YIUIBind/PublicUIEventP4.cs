namespace YIUIBind
{
	public static class PublicUIEventP4<P1, P2, P3, P4>
	{
		public static readonly YIUIFramework.ObjectPool<UIEventHandleP4<P1, P2, P3, P4>> HandlerPool = new YIUIFramework.ObjectPool<UIEventHandleP4<P1, P2, P3, P4>>(null, (UIEventHandleP4<P1, P2, P3, P4> handler) =>
		{
			handler.Dispose();
		});
	}
}
