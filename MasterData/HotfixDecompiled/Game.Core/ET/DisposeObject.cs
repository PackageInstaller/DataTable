namespace ET
{
	public abstract class DisposeObject : Object, IDisposable, ISupportInitialize
	{
		public virtual void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(222))
			{
				WrappersManagerImpl.GetPatch(222).__Gen_Wrap_4(this);
			}
		}

		public virtual void BeginInit()
		{
			if (WrappersManagerImpl.IsPatched(470))
			{
				WrappersManagerImpl.GetPatch(470).__Gen_Wrap_4(this);
			}
		}

		public virtual void EndInit()
		{
			if (WrappersManagerImpl.IsPatched(471))
			{
				WrappersManagerImpl.GetPatch(471).__Gen_Wrap_4(this);
			}
		}
	}
}
