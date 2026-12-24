namespace ET
{
	public static class Game
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitFrameFinish>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						ETTask eTTask = ETTask.Create(fromPool: true);
						frameFinishTask.Enqueue(eTTask);
						awaiter = eTTask.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static FP FixedTime;

		public static int FixedFrames;

		public static float GameTime;

		[StaticField]
		private static readonly Dictionary<Type, ISingleton> singletonTypes = new Dictionary<Type, ISingleton>();

		[StaticField]
		private static readonly Stack<ISingleton> singletons = new Stack<ISingleton>();

		[StaticField]
		private static readonly Queue<ISingleton> updates = new Queue<ISingleton>();

		[StaticField]
		private static readonly Queue<ISingleton> beforeFixedUpdates = new Queue<ISingleton>();

		[StaticField]
		private static readonly Queue<ISingleton> fixedUpdates = new Queue<ISingleton>();

		[StaticField]
		private static readonly Queue<ISingleton> lateFixedUpdates = new Queue<ISingleton>();

		[StaticField]
		private static readonly Queue<ISingleton> lateUpdates = new Queue<ISingleton>();

		[StaticField]
		private static readonly Queue<ETTask> frameFinishTask = new Queue<ETTask>();

		public static float realtimeSinceStartup;

		public static float deltaTime;

		public static float gameTimeSpeedUp;

		public static float gameDeltaTime;

		public static void InitCoreSingletons(ILog log = null)
		{
			if (WrappersManagerImpl.IsPatched(480))
			{
				WrappersManagerImpl.GetPatch(480).__Gen_Wrap_4(log);
				return;
			}
			AddSingleton<MainThreadSynchronizationContext>();
			AddSingleton<TimeInfo>();
			AddSingleton<Logger>().ILog = log;
			AddSingleton<Pools>();
			AddSingleton<IdGenerater>();
			AddSingleton<TimerComponent>();
			AddSingleton<EventSystem>();
			AddSingleton<CoroutineLockComponent>();
			ETTask.ExceptionHandler = (Action<Exception>)Delegate.Combine(ETTask.ExceptionHandler, new Action<Exception>(Log.Error));
		}

		public static T AddSingleton<T>() where T : Singleton<T>, new()
		{
			T val = new T();
			if (val is ISingletonAwake singletonAwake)
			{
				singletonAwake.Awake();
			}
			AddSingleton(val);
			return val;
		}

		public static void AddSingleton(ISingleton singleton)
		{
			if (WrappersManagerImpl.IsPatched(481))
			{
				WrappersManagerImpl.GetPatch(481).__Gen_Wrap_4(singleton);
				return;
			}
			Type type = singleton.GetType();
			if (singletonTypes.ContainsKey(type))
			{
				Log.Error("already exist singleton");
				throw new Exception("already exist singleton: " + type.Name);
			}
			singletonTypes.Add(type, singleton);
			singletons.Push(singleton);
			singleton.Register();
			if (singleton is ISingletonUpdate)
			{
				updates.Enqueue(singleton);
			}
			if (singleton is ISingletonFixedUpdate)
			{
				beforeFixedUpdates.Enqueue(singleton);
				fixedUpdates.Enqueue(singleton);
				lateFixedUpdates.Enqueue(singleton);
			}
			if (singleton is ISingletonLateUpdate)
			{
				lateUpdates.Enqueue(singleton);
			}
		}

		[AsyncStateMachine(typeof(<WaitFrameFinish>d__18))]
		public static ETTask WaitFrameFinish()
		{
			if (WrappersManagerImpl.IsPatched(482))
			{
				return WrappersManagerImpl.GetPatch(482).__Gen_Wrap_114();
			}
			<WaitFrameFinish>d__18 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public static void SetGameTimeSpeedUp(float speedUp)
		{
			if (WrappersManagerImpl.IsPatched(485))
			{
				WrappersManagerImpl.GetPatch(485).__Gen_Wrap_189(speedUp);
			}
			else
			{
				gameTimeSpeedUp = speedUp;
			}
		}

		public static void EnsureFixedFrames(int frames)
		{
			if (WrappersManagerImpl.IsPatched(486))
			{
				WrappersManagerImpl.GetPatch(486).__Gen_Wrap_43(frames);
			}
		}

		[IDTag(1)]
		public static void Update(float deltaTime, float realtimeSinceStartup)
		{
			if (WrappersManagerImpl.IsPatched(487))
			{
				WrappersManagerImpl.GetPatch(487).__Gen_Wrap_190(deltaTime, realtimeSinceStartup);
				return;
			}
			Game.realtimeSinceStartup = realtimeSinceStartup;
			Game.deltaTime = deltaTime;
			gameDeltaTime = deltaTime * gameTimeSpeedUp;
			GameTime += deltaTime;
			Update();
		}

		[IDTag(0)]
		public static void Update()
		{
			if (WrappersManagerImpl.IsPatched(488))
			{
				WrappersManagerImpl.GetPatch(488).__Gen_Wrap_28();
				return;
			}
			int count = updates.Count;
			while (count-- > 0)
			{
				ISingleton singleton = updates.Dequeue();
				if (!singleton.IsDisposed() && singleton is ISingletonUpdate singletonUpdate)
				{
					updates.Enqueue(singleton);
					try
					{
						singletonUpdate.Update();
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public static void BeforeFixedUpdate(FP fixedDeltaTime)
		{
			if (WrappersManagerImpl.IsPatched(489))
			{
				WrappersManagerImpl.GetPatch(489).__Gen_Wrap_191(fixedDeltaTime);
				return;
			}
			FixedFrames++;
			FixedTime = FixedFrames * fixedDeltaTime;
			int count = beforeFixedUpdates.Count;
			while (count-- > 0)
			{
				ISingleton singleton = beforeFixedUpdates.Dequeue();
				if (!singleton.IsDisposed() && singleton is ISingletonFixedUpdate singletonFixedUpdate)
				{
					beforeFixedUpdates.Enqueue(singleton);
					try
					{
						singletonFixedUpdate.BeforeFixedUpdate();
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public static void FixedUpdate()
		{
			if (WrappersManagerImpl.IsPatched(490))
			{
				WrappersManagerImpl.GetPatch(490).__Gen_Wrap_28();
				return;
			}
			int count = fixedUpdates.Count;
			while (count-- > 0)
			{
				ISingleton singleton = fixedUpdates.Dequeue();
				if (!singleton.IsDisposed() && singleton is ISingletonFixedUpdate singletonFixedUpdate)
				{
					fixedUpdates.Enqueue(singleton);
					try
					{
						singletonFixedUpdate.FixedUpdate();
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public static void LateFixedUpdate()
		{
			if (WrappersManagerImpl.IsPatched(491))
			{
				WrappersManagerImpl.GetPatch(491).__Gen_Wrap_28();
				return;
			}
			int count = lateFixedUpdates.Count;
			while (count-- > 0)
			{
				ISingleton singleton = lateFixedUpdates.Dequeue();
				if (!singleton.IsDisposed() && singleton is ISingletonFixedUpdate singletonFixedUpdate)
				{
					lateFixedUpdates.Enqueue(singleton);
					try
					{
						singletonFixedUpdate.LateFixedUpdate();
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public static void LateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(492))
			{
				WrappersManagerImpl.GetPatch(492).__Gen_Wrap_28();
				return;
			}
			int count = lateUpdates.Count;
			while (count-- > 0)
			{
				ISingleton singleton = lateUpdates.Dequeue();
				if (!singleton.IsDisposed() && singleton is ISingletonLateUpdate singletonLateUpdate)
				{
					lateUpdates.Enqueue(singleton);
					try
					{
						singletonLateUpdate.LateUpdate();
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
		}

		public static void FrameFinishUpdate()
		{
			if (WrappersManagerImpl.IsPatched(493))
			{
				WrappersManagerImpl.GetPatch(493).__Gen_Wrap_28();
				return;
			}
			while (frameFinishTask.Count > 0)
			{
				frameFinishTask.Dequeue().SetResult();
			}
		}

		public static void Close()
		{
			if (WrappersManagerImpl.IsPatched(494))
			{
				WrappersManagerImpl.GetPatch(494).__Gen_Wrap_28();
				return;
			}
			while (singletons.Count > 0)
			{
				singletons.Pop().Destroy();
			}
			singletonTypes.Clear();
		}
	}
}
