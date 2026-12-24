namespace ET
{
	public struct EntityRef<T> where T : Entity
	{
		private readonly long instanceId;

		private T entity;

		private T UnWrap
		{
			get
			{
				if (entity == null)
				{
					return null;
				}
				if (entity.InstanceId != instanceId)
				{
					entity = null;
				}
				return entity;
			}
		}

		private EntityRef(T t)
		{
			if (t == null)
			{
				instanceId = 0L;
				entity = null;
			}
			else
			{
				instanceId = t.InstanceId;
				entity = t;
			}
		}

		public static implicit operator EntityRef<T>(T t)
		{
			return new EntityRef<T>(t);
		}

		public static implicit operator T(EntityRef<T> v)
		{
			return v.UnWrap;
		}
	}
}
