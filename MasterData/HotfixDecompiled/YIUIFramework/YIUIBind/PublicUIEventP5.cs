namespace YIUIBind
{
	public static class PublicUIEventP5<P1, P2, P3, P4, P5>
	{
		public static readonly YIUIFramework.ObjectPool<UIEventHandleP5<P1, P2, P3, P4, P5>> HandlerPool = new YIUIFramework.ObjectPool<UIEventHandleP5<P1, P2, P3, P4, P5>>(null, (UIEventHandleP5<P1, P2, P3, P4, P5> handler) =>
		{
			handler.Dispose();
		});
	}
}
