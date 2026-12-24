namespace YIUIFramework
{
	public class QueryFactory<Query, Reulst, Param> where Query : QueryBase<Reulst, Param>, IPoolable, new()
	{
		public static Reulst OnQuery(Param param)
		{
			Query val = TypePool<Query>.Instance.Allocate();
			Reulst result = val.OnQuery(param);
			TypePool<Query>.Instance.Recycle(val);
			return result;
		}
	}
}
