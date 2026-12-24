namespace ET
{
	[ObjectSystem]
	public abstract class AddComponentSystem<T> : IAddComponentSystem, ISystemType where T : Entity, IAddComponent
	{
		void IAddComponentSystem.Run(Entity o, Entity component)
		{
			AddComponent((T)o, component);
		}

		Type ISystemType.SystemType()
		{
			return typeof(IAddComponentSystem);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.None;
		}

		Type ISystemType.Type()
		{
			return typeof(T);
		}

		protected abstract void AddComponent(T self, Entity component);
	}
}
