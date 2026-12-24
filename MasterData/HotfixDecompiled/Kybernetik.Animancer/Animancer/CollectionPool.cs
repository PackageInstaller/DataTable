namespace Animancer
{
	public abstract class CollectionPool<TItem, TCollection> : ObjectPool<TCollection> where TCollection : class, ICollection<TItem>
	{
		public override TCollection Acquire()
		{
			return base.Acquire();
		}

		public override void Release(TCollection collection)
		{
			collection.Clear();
			base.Release(collection);
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void AssertEmpty(TCollection collection)
		{
		}
	}
}
