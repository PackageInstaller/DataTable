namespace YIUIBind
{
	public static class PublicUITaskEventP4<P1, P2, P3, P4>
	{
		public static readonly YIUIFramework.ObjectPool<UITaskEventHandleP4<P1, P2, P3, P4>> HandlerPool = new YIUIFramework.ObjectPool<UITaskEventHandleP4<P1, P2, P3, P4>>(null, (UITaskEventHandleP4<P1, P2, P3, P4> handler) =>
		{
			handler.Dispose();
		});
	}
}
