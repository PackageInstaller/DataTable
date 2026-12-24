namespace YIUIFramework
{
	public class HandleFactory<Handler> where Handler : HandlerBase, IPoolable, new()
	{
		public static void Handle()
		{
			Handler val = TypePool<Handler>.Instance.Allocate();
			val.Handle();
			TypePool<Handler>.Instance.Recycle(val);
		}
	}
}
