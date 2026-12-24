namespace YIUIFramework
{
	public abstract class HandlerBase : IHandler, IPoolable
	{
		public bool IsRecycled { get; set; }

		public abstract void Handle();

		public virtual void OnRecycled()
		{
			if (WrappersManagerImpl.IsPatched(1644))
			{
				WrappersManagerImpl.GetPatch(1644).__Gen_Wrap_11(this);
			}
		}
	}
}
