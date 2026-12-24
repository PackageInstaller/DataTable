namespace ET
{
	[ObjectSystem]
	[EntitySystem]
	public abstract class AwakeSystem<T, A, B, C, D> : IAwakeSystem<A, B, C, D>, ISystemType where T : Entity, IAwake<A, B, C, D>
	{
		Type ISystemType.Type()
		{
			return typeof(T);
		}

		Type ISystemType.SystemType()
		{
			return typeof(IAwakeSystem<A, B, C, D>);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.None;
		}

		void IAwakeSystem<A, B, C, D>.Run(Entity o, A a, B b, C c, D d)
		{
			using (Awake<T>.Marker.Auto())
			{
				Awake((T)o, a, b, c, d);
			}
		}

		protected abstract void Awake(T self, A a, B b, C c, D d);
	}
}
