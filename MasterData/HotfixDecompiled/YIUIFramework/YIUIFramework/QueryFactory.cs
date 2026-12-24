namespace YIUIFramework
{
	public class QueryFactory<Query, Reulst> where Query : QueryBase<Reulst>, IPoolable, new()
	{
		public static Reulst OnQuery()
		{
			Query val = TypePool<Query>.Instance.Allocate();
			Reulst result = val.OnQuery();
			TypePool<Query>.Instance.Recycle(val);
			return result;
		}
	}
}
