namespace ET
{
	[EntitySystem]
	[ObjectSystem]
	public abstract class AwakeSystem<T, A, B> : IAwakeSystem<A, B>, ISystemType where T : Entity, IAwake<A, B>
	{
		Type ISystemType.Type()
		{
			return typeof(T);
		}

		Type ISystemType.SystemType()
		{
			return typeof(IAwakeSystem<A, B>);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.None;
		}

		void IAwakeSystem<A, B>.Run(Entity o, A a, B b)
		{
			using (Awake<T>.Marker.Auto())
			{
				Awake((T)o, a, b);
			}
		}

		protected abstract void Awake(T self, A a, B b);
	}
}
