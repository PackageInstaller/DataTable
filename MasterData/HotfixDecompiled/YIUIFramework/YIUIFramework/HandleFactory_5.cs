namespace YIUIFramework
{
	public class HandleFactory<Handler, Param, Param1, Param2, Param3> where Handler : HandlerBase<Param, Param1, Param2, Param3>, IPoolable, new()
	{
		public static void Handle(Param param, Param1 param1, Param2 param2, Param3 param3)
		{
			Handler val = TypePool<Handler>.Instance.Allocate();
			val.Handle(param, param1, param2, param3);
			TypePool<Handler>.Instance.Recycle(val);
		}
	}
}
