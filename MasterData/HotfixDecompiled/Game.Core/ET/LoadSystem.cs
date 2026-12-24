namespace ET
{
	[ObjectSystem]
	public abstract class LoadSystem<T> : ILoadSystem, ISystemType where T : Entity, ILoad
	{
		void ILoadSystem.Run(Entity o)
		{
			Load((T)o);
		}

		Type ISystemType.Type()
		{
			return typeof(T);
		}

		Type ISystemType.SystemType()
		{
			return typeof(ILoadSystem);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.Load;
		}

		protected abstract void Load(T self);
	}
}
