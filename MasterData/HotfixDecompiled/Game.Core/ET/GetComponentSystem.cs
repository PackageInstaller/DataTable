namespace ET
{
	[ObjectSystem]
	public abstract class GetComponentSystem<T> : IGetComponentSystem, ISystemType where T : Entity, IGetComponent
	{
		void IGetComponentSystem.Run(Entity o, Entity component)
		{
			GetComponent((T)o, component);
		}

		Type ISystemType.SystemType()
		{
			return typeof(IGetComponentSystem);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.None;
		}

		Type ISystemType.Type()
		{
			return typeof(T);
		}

		protected abstract void GetComponent(T self, Entity component);
	}
}
