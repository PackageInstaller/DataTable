namespace VGame.Battle.Model
{
	[FriendOf(typeof(SceneEntryComponent))]
	public static class SceneEntryComponentSystem
	{
		public class SceneEntryComponentAwakeSystem : AwakeSystem<SceneEntryComponent>
		{
			protected override void Awake(SceneEntryComponent self)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					SceneEntryComponent.Instance = (SceneEntryComponent)(self);
					SceneEntryComponentSystem.Init((SceneEntryComponent)(self));
					return;
				}
				TraceRt.E0((242264291));
				goto IL_0020;
			}
		}

		public class SceneEntryComponentLoadSystem : LoadSystem<SceneEntryComponent>
		{
			protected override void Load(SceneEntryComponent self)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					SceneEntryComponentSystem.Init((SceneEntryComponent)(self));
					return;
				}
				TraceRt.E0((498608279));
				goto IL_0020;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneEntryComponent self;

			public Evt_SceneEntry args;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 2);
					ETTask eTTask = default;
					SceneEntryInfo value = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015b;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = ((ETTask)(((ISceneEntry)(((SceneEntryInfo)(value)).ISceneEntry)).Run((Scene)(scene), (args)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_015b;
						default:
							if (!self.allEntries.TryGetValue(args.gameSceneType, out value))
							{
								break;
							}
							num2 = 0;
							continue;
						case 0:
						{
							SceneType sceneType = ((Scene)(((Entity)(scene)).DomainScene())).SceneType;
							if (((SceneEntryInfo)(value)).SceneType == sceneType)
							{
								num2 = 4;
								continue;
							}
							break;
						}
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_015b:
							num2 = 5;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private unsafe static void Init(this SceneEntryComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0089;
			IL_0089:
			num = 2;
			goto IL_0009;
			IL_0009:
			SceneEntryComponent sceneEntryComponent = default;
			Dictionary<int, SceneEntryInfo> dictionary = default;
			ISceneEntry sceneEntry = default;
			System.Type type2 = default;
			SceneEntryAttribute sceneEntryAttribute = default;
			SceneEntryInfo value = default;
			Dictionary<int, SceneEntryInfo> dictionary3 = default;
			int num3 = default;
			SceneEntryInfo sceneEntryInfo2 = default;
			while (true)
			{
				SceneEntryComponent sceneEntryComponent2;
				Dictionary<int, SceneEntryInfo> dictionary4;
				switch (num)
				{
				case 3:
					sceneEntryComponent2 = sceneEntryComponent;
					dictionary4 = dictionary;
					TraceRt.WO((dictionary4), (ExprUtility.Xor((-852347421), (-1015695197))));
					goto IL_00a5;
				case 2:
					sceneEntryComponent2 = self;
					dictionary4 = new Dictionary<int, SceneEntryInfo>();
					if (TraceRt.On)
					{
						dictionary = dictionary4;
						sceneEntryComponent = sceneEntryComponent2;
						num = 3;
						continue;
					}
					goto IL_00a5;
				case 0:
					{
						sceneEntryComponent.allEntries = dictionary;
						HashSet<System.Type>.Enumerator enumerator = ((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes((System.Type)(typeof(SceneEntryAttribute))).GetEnumerator();
						try
						{
							while (true)
							{
								num = 6;
								while (true)
								{
									Dictionary<int, SceneEntryInfo> dictionary2;
									int num2;
									SceneEntryInfo sceneEntryInfo;
									switch (num)
									{
									case 3:
										sceneEntry = Activator.CreateInstance(type2) as ISceneEntry;
										if (sceneEntry != null)
										{
											num = 7;
											continue;
										}
										break;
									case 2:
										sceneEntryAttribute = ((ICustomAttributeProvider)(type2)).GetAttribute<SceneEntryAttribute>();
										if (sceneEntryAttribute != null)
										{
											num = 4;
											continue;
										}
										break;
									case 4:
										num = ((!self.allEntries.TryGetValue(((SceneEntryAttribute)(sceneEntryAttribute)).SceneId, out value)) ? 3 : 0);
										continue;
									default:
										type2 = ((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->Current;
										if (!type2.IsInterface)
										{
											num = 1;
											continue;
										}
										break;
									case 9:
										if (typeof(ISceneEntry).IsAssignableFrom(type2))
										{
											num = 2;
											continue;
										}
										break;
									case 8:
										dictionary3[num3] = sceneEntryInfo2;
										break;
									case 10:
										dictionary2 = dictionary3;
										num2 = num3;
										sceneEntryInfo = sceneEntryInfo2;
										TraceRt.WS((328470983));
										goto IL_02b8;
									case 0:
										Log.LogError((string)("[Scene][Entry] 场景入口 {0} 已绑定 {1}，禁止重复绑定"), (((SceneEntryAttribute)(sceneEntryAttribute)).SceneId), (System.Type)(((SceneEntryInfo)(value)).ISceneEntry.GetType()));
										break;
									case 6:
										if (((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 5;
											continue;
										}
										return;
									case 7:
										value = new SceneEntryInfo(((SceneEntryAttribute)(sceneEntryAttribute)).SceneType, sceneEntry);
										dictionary2 = self.allEntries;
										num2 = ((SceneEntryAttribute)(sceneEntryAttribute)).SceneId;
										sceneEntryInfo = value;
										if (TraceRt.On)
										{
											sceneEntryInfo2 = sceneEntryInfo;
											num3 = num2;
											dictionary3 = dictionary2;
											num = 10;
											continue;
										}
										goto IL_02b8;
									case 1:
										{
											if (!type2.IsAbstract)
											{
												num = 9;
												continue;
											}
											break;
										}
										IL_02b8:
										sceneEntryInfo2 = sceneEntryInfo;
										num3 = num2;
										dictionary3 = dictionary2;
										num = 8;
										continue;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_00a5:
					dictionary = dictionary4;
					sceneEntryComponent = sceneEntryComponent2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((665859907), (-520658595))));
			goto IL_0089;
		}

		[AsyncStateMachine(typeof(<Run>d__1))]
		public unsafe static ETTask Run(this SceneEntryComponent self, Scene scene, Evt_SceneEntry args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				<Run>d__1 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.self = self;
				obj.scene = scene;
				obj.args = args;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((437173872));
			goto IL_0032;
		}
	}
}
