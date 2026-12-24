namespace YIUIFramework
{
	public class HandleChildFactory<Key, Handler> where Handler : HandlerBase, IPoolable
	{
		public static void Handle(Key key)
		{
			Handler val = MultipleTypePool<Key, Handler>.Instance.Allocate(key);
			val.Handle();
			MultipleTypePool<Key, Handler>.Instance.Recycle(val, key);
		}
	}
}
