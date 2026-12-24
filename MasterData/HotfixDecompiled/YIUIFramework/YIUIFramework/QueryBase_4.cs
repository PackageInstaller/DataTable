namespace YIUIFramework
{
	public abstract class QueryBase<Reulst, Param, Param1, Param2> : IQuery<Reulst, Param, Param1, Param2>, IPoolable
	{
		public bool IsRecycled { get; set; }

		public abstract Reulst OnQuery(Param param, Param1 param1, Param2 param2);

		public virtual void OnRecycled()
		{
		}
	}
}
