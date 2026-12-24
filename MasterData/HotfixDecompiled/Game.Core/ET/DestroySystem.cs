namespace ET
{
	[EntitySystem]
	[ObjectSystem]
	public abstract class DestroySystem<T> : IDestroySystem, ISystemType where T : Entity, IDestroy
	{
		public void BeforeRun(Entity o)
		{
			using (Destroy<T>.Marker.Auto())
			{
				BeforeDestroy((T)o);
			}
		}

		void IDestroySystem.Run(Entity o)
		{
			using (Destroy<T>.Marker.Auto())
			{
				Destroy((T)o);
			}
		}

		Type ISystemType.SystemType()
		{
			return typeof(IDestroySystem);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.None;
		}

		Type ISystemType.Type()
		{
			return typeof(T);
		}

		protected virtual void BeforeDestroy(T self)
		{
		}

		protected abstract void Destroy(T self);
	}
}
