namespace YIUIFramework
{
	public class QueryFactory<Query, Reulst, Param, Param1> where Query : QueryBase<Reulst, Param, Param1>, IPoolable, new()
	{
		public static Reulst OnQuery(Param param, Param1 param1)
		{
			Query val = TypePool<Query>.Instance.Allocate();
			Reulst result = val.OnQuery(param, param1);
			TypePool<Query>.Instance.Recycle(val);
			return result;
		}
	}
}
