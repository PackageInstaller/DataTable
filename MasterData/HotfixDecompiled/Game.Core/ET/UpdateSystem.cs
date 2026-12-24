namespace ET
{
	[EntitySystem]
	[ObjectSystem]
	public abstract class UpdateSystem<T> : IUpdateSystem, ISystemType where T : Entity, IUpdate
	{
		void IUpdateSystem.Run(Entity o)
		{
			using (Update<T>.Marker.Auto())
			{
				Update((T)o);
			}
		}

		Type ISystemType.Type()
		{
			return typeof(T);
		}

		Type ISystemType.SystemType()
		{
			return typeof(IUpdateSystem);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.Update;
		}

		protected abstract void Update(T self);
	}
}
