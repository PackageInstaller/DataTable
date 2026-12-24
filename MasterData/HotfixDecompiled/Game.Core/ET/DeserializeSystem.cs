namespace ET
{
	[ObjectSystem]
	[EntitySystem]
	public abstract class DeserializeSystem<T> : IDeserializeSystem, ISystemType where T : Entity, IDeserialize
	{
		void IDeserializeSystem.Run(Entity o)
		{
			Deserialize((T)o);
		}

		Type ISystemType.SystemType()
		{
			return typeof(IDeserializeSystem);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.None;
		}

		Type ISystemType.Type()
		{
			return typeof(T);
		}

		protected abstract void Deserialize(T self);
	}
}
