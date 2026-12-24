namespace YIUIBind
{
	public static class PublicUITaskEventP1<P1>
	{
		public static readonly YIUIFramework.ObjectPool<UITaskEventHandleP1<P1>> HandlerPool = new YIUIFramework.ObjectPool<UITaskEventHandleP1<P1>>(null, (UITaskEventHandleP1<P1> handler) =>
		{
			handler.Dispose();
		});
	}
}
