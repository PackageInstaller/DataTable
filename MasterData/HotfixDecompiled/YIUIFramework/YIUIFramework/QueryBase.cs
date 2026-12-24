namespace YIUIFramework
{
	public abstract class QueryBase<Reulst> : IQuery<Reulst>, IPoolable
	{
		public bool IsRecycled { get; set; }

		public abstract Reulst OnQuery();

		public virtual void OnRecycled()
		{
		}
	}
}
