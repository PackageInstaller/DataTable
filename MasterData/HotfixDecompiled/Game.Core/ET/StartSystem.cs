namespace ET
{
	[EntitySystem]
	[ObjectSystem]
	public abstract class StartSystem<T> : IStartSystem, ISystemType where T : Entity, IStart
	{
		public void Run(object o)
		{
			Start((T)o);
		}

		public Type Type()
		{
			return typeof(T);
		}

		public Type SystemType()
		{
			return typeof(IStartSystem);
		}

		public InstanceQueueIndex GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.Start;
		}

		protected abstract void Start(T self);
	}
}
