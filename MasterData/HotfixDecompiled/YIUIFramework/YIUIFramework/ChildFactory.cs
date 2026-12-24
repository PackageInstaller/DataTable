namespace YIUIFramework
{
	public class ChildFactory<Key, Parent> where Parent : class, IPoolable
	{
		public static Parent Create(Key key)
		{
			return MultipleTypePool<Key, Parent>.Instance.Allocate(key);
		}

		public static void Recycle(Parent pawn, Key key)
		{
			MultipleTypePool<Key, Parent>.Instance.Recycle(pawn, key);
		}
	}
}
