namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class SceneChangeLoadBattleEvent : ABattleResLoadEvent
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<float> <>9__15_0;

			public static Action<float> <>9__16_0;

			public static Action<float> <>9__27_0;

			public static Action<float> <>9__27_1;

			public static Action<float> <>9__39_0;

			internal void <GetSerializedLoadProgress>b__15_0(float p)
			{
				int num = 2;
				ProgressService progressService = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						((ProgressService)(progressService)).Report((ProgressSegment)(BattleProgress.Serialized), (p));
						return;
					}
					ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
					if (progressService2 == null)
					{
						progressService = progressService2;
						num = 0;
					}
					else
					{
						progressService = progressService2;
						num = 1;
					}
				}
			}

			internal void <SchedulePreInstantiateLoads>b__16_0(float p)
			{
				int num = 0;
				ProgressService progressService = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 1:
						((ProgressService)(progressService)).Report((ProgressSegment)(BattleProgress.PreInstantiate), (p));
						return;
					}
					ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
					if (progressService2 == null)
					{
						progressService = progressService2;
						num = 2;
					}
					else
					{
						progressService = progressService2;
						num = 1;
					}
				}
			}

			internal void <LoadScene>b__27_0(float f)
			{
				int num = 1;
				ProgressService progressService = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
						((ProgressService)(progressService)).Report((ProgressSegment)(BattleProgress.MainScene), (f));
						return;
					}
					ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
					if (progressService2 == null)
					{
						progressService = progressService2;
						num = 2;
					}
					else
					{
						progressService = progressService2;
						num = 0;
					}
				}
			}

			internal void <LoadScene>b__27_1(float f)
			{
				int num = 0;
				ProgressService progressService = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 1:
						((ProgressService)(progressService)).Report((ProgressSegment)(BattleProgress.AdditiveScene), (f));
						return;
					}
					ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
					if (progressService2 == null)
					{
						progressService = progressService2;
						num = 2;
					}
					else
					{
						progressService = progressService2;
						num = 1;
					}
				}
			}

			internal void <StartShaderWarmup>b__39_0(float p)
			{
				int num = 1;
				ProgressService progressService = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
						((ProgressService)(progressService)).Report((ProgressSegment)(BattleProgress.ShaderWarmup), (p));
						return;
					}
					ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
					if (progressService2 == null)
					{
						progressService = progressService2;
						num = 2;
					}
					else
					{
						progressService = progressService2;
						num = 0;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadCutScene>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_SceneChangeLoadBattle args;

			public SceneChangeLoadBattleEvent <>4__this;

			private IDisposable <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneChangeLoadBattleEvent sceneChangeLoadBattleEvent = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0159;
					}
					int num2 = 1;
					ProgressService progressService4 = default;
					ref <LoadCutScene>d__28 reference3 = default;
					object obj2 = default;
					ProgressService progressService = default;
					ref <LoadCutScene>d__28 reference2 = default;
					while (true)
					{
						ref <LoadCutScene>d__28 reference;
						object obj;
						switch (num2)
						{
						case 7:
						{
							ProgressService progressService3 = ET.Singleton<ProgressService>.Instance;
							if (progressService3 == null)
							{
								progressService4 = progressService3;
								num2 = 0;
							}
							else
							{
								progressService4 = progressService3;
								num2 = 6;
							}
							continue;
						}
						default:
							num2 = (BattleCutsceneStreaming.Adopt((HashSet<string>)(args.Cutscenes)) ? 7 : 2);
							continue;
						case 0:
							goto end_IL_0034;
						case 3:
							reference3.<>7__wrap1 = (IDisposable)obj2;
							break;
						case 6:
							((ProgressService)(progressService4)).Skip((ProgressSegment)(BattleProgress.CutScene));
							goto end_IL_0034;
						case 2:
						{
							ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
							if (progressService2 == null)
							{
								progressService = progressService2;
								reference2 = ref this;
								num2 = 5;
							}
							else
							{
								progressService = progressService2;
								reference2 = ref this;
								num2 = 4;
							}
							continue;
						}
						case 5:
							reference = ref reference2;
							obj = null;
							goto IL_0148;
						case 4:
							{
								reference = ref reference2;
								obj = ((ProgressService)(progressService)).Scope((ProgressSegment)(BattleProgress.CutScene));
								goto IL_0148;
							}
							IL_0148:
							obj2 = obj;
							reference3 = ref reference;
							num2 = 3;
							continue;
						}
						goto IL_0159;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_0159:
					try
					{
						num2 = ((num != 0) ? 3 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01db;
							default:
								eTTask = ((ETTask)(((SceneChangeLoadBattleEvent)(sceneChangeLoadBattleEvent)).LoadCutSceneFull((HashSet<string>)(args.Cutscenes)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01db;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01db:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 1:
								if (<>7__wrap1 != null)
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								<>7__wrap1.Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = null;
						break;
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadCutSceneFull>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneChangeLoadBattleEvent <>4__this;

			public HashSet<string> cutscenes;

			private ResLoader <tempLoader>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneChangeLoadBattleEvent sceneChangeLoadBattleEvent = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 1, 
						1 => 8, 
						0 => 4, 
						_ => 3, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 0:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((SceneChangeLoadBattleEvent)(sceneChangeLoadBattleEvent)).LoadCutsceneAssets((ResLoader)(<tempLoader>5__2), (HashSet<string>)(cutscenes)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0071;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0071;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0295;
						case 2:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((SceneChangeLoadBattleEvent)(sceneChangeLoadBattleEvent)).PrewarmCutsceneCharacters((ResLoader)(<tempLoader>5__2), (HashSet<string>)(cutscenes)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0295;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							<tempLoader>5__2 = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)("BattleCutSceneLoader"), (((byte)(1))) != 0, (((byte)(1))) != 0) as ResLoader;
							eTTask = ((ETTask)(((SceneChangeLoadBattleEvent)(sceneChangeLoadBattleEvent)).LoadCutsceneConfigs((ResLoader)(<tempLoader>5__2), (HashSet<string>)(cutscenes)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_009c;
						case 9:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0071:
							num2 = 2;
							continue;
							IL_0295:
							num2 = 6;
							continue;
							IL_009c:
							num2 = 0;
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
					<tempLoader>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<tempLoader>5__2 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadCutsceneAssets>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public HashSet<string> cutscenes;

			public ResLoader tempLoader;

			public SceneChangeLoadBattleEvent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneChangeLoadBattleEvent sceneChangeLoadBattleEvent = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						HashSet<string>.Enumerator enumerator = cutscenes.GetEnumerator();
						try
						{
							Cutscene cutscene = default;
							List<string> list = default;
							string text = default;
							int num3 = default;
							while (true)
							{
								switch (0)
								{
								default:
									if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										break;
									}
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
										{
											string text2 = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
											cutscene = ((CutsceneCache)(ET.Singleton<CutsceneCache>.Instance)).GetCutscene((string)(text2));
											if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
											{
												goto IL_007d;
											}
											break;
										}
										case 0:
										{
											VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
											try
											{
												num2 = 2;
												while (true)
												{
													switch (num2)
													{
													case 3:
														((ALoader)(tempLoader)).AddLoadTask((string)(text));
														goto IL_010d;
													case 0:
														if (num3 >= list.Count)
														{
															goto end_IL_00dc;
														}
														num2 = 1;
														continue;
													default:
														((Cutscene)(cutscene)).GetDependencies((List<string>)(list), (List<Func<ETTask>>)(null));
														num3 = 0;
														break;
													case 1:
														text = list[num3];
														if (SerializedPrefabMap.GetSerializeFileInfoByName((string)(text)).FileIndex == -1)
														{
															num2 = 3;
															continue;
														}
														goto IL_010d;
													case 4:
														{
															num3 += ExprUtility.Xor((-2097817526), (-2097817525));
															break;
														}
														IL_010d:
														num2 = 4;
														continue;
													}
													num2 = 0;
													continue;
													end_IL_00dc:
													break;
												}
											}
											finally
											{
												num2 = 1;
												while (true)
												{
													switch (num2)
													{
													case 0:
														((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
														break;
													default:
														if (num < 0)
														{
															num2 = 0;
															continue;
														}
														break;
													}
													break;
												}
											}
											break;
										}
										}
										break;
										IL_007d:
										num2 = 0;
									}
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_024d;
									}
									break;
								case 1:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_024d:
								num2 = 1;
							}
						}
						num2 = 3;
					}
					else
					{
						num2 = 0;
					}
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_032e;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(((ALoader)(tempLoader)).StartLoadTaskAsync((Action<float>)(new Action<float>(sceneChangeLoadBattleEvent.OnResLoading2))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_032e;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_032e:
							num2 = 1;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadCutsceneConfigs>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public HashSet<string> cutscenes;

			public ResLoader tempLoader;

			private VGame.Core.Pool.PooledObject<List<string>> <__configs>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					List<string> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__configs>5__2 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
					}
					try
					{
						int num2;
						if (num != 0)
						{
							switch (0)
							{
							}
							HashSet<string>.Enumerator enumerator = cutscenes.GetEnumerator();
							try
							{
								Cutscene cutscene = default;
								string text = default;
								while (true)
								{
									IL_011e:
									num2 = 2;
									while (true)
									{
										switch (num2)
										{
										case 0:
											((Cutscene)(cutscene)).GetManifestConfigDependencies((List<string>)(list));
											break;
										case 1:
											Log.Error((string)(ZString.Format((string)("加载cutscene失败: {0}"), (string)(text))));
											break;
										default:
											text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
											cutscene = ((CutsceneCache)(ET.Singleton<CutsceneCache>.Instance)).InstantiateAndCacheCutscene((string)(text));
											num2 = ((!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null)) ? 0 : 1);
											continue;
										case 2:
											if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												num2 = 3;
												continue;
											}
											goto end_IL_009c;
										}
										goto IL_011e;
										continue;
										end_IL_009c:
										break;
									}
									break;
								}
							}
							finally
							{
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									default:
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											goto IL_0193;
										}
										break;
									case 0:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0193:
									num2 = 0;
								}
							}
							num2 = 4;
						}
						else
						{
							num2 = 0;
						}
						ETTask eTTask = default;
						int num3 = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01db;
							case 1:
								eTTask = ((ETTask)(((ALoader)(tempLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01db;
							default:
								num3 = 0;
								goto IL_0258;
							case 6:
								((ALoader)(tempLoader)).AddLoadTask((string)(list[num3]));
								num3 = ExprUtility.Add((num3), (1));
								goto IL_0258;
							case 5:
								num2 = ((num3 >= list.Count) ? 1 : 6);
								continue;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01db:
								num2 = 3;
								continue;
								IL_0258:
								num2 = 5;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_0358;
								}
								break;
							case 0:
								((IDisposable)<__configs>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0358:
							num2 = 0;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__configs>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__configs>5__2 = default;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadDependentResources>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public Evt_SceneChangeLoadBattle a;

			public SceneChangeLoadBattleEvent <>4__this;

			private IDisposable <>7__wrap1;

			private ETTask<bool> <stageLoad>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneChangeLoadBattleEvent sceneChangeLoadBattleEvent = <>4__this;
				try
				{
					int num2 = 2;
					ProgressService progressService = default;
					ref <LoadDependentResources>d__22 reference2 = default;
					ref <LoadDependentResources>d__22 reference3 = default;
					object obj2 = default;
					while (true)
					{
						ref <LoadDependentResources>d__22 reference;
						object obj;
						switch (num2)
						{
						case 3:
						{
							ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
							if (progressService2 == null)
							{
								progressService = progressService2;
								reference2 = ref this;
								num2 = 0;
							}
							else
							{
								progressService = progressService2;
								reference2 = ref this;
								num2 = 4;
							}
							continue;
						}
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 3;
								continue;
							}
							break;
						case 1:
							reference3.<>7__wrap1 = (IDisposable)obj2;
							break;
						case 0:
							reference = ref reference2;
							obj = null;
							goto IL_00c9;
						case 4:
							{
								reference = ref reference2;
								obj = ((ProgressService)(progressService)).Scope((ProgressSegment)(BattleProgress.EventRes));
								goto IL_00c9;
							}
							IL_00c9:
							obj2 = obj;
							reference3 = ref reference;
							num2 = 1;
							continue;
						}
						break;
					}
					try
					{
						num2 = ((num != 0) ? 4 : 2);
						ETTask<bool> eTTask = default;
						ETTask eTTask2 = default;
						ETTask eTTask4 = default;
						ref <LoadDependentResources>d__22 reference5 = default;
						Scene scene = default;
						ETTask eTTask6 = default;
						ref <LoadDependentResources>d__22 reference6 = default;
						object obj4 = default;
						while (true)
						{
							ETTask eTTask3;
							ref <LoadDependentResources>d__22 reference4;
							object obj3;
							switch (num2)
							{
							case 0:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0170;
							case 12:
								num = (<>1__state = 0);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 7:
								eTTask3 = eTTask4;
								reference4 = ref reference5;
								obj3 = null;
								goto IL_037e;
							case 8:
							{
								scene = ((Scene)(this.scene)).CurrentScene();
								bool flag = SceneChangeLoadBattleEvent.NeedsPreBattleStage((Scene)(this.scene), (a));
								ETTask eTTask7 = ((SceneChangeLoadBattleEvent)(sceneChangeLoadBattleEvent)).<>n__1((Scene)(this.scene), (a));
								if (!flag)
								{
									reference5 = ref this;
									eTTask4 = eTTask7;
									num2 = 7;
								}
								else
								{
									reference5 = ref this;
									eTTask4 = eTTask7;
									num2 = 1;
								}
								continue;
							}
							case 5:
								((ETTask)(eTTask2)).GetResult();
								if (<stageLoad>5__3 != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_012f;
							case 1:
								eTTask3 = eTTask4;
								reference4 = ref reference5;
								obj3 = ((PreBattleViewComponent)(((Entity)(scene)).GetComponent<PreBattleViewComponent>())).LoadStageAssetsAsync();
								goto IL_037e;
							case 6:
							{
								ETTask eTTask5 = eTTask6;
								reference6.<stageLoad>5__3 = (ETTask<bool>)obj4;
								eTTask2 = ((ETTask)(eTTask5)).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 12;
									continue;
								}
								goto IL_0126;
							}
							default:
								num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 8);
								continue;
							case 3:
								eTTask = ((ETTask<bool>)(<stageLoad>5__3)).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 11;
									continue;
								}
								goto IL_0170;
							case 11:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 2:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0126;
							case 10:
								((ETTask<bool>)(eTTask)).GetResult();
								goto IL_012f;
							case 9:
								{
									<stageLoad>5__3 = null;
									break;
								}
								IL_0170:
								num2 = 10;
								continue;
								IL_037e:
								obj4 = obj3;
								reference6 = ref reference4;
								eTTask6 = eTTask3;
								num2 = 6;
								continue;
								IL_0126:
								num2 = 5;
								continue;
								IL_012f:
								num2 = 9;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 2:
								<>7__wrap1.Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							case 1:
								if (<>7__wrap1 != null)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							break;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = null;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadScene>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public GameScene sceneConf;

			public Evt_SceneChangeLoadBattle args;

			public SceneChangeLoadBattleEvent <>4__this;

			private SceneLoaderComponent <sceneLoaderComponent>5__2;

			private Scene <currentScene>5__3;

			private IDisposable <>7__wrap3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneChangeLoadBattleEvent sceneChangeLoadBattleEvent = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						num2 = 7;
						ref <LoadScene>d__27 reference2 = default;
						ProgressService progressService = default;
						object obj2 = default;
						ref <LoadScene>d__27 reference3 = default;
						while (true)
						{
							ref <LoadScene>d__27 reference;
							object obj;
							switch (num2)
							{
							case 0:
								goto IL_007e;
							case 5:
								Log.Info((string)(ZString.Format((string)("[BattleFlow] mainScene skipped (stage={0})"), (EBattleResStage)(((byte)args.Stage)))));
								goto IL_01d1;
							case 8:
								<currentScene>5__3 = ((Scene)(this.scene)).CurrentScene();
								if (args.bSkipMainScene)
								{
									num2 = 5;
									continue;
								}
								goto IL_01d1;
							case 9:
								reference = ref reference2;
								obj = null;
								goto IL_01fd;
							case 4:
								reference = ref reference2;
								obj = ((ProgressService)(progressService)).Scope((ProgressSegment)(BattleProgress.MainScene));
								goto IL_01fd;
							case 6:
								goto end_IL_0037;
							case 1:
								goto IL_015f;
							case 2:
							{
								Scene scene = this.scene;
								TraceRt.ViewEnter((90113456));
								SceneLoaderComponent sceneLoaderComponent = ((Entity)(scene)).GetOrAddComponent<SceneLoaderComponent>();
								TraceRt.ViewExit();
								<sceneLoaderComponent>5__2 = sceneLoaderComponent;
								if (sceneConf != null)
								{
									num2 = 8;
									continue;
								}
								goto end_IL_002b;
							}
							case 3:
								goto IL_01bc;
								IL_01fd:
								obj2 = obj;
								reference3 = ref reference;
								num2 = 6;
								continue;
								IL_01d1:
								num2 = 1;
								continue;
							}
							if (num != (1))
							{
								num2 = 2;
								continue;
							}
							goto IL_0583;
							IL_01bc:
							if (!args.bSkipMainScene)
							{
								num2 = 0;
								continue;
							}
							goto IL_04e7;
							IL_007e:
							ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
							if (progressService2 == null)
							{
								progressService = progressService2;
								reference2 = ref this;
								num2 = 9;
							}
							else
							{
								progressService = progressService2;
								reference2 = ref this;
								num2 = 4;
							}
							continue;
							IL_015f:
							if (!args.bOutsideBattle)
							{
								num2 = 3;
								continue;
							}
							goto IL_04e7;
							continue;
							end_IL_0037:
							break;
						}
						reference3.<>7__wrap3 = (IDisposable)obj2;
					}
					try
					{
						num2 = ((num == 0) ? 4 : 1);
						ETTask<GameObject> eTTask = default;
						SceneLoaderComponent sceneLoaderComponent3 = default;
						ALoader aLoader2 = default;
						int num4 = default;
						object obj4 = default;
						Action<float> action2 = default;
						while (true)
						{
							SceneLoaderComponent sceneLoaderComponent2;
							ALoader aLoader;
							int num3;
							object obj3;
							Action<float> action;
							switch (num2)
							{
							case 0:
								eTTask = ((ETTask<GameObject>)(((SceneLoaderComponent)(sceneLoaderComponent3)).LoadScene((ALoader)(aLoader2), (num4), (string)(obj4), (Action<float>)(action2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (StoryResourceScopeComponent)(null)))).GetAwaiter();
								if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_02ac;
							case 3:
								sceneLoaderComponent2 = sceneLoaderComponent3;
								aLoader = aLoader2;
								num3 = num4;
								obj3 = obj4;
								action = (<>c.<>9__27_0 = (float f) =>
								{
									int num7 = 1;
									ProgressService progressService9 = default;
									while (true)
									{
										switch (num7)
										{
										default:
										{
											ProgressService progressService10 = ET.Singleton<ProgressService>.Instance;
											if (progressService10 == null)
											{
												progressService9 = progressService10;
												num7 = 2;
											}
											else
											{
												progressService9 = progressService10;
												num7 = 0;
											}
											break;
										}
										case 2:
											return;
										case 0:
											((ProgressService)(progressService9)).Report((ProgressSegment)(BattleProgress.MainScene), (f));
											return;
										}
									}
								});
								goto IL_0383;
							default:
								sceneLoaderComponent2 = <sceneLoaderComponent>5__2;
								aLoader = ((EventWithRes<Evt_SceneChangeLoadBattle>)(sceneChangeLoadBattleEvent)).GetLoader();
								num3 = (int)((Entity)(<currentScene>5__3)).Id;
								obj3 = "";
								action = <>c.<>9__27_0;
								if (action == null)
								{
									action2 = action;
									obj4 = obj3;
									num4 = num3;
									aLoader2 = aLoader;
									sceneLoaderComponent3 = sceneLoaderComponent2;
									num2 = 3;
									continue;
								}
								goto IL_0383;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 4:
								eTTask = (ETTask<GameObject>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02ac;
							case 5:
								{
									((ETTask<GameObject>)(eTTask)).GetResult();
									break;
								}
								IL_02ac:
								num2 = 5;
								continue;
								IL_0383:
								action2 = action;
								obj4 = obj3;
								num4 = num3;
								aLoader2 = aLoader;
								sceneLoaderComponent3 = sceneLoaderComponent2;
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 2:
								if (<>7__wrap3 != null)
								{
									num2 = 0;
									continue;
								}
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 2;
									continue;
								}
								break;
							case 0:
								<>7__wrap3.Dispose();
								break;
							}
							break;
						}
					}
					num2 = 2;
					goto IL_0419;
					IL_0419:
					ref <LoadScene>d__27 reference5 = default;
					ProgressService progressService4 = default;
					ProgressService progressService3 = default;
					object obj6 = default;
					ref <LoadScene>d__27 reference6 = default;
					while (true)
					{
						ref <LoadScene>d__27 reference4;
						object obj5;
						switch (num2)
						{
						case 0:
							break;
						case 7:
							goto IL_0465;
						case 1:
							reference4 = ref reference5;
							obj5 = null;
							goto IL_0572;
						case 5:
							goto IL_049f;
						case 9:
							goto end_IL_0419;
						default:
							<>7__wrap3 = null;
							Log.Info((string)("SceneChangeLoadBattleEvent Run LoadScene"));
							goto case 3;
						case 3:
							num2 = 6;
							continue;
						case 4:
							((ProgressService)(progressService4)).Skip((ProgressSegment)(BattleProgress.MainScene));
							goto case 3;
						case 6:
							goto IL_0506;
						case 8:
							{
								reference4 = ref reference5;
								obj5 = ((ProgressService)(progressService3)).Scope((ProgressSegment)(BattleProgress.AdditiveScene));
								goto IL_0572;
							}
							IL_0572:
							obj6 = obj5;
							reference6 = ref reference4;
							num2 = 9;
							continue;
						}
						if (!args.bSkipMainScene)
						{
							num2 = 5;
							continue;
						}
						goto IL_082c;
						IL_0506:
						if (((CBasesScene)(sceneConf)).AdditiveSceneReskeys.Length != 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_082c;
						IL_0465:
						ProgressService progressService5 = ET.Singleton<ProgressService>.Instance;
						if (progressService5 == null)
						{
							progressService4 = progressService5;
							num2 = 3;
						}
						else
						{
							progressService4 = progressService5;
							num2 = 4;
						}
						continue;
						IL_049f:
						ProgressService progressService6 = ET.Singleton<ProgressService>.Instance;
						if (progressService6 == null)
						{
							progressService3 = progressService6;
							reference5 = ref this;
							num2 = 1;
						}
						else
						{
							progressService3 = progressService6;
							reference5 = ref this;
							num2 = 8;
						}
						continue;
						end_IL_0419:
						break;
					}
					reference6.<>7__wrap3 = (IDisposable)obj6;
					goto IL_0583;
					IL_082c:
					num2 = 0;
					goto IL_07a1;
					IL_07a1:
					ProgressService progressService8 = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((ProgressService)(progressService8)).Skip((ProgressSegment)(BattleProgress.AdditiveScene));
							goto case 3;
						default:
							<>7__wrap3 = null;
							Log.Info((string)("SceneChangeLoadBattleEvent Run LoadSceneAddition"));
							goto case 3;
						case 1:
							((SceneChangeLoadBattleEvent)(sceneChangeLoadBattleEvent)).StartMirrorShaderWarmup();
							goto end_IL_07a1;
						case 4:
							if (!args.bOutsideBattle)
							{
								num2 = 1;
								break;
							}
							goto end_IL_07a1;
						case 3:
							num2 = 4;
							break;
						case 0:
						{
							ProgressService progressService7 = ET.Singleton<ProgressService>.Instance;
							if (progressService7 == null)
							{
								progressService8 = progressService7;
								num2 = 3;
							}
							else
							{
								progressService8 = progressService7;
								num2 = 5;
							}
							break;
						}
						}
						continue;
						end_IL_07a1:
						break;
					}
					goto end_IL_002b;
					IL_04e7:
					num2 = 7;
					goto IL_0419;
					IL_0583:
					try
					{
						num2 = 4;
						Action<float> action3 = default;
						object obj7 = default;
						int num5 = default;
						ALoader aLoader3 = default;
						SceneLoaderComponent sceneLoaderComponent4 = default;
						ETTask<List<GameObject>> eTTask2 = default;
						while (true)
						{
							SceneLoaderComponent sceneLoaderComponent5;
							ALoader aLoader4;
							int num6;
							object obj8;
							Action<float> action4;
							switch (num2)
							{
							case 6:
								sceneLoaderComponent5 = <sceneLoaderComponent>5__2;
								aLoader4 = ((EventWithRes<Evt_SceneChangeLoadBattle>)(sceneChangeLoadBattleEvent)).GetLoader();
								num6 = (int)((Entity)(<currentScene>5__3)).Id;
								obj8 = "";
								action4 = <>c.<>9__27_1;
								if (action4 == null)
								{
									action3 = action4;
									obj7 = obj8;
									num5 = num6;
									aLoader3 = aLoader4;
									sceneLoaderComponent4 = sceneLoaderComponent5;
									num2 = 3;
									continue;
								}
								goto IL_0714;
							case 0:
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<List<GameObject>>*)((UIntPtr)(&eTTask2)), ref this);
								return;
							default:
								num2 = ((num != (1)) ? 6 : 2);
								continue;
							case 3:
								sceneLoaderComponent5 = sceneLoaderComponent4;
								aLoader4 = aLoader3;
								num6 = num5;
								obj8 = obj7;
								action4 = (<>c.<>9__27_1 = (float f) =>
								{
									int num7 = 0;
									ProgressService progressService9 = default;
									while (true)
									{
										switch (num7)
										{
										case 2:
											return;
										default:
										{
											ProgressService progressService10 = ET.Singleton<ProgressService>.Instance;
											if (progressService10 == null)
											{
												progressService9 = progressService10;
												num7 = 2;
											}
											else
											{
												progressService9 = progressService10;
												num7 = 1;
											}
											break;
										}
										case 1:
											((ProgressService)(progressService9)).Report((ProgressSegment)(BattleProgress.AdditiveScene), (f));
											return;
										}
									}
								});
								goto IL_0714;
							case 2:
								eTTask2 = (ETTask<List<GameObject>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0636;
							case 1:
								eTTask2 = ((ETTask<List<GameObject>>)(((SceneLoaderComponent)(sceneLoaderComponent4)).LoadSceneAddition((ALoader)(aLoader3), (num5), (string)(obj7), (Action<float>)(action3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (StoryResourceScopeComponent)(null)))).GetAwaiter();
								if (!((ETTask<List<GameObject>>)(eTTask2)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0636;
							case 5:
								{
									((ETTask<List<GameObject>>)(eTTask2)).GetResult();
									break;
								}
								IL_0636:
								num2 = 5;
								continue;
								IL_0714:
								action3 = action4;
								obj7 = obj8;
								num5 = num6;
								aLoader3 = aLoader4;
								sceneLoaderComponent4 = sceneLoaderComponent5;
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								<>7__wrap3.Dispose();
								break;
							case 2:
								if (<>7__wrap3 != null)
								{
									num2 = 1;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							break;
						}
					}
					num2 = 2;
					goto IL_07a1;
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<sceneLoaderComponent>5__2 = null;
					<currentScene>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<sceneLoaderComponent>5__2 = null;
				<currentScene>5__3 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrewarmCutsceneCharacters>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public HashSet<string> cutscenes;

			public ResLoader tempLoader;

			private VGame.Core.Pool.PooledObject<HashSet<int>> <__characterIds>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					HashSet<int> hashSet = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__characterIds>5__2 = VGame.Core.Pool.HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
					}
					try
					{
						int num2;
						if (num != 0)
						{
							switch (0)
							{
							}
							HashSet<string>.Enumerator enumerator = cutscenes.GetEnumerator();
							try
							{
								Cutscene cutscene = default;
								while (true)
								{
									IL_00b1:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 1:
											if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												num2 = 2;
												continue;
											}
											goto end_IL_009c;
										case 0:
											((Cutscene)(cutscene)).CollectPooledCharacterIds((HashSet<int>)(hashSet));
											break;
										default:
										{
											string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
											cutscene = ((CutsceneCache)(ET.Singleton<CutsceneCache>.Instance)).GetCutscene((string)(text));
											if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
											{
												num2 = 0;
												continue;
											}
											break;
										}
										}
										goto IL_00b1;
										continue;
										end_IL_009c:
										break;
									}
									break;
								}
							}
							finally
							{
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									default:
										if (num < 0)
										{
											goto IL_0158;
										}
										break;
									case 0:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0158:
									num2 = 0;
								}
							}
							num2 = 0;
						}
						else
						{
							num2 = 3;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0191;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								eTTask = ((ETTask)(StoryCharacterPreloadUtil.PrewarmPoolsAsync((ALoader)(tempLoader), (IReadOnlyCollection<int>)(hashSet), (PoolEvictPolicy)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0191;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0191:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_0297;
								}
								break;
							case 0:
								((IDisposable)<__characterIds>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0297:
							num2 = 0;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__characterIds>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__characterIds>5__2 = default;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneChangeLoadBattleEvent <>4__this;

			public Scene scene;

			public Evt_SceneChangeLoadBattle args;

			private ETTask <shaderWarmup>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneChangeLoadBattleEvent sceneChangeLoadBattleEvent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008b;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 6);
							continue;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((SceneChangeLoadBattleEvent)(sceneChangeLoadBattleEvent)).WaitShaderWarmupAsync((ETTask)(<shaderWarmup>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_008b;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							TraceRt.PrewarmIfInstrumented();
							<shaderWarmup>5__2 = ((SceneChangeLoadBattleEvent)(sceneChangeLoadBattleEvent)).StartShaderWarmup();
							eTTask = ((ETTask)(((SceneChangeLoadBattleEvent)(sceneChangeLoadBattleEvent)).<>n__0((Scene)(scene), (args)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_020b;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020b;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_020b:
							num2 = 4;
							continue;
							IL_008b:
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
					<shaderWarmup>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<shaderWarmup>5__2 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitShaderWarmupAsync>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneChangeLoadBattleEvent <>4__this;

			public ETTask warmup;

			private ETTask <mirror>5__2;

			private float <waitStart>5__3;

			private IDisposable <>7__wrap3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneChangeLoadBattleEvent sceneChangeLoadBattleEvent = <>4__this;
				try
				{
					int num2 = 6;
					ProgressService progressService3 = default;
					ref <WaitShaderWarmupAsync>d__41 reference3 = default;
					ProgressService progressService = default;
					ShaderPreLoader shaderPreLoader = default;
					ref <WaitShaderWarmupAsync>d__41 reference = default;
					object obj = default;
					ETTask eTTask = default;
					object obj5 = default;
					float num5 = default;
					object obj3 = default;
					float num3 = default;
					object obj4 = default;
					while (true)
					{
						ref <WaitShaderWarmupAsync>d__41 reference2;
						object obj2;
						switch (num2)
						{
						case 2:
						{
							ProgressService progressService4 = ET.Singleton<ProgressService>.Instance;
							if (progressService4 == null)
							{
								progressService3 = progressService4;
								num2 = 10;
							}
							else
							{
								progressService3 = progressService4;
								num2 = 9;
							}
							continue;
						}
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 7;
								continue;
							}
							break;
						case 9:
							((ProgressService)(progressService3)).Skip((ProgressSegment)(BattleProgress.ShaderWarmup));
							goto case 10;
						case 4:
							reference2 = ref reference3;
							obj2 = ((ProgressService)(progressService)).Scope((ProgressSegment)(BattleProgress.ShaderWarmup));
							goto IL_020a;
						case 12:
						{
							ShaderPreLoader shaderPreLoader2 = SingletonMono<ShaderPreLoader>.Instance;
							if ((object)shaderPreLoader2 == null)
							{
								shaderPreLoader = shaderPreLoader2;
								num2 = 0;
							}
							else
							{
								shaderPreLoader = shaderPreLoader2;
								num2 = 11;
							}
							continue;
						}
						case 1:
						{
							<waitStart>5__3 = Time.realtimeSinceStartup;
							ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
							if (progressService2 == null)
							{
								progressService = progressService2;
								reference3 = ref this;
								num2 = 5;
							}
							else
							{
								progressService = progressService2;
								reference3 = ref this;
								num2 = 4;
							}
							continue;
						}
						case 7:
							<mirror>5__2 = sceneChangeLoadBattleEvent._mirrorShaderWarmup;
							sceneChangeLoadBattleEvent._mirrorShaderWarmup = null;
							num2 = ((warmup != null) ? 12 : 2);
							continue;
						case 0:
							num2 = 1;
							continue;
						case 5:
							reference2 = ref reference3;
							obj2 = null;
							goto IL_020a;
						case 10:
							num2 = 8;
							continue;
						case 3:
							reference.<>7__wrap3 = (IDisposable)obj;
							break;
						case 8:
							sceneChangeLoadBattleEvent._shaderWarmupPrefabs.Clear();
							goto end_IL_0032;
						case 11:
							{
								((ShaderPreLoader)(shaderPreLoader)).BeginBattleExtraWait();
								goto case 0;
							}
							IL_020a:
							obj = obj2;
							reference = ref reference2;
							num2 = 3;
							continue;
						}
						try
						{
							switch (0)
							{
							default:
								_ = 1;
								try
								{
									num2 = ((num != 0) ? 5 : 2);
									while (true)
									{
										switch (num2)
										{
										case 1:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_02fd;
										case 4:
											num = (<>1__state = 1);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 6:
											num = (<>1__state = 0);
											<>u__1 = eTTask;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
											return;
										case 0:
											((ETTask)(eTTask)).GetResult();
											goto end_IL_0253;
										case 3:
											eTTask = ((ETTask)(warmup)).GetAwaiter();
											if (!((ETTask)(eTTask)).IsCompleted)
											{
												num2 = 6;
												break;
											}
											goto IL_02e0;
										case 8:
											((ETTask)(eTTask)).GetResult();
											if (<mirror>5__2 != null)
											{
												num2 = 7;
												break;
											}
											goto end_IL_0253;
										case 2:
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_02e0;
										default:
											num2 = ((num != (1)) ? 3 : 1);
											break;
										case 7:
											{
												eTTask = ((ETTask)(<mirror>5__2)).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 4;
													break;
												}
												goto IL_02fd;
											}
											IL_02fd:
											num2 = 0;
											break;
											IL_02e0:
											num2 = 8;
											break;
										}
										continue;
										end_IL_0253:
										break;
									}
								}
								catch (Exception ex)
								{
									switch (0)
									{
									default:
										Log.Error((Exception)(ex));
										break;
									}
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 2:
									if (<>7__wrap3 != null)
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									<>7__wrap3.Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 1;
						while (true)
						{
							object obj6;
							float num6;
							string text;
							switch (num2)
							{
							case 3:
								obj6 = obj5;
								num6 = num5;
								text = "（已请求镜面分组）";
								goto IL_0532;
							case 2:
								obj6 = obj5;
								num6 = num5;
								text = string.Empty;
								goto IL_0532;
							default:
							{
								<>7__wrap3 = null;
								float num4 = Time.realtimeSinceStartup - <waitStart>5__3;
								if (<mirror>5__2 == null)
								{
									num5 = num4;
									obj5 = "[BattleShaderWarmup] 场景加载完成后 loading 额外等待预热 {0:F2}s{1}";
									num2 = 2;
								}
								else
								{
									num5 = num4;
									obj5 = "[BattleShaderWarmup] 场景加载完成后 loading 额外等待预热 {0:F2}s{1}";
									num2 = 3;
								}
								continue;
							}
							case 0:
								{
									Log.Info((string)(ZString.Format((string)(obj3), (num3), (string)(obj4))));
									sceneChangeLoadBattleEvent._shaderWarmupPrefabs.Clear();
									break;
								}
								IL_0532:
								obj4 = text;
								num3 = num6;
								obj3 = obj6;
								num2 = 0;
								continue;
							}
							break;
						}
						break;
						continue;
						end_IL_0032:
						break;
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					<mirror>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<mirror>5__2 = null;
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

		private const string BattleCommonWarmupGroup = "BattleCommon";

		private const string MirrorWarmupSuffix = "|mirror";

		private readonly List<string> _shaderWarmupPrefabs = new List<string>();

		private ETTask _mirrorShaderWarmup;

		[AsyncStateMachine(typeof(<Run>d__4))]
		protected unsafe override ETTask Run(Scene scene, Evt_SceneChangeLoadBattle args)
		{
			<Run>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeLoadBattleEvent.<Run>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnInitView(Scene scene, ref Evt_SceneChangeLoadBattle a)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).LoadingBeginFadeOutBGM();
		}

		protected override void GetDependentRes(Scene scene, Evt_SceneChangeLoadBattle evt, List<string> lstRes)
		{
			string text2 = default;
			string text = default;
			string text3 = default;
						goto __obf_state_316_default;
			__obf_state_316_6:
				if (!string.IsNullOrEmpty(text2))
				{
					goto __obf_state_316_5;
				}
				goto IL_00b6;
			__obf_state_316_0:
				((HashSet<string>)(evt.ListRes)).Add((string)(text));
				goto IL_00e4;
			__obf_state_316_default:
				text3 = TbEffect.CharacterEnterMaterialEffect;
				text = TbEffect.CharacterEnterOutBattleMaterialEffect;
				text2 = TbEffect.CharacterExitMaterialEffect;
				if (!string.IsNullOrEmpty(text3))
				{
					goto __obf_state_316_4;
				}
				goto IL_00c1;
			__obf_state_316_5:
				((HashSet<string>)(evt.ListRes)).Add((string)(text2));
				goto IL_00b6;
			__obf_state_316_4:
				((HashSet<string>)(evt.ListRes)).Add((string)(text3));
				goto IL_00c1;
			__obf_state_316_1:
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_316_0;
				}
				goto IL_00e4;
			__obf_state_316_3:
				{
					Evt_SceneChangeLoadBattle evt_SceneChangeLoadBattle = evt;
					TraceRt.ViewEnter((246087393));
					((ABattleResLoadEvent)(this)).GetDependentRes((Scene)(scene), (evt_SceneChangeLoadBattle), (List<string>)(lstRes));
					TraceRt.ViewExit();
					lstRes.Add("Character");
					lstRes.Add("Skill");
					((SceneChangeLoadBattleEvent)(this)).CollectShaderWarmupPrefabs((Scene)(scene), (evt));
					return;
				}
			IL_00b6:
				goto __obf_state_316_3;
			IL_00c1:
				goto __obf_state_316_1;
			IL_00e4:
				goto __obf_state_316_6;


		}

		protected unsafe override void CollectRoundEffects(Evt_SceneChangeLoadBattle evt)
		{
			switch (0)
			{
			default:
			{
				List<string> list = default;
				VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						List<CRoundEffect>.Enumerator enumerator = ((TbRoundEffect)(((Tables)(CfgManager.tables)).TbRoundEffect)).DataList.GetEnumerator();
						try
						{
							CRoundEffect current = default;
							while (true)
							{
								IL_00b2:
								int num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!list.Contains(((CRoundEffect)(current)).ResPath))
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0077;
										}
										num = 2;
										continue;
									case 1:
										list.Add(((CRoundEffect)(current)).ResPath);
										((HashSet<string>)(evt.ListRes)).Add((string)(((CRoundEffect)(current)).ResPath));
										break;
									}
									goto IL_00b2;
									continue;
									end_IL_0077:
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
						switch (0)
						{
						default:
						{
							List<CRoundScoreEffect>.Enumerator enumerator2 = ((TbRoundScoreEffect)(((Tables)(CfgManager.tables)).TbRoundScoreEffect)).DataList.GetEnumerator();
							try
							{
								CRoundScoreEffect current2 = default;
								while (true)
								{
									int num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator2.MoveNext())
											{
												return;
											}
											num = 2;
											continue;
										default:
											current2 = enumerator2.Current;
											if (!string.IsNullOrEmpty(((CRoundScoreEffect)(current2)).ResPath))
											{
												num = 3;
												continue;
											}
											break;
										case 1:
											list.Add(((CRoundScoreEffect)(current2)).ResPath);
											((HashSet<string>)(evt.ListRes)).Add((string)(((CRoundScoreEffect)(current2)).ResPath));
											break;
										case 3:
											if (!list.Contains(((CRoundScoreEffect)(current2)).ResPath))
											{
												num = 1;
												continue;
											}
											break;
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		protected override void ScheduleAnimBlendLoads(ALoader loader, List<string> paths)
		{
			int num2 = default;
						goto __obf_state_317_default;
			__obf_state_317_default:
				num2 = 0;
				goto IL_0022;
			__obf_state_317_0:
				((ALoader)(loader)).AddLoadTask((string)(paths[num2]), (Action<string>)(new Action<string>(OnLoadedAnimBlend)));
				num2 += 1;
				goto IL_0022;
			__obf_state_317_1:
				{
					if (num2 < paths.Count)
					{
						goto __obf_state_317_0;
					}
					return;
				}
			IL_0022:
				goto __obf_state_317_1;


		}

		protected override void ScheduleEffectInfoLoads(ALoader loader, List<string> paths)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= paths.Count)
					{
						return;
					}
					num = 1;
					continue;
				default:
					num2 = 0;
					break;
				case 1:
					((ALoader)(loader)).AddLoadTask((string)(paths[num2]), (Action<string>)(new Action<string>(OnLoadedEffectInfo)));
					num2 += 1;
					break;
				}
				num = 0;
			}
		}

		protected unsafe override void ScheduleListResLoads(ALoader loader, HashSet<string> paths)
		{
			switch (0)
			{
			default:
			{
				HashSet<string>.Enumerator enumerator = paths.GetEnumerator();
				try
				{
					string text = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 1:
								((ALoader)(loader)).AddLoadTask((string)(text));
								break;
							default:
								text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
								if (SerializedPrefabMap.GetSerializeFileInfoByName((string)(text)).FileIndex == -1)
								{
									num = 1;
									continue;
								}
								break;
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
			}
		}

		protected override bool DeferCutscenes(Scene currentScene, Evt_SceneChangeLoadBattle evt)
		{
			return BattleCutsceneStreaming.BeginBattle((Scene)(currentScene), ((((int)evt.Stage == 2) ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override bool DeferTurnResCommons(Scene currentScene, Evt_SceneChangeLoadBattle evt)
		{
			return BattleTurnResComponentSystem.ExpectLead((Scene)(currentScene));
		}

		private static bool NeedsPreBattleStage(Scene scene, Evt_SceneChangeLoadBattle evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (((BattleStateComponent)(((Entity)(((Scene)(scene)).CurrentScene())).GetComponent<BattleStateComponent>())).IsSimulateMode() ? 1 : 0) == 0;
				case 4:
					if (evt.Stage == EBattleResStage.Full)
					{
						num = 1;
						break;
					}
					goto IL_0070;
				default:
					num = (((int)evt.Stage == (1)) ? 2 : 4);
					break;
				case 1:
					if (ABattleResLoadEvent.PreBattleTypeOf((Scene)(scene)) != EPreBattleType.NoPreBattle)
					{
						num = 5;
						break;
					}
					goto IL_0070;
				case 2:
					{
						return (byte)(1) != 0;
					}
					IL_0070:
					num = 3;
					break;
				}
			}
		}

		protected override PreBattlePresentationAssets GetPreBattlePresentationAssets(Scene scene, Evt_SceneChangeLoadBattle evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!SceneChangeLoadBattleEvent.NeedsPreBattleStage((Scene)(scene), (evt)))
					{
						return null;
					}
					break;
				case 0:
					return ((PreBattleViewComponent)(((Entity)(((Scene)(scene)).CurrentScene())).GetComponent<PreBattleViewComponent>())).PresentationAssets;
				}
				num = 0;
			}
		}

		protected override Action<float> GetSerializedLoadProgress()
		{
			int num = 1;
			ProgressService progressService2 = default;
			Action<float> result = default;
			while (true)
			{
				Action<float> action;
				switch (num)
				{
				case 4:
					num = 0;
					break;
				case 3:
					action = (<>c.<>9__15_0 = (float p) =>
					{
						int num2 = 2;
						ProgressService progressService3 = default;
						while (true)
						{
							switch (num2)
							{
							default:
							{
								ProgressService progressService4 = ET.Singleton<ProgressService>.Instance;
								if (progressService4 == null)
								{
									progressService3 = progressService4;
									num2 = 0;
								}
								else
								{
									progressService3 = progressService4;
									num2 = 1;
								}
								break;
							}
							case 0:
								return;
							case 1:
								((ProgressService)(progressService3)).Report((ProgressSegment)(BattleProgress.Serialized), (p));
								return;
							}
						}
					});
					goto IL_00a3;
				case 5:
					((ProgressService)(progressService2)).Enter((ProgressSegment)(BattleProgress.Serialized));
					goto case 4;
				default:
				{
					ProgressService progressService = ET.Singleton<ProgressService>.Instance;
					if (progressService == null)
					{
						progressService2 = progressService;
						num = 4;
					}
					else
					{
						progressService2 = progressService;
						num = 5;
					}
					break;
				}
				case 0:
					action = <>c.<>9__15_0;
					if (action == null)
					{
						result = action;
						num = 3;
						break;
					}
					goto IL_00a3;
				case 2:
					{
						return result;
					}
					IL_00a3:
					result = action;
					num = 2;
					break;
				}
			}
		}

		protected override ETTask SchedulePreInstantiateLoads(Evt_SceneChangeLoadBattle evt)
		{
			int num = 4;
			ProgressService progressService = default;
			ResLoader resLoader = default;
			string current = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
					if (progressService2 == null)
					{
						progressService = progressService2;
						num = 0;
					}
					else
					{
						progressService = progressService2;
						num = 2;
					}
					continue;
				}
				case 0:
					num = 1;
					continue;
				case 2:
					((ProgressService)(progressService)).Enter((ProgressSegment)(BattleProgress.PreInstantiate));
					goto case 0;
				case 1:
					resLoader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)("BattlePreInstantiate"), (((byte)(1))) != 0, (((byte)(1))) != 0) as ResLoader;
					if (!_deferTurnResCommons)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
				{
					Dictionary<string, int>.Enumerator enumerator = BattleJumpTextPreloadSetting.PreloadResCountDic.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0120:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00db;
									}
									num = 1;
									continue;
								}
								((ALoader)(resLoader)).AddLoadTask((string)(enumerator.Current.Key), (Action<string>)(new Action<string>(OnLoadedBattleJumpText)));
								goto IL_0120;
								continue;
								end_IL_00db:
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
					switch (0)
					{
					}
					List<string>.Enumerator enumerator2 = evt.HurtEffects.GetEnumerator();
					try
					{
						while (true)
						{
							IL_01a8:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator2.Current;
									if (SerializedPrefabMap.GetSerializeFileInfoByName((string)(current)).FileIndex == -1)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									((ALoader)(resLoader)).AddLoadTask((string)(current), (Action<string>)(new Action<string>(OnLoadedHurtEffect)));
									break;
								case 0:
									if (enumerator2.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0193;
								}
								goto IL_01a8;
								continue;
								end_IL_0193:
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
			}
			switch (0)
			{
			default:
			{
				Dictionary<string, int>.Enumerator enumerator = BattleUIItemPreloadSetting.PreloadResCountDic.GetEnumerator();
				try
				{
					while (true)
					{
						IL_02a8:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_026d;
								}
								num = 1;
								continue;
							}
							((ALoader)(resLoader)).AddLoadTask((string)(enumerator.Current.Key), (Action<string>)(new Action<string>(OnLoadedBattleUI)));
							goto IL_02a8;
							continue;
							end_IL_026d:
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
				num = 2;
				Action<float> action = default;
				ResLoader resLoader2 = default;
				while (true)
				{
					ResLoader resLoader3;
					Action<float> action2;
					switch (num)
					{
					default:
						resLoader3 = resLoader;
						action2 = <>c.<>9__16_0;
						if (action2 == null)
						{
							action = action2;
							resLoader2 = resLoader3;
							num = 1;
							break;
						}
						goto IL_034e;
					case 1:
						resLoader3 = resLoader2;
						action2 = (<>c.<>9__16_0 = (float p) =>
						{
							int num2 = 0;
							ProgressService progressService3 = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									return;
								default:
								{
									ProgressService progressService4 = ET.Singleton<ProgressService>.Instance;
									if (progressService4 == null)
									{
										progressService3 = progressService4;
										num2 = 2;
									}
									else
									{
										progressService3 = progressService4;
										num2 = 1;
									}
									break;
								}
								case 1:
									((ProgressService)(progressService3)).Report((ProgressSegment)(BattleProgress.PreInstantiate), (p));
									return;
								}
							}
						});
						goto IL_034e;
					case 0:
						{
							return ((ALoader)(resLoader2)).StartLoadTaskAsync((Action<float>)(action));
						}
						IL_034e:
						action = action2;
						resLoader2 = resLoader3;
						num = 0;
						break;
					}
				}
			}
			}
		}

		protected override void OnPreInstantiateLoaded()
		{
			int num = 1;
			ProgressService progressService = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((ProgressService)(progressService)).Complete((ProgressSegment)(BattleProgress.PreInstantiate));
					return;
				}
				ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
				if (progressService2 == null)
				{
					progressService = progressService2;
					num = 2;
				}
				else
				{
					progressService = progressService2;
					num = 0;
				}
			}
		}

		protected override void OnSerializedLoaded()
		{
			int num = 2;
			ProgressService progressService = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((ProgressService)(progressService)).Complete((ProgressSegment)(BattleProgress.Serialized));
					return;
				}
				ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
				if (progressService2 == null)
				{
					progressService = progressService2;
					num = 1;
				}
				else
				{
					progressService = progressService2;
					num = 0;
				}
			}
		}

		protected override void OnTerrainBegin()
		{
			int num = 2;
			ProgressService progressService = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((ProgressService)(progressService)).Enter((ProgressSegment)(BattleProgress.Terrain));
					return;
				}
				ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
				if (progressService2 == null)
				{
					progressService = progressService2;
					num = 0;
				}
				else
				{
					progressService = progressService2;
					num = 1;
				}
			}
		}

		protected override void OnTerrainLoaded()
		{
			int num = 1;
			ProgressService progressService = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((ProgressService)(progressService)).Complete((ProgressSegment)(BattleProgress.Terrain));
					return;
				}
				ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
				if (progressService2 == null)
				{
					progressService = progressService2;
					num = 2;
				}
				else
				{
					progressService = progressService2;
					num = 0;
				}
			}
		}

		protected override void OnTerrainSkipped()
		{
			int num = 2;
			ProgressService progressService = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((ProgressService)(progressService)).Skip((ProgressSegment)(BattleProgress.Terrain));
					return;
				}
				ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
				if (progressService2 == null)
				{
					progressService = progressService2;
					num = 1;
				}
				else
				{
					progressService = progressService2;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadDependentResources>d__22))]
		protected unsafe override ETTask LoadDependentResources(Scene scene, Evt_SceneChangeLoadBattle a)
		{
			<LoadDependentResources>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeLoadBattleEvent.<LoadDependentResources>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnResLoading(float progress)
		{
			int num = 2;
			ProgressService progressService = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((ProgressService)(progressService)).Report((ProgressSegment)(BattleProgress.EventRes), (progress));
					return;
				}
				ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
				if (progressService2 == null)
				{
					progressService = progressService2;
					num = 1;
				}
				else
				{
					progressService = progressService2;
					num = 0;
				}
			}
		}

		protected override void OnResLoading2(float progress)
		{
			int num = 0;
			ProgressService progressService = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((ProgressService)(progressService)).Report((ProgressSegment)(BattleProgress.CutScene), (progress));
					return;
				}
				ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
				if (progressService2 == null)
				{
					progressService = progressService2;
					num = 1;
				}
				else
				{
					progressService = progressService2;
					num = 2;
				}
			}
		}

		protected override void OnRunBegin(Scene scene, Evt_SceneChangeLoadBattle args)
		{
			int num = 3;
			CBasesScene cBasesScene2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					YIUIComponent.scene = scene;
					if (!args.bOutsideBattle)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					obj2 = null;
					break;
				case 2:
					obj2 = ((CBasesScene)(cBasesScene2)).SceneReskey;
					break;
				case 0:
				{
					CBasesScene cBasesScene = ((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault(((int)((Entity)(((Scene)(scene)).CurrentScene())).Id));
					if (cBasesScene == null)
					{
						cBasesScene2 = cBasesScene;
						num = 1;
					}
					else
					{
						cBasesScene2 = cBasesScene;
						num = 2;
					}
					continue;
				}
				case 4:
					CharMaterialController.SetSceneLightKey((string)(obj));
					return;
				}
				obj = obj2;
				num = 4;
			}
		}

		protected override void OnSceneAudio(Scene scene, GameScene sceneConf, Evt_SceneChangeLoadBattle args)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((GameScene)(sceneConf)).MusicId > 0)
					{
						break;
					}
					return;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).ChangeBgm((((GameScene)(sceneConf)).MusicId));
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<LoadScene>d__27))]
		protected unsafe override ETTask LoadScene(Scene scene, GameScene sceneConf, Evt_SceneChangeLoadBattle args)
		{
			<LoadScene>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.sceneConf = sceneConf;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeLoadBattleEvent.<LoadScene>d__27*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadCutScene>d__28))]
		protected unsafe override ETTask LoadCutScene(Scene scene, Evt_SceneChangeLoadBattle args)
		{
			<LoadCutScene>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeLoadBattleEvent.<LoadCutScene>d__28*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadCutSceneFull>d__29))]
		private unsafe ETTask LoadCutSceneFull(HashSet<string> cutscenes)
		{
			<LoadCutSceneFull>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cutscenes = cutscenes;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeLoadBattleEvent.<LoadCutSceneFull>d__29*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadCutsceneConfigs>d__30))]
		private unsafe ETTask LoadCutsceneConfigs(ResLoader tempLoader, HashSet<string> cutscenes)
		{
			<LoadCutsceneConfigs>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.tempLoader = tempLoader;
			obj.cutscenes = cutscenes;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeLoadBattleEvent.<LoadCutsceneConfigs>d__30*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadCutsceneAssets>d__31))]
		private unsafe ETTask LoadCutsceneAssets(ResLoader tempLoader, HashSet<string> cutscenes)
		{
			<LoadCutsceneAssets>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tempLoader = tempLoader;
			obj.cutscenes = cutscenes;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeLoadBattleEvent.<LoadCutsceneAssets>d__31*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PrewarmCutsceneCharacters>d__32))]
		private unsafe ETTask PrewarmCutsceneCharacters(ResLoader tempLoader, HashSet<string> cutscenes)
		{
			<PrewarmCutsceneCharacters>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.tempLoader = tempLoader;
			obj.cutscenes = cutscenes;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeLoadBattleEvent.<PrewarmCutsceneCharacters>d__32*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnLoadedEffectInfoDependency(string path, RMDependency data)
		{
			CustomDeserializeJob customDeserializeJob = CustomDeserializeJob.GetFromPool();
			customDeserializeJob.ProfilerTag = string.Intern("RMDeserializeJob");
			customDeserializeJob.path = path;
			customDeserializeJob.deserializeFunc = ET.Singleton<GameCfgDataCache>.Instance.DeserializeData<EffectInfo>;
			TraceRt.ViewEnter((221566120));
			((DeserializeJobBase)(customDeserializeJob)).ScheduleParallel();
			TraceRt.ViewExit();
		}

		protected override void OnLoadedAnimBlend(string path)
		{
			CustomDeserializeJob customDeserializeJob = CustomDeserializeJob.GetFromPool();
			customDeserializeJob.ProfilerTag = string.Intern("OnLoadedAnimBlend");
			customDeserializeJob.path = path;
			customDeserializeJob.deserializeFunc = GameConfigCache.DeserializeAnimBlend;
			TraceRt.ViewEnter((440899027));
			((DeserializeJobBase)(customDeserializeJob)).ScheduleParallel();
			TraceRt.ViewExit();
		}

		protected override void OnLoadedEffectInfo(string path)
		{
			CustomDeserializeJob customDeserializeJob = CustomDeserializeJob.GetFromPool();
			customDeserializeJob.ProfilerTag = string.Intern("OnLoadedEffectInfo");
			customDeserializeJob.path = path;
			customDeserializeJob.deserializeFunc = ET.Singleton<GameCfgDataCache>.Instance.DeserializeData<EffectInfo>;
			TraceRt.ViewEnter((64700278));
			((DeserializeJobBase)(customDeserializeJob)).ScheduleParallel();
			TraceRt.ViewExit();
		}

		protected override void OnLoadedBattleJumpText(string path)
		{
			int num = 1;
			int value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (BattleJumpTextPreloadSetting.PreloadResCountDic.TryGetValue(path, out value))
					{
						break;
					}
					return;
				case 0:
					GameObjectPoolHelper.InitPool((string)(path), (value), (PoolInflationType)(ExprUtility.Multiply((-1691519837), (0))), (PoolEvictPolicy)(0), (1625819369));
					return;
				}
				num = 0;
			}
		}

		protected override void OnLoadedBattleUI(string path)
		{
			int num = 0;
			int value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (BattleUIItemPreloadSetting.PreloadResCountDic.TryGetValue(path, out value))
					{
						break;
					}
					return;
				case 1:
					GameObjectPoolHelper.InitPool((string)(path), (value), (PoolInflationType)(0), (PoolEvictPolicy)(0), (1625819369));
					return;
				}
				num = 1;
			}
		}

		protected override void OnLoadedHurtEffect(string path)
		{
			GameObjectPoolHelper.InitPool((string)(path), (1), (PoolInflationType)(0), (((byte)(1))) != 0);
		}

		private ETTask StartShaderWarmup()
		{
			int num = 4;
			ShaderPreLoader shaderPreLoader4 = default;
			Action<float> action = default;
			List<string> list = default;
			ShaderPreLoader shaderPreLoader = default;
			while (true)
			{
				ShaderPreLoader shaderPreLoader2;
				List<string> list2;
				Action<float> action2;
				switch (num)
				{
				case 0:
					shaderPreLoader2 = shaderPreLoader4;
					list2 = _shaderWarmupPrefabs;
					action2 = <>c.<>9__39_0;
					if (action2 == null)
					{
						action = action2;
						list = list2;
						shaderPreLoader = shaderPreLoader2;
						num = 2;
						break;
					}
					goto IL_00d3;
				default:
					num = ((_shaderWarmupPrefabs.Count == 0) ? 6 : 3);
					break;
				case 1:
					return null;
				case 3:
				{
					ShaderPreLoader shaderPreLoader3 = SingletonMono<ShaderPreLoader>.Instance;
					if ((object)shaderPreLoader3 == null)
					{
						shaderPreLoader4 = shaderPreLoader3;
						num = 1;
					}
					else
					{
						shaderPreLoader4 = shaderPreLoader3;
						num = 0;
					}
					break;
				}
				case 6:
					Log.Info((string)("[BattleShaderWarmup] 跳过：RealCharacterIdList 没有对应的角色 prefab"));
					return null;
				case 2:
					shaderPreLoader2 = shaderPreLoader;
					list2 = list;
					action2 = (<>c.<>9__39_0 = (float p) =>
					{
						int num2 = 1;
						ProgressService progressService = default;
						while (true)
						{
							switch (num2)
							{
							default:
							{
								ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
								if (progressService2 == null)
								{
									progressService = progressService2;
									num2 = 2;
								}
								else
								{
									progressService = progressService2;
									num2 = 0;
								}
								break;
							}
							case 2:
								return;
							case 0:
								((ProgressService)(progressService)).Report((ProgressSegment)(BattleProgress.ShaderWarmup), (p));
								return;
							}
						}
					});
					goto IL_00d3;
				case 5:
					{
						return ((ShaderPreLoader)(shaderPreLoader)).PreloadBattleCharacters((List<string>)(list), (Action<float>)(action));
					}
					IL_00d3:
					action = action2;
					list = list2;
					shaderPreLoader = shaderPreLoader2;
					num = 5;
					break;
				}
			}
		}

		private void StartMirrorShaderWarmup()
		{
			int num = 0;
			SceneChangeLoadBattleEvent sceneChangeLoadBattleEvent3 = default;
			ShaderPreLoader shaderPreLoader = default;
			SceneChangeLoadBattleEvent sceneChangeLoadBattleEvent = default;
			object mirrorShaderWarmup = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_shaderWarmupPrefabs.Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					List<string> list = new List<string>(_shaderWarmupPrefabs.Count);
					List<string>.Enumerator enumerator = _shaderWarmupPrefabs.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0073:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_005b;
								}
								string current = enumerator.Current;
								list.Add(ZString.Concat((string)(current), (string)("|mirror")));
								goto IL_0073;
								continue;
								end_IL_005b:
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
					num = 3;
					while (true)
					{
						SceneChangeLoadBattleEvent sceneChangeLoadBattleEvent2;
						object obj;
						switch (num)
						{
						case 1:
							sceneChangeLoadBattleEvent2 = sceneChangeLoadBattleEvent3;
							obj = ((ShaderPreLoader)(shaderPreLoader)).PreloadBattleMirror((List<string>)(list));
							goto IL_0139;
						case 0:
							sceneChangeLoadBattleEvent2 = sceneChangeLoadBattleEvent3;
							obj = null;
							goto IL_0139;
						case 2:
							{
								sceneChangeLoadBattleEvent._mirrorShaderWarmup = (ETTask)mirrorShaderWarmup;
								return;
							}
							IL_0139:
							mirrorShaderWarmup = obj;
							sceneChangeLoadBattleEvent = sceneChangeLoadBattleEvent2;
							num = 2;
							continue;
						}
						ShaderPreLoader shaderPreLoader2 = SingletonMono<ShaderPreLoader>.Instance;
						if ((object)shaderPreLoader2 == null)
						{
							shaderPreLoader = shaderPreLoader2;
							sceneChangeLoadBattleEvent3 = this;
							num = 0;
						}
						else
						{
							shaderPreLoader = shaderPreLoader2;
							sceneChangeLoadBattleEvent3 = this;
							num = 1;
						}
					}
				}
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<WaitShaderWarmupAsync>d__41))]
		private unsafe ETTask WaitShaderWarmupAsync(ETTask warmup)
		{
			<WaitShaderWarmupAsync>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.warmup = warmup;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeLoadBattleEvent.<WaitShaderWarmupAsync>d__41*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CollectShaderWarmupPrefabs(Scene scene, Evt_SceneChangeLoadBattle evt)
		{
			List<int> realCharacterIdList = default;
			int num10 = default;
			CBattleItem cBattleItem2 = default;
			int num5 = default;
			int num7 = default;
			string text = default;
			int num3 = default;
			CCharacter cCharacter = default;
			int current = default;
			object obj2 = default;
			int num14 = default;
			object obj6 = default;
			CPuppet cPuppet2 = default;
			int num8 = default;
			object obj3 = default;
			CBasesScene cBasesScene = default;
			string[] array = default;
			int num15 = default;
			while (true)
			{
				switch (num)
				{
				default:
					_shaderWarmupPrefabs.Clear();
					realCharacterIdList = evt.RealCharacterIdList;
					if (realCharacterIdList == null)
					{
						return;
					}
					break;
				case 0:
				{
					Tables tables = CfgManager.tables;
					List<int>.Enumerator enumerator = realCharacterIdList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0174:
							num = 12;
							while (true)
							{
								object obj;
								int num12;
								object obj5;
								int num11;
								object obj4;
								int num6;
								int num13;
								switch (num)
								{
								case 2:
									obj = null;
									goto IL_0273;
								case 15:
									num12 = num10;
									obj5 = ((CUnit)(cBattleItem2)).Prefab;
									goto IL_02af;
								case 0:
									num11 = num5;
									obj4 = null;
									goto IL_02fb;
								case 10:
									num6 = num7;
									if (string.IsNullOrEmpty(text))
									{
										num3 = num6;
										num = 11;
										continue;
									}
									goto IL_030b;
								case 7:
									obj = ((CUnit)(cCharacter)).Prefab;
									goto IL_0273;
								default:
								{
									current = enumerator.Current;
									CCharacter obj7 = ((TbCharacter)(((Tables)(tables)).TbCharacter)).GetOrDefault((current)) as CCharacter;
									if (obj7 == null)
									{
										cCharacter = obj7;
										num = 2;
									}
									else
									{
										cCharacter = obj7;
										num = 7;
									}
									continue;
								}
								case 8:
									text = (string)obj2;
									num13 = (((string.IsNullOrEmpty(text) ? 1 : 0) == 0) ? 1 : 0);
									if (string.IsNullOrEmpty(text))
									{
										num7 = num13;
										num = 9;
										continue;
									}
									goto IL_02bf;
								case 16:
									num13 = num14;
									text = (string)obj6;
									goto IL_02bf;
								case 12:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									goto end_IL_0060;
								case 14:
									num12 = num10;
									obj5 = null;
									goto IL_02af;
								case 4:
									num11 = num5;
									obj4 = ((CUnit)(cPuppet2)).Prefab;
									goto IL_02fb;
								case 9:
								{
									int num9 = num7;
									CBattleItem cBattleItem = ((TbBattleItem)(((Tables)(tables)).TbBattleItem)).GetOrDefault((current));
									if (cBattleItem == null)
									{
										cBattleItem2 = cBattleItem;
										num10 = num9;
										num = 14;
									}
									else
									{
										cBattleItem2 = cBattleItem;
										num10 = num9;
										num = 15;
									}
									continue;
								}
								case 6:
									num6 = num8;
									text = (string)obj3;
									goto IL_030b;
								case 11:
								{
									int num4 = num3;
									CPuppet cPuppet = ((TbPuppet)(((Tables)(tables)).TbPuppet)).GetOrDefault((current));
									if (cPuppet == null)
									{
										cPuppet2 = cPuppet;
										num5 = num4;
										num = 0;
									}
									else
									{
										cPuppet2 = cPuppet;
										num5 = num4;
										num = 4;
									}
									continue;
								}
								case 3:
									if (!ShaderPreLoader.IsMobileWarmup)
									{
										num = 1;
										continue;
									}
									break;
								case 13:
								{
									int num2 = num3;
									((SceneChangeLoadBattleEvent)(this)).AddShaderWarmupGroup((string)(text));
									if (num2 != 0)
									{
										num = 3;
										continue;
									}
									break;
								}
								case 1:
									{
										((SceneChangeLoadBattleEvent)(this)).AddShaderWarmupGroup((string)(ZString.Concat((string)(text), (string)("|pc"))));
										break;
									}
									IL_0273:
									obj2 = obj;
									num = 8;
									continue;
									IL_030b:
									num3 = num6;
									num = 13;
									continue;
									IL_02fb:
									obj3 = obj4;
									num8 = num11;
									num = 6;
									continue;
									IL_02bf:
									num7 = num13;
									num = 10;
									continue;
									IL_02af:
									obj6 = obj5;
									num14 = num12;
									num = 16;
									continue;
								}
								goto IL_0174;
								continue;
								end_IL_0060:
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
					num = 1;
										goto __obf_state_318_default;
					__obf_state_318_2:
						cBasesScene = ((TbScene)(((Tables)(tables)).TbScene)).GetOrDefault(((int)((Entity)(((Scene)(scene)).CurrentScene())).Id));
						if (cBasesScene != null)
						{
							goto __obf_state_318_4;
						}
						goto IL_0385;
					__obf_state_318_7:
						if (!evt.bOutsideBattle)
						{
							goto __obf_state_318_6;
						}
						goto IL_0385;
					__obf_state_318_3:
						{
							string text2 = array[num15];
							((SceneChangeLoadBattleEvent)(this)).AddShaderWarmupGroup((string)(text2));
							num15 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0456;
						}
					__obf_state_318_6:
						if (!evt.bSkipMainScene)
						{
							goto __obf_state_318_2;
						}
						goto IL_0385;
					__obf_state_318_4:
						((SceneChangeLoadBattleEvent)(this)).AddShaderWarmupGroup((string)(((CBasesScene)(cBasesScene)).SceneReskey));
						array = ((CBasesScene)(cBasesScene)).AdditiveSceneReskeys;
						num15 = 0;
						goto IL_0456;
					__obf_state_318_default:
						if (_shaderWarmupPrefabs.Count != 0)
						{
							goto __obf_state_318_7;
						}
						return;
					__obf_state_318_5:
						if (num15 < array.Length)
						{
							goto __obf_state_318_3;
						}
						goto IL_0385;
					__obf_state_318_0:
						{
							((SceneChangeLoadBattleEvent)(this)).AddShaderWarmupGroup((string)("BattleCommon"));
							return;
						}
					IL_0385:
						goto __obf_state_318_0;
					IL_0456:
						goto __obf_state_318_5;


				}
				}
				num = 0;
			}
		}

		private void AddShaderWarmupGroup(string group)
		{
						goto __obf_state_319_default;
			__obf_state_319_1:
				if (!_shaderWarmupPrefabs.Contains(group))
				{
					goto __obf_state_319_0;
				}
				return;
			__obf_state_319_0:
				_shaderWarmupPrefabs.Add(group);
				return;
			__obf_state_319_default:
				if (!string.IsNullOrEmpty(group))
				{
					goto __obf_state_319_1;
				}
				return;


		}
	}
}
