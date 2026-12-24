namespace YIUIFramework
{
	public abstract class HandlerBase<Param> : IHandler<Param>, IPoolable
	{
		public bool IsRecycled { get; set; }

		public abstract void Handle(Param param);

		public virtual void OnRecycled()
		{
		}
	}
}
