namespace ET
{
	[ObjectSystem]
	[EntitySystem]
	public abstract class LateUpdateSystem<T> : ILateUpdateSystem, ISystemType where T : Entity, ILateUpdate
	{
		void ILateUpdateSystem.Run(Entity o)
		{
			using (LateUpdate<T>.Marker.Auto())
			{
				LateUpdate((T)o);
			}
		}

		Type ISystemType.Type()
		{
			return typeof(T);
		}

		Type ISystemType.SystemType()
		{
			return typeof(ILateUpdateSystem);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.LateUpdate;
		}

		protected abstract void LateUpdate(T self);
	}
}
