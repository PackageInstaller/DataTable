namespace ET
{
	[ObjectSystem]
	[EntitySystem]
	public abstract class AwakeSystem<T, A> : IAwakeSystem<A>, ISystemType where T : Entity, IAwake<A>
	{
		Type ISystemType.Type()
		{
			return typeof(T);
		}

		Type ISystemType.SystemType()
		{
			return typeof(IAwakeSystem<A>);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.None;
		}

		void IAwakeSystem<A>.Run(Entity o, A a)
		{
			using (Awake<T>.Marker.Auto())
			{
				Awake((T)o, a);
			}
		}

		protected abstract void Awake(T self, A a);
	}
}
