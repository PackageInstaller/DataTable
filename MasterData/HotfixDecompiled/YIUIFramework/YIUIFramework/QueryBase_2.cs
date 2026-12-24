namespace YIUIFramework
{
	public abstract class QueryBase<Reulst, Param> : IQuery<Reulst, Param>, IPoolable
	{
		public bool IsRecycled { get; set; }

		public abstract Reulst OnQuery(Param param);

		public virtual void OnRecycled()
		{
		}
	}
}
