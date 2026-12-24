namespace YIUIBind
{
	public static class PublicUITaskEventP5<P1, P2, P3, P4, P5>
	{
		public static readonly YIUIFramework.ObjectPool<UITaskEventHandleP5<P1, P2, P3, P4, P5>> HandlerPool = new YIUIFramework.ObjectPool<UITaskEventHandleP5<P1, P2, P3, P4, P5>>(null, (UITaskEventHandleP5<P1, P2, P3, P4, P5> handler) =>
		{
			handler.Dispose();
		});
	}
}
