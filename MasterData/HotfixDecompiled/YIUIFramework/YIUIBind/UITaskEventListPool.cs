namespace YIUIBind
{
	public static class UITaskEventListPool
	{
		public static readonly YIUIFramework.ObjectPool<List<ETTask>> HandlerPool = new YIUIFramework.ObjectPool<List<ETTask>>(null, (List<ETTask> handler) =>
		{
			handler.Clear();
		});
	}
}
