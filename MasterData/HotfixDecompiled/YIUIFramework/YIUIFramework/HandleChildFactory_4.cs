namespace YIUIFramework
{
	public class HandleChildFactory<Key, Handler, Param, Param1, Param2> where Handler : HandlerBase<Param, Param1, Param2>, IPoolable
	{
		public static void Handle(Key key, Param param, Param1 param1, Param2 param2)
		{
			Handler val = MultipleTypePool<Key, Handler>.Instance.Allocate(key);
			val.Handle(param, param1, param2);
			MultipleTypePool<Key, Handler>.Instance.Recycle(val, key);
		}
	}
}
