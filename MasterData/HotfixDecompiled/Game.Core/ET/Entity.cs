namespace ET
{
	public class Entity : DisposeObject
	{
		private EntityStatus status;

		protected Entity parent;

		protected Entity domain;

		private Dictionary<long, Entity> children;

		private Dictionary<Type, Entity> components;

		public long InstanceId { get; protected set; }

		private bool IsFromPool
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(179))
				{
					return WrappersManagerImpl.GetPatch(179).__Gen_Wrap_22(this);
				}
				return (status & EntityStatus.IsFromPool) == EntityStatus.IsFromPool;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(180))
				{
					WrappersManagerImpl.GetPatch(180).__Gen_Wrap_91(this, value);
				}
				else if (value)
				{
					status |= EntityStatus.IsFromPool;
				}
				else
				{
					status &= ~EntityStatus.IsFromPool;
				}
			}
		}

		protected bool IsRegister
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(181))
				{
					return WrappersManagerImpl.GetPatch(181).__Gen_Wrap_22(this);
				}
				return (status & EntityStatus.IsRegister) == EntityStatus.IsRegister;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(182))
				{
					WrappersManagerImpl.GetPatch(182).__Gen_Wrap_91(this, value);
				}
				else if (IsRegister != value)
				{
					if (value)
					{
						status |= EntityStatus.IsRegister;
					}
					else
					{
						status &= ~EntityStatus.IsRegister;
					}
					Singleton<EventSystem>.Instance.RegisterSystem(this, value);
				}
			}
		}

		protected virtual string ViewName
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(188))
				{
					return WrappersManagerImpl.GetPatch(188).__Gen_Wrap_7(this);
				}
				return GetType().Name;
			}
		}

		private bool IsComponent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(189))
				{
					return WrappersManagerImpl.GetPatch(189).__Gen_Wrap_22(this);
				}
				return (status & EntityStatus.IsComponent) == EntityStatus.IsComponent;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(190))
				{
					WrappersManagerImpl.GetPatch(190).__Gen_Wrap_91(this, value);
				}
				else if (value)
				{
					status |= EntityStatus.IsComponent;
				}
				else
				{
					status &= ~EntityStatus.IsComponent;
				}
			}
		}

		protected bool IsCreated
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(191))
				{
					return WrappersManagerImpl.GetPatch(191).__Gen_Wrap_22(this);
				}
				return (status & EntityStatus.IsCreated) == EntityStatus.IsCreated;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(192))
				{
					WrappersManagerImpl.GetPatch(192).__Gen_Wrap_91(this, value);
				}
				else if (value)
				{
					status |= EntityStatus.IsCreated;
				}
				else
				{
					status &= ~EntityStatus.IsCreated;
				}
			}
		}

		public bool IsDisposed
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(193))
				{
					return WrappersManagerImpl.GetPatch(193).__Gen_Wrap_22(this);
				}
				return InstanceId == 0;
			}
		}

		public Entity Parent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(194))
				{
					return WrappersManagerImpl.GetPatch(194).__Gen_Wrap_94(this);
				}
				return parent;
			}
			private set
			{
				if (WrappersManagerImpl.IsPatched(195))
				{
					WrappersManagerImpl.GetPatch(195).__Gen_Wrap_23(this, value);
					return;
				}
				if (value == null)
				{
					throw new Exception("cant set parent null: " + GetType().Name);
				}
				if (value == this)
				{
					throw new Exception("cant set parent self: " + GetType().Name);
				}
				if (value.Domain == null)
				{
					throw new Exception("cant set parent because parent domain is null: " + GetType().Name + " " + value.GetType().Name);
				}
				if (parent != null)
				{
					if (parent == value)
					{
						Log.Error("重复设置了Parent: " + GetType().Name + " parent: " + parent.GetType().Name);
						return;
					}
					parent.RemoveFromChildren(this);
				}
				parent = value;
				IsComponent = false;
				parent.Children.Add(Id, this);
				Domain = parent.domain;
			}
		}

		private Entity ComponentParent
		{
			set
			{
				if (WrappersManagerImpl.IsPatched(208))
				{
					WrappersManagerImpl.GetPatch(208).__Gen_Wrap_23(this, value);
					return;
				}
				if (value == null)
				{
					throw new Exception("cant set parent null: " + GetType().Name);
				}
				if (value == this)
				{
					throw new Exception("cant set parent self: " + GetType().Name);
				}
				if (value.Domain == null)
				{
					throw new Exception("cant set parent because parent domain is null: " + GetType().Name + " " + value.GetType().Name);
				}
				if (parent != null)
				{
					if (parent == value)
					{
						Log.Error("重复设置了Parent: " + GetType().Name + " parent: " + parent.GetType().Name);
						return;
					}
					parent.RemoveFromComponents(this);
				}
				parent = value;
				IsComponent = true;
				parent.Components.Add(GetType(), this);
				Domain = parent.domain;
			}
		}

		public long Id { get; set; }

		public Entity Domain
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(196))
				{
					return WrappersManagerImpl.GetPatch(196).__Gen_Wrap_94(this);
				}
				return domain;
			}
			private set
			{
				if (WrappersManagerImpl.IsPatched(200))
				{
					WrappersManagerImpl.GetPatch(200).__Gen_Wrap_23(this, value);
					return;
				}
				if (value == null)
				{
					throw new Exception("domain cant set null: " + GetType().Name);
				}
				if (domain == value)
				{
					return;
				}
				Entity entity = domain;
				domain = value;
				if (entity == null)
				{
					InstanceId = Singleton<IdGenerater>.Instance.GenerateInstanceId();
					IsRegister = true;
				}
				if (children != null)
				{
					foreach (Entity value2 in children.Values)
					{
						value2.Domain = domain;
					}
				}
				if (components != null)
				{
					foreach (Entity value3 in components.Values)
					{
						value3.Domain = domain;
					}
				}
				if (!IsCreated)
				{
					IsCreated = true;
					Singleton<EventSystem>.Instance.Deserialize(this);
				}
			}
		}

		public Scene RootScene
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(211))
				{
					return WrappersManagerImpl.GetPatch(211).__Gen_Wrap_100(this);
				}
				if (!(Domain is Scene scene))
				{
					return null;
				}
				if (scene.SceneType == SceneType.Client)
				{
					return scene;
				}
				return scene.Parent?.Parent as Scene;
			}
		}

		public Dictionary<long, Entity> Children
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(199))
				{
					return WrappersManagerImpl.GetPatch(199).__Gen_Wrap_95(this);
				}
				if (children == null)
				{
					children = Singleton<Pools>.Instance.Fetch<Dictionary<long, Entity>>();
				}
				return children;
			}
		}

		public Dictionary<Type, Entity> Components
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(210))
				{
					return WrappersManagerImpl.GetPatch(210).__Gen_Wrap_99(this);
				}
				if (components == null)
				{
					components = Singleton<Pools>.Instance.Fetch<Dictionary<Type, Entity>>();
				}
				return components;
			}
		}

		protected Entity()
		{
		}

		[Conditional("UNITY_EDITOR")]
		protected static void NotifyEditorHierarchyChanged()
		{
			if (WrappersManagerImpl.IsPatched(187))
			{
				WrappersManagerImpl.GetPatch(187).__Gen_Wrap_28();
			}
		}

		public T GetParent<T>() where T : Entity
		{
			return Parent as T;
		}

		public T GetParentOfType<T>() where T : Entity
		{
			for (Entity entity = Parent; entity != null; entity = entity.Parent)
			{
				if (entity is T result)
				{
					return result;
				}
			}
			return null;
		}

		private void RemoveFromChildren(Entity entity)
		{
			if (WrappersManagerImpl.IsPatched(197))
			{
				WrappersManagerImpl.GetPatch(197).__Gen_Wrap_23(this, entity);
			}
			else if (children != null)
			{
				children.Remove(entity.Id);
				if (children.Count == 0)
				{
					Singleton<Pools>.Instance.Recycle(children);
					children = null;
				}
			}
		}

		public sealed override void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(214))
			{
				WrappersManagerImpl.GetPatch(214).__Gen_Wrap_4(this);
			}
			else if (!IsDisposed)
			{
				DisposeInternal();
				DetachAllChildrenRecursively();
				base.Dispose();
			}
		}

		private void DisposeInternal()
		{
			if (WrappersManagerImpl.IsPatched(215))
			{
				WrappersManagerImpl.GetPatch(215).__Gen_Wrap_4(this);
				return;
			}
			if (this is IPreDispose)
			{
				Singleton<EventSystem>.Instance.PreDispose(this);
			}
			IsRegister = false;
			InstanceId = 0L;
			if (children != null)
			{
				foreach (Entity value in children.Values)
				{
					value.DisposeInternal();
				}
			}
			if (components != null)
			{
				foreach (Entity value2 in components.Values)
				{
					value2.DisposeInternal();
				}
			}
			if (this is IDestroy)
			{
				Singleton<EventSystem>.Instance.Destroy(this);
			}
		}

		private void DetachAllChildrenRecursively()
		{
			if (WrappersManagerImpl.IsPatched(218))
			{
				WrappersManagerImpl.GetPatch(218).__Gen_Wrap_4(this);
				return;
			}
			if (children != null)
			{
				foreach (Entity value in children.Values)
				{
					value.DetachAllChildrenRecursively();
				}
			}
			if (components != null)
			{
				foreach (Entity value2 in components.Values)
				{
					value2.DetachAllChildrenRecursively();
				}
			}
			if (children != null)
			{
				children.Clear();
				Singleton<Pools>.Instance.Recycle(children);
				children = null;
			}
			if (components != null)
			{
				components.Clear();
				Singleton<Pools>.Instance.Recycle(components);
				components = null;
			}
			domain = null;
			if (parent != null && !parent.IsDisposed)
			{
				if (IsComponent)
				{
					parent.RemoveComponent(this);
				}
				else
				{
					parent.RemoveFromChildren(this);
				}
			}
			parent = null;
			if (IsFromPool)
			{
				Singleton<Pools>.Instance.Recycle(this);
			}
			status = EntityStatus.None;
		}

		private void RemoveFromComponents(Entity component)
		{
			if (WrappersManagerImpl.IsPatched(209))
			{
				WrappersManagerImpl.GetPatch(209).__Gen_Wrap_23(this, component);
			}
			else if (components != null)
			{
				components.Remove(component.GetType());
				if (components.Count == 0)
				{
					Singleton<Pools>.Instance.Recycle(components);
					components = null;
				}
			}
		}

		public K GetChild<K>(long id) where K : Entity
		{
			if (children == null)
			{
				return null;
			}
			children.TryGetValue(id, out var value);
			return value as K;
		}

		public K GetChildRecursion<K>(long id) where K : Entity
		{
			if (children == null)
			{
				return null;
			}
			if (children.TryGetValue(id, out var value))
			{
				return value as K;
			}
			foreach (KeyValuePair<long, Entity> child in children)
			{
				K childRecursion = child.Value.GetChildRecursion<K>(id);
				if (childRecursion != null)
				{
					return childRecursion;
				}
			}
			return null;
		}

		public void RemoveChild(long id)
		{
			Entity value;
			if (WrappersManagerImpl.IsPatched(223))
			{
				WrappersManagerImpl.GetPatch(223).__Gen_Wrap_76(this, id);
			}
			else if (children != null && children.TryGetValue(id, out value))
			{
				children.Remove(id);
				value.Dispose();
			}
		}

		public void RemoveComponent<K>() where K : Entity
		{
			if (!IsDisposed && components != null)
			{
				Type typeFromHandle = typeof(K);
				Entity component = GetComponent(typeFromHandle);
				if (component != null)
				{
					RemoveFromComponents(component);
					component.Dispose();
				}
			}
		}

		[IDTag(0)]
		public void RemoveComponent(Entity component)
		{
			if (WrappersManagerImpl.IsPatched(219))
			{
				WrappersManagerImpl.GetPatch(219).__Gen_Wrap_23(this, component);
			}
			else if (!IsDisposed && components != null)
			{
				component.GetType();
				Entity component2 = GetComponent(component.GetType());
				if (component2 != null && component2.InstanceId == component.InstanceId)
				{
					RemoveFromComponents(component2);
					component2.Dispose();
				}
			}
		}

		[IDTag(1)]
		public void RemoveComponent(Type type)
		{
			if (WrappersManagerImpl.IsPatched(224))
			{
				WrappersManagerImpl.GetPatch(224).__Gen_Wrap_23(this, type);
			}
			else if (!IsDisposed)
			{
				Entity component = GetComponent(type);
				if (component != null)
				{
					RemoveFromComponents(component);
					component.Dispose();
				}
			}
		}

		public K GetComponent<K>() where K : Entity
		{
			if (components == null)
			{
				return null;
			}
			if (!components.TryGetValue(typeof(K), out var value))
			{
				return null;
			}
			if (this is IGetComponent)
			{
				Singleton<EventSystem>.Instance.GetComponent(this, value);
			}
			return (K)value;
		}

		public K GetOrAddComponent<K>() where K : Entity, IAwake, new()
		{
			K val = GetComponent<K>();
			if (val == null)
			{
				val = AddComponent<K>();
			}
			return val;
		}

		public Entity GetComponent(Type type)
		{
			if (WrappersManagerImpl.IsPatched(220))
			{
				return WrappersManagerImpl.GetPatch(220).__Gen_Wrap_101(this, type);
			}
			if (components == null)
			{
				return null;
			}
			if (!components.TryGetValue(type, out var value))
			{
				return null;
			}
			if (this is IGetComponent)
			{
				Singleton<EventSystem>.Instance.GetComponent(this, value);
			}
			return value;
		}

		public static Entity Create(Type type, bool isFromPool)
		{
			if (WrappersManagerImpl.IsPatched(225))
			{
				return WrappersManagerImpl.GetPatch(225).__Gen_Wrap_102(type, isFromPool);
			}
			Entity entity = ((!isFromPool) ? (Activator.CreateInstance(type) as Entity) : ((Entity)Singleton<Pools>.Instance.Fetch(type)));
			entity.IsFromPool = isFromPool;
			entity.IsCreated = true;
			entity.Id = 0L;
			return entity;
		}

		[IDTag(0)]
		public Entity AddComponent(Entity component)
		{
			if (WrappersManagerImpl.IsPatched(227))
			{
				return WrappersManagerImpl.GetPatch(227).__Gen_Wrap_101(this, component);
			}
			Type type = component.GetType();
			if (components != null && components.ContainsKey(type))
			{
				throw new Exception("entity already has component: " + type.FullName);
			}
			component.ComponentParent = this;
			if (this is IAddComponent)
			{
				Singleton<EventSystem>.Instance.AddComponent(this, component);
			}
			return component;
		}

		[IDTag(1)]
		public Entity AddComponent(Type type, bool isFromPool = false)
		{
			if (WrappersManagerImpl.IsPatched(229))
			{
				return WrappersManagerImpl.GetPatch(229).__Gen_Wrap_103(this, type, isFromPool);
			}
			if (components != null && components.ContainsKey(type))
			{
				throw new Exception("entity already has component: " + type.FullName);
			}
			Entity entity = Create(type, isFromPool);
			entity.Id = Id;
			entity.ComponentParent = this;
			Singleton<EventSystem>.Instance.Awake(entity);
			if (this is IAddComponent)
			{
				Singleton<EventSystem>.Instance.AddComponent(this, entity);
			}
			return entity;
		}

		public K AddComponent<K>(bool isFromPool = false) where K : Entity, IAwake, new()
		{
			Type typeFromHandle = typeof(K);
			if (components != null && components.ContainsKey(typeFromHandle))
			{
				throw new Exception("entity already has component: " + typeFromHandle.FullName);
			}
			Entity entity = Create(typeFromHandle, isFromPool);
			entity.Id = Id;
			entity.ComponentParent = this;
			Singleton<EventSystem>.Instance.Awake(entity);
			if (this is IAddComponent)
			{
				Singleton<EventSystem>.Instance.AddComponent(this, entity);
			}
			return entity as K;
		}

		public K AddComponent<K, P1>(P1 p1, bool isFromPool = false) where K : Entity, IAwake<P1>, new()
		{
			Type typeFromHandle = typeof(K);
			if (components != null && components.ContainsKey(typeFromHandle))
			{
				throw new Exception("entity already has component: " + typeFromHandle.FullName);
			}
			Entity entity = Create(typeFromHandle, isFromPool);
			entity.Id = Id;
			entity.ComponentParent = this;
			Singleton<EventSystem>.Instance.Awake(entity, p1);
			if (this is IAddComponent)
			{
				Singleton<EventSystem>.Instance.AddComponent(this, entity);
			}
			return entity as K;
		}

		public K AddComponent<K, P1, P2>(P1 p1, P2 p2, bool isFromPool = false) where K : Entity, IAwake<P1, P2>, new()
		{
			Type typeFromHandle = typeof(K);
			if (components != null && components.ContainsKey(typeFromHandle))
			{
				throw new Exception("entity already has component: " + typeFromHandle.FullName);
			}
			Entity entity = Create(typeFromHandle, isFromPool);
			entity.Id = Id;
			entity.ComponentParent = this;
			Singleton<EventSystem>.Instance.Awake(entity, p1, p2);
			if (this is IAddComponent)
			{
				Singleton<EventSystem>.Instance.AddComponent(this, entity);
			}
			return entity as K;
		}

		public K AddComponent<K, P1, P2, P3>(P1 p1, P2 p2, P3 p3, bool isFromPool = false) where K : Entity, IAwake<P1, P2, P3>, new()
		{
			Type typeFromHandle = typeof(K);
			if (components != null && components.ContainsKey(typeFromHandle))
			{
				throw new Exception("entity already has component: " + typeFromHandle.FullName);
			}
			Entity entity = Create(typeFromHandle, isFromPool);
			entity.Id = Id;
			entity.ComponentParent = this;
			Singleton<EventSystem>.Instance.Awake(entity, p1, p2, p3);
			if (this is IAddComponent)
			{
				Singleton<EventSystem>.Instance.AddComponent(this, entity);
			}
			return entity as K;
		}

		public K AddComponent<K, P1, P2, P3, P4>(P1 p1, P2 p2, P3 p3, P4 p4, bool isFromPool = false) where K : Entity, IAwake<P1, P2, P3, P4>, new()
		{
			Type typeFromHandle = typeof(K);
			if (components != null && components.ContainsKey(typeFromHandle))
			{
				throw new Exception("entity already has component: " + typeFromHandle.FullName);
			}
			Entity entity = Create(typeFromHandle, isFromPool);
			entity.Id = Id;
			entity.ComponentParent = this;
			Singleton<EventSystem>.Instance.Awake(entity, p1, p2, p3, p4);
			if (this is IAddComponent)
			{
				Singleton<EventSystem>.Instance.AddComponent(this, entity);
			}
			return entity as K;
		}

		[IDTag(0)]
		public Entity AddChild(Entity entity)
		{
			if (WrappersManagerImpl.IsPatched(231))
			{
				return WrappersManagerImpl.GetPatch(231).__Gen_Wrap_101(this, entity);
			}
			entity.Parent = this;
			return entity;
		}

		[IDTag(1)]
		public Entity AddChild(Type t, bool isFromPool = false)
		{
			if (WrappersManagerImpl.IsPatched(232))
			{
				return WrappersManagerImpl.GetPatch(232).__Gen_Wrap_103(this, t, isFromPool);
			}
			Entity entity = Create(t, isFromPool);
			entity.Id = Singleton<IdGenerater>.Instance.GenerateId();
			entity.Parent = this;
			Singleton<EventSystem>.Instance.Awake(entity);
			return entity;
		}

		public T AddChild<T>(bool isFromPool = false) where T : Entity, IAwake
		{
			T val = (T)Create(typeof(T), isFromPool);
			val.Id = Singleton<IdGenerater>.Instance.GenerateId();
			val.Parent = this;
			Singleton<EventSystem>.Instance.Awake(val);
			return val;
		}

		public T AddChild<T, A>(A a, bool isFromPool = false) where T : Entity, IAwake<A>
		{
			T val = (T)Create(typeof(T), isFromPool);
			val.Id = Singleton<IdGenerater>.Instance.GenerateId();
			val.Parent = this;
			Singleton<EventSystem>.Instance.Awake(val, a);
			return val;
		}

		public T AddChild<T, A, B>(A a, B b, bool isFromPool = false) where T : Entity, IAwake<A, B>
		{
			T val = (T)Create(typeof(T), isFromPool);
			val.Id = Singleton<IdGenerater>.Instance.GenerateId();
			val.Parent = this;
			Singleton<EventSystem>.Instance.Awake(val, a, b);
			return val;
		}

		public T AddChild<T, A, B, C>(A a, B b, C c, bool isFromPool = false) where T : Entity, IAwake<A, B, C>
		{
			T val = (T)Create(typeof(T), isFromPool);
			val.Id = Singleton<IdGenerater>.Instance.GenerateId();
			val.Parent = this;
			Singleton<EventSystem>.Instance.Awake(val, a, b, c);
			return val;
		}

		public T AddChild<T, A, B, C, D>(A a, B b, C c, D d, bool isFromPool = false) where T : Entity, IAwake<A, B, C, D>
		{
			T val = (T)Create(typeof(T), isFromPool);
			val.Id = Singleton<IdGenerater>.Instance.GenerateId();
			val.Parent = this;
			Singleton<EventSystem>.Instance.Awake(val, a, b, c, d);
			return val;
		}

		public T AddChildWithId<T>(long id, bool isFromPool = false) where T : Entity, IAwake, new()
		{
			T val = Create(typeof(T), isFromPool) as T;
			val.Id = id;
			val.Parent = this;
			Singleton<EventSystem>.Instance.Awake(val);
			return val;
		}

		public Entity AddChildWithId(Type t, long id, bool isFromPool = false)
		{
			if (WrappersManagerImpl.IsPatched(234))
			{
				return WrappersManagerImpl.GetPatch(234).__Gen_Wrap_104(this, t, id, isFromPool);
			}
			Entity entity = Create(t, isFromPool);
			entity.Id = id;
			entity.Parent = this;
			Singleton<EventSystem>.Instance.Awake(entity);
			return entity;
		}

		public T AddChildWithId<T, A>(long id, A a, bool isFromPool = false) where T : Entity, IAwake<A>
		{
			T val = (T)Create(typeof(T), isFromPool);
			val.Id = id;
			val.Parent = this;
			Singleton<EventSystem>.Instance.Awake(val, a);
			return val;
		}

		public T AddChildWithId<T, A, B>(long id, A a, B b, bool isFromPool = false) where T : Entity, IAwake<A, B>
		{
			T val = (T)Create(typeof(T), isFromPool);
			val.Id = id;
			val.Parent = this;
			Singleton<EventSystem>.Instance.Awake(val, a, b);
			return val;
		}

		public T AddChildWithId<T, A, B, C>(long id, A a, B b, C c, bool isFromPool = false) where T : Entity, IAwake<A, B, C>
		{
			T val = (T)Create(typeof(T), isFromPool);
			val.Id = id;
			val.Parent = this;
			Singleton<EventSystem>.Instance.Awake(val, a, b, c);
			return val;
		}

		[Conditional("UNITY_EDITOR")]
		public void UpdateViewName()
		{
			if (WrappersManagerImpl.IsPatched(235))
			{
				WrappersManagerImpl.GetPatch(235).__Gen_Wrap_4(this);
			}
		}

		public void ChangeParent(Entity newParent)
		{
			if (WrappersManagerImpl.IsPatched(236))
			{
				WrappersManagerImpl.GetPatch(236).__Gen_Wrap_23(this, newParent);
			}
			else if (Parent != newParent)
			{
				Parent = newParent;
			}
		}

		public virtual string GetDebugString()
		{
			if (WrappersManagerImpl.IsPatched(237))
			{
				return WrappersManagerImpl.GetPatch(237).__Gen_Wrap_7(this);
			}
			if (parent != null && !(parent is Scene))
			{
				return ZString.Concat(parent.GetDebugString(), " -> ", ViewName);
			}
			return ViewName;
		}

		public void <>iFixBaseProxy_Dispose()
		{
			base.Dispose();
		}
	}
}
