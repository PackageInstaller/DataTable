namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class SceneChangeLoadBootEvent : EventWithRes4<Evt_SceneChangeLoadBoot>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public YIUIComponent uiComp;

			internal void <Run>b__0(float f)
			{
				float num = SceneChangeLoadBootEvent.CalculateSceneLoadProgress((f), (1913848805), (LOAD_SCENE_RATIO));
				Log.Info((string)(ZString.Format((string)("OnEventResLoading={0}"), (num))));
				((EventDispatcherComponent)(((Entity)(uiComp)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_LoadingProgress
				{
					Percent = num
				}));
			}

			internal void <Run>b__1(float f)
			{
				float num = SceneChangeLoadBootEvent.CalculateSceneLoadProgress((f), (LOAD_SCENE_RATIO), (LOAD_SCENE_ADDITIVE_RATIO));
				Log.Info((string)(ZString.Format((string)("OnEventResLoading={0}"), (num))));
				((EventDispatcherComponent)(((Entity)(uiComp)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_LoadingProgress
				{
					Percent = num
				}));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			private <>c__DisplayClass6_0 <>8__1;

			public SceneChangeLoadBootEvent <>4__this;

			private Scene <currentScene>5__2;

			private SceneLoaderComponent <sceneLoaderComponent>5__3;

			private GameScene <sceneConf>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneChangeLoadBootEvent sceneChangeLoadBootEvent = <>4__this;
				try
				{
					int num2;
					ETTask<List<GameObject>> eTTask2 = default;
					ETTask<GameObject> eTTask3 = default;
					ETTask eTTask = default;
					ShaderPreLoader shaderPreLoader = default;
					switch (num)
					{
					case 2:
						num2 = 9;
						goto IL_0037;
					case 3:
						num2 = 7;
						goto IL_0037;
					default:
						if (!RenderManager.isInBattleScene)
						{
							num2 = 25;
							goto IL_0037;
						}
						goto IL_078d;
					case 1:
						num2 = 17;
						goto IL_0037;
					case 0:
						num2 = 12;
						goto IL_0037;
					case 4:
						{
							num2 = 27;
							goto IL_0037;
						}
						IL_078d:
						num2 = 26;
						goto IL_0037;
						IL_0037:
						while (true)
						{
							switch (num2)
							{
							case 20:
								if (((GameScene)(<sceneConf>5__4)).MusicId > 0)
								{
									num2 = 16;
									continue;
								}
								goto IL_0769;
							case 26:
							{
								<currentScene>5__2 = ((Scene)(this.scene)).CurrentScene();
								YIUIComponent.scene = this.scene;
								Scene scene = this.scene;
								TraceRt.ViewEnter((374976894));
								SceneLoaderComponent sceneLoaderComponent = ((Entity)(scene)).GetOrAddComponent<SceneLoaderComponent>();
								TraceRt.ViewExit();
								<sceneLoaderComponent>5__3 = sceneLoaderComponent;
								<sceneConf>5__4 = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(<currentScene>5__2)).Id));
								if (<sceneConf>5__4 != null)
								{
									num2 = 3;
									continue;
								}
								goto end_IL_0037;
							}
							case 11:
								eTTask2 = ((ETTask<List<GameObject>>)(((SceneLoaderComponent)(<sceneLoaderComponent>5__3)).LoadSceneAddition((ALoader)(((EventWithRes<Evt_SceneChangeLoadBoot>)(sceneChangeLoadBootEvent)).GetLoader()), ((int)((Entity)(<currentScene>5__2)).Id), (string)(""), (Action<float>)((Action<float>)((float f) =>
								{
									float num3 = SceneChangeLoadBootEvent.CalculateSceneLoadProgress((f), (LOAD_SCENE_RATIO), (LOAD_SCENE_ADDITIVE_RATIO));
									Log.Info((string)(ZString.Format((string)("OnEventResLoading={0}"), (num3))));
									((EventDispatcherComponent)(((Entity)(<>8__1.uiComp)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_LoadingProgress
									{
										Percent = num3
									}));
								})), (((byte)(0))) != 0, (StoryResourceScopeComponent)(null)))).GetAwaiter();
								if (!((ETTask<List<GameObject>>)(eTTask2)).IsCompleted)
								{
									num2 = 21;
									continue;
								}
								goto IL_03bd;
							case 6:
								((ETTask<GameObject>)(eTTask3)).GetResult();
								goto IL_06d8;
							case 16:
								((VGameAudioManager)(VGameAudioManager.Instance)).ChangeBgm((((GameScene)(<sceneConf>5__4)).MusicId));
								goto IL_0769;
							case 14:
								((EventDispatcherComponent)(((Entity)(<>8__1.uiComp)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_LoadingProgress
								{
									Percent = 1908845755
								}));
								goto IL_0546;
							case 13:
								eTTask3 = ((ETTask<GameObject>)(((SceneLoaderComponent)(<sceneLoaderComponent>5__3)).LoadScene((ALoader)(((EventWithRes<Evt_SceneChangeLoadBoot>)(sceneChangeLoadBootEvent)).GetLoader()), ((int)((Entity)(<currentScene>5__2)).Id), (string)(""), (Action<float>)((Action<float>)((float f) =>
								{
									float num3 = SceneChangeLoadBootEvent.CalculateSceneLoadProgress((f), (1913848805), (LOAD_SCENE_RATIO));
									Log.Info((string)(ZString.Format((string)("OnEventResLoading={0}"), (num3))));
									((EventDispatcherComponent)(((Entity)(<>8__1.uiComp)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_LoadingProgress
									{
										Percent = num3
									}));
								})), (((byte)(0))) != 0, (StoryResourceScopeComponent)(null)))).GetAwaiter();
								if (!((ETTask<GameObject>)(eTTask3)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_04fa;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								<>8__1 = new <>c__DisplayClass6_0();
								<>8__1.uiComp = ((Entity)(this.scene)).GetComponent<YIUIComponent>();
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 18;
									continue;
								}
								goto IL_0173;
							case 22:
								((ETTask)(eTTask)).GetResult();
								goto IL_05c2;
							case 23:
								((ETTask)(eTTask)).GetResult();
								<>8__1 = null;
								goto end_IL_0037;
							case 18:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 27:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_07c8;
							case 24:
								if (!ClientEntryViewEvent.WarmedBeforeCommon)
								{
									num2 = 2;
									continue;
								}
								goto IL_05c2;
							case 9:
								eTTask3 = (ETTask<GameObject>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_04fa;
							case 5:
								((EventDispatcherComponent)(((Entity)(<>8__1.uiComp)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_LoadingProgress
								{
									Percent = LOAD_SCENE_RATIO
								}));
								num2 = ((((CBasesScene)(<sceneConf>5__4)).AdditiveSceneReskeys.Length != 0) ? 11 : 14);
								continue;
							case 19:
								((ETTask<List<GameObject>>)(eTTask2)).GetResult();
								goto IL_0546;
							case 12:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0643;
							case 2:
								eTTask = ((ETTask)(SceneChangeLoadBootEvent.RunBootWarmup((ShaderPreLoader)(shaderPreLoader)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0643;
							case 4:
								Log.Info((string)("[ShaderPreloader][启动编译] 进登录前的 shader 预热已结束，继续加载启动场景"));
								break;
							case 17:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0173;
							case 0:
								num = (<>1__state = 2);
								<>u__1 = eTTask3;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask3)), ref this);
								return;
							case 15:
							{
								((ETTask)(eTTask)).GetResult();
								EventDispatcherComponent eventDispatcherComponent = ((Entity)(<>8__1.uiComp)).GetComponent<EventDispatcherComponent>();
								((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new Evt_LoadingTipText
								{
									TipText = "加载中"
								}));
								((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new Evt_LoadingProgress
								{
									Percent = 1913848805
								}));
								if (!string.IsNullOrEmpty(((CBasesScene)(<sceneConf>5__4)).SceneReskey))
								{
									num2 = 13;
									continue;
								}
								goto IL_06d8;
							}
							case 10:
								num = (<>1__state = 4);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 7:
								eTTask2 = (ETTask<List<GameObject>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03bd;
							case 21:
								num = (<>1__state = 3);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<List<GameObject>>*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 8:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_07c8;
							default:
								{
									shaderPreLoader = SingletonMono<ShaderPreLoader>.Instance;
									if ((UnityEngine.Object)(shaderPreLoader) != (UnityEngine.Object)(null))
									{
										num2 = 24;
										continue;
									}
									goto IL_05c2;
								}
								IL_0546:
								num2 = 20;
								continue;
								IL_06d8:
								num2 = 5;
								continue;
								IL_0643:
								num2 = 22;
								continue;
								IL_03bd:
								num2 = 19;
								continue;
								IL_07c8:
								num2 = 23;
								continue;
								IL_05c2:
								num2 = 4;
								continue;
								IL_0173:
								num2 = 15;
								continue;
								IL_0769:
								num2 = 8;
								continue;
								IL_04fa:
								num2 = 6;
								continue;
							}
							goto IL_078d;
							continue;
							end_IL_0037:
							break;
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
					<currentScene>5__2 = null;
					<sceneLoaderComponent>5__3 = null;
					<sceneConf>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<currentScene>5__2 = null;
				<sceneLoaderComponent>5__3 = null;
				<sceneConf>5__4 = null;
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

		private static float LOAD_SCENE_RATIO = 1852678144;

		private static float LOAD_SCENE_ADDITIVE_RATIO = 1674237483;

		protected override bool IsEventLoaderPinned => (byte)(1) != 0;

		private static float CalculateSceneLoadProgress(float progress, float min, float max)
		{
			return ExprUtility.Add((min), (progress * (max - min)));
		}

		protected unsafe override void Init(Scene scene, ref Evt_SceneChangeLoadBoot a)
		{
			((EventWithRes<Evt_SceneChangeLoadBoot>)(this)).Init((Scene)(scene), ref a);
			((VGameAudioManager)(VGameAudioManager.Instance)).LoadingBeginFadeOutBGM();
		}

		[AsyncStateMachine(typeof(<Run>d__6))]
		protected unsafe override ETTask Run(Scene scene, Evt_SceneChangeLoadBoot args)
		{
			<Run>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeLoadBootEvent.<Run>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal static bool ShouldWarmupBeforeCommon(ShaderPreLoader preloader)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((!((ShaderPreLoader)(preloader)).HasCachedBootWarmup) ? 2 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					num = (((UnityEngine.Object)(preloader) == (UnityEngine.Object)(null) || RenderManager.isInBattleScene) ? 4 : 3);
					break;
				case 2:
					return (ShaderPreLoader.HasValidBootShaderCache() ? 1 : 0) == 0;
				}
			}
		}

		internal unsafe static ETTask RunBootWarmup(ShaderPreLoader preloader)
		{
			<>c__DisplayClass8_0 obj = default;
			obj.preloader = preloader;
			obj.cachedTask = ((ShaderPreLoader)(obj.preloader)).HasCachedBootWarmup;
			return Warmup(ref *(SceneChangeLoadBootEvent.<>c__DisplayClass8_0*)((UIntPtr)(&obj)));
		}

		private static ETTask PreloadBootShaders(ShaderPreLoader preloader)
		{
			ETTask eTTask = ETTask.Create((((byte)(0))) != 0);
			((ShaderPreLoader)(preloader)).PreloadCommonShader((ETTask)(eTTask), (List<string>)(SceneChangeLoadBootEvent.CollectBootWarmupUnits((ShaderPreLoader.CachedBootScope)(ExprUtility.Multiply((961009273), (-355420265))))));
			return eTTask;
		}

		public static List<string> CollectBootWarmupUnits(ShaderPreLoader.CachedBootScope scope = ShaderPreLoader.CachedBootScope.AllUnits)
		{
			int num = 2;
			Tables tables = default;
			List<string> list = default;
			CBasesScene current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					tables = CfgManager.tables;
					if (((uint)scope & (uint)2) != 0)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					list.Add("BattleCommon");
					goto IL_0078;
				default:
					list = new List<string>();
					if (((uint)scope & (uint)(1)) != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0078;
				case 0:
					{
						List<CBasesScene>.Enumerator enumerator = ((TbScene)(((Tables)(tables)).TbScene)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_012b:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a5;
										}
										num = 1;
										continue;
									case 2:
										list.Add(((CBasesScene)(current)).SceneReskey);
										if (((CBasesScene)(current)).AdditiveSceneReskeys != null)
										{
											num = 0;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current is GameScene)
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										list.AddRange(((CBasesScene)(current)).AdditiveSceneReskeys);
										break;
									}
									goto IL_012b;
									continue;
									end_IL_00a5:
									break;
								}
								break;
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
						break;
					}
					IL_0078:
					num = 3;
					continue;
				}
				break;
			}
			num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((uint)scope & (uint)(4)) != 0)
					{
						goto IL_017c;
					}
					break;
				case 1:
				{
					List<CCharacter>.Enumerator enumerator2 = ((TbCharacter)(((Tables)(tables)).TbCharacter)).GetCCharacters().GetEnumerator();
					try
					{
						while (true)
						{
							IL_020b:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_01c7;
									}
									num = 1;
									continue;
								}
								CCharacter current2 = enumerator2.Current;
								list.Add(((CUnit)(current2)).Prefab);
								goto IL_020b;
								continue;
								end_IL_01c7:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
				IL_017c:
				num = 1;
			}
			num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((uint)scope & (uint)8) != 0)
					{
						goto IL_0267;
					}
					break;
				case 0:
				{
					List<CPuppet>.Enumerator enumerator3 = ((TbPuppet)(((Tables)(tables)).TbPuppet)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_02b1:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator3.MoveNext())
									{
										goto end_IL_029e;
									}
									num = 1;
									continue;
								}
								CPuppet current3 = enumerator3.Current;
								list.Add(((CUnit)(current3)).Prefab);
								goto IL_02b1;
								continue;
								end_IL_029e:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
				IL_0267:
				num = 0;
			}
			num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((uint)scope & (uint)64) != 0)
					{
						goto IL_0347;
					}
					break;
				case 1:
				{
					List<CBattleItem>.Enumerator enumerator4 = ((TbBattleItem)(((Tables)(tables)).TbBattleItem)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_038f:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator4.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0375;
								}
								CBattleItem current4 = enumerator4.Current;
								list.Add(((CUnit)(current4)).Prefab);
								goto IL_038f;
								continue;
								end_IL_0375:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
				IL_0347:
				num = 1;
			}
			return list;
		}
	}
}
