namespace ET
{
	[EntitySystem]
	[ObjectSystem]
	public abstract class AwakeSystem<T> : IAwakeSystem, ISystemType where T : Entity, IAwake
	{
		Type ISystemType.Type()
		{
			return typeof(T);
		}

		Type ISystemType.SystemType()
		{
			return typeof(IAwakeSystem);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.None;
		}

		void IAwakeSystem.Run(Entity o)
		{
			using (Awake<T>.Marker.Auto())
			{
				Awake((T)o);
			}
		}

		protected abstract void Awake(T self);
	}
}
