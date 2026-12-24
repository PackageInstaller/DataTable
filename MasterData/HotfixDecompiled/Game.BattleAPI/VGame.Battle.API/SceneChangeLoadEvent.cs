namespace VGame.Battle.API
{
	[Event(SceneType.Client)]
	public class SceneChangeLoadEvent : EventWithRes4<Evt_SceneChangeLoad>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Scene, Evt_SceneChangeLoad, ETTask> <>9__4_0;

			public static Func<Scene, Evt_SceneChangeLoad, ETTask> <>9__4_1;

			internal ETTask <.ctor>b__4_0(Scene scene, Evt_SceneChangeLoad args)
			{
				return ((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(scene), (default));
			}

			internal ETTask <.ctor>b__4_1(Scene scene, Evt_SceneChangeLoad args)
			{
				int num = 8;
				int num4 = default;
				BattleStateComponent battleStateComponent = default;
				EventSystem eventSystem4 = default;
				Scene scene4 = default;
				ref Evt_SceneChangeLoadBattle reference2 = default;
				Evt_SceneChangeLoadBattle evt_SceneChangeLoadBattle = default;
				bool flag = default;
				EventSystem eventSystem2 = default;
				Scene scene3 = default;
				ref Evt_SceneChangeLoadBattle reference = default;
				int stage = default;
				while (true)
				{
					int num2;
					EventSystem eventSystem5;
					Scene scene5;
					ref Evt_SceneChangeLoadBattle reference3;
					int num3;
					switch (num)
					{
					case 3:
						num = ((num4 == 0) ? 6 : 0);
						break;
					case 4:
						num2 = (((BattleStateComponent)(battleStateComponent)).IsRecordMode ? 1 : 0);
						goto IL_011c;
					case 5:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_011c;
					default:
						battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(scene));
						num = ((battleStateComponent == null) ? 5 : 4);
						break;
					case 2:
						eventSystem5 = eventSystem4;
						scene5 = scene4;
						reference3 = ref reference2;
						num3 = 1;
						goto IL_014b;
					case 0:
					{
						EventSystem eventSystem6 = Singleton<EventSystem>.Instance;
						evt_SceneChangeLoadBattle = default;
						return ((EventSystem)(eventSystem6)).PublishAsync((Scene)(scene), (evt_SceneChangeLoadBattle));
					}
					case 7:
						eventSystem5 = eventSystem4;
						scene5 = scene4;
						reference3 = ref reference2;
						num3 = 0;
						goto IL_014b;
					case 6:
					{
						flag = args.battleLoadMode == (EBattleLoadMode)(1);
						EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
						evt_SceneChangeLoadBattle = default;
						if (!flag)
						{
							reference2 = ref evt_SceneChangeLoadBattle;
							scene4 = scene;
							eventSystem4 = eventSystem3;
							num = 7;
						}
						else
						{
							reference2 = ref evt_SceneChangeLoadBattle;
							scene4 = scene;
							eventSystem4 = eventSystem3;
							num = 2;
						}
						break;
					}
					case 1:
						{
							EventSystem eventSystem = eventSystem2;
							Scene scene2 = scene3;
							reference.Stage = (EBattleResStage)stage;
							evt_SceneChangeLoadBattle.bSkipMainScene = flag;
							return ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene2), (evt_SceneChangeLoadBattle));
						}
						IL_014b:
						stage = num3;
						reference = ref reference3;
						scene3 = scene5;
						eventSystem2 = eventSystem5;
						num = 1;
						break;
						IL_011c:
						num4 = num2;
						num = 3;
						break;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneChangeLoadEvent <>4__this;

			public Evt_SceneChangeLoad args;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneChangeLoadEvent sceneChangeLoadEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					Func<Scene, Evt_SceneChangeLoad, ETTask> value = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = ((ETTask)(value(scene, args))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00f8;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneChangeLoadEvent.<Run>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 3:
							((ETTask)(eTTask)).GetResult();
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f8;
						default:
							{
								if (sceneChangeLoadEvent._sceneLoadDict.TryGetValue(args.gameSceneType, out value))
								{
									num2 = 2;
									continue;
								}
								break;
							}
							IL_00f8:
							num2 = 3;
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly Dictionary<int, Func<Scene, Evt_SceneChangeLoad, ETTask>> _sceneLoadDict;

		protected override bool IsEventLoaderPinned => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[AsyncStateMachine(typeof(<Run>d__3))]
		protected unsafe override ETTask Run(Scene scene, Evt_SceneChangeLoad args)
		{
			<Run>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeLoadEvent.<Run>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public SceneChangeLoadEvent()
		{
			int num = 2;
			SceneChangeLoadEvent sceneChangeLoadEvent2 = default;
			Dictionary<int, Func<Scene, Evt_SceneChangeLoad, ETTask>> dictionary = default;
			Dictionary<int, Func<Scene, Evt_SceneChangeLoad, ETTask>> dictionary2 = default;
			int num2 = default;
			SceneChangeLoadEvent sceneChangeLoadEvent4 = default;
			Dictionary<int, Func<Scene, Evt_SceneChangeLoad, ETTask>> dictionary6 = default;
			Dictionary<int, Func<Scene, Evt_SceneChangeLoad, ETTask>> dictionary5 = default;
			int num4 = default;
			Func<Scene, Evt_SceneChangeLoad, ETTask> value2 = default;
			Func<Scene, Evt_SceneChangeLoad, ETTask> value = default;
			while (true)
			{
				SceneChangeLoadEvent sceneChangeLoadEvent5;
				Dictionary<int, Func<Scene, Evt_SceneChangeLoad, ETTask>> dictionary7;
				Dictionary<int, Func<Scene, Evt_SceneChangeLoad, ETTask>> dictionary8;
				int num5;
				Func<Scene, Evt_SceneChangeLoad, ETTask> func2;
				SceneChangeLoadEvent sceneChangeLoadEvent3;
				Dictionary<int, Func<Scene, Evt_SceneChangeLoad, ETTask>> dictionary3;
				Dictionary<int, Func<Scene, Evt_SceneChangeLoad, ETTask>> dictionary4;
				int num3;
				Func<Scene, Evt_SceneChangeLoad, ETTask> func;
				switch (num)
				{
				case 4:
					sceneChangeLoadEvent5 = sceneChangeLoadEvent2;
					dictionary7 = dictionary;
					dictionary8 = dictionary2;
					num5 = num2;
					func2 = (<>c.<>9__4_1 = (Scene scene, Evt_SceneChangeLoad args) =>
					{
						int num6 = 8;
						int num9 = default;
						BattleStateComponent battleStateComponent = default;
						EventSystem eventSystem4 = default;
						Scene scene4 = default;
						ref Evt_SceneChangeLoadBattle reference2 = default;
						Evt_SceneChangeLoadBattle evt_SceneChangeLoadBattle = default;
						bool flag = default;
						EventSystem eventSystem2 = default;
						Scene scene3 = default;
						ref Evt_SceneChangeLoadBattle reference = default;
						int stage = default;
						while (true)
						{
							int num7;
							EventSystem eventSystem5;
							Scene scene5;
							ref Evt_SceneChangeLoadBattle reference3;
							int num8;
							switch (num6)
							{
							case 3:
								num6 = ((num9 == 0) ? 6 : 0);
								break;
							case 4:
								num7 = (((BattleStateComponent)(battleStateComponent)).IsRecordMode ? 1 : 0);
								goto IL_011c;
							case 5:
								num7 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_011c;
							default:
								battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(scene));
								num6 = ((battleStateComponent == null) ? 5 : 4);
								break;
							case 2:
								eventSystem5 = eventSystem4;
								scene5 = scene4;
								reference3 = ref reference2;
								num8 = 1;
								goto IL_014b;
							case 0:
							{
								EventSystem eventSystem6 = Singleton<EventSystem>.Instance;
								evt_SceneChangeLoadBattle = default;
								return ((EventSystem)(eventSystem6)).PublishAsync((Scene)(scene), (evt_SceneChangeLoadBattle));
							}
							case 7:
								eventSystem5 = eventSystem4;
								scene5 = scene4;
								reference3 = ref reference2;
								num8 = 0;
								goto IL_014b;
							case 6:
							{
								flag = args.battleLoadMode == (EBattleLoadMode)(1);
								EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
								evt_SceneChangeLoadBattle = default;
								if (!flag)
								{
									reference2 = ref evt_SceneChangeLoadBattle;
									scene4 = scene;
									eventSystem4 = eventSystem3;
									num6 = 7;
								}
								else
								{
									reference2 = ref evt_SceneChangeLoadBattle;
									scene4 = scene;
									eventSystem4 = eventSystem3;
									num6 = 2;
								}
								break;
							}
							case 1:
								{
									EventSystem eventSystem = eventSystem2;
									Scene scene2 = scene3;
									reference.Stage = (EBattleResStage)stage;
									evt_SceneChangeLoadBattle.bSkipMainScene = flag;
									return ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene2), (evt_SceneChangeLoadBattle));
								}
								IL_014b:
								stage = num8;
								reference = ref reference3;
								scene3 = scene5;
								eventSystem2 = eventSystem5;
								num6 = 1;
								break;
								IL_011c:
								num9 = num7;
								num6 = 3;
								break;
							}
						}
					});
					goto IL_00e1;
				case 0:
					sceneChangeLoadEvent5 = sceneChangeLoadEvent4;
					dictionary7 = dictionary6;
					dictionary5.Add(num4, value2);
					dictionary8 = dictionary7;
					num5 = 4;
					func2 = <>c.<>9__4_1;
					if (func2 == null)
					{
						value = func2;
						num2 = num5;
						dictionary2 = dictionary8;
						dictionary = dictionary7;
						sceneChangeLoadEvent2 = sceneChangeLoadEvent5;
						num = 4;
						break;
					}
					goto IL_00e1;
				case 1:
					sceneChangeLoadEvent3 = sceneChangeLoadEvent4;
					dictionary3 = dictionary6;
					dictionary4 = dictionary5;
					num3 = num4;
					func = (<>c.<>9__4_0 = (Scene scene, Evt_SceneChangeLoad args) => ((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(scene), (default)));
					goto IL_00ba;
				default:
					sceneChangeLoadEvent3 = this;
					dictionary3 = new Dictionary<int, Func<Scene, Evt_SceneChangeLoad, ETTask>>();
					dictionary4 = dictionary3;
					num3 = 2;
					func = <>c.<>9__4_0;
					if (func == null)
					{
						value2 = func;
						num4 = num3;
						dictionary5 = dictionary4;
						dictionary6 = dictionary3;
						sceneChangeLoadEvent4 = sceneChangeLoadEvent3;
						num = 1;
						break;
					}
					goto IL_00ba;
				case 3:
					{
						SceneChangeLoadEvent sceneChangeLoadEvent = sceneChangeLoadEvent2;
						Dictionary<int, Func<Scene, Evt_SceneChangeLoad, ETTask>> sceneLoadDict = dictionary;
						dictionary2.Add(num2, value);
						sceneChangeLoadEvent._sceneLoadDict = sceneLoadDict;
						base..ctor();
						return;
					}
					IL_00ba:
					value2 = func;
					num4 = num3;
					dictionary5 = dictionary4;
					dictionary6 = dictionary3;
					sceneChangeLoadEvent4 = sceneChangeLoadEvent3;
					num = 0;
					break;
					IL_00e1:
					value = func2;
					num2 = num5;
					dictionary2 = dictionary8;
					dictionary = dictionary7;
					sceneChangeLoadEvent2 = sceneChangeLoadEvent5;
					num = 3;
					break;
				}
			}
		}
	}
}
