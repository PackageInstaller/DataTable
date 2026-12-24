namespace YIUIFramework
{
	public class HandleFactory<Handler, Param> where Handler : HandlerBase<Param>, IPoolable, new()
	{
		public static void Handle(Param param)
		{
			Handler val = TypePool<Handler>.Instance.Allocate();
			val.Handle(param);
			TypePool<Handler>.Instance.Recycle(val);
		}
	}
}
