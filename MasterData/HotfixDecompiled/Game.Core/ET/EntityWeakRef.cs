namespace ET
{
	public struct EntityWeakRef<T> where T : Entity
	{
		private long instanceId;

		private readonly WeakReference<T> weakRef;

		private T UnWrap
		{
			get
			{
				if (instanceId == 0L)
				{
					return null;
				}
				if (!weakRef.TryGetTarget(out var target))
				{
					instanceId = 0L;
					return null;
				}
				if (target.InstanceId != instanceId)
				{
					instanceId = 0L;
					return null;
				}
				return target;
			}
		}

		private EntityWeakRef(T t)
		{
			if (t == null)
			{
				instanceId = 0L;
				weakRef = null;
			}
			else
			{
				instanceId = t.InstanceId;
				weakRef = new WeakReference<T>(t);
			}
		}

		public static implicit operator EntityWeakRef<T>(T t)
		{
			return new EntityWeakRef<T>(t);
		}

		public static implicit operator T(EntityWeakRef<T> v)
		{
			return v.UnWrap;
		}
	}
}
