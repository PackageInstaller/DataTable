namespace YIUIFramework
{
	public class HandleChildFactory<Key, Handler, Param> where Handler : HandlerBase<Param>, IPoolable
	{
		public static void Handle(Key key, Param param)
		{
			Handler val = MultipleTypePool<Key, Handler>.Instance.Allocate(key);
			val.Handle(param);
			MultipleTypePool<Key, Handler>.Instance.Recycle(val, key);
		}
	}
}
