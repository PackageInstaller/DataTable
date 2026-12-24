namespace YIUIBind
{
	public static class PublicUIEventP2<P1, P2>
	{
		public static readonly YIUIFramework.ObjectPool<UIEventHandleP2<P1, P2>> HandlerPool = new YIUIFramework.ObjectPool<UIEventHandleP2<P1, P2>>(null, (UIEventHandleP2<P1, P2> handler) =>
		{
			handler.Dispose();
		});
	}
}
