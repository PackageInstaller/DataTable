namespace YIUIFramework
{
	public abstract class HandlerBase<Param, Param1, Param2> : IHandler<Param, Param1, Param2>, IPoolable
	{
		public bool IsRecycled { get; set; }

		public abstract void Handle(Param param, Param1 param1, Param2 param2);

		public virtual void OnRecycled()
		{
		}
	}
}
