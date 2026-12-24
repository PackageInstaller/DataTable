namespace VGame.FunctionView
{
	public class DisplayNodeHandler : CutsceneNodeBaseHandler<DisplayNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass23_0
		{
			public DisplayNodeHandler <>4__this;

			public DisplayNode node;

			public Scene clientScene;

			public bool graphStoped;

			public bool reload;

			internal void <OnNodeFinish>b__0()
			{
				((DisplayNodeHandler)(<>4__this)).ReleaseResources((DisplayNode)(node), (Scene)(clientScene), ((graphStoped ? ((byte)1) : ((byte)0))) != 0, ((reload ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public DisplayNode node;

			public string cutscenePath;

			internal void <GetCutsceneDependencies>b__0(string detail)
			{
				throw new InvalidOperationException(ZString.Format((string)("[DisplayNode] 预加载对白角色失败: StoryID={0}, NodeIndex={1}, AnimState={2}, CutscenePath={3}, {4}"), (node.preloadStoryID), (((AScriptBase)(node)).NodeIndex), (EDisplayAnimState)((int)node.animState), (string)(cutscenePath), (string)(detail)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public DisplayNode node;

			public DisplayNodeHandler <>4__this;

			public Action<Cutscene.StopMode> <>9__1;

			internal void <ExecAsync>b__0()
			{
				int num = 0;
				Action<Cutscene.StopMode> action = default;
				float num2 = default;
				Cutscene cutscene = default;
				while (true)
				{
					Cutscene cutscene2;
					float num3;
					Action<Cutscene.StopMode> action2;
					switch (num)
					{
					default:
						cutscene2 = ((CutsceneNodeBase)(node)).cutscene;
						num3 = -406687305;
						action2 = <>9__1;
						if (action2 == null)
						{
							action = action2;
							num2 = num3;
							cutscene = cutscene2;
							num = 1;
							break;
						}
						goto IL_006a;
					case 1:
						cutscene2 = cutscene;
						num3 = num2;
						action2 = (<>9__1 = (Cutscene.StopMode stopMode) =>
						{
							((DisplayNodeHandler)(<>4__this)).OnAfterPlayCutscene((DisplayNode)(node));
							((DisplayNodeHandler)(<>4__this)).OnCutscenePlayEnd((DisplayNode)(node), (Cutscene.StopMode)((int)stopMode));
						});
						goto IL_006a;
					case 2:
						{
							((Cutscene)(cutscene)).Play((num2), (Action<Cutscene.StopMode>)(action));
							return;
						}
						IL_006a:
						action = action2;
						num2 = num3;
						cutscene = cutscene2;
						num = 2;
						break;
					}
				}
			}

			internal void <ExecAsync>b__1(Cutscene.StopMode stopMode)
			{
				((DisplayNodeHandler)(<>4__this)).OnAfterPlayCutscene((DisplayNode)(node));
				((DisplayNodeHandler)(<>4__this)).OnCutscenePlayEnd((DisplayNode)(node), (Cutscene.StopMode)((int)stopMode));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public List<(int stationTemplateID, int slotIndex, GameObject slot, GameObject actor)> bound;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DisplayNode node;

			public DisplayNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DisplayNodeHandler displayNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 7);
					<>c__DisplayClass6_0 obj = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							obj = new <>c__DisplayClass6_0();
							obj.node = node;
							obj.<>4__this = <>4__this;
							if (!((FlowNode)(obj.node)).isPreparing)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ec;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_00ec;
						case 9:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01ad;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ad;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0282;
						case 0:
						{
							DisplayContext displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(obj.node)).ClientScene()));
							eTTask = ((ETTask)(((DisplayNodeHandler)(displayNodeHandler)).SampleCutsceneWithDisplayStationLight((DisplayNode)(obj.node), (DisplayContext)(displayContext), (System.Action)(new System.Action(obj.<ExecAsync>b__0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0282;
						}
						default:
							num2 = ((num == (1)) ? 2 : 6);
							continue;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01ad:
							num2 = 5;
							continue;
							IL_0282:
							num2 = 3;
							continue;
							IL_00ec:
							num2 = 9;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DisplayNode node;

			public Flow flow;

			public DisplayNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DisplayNodeHandler displayNodeHandler = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 8 : 7);
					ETTask eTTask = default;
					DisplayContext displayContext = default;
					int num4 = default;
					string text = default;
					while (true)
					{
						switch (num2)
						{
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							if (!((FlowNode)(node)).isPreparing)
							{
								num2 = 0;
								continue;
							}
							goto IL_02fe;
						case 2:
							((DisplayNodeHandler)(displayNodeHandler)).RegisterEvents((DisplayNode)(node));
							num2 = ((!((FlowNode)(node)).prepared) ? 10 : 3);
							continue;
						case 15:
							((ETTask)(eTTask)).GetResult();
							node.cachedFlow = this.flow;
							displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
							if (displayContext != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_02e6;
						case 5:
							eTTask = ((ETTask)(((DisplayNodeHandler)(displayNodeHandler)).SampleCutsceneWithDisplayStationLight((DisplayNode)(node), (DisplayContext)(displayContext), (System.Action)(null), (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_030a;
						case 0:
						{
							FlowOutput output = node.output;
							Flow flow = this.flow;
							TraceRt.ViewEnter((402892409));
							((FlowOutput)(output)).Call((flow));
							TraceRt.ViewExit();
							goto IL_02fe;
						}
						case 10:
							DisplayNodeHandler.PinContextCharacters((DisplayNode)(node), (DisplayContext)(displayContext));
							DialogueUtil.TryCallPreExecution((ICutsceneNode)(null), (((byte)(0))) != 0);
							((DisplayNodeHandler)(displayNodeHandler)).InstantiatePrefab((DisplayNode)(node));
							DisplayUtility.ApplyDisplayLocalMoment((DisplayContext)(displayContext), (Cutscene)(((CutsceneNodeBase)(node)).cutscene));
							((DisplayNodeHandler)(displayNodeHandler)).InitCutsceneInfo((DisplayNode)(node));
							((DisplayNodeHandler)(displayNodeHandler)).OnBeforePlayCutscene((DisplayNode)(node));
							if (((FlowNode)(node)).isPreparing)
							{
								num2 = 5;
								continue;
							}
							goto IL_0117;
						case 6:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_0390;
						case 3:
							flag = (byte)(1) != 0;
							break;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_030a;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 13 : 6);
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0390;
						case 12:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							flag = (byte)(0) != 0;
							break;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto IL_0117;
						case 9:
							if (DisplayUtility.GetFirstValidSlot((DisplayContext)(displayContext), (EDisplayAnimState)((int)node.animState), (List<int>)(node.slotIndices), out *(int*)((UIntPtr)(&num4)), out *(string*)((UIntPtr)(&text))))
							{
								num2 = 2;
								continue;
							}
							goto IL_02e6;
						case 1:
							{
								DisplayNode displayNode = node;
								int num3 = 1;
								TraceRt.ViewEnter((1374414813 ^ 0x401F8957));
								((FlowNode)(displayNode)).prepared = (((byte)num3)) != 0;
								TraceRt.ViewExit();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_02e6:
							num2 = 11;
							continue;
							IL_0390:
							num2 = 15;
							continue;
							IL_0117:
							num2 = 1;
							continue;
							IL_02fe:
							num2 = 14;
							continue;
							IL_030a:
							num2 = 4;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SampleCutsceneWithDisplayStationLight>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DisplayContext context;

			public System.Action sample;

			public bool useNodePrepare;

			public DisplayNode node;

			private <>c__DisplayClass7_0 <>8__1;

			private cfg.Cultivation.EScheduleMomentType <moment>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 0);
					ETTask eTTask = default;
					System.Action action = default;
					System.Action action4 = default;
					object obj3 = default;
					object obj = default;
					object obj2 = default;
					int num3 = default;
					int num4 = default;
					GameObject gameObject2 = default;
					GameObject gameObject = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num2 = 10;
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							action();
							goto case 7;
						case 10:
							if (!useNodePrepare)
							{
								goto end_IL_0030;
							}
							num2 = 3;
							continue;
						case 2:
							<>8__1 = new <>c__DisplayClass7_0();
							num2 = ((!DisplayUtility.TryGetDisplayLocalMoment((DisplayContext)(context), out <moment>5__2)) ? 8 : 5);
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0071;
						case 8:
						{
							System.Action action2 = sample;
							if (action2 == null)
							{
								action = action2;
								num2 = 7;
							}
							else
							{
								action = action2;
								num2 = 1;
							}
							continue;
						}
						case 3:
							eTTask = ((ETTask)(((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Prepare((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0071;
						default:
							if (num != (1))
							{
								num2 = 2;
								continue;
							}
							break;
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 5:
							{
								<>8__1.bound = new List<(int, int, GameObject, GameObject)>();
								StorySceneManager.ActorBoundToStationSlot = (Action<int, int, GameObject, GameObject>)Delegate.Combine(StorySceneManager.ActorBoundToStationSlot, new Action<int, int, GameObject, GameObject>(OnActorBound));
								break;
							}
							IL_0071:
							num2 = 9;
							continue;
						}
						try
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 4:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								default:
									num2 = ((num != (1)) ? 5 : 2);
									break;
								case 8:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_024f;
								case 7:
									if (useNodePrepare)
									{
										num2 = 6;
										break;
									}
									goto end_IL_024f;
								case 6:
									eTTask = ((ETTask)(((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Prepare((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 4;
										break;
									}
									goto IL_02bf;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02bf;
								case 3:
									num2 = 7;
									break;
								case 1:
									action4();
									goto case 3;
								case 5:
									{
										System.Action action3 = sample;
										if (action3 == null)
										{
											action4 = action3;
											num2 = 3;
										}
										else
										{
											action4 = action3;
											num2 = 1;
										}
										break;
									}
									IL_02bf:
									num2 = 8;
									break;
								}
								continue;
								end_IL_024f:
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
									StorySceneManager.ActorBoundToStationSlot = (Action<int, int, GameObject, GameObject>)Delegate.Remove(StorySceneManager.ActorBoundToStationSlot, new Action<int, int, GameObject, GameObject>(OnActorBound));
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 0;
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
							object obj4;
							string text;
							switch (num2)
							{
							case 3:
								obj4 = obj3;
								text = "null";
								goto IL_04d1;
							case 0:
								obj4 = obj3;
								text = ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene)).name;
								goto IL_04d1;
							default:
								if (!(UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
								{
									obj3 = "[Display站位夜间光照] cutscene={0}, moment={1}, 自带站位绑定数={2}";
									num2 = 3;
								}
								else
								{
									obj3 = "[Display站位夜间光照] cutscene={0}, moment={1}, 自带站位绑定数={2}";
									num2 = 0;
								}
								continue;
							case 2:
								{
									Log.LogInfo((string)(obj), (string)(obj2), (cfg.Cultivation.EScheduleMomentType)((int)<moment>5__2), (<>8__1.bound.Count));
									List<(int, int, GameObject, GameObject)>.Enumerator enumerator = <>8__1.bound.GetEnumerator();
									try
									{
										while (true)
										{
											IL_05f6:
											num2 = 3;
											while (true)
											{
												switch (num2)
												{
												default:
													(num3, num4, gameObject2, gameObject) = enumerator.Current;
													if (!(UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
													{
														num2 = 1;
														continue;
													}
													break;
												case 3:
													if (!enumerator.MoveNext())
													{
														goto end_IL_0522;
													}
													num2 = 2;
													continue;
												case 4:
													node.stationLights.Add((gameObject, num3, num4));
													break;
												case 0:
													if (StationSlotLightingRuntime.ApplyDisplayStationSlotLight((num3), (num4), (Transform)(((GameObject)(gameObject2)).transform), (GameObject)(gameObject), (cfg.Cultivation.EScheduleMomentType)((int)<moment>5__2)))
													{
														num2 = 4;
														continue;
													}
													break;
												case 1:
													if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
													{
														num2 = 0;
														continue;
													}
													break;
												}
												goto IL_05f6;
												continue;
												end_IL_0522:
												break;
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
													goto IL_063d;
												}
												break;
											case 1:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_063d:
											num2 = 1;
										}
									}
									break;
								}
								IL_04d1:
								obj2 = text;
								obj = obj4;
								num2 = 2;
								continue;
							}
							break;
						}
						break;
						continue;
						end_IL_0030:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				void OnActorBound(int stationTemplateID, int slotIndex, GameObject slot, GameObject actor)
				{
					((<>c__DisplayClass7_0)(object)this).bound.Add((stationTemplateID, slotIndex, slot, actor));
				}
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

		private unsafe bool ResolvePreloadPaths(DisplayNode node, out string cutscenePath, out string stationTemplatePath)
		{
			int num = 9;
			DisplayContext displayContext = default;
			object obj2 = default;
			int num2 = default;
			DisplaySlotContext displaySlotContext = default;
			DisplayComponent displayComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					displayContext = (DisplayContext)obj2;
					num = ((displayContext != null) ? 6 : 5);
					continue;
				case 6:
					num = (DisplayUtility.GetFirstValidSlot((DisplayContext)(displayContext), (EDisplayAnimState)((int)node.animState), (List<int>)(node.slotIndices), out *(int*)((UIntPtr)(&num2)), out cutscenePath) ? 7 : 3);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 2:
					((DisplaySlotContext)(displaySlotContext)).StationTemplatePaths.TryGetValue(node.animState, out stationTemplatePath);
					goto IL_0061;
				case 1:
					obj = null;
					goto IL_0141;
				case 5:
					return (byte)(0) != 0;
				case 7:
					if (((DisplayContext)(displayContext)).GetSlotContext((num2), out *(DisplaySlotContext*)((UIntPtr)(&displaySlotContext))))
					{
						num = 2;
						continue;
					}
					goto IL_0061;
				case 8:
					obj = ((DisplayComponent)(displayComponent)).GetPreloadContext();
					goto IL_0141;
				case 4:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0141:
					obj2 = obj;
					num = 0;
					continue;
					IL_0061:
					num = 4;
					continue;
				}
				cutscenePath = null;
				stationTemplatePath = null;
				DisplayComponent displayComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DisplayComponent>();
				if (displayComponent2 == null)
				{
					displayComponent = displayComponent2;
					num = 1;
				}
				else
				{
					displayComponent = displayComponent2;
					num = 8;
				}
			}
		}

		public unsafe override void OnNodePreload(DisplayNode node, List<string> lstRes)
		{
			int num = 1;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!string.IsNullOrEmpty(text2))
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					lstRes.Add(text);
					goto IL_002a;
				case 0:
					if (!lstRes.Contains(text2))
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					if (!string.IsNullOrEmpty(text))
					{
						num = 5;
						continue;
					}
					goto IL_002a;
				case 2:
					lstRes.Add(text2);
					return;
				case 5:
					{
						if (!lstRes.Contains(text))
						{
							num = 3;
							continue;
						}
						goto IL_002a;
					}
					IL_002a:
					num = 6;
					continue;
				}
				((CutsceneNodeBaseHandler<DisplayNode>)(this)).OnNodePreload((DisplayNode)(node), (List<string>)(lstRes));
				if (!((DisplayNodeHandler)(this)).ResolvePreloadPaths((DisplayNode)(node), out *(string*)((UIntPtr)(&text)), out *(string*)((UIntPtr)(&text2))))
				{
					return;
				}
				num = 4;
			}
		}

		public unsafe override CutsceneResourceManifest GetCutsceneDependencies(DisplayNode node, List<string> lstRes, List<Func<ETTask>> lstExtra)
		{
			int num = 6;
			<>c__DisplayClass2_0 obj2 = default;
			string text = default;
			DisplayComponent displayComponent2 = default;
			Cutscene cutscene = default;
			GameObject gameObject = default;
			CutsceneResourceManifest result;
			object obj4 = default;
			ObjectInfo objectInfo = default;
			Scene scene = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj5;
				switch (num)
				{
				case 1:
					Log.Error((string)(ZString.Format((string)("[Display] GetCutsceneDependencies: cutscene resource not found: {0}"), (string)(obj2.cutscenePath))));
					return null;
				default:
					obj2 = new <>c__DisplayClass2_0();
					obj2.node = node;
					if (!((DisplayNodeHandler)(this)).ResolvePreloadPaths((DisplayNode)(obj2.node), out obj2.cutscenePath, out *(string*)((UIntPtr)(&text))))
					{
						return null;
					}
					num = 12;
					continue;
				case 2:
					obj3 = ((DisplayComponent)(displayComponent2)).GetPreloadContext();
					goto IL_01ee;
				case 8:
					obj3 = null;
					goto IL_01ee;
				case 13:
					cutscene = ((GameObject)(gameObject)).GetComponent<Cutscene>();
					result = null;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					break;
				case 4:
					gameObject = obj4 as GameObject;
					num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 1 : 13);
					continue;
				case 3:
					obj3 = null;
					goto IL_01ee;
				case 12:
					if (!string.IsNullOrEmpty(obj2.cutscenePath))
					{
						num = 0;
						continue;
					}
					return null;
				case 0:
				{
					ObjectInfo objectInfo2 = AssetCache.GetCacheObject((string)(obj2.cutscenePath));
					if (objectInfo2 == null)
					{
						objectInfo = objectInfo2;
						num = 5;
					}
					else
					{
						objectInfo = objectInfo2;
						num = 7;
					}
					continue;
				}
				case 7:
					obj5 = objectInfo.obj;
					goto IL_01a8;
				case 9:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 11;
					}
					continue;
				}
				case 5:
					obj5 = null;
					goto IL_01a8;
				case 11:
				{
					DisplayComponent displayComponent = ((Entity)(scene)).GetComponent<DisplayComponent>();
					if (displayComponent == null)
					{
						displayComponent2 = displayComponent;
						num = 8;
					}
					else
					{
						displayComponent2 = displayComponent;
						num = 2;
					}
					continue;
				}
				case 10:
					{
						CutsceneLocalMomentScope? cutsceneLocalMomentScope = DisplayUtility.BeginDisplayMomentScope((DisplayContext)(obj));
						Action<string> onPreloadCharacterMissing = SayAction.OnPreloadCharacterMissing;
						try
						{
							switch (0)
							{
							default:
								SayAction.OnPreloadCharacterMissing = obj2.<GetCutsceneDependencies>b__0;
								result = CutsceneNodeBaseHandler<DisplayNode>.CollectCutsceneManifest((CutsceneNodeBase)(obj2.node), (Cutscene)(cutscene), (List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra));
								break;
							}
						}
						finally
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									SayAction.OnPreloadCharacterMissing = onPreloadCharacterMissing;
									if (cutsceneLocalMomentScope.HasValue)
									{
										goto IL_026d;
									}
									break;
								case 0:
								{
									CutsceneLocalMomentScope valueOrDefault = cutsceneLocalMomentScope.GetValueOrDefault();
									((CutsceneLocalMomentScope*)((nint)(&valueOrDefault)))->Dispose();
									break;
								}
								}
								break;
								IL_026d:
								num = 0;
							}
						}
						break;
					}
					IL_01ee:
					obj = obj3;
					num = 10;
					continue;
					IL_01a8:
					obj4 = obj5;
					num = 4;
					continue;
				}
				break;
			}
			return result;
		}

		protected override void RegisterCustomPorts(DisplayNode node)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (node.trigger)
					{
						break;
					}
					return;
				case 0:
				{
					FlowHandler flowHandler = TriggerExec;
					TraceRt.ViewEnter((480120113));
					FlowInput triggerInput = ((FlowNode)(node)).AddFlowInput((string)("TriggerIn"), (FlowHandler)(flowHandler), (string)(""));
					TraceRt.ViewExit();
					node.triggerInput = triggerInput;
					TraceRt.ViewEnter((ExprUtility.Multiply((199878415), (-1034737228))));
					FlowOutput triggerOutput = ((FlowNode)(node)).AddFlowOutput((string)("TriggerOut"), (string)(""));
					TraceRt.ViewExit();
					node.triggerOutput = triggerOutput;
					return;
				}
				}
				num = 0;
			}
		}

		private unsafe void TriggerExec(Flow flow)
		{
			DisplayNode displayNode = default;
						goto __obf_state_193_default;
			__obf_state_193_default:
				displayNode = ((Flow*)((nint)(&flow)))->node as DisplayNode;
				if (displayNode == null)
				{
					return;
				}
				goto __obf_state_193_0;
			__obf_state_193_0:
				if (!(UnityEngine.Object)(((CutsceneNodeBase)(displayNode)).cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_193_2;
				}
				return;
			__obf_state_193_2:
				if (((Cutscene)(((CutsceneNodeBase)(displayNode)).cutscene)).isActive)
				{
					goto __obf_state_193_3;
				}
				return;
			__obf_state_193_3:
				{
					((DisplayNodeHandler)(this)).OnNodeFinish((DisplayNode)(displayNode), (((byte)(0))) != 0, (((byte)(0))) != 0);
					FlowOutput triggerOutput = displayNode.triggerOutput;
					Flow flow2 = flow;
					TraceRt.ViewEnter((ExprUtility.Add((901278370), (-383321353))));
					((FlowOutput)(triggerOutput)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}


		}

		[AsyncStateMachine(typeof(<Prepare>d__5))]
		public unsafe override ETTask<bool> Prepare(Flow flow, DisplayNode node)
		{
			<Prepare>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DisplayNodeHandler.<Prepare>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__6))]
		protected unsafe override ETTask ExecAsync(Flow flow, DisplayNode node)
		{
			<ExecAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DisplayNodeHandler.<ExecAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SampleCutsceneWithDisplayStationLight>d__7))]
		private unsafe ETTask SampleCutsceneWithDisplayStationLight(DisplayNode node, DisplayContext context, System.Action sample = null, bool useNodePrepare = false)
		{
			<SampleCutsceneWithDisplayStationLight>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.node = node;
			obj.context = context;
			obj.sample = sample;
			obj.useNodePrepare = useNodePrepare;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DisplayNodeHandler.<SampleCutsceneWithDisplayStationLight>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void InstantiatePrefab(DisplayNode node)
		{
			int num = 6;
			string text = default;
			DisplayContext displayContext = default;
			int num2 = default;
			DisplaySlotContext displaySlotContext2 = default;
			Transform transform = default;
			GameObject gameObject = default;
			string value = default;
			DisplaySlotContext displaySlotContext = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					((CutsceneNodeBase)(node)).cutscene = (Cutscene)(DialogueUtil.InstantiateManagedCutscene((CutsceneNodeBase)(node), (string)(text)));
					if (((DisplayContext)(displayContext)).GetSlotContext((num2), out *(DisplaySlotContext*)((UIntPtr)(&displaySlotContext2))))
					{
						num = 5;
						break;
					}
					goto IL_0044;
				case 7:
					((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0044;
				case 2:
					gameObject = DialogueUtil.GetPreloadedAsset<GameObject>((string)(value));
					num = ((!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null)) ? 4 : 0);
					break;
				case 3:
					Log.Error((string)(ZString.Format((string)("[Display] cutscenePrefab not found: {0}"), (string)(text))));
					return;
				case 5:
					if (((DisplaySlotContext)(displaySlotContext2)).StationTemplatePaths.TryGetValue(node.animState, out value))
					{
						num = 2;
						break;
					}
					goto IL_0044;
				default:
					displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
					if (DisplayUtility.GetFirstValidSlot((DisplayContext)(displayContext), (EDisplayAnimState)((int)node.animState), (List<int>)(node.slotIndices), out *(int*)((UIntPtr)(&num2)), out *(string*)((UIntPtr)(&text))))
					{
						num = 8;
						break;
					}
					return;
				case 8:
					num = ((UnityEngine.Object)(DialogueUtil.GetPreloadedAsset<GameObject>((string)(text))) == (UnityEngine.Object)(null) ? 3 : 9);
					break;
				case 0:
					node.stationTemplate = DialogueManager.InstantiateGameObject((GameObject)(gameObject), (Transform)(((UnityEngine.Component)(((CutsceneNodeBase)(node)).cutscene)).transform));
					transform = ((Transform)(((GameObject)(node.stationTemplate)).transform)).Find((string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(1)]));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0044;
				case 4:
					Log.Error((string)(ZString.Format((string)("[Display] stationTemplatePrefab not found: {0}"), (string)(value))));
					goto IL_0044;
				case 1:
					{
						List<int>.Enumerator enumerator = node.slotIndices.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02ad:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										((DisplaySlotContext)(displaySlotContext)).Cutscene = (Cutscene)(((CutsceneNodeBase)(node)).cutscene);
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_024d;
										}
										num = 2;
										continue;
									default:
									{
										int current = enumerator.Current;
										if (((DisplayContext)(displayContext)).GetSlotContext((current), out *(DisplaySlotContext*)((UIntPtr)(&displaySlotContext))))
										{
											num = 1;
											continue;
										}
										break;
									}
									}
									goto IL_02ad;
									continue;
									end_IL_024d:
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
						LobbyAvatarCameraGuideHold.RegisterSlotCutscene((Cutscene)(((CutsceneNodeBase)(node)).cutscene), (List<int>)(node.slotIndices));
						return;
					}
					IL_0044:
					num = 1;
					break;
				}
			}
		}

		private void LoadActor(DialogueActorGroup group)
		{
			GameObject gameObject = default;
			int characterID = default;
						goto __obf_state_194_default;
			__obf_state_194_1:
				((GameObject)(gameObject)).Active((((byte)(1))) != 0);
				((GameObject)(gameObject)).FakeActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_005d;
			__obf_state_194_default:
				characterID = group.CharacterID;
				if (characterID > 0)
				{
					goto __obf_state_194_3;
				}
				return;
			__obf_state_194_2:
				((CutsceneGroup)(group)).actor = (GameObject)(gameObject);
				return;
			__obf_state_194_3:
				{
					gameObject = DialogueUtil.GetObjectFromPool((characterID), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (1), (((byte)(0))) != 0);
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						goto __obf_state_194_1;
					}
					goto IL_005d;
				}
			IL_005d:
				goto __obf_state_194_2;


		}

		private unsafe void InitCutsceneInfo(DisplayNode node)
		{
			int num = 1;
			DisplayContext displayContext = default;
			List<Cutscene> list = default;
			int num2 = default;
			Slate.DirectorGroup directorGroup = default;
			SubCutscene subCutscene = default;
			CutsceneTrack current = default;
			LoadSceneNode current2 = default;
			int num4 = default;
			int num5 = default;
			DisplaySlotContext displaySlotContext2 = default;
			int num6 = default;
			string text = default;
			DialogueActorGroup dialogueActorGroup = default;
			int num3 = default;
			CCameraTransTrack cCameraTransTrack = default;
			CutsceneGroup current3 = default;
			CharacterActorGroup characterActorGroup = default;
			PrefabActorGroup prefabActorGroup = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
					if (displayContext == null)
					{
						return;
					}
					break;
				case 0:
				{
					Cutscene cutscene = ((CutsceneNodeBase)(node)).cutscene;
					Cutscene cutscene2 = cutscene;
					List<CutsceneGroup> groups = cutscene2.groups;
					VGame.Core.Pool.PooledObject<List<Cutscene>> pooledObject = VGame.Core.Pool.ListPool<Cutscene>.Get(out *(List<Cutscene>*)((UIntPtr)(&list)));
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								list.Add(cutscene);
								num2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0262;
							case 2:
								directorGroup = groups[num2] as Slate.DirectorGroup;
								if ((object)directorGroup != null)
								{
									num = 1;
									break;
								}
								goto IL_027d;
							case 1:
								{
									List<CutsceneTrack>.Enumerator enumerator = ((CutsceneGroup)(directorGroup)).tracks.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0180:
											num = 2;
											while (true)
											{
												switch (num)
												{
												case 4:
													cutscene2 = ((SubCutscene)(subCutscene)).SubCutsceneInst;
													break;
												case 0:
													subCutscene = ((CutsceneTrack)(current)).FindClip<SubCutscene>();
													if ((UnityEngine.Object)(subCutscene) != (UnityEngine.Object)(null))
													{
														num = 5;
														continue;
													}
													break;
												case 2:
													if (!enumerator.MoveNext())
													{
														goto end_IL_00f7;
													}
													num = 3;
													continue;
												case 1:
													list.Add(((SubCutscene)(subCutscene)).SubCutsceneInst);
													if (((UnityEngine.Object)(((SubCutscene)(subCutscene)).SubCutsceneInst)).name.Replace("(Clone)", "").EndsWith("_Anim"))
													{
														num = 4;
														continue;
													}
													break;
												case 5:
													if ((UnityEngine.Object)(((SubCutscene)(subCutscene)).SubCutsceneInst) != (UnityEngine.Object)(null))
													{
														num = 1;
														continue;
													}
													break;
												default:
													current = enumerator.Current;
													if (current is Slate.DirectorActionTrack)
													{
														num = 0;
														continue;
													}
													break;
												}
												goto IL_0180;
												continue;
												end_IL_00f7:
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
									goto IL_027d;
								}
								IL_008e:
								num = 2;
								break;
								IL_027d:
								num = 2;
								goto IL_024d;
								IL_0262:
								num = 0;
								goto IL_024d;
								IL_024d:
								while (true)
								{
									switch (num)
									{
									case 0:
										goto IL_028f;
									case 1:
									{
										using (IEnumerator<LoadSceneNode> enumerator2 = ((Graph)(((Node)(node)).graph)).GetAllNodesOfType<LoadSceneNode>().GetEnumerator())
										{
											while (true)
											{
												IL_03e0:
												switch (0)
												{
												default:
													if (!enumerator2.MoveNext())
													{
														break;
													}
													num = 1;
													while (true)
													{
														switch (num)
														{
														default:
															current2 = enumerator2.Current;
															if (((CutsceneNodeBase)(current2)).hasEnter)
															{
																num = 0;
																continue;
															}
															break;
														case 0:
															if (!(UnityEngine.Object)(((CutsceneNodeBase)(current2)).sceneObj) == (UnityEngine.Object)(null))
															{
																num = 2;
																continue;
															}
															break;
														case 2:
														{
															List<Cutscene>.Enumerator enumerator3 = list.GetEnumerator();
															try
															{
																while (true)
																{
																	IL_0383:
																	num = 0;
																	while (true)
																	{
																		switch (num)
																		{
																		case 0:
																			if (!enumerator3.MoveNext())
																			{
																				goto end_IL_0344;
																			}
																			num = 1;
																			continue;
																		}
																		enumerator3.Current.StoryScene = ((CutsceneNodeBase)(current2)).sceneObj;
																		goto IL_0383;
																		continue;
																		end_IL_0344:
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
															goto end_IL_02c3;
														}
														}
														goto IL_03e0;
														continue;
														end_IL_02c3:
														break;
													}
													break;
												}
												break;
											}
										}
										num = 7;
										while (true)
										{
											int num7;
											switch (num)
											{
											default:
												node.animCutscene = cutscene2;
												num4 = ExprUtility.Multiply((-1691519837), (0));
												num5 = 0;
												goto IL_0487;
											case 8:
												num7 = (((DisplaySlotContext)(displaySlotContext2)).NodeOwnsStationTemplate((EDisplayAnimState)((int)node.animState)) ? 1 : 0);
												goto IL_0567;
											case 5:
												num = ((num5 >= cutscene2.groups.Count) ? 4 : 6);
												break;
											case 1:
												num5 += 1;
												goto IL_0487;
											case 2:
												num7 = 0;
												goto IL_0567;
											case 4:
											{
												DisplayUtility.GetFirstValidSlot((DisplayContext)(displayContext), (EDisplayAnimState)((int)node.animState), (List<int>)(node.slotIndices), out *(int*)((UIntPtr)(&num6)), out *(string*)((UIntPtr)(&text)));
												DisplaySlotContext displaySlotContext = ((DisplayContext)(displayContext)).GetSlotContext((num6));
												if (displaySlotContext == null)
												{
													displaySlotContext2 = displaySlotContext;
													num = 2;
												}
												else
												{
													displaySlotContext2 = displaySlotContext;
													num = 8;
												}
												break;
											}
											case 3:
												((DisplayNodeHandler)(this)).HandleDialogueActorGroup((DialogueActorGroup)(dialogueActorGroup), (DisplayNode)(node), (DisplayContext)(displayContext), ref *(int*)((UIntPtr)(&num4)));
												goto IL_050f;
											case 6:
												dialogueActorGroup = cutscene2.groups[num5] as DialogueActorGroup;
												if ((object)dialogueActorGroup != null)
												{
													num = 3;
													break;
												}
												goto IL_050f;
											case 0:
												{
													bool flag = (byte)num3 != 0;
													List<CutsceneTrack>.Enumerator enumerator = ((CutsceneGroup)(((Cutscene)(cutscene2)).directorGroup)).tracks.GetEnumerator();
													try
													{
														while (true)
														{
															IL_05ef:
															num = 0;
															while (true)
															{
																switch (num)
																{
																case 1:
																	((CutsceneTrack)(cCameraTransTrack)).isActive = ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
																	break;
																case 0:
																	if (!enumerator.MoveNext())
																	{
																		goto end_IL_059e;
																	}
																	num = 2;
																	continue;
																default:
																	cCameraTransTrack = enumerator.Current as CCameraTransTrack;
																	if ((object)cCameraTransTrack != null)
																	{
																		num = 1;
																		continue;
																	}
																	break;
																}
																goto IL_05ef;
																continue;
																end_IL_059e:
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
														List<Cutscene>.Enumerator enumerator3 = list.GetEnumerator();
														try
														{
															while (true)
															{
																switch (0)
																{
																default:
																{
																	if (!enumerator3.MoveNext())
																	{
																		break;
																	}
																	switch (0)
																	{
																	}
																	List<CutsceneGroup>.Enumerator enumerator4 = enumerator3.Current.groups.GetEnumerator();
																	try
																	{
																		while (true)
																		{
																			IL_070a:
																			num = 2;
																			while (true)
																			{
																				switch (num)
																				{
																				default:
																					current3 = enumerator4.Current;
																					characterActorGroup = current3 as CharacterActorGroup;
																					num = (((object)characterActorGroup != null) ? 1 : 4);
																					continue;
																				case 2:
																					if (!enumerator4.MoveNext())
																					{
																						goto end_IL_069f;
																					}
																					num = 3;
																					continue;
																				case 0:
																					((DisplayNodeHandler)(this)).HandlePrefabActorGroup((PrefabActorGroup)(prefabActorGroup), (DisplayNode)(node));
																					break;
																				case 4:
																					prefabActorGroup = current3 as PrefabActorGroup;
																					if ((object)prefabActorGroup != null)
																					{
																						num = 0;
																						continue;
																					}
																					break;
																				case 1:
																					((DisplayNodeHandler)(this)).HandleCharacterActorGroup((CharacterActorGroup)(characterActorGroup), (DisplayNode)(node));
																					break;
																				}
																				goto IL_070a;
																				continue;
																				end_IL_069f:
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
																((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														num = 1;
														while (true)
														{
															switch (num)
															{
															case 0:
																((EventDispatcherComponent)(eventDispatcherComponent2)).Dispatch((default));
																return;
															case 2:
																return;
															case 3:
															{
																EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
																if (eventDispatcherComponent == null)
																{
																	eventDispatcherComponent2 = eventDispatcherComponent;
																	num = 2;
																}
																else
																{
																	eventDispatcherComponent2 = eventDispatcherComponent;
																	num = 0;
																}
																continue;
															}
															}
															((Cutscene)(cutscene)).defaultWrapMode = (Cutscene.WrapMode)((int)node.wrapMode);
															cutscene.SkipDialogueSetCharacterSlots = flag;
															((Cutscene)(cutscene)).skipRootEnabledAndDisabledOnLoop = (((node.wrapMode == (Cutscene.WrapMode)(1)) ? ((byte)1) : ((byte)0))) != 0;
															if (!flag)
															{
																num = 3;
																continue;
															}
															return;
														}
													}
													}
												}
												IL_0487:
												num = 5;
												break;
												IL_050f:
												num = 1;
												break;
												IL_0567:
												num3 = num7;
												num = 0;
												break;
											}
										}
									}
									}
									break;
									IL_028f:
									if (num2 >= groups.Count)
									{
										num = 1;
										continue;
									}
									goto IL_008e;
								}
								num2 += 1;
								goto IL_0262;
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
				num = 0;
			}
		}

		private unsafe void HandleDialogueActorGroup(DialogueActorGroup group, DisplayNode node, DisplayContext context, ref int dialogueGroupIndex)
		{
			int num = 16;
			MagClothHandler magClothHandler = default;
			DialogueActorGroup dialogueActorGroup3 = default;
			DisplaySlotContext displaySlotContext = default;
			Transform transform = default;
			int num3 = default;
			DialogueActorGroup dialogueActorGroup = default;
			int characterID = default;
			bool flag = default;
			int num6 = default;
			int num4 = default;
			while (true)
			{
				DialogueActorGroup dialogueActorGroup2;
				int num2;
				int num5;
				switch (num)
				{
				case 9:
					if ((UnityEngine.Object)(((CutsceneGroup)(group)).actor) != (UnityEngine.Object)(null))
					{
						num = 20;
						continue;
					}
					goto IL_0471;
				case 11:
					if (((GameObject)(((CutsceneGroup)(group)).actor)).TryGetComponent(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
					{
						num = 12;
						continue;
					}
					goto IL_00bf;
				case 15:
					dialogueActorGroup2 = dialogueActorGroup3;
					num2 = ((DisplaySlotContext)(displaySlotContext)).CharacterID;
					goto IL_04d1;
				case 20:
					((Transform)(((GameObject)(((CutsceneGroup)(group)).actor)).transform)).SetParent((Transform)(transform));
					((Transform)(((GameObject)(((CutsceneGroup)(group)).actor)).transform)).localPosition = (Vector3.zero);
					((Transform)(((GameObject)(((CutsceneGroup)(group)).actor)).transform)).localRotation = (Quaternion.identity);
					DisplayNodeHandler.ApplyStationSlotLight((DisplayNode)(node), (DisplayContext)(context), (DisplaySlotContext)(displaySlotContext), (Transform)(transform), (num3), (GameObject)(((CutsceneGroup)(group)).actor));
					goto IL_0471;
				case 17:
					dialogueActorGroup.CharacterID = characterID;
					((DisplayNodeHandler)(this)).LoadActor((DialogueActorGroup)(group));
					num = ((displaySlotContext == null) ? 5 : 1);
					continue;
				case 12:
					num = ((!node.enableMagicCloth) ? 6 : 10);
					continue;
				case 4:
					flag = (byte)num6 != 0;
					if (flag)
					{
						num = 13;
						continue;
					}
					goto IL_0471;
				case 14:
					DisplayStationTemplateHelper.RegisterActorToSlot((num4), (GameObject)(((CutsceneGroup)(group)).actor), (group.CharacterID));
					goto IL_01b9;
				case 1:
					num5 = (((DisplaySlotContext)(displaySlotContext)).NodeOwnsStationTemplate((EDisplayAnimState)((int)node.animState)) ? 1 : 0);
					goto IL_04e1;
				case 5:
					num5 = 0;
					goto IL_04e1;
				case 10:
					if ((int)((MagClothHandler)(magClothHandler)).LifecycleState != 2)
					{
						num = 7;
						continue;
					}
					goto IL_00bf;
				case 3:
				{
					string text = ZString.Format((string)("{0}/{1}"), (string)(StationTemplateDataCollector.namingConvention[(NamingConventionTypes)(0)]), (char)(((ushort)(ExprUtility.Add((-253563510), (253563575)) + num3))));
					transform = ((Transform)(((GameObject)(node.stationTemplate)).transform)).Find((string)(text));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					goto IL_0471;
				}
				case 22:
				{
					Transform transform2 = DisplayNodeHandler.GetInteractTargetTransform((GameObject)(((CutsceneGroup)(group)).actor));
					((BoxCollider)(GameObjectExt.GetOrAddComponent<BoxCollider>((GameObject)(((UnityEngine.Component)(transform2)).gameObject)))).size = (new Vector3(-1492999995, 1671585825, 1671585825));
					GameObjectExt.GetOrAddComponent<DisplayInteractableTrigger>((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).slotIndex = num4;
					goto IL_0454;
				}
				case 0:
					if (node.touchable)
					{
						num = 8;
						continue;
					}
					goto IL_0454;
				case 6:
					((MagClothHandler)(magClothHandler)).EnableMagicCloth((((byte)(0))) != 0);
					goto IL_00bf;
				case 18:
					dialogueActorGroup2 = dialogueActorGroup3;
					num2 = 0;
					goto IL_04d1;
				case 13:
					if ((UnityEngine.Object)(node.stationTemplate) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_0471;
				case 19:
					if ((UnityEngine.Object)(((CutsceneGroup)(group)).actor) != (UnityEngine.Object)(null))
					{
						num = 11;
						continue;
					}
					goto IL_01b9;
				case 7:
					((MagClothHandler)(magClothHandler)).PrepareForCutsceneSpawn();
					goto IL_00bf;
				case 2:
					if (group.CharacterID > 0)
					{
						num = 19;
						continue;
					}
					goto IL_01b9;
				case 8:
					if ((UnityEngine.Object)(((CutsceneGroup)(group)).actor) != (UnityEngine.Object)(null))
					{
						num = 22;
						continue;
					}
					goto IL_0454;
				case 21:
					{
						DisplayNodeHandler.InitSayActionMute((DialogueActorGroup)(group), (DisplayNode)(node), (DisplayContext)(context));
						node.dGroup.Add(group);
						return;
					}
					IL_00bf:
					if (flag)
					{
						num = 14;
						continue;
					}
					goto IL_01b9;
					IL_0471:
					num = 2;
					continue;
					IL_01b9:
					num = 0;
					continue;
					IL_0454:
					num = 21;
					continue;
					IL_04d1:
					characterID = num2;
					dialogueActorGroup = dialogueActorGroup2;
					num = 17;
					continue;
					IL_04e1:
					num6 = num5;
					num = 4;
					continue;
				}
				int num7 = dialogueGroupIndex;
				dialogueGroupIndex = num7 + ExprUtility.Xor((-2097817526), (-2097817525));
				num3 = num7;
				num4 = node.slotIndices[num3];
				displaySlotContext = ((DisplayContext)(context)).GetSlotContext((num4));
				if (displaySlotContext == null)
				{
					dialogueActorGroup3 = group;
					num = 18;
				}
				else
				{
					dialogueActorGroup3 = group;
					num = 15;
				}
			}
		}

		private static void InitSayActionMute(DialogueActorGroup group, DisplayNode node, DisplayContext context)
		{
			int num = 1;
			SayActionTrack sayActionTrack = default;
			SayAction sayAction = default;
			DisplaySlotContext displaySlotContext = default;
			int current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((DisplayContext)(context)).FocusSlotIndices.Count == 0)
					{
						return;
					}
					break;
				case 0:
				{
					List<CutsceneTrack>.Enumerator enumerator = ((CutsceneGroup)(group)).tracks.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									sayActionTrack = enumerator.Current as SayActionTrack;
									if ((object)sayActionTrack != null)
									{
										goto IL_007f;
									}
									break;
								case 1:
								{
									List<Slate.ActionClip>.Enumerator enumerator2 = ((CutsceneTrack)(sayActionTrack)).clips.GetEnumerator();
									try
									{
										while (true)
										{
											switch (0)
											{
											default:
												if (!enumerator2.MoveNext())
												{
													break;
												}
												num = 1;
												while (true)
												{
													switch (num)
													{
													default:
														sayAction = enumerator2.Current as SayAction;
														if ((object)sayAction != null)
														{
															goto IL_00c1;
														}
														break;
													case 0:
													{
														List<int>.Enumerator enumerator3 = node.slotIndices.GetEnumerator();
														try
														{
															while (true)
															{
																IL_0132:
																num = 0;
																while (true)
																{
																	switch (num)
																	{
																	case 3:
																		if (((DisplaySlotContext)(displaySlotContext)).CharacterID == group.CharacterID)
																		{
																			num = 1;
																			continue;
																		}
																		break;
																	case 0:
																		if (!enumerator3.MoveNext())
																		{
																			goto end_IL_0103;
																		}
																		num = 2;
																		continue;
																	default:
																		current = enumerator3.Current;
																		displaySlotContext = ((DisplayContext)(context)).GetSlotContext((current));
																		if (displaySlotContext != null)
																		{
																			num = 3;
																			continue;
																		}
																		break;
																	case 1:
																		((SayAction)(sayAction)).SetMute(((((((DisplayContext)(context)).FocusSlotIndices.Contains(current) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
																		break;
																	}
																	goto IL_0132;
																	continue;
																	end_IL_0103:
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
													IL_00c1:
													num = 0;
												}
												continue;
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
								IL_007f:
								num = 1;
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
				num = 0;
			}
		}

		private static void ApplyStationSlotLight(DisplayNode node, DisplayContext context, DisplaySlotContext slotContext, Transform station, int stationSlotIndex, GameObject actor)
		{
			int num = 2;
			int num3 = default;
			string value = default;
			DisplayMomentPlan displayMomentPlan2 = default;
			int num2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 6:
				{
					num3 = DisplayStationTemplateHelper.GetStationTemplateIDByPath((string)(value));
					DisplayMomentPlan displayMomentPlan = ((DisplayContext)(context)).GetExtra<DisplayMomentPlan>();
					if (displayMomentPlan == null)
					{
						displayMomentPlan2 = displayMomentPlan;
						num = 4;
					}
					else
					{
						displayMomentPlan2 = displayMomentPlan;
						num = 5;
					}
					break;
				}
				case 5:
					num4 = (int)displayMomentPlan2.Moment;
					goto IL_00ff;
				default:
					value = null;
					if (slotContext != null)
					{
						num = 1;
						break;
					}
					goto IL_002a;
				case 0:
					node.stationLights.Add((actor, num3, stationSlotIndex));
					return;
				case 1:
					((DisplaySlotContext)(slotContext)).StationTemplatePaths.TryGetValue(node.animState, out value);
					goto IL_002a;
				case 4:
					num4 = 0;
					goto IL_00ff;
				case 3:
					{
						cfg.Cultivation.EScheduleMomentType eScheduleMomentType = (cfg.Cultivation.EScheduleMomentType)num2;
						if (StationSlotLightingRuntime.ApplyDisplayStationSlotLight((num3), (stationSlotIndex), (Transform)(station), (GameObject)(actor), (cfg.Cultivation.EScheduleMomentType)((int)eScheduleMomentType)))
						{
							num = 0;
							break;
						}
						return;
					}
					IL_00ff:
					num2 = num4;
					num = 3;
					break;
					IL_002a:
					num = 6;
					break;
				}
			}
		}

		private static void ClearStationSlotLights(DisplayNode node)
		{
			switch (0)
			{
			}
			List<(GameObject, int, int)>.Enumerator enumerator = node.stationLights.GetEnumerator();
			try
			{
				int num2 = default;
				int num3 = default;
				GameObject gameObject = default;
				while (true)
				{
					IL_0068:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 2:
							StationSlotLightingRuntime.ClearStationSlotLight((num2), (num3), (GameObject)(gameObject));
							break;
						default:
							(gameObject, num2, num3) = enumerator.Current;
							if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							break;
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_0032;
						}
						goto IL_0068;
						continue;
						end_IL_0032:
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
			node.stationLights.Clear();
		}

		private void HandleCharacterActorGroup(CharacterActorGroup group, DisplayNode node)
		{
			int num = 10;
			CharacterActorGroup characterActorGroup2 = default;
			object obj2 = default;
			DisplayInteractableTrigger displayInteractableTrigger2 = default;
			object obj4 = default;
			object obj3 = default;
			CharacterActorGroup characterActorGroup = default;
			object releaseLocalActorInstanceOverrideCallback = default;
			DisplayInteractableTrigger displayInteractableTrigger3 = default;
			int slotIndex = default;
			while (true)
			{
				CharacterActorGroup characterActorGroup3;
				object obj5;
				object obj;
				string text;
				DisplayInteractableTrigger displayInteractableTrigger4;
				DisplayInteractableTrigger displayInteractableTrigger;
				int num2;
				switch (num)
				{
				case 3:
					characterActorGroup3 = characterActorGroup2;
					obj5 = new Action<CharacterActorGroup>(RecycleCharacterActorGroupActor);
					goto IL_02a7;
				case 15:
					obj = obj2;
					text = "null";
					goto IL_0280;
				case 8:
					characterActorGroup3 = characterActorGroup2;
					obj5 = null;
					goto IL_02a7;
				case 12:
					node.cGroup.Add(group);
					group.AutoInactiveOnRelease = node.autoInactive;
					if (node.autoInactive)
					{
						characterActorGroup2 = group;
						num = 8;
					}
					else
					{
						characterActorGroup2 = group;
						num = 3;
					}
					break;
				case 5:
					if (!(UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
					{
						obj2 = "CharacterActorGroup: invalid characterID. cutscene={0}, group={1}, animState={2}";
						num = 15;
					}
					else
					{
						obj2 = "CharacterActorGroup: invalid characterID. cutscene={0}, group={1}, animState={2}";
						num = 13;
					}
					break;
				case 0:
				{
					Transform transform = DisplayNodeHandler.GetInteractTargetTransform((GameObject)(((CutsceneGroup)(group)).actor));
					((BoxCollider)(GameObjectExt.GetOrAddComponent<BoxCollider>((GameObject)(((UnityEngine.Component)(transform)).gameObject)))).size = (new Vector3(1671585825, 1671585825, 1671585825));
					displayInteractableTrigger4 = GameObjectExt.GetOrAddComponent<DisplayInteractableTrigger>((GameObject)(((UnityEngine.Component)(transform)).gameObject));
					if (node.slotIndices != null)
					{
						displayInteractableTrigger2 = displayInteractableTrigger4;
						num = 2;
						break;
					}
					goto IL_02c3;
				}
				default:
					if (group.CharacterID == 0)
					{
						num = 6;
						break;
					}
					goto IL_0164;
				case 9:
					Log.LogError((string)(obj4), (string)(obj3), (string)(((CutsceneGroup)(group)).name), (EDisplayAnimState)((int)node.animState));
					return;
				case 13:
					obj = obj2;
					text = ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene)).name;
					goto IL_0280;
				case 11:
					if ((UnityEngine.Object)(((CutsceneGroup)(group)).actor) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					displayInteractableTrigger = displayInteractableTrigger2;
					num2 = 0;
					goto IL_02dd;
				case 6:
					if (string.IsNullOrEmpty(group.SceneCharactorPath))
					{
						num = 5;
						break;
					}
					goto IL_0164;
				case 4:
					characterActorGroup.ReleaseLocalActorInstanceOverrideCallback = (Action<CharacterActorGroup>)releaseLocalActorInstanceOverrideCallback;
					((CutsceneGroup)(group)).TryInstantiateLocalActor();
					if (node.touchable)
					{
						num = 11;
						break;
					}
					return;
				case 2:
					displayInteractableTrigger4 = displayInteractableTrigger2;
					if (node.slotIndices.Count <= 0)
					{
						goto IL_02c3;
					}
					displayInteractableTrigger2 = displayInteractableTrigger4;
					num = 14;
					break;
				case 7:
					displayInteractableTrigger3.slotIndex = slotIndex;
					return;
				case 14:
					{
						displayInteractableTrigger = displayInteractableTrigger2;
						num2 = node.slotIndices[0];
						goto IL_02dd;
					}
					IL_0280:
					obj3 = text;
					obj4 = obj;
					num = 9;
					break;
					IL_02dd:
					slotIndex = num2;
					displayInteractableTrigger3 = displayInteractableTrigger;
					num = 7;
					break;
					IL_02a7:
					releaseLocalActorInstanceOverrideCallback = obj5;
					characterActorGroup = characterActorGroup3;
					num = 4;
					break;
					IL_0164:
					num = 12;
					break;
					IL_02c3:
					displayInteractableTrigger2 = displayInteractableTrigger4;
					num = 1;
					break;
				}
			}
		}

		private void HandlePrefabActorGroup(PrefabActorGroup group, DisplayNode node)
		{
			node.pGroup.Add(group);
			group.AutoInactiveOnRelease = (byte)(1) != 0;
		}

		private unsafe void OnBeforePlayCutscene(DisplayNode node)
		{
			int num = 0;
			DisplayContext displayContext = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			int eventType = default;
			DisplaySlotContext displaySlotContext = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent4;
				int num2;
				switch (num)
				{
				case 4:
					displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
					if (displayContext != null)
					{
						num = 6;
						break;
					}
					return;
				default:
					if (YIUIComponent.EventDispatcher != null)
					{
						num = 1;
						break;
					}
					goto IL_00cd;
				case 5:
					eventDispatcherComponent4 = eventDispatcherComponent3;
					num2 = 8;
					goto IL_00f5;
				case 3:
					eventDispatcherComponent4 = eventDispatcherComponent3;
					num2 = 1;
					goto IL_00f5;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
					if (!((EDisplayAnimState)((int)node.animState)).IsShow())
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 5;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 3;
					}
					break;
				}
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new DisplayEvent((DisplayEventType)eventType, node.slotIndices.ToArray())));
					goto IL_00cd;
				case 6:
					{
						List<int>.Enumerator enumerator = node.slotIndices.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
									{
										int current = enumerator.Current;
										if (((DisplayContext)(displayContext)).GetSlotContext((current), out *(DisplaySlotContext*)((UIntPtr)(&displaySlotContext))))
										{
											num = 2;
											continue;
										}
										break;
									}
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									case 2:
										((DisplaySlotContext)(displaySlotContext)).AnimState = (EDisplayAnimState)((int)node.animState);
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
					IL_00cd:
					num = 4;
					break;
					IL_00f5:
					eventType = num2;
					eventDispatcherComponent = eventDispatcherComponent4;
					num = 2;
					break;
				}
			}
		}

		private unsafe void OnAfterPlayCutscene(DisplayNode node)
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			DisplayContext displayContext = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			int eventType = default;
			DisplaySlotContext displaySlotContext = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent2;
				int num2;
				switch (num)
				{
				case 6:
					eventDispatcherComponent2 = eventDispatcherComponent4;
					num2 = 9;
					goto IL_00fb;
				case 5:
					eventDispatcherComponent2 = eventDispatcherComponent4;
					num2 = 2;
					goto IL_00fb;
				case 2:
					displayContext = DisplayUtility.GetActiveContext((Scene)(((Node)(node)).ClientScene()));
					if (displayContext == null)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new DisplayEvent((DisplayEventType)eventType, node.slotIndices.ToArray())));
					goto IL_0051;
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent3 = YIUIComponent.EventDispatcher;
					if (!((EDisplayAnimState)((int)node.animState)).IsShow())
					{
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 6;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 5;
					}
					break;
				}
				default:
					if (YIUIComponent.EventDispatcher != null)
					{
						num = 0;
						break;
					}
					goto IL_0051;
				case 4:
					{
						List<int>.Enumerator enumerator = node.slotIndices.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									case 2:
										((DisplaySlotContext)(displaySlotContext)).AnimState = (EDisplayAnimState)(ExprUtility.Multiply((-1691519837), (0)));
										break;
									default:
									{
										int current = enumerator.Current;
										if (((DisplayContext)(displayContext)).GetSlotContext((current), out *(DisplaySlotContext*)((UIntPtr)(&displaySlotContext))))
										{
											num = 2;
											continue;
										}
										break;
									}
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
					IL_00fb:
					eventType = num2;
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 3;
					break;
					IL_0051:
					num = 2;
					break;
				}
			}
		}

		private void OnCutscenePlayEnd(DisplayNode node, Cutscene.StopMode stopMode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (stopMode == (Cutscene.StopMode)(1))
					{
						return;
					}
					break;
				case 1:
				{
					((DisplayNodeHandler)(this)).OnNodeFinish((DisplayNode)(node), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					FlowOutput output = node.output;
					Flow cachedFlow = node.cachedFlow;
					TraceRt.ViewEnter((395332820));
					((FlowOutput)(output)).Call((cachedFlow));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}

		public override void OnGraphStoped(DisplayNode node)
		{
			((DisplayNodeHandler)(this)).OnNodeFinish((DisplayNode)(node), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			DialogueUtil.UnpinCharacters((string)(DisplayNodeHandler.GetPinOwner((DisplayNode)(node))));
		}

		private static string GetPinOwner(DisplayNode node)
		{
			int num = 0;
			Graph graph = default;
			while (true)
			{
				switch (num)
				{
				default:
					graph = ((Node)(node)).graph;
					if (graph == null)
					{
						return null;
					}
					break;
				case 1:
					return ZString.Concat((string)("DisplayNode"), (string)(":"), (string)(graph.name), (string)(":"), (((Graph)(graph)).graphId));
				}
				num = 1;
			}
		}

		private unsafe static void PinContextCharacters(DisplayNode node, DisplayContext context)
		{
			int num = 1;
			string text = default;
			List<int> list = default;
			DisplaySlotContext current = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = DisplayNodeHandler.GetPinOwner((DisplayNode)(node));
					if (text == null || context == null)
					{
						return;
					}
					break;
				case 0:
				{
					VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						}
						Dictionary<int, DisplaySlotContext>.ValueCollection.Enumerator enumerator = ((DisplayContext)(context)).Slots.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d3:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (((DisplaySlotContext)(current)).CharacterID > 0)
										{
											num = 0;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										list.Add(((DisplaySlotContext)(current)).CharacterID);
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_008d;
									}
									goto IL_00d3;
									continue;
									end_IL_008d:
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
						DialogueUtil.PinCharacters((string)(text), (IEnumerable<int>)(list));
						return;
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
				num = 0;
			}
		}

		private void OnNodeFinish(DisplayNode node, bool graphStoped = false, bool reload = false)
		{
			<>c__DisplayClass23_0 obj = default;
						goto __obf_state_195_default;
			__obf_state_195_1:
				obj.clientScene = YIUIComponent.ClientScene;
				if (obj.clientScene != null)
				{
					goto __obf_state_195_3;
				}
				return;
			__obf_state_195_default:
				{
					obj = new <>c__DisplayClass23_0();
					obj.<>4__this = this;
					obj.node = node;
					obj.graphStoped = graphStoped;
					obj.reload = reload;
					DisplayNode displayNode = obj.node;
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Add((350911026), (-25121193))));
					((FlowNode)(displayNode)).prepared = (((byte)num2)) != 0;
					TraceRt.ViewExit();
					((DisplayNodeHandler)(this)).UnRegisterEvents((DisplayNode)(obj.node));
					if ((UnityEngine.Object)(((CutsceneNodeBase)(obj.node)).cutscene) != (UnityEngine.Object)(null))
					{
						goto __obf_state_195_2;
					}
					goto IL_0162;
				}
			__obf_state_195_3:
				DialogueUtil.SetCutscenePreExecutionAction((System.Action)(new System.Action(obj.<OnNodeFinish>b__0)));
				return;
			__obf_state_195_2:
				{
					((CutsceneNodeBase)(obj.node)).cutscene.KeepLastFrame = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((Cutscene)(((CutsceneNodeBase)(obj.node)).cutscene)).ClearOnStopEvent();
					((Cutscene)(((CutsceneNodeBase)(obj.node)).cutscene)).OnPreDisabled();
					goto IL_0162;
				}
			IL_0162:
				goto __obf_state_195_1;


		}

		private unsafe void ReleaseResources(DisplayNode node, Scene scene, bool graphStoped = false, bool reload = false)
		{
			int num = 1;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					num2 = 1;
					goto IL_0075;
				default:
					num = ((graphStoped | reload) ? 2 : 3);
					continue;
				case 4:
					flag = (byte)num3 != 0;
					if (node.slotIndices != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 = (node.autoInactive ? 1 : 0);
					goto IL_0075;
				case 0:
					{
						List<int>.Enumerator enumerator = node.slotIndices.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00c4:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0095;
										}
										num = 1;
										continue;
									}
									DisplayStationTemplateHelper.UnregisterActorFromSlot((enumerator.Current));
									goto IL_00c4;
									continue;
									end_IL_0095:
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
					IL_0075:
					num3 = num2;
					num = 4;
					continue;
				}
				break;
			}
			switch (0)
			{
			default:
			{
				DisplayNodeHandler.ClearStationSlotLights((DisplayNode)(node));
				List<DialogueActorGroup>.Enumerator enumerator2 = node.dGroup.GetEnumerator();
				try
				{
					DisplayInteractableTrigger displayInteractableTrigger = default;
					Transform transform2 = default;
					GameObject gameObject = default;
					BoxCollider boxCollider = default;
					while (true)
					{
						IL_016a:
						num = 6;
						while (true)
						{
							Transform transform;
							switch (num)
							{
							case 6:
								if (!enumerator2.MoveNext())
								{
									goto end_IL_0142;
								}
								num = 4;
								continue;
							case 5:
								displayInteractableTrigger = ((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).GetComponent<DisplayInteractableTrigger>();
								if ((UnityEngine.Object)(displayInteractableTrigger) != (UnityEngine.Object)(null))
								{
									num = 2;
									continue;
								}
								break;
							case 3:
								if (node.touchable)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								transform = DisplayNodeHandler.GetInteractTargetTransform((GameObject)(gameObject));
								boxCollider = ((GameObject)(((UnityEngine.Component)(transform)).gameObject)).GetComponent<BoxCollider>();
								if ((UnityEngine.Object)(boxCollider) != (UnityEngine.Object)(null))
								{
									transform2 = transform;
									num = 0;
									continue;
								}
								goto IL_026a;
							default:
								gameObject = ((CutsceneGroup)(enumerator2.Current)).actor;
								if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								transform = transform2;
								UnityEngine.Object.Destroy((UnityEngine.Object)(boxCollider));
								goto IL_026a;
							case 2:
								{
									UnityEngine.Object.Destroy((UnityEngine.Object)(displayInteractableTrigger));
									break;
								}
								IL_026a:
								transform2 = transform;
								num = 5;
								continue;
							}
							goto IL_016a;
							continue;
							end_IL_0142:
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
				switch (0)
				{
				default:
				{
					enumerator2 = node.dGroup.GetEnumerator();
					try
					{
						DialogueActorGroup current = default;
						GameObject gameObject2 = default;
						Transform transform3 = default;
						MagClothHandler magClothHandler = default;
						while (true)
						{
							IL_0367:
							num = 6;
							while (true)
							{
								switch (num)
								{
								case 0:
									DialogueUtil.ReturnObjectToPool((current.CharacterID), (GameObject)(gameObject2), ((flag ? ((byte)1) : ((byte)0))) != 0);
									if ((UnityEngine.Object)(DialogueUtil.GetStoryObjectCache((current.CharacterID))) == (UnityEngine.Object)(gameObject2))
									{
										num = 7;
										continue;
									}
									goto IL_0410;
								case 6:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_02da;
									}
									num = 3;
									continue;
								case 4:
									transform3 = DialogueManager.Actors;
									if ((UnityEngine.Object)(transform3) != (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									goto IL_0410;
								case 5:
									break;
								default:
									current = enumerator2.Current;
									gameObject2 = ((CutsceneGroup)(current)).actor;
									if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									goto IL_0410;
								case 7:
									((GameObject)(gameObject2)).FakeActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
									if (((GameObject)(gameObject2)).TryGetComponent(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
									{
										num = 2;
										continue;
									}
									goto IL_037f;
								case 2:
									((MagClothHandler)(magClothHandler)).ResetSessionState();
									goto IL_037f;
								case 1:
									{
										((Transform)(((GameObject)(gameObject2)).transform)).SetParent((Transform)(transform3));
										goto IL_0410;
									}
									IL_037f:
									num = 4;
									continue;
									IL_0410:
									num = 5;
									continue;
								}
								((DialogueActorGroup)(current)).ClearActor();
								goto IL_0367;
								continue;
								end_IL_02da:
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
					num = 10;
					int num4 = default;
					CharacterActorGroup characterActorGroup = default;
					DisplayInteractableTrigger displayInteractableTrigger2 = default;
					Transform transform5 = default;
					GameObject gameObject4 = default;
					BoxCollider boxCollider2 = default;
					GameObject gameObject3 = default;
					DisplayContext displayContext = default;
					DisplaySlotContext displaySlotContext = default;
					while (true)
					{
						Transform transform4;
						switch (num)
						{
						case 4:
							num = ((num4 >= 0) ? 5 : 7);
							break;
						default:
							node.dGroup.Clear();
							num4 = ExprUtility.Subtract((node.cGroup.Count), (1));
							goto IL_06b4;
						case 9:
							characterActorGroup.ReleaseLocalActorInstanceOverrideCallback = null;
							goto IL_05a9;
						case 3:
							UnityEngine.Object.Destroy((UnityEngine.Object)(displayInteractableTrigger2));
							goto IL_04d8;
						case 11:
							displayInteractableTrigger2 = ((GameObject)(((UnityEngine.Component)(transform5)).gameObject)).GetComponent<DisplayInteractableTrigger>();
							if ((UnityEngine.Object)(displayInteractableTrigger2) != (UnityEngine.Object)(null))
							{
								num = 3;
								break;
							}
							goto IL_04d8;
						case 12:
							transform4 = DisplayNodeHandler.GetInteractTargetTransform((GameObject)(gameObject4));
							boxCollider2 = ((GameObject)(((UnityEngine.Component)(transform4)).gameObject)).GetComponent<BoxCollider>();
							if ((UnityEngine.Object)(boxCollider2) != (UnityEngine.Object)(null))
							{
								transform5 = transform4;
								num = 0;
								break;
							}
							goto IL_070f;
						case 1:
							gameObject4 = ((CutsceneGroup)(characterActorGroup)).actor;
							if ((UnityEngine.Object)(gameObject4) != (UnityEngine.Object)(null))
							{
								num = 12;
								break;
							}
							goto IL_04d8;
						case 6:
							((CutsceneGroup)(characterActorGroup)).ReleaseLocalActorInstance();
							num4 = ExprUtility.Subtract((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_06b4;
						case 2:
							gameObject3 = ((CutsceneGroup)(characterActorGroup)).actor;
							if ((UnityEngine.Object)(gameObject3) != (UnityEngine.Object)(null))
							{
								num = 8;
								break;
							}
							goto IL_05c1;
						case 5:
							characterActorGroup = node.cGroup[num4];
							characterActorGroup.AutoInactiveOnRelease = flag;
							if (node.touchable)
							{
								num = 1;
								break;
							}
							goto IL_04d8;
						case 0:
							transform4 = transform5;
							UnityEngine.Object.Destroy((UnityEngine.Object)(boxCollider2));
							goto IL_070f;
						case 8:
							((Transform)(((GameObject)(gameObject3)).transform)).localScale = (Vector3.one);
							goto IL_05c1;
						case 7:
							{
								node.cGroup.Clear();
								List<PrefabActorGroup>.Enumerator enumerator3 = node.pGroup.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0789:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!enumerator3.MoveNext())
												{
													goto end_IL_073e;
												}
												num = 1;
												continue;
											}
											PrefabActorGroup current2 = enumerator3.Current;
											current2.AutoInactiveOnRelease = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											((CutsceneGroup)(current2)).ReleaseLocalActorInstance();
											goto IL_0789;
											continue;
											end_IL_073e:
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
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										node.pGroup.Clear();
										if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
										{
											num = 0;
											break;
										}
										goto IL_0931;
									case 2:
										if (node.slotIndices != null)
										{
											num = 3;
											break;
										}
										goto IL_093a;
									case 0:
										displayContext = DisplayUtility.GetActiveContext((Scene)(scene));
										if (displayContext != null)
										{
											num = 2;
											break;
										}
										goto IL_093a;
									case 3:
										{
											List<int>.Enumerator enumerator = node.slotIndices.GetEnumerator();
											try
											{
												while (true)
												{
													IL_08c5:
													num = 2;
													while (true)
													{
														switch (num)
														{
														default:
														{
															int current3 = enumerator.Current;
															if (((DisplayContext)(displayContext)).GetSlotContext((current3), out *(DisplaySlotContext*)((UIntPtr)(&displaySlotContext))))
															{
																num = 0;
																continue;
															}
															break;
														}
														case 0:
															((DisplaySlotContext)(displaySlotContext)).Cutscene = (Cutscene)(null);
															break;
														case 2:
															if (enumerator.MoveNext())
															{
																num = 1;
																continue;
															}
															goto end_IL_0872;
														}
														goto IL_08c5;
														continue;
														end_IL_0872:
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
											goto IL_093a;
										}
										IL_090f:
										while (true)
										{
											switch (num)
											{
											case 0:
												LobbyAvatarCameraGuideHold.UnregisterSlotCutscene((Cutscene)(((CutsceneNodeBase)(node)).cutscene));
												DialogueManager.DestroyCutscene((Cutscene)(((CutsceneNodeBase)(node)).cutscene));
												goto IL_0928;
											case 1:
												if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
												{
													num = 0;
													continue;
												}
												goto IL_0928;
											case 3:
												{
													((CutsceneNodeBase)(node)).cutscene = (Cutscene)(null);
													return;
												}
												IL_0928:
												num = 3;
												continue;
											}
											break;
										}
										((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).ClearOnStopEvent();
										((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).OnSampleEnded();
										((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Stop((Cutscene.StopMode)(2));
										goto IL_0931;
										IL_0931:
										num = 1;
										goto IL_090f;
										IL_093a:
										num = 2;
										goto IL_090f;
									}
								}
							}
							IL_04d8:
							if (flag)
							{
								num = 2;
								break;
							}
							goto IL_05a9;
							IL_05c1:
							num = 9;
							break;
							IL_05a9:
							num = 6;
							break;
							IL_070f:
							transform5 = transform4;
							num = 11;
							break;
							IL_06b4:
							num = 4;
							break;
						}
					}
				}
				}
			}
			}
		}

		private static Transform GetInteractTargetTransform(GameObject actor)
		{
			int num = 0;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Transform)(transform)).childCount <= 0)
					{
						return transform;
					}
					num = 1;
					continue;
				case 1:
					return ((Transform)(transform)).GetChild((0));
				}
				transform = ((GameObject)(actor)).transform;
				Transform transform2 = ((Transform)(transform)).Find((string)("Root/Bip01_Pelvis"));
				if (!(UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return transform2;
			}
		}

		private void RecycleCharacterActorGroupActor(CharacterActorGroup cGroup)
		{
			GameObject gameObject = default;
			Cutscene cutscene = default;
						goto __obf_state_196_default;
			__obf_state_196_0:
				((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
				goto IL_00cd;
			__obf_state_196_3:
				gameObject = ((CutsceneGroup)(cGroup)).actor;
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_196_0;
				}
				goto IL_00cd;
			__obf_state_196_1:
				((Cutscene)(cutscene)).ReleaseRuntimeActorCache((cGroup.CharacterID), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (cGroup.SharedCharacterIndex));
				return;
			__obf_state_196_default:
				{
					cutscene = ((CutsceneGroup)(cGroup)).root as Cutscene;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						goto __obf_state_196_3;
					}
					return;
				}
			IL_00cd:
				goto __obf_state_196_1;


		}

		private void RegisterEvents(DisplayNode node)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(node.OnReload)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<DisplayReleaseSlotCutsceneEvent>)(new Action<DisplayReleaseSlotCutsceneEvent>(node.OnReleaseSlotCutscene)), (((byte)(0))) != 0);
					return;
				}
				if (YIUIComponent.EventDispatcher != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void UnRegisterEvents(DisplayNode node)
		{
			if (node != null)
			{
				switch (0)
				{
				}
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(node.OnReload)));
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<DisplayReleaseSlotCutsceneEvent>)(new Action<DisplayReleaseSlotCutsceneEvent>(node.OnReleaseSlotCutscene)));
			}
		}

		public void OnReload(DisplayNode node, DisplayEvent evt)
		{
			((DisplayNodeHandler)(this)).OnNodeFinish((DisplayNode)(node), (((byte)(0))) != 0, (((byte)(1))) != 0);
			((ETTask)(((AExecTriggerNodeHandler<DisplayNode>)(this)).Process((node.cachedFlow), (DisplayNode)(node)))).Coroutine();
		}

		public void OnReleaseSlotCutscene(DisplayNode node, DisplayReleaseSlotCutsceneEvent evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogWarning((string)(ZString.Format((string)("[Display] 节点同时承载多个槽位，无法单独释放槽位 {0} 的 cutscene"), (evt.SlotIndex))));
					return;
				case 3:
					if (node.slotIndices.Contains(evt.SlotIndex))
					{
						num = 5;
						break;
					}
					return;
				case 5:
					num = ((node.slotIndices.Count <= ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 0);
					break;
				default:
					if (!(UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					if (node.slotIndices == null)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					((DisplayNodeHandler)(this)).OnNodeFinish((DisplayNode)(node), (((byte)(1))) != 0, (((byte)(0))) != 0);
					return;
				}
			}
		}
	}
}
