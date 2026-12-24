namespace YIUIFramework
{
	public abstract class QueryBase<Reulst, Param, Param1> : IQuery<Reulst, Param, Param1>, IPoolable
	{
		public bool IsRecycled { get; set; }

		public abstract Reulst OnQuery(Param param, Param1 param1);

		public virtual void OnRecycled()
		{
		}
	}
}
