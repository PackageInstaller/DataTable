namespace ET
{
	[EntitySystem]
	[ObjectSystem]
	public abstract class FixedUpdateSystem<T> : IFixedUpdateSystem, ISystemType where T : Entity, IFixedUpdate
	{
		void IFixedUpdateSystem.Run(Entity o)
		{
			using (FixedUpdate<T>.Marker.Auto())
			{
				FixedUpdate((T)o);
			}
		}

		Type ISystemType.Type()
		{
			return typeof(T);
		}

		Type ISystemType.SystemType()
		{
			return typeof(IFixedUpdateSystem);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.FixedUpdate;
		}

		protected abstract void FixedUpdate(T self);
	}
}
