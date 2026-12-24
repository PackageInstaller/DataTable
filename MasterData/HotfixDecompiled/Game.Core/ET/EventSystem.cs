namespace ET
{
	public class EventSystem : Singleton<EventSystem>, ISingletonUpdate, ISingletonLateUpdate, ISingletonFixedUpdate
	{
		private class OneTypeSystems
		{
			public readonly UnOrderMultiMap<Type, object> Map = new UnOrderMultiMap<Type, object>();

			public readonly bool[] QueueFlag = new bool[8];
		}

		private class TypeSystems
		{
			private readonly Dictionary<Type, OneTypeSystems> typeSystemsMap = new Dictionary<Type, OneTypeSystems>();

			public OneTypeSystems GetOrCreateOneTypeSystems(Type type)
			{
				if (WrappersManagerImpl.IsPatched(366))
				{
					return WrappersManagerImpl.GetPatch(366).__Gen_Wrap_92(this, type);
				}
				OneTypeSystems value = null;
				typeSystemsMap.TryGetValue(type, out value);
				if (value != null)
				{
					return value;
				}
				value = new OneTypeSystems();
				typeSystemsMap.Add(type, value);
				return value;
			}

			public OneTypeSystems GetOneTypeSystems(Type type)
			{
				if (WrappersManagerImpl.IsPatched(186))
				{
					return WrappersManagerImpl.GetPatch(186).__Gen_Wrap_92(this, type);
				}
				OneTypeSystems value = null;
				typeSystemsMap.TryGetValue(type, out value);
				return value;
			}

			public List<object> GetSystems(Type type, Type systemType)
			{
				if (WrappersManagerImpl.IsPatched(206))
				{
					return WrappersManagerImpl.GetPatch(206).__Gen_Wrap_98(this, type, systemType);
				}
				OneTypeSystems value = null;
				if (!typeSystemsMap.TryGetValue(type, out value))
				{
					return null;
				}
				if (!value.Map.TryGetValue(systemType, out var value2))
				{
					return null;
				}
				return value2;
			}
		}

		private class EventInfo
		{
			public IEvent IEvent { get; }

			public SceneType SceneType { get; }

			public EventInfo(IEvent iEvent, SceneType sceneType)
			{
				IEvent = iEvent;
				SceneType = sceneType;
			}
		}

		private static class EventPublishCache<T>
		{
			private sealed class Box
			{
				public T Value;
			}

			private sealed class InvokerImpl : IPresentationCommandInvoker, IPresentationCommandDiscard, IPresentationCommandPayload
			{
				public void Discard(object argument)
				{
					EventPublishCache<T>.Release(argument);
				}

				public Type PayloadType(object argument)
				{
					return typeof(T);
				}

				public void Execute(object target, object argument, long extra)
				{
					if (argument is Box { Value: var value } box)
					{
						box.Value = default;
						EventPublishCache<T>.Return(box);
						Singleton<EventSystem>.Instance.PublishOnCurrentThread((Scene)target, value);
					}
					else
					{
						Singleton<EventSystem>.Instance.PublishOnCurrentThread((Scene)target, (T)argument);
					}
				}
			}

			public static readonly bool IsLogicEvent = typeof(ILogicThreadEvent).IsAssignableFrom(typeof(T));

			public static readonly Type EventType = typeof(T);

			public static readonly IPresentationCommandInvoker Invoker = new InvokerImpl();

			private static readonly bool IsValueType = typeof(T).IsValueType;

			private const int MaxFreeBoxes = 1024;

			private static readonly object freeLock = new object();

			private static readonly Stack<Box> freeBoxes = new Stack<Box>();

			public static object Capture(T value)
			{
				if (!IsValueType)
				{
					return value;
				}
				Box box = Rent();
				box.Value = value;
				return box;
			}

			public static void Release(object argument)
			{
				if (argument is Box box)
				{
					box.Value = default;
					Return(box);
				}
			}

			private static Box Rent()
			{
				lock (freeLock)
				{
					if (freeBoxes.Count > 0)
					{
						return freeBoxes.Pop();
					}
				}
				return new Box();
			}

			private static void Return(Box box)
			{
				lock (freeLock)
				{
					if (freeBoxes.Count < 1024)
					{
						freeBoxes.Push(box);
					}
				}
			}
		}

		private readonly Dictionary<long, Entity> allEntities = new Dictionary<long, Entity>();

		private readonly Dictionary<string, Type> allTypes = new Dictionary<string, Type>();

		private readonly UnOrderMultiMapSet<Type, Type> types = new UnOrderMultiMapSet<Type, Type>();

		private readonly Dictionary<Type, List<EventInfo>> allEvents = new Dictionary<Type, List<EventInfo>>();

		private Dictionary<Type, Dictionary<int, object>> allInvokes = new Dictionary<Type, Dictionary<int, object>>();

		private TypeSystems typeSystems = new TypeSystems();

		private readonly Queue<long>[] queues = new Queue<long>[8];

		public EventSystem()
		{
			for (int i = 0; i < queues.Length; i++)
			{
				queues[i] = new Queue<long>();
			}
		}

		private static List<Type> GetBaseAttributes(Dictionary<string, Type> addTypes)
		{
			if (WrappersManagerImpl.IsPatched(363))
			{
				return WrappersManagerImpl.GetPatch(363).__Gen_Wrap_144(addTypes);
			}
			List<Type> list = new List<Type>();
			foreach (Type value in addTypes.Values)
			{
				if (!value.IsAbstract && value.IsSubclassOf(typeof(BaseAttribute)))
				{
					list.Add(value);
				}
			}
			return list;
		}

		public void Add(Dictionary<string, Type> addTypes)
		{
			if (WrappersManagerImpl.IsPatched(364))
			{
				WrappersManagerImpl.GetPatch(364).__Gen_Wrap_23(this, addTypes);
				return;
			}
			allTypes.Clear();
			types.Clear();
			foreach (var (key, type2) in addTypes)
			{
				allTypes[key] = type2;
				if (!type2.IsAbstract)
				{
					object[] customAttributes = type2.GetCustomAttributes(typeof(BaseAttribute), inherit: true);
					foreach (object obj in customAttributes)
					{
						types.Add(obj.GetType(), type2);
					}
				}
			}
			typeSystems = new TypeSystems();
			foreach (Type type3 in GetTypes(typeof(ObjectSystemAttribute)))
			{
				object obj2 = Activator.CreateInstance(type3);
				if (obj2 is ISystemType systemType)
				{
					OneTypeSystems orCreateOneTypeSystems = typeSystems.GetOrCreateOneTypeSystems(systemType.Type());
					orCreateOneTypeSystems.Map.Add(systemType.SystemType(), obj2);
					InstanceQueueIndex instanceQueueIndex = systemType.GetInstanceQueueIndex();
					if (instanceQueueIndex > InstanceQueueIndex.None && instanceQueueIndex < InstanceQueueIndex.Max)
					{
						orCreateOneTypeSystems.QueueFlag[(int)instanceQueueIndex] = true;
					}
				}
			}
			allEvents.Clear();
			foreach (Type item in types[typeof(EventAttribute)])
			{
				if (!(Activator.CreateInstance(item) is IEvent handler))
				{
					throw new Exception("type not is AEvent: " + item.Name);
				}
				object[] customAttributes = item.GetCustomAttributes(typeof(EventAttribute), inherit: false);
				for (int i = 0; i < customAttributes.Length; i++)
				{
					EventAttribute eventAttribute = customAttributes[i] as EventAttribute;
					AddEventInfo(handler, eventAttribute.SceneType);
				}
			}
			allInvokes = new Dictionary<Type, Dictionary<int, object>>();
			foreach (Type item2 in types[typeof(InvokeAttribute)])
			{
				object obj3 = Activator.CreateInstance(item2);
				if (!(obj3 is IInvoke invoke))
				{
					throw new Exception("type not is callback: " + item2.Name);
				}
				object[] customAttributes = item2.GetCustomAttributes(typeof(InvokeAttribute), inherit: false);
				foreach (object obj4 in customAttributes)
				{
					if (!allInvokes.TryGetValue(invoke.Type, out var value))
					{
						value = new Dictionary<int, object>();
						allInvokes.Add(invoke.Type, value);
					}
					InvokeAttribute invokeAttribute = obj4 as InvokeAttribute;
					try
					{
						value.Add(invokeAttribute.Type, obj3);
					}
					catch (Exception innerException)
					{
						throw new Exception($"action type duplicate: {invoke.Type.Name} {invokeAttribute.Type}", innerException);
					}
				}
			}
		}

		public void RegisterOneEvent(Type hdrType)
		{
			if (WrappersManagerImpl.IsPatched(370))
			{
				WrappersManagerImpl.GetPatch(370).__Gen_Wrap_23(this, hdrType);
				return;
			}
			if (!(Activator.CreateInstance(hdrType) is IEvent handler))
			{
				throw new Exception("type not is AEvent: " + hdrType.Name);
			}
			object[] customAttributes = hdrType.GetCustomAttributes(typeof(EventAttribute), inherit: false);
			for (int i = 0; i < customAttributes.Length; i++)
			{
				EventAttribute eventAttribute = customAttributes[i] as EventAttribute;
				AddEventInfo(handler, eventAttribute.SceneType);
			}
		}

		public void RegisterOneEvent2(Type hdrType, SceneType sceneType)
		{
			if (WrappersManagerImpl.IsPatched(371))
			{
				WrappersManagerImpl.GetPatch(371).__Gen_Wrap_146(this, hdrType, sceneType);
				return;
			}
			if (!(Activator.CreateInstance(hdrType) is IEvent handler))
			{
				throw new Exception("type not is AEvent: " + hdrType.Name);
			}
			AddEventInfo(handler, sceneType);
		}

		private void AddEventInfo(IEvent handler, SceneType sceneType)
		{
			if (WrappersManagerImpl.IsPatched(368))
			{
				WrappersManagerImpl.GetPatch(368).__Gen_Wrap_146(this, handler, sceneType);
				return;
			}
			Type type = handler.Type;
			if (!allEvents.TryGetValue(type, out var value))
			{
				value = new List<EventInfo>();
				allEvents.Add(type, value);
			}
			value.Add(new EventInfo(handler, sceneType));
		}

		[IDTag(0)]
		public HashSet<Type> GetTypes(Type systemAttributeType)
		{
			if (WrappersManagerImpl.IsPatched(365))
			{
				return WrappersManagerImpl.GetPatch(365).__Gen_Wrap_145(this, systemAttributeType);
			}
			if (!types.ContainsKey(systemAttributeType))
			{
				return new HashSet<Type>();
			}
			return types[systemAttributeType];
		}

		[IDTag(1)]
		public Dictionary<string, Type> GetTypes()
		{
			if (WrappersManagerImpl.IsPatched(372))
			{
				return WrappersManagerImpl.GetPatch(372).__Gen_Wrap_147(this);
			}
			return allTypes;
		}

		public Type GetType(string typeName)
		{
			if (WrappersManagerImpl.IsPatched(373))
			{
				return WrappersManagerImpl.GetPatch(373).__Gen_Wrap_148(this, typeName);
			}
			return allTypes[typeName];
		}

		public void RegisterSystem(Entity component, bool isRegister = true)
		{
			if (WrappersManagerImpl.IsPatched(183))
			{
				WrappersManagerImpl.GetPatch(183).__Gen_Wrap_93(this, component, isRegister);
				return;
			}
			if (!isRegister)
			{
				Remove(component.InstanceId);
				return;
			}
			allEntities.Add(component.InstanceId, component);
			Type type = component.GetType();
			OneTypeSystems oneTypeSystems = typeSystems.GetOneTypeSystems(type);
			if (oneTypeSystems == null)
			{
				return;
			}
			for (int i = 0; i < oneTypeSystems.QueueFlag.Length; i++)
			{
				if (oneTypeSystems.QueueFlag[i])
				{
					queues[i].Enqueue(component.InstanceId);
				}
			}
		}

		public void Remove(long instanceId)
		{
			if (WrappersManagerImpl.IsPatched(185))
			{
				WrappersManagerImpl.GetPatch(185).__Gen_Wrap_76(this, instanceId);
			}
			else
			{
				allEntities.Remove(instanceId);
			}
		}

		public Entity Get(long instanceId)
		{
			if (WrappersManagerImpl.IsPatched(374))
			{
				return WrappersManagerImpl.GetPatch(374).__Gen_Wrap_149(this, instanceId);
			}
			Entity value = null;
			allEntities.TryGetValue(instanceId, out value);
			return value;
		}

		public bool IsRegister(long instanceId)
		{
			if (WrappersManagerImpl.IsPatched(375))
			{
				return WrappersManagerImpl.GetPatch(375).__Gen_Wrap_83(this, instanceId);
			}
			return allEntities.ContainsKey(instanceId);
		}

		public void Deserialize(Entity component)
		{
			if (WrappersManagerImpl.IsPatched(205))
			{
				WrappersManagerImpl.GetPatch(205).__Gen_Wrap_23(this, component);
				return;
			}
			List<object> systems = typeSystems.GetSystems(component.GetType(), typeof(IDeserializeSystem));
			if (systems == null)
			{
				return;
			}
			foreach (IDeserializeSystem item in systems)
			{
				if (item != null)
				{
					try
					{
						item.Run(component);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void GetComponent(Entity entity, Entity component)
		{
			if (WrappersManagerImpl.IsPatched(221))
			{
				WrappersManagerImpl.GetPatch(221).__Gen_Wrap_33(this, entity, component);
				return;
			}
			List<object> systems = typeSystems.GetSystems(entity.GetType(), typeof(IGetComponentSystem));
			if (systems == null)
			{
				return;
			}
			foreach (IGetComponentSystem item in systems)
			{
				if (item != null)
				{
					try
					{
						item.Run(entity, component);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void AddComponent(Entity entity, Entity component)
		{
			if (WrappersManagerImpl.IsPatched(228))
			{
				WrappersManagerImpl.GetPatch(228).__Gen_Wrap_33(this, entity, component);
				return;
			}
			List<object> systems = typeSystems.GetSystems(entity.GetType(), typeof(IAddComponentSystem));
			if (systems == null)
			{
				return;
			}
			foreach (IAddComponentSystem item in systems)
			{
				if (item != null)
				{
					try
					{
						item.Run(entity, component);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void Awake(Entity component)
		{
			if (WrappersManagerImpl.IsPatched(230))
			{
				WrappersManagerImpl.GetPatch(230).__Gen_Wrap_23(this, component);
				return;
			}
			List<object> systems = typeSystems.GetSystems(component.GetType(), typeof(IAwakeSystem));
			if (systems == null)
			{
				return;
			}
			foreach (IAwakeSystem item in systems)
			{
				if (item != null)
				{
					try
					{
						item.Run(component);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void Awake<P1>(Entity component, P1 p1)
		{
			List<object> systems = typeSystems.GetSystems(component.GetType(), typeof(IAwakeSystem<P1>));
			if (systems == null)
			{
				return;
			}
			foreach (IAwakeSystem<P1> item in systems)
			{
				if (item != null)
				{
					try
					{
						item.Run(component, p1);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void Awake<P1, P2>(Entity component, P1 p1, P2 p2)
		{
			List<object> systems = typeSystems.GetSystems(component.GetType(), typeof(IAwakeSystem<P1, P2>));
			if (systems == null)
			{
				return;
			}
			foreach (IAwakeSystem<P1, P2> item in systems)
			{
				if (item != null)
				{
					try
					{
						item.Run(component, p1, p2);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void Awake<P1, P2, P3>(Entity component, P1 p1, P2 p2, P3 p3)
		{
			List<object> systems = typeSystems.GetSystems(component.GetType(), typeof(IAwakeSystem<P1, P2, P3>));
			if (systems == null)
			{
				return;
			}
			foreach (IAwakeSystem<P1, P2, P3> item in systems)
			{
				if (item != null)
				{
					try
					{
						item.Run(component, p1, p2, p3);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void Awake<P1, P2, P3, P4>(Entity component, P1 p1, P2 p2, P3 p3, P4 p4)
		{
			List<object> systems = typeSystems.GetSystems(component.GetType(), typeof(IAwakeSystem<P1, P2, P3, P4>));
			if (systems == null)
			{
				return;
			}
			foreach (IAwakeSystem<P1, P2, P3, P4> item in systems)
			{
				if (item != null)
				{
					try
					{
						item.Run(component, p1, p2, p3, p4);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void Load()
		{
			if (WrappersManagerImpl.IsPatched(376))
			{
				WrappersManagerImpl.GetPatch(376).__Gen_Wrap_4(this);
				return;
			}
			Queue<long> queue = queues[3];
			int count = queue.Count;
			while (count-- > 0)
			{
				long num = queue.Dequeue();
				if (!allEntities.TryGetValue(num, out var value) || value.IsDisposed)
				{
					continue;
				}
				List<object> systems = typeSystems.GetSystems(value.GetType(), typeof(ILoadSystem));
				if (systems == null)
				{
					continue;
				}
				queue.Enqueue(num);
				foreach (ILoadSystem item in systems)
				{
					try
					{
						item.Run(value);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void Start()
		{
			if (WrappersManagerImpl.IsPatched(377))
			{
				WrappersManagerImpl.GetPatch(377).__Gen_Wrap_4(this);
				return;
			}
			Queue<long> queue = queues[0];
			int count = queue.Count;
			while (count-- > 0)
			{
				long key = queue.Dequeue();
				if (!allEntities.TryGetValue(key, out var value) || value.IsDisposed)
				{
					continue;
				}
				List<object> systems = typeSystems.GetSystems(value.GetType(), typeof(IStartSystem));
				if (systems == null)
				{
					continue;
				}
				foreach (IStartSystem item in systems)
				{
					try
					{
						item.Run(value);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void Reset(Entity component)
		{
			if (WrappersManagerImpl.IsPatched(378))
			{
				WrappersManagerImpl.GetPatch(378).__Gen_Wrap_23(this, component);
				return;
			}
			ResetInternal(component);
			foreach (Entity value in component.Components.Values)
			{
				ResetInternal(value);
			}
			foreach (Entity value2 in component.Children.Values)
			{
				ResetInternal(value2);
			}
		}

		public void ResetInternal(Entity component)
		{
			if (WrappersManagerImpl.IsPatched(379))
			{
				WrappersManagerImpl.GetPatch(379).__Gen_Wrap_23(this, component);
				return;
			}
			List<object> systems = typeSystems.GetSystems(component.GetType(), typeof(IResetSystem));
			if (systems == null)
			{
				return;
			}
			foreach (IResetSystem item in systems)
			{
				if (item != null)
				{
					try
					{
						item.Run(component);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void PreDispose(Entity entity)
		{
			if (WrappersManagerImpl.IsPatched(216))
			{
				WrappersManagerImpl.GetPatch(216).__Gen_Wrap_23(this, entity);
				return;
			}
			List<object> systems = typeSystems.GetSystems(entity.GetType(), typeof(IPreDisposeSystem));
			if (systems == null)
			{
				return;
			}
			foreach (IPreDisposeSystem item in systems)
			{
				if (item != null)
				{
					try
					{
						item.Run(entity);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void Destroy(Entity component)
		{
			if (WrappersManagerImpl.IsPatched(217))
			{
				WrappersManagerImpl.GetPatch(217).__Gen_Wrap_23(this, component);
				return;
			}
			List<object> systems = typeSystems.GetSystems(component.GetType(), typeof(IDestroySystem));
			if (systems == null)
			{
				return;
			}
			foreach (IDestroySystem item in systems)
			{
				if (item != null)
				{
					try
					{
						item.BeforeRun(component);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
			foreach (IDestroySystem item2 in systems)
			{
				if (item2 != null)
				{
					try
					{
						item2.Run(component);
					}
					catch (Exception e2)
					{
						Log.Error(e2);
					}
				}
			}
		}

		public void BeforeFixedUpdate()
		{
			if (WrappersManagerImpl.IsPatched(380))
			{
				WrappersManagerImpl.GetPatch(380).__Gen_Wrap_4(this);
				return;
			}
			Start();
			Queue<long> queue = queues[6];
			List<Entity> v;
			using (ListPool<Entity>.Get(out v))
			{
				int count = queue.Count;
				while (count-- > 0)
				{
					long num = queue.Dequeue();
					if (allEntities.TryGetValue(num, out var value) && !value.IsDisposed)
					{
						v.Add(value);
						queue.Enqueue(num);
					}
				}
			}
		}

		public void FixedUpdate()
		{
			if (WrappersManagerImpl.IsPatched(381))
			{
				WrappersManagerImpl.GetPatch(381).__Gen_Wrap_4(this);
				return;
			}
			Start();
			Queue<long> queue = queues[4];
			int count = queue.Count;
			while (count-- > 0)
			{
				long num = queue.Dequeue();
				if (!allEntities.TryGetValue(num, out var value) || value.IsDisposed)
				{
					continue;
				}
				List<object> systems = typeSystems.GetSystems(value.GetType(), typeof(IFixedUpdateSystem));
				if (systems == null)
				{
					continue;
				}
				queue.Enqueue(num);
				foreach (IFixedUpdateSystem item in systems)
				{
					try
					{
						item.Run(value);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void LateFixedUpdate()
		{
			if (WrappersManagerImpl.IsPatched(382))
			{
				WrappersManagerImpl.GetPatch(382).__Gen_Wrap_4(this);
				return;
			}
			Start();
			Queue<long> queue = queues[5];
			int count = queue.Count;
			while (count-- > 0)
			{
				long num = queue.Dequeue();
				if (!allEntities.TryGetValue(num, out var value) || value.IsDisposed)
				{
					continue;
				}
				List<object> systems = typeSystems.GetSystems(value.GetType(), typeof(ILateFixedUpdateSystem));
				if (systems == null)
				{
					continue;
				}
				queue.Enqueue(num);
				foreach (ILateFixedUpdateSystem item in systems)
				{
					try
					{
						item.LateRun(value);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void Update()
		{
			if (WrappersManagerImpl.IsPatched(383))
			{
				WrappersManagerImpl.GetPatch(383).__Gen_Wrap_4(this);
				return;
			}
			Start();
			Queue<long> queue = queues[1];
			int count = queue.Count;
			while (count-- > 0)
			{
				long num = queue.Dequeue();
				if (!allEntities.TryGetValue(num, out var value) || value.IsDisposed)
				{
					continue;
				}
				List<object> systems = typeSystems.GetSystems(value.GetType(), typeof(IUpdateSystem));
				if (systems == null)
				{
					continue;
				}
				queue.Enqueue(num);
				foreach (IUpdateSystem item in systems)
				{
					try
					{
						item.Run(value);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void LateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(384))
			{
				WrappersManagerImpl.GetPatch(384).__Gen_Wrap_4(this);
				return;
			}
			PhysicsLateUpdate();
			Queue<long> queue = queues[2];
			int count = queue.Count;
			while (count-- > 0)
			{
				long num = queue.Dequeue();
				if (!allEntities.TryGetValue(num, out var value) || value.IsDisposed)
				{
					continue;
				}
				List<object> systems = typeSystems.GetSystems(value.GetType(), typeof(ILateUpdateSystem));
				if (systems == null)
				{
					continue;
				}
				queue.Enqueue(num);
				foreach (ILateUpdateSystem item in systems)
				{
					try
					{
						item.Run(value);
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public void PhysicsLateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(385))
			{
				WrappersManagerImpl.GetPatch(385).__Gen_Wrap_4(this);
				return;
			}
			Queue<long> queue = queues[6];
			List<Entity> v;
			using (ListPool<Entity>.Get(out v))
			{
				int count = queue.Count;
				while (count-- > 0)
				{
					long num = queue.Dequeue();
					if (allEntities.TryGetValue(num, out var value) && !value.IsDisposed)
					{
						v.Add(value);
						queue.Enqueue(num);
					}
				}
			}
		}

		public async ETTask PublishAsync<T>(Scene scene, T a) where T : struct
		{
			if (ThreadBoundary.IsHostWorkerThread())
			{
				throw new InvalidOperationException("PublishAsync cannot cross the battle thread boundary: " + typeof(T).FullName);
			}
			AutoTestEventHook.Notify(a, "EventSystem");
			if (scene == null || !allEvents.TryGetValue(typeof(T), out var value))
			{
				return;
			}
			List<ETTask> v;
			using (ListPool<ETTask>.Get(out v))
			{
				foreach (EventInfo item in value)
				{
					if (scene.SceneType == item.SceneType || item.SceneType == SceneType.None)
					{
						if (item.IEvent is AEvent<T> aEvent)
						{
							aEvent.Handle(scene, a);
						}
						else if (item.IEvent is AAsyncEvent<T> aAsyncEvent)
						{
							v.Add(aAsyncEvent.Handle(scene, a));
						}
						else
						{
							Log.Error("event error: " + item.IEvent.GetType().FullName);
						}
					}
				}
				try
				{
					await ETTaskHelper.WaitAll(v);
				}
				catch (Exception e)
				{
					Log.Error(e);
				}
			}
		}

		public void Publish<T>(Scene scene, T a)
		{
			if (EventPublishCache<T>.IsLogicEvent || !ThreadBoundary.ShouldDeferPresentation() || !TryEnqueuePresentationPublish(scene, a))
			{
				PublishOnCurrentThread(scene, a);
			}
		}

		private bool TryEnqueuePresentationPublish<T>(Scene scene, T a)
		{
			Type eventType = EventPublishCache<T>.EventType;
			if (scene == null || !allEvents.ContainsKey(eventType))
			{
				return true;
			}
			object argument = EventPublishCache<T>.Capture(a);
			if (ThreadBoundary.TryEnqueuePresentationCommand(PresentationCommand.FromInvoker(EventPublishCache<T>.Invoker, scene, argument, 0L), reliable: true))
			{
				return true;
			}
			EventPublishCache<T>.Release(argument);
			throw new InvalidOperationException("Cannot enqueue presentation event from battle worker: " + eventType.FullName);
		}

		private void PublishOnCurrentThread<T>(Scene scene, T a)
		{
			using (VProfiler.DeepSample("EventSystem.Publish"))
			{
				AutoTestEventHook.Notify(a, "EventSystem");
				if (scene == null)
				{
					return;
				}
				using (EvtMarker<T>.Marker.Auto())
				{
					if (!allEvents.TryGetValue(EventPublishCache<T>.EventType, out var value))
					{
						return;
					}
					SceneType sceneType = scene.SceneType;
					foreach (EventInfo item in value)
					{
						if (sceneType != item.SceneType && item.SceneType != SceneType.None)
						{
							continue;
						}
						if (item.IEvent is AEvent<T> aEvent)
						{
							try
							{
								aEvent.Handle(scene, a);
							}
							catch (Exception e)
							{
								Log.Error(e);
							}
						}
						else if (item.IEvent is AAsyncEvent<T> aAsyncEvent)
						{
							aAsyncEvent.Handle(scene, a).Coroutine();
						}
						else
						{
							Log.Error("event error: " + item.IEvent.GetType().FullName);
						}
					}
				}
			}
		}

		public void Invoke<A>(int type, A args) where A : struct
		{
			if (!allInvokes.TryGetValue(typeof(A), out var value))
			{
				throw new Exception("Invoke error: " + typeof(A).Name);
			}
			if (!value.TryGetValue(type, out var value2))
			{
				throw new Exception($"Invoke error: {typeof(A).Name} {type}");
			}
			if (!(value2 is AInvokeHandler<A> aInvokeHandler))
			{
				throw new Exception($"Invoke error, not AInvokeHandler: {typeof(A).Name} {type}");
			}
			using (EvtMarker<A>.Marker.Auto())
			{
				aInvokeHandler.Handle(args);
			}
		}

		public T Invoke<A, T>(int type, A args) where A : struct
		{
			if (!allInvokes.TryGetValue(typeof(A), out var value))
			{
				return default;
			}
			if (!value.TryGetValue(type, out var value2))
			{
				return default;
			}
			if (!(value2 is AInvokeHandler<A, T> aInvokeHandler))
			{
				return default;
			}
			using (EvtMarker<A>.Marker.Auto())
			{
				return aInvokeHandler.Handle(args);
			}
		}

		public void Invoke<A>(A args) where A : struct
		{
			Invoke(0, args);
		}

		public T Invoke<A, T>(A args) where A : struct
		{
			return Invoke<A, T>(0, args);
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(386))
			{
				return WrappersManagerImpl.GetPatch(386).__Gen_Wrap_7(this);
			}
			StringBuilder stringBuilder = new StringBuilder();
			HashSet<Type> hashSet = new HashSet<Type>();
			Dictionary<Type, int> dictionary = new Dictionary<Type, int>();
			HashSet<Type> hashSet2 = new HashSet<Type>();
			foreach (KeyValuePair<long, Entity> allEntity in allEntities)
			{
				Type type = allEntity.Value.GetType();
				if (allEntity.Value.Parent == null)
				{
					hashSet.Add(type);
				}
				if (allEntity.Value.Domain == null)
				{
					hashSet2.Add(type);
				}
				if (dictionary.ContainsKey(type))
				{
					dictionary[type]++;
				}
				else
				{
					dictionary[type] = 1;
				}
			}
			stringBuilder.AppendLine("not set parent type: ");
			foreach (Type item in hashSet)
			{
				stringBuilder.AppendLine("\t" + item.Name);
			}
			stringBuilder.AppendLine("not set domain type: ");
			foreach (Type item2 in hashSet2)
			{
				stringBuilder.AppendLine("\t" + item2.Name);
			}
			IOrderedEnumerable<KeyValuePair<Type, int>> orderedEnumerable = dictionary.OrderByDescending((KeyValuePair<Type, int> s) => s.Value);
			stringBuilder.AppendLine("Entity Count: ");
			foreach (KeyValuePair<Type, int> item3 in orderedEnumerable)
			{
				if (item3.Value != 1)
				{
					stringBuilder.AppendLine($"\t{item3.Key.Name}: {item3.Value}");
				}
			}
			return stringBuilder.ToString();
		}

		public List<object> GetSystems(Type type, Type systemType)
		{
			if (WrappersManagerImpl.IsPatched(390))
			{
				return WrappersManagerImpl.GetPatch(390).__Gen_Wrap_98(this, type, systemType);
			}
			return typeSystems.GetSystems(type, systemType);
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}
	}
}
