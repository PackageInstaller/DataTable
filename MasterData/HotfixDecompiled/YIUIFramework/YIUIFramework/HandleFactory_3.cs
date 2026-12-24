namespace YIUIFramework
{
	public class HandleFactory<Handler, Param, Param1> where Handler : HandlerBase<Param, Param1>, IPoolable, new()
	{
		public static void Handle(Param param, Param1 param1)
		{
			Handler val = TypePool<Handler>.Instance.Allocate();
			val.Handle(param, param1);
			TypePool<Handler>.Instance.Recycle(val);
		}
	}
}
