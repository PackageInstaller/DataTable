namespace YIUIFramework
{
	public class QueryChildFactory<Key, Query, Reulst, Param> where Query : QueryBase<Reulst, Param>, IPoolable
	{
		public static Reulst OnQuery(Key key, Param param)
		{
			Query val = MultipleTypePool<Key, Query>.Instance.Allocate(key);
			if (val == null)
			{
				return default;
			}
			Reulst result = val.OnQuery(param);
			MultipleTypePool<Key, Query>.Instance.Recycle(val, key);
			return result;
		}
	}
}
