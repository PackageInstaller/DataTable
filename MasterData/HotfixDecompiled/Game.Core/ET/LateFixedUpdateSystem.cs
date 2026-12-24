namespace ET
{
	[ObjectSystem]
	[EntitySystem]
	public abstract class LateFixedUpdateSystem<T> : ILateFixedUpdateSystem, ISystemType where T : Entity, ILateFixedUpdate
	{
		public void LateRun(Entity o)
		{
			using (FixedUpdateLate<T>.Marker.Auto())
			{
				LateFixedUpdate((T)o);
			}
		}

		Type ISystemType.Type()
		{
			return typeof(T);
		}

		Type ISystemType.SystemType()
		{
			return typeof(ILateFixedUpdateSystem);
		}

		InstanceQueueIndex ISystemType.GetInstanceQueueIndex()
		{
			return InstanceQueueIndex.LateFixedUpdate;
		}

		protected virtual void LateFixedUpdate(T self)
		{
		}
	}
}
