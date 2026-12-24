namespace YIUIBind
{
	public static class PublicUITaskEventP2<P1, P2>
	{
		public static readonly YIUIFramework.ObjectPool<UITaskEventHandleP2<P1, P2>> HandlerPool = new YIUIFramework.ObjectPool<UITaskEventHandleP2<P1, P2>>(null, (UITaskEventHandleP2<P1, P2> handler) =>
		{
			handler.Dispose();
		});
	}
}
