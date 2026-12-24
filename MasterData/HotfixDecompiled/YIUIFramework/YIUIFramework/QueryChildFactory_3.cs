namespace YIUIFramework
{
	public class QueryChildFactory<Key, Query, Reulst, Param, Param1> where Query : QueryBase<Reulst, Param, Param1>, IPoolable
	{
		public static Reulst OnQuery(Key key, Param param, Param1 param1)
		{
			Query val = MultipleTypePool<Key, Query>.Instance.Allocate(key);
			Reulst result = val.OnQuery(param, param1);
			MultipleTypePool<Key, Query>.Instance.Recycle(val, key);
			return result;
		}
	}
}
