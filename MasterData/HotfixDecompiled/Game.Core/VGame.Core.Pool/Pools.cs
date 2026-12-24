namespace VGame.Core.Pool
{
	public class Pools : Singleton<Pools>
	{
		private readonly Dictionary<Type, IObjectPool> m_Pools = new Dictionary<Type, IObjectPool>();

		public T Fetch<T>() where T : class
		{
			return (T)GetPool(typeof(T)).Fetch();
		}

		public object Fetch(Type type)
		{
			if (WrappersManagerImpl.IsPatched(77))
			{
				return WrappersManagerImpl.GetPatch(77).__Gen_Wrap_42(this, type);
			}
			return GetPool(type).Fetch();
		}

		public void Recycle<T>(T obj) where T : class
		{
			GetPool(obj.GetType()).Recycle(obj);
		}

		public void Recycle(object obj)
		{
			if (WrappersManagerImpl.IsPatched(79))
			{
				WrappersManagerImpl.GetPatch(79).__Gen_Wrap_23(this, obj);
			}
			else
			{
				GetPool(obj.GetType()).Recycle(obj);
			}
		}

		private IObjectPool GetPool(Type type)
		{
			if (WrappersManagerImpl.IsPatched(78))
			{
				return WrappersManagerImpl.GetPatch(78).__Gen_Wrap_41(this, type);
			}
			lock (m_Pools)
			{
				if (!m_Pools.TryGetValue(type, out var value))
				{
					value = (IObjectPool)Activator.CreateInstance(typeof(ObjectPool<>).MakeGenericType(type), new object[2]);
					m_Pools[type] = value;
				}
				return value;
			}
		}
	}
}
