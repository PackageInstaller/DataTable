namespace YIUIFramework
{
	public class QueryChildFactory<Key, Query, Reulst> where Query : QueryBase<Reulst>, IPoolable
	{
		public static Reulst OnQuery(Key key)
		{
			Query val = MultipleTypePool<Key, Query>.Instance.Allocate(key);
			Reulst result = val.OnQuery();
			MultipleTypePool<Key, Query>.Instance.Recycle(val, key);
			return result;
		}
	}
}
