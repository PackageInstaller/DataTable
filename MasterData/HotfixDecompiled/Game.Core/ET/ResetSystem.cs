namespace ET
{
	[ObjectSystem]
	[EntitySystem]
	public abstract class ResetSystem<T> : IResetSystem, ISystemType where T : Entity, IReset
	{
		public void Run(object o)
		{
			Reset((T)o);
		}

		public Type Type()
		{
			return typeof(T);
		}

		public Type SystemType()
		{
			return typeof(IResetSystem);
		}

		public InstanceQueueIndex GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.Reset;
		}

		protected abstract void Reset(T self);
	}
}
