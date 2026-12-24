namespace ET
{
	[EntitySystem]
	[ObjectSystem]
	public abstract class PreDisposeSystem<T> : IPreDisposeSystem, ISystemType where T : Entity, IPreDispose
	{
		void IPreDisposeSystem.Run(Entity entity)
		{
			using (Destroy<T>.Marker.Auto())
			{
				PreDispose((T)entity);
			}
		}

		Type ISystemType.Type()
		{
			return typeof(T);
		}

		Type ISystemType.SystemType()
		{
			return typeof(IPreDisposeSystem);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.None;
		}

		protected abstract void PreDispose(T self);
	}
}
