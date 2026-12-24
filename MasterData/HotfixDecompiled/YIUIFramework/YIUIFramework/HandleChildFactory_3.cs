namespace YIUIFramework
{
	public class HandleChildFactory<Key, Handler, Param, Param1> where Handler : HandlerBase<Param, Param1>, IPoolable
	{
		public static void Handle(Key key, Param param, Param1 param1)
		{
			Handler val = MultipleTypePool<Key, Handler>.Instance.Allocate(key);
			val.Handle(param, param1);
			MultipleTypePool<Key, Handler>.Instance.Recycle(val, key);
		}
	}
}
