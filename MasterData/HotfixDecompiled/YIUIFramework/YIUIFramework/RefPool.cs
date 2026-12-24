namespace YIUIFramework
{
	public static class RefPool
	{
		private sealed class RefCollection
		{
			private readonly Queue<IRefPool> m_Refs;

			private readonly Type m_RefType;

			public Type RefType
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(2353))
					{
						return WrappersManagerImpl.GetPatch(2353).__Gen_Wrap_237(this);
					}
					return m_RefType;
				}
			}

			public RefCollection(Type refType)
			{
				m_Refs = new Queue<IRefPool>();
				m_RefType = refType;
			}

			public T Get<T>() where T : class, IRefPool, new()
			{
				if (typeof(T) != m_RefType)
				{
					throw new Exception("类型无效");
				}
				lock (m_Refs)
				{
					if (m_Refs.Count > 0)
					{
						return (T)m_Refs.Dequeue();
					}
				}
				return new T();
			}

			public IRefPool Get()
			{
				if (WrappersManagerImpl.IsPatched(2347))
				{
					return WrappersManagerImpl.GetPatch(2347).__Gen_Wrap_417(this);
				}
				lock (m_Refs)
				{
					if (m_Refs.Count > 0)
					{
						return m_Refs.Dequeue();
					}
				}
				return (IRefPool)Activator.CreateInstance(m_RefType);
			}

			public bool Put(IRefPool iRef)
			{
				if (WrappersManagerImpl.IsPatched(1570))
				{
					return WrappersManagerImpl.GetPatch(1570).__Gen_Wrap_226(this, iRef);
				}
				iRef.Recycle();
				lock (m_Refs)
				{
					if (!m_Refs.Contains(iRef))
					{
						m_Refs.Enqueue(iRef);
						return true;
					}
				}
				return false;
			}

			public void Add<T>(int count) where T : class, IRefPool, new()
			{
				if (typeof(T) != m_RefType)
				{
					throw new Exception("类型无效。");
				}
				lock (m_Refs)
				{
					while (count-- > 0)
					{
						m_Refs.Enqueue(new T());
					}
				}
			}

			public void Add(int count)
			{
				if (WrappersManagerImpl.IsPatched(2349))
				{
					WrappersManagerImpl.GetPatch(2349).__Gen_Wrap_18(this, count);
					return;
				}
				lock (m_Refs)
				{
					while (count-- > 0)
					{
						m_Refs.Enqueue((IRefPool)Activator.CreateInstance(m_RefType));
					}
				}
			}

			public void Remove(int count)
			{
				if (WrappersManagerImpl.IsPatched(2351))
				{
					WrappersManagerImpl.GetPatch(2351).__Gen_Wrap_18(this, count);
					return;
				}
				lock (m_Refs)
				{
					if (count > m_Refs.Count)
					{
						count = m_Refs.Count;
					}
					while (count-- > 0)
					{
						m_Refs.Dequeue();
					}
				}
			}

			public void RemoveAll()
			{
				if (WrappersManagerImpl.IsPatched(2345))
				{
					WrappersManagerImpl.GetPatch(2345).__Gen_Wrap_11(this);
					return;
				}
				lock (m_Refs)
				{
					m_Refs.Clear();
				}
			}
		}

		private static readonly Dictionary<Type, RefCollection> s_RefCollections = new Dictionary<Type, RefCollection>();

		public static int Count
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2343))
				{
					return WrappersManagerImpl.GetPatch(2343).__Gen_Wrap_104();
				}
				lock (s_RefCollections)
				{
					return s_RefCollections.Count;
				}
			}
		}

		public static void ClearAll()
		{
			if (WrappersManagerImpl.IsPatched(2344))
			{
				WrappersManagerImpl.GetPatch(2344).__Gen_Wrap_221();
				return;
			}
			lock (s_RefCollections)
			{
				foreach (KeyValuePair<Type, RefCollection> s_RefCollection in s_RefCollections)
				{
					s_RefCollection.Value.RemoveAll();
				}
				s_RefCollections.Clear();
			}
		}

		public static T Get<T>() where T : class, IRefPool, new()
		{
			RefCollection refCollection = GetRefCollection(typeof(T));
			if (refCollection == null)
			{
				return null;
			}
			return refCollection.Get<T>();
		}

		public static IRefPool Get(Type refreceType)
		{
			if (WrappersManagerImpl.IsPatched(2346))
			{
				return WrappersManagerImpl.GetPatch(2346).__Gen_Wrap_417(refreceType);
			}
			return GetRefCollection(refreceType)?.Get();
		}

		public static bool Put(IRefPool iRef)
		{
			if (WrappersManagerImpl.IsPatched(1567))
			{
				return WrappersManagerImpl.GetPatch(1567).__Gen_Wrap_21(iRef);
			}
			if (iRef == null)
			{
				UnityEngine.Debug.LogError("refType == null 无效 请检查");
				return false;
			}
			return GetRefCollection(iRef.GetType())?.Put(iRef) ?? false;
		}

		public static void Add<T>(int count) where T : class, IRefPool, new()
		{
			GetRefCollection(typeof(T))?.Add<T>(count);
		}

		public static void Add(Type refType, int count)
		{
			if (WrappersManagerImpl.IsPatched(2348))
			{
				WrappersManagerImpl.GetPatch(2348).__Gen_Wrap_18(refType, count);
			}
			else
			{
				GetRefCollection(refType)?.Add(count);
			}
		}

		public static void Remove<T>(int count) where T : class, IRefPool, new()
		{
			GetRefCollection(typeof(T), allowNull: true)?.Remove(count);
		}

		public static void Remove(Type refType, int count)
		{
			if (WrappersManagerImpl.IsPatched(2350))
			{
				WrappersManagerImpl.GetPatch(2350).__Gen_Wrap_18(refType, count);
			}
			else
			{
				GetRefCollection(refType, allowNull: true)?.Remove(count);
			}
		}

		public static void RemoveAll<T>() where T : class, IRefPool, new()
		{
			GetRefCollection(typeof(T), allowNull: true)?.RemoveAll();
		}

		public static void RemoveAll(Type refType)
		{
			if (WrappersManagerImpl.IsPatched(2352))
			{
				WrappersManagerImpl.GetPatch(2352).__Gen_Wrap_11(refType);
			}
			else
			{
				GetRefCollection(refType, allowNull: true)?.RemoveAll();
			}
		}

		private static bool InternalCheckRefType(Type refType)
		{
			if (WrappersManagerImpl.IsPatched(1569))
			{
				return WrappersManagerImpl.GetPatch(1569).__Gen_Wrap_21(refType);
			}
			if (refType == null)
			{
				UnityEngine.Debug.LogError("refType == null 无效 请检查");
				return false;
			}
			if (!refType.IsClass || refType.IsAbstract)
			{
				UnityEngine.Debug.LogError("引用类型不是非抽象类类型");
				return false;
			}
			if (!typeof(IRefPool).IsAssignableFrom(refType))
			{
				UnityEngine.Debug.LogError("引用类型'" + refType.FullName + "'无效。");
				return false;
			}
			return true;
		}

		private static RefCollection GetRefCollection(Type refType, bool allowNull = false)
		{
			if (WrappersManagerImpl.IsPatched(1568))
			{
				return WrappersManagerImpl.GetPatch(1568).__Gen_Wrap_286(refType, allowNull);
			}
			if (refType == null)
			{
				UnityEngine.Debug.LogError("refType == null 无效 请检查");
				return null;
			}
			RefCollection value = null;
			lock (s_RefCollections)
			{
				if (!s_RefCollections.TryGetValue(refType, out value))
				{
					if (allowNull)
					{
						return null;
					}
					if (!InternalCheckRefType(refType))
					{
						return null;
					}
					value = new RefCollection(refType);
					s_RefCollections.Add(refType, value);
				}
			}
			return value;
		}
	}
}
