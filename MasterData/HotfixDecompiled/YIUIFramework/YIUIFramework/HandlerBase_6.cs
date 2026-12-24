namespace YIUIFramework
{
	public abstract class HandlerBase<Param, Param1, Param2, Param3, Param4> : IHandler<Param, Param1, Param2, Param3, Param4>, IPoolable
	{
		public bool IsRecycled { get; set; }

		public virtual void Handle(Param param, Param1 param1, Param2 param2, Param3 param3, Param4 param4)
		{
		}

		public virtual void OnRecycled()
		{
		}
	}
}
