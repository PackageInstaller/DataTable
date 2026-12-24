namespace ET
{
	[EntitySystem]
	[ObjectSystem]
	public abstract class AwakeSystem<T, A, B, C> : IAwakeSystem<A, B, C>, ISystemType where T : Entity, IAwake<A, B, C>
	{
		Type ISystemType.Type()
		{
			return typeof(T);
		}

		Type ISystemType.SystemType()
		{
			return typeof(IAwakeSystem<A, B, C>);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.None;
		}

		void IAwakeSystem<A, B, C>.Run(Entity o, A a, B b, C c)
		{
			using (Awake<T>.Marker.Auto())
			{
				Awake((T)o, a, b, c);
			}
		}

		protected abstract void Awake(T self, A a, B b, C c);
	}
}
