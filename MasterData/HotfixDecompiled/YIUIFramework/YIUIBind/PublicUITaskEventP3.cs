namespace YIUIBind
{
	public static class PublicUITaskEventP3<P1, P2, P3>
	{
		public static readonly YIUIFramework.ObjectPool<UITaskEventHandleP3<P1, P2, P3>> HandlerPool = new YIUIFramework.ObjectPool<UITaskEventHandleP3<P1, P2, P3>>(null, (UITaskEventHandleP3<P1, P2, P3> handler) =>
		{
			handler.Dispose();
		});
	}
}
