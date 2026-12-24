namespace YIUIFramework
{
	public abstract class HandlerBase<Param, Param1> : IHandler<Param, Param1>, IPoolable
	{
		public bool IsRecycled { get; set; }

		public abstract void Handle(Param param, Param1 param1);

		public virtual void OnRecycled()
		{
		}
	}
}
