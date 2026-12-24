namespace VGame.FunctionView
{
	public sealed class Stage
	{
		private sealed class StateListener
		{
			public object Owner;

			public string ActorKey;

			public int[] StateHashes;

			public bool FireOnStart;

			public bool? LastInside;

			public System.Action OnEnter;

			public System.Action OnExit;
		}

		private sealed class ParamRequest
		{
			public List<string> ActorKeys;

			public string ParamName;

			public EStageAnimatorParamType ParamType;

			public int IntValue;

			public float FloatValue;

			public bool BoolValue;

			public string GateActorKey;

			public int[] GateStateHashes;

			public System.Action OnApplied;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TickLoop>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Stage <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Stage stage = <>4__this;
				try
				{
					if (num != 0)
					{
						goto IL_0190;
					}
					int num2 = 2;
					goto IL_0034;
					IL_0034:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00af;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00af;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							break;
							IL_00af:
							num2 = 3;
							continue;
						}
						break;
					}
					((ETTask)(eTTask)).GetResult();
					if (!stage._disposed)
					{
						try
						{
							switch (0)
							{
							default:
								((VGame.FunctionView.Stage)(stage)).Tick();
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
						goto IL_0190;
					}
					goto end_IL_002b;
					IL_0190:
					switch (0)
					{
					}
					if (!stage._disposed)
					{
						num2 = 1;
						goto IL_0034;
					}
					end_IL_002b:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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

		[CompilerGenerated]
		private System.Action m_OnDisposed;

		[CompilerGenerated]
		private System.Action m_OnContextReplacing;

		[CompilerGenerated]
		private Action<string> m_OnActorReloaded;

		private readonly Dictionary<string, StageActor> _actors = new Dictionary<string, StageActor>();

		private readonly Dictionary<string, ParamRequest> _pendingRequests = new Dictionary<string, ParamRequest>();

		private readonly List<StateListener> _listeners = new List<StateListener>();

		private bool _disposed;

		public int StoryID { get; }

		public GameObject Root { get; private set; }

		public StageContext Context { get; private set; }

		public event System.Action OnDisposed
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				System.Action action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						System.Action action2 = action;
						System.Action value2 = (System.Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnDisposed, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnDisposed;
						break;
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				System.Action action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnDisposed;
						break;
					case 0:
					{
						System.Action action = action2;
						System.Action value2 = (System.Action)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnDisposed, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public event System.Action OnContextReplacing
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				System.Action action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						System.Action action2 = action;
						System.Action value2 = (System.Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnContextReplacing, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnContextReplacing;
						break;
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				System.Action action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						System.Action action2 = action;
						System.Action value2 = (System.Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnContextReplacing, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnContextReplacing;
						break;
					}
					num = 1;
				}
			}
		}

		public event Action<string> OnActorReloaded
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<string> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnActorReloaded;
						break;
					case 1:
					{
						Action<string> action = action2;
						Action<string> value2 = (Action<string>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnActorReloaded, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<string> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnActorReloaded;
						break;
					case 0:
					{
						Action<string> action = action2;
						Action<string> value2 = (Action<string>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnActorReloaded, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public Stage(int storyID)
		{
			StoryID = storyID;
			((VGame.FunctionView.Stage)(this)).Root = (GameObject)(new GameObject(ZString.Format((string)("Stage_{0}"), (storyID))));
			((Transform)(((GameObject)(((VGame.FunctionView.Stage)(this)).Root)).transform)).SetParent((Transform)(DialogueManager.Stages), (((byte)(0))) != 0);
			((Transform)(((GameObject)(((VGame.FunctionView.Stage)(this)).Root)).transform)).localPosition = (Vector3.zero);
			((Transform)(((GameObject)(((VGame.FunctionView.Stage)(this)).Root)).transform)).localRotation = (Quaternion.identity);
			((ETTask)(((VGame.FunctionView.Stage)(this)).TickLoop())).Coroutine();
		}

		public void SetContext(StageContext context)
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((VGame.FunctionView.Stage)(this)).Context != context)
					{
						num = 0;
						break;
					}
					goto case 4;
				case 0:
				{
					System.Action action2 = this.m_OnContextReplacing;
					if (action2 == null)
					{
						action = action2;
						num = 4;
					}
					else
					{
						action = action2;
						num = 5;
					}
					break;
				}
				case 4:
					num = 1;
					break;
				case 5:
					action();
					goto case 4;
				default:
					if (((VGame.FunctionView.Stage)(this)).Context != null)
					{
						num = 3;
						break;
					}
					goto case 4;
				case 1:
					((VGame.FunctionView.Stage)(this)).Context = (StageContext)(context);
					return;
				}
			}
		}

		public bool TryGetActor(string key, out StageActor actor)
		{
						goto __obf_state_266_default;
			__obf_state_266_2:
				return actor != null;
			__obf_state_266_default:
				actor = null;
				if (!string.IsNullOrEmpty(key))
				{
					goto __obf_state_266_0;
				}
				goto IL_0041;
			__obf_state_266_0:
				if (_actors.TryGetValue(key, out actor))
				{
					goto __obf_state_266_2;
				}
				goto IL_0041;
			__obf_state_266_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0041:
				goto __obf_state_266_3;


		}

		public StageActor AcquireActor(string key, StageActorConfig config)
		{
			int num = 8;
			StageActor stageActor = default;
			KeyValuePair<string, StageActor> current = default;
			StageActor stageActor2 = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogError((string)("[Stage] 演员 Key 为空"));
					return null;
				default:
					if (string.IsNullOrEmpty(key))
					{
						num = 2;
					}
					else
					{
						num = ((config != null) ? 6 : 4);
					}
					continue;
				case 7:
					((VGame.FunctionView.Stage)(this)).ReleaseActor((string)(key));
					goto IL_0143;
				case 1:
					((VGame.FunctionView.Stage)(this)).ApplyController((StageActor)(stageActor), (string)(config.ControllerPath));
					_actors[key] = stageActor;
					if ((UnityEngine.Object)(stageActor.Go) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 6:
					if (_actors.ContainsKey(key))
					{
						num = 7;
						continue;
					}
					goto IL_0143;
				case 4:
					Log.LogError((string)("[Stage] 演员 {0} 配置为空"), (string)(key));
					return null;
				case 3:
					if (((StageActor)(stageActor)).Setup((StageActorConfig)(config), (Transform)(((VGame.FunctionView.Stage)(this)).ResolveParent((string)(key), (StageActorConfig)(config)))))
					{
						num = 1;
						continue;
					}
					return null;
				case 5:
					stageActor = VGame.FunctionView.Stage.CreateActor((string)(key), (EStageActorType)((int)config.ActorType));
					if (stageActor != null)
					{
						num = 3;
						continue;
					}
					return null;
				case 0:
					{
						int num2 = ((UnityEngine.Object)(stageActor.Go)).GetInstanceID();
						Dictionary<string, StageActor>.Enumerator enumerator = _actors.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0259:
								num = 6;
								while (true)
								{
									object obj2;
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!(current.Key == key))
										{
											num = 0;
											continue;
										}
										break;
									case 6:
										if (!enumerator.MoveNext())
										{
											goto end_IL_018b;
										}
										num = 2;
										continue;
									case 1:
										if (((UnityEngine.Object)(current.Value.Go)).GetInstanceID() == num2)
										{
											num = 3;
											continue;
										}
										break;
									case 5:
										obj2 = null;
										goto IL_0299;
									case 3:
										Log.LogError((string)("[StageDbg] 演员共用同一实例: {0} 与 {1} 都是 inst={2}"), (string)(current.Key), (string)(key), (num2));
										break;
									case 4:
										obj2 = stageActor2.Go;
										goto IL_0299;
									case 7:
										if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										{
											StageActor value = current.Value;
											if (value == null)
											{
												stageActor2 = value;
												num = 5;
											}
											else
											{
												stageActor2 = value;
												num = 4;
											}
											continue;
										}
										IL_0299:
										obj = obj2;
										num = 7;
										continue;
									}
									goto IL_0259;
									continue;
									end_IL_018b:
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
					IL_0143:
					num = 5;
					continue;
				}
				break;
			}
			return stageActor;
		}

		public unsafe void ReplaceActor(string key, StageActorConfig config)
		{
			int num = 14;
			StageContext stageContext = default;
			Dictionary<string, string> dictionary = default;
			object obj11 = default;
			bool flag = default;
			StageActor stageActor = default;
			object obj9 = default;
			object obj8 = default;
			object obj7 = default;
			object obj5 = default;
			object obj3 = default;
			object obj = default;
			int num2 = default;
			Action<string> action = default;
			StageAnimatorSnapshot stageAnimatorSnapshot = default;
			while (true)
			{
				object obj10;
				object obj6;
				object obj4;
				object obj2;
				int num3;
				switch (num)
				{
				case 16:
				{
					StageContext stageContext2 = ((VGame.FunctionView.Stage)(this)).Context;
					if (stageContext2 == null)
					{
						stageContext = stageContext2;
						num = 10;
					}
					else
					{
						stageContext = stageContext2;
						num = 11;
					}
					break;
				}
				case 0:
					dictionary = (Dictionary<string, string>)obj11;
					flag = (((StageActor)(stageActor)).Matches((StageActorConfig)(config)) ? 1 : 0) == 0;
					Log.LogInfo((string)("[StageDbg] Reload {0} rebuild={1} ctrlChanged={2} before={3}"), (string)(key), ((flag ? ((byte)1) : ((byte)0))) != 0, (((stageActor.ControllerPath != config.ControllerPath) ? ((byte)1) : ((byte)0))) != 0, (string)(StageActor.DescribeAnimator((Animator)(stageActor.Animator))));
					if (!flag)
					{
						num = 13;
						break;
					}
					goto IL_0112;
				case 13:
					if (stageActor.ControllerPath != config.ControllerPath)
					{
						goto IL_0112;
					}
					num = 6;
					break;
				case 6:
					StageAnimatorSnapshot.ApplyRedirects((Animator)(stageActor.Animator), (Dictionary<string, string>)(dictionary));
					goto IL_00f2;
				case 10:
					obj10 = null;
					goto IL_02cb;
				case 1:
					obj6 = obj9;
					obj4 = obj8;
					obj2 = obj7;
					num3 = ((UnityEngine.Object)(stageActor.Go)).GetInstanceID();
					goto IL_02fd;
				case 17:
					Log.LogError((string)("[Stage] ReplaceActor 演员不存在: {0}"), (string)(key));
					return;
				case 9:
					obj6 = obj9;
					obj4 = obj8;
					obj2 = obj7;
					num3 = 0;
					goto IL_02fd;
				default:
					if (!((VGame.FunctionView.Stage)(this)).TryGetActor((string)(key), out *(StageActor*)((UIntPtr)(&stageActor))))
					{
						num = 17;
						break;
					}
					if (config == null)
					{
						return;
					}
					num = 16;
					break;
				case 5:
					((StageActor)(stageActor)).Release();
					if (!((StageActor)(stageActor)).Setup((StageActorConfig)(config), (Transform)(((VGame.FunctionView.Stage)(this)).ResolveParent((string)(key), (StageActorConfig)(config)))))
					{
						num = 2;
						break;
					}
					goto IL_0127;
				case 4:
				{
					Log.LogInfo((string)(obj5), (string)(obj3), (string)(obj), (num2));
					Action<string> action2 = this.m_OnActorReloaded;
					if (action2 == null)
					{
						action = action2;
						num = 12;
					}
					else
					{
						action = action2;
						num = 8;
					}
					break;
				}
				case 2:
					_actors.Remove(key);
					return;
				case 11:
					obj10 = stageContext.ReloadStateRedirects;
					goto IL_02cb;
				case 3:
					((VGame.FunctionView.Stage)(this)).ApplyController((StageActor)(stageActor), (string)(config.ControllerPath));
					((StageAnimatorSnapshot*)((nint)(&stageAnimatorSnapshot)))->Restore((Animator)(stageActor.Animator), (Dictionary<string, string>)(dictionary));
					goto IL_00f2;
				case 7:
				{
					string text = StageActor.DescribeAnimator((Animator)(stageActor.Animator));
					if (!(UnityEngine.Object)(stageActor.Go) != (UnityEngine.Object)(null))
					{
						obj7 = text;
						obj8 = key;
						obj9 = "[StageDbg] Reload {0} after={1} inst={2}";
						num = 9;
					}
					else
					{
						obj7 = text;
						obj8 = key;
						obj9 = "[StageDbg] Reload {0} after={1} inst={2}";
						num = 1;
					}
					break;
				}
				case 15:
					stageAnimatorSnapshot = StageAnimatorSnapshot.Capture((Animator)(stageActor.Animator));
					if (flag)
					{
						num = 5;
						break;
					}
					goto IL_0127;
				case 12:
					return;
				case 8:
					{
						action(key);
						return;
					}
					IL_02fd:
					num2 = num3;
					obj = obj2;
					obj3 = obj4;
					obj5 = obj6;
					num = 4;
					break;
					IL_02cb:
					obj11 = obj10;
					num = 0;
					break;
					IL_00f2:
					num = 7;
					break;
					IL_0127:
					num = 3;
					break;
					IL_0112:
					num = 15;
					break;
				}
			}
		}

		public void ReleaseActor(string key)
		{
			StageActor value = default;
						goto __obf_state_267_default;
			__obf_state_267_0:
				_actors.Remove(key);
				if (value != null)
				{
					goto __obf_state_267_2;
				}
				return;
			__obf_state_267_2:
				((StageActor)(value)).Release();
				return;
			__obf_state_267_default:
				if (_actors.TryGetValue(key, out value))
				{
					goto __obf_state_267_0;
				}
				return;


		}

		public unsafe void SyncActorState(string key, string sourceKey)
		{
			StageActor stageActor2 = default;
			StageActor stageActor = default;
						goto __obf_state_268_default;
			__obf_state_268_default:
				if (!((VGame.FunctionView.Stage)(this)).TryGetActor((string)(key), out *(StageActor*)((UIntPtr)(&stageActor2))))
				{
					return;
				}
				goto __obf_state_268_2;
			__obf_state_268_2:
				if (((VGame.FunctionView.Stage)(this)).TryGetActor((string)(sourceKey), out *(StageActor*)((UIntPtr)(&stageActor))))
				{
					goto __obf_state_268_1;
				}
				return;
			__obf_state_268_1:
				{
					StageAnimatorSnapshot stageAnimatorSnapshot = StageAnimatorSnapshot.Capture((Animator)(stageActor.Animator));
					((StageAnimatorSnapshot*)((nint)(&stageAnimatorSnapshot)))->Restore((Animator)(stageActor2.Animator), (Dictionary<string, string>)(null));
					return;
				}


		}

		private static StageActor CreateActor(string key, EStageActorType actorType)
		{
			switch (actorType switch
			{
				EStageActorType.VirtualCamera => 3, 
				EStageActorType.Character => 1, 
				EStageActorType.SceneProp => 2, 
				_ => 0, 
			})
			{
			case 3:
				return new StageCameraActor
				{
					Key = key
				};
			case 2:
				return new StagePropActor
				{
					Key = key
				};
			default:
				return new StageCharacterActor
				{
					Key = key
				};
			case 0:
				Log.LogError((string)("[Stage] 未知演员类型: {0}"), (EStageActorType)((int)actorType));
				return null;
			}
		}

		private unsafe Transform ResolveParent(string key, StageActorConfig config)
		{
			int num = 7;
			Transform transform = default;
			StageActor stageActor = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Transform transform2 = ((Transform)(transform)).Find((string)(config.ParentPath));
					if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					transform = transform2;
					break;
				}
				case 6:
					Log.LogError((string)("[Stage] 演员 {0} 的父路径 {1}/{2} 不存在，挂到父演员根"), (string)(key), (string)(config.ParentActorKey), (string)(config.ParentPath));
					break;
				case 1:
					return ((GameObject)(((VGame.FunctionView.Stage)(this)).Root)).transform;
				case 5:
					transform = ((GameObject)(stageActor.Go)).transform;
					if (!string.IsNullOrEmpty(config.ParentPath))
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					if (!(UnityEngine.Object)(stageActor.Go) == (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_00ac;
				case 3:
					Log.LogError((string)("[Stage] 演员 {0} 的父演员 {1} 不存在，回退挂 Stage 根"), (string)(key), (string)(config.ParentActorKey));
					return ((GameObject)(((VGame.FunctionView.Stage)(this)).Root)).transform;
				default:
					num = ((!string.IsNullOrEmpty(config.ParentActorKey)) ? 4 : 1);
					continue;
				case 4:
					{
						if (((VGame.FunctionView.Stage)(this)).TryGetActor((string)(config.ParentActorKey), out *(StageActor*)((UIntPtr)(&stageActor))))
						{
							num = 0;
							continue;
						}
						goto IL_00ac;
					}
					IL_00ac:
					num = 3;
					continue;
				}
				break;
			}
			return transform;
		}

		private void ApplyController(StageActor actor, string controllerPath)
		{
			int num = 1;
			RuntimeAnimatorController runtimeAnimatorController = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					actor.ControllerPath = controllerPath;
					num = ((!string.IsNullOrEmpty(controllerPath)) ? 4 : 3);
					continue;
				case 3:
					Log.LogError((string)("[Stage] 演员 {0} Controller 路径为空"), (string)(actor.Key));
					return;
				case 4:
					runtimeAnimatorController = DialogueUtil.GetPreloadedAsset<RuntimeAnimatorController>((string)(controllerPath));
					num = ((UnityEngine.Object)(runtimeAnimatorController) == (UnityEngine.Object)(null) ? 0 : 5);
					continue;
				case 0:
					Log.LogError((string)("[Stage] 演员 {0} Controller 未预载: {1}"), (string)(actor.Key), (string)(controllerPath));
					return;
				case 5:
					((Animator)(actor.Animator)).runtimeAnimatorController = (RuntimeAnimatorController)(runtimeAnimatorController);
					((Animator)(actor.Animator)).Rebind();
					((Animator)(actor.Animator)).Update((1913848805));
					return;
				}
				if (!(UnityEngine.Object)(actor.Animator) == (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<TickLoop>d__34))]
		private unsafe ETTask TickLoop()
		{
			<TickLoop>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VGame.FunctionView.Stage.<TickLoop>d__34*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void Tick()
		{
			((VGame.FunctionView.Stage)(this)).TickPendingRequests();
			((VGame.FunctionView.Stage)(this)).TickListeners();
		}

		public unsafe void Dispose()
		{
			System.Action action = default;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_disposed)
					{
						return;
					}
					break;
				case 0:
					_disposed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								break;
							default:
							{
								System.Action action2 = this.m_OnDisposed;
								if (action2 == null)
								{
									action = action2;
									num = 0;
								}
								else
								{
									action = action2;
									num = 2;
								}
								continue;
							}
							case 2:
								action();
								break;
							}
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
					switch (0)
					{
					default:
					{
						_pendingRequests.Clear();
						_listeners.Clear();
						this.m_OnContextReplacing = null;
						this.m_OnActorReloaded = null;
						this.m_OnDisposed = null;
						VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							default:
							{
								list.AddRange(_actors.Keys);
								List<string>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										switch (0)
										{
										default:
										{
											if (!enumerator.MoveNext())
											{
												break;
											}
											switch (0)
											{
											}
											string current = enumerator.Current;
											try
											{
												switch (0)
												{
												}
												((VGame.FunctionView.Stage)(this)).ReleaseActor((string)(current));
											}
											catch (Exception ex2)
											{
												switch (0)
												{
												}
												Log.Error((Exception)(ex2));
											}
											continue;
										}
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
								num = 0;
																goto __obf_state_269_1;
								__obf_state_269_1:
									UnityEngine.Object.Destroy((UnityEngine.Object)(((VGame.FunctionView.Stage)(this)).Root));
									goto IL_02a3;
								__obf_state_269_default:
									_actors.Clear();
									if ((UnityEngine.Object)(((VGame.FunctionView.Stage)(this)).Root) != (UnityEngine.Object)(null))
									{
										goto __obf_state_269_1;
									}
									goto IL_02a3;
								__obf_state_269_2:
									{
										((VGame.FunctionView.Stage)(this)).Root = (GameObject)(null);
										return;
									}
								IL_02a3:
									goto __obf_state_269_2;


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
				num = 0;
			}
		}

		public void AddStateListener(object owner, string actorKey, List<string> states, bool fireOnStart, System.Action onEnter, System.Action onExit)
		{
			switch (0)
			{
			}
			List<StateListener>.Enumerator enumerator = _listeners.GetEnumerator();
			try
			{
				while (true)
				{
					IL_004b:
					int num = 1;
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
							goto end_IL_002e;
						}
						if (enumerator.Current.Owner == owner)
						{
							return;
						}
						goto IL_004b;
						continue;
						end_IL_002e:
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
			_listeners.Add(new StateListener
			{
				Owner = owner,
				ActorKey = actorKey,
				StateHashes = VGame.FunctionView.Stage.ToHashes((IReadOnlyList<string>)(states)),
				FireOnStart = fireOnStart,
				OnEnter = onEnter,
				OnExit = onExit
			});
		}

		public bool IsActorInStates(string actorKey, IReadOnlyList<string> states)
		{
			return ((VGame.FunctionView.Stage)(this)).IsActorInStates((string)(actorKey), (VGame.FunctionView.Stage.ToHashes((IReadOnlyList<string>)(states))));
		}

		public unsafe bool IsActorInStates(string actorKey, int[] stateHashes)
		{
			int num = 0;
			StageActor stageActor = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return VGame.FunctionView.Stage.IsInStates((Animator)(stageActor.Animator), (stateHashes));
				case 2:
					return (byte)(0) != 0;
				}
				num = ((!((VGame.FunctionView.Stage)(this)).TryGetActor((string)(actorKey), out *(StageActor*)((UIntPtr)(&stageActor)))) ? 2 : 1);
			}
		}

		private unsafe static bool IsInStates(Animator animator, int[] hashes)
		{
			int num = 0;
			AnimatorStateInfo animatorStateInfo3 = default;
			int num3 = default;
			int[] array = default;
			int num2 = default;
			while (true)
			{
				AnimatorStateInfo animatorStateInfo;
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0066;
				case 4:
					animatorStateInfo = ((Animator)(animator)).GetNextAnimatorStateInfo((0));
					goto IL_01d6;
				case 8:
				{
					AnimatorStateInfo animatorStateInfo2 = animatorStateInfo3;
					num3 = ((AnimatorStateInfo*)((nint)(&animatorStateInfo2)))->shortNameHash;
					array = hashes;
					num2 = 0;
					goto IL_0116;
				}
				case 2:
					animatorStateInfo = ((Animator)(animator)).GetCurrentAnimatorStateInfo((0));
					goto IL_01d6;
				case 3:
					num = ((!((Animator)(animator)).IsInTransition((ExprUtility.Multiply((-1691519837), (0))))) ? 2 : 4);
					break;
				case 9:
					num = ((num2 >= array.Length) ? 12 : 5);
					break;
				case 5:
					num = ((array[num2] == num3) ? 10 : 6);
					break;
				case 7:
					if ((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController) == (UnityEngine.Object)(null))
					{
						goto IL_0066;
					}
					num = 3;
					break;
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0116;
				case 10:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					if (((Behaviour)(animator)).isActiveAndEnabled)
					{
						num = 7;
						break;
					}
					goto IL_0066;
				case 12:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0066:
					num = 1;
					break;
					IL_0116:
					num = 9;
					break;
					IL_01d6:
					animatorStateInfo3 = animatorStateInfo;
					num = 8;
					break;
				}
			}
		}

		public static int[] ToHashes(IReadOnlyList<string> states)
		{
			if (states != null)
			{
				int num = 1;
				int num2 = default;
				int[] array = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (num2 < states.Count)
						{
							num = 0;
							continue;
						}
						return array;
					case 0:
						array[num2] = Animator.StringToHash((string)(states[num2]));
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0095;
					case 2:
						{
							array = new int[states.Count];
							num2 = 0;
							goto IL_0095;
						}
						IL_0095:
						num = 3;
						continue;
					}
					if (states.Count == 0)
					{
						break;
					}
					num = 2;
				}
			}
			return Array.Empty<int>();
		}

		private unsafe void TickListeners()
		{
			int num = 10;
			StateListener stateListener = default;
			int num2 = default;
			StageActor stageActor = default;
			bool flag = default;
			System.Action action2 = default;
			System.Action action3 = default;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					stateListener = _listeners[num2];
					if (((VGame.FunctionView.Stage)(this)).TryGetActor((string)(stateListener.ActorKey), out *(StageActor*)((UIntPtr)(&stageActor))))
					{
						num = 13;
						break;
					}
					goto case 15;
				case 2:
					if (stateListener.FireOnStart)
					{
						num = 17;
						break;
					}
					goto case 15;
				case 9:
					if (flag != stateListener.LastInside.Value)
					{
						num = 1;
						break;
					}
					goto case 15;
				case 17:
				{
					System.Action onEnter = stateListener.OnEnter;
					if (onEnter == null)
					{
						action2 = onEnter;
						num = 15;
					}
					else
					{
						action2 = onEnter;
						num = 20;
					}
					break;
				}
				case 7:
					if (!(UnityEngine.Object)(((Animator)(stageActor.Animator)).runtimeAnimatorController) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto case 15;
				case 15:
					num = 18;
					break;
				case 11:
					if (num2 < _listeners.Count)
					{
						num = 16;
						break;
					}
					return;
				case 18:
					num2 += 1;
					goto IL_01af;
				case 5:
				{
					System.Action onEnter2 = stateListener.OnEnter;
					if (onEnter2 == null)
					{
						action3 = onEnter2;
						num = 12;
					}
					else
					{
						action3 = onEnter2;
						num = 14;
					}
					break;
				}
				case 19:
				{
					System.Action onExit = stateListener.OnExit;
					if (onExit == null)
					{
						action = onExit;
						num = 6;
					}
					else
					{
						action = onExit;
						num = 3;
					}
					break;
				}
				case 1:
					stateListener.LastInside = flag;
					num = (flag ? 5 : 19);
					break;
				case 8:
					stateListener.LastInside = flag;
					if (flag)
					{
						num = 2;
						break;
					}
					goto case 15;
				case 0:
					if (_disposed)
					{
						return;
					}
					goto case 15;
				case 14:
					action3();
					goto case 6;
				case 13:
					if (!(UnityEngine.Object)(stageActor.Animator) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto case 15;
				case 20:
					action2();
					goto case 15;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01af;
				case 6:
				case 12:
					num = 0;
					break;
				case 4:
					flag = VGame.FunctionView.Stage.IsInStates((Animator)(stageActor.Animator), (stateListener.StateHashes));
					num = (stateListener.LastInside.HasValue ? 9 : 8);
					break;
				case 3:
					{
						action();
						goto case 6;
					}
					IL_01af:
					num = 11;
					break;
				}
			}
		}

		public void SubmitParam(string group, List<string> actorKeys, string paramName, EStageAnimatorParamType type, int intValue, float floatValue, bool boolValue, string gateActorKey, List<string> gateStates, System.Action onApplied)
		{
			int num = 2;
			ParamRequest paramRequest = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					_pendingRequests.Remove(group);
					((VGame.FunctionView.Stage)(this)).ApplyParam((VGame.FunctionView.Stage.ParamRequest)(paramRequest));
					return;
				case 1:
					_pendingRequests[group] = paramRequest;
					return;
				}
				paramRequest = new ParamRequest
				{
					ActorKeys = actorKeys,
					ParamName = paramName,
					ParamType = type,
					IntValue = intValue,
					FloatValue = floatValue,
					BoolValue = boolValue,
					GateActorKey = gateActorKey,
					GateStateHashes = VGame.FunctionView.Stage.ToHashes((IReadOnlyList<string>)(gateStates)),
					OnApplied = onApplied
				};
				num = ((!((VGame.FunctionView.Stage)(this)).IsGateOpen((VGame.FunctionView.Stage.ParamRequest)(paramRequest))) ? 1 : 0);
			}
		}

		private unsafe bool IsGateOpen(ParamRequest request)
		{
			int num = 0;
			StageActor stageActor = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return VGame.FunctionView.Stage.IsInStates((Animator)(stageActor.Animator), (request.GateStateHashes));
				default:
					if (!string.IsNullOrEmpty(request.GateActorKey))
					{
						num = 1;
						break;
					}
					goto IL_0073;
				case 2:
					return (byte)(1) != 0;
				case 1:
					if (request.GateStateHashes.Length != 0)
					{
						num = 5;
						break;
					}
					goto IL_0073;
				case 5:
					num = ((!((VGame.FunctionView.Stage)(this)).TryGetActor((string)(request.GateActorKey), out *(StageActor*)((UIntPtr)(&stageActor)))) ? 4 : 3);
					break;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0073:
					num = 2;
					break;
				}
			}
		}

		private unsafe void ApplyParam(ParamRequest request)
		{
			int num = 1;
			StringBuilder stringBuilder = default;
			string current = default;
			StageActor stageActor = default;
			StringBuilder stringBuilder3 = default;
			StringBuilder stringBuilder4 = default;
			object value = default;
			Animator animator = default;
			StageActor stageActor2 = default;
			string current2 = default;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (request.ParamName == "Focus")
					{
						num = 0;
						break;
					}
					goto IL_0200;
				case 0:
					{
						stringBuilder = new StringBuilder(ExprUtility.Xor((537900291), (537900387)));
						stringBuilder.Append("[StageDbg] Focus=").Append(request.IntValue);
						List<string>.Enumerator enumerator = request.ActorKeys.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0168:
								num = 5;
								while (true)
								{
									StringBuilder stringBuilder2;
									string text;
									switch (num)
									{
									case 1:
										if (!current.StartsWith("Battle_"))
										{
											break;
										}
										goto IL_013c;
									default:
										current = enumerator.Current;
										if (!current.StartsWith("Story_"))
										{
											num = 1;
											continue;
										}
										goto IL_013c;
									case 4:
									{
										StringBuilder stringBuilder5 = stringBuilder.Append((char)32).Append(current).Append((char)(61));
										if (!((VGame.FunctionView.Stage)(this)).TryGetActor((string)(current), out *(StageActor*)((UIntPtr)(&stageActor))))
										{
											stringBuilder3 = stringBuilder5;
											num = 6;
										}
										else
										{
											stringBuilder3 = stringBuilder5;
											num = 3;
										}
										continue;
									}
									case 0:
										stringBuilder4.Append((string)value);
										break;
									case 3:
										stringBuilder2 = stringBuilder3;
										text = StageActor.DescribeAnimator((Animator)(stageActor.Animator));
										goto IL_0190;
									case 6:
										stringBuilder2 = stringBuilder3;
										text = "none";
										goto IL_0190;
									case 5:
										{
											if (enumerator.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_008a;
										}
										IL_0190:
										value = text;
										stringBuilder4 = stringBuilder2;
										num = 0;
										continue;
										IL_013c:
										num = 4;
										continue;
									}
									goto IL_0168;
									continue;
									end_IL_008a:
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
						goto IL_01d4;
					}
					IL_0200:
					num = 0;
					goto IL_01d4;
					IL_01d4:
					switch (num)
					{
					case 0:
					{
						List<string>.Enumerator enumerator = request.ActorKeys.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0282:
								num = 8;
								while (true)
								{
									switch (num)
									{
									case 1:
										animator = stageActor2.Animator;
										switch (request.ParamType)
										{
										case EStageAnimatorParamType.Float:
											num = 9;
											continue;
										case EStageAnimatorParamType.Int:
											num = 0;
											continue;
										case EStageAnimatorParamType.Bool:
											num = 4;
											continue;
										case EStageAnimatorParamType.Trigger:
											num = 5;
											continue;
										}
										break;
									case 7:
										Log.LogWarning((string)("[Stage] 设参时演员不存在或无 Controller: {0}"), (string)(current2));
										break;
									case 0:
										((Animator)(animator)).SetInteger((string)(request.ParamName), (request.IntValue));
										break;
									default:
										current2 = enumerator.Current;
										if (((VGame.FunctionView.Stage)(this)).TryGetActor((string)(current2), out *(StageActor*)((UIntPtr)(&stageActor2))))
										{
											num = 3;
											continue;
										}
										goto IL_02c1;
									case 5:
										((Animator)(animator)).SetTrigger((string)(request.ParamName));
										break;
									case 2:
										if (!(UnityEngine.Object)(((Animator)(stageActor2.Animator)).runtimeAnimatorController) == (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										goto IL_02c1;
									case 4:
										((Animator)(animator)).SetBool((string)(request.ParamName), ((request.BoolValue ? ((byte)1) : ((byte)0))) != 0);
										break;
									case 9:
										((Animator)(animator)).SetFloat((string)(request.ParamName), (request.FloatValue));
										break;
									case 8:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0221;
										}
										num = 6;
										continue;
									case 3:
										{
											if (!(UnityEngine.Object)(stageActor2.Animator) == (UnityEngine.Object)(null))
											{
												num = 2;
												continue;
											}
											goto IL_02c1;
										}
										IL_02c1:
										num = 7;
										continue;
									}
									goto IL_0282;
									continue;
									end_IL_0221:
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
						while (true)
						{
							switch (num)
							{
							case 1:
								return;
							case 0:
								action();
								return;
							}
							System.Action onApplied = request.OnApplied;
							if (onApplied == null)
							{
								action = onApplied;
								num = 1;
							}
							else
							{
								action = onApplied;
								num = 0;
							}
						}
					}
					}
					Log.LogInfo((string)(stringBuilder.ToString()));
					goto IL_0200;
				}
			}
		}

		private unsafe void TickPendingRequests()
		{
			int num = 0;
			List<string> list = default;
			string current = default;
			ParamRequest value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_pendingRequests.Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						default:
						{
							list.AddRange(_pendingRequests.Keys);
							List<string>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (_pendingRequests.TryGetValue(current, out value))
											{
												num = 0;
												continue;
											}
											break;
										case 2:
											_pendingRequests.Remove(current);
											((VGame.FunctionView.Stage)(this)).ApplyParam((VGame.FunctionView.Stage.ParamRequest)(value));
											break;
										case 1:
											if (enumerator.MoveNext())
											{
												num = 3;
												continue;
											}
											return;
										case 0:
											if (((VGame.FunctionView.Stage)(this)).IsGateOpen((VGame.FunctionView.Stage.ParamRequest)(value)))
											{
												num = 2;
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
				num = 1;
			}
		}
	}
}
