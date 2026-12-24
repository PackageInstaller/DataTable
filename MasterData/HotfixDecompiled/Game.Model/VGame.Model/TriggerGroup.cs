namespace VGame.Model
{
	public class TriggerGroup : Entity, IAwake<TriggerGroupInfo>, IDestroy
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <FinishWithReport>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TriggerGroup <>4__this;

			private Story <currentStory>5__2;

			private long <storyInstanceId>5__3;

			private StoryFinishInfo <finishInfo>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TriggerGroup triggerGroup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 6);
					Action<StoryFinishInfo> action2 = default;
					ETTask eTTask = default;
					Func<StoryFinishInfo, ETTask> func = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							break;
						case 1:
							if (((Entity)(<currentStory>5__2)).IsDisposed)
							{
								break;
							}
							num2 = 3;
							continue;
						case 10:
							if (((Story)(<currentStory>5__2)).IsDisposing)
							{
								break;
							}
							num2 = 12;
							continue;
						case 9:
							action2(<finishInfo>5__4);
							break;
						case 12:
							if (((Entity)(<currentStory>5__2)).InstanceId == <storyInstanceId>5__3)
							{
								num2 = 11;
								continue;
							}
							break;
						default:
							<currentStory>5__2 = ((TriggerGroup)(triggerGroup)).story;
							if (<currentStory>5__2 == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0166;
						case 4:
							<storyInstanceId>5__3 = ((Entity)(<currentStory>5__2)).InstanceId;
							func = ((Story)(<currentStory>5__2)).OnStoryFinishReport;
							<finishInfo>5__4 = ((Story)(<currentStory>5__2)).StoryFinishInfo;
							if (func != null)
							{
								num2 = 5;
								continue;
							}
							break;
						case 11:
							if (((TriggerGroup)(triggerGroup)).story == <currentStory>5__2)
							{
								num2 = 7;
								continue;
							}
							break;
						case 5:
							eTTask = ((ETTask)(func(<finishInfo>5__4))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0166;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							((ETTask)(eTTask)).GetResult();
							if (!((Entity)(<currentStory>5__2)).IsDisposed)
							{
								num2 = 10;
								continue;
							}
							break;
						case 7:
						{
							((TriggerGroup)(triggerGroup)).DispatchGraphFinish((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							Action<StoryFinishInfo> action = ((Story)(<currentStory>5__2)).OnStoryFinish;
							if (action == null)
							{
								action2 = action;
								num2 = 8;
							}
							else
							{
								action2 = action;
								num2 = 9;
							}
							continue;
						}
						case 3:
							{
								if (!((Story)(<currentStory>5__2)).IsDisposing)
								{
									num2 = 4;
									continue;
								}
								break;
							}
							IL_0166:
							num2 = 13;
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
					<currentStory>5__2 = null;
					<finishInfo>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<currentStory>5__2 = null;
				<finishInfo>5__4 = null;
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
		private struct <Prepare>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TriggerGroup <>4__this;

			private bool <success>5__2;

			private PooledObject<List<ETTask<bool>>> <__tasks>5__3;

			private List<ETTask<bool>> <tasks>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TriggerGroup triggerGroup = <>4__this;
				bool flag;
				try
				{
					if (num == 0)
					{
						goto IL_0118;
					}
					int num2 = 4;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto end_IL_0037;
						case 1:
							<success>5__2 = (byte)(1) != 0;
							<__tasks>5__3 = ListPool<ETTask<bool>>.Get(out <tasks>5__4);
							break;
						case 2:
							num2 = ((((TriggerGroup)(triggerGroup)).TriggerGraphs == null) ? 0 : 1);
							continue;
						case 3:
							if (((TriggerGroup)(triggerGroup)).GroupInfo.type == TriggerGroupType.Parallel)
							{
								num2 = 2;
								continue;
							}
							num2 = 6;
							goto IL_048f;
						default:
							{
								if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num2 = 3;
									continue;
								}
								num2 = 2;
								goto IL_048f;
							}
							IL_048f:
							while (true)
							{
								switch (num2)
								{
								case 1:
								{
									TriggerGraph triggerGraph = ((TriggerGroup)(triggerGroup)).GroupInfo.graphs[0];
									Story story = ((TriggerGroup)(triggerGroup)).story;
									BlackboardSource localBlackboard = ((Story)(((TriggerGroup)(triggerGroup)).story)).StoryInfo.localBlackboard;
									int num3 = 0;
									int num4 = 0;
									TraceRt.ViewEnter((140954852));
									ETTask<bool> eTTask2 = ((Graph)(triggerGraph)).PrepareGraph((IUniAgent)(story), (IBlackboard)(localBlackboard), (Graph.UpdateMode)(num3), (((byte)num4)) != 0);
									TraceRt.ViewExit();
									eTTask = ((ETTask<bool>)(eTTask2)).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 5;
										continue;
									}
									goto IL_0648;
								}
								default:
									if (((TriggerGroup)(triggerGroup)).GroupInfo.graphs != null)
									{
										num2 = 0;
										continue;
									}
									goto IL_0654;
								case 5:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 0:
									if (((TriggerGroup)(triggerGroup)).GroupInfo.graphs.Count > ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 1;
										continue;
									}
									goto IL_0654;
								case 2:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0648;
								case 3:
									flag = ((ETTask<bool>)(eTTask)).GetResult();
									break;
								case 4:
									{
										flag = (byte)(0) != 0;
										break;
									}
									IL_0648:
									num2 = 3;
									continue;
									IL_0654:
									num2 = 4;
									continue;
								}
								break;
							}
							goto end_IL_0037;
						}
						goto IL_0118;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0118:
					try
					{
						if (num != 0)
						{
							switch (0)
							{
							}
							List<TriggerGraph>.Enumerator enumerator = ((TriggerGroup)(triggerGroup)).TriggerGraphs.GetEnumerator();
							try
							{
								while (true)
								{
									IL_016d:
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 0:
											if (enumerator.MoveNext())
											{
												num2 = 1;
												continue;
											}
											goto end_IL_015c;
										}
										TriggerGraph current = enumerator.Current;
										Story story2 = ((TriggerGroup)(triggerGroup)).story;
										BlackboardSource localBlackboard2 = ((Story)(((TriggerGroup)(triggerGroup)).story)).StoryInfo.localBlackboard;
										int num5 = 0;
										int num6 = 0;
										TraceRt.ViewEnter((48923875));
										ETTask<bool> eTTask3 = ((Graph)(current)).PrepareGraph((IUniAgent)(story2), (IBlackboard)(localBlackboard2), (Graph.UpdateMode)(num5), (((byte)num6)) != 0);
										TraceRt.ViewExit();
										ETTask<bool> item = eTTask3;
										<tasks>5__4.Add(item);
										goto IL_016d;
										continue;
										end_IL_015c:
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
									case 1:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
							num2 = 2;
						}
						else
						{
							num2 = 3;
						}
						ETTask eTTask4 = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask4 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02e4;
							default:
								eTTask4 = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask<bool>>)(<tasks>5__4)))).GetAwaiter();
								if (!((ETTask)(eTTask4)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_02e4;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask4;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask4)), ref this);
								return;
							case 0:
								{
									((ETTask)(eTTask4)).GetResult();
									List<ETTask<bool>>.Enumerator enumerator2 = <tasks>5__4.GetEnumerator();
									try
									{
										while (true)
										{
											IL_036f:
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												default:
													if (!((ETTask<bool>)(enumerator2.Current)).GetResult())
													{
														num2 = 0;
														continue;
													}
													break;
												case 0:
													<success>5__2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
													break;
												case 1:
													if (enumerator2.MoveNext())
													{
														num2 = 2;
														continue;
													}
													goto end_IL_0345;
												}
												goto IL_036f;
												continue;
												end_IL_0345:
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
												if (num < ExprUtility.Multiply((-1691519837), (0)))
												{
													goto IL_03f5;
												}
												break;
											case 1:
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_03f5:
											num2 = 1;
										}
									}
									flag = 0 switch
									{
										_ => <success>5__2, 
									};
									break;
								}
								IL_02e4:
								num2 = 0;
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
								((IDisposable)<__tasks>5__3/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					end_IL_002b:;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private TriggerGraph m_sequenceRuningGraph;

		public Story story => ((Entity)(this)).GetParent<Story>();

		public TriggerGroupInfo GroupInfo { get; set; }

		public List<TriggerGraph> TriggerGraphs { get; } = new List<TriggerGraph>();

		public TriggerGraph GetTriggerGraph(int triggerId)
		{
						goto __obf_state_1214_default;
			__obf_state_1214_0:
				{
					TriggerGraph triggerGraph = ((TriggerGroupInfo)(((TriggerGroup)(this)).GroupInfo)).GetTriggerGraph((triggerId));
					if (triggerGraph != null)
					{
						return triggerGraph;
					}
					return null;
				}
			__obf_state_1214_default:
				if (((TriggerGroup)(this)).GroupInfo == null)
				{
					return null;
				}
				goto __obf_state_1214_0;


		}

		public void Init()
		{
			int num = 2;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			List<TriggerGraph> graphs = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num3 = num4;
					num5 = 0;
					goto IL_0047;
				case 4:
					if (num5 >= num3)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
				{
					TriggerGraph item = graphs[num5];
					((TriggerGroup)(this)).TriggerGraphs.Add(item);
					num5 += 1;
					goto IL_0047;
				}
				default:
					graphs = ((TriggerGroup)(this)).GroupInfo.graphs;
					if (graphs == null)
					{
						num = 1;
						continue;
					}
					num2 = graphs.Count;
					break;
				case 1:
					{
						num2 = 0;
						break;
					}
					IL_0047:
					num = 4;
					continue;
				}
				num4 = num2;
				num = 0;
			}
		}

		public void Run()
		{
			while (true)
			{
				switch (num)
				{
				default:
					if (((TriggerGroup)(this)).GroupInfo.type == TriggerGroupType.Parallel)
					{
						break;
					}
					num = 1;
										goto __obf_state_1215_0;
					__obf_state_1215_default:
						if (((TriggerGroup)(this)).GroupInfo.graphs != null)
						{
							goto __obf_state_1215_0;
						}
						return;
					__obf_state_1215_0:
						if (((TriggerGroup)(this)).GroupInfo.graphs.Count > ExprUtility.Multiply((-1691519837), (0)))
						{
							goto __obf_state_1215_2;
						}
						return;
					__obf_state_1215_2:
						((TriggerGroup)(this)).RunSequenceTrigger((TriggerGraph)(((TriggerGroup)(this)).GroupInfo.graphs[0]));
						return;


				case 1:
				{
					List<TriggerGraph>.Enumerator enumerator = ((TriggerGroup)(this)).TriggerGraphs.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								break;
							}
							TriggerGraph current = enumerator.Current;
							Story story = ((TriggerGroup)(this)).story;
							BlackboardSource localBlackboard = ((Story)(((TriggerGroup)(this)).story)).StoryInfo.localBlackboard;
							int num2 = 0;
							int num3 = 0;
							TraceRt.ViewEnter((471612655));
							((Graph)(current)).StartGraph((IUniAgent)(story), (IBlackboard)(localBlackboard), (Graph.UpdateMode)(num2), (Action<bool>)(null), (ETCancellationToken)(null), (((byte)num3)) != 0);
							TraceRt.ViewExit();
							((TriggerGroup)(this)).DispatchGraphStart();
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
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__13))]
		public unsafe ETTask<bool> Prepare()
		{
			<Prepare>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(TriggerGroup.<Prepare>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RunSequenceTrigger(TriggerGraph graph)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					m_sequenceRuningGraph = graph;
					if (m_sequenceRuningGraph != null)
					{
						break;
					}
					return;
				case 1:
				{
					TriggerGraph sequenceRuningGraph = m_sequenceRuningGraph;
					Story story = ((TriggerGroup)(this)).story;
					BlackboardSource localBlackboard = ((Story)(((TriggerGroup)(this)).story)).StoryInfo.localBlackboard;
					int num2 = 0;
					Action<bool> action = OnTriggerExec;
					int num3 = 0;
					TraceRt.ViewEnter((0x764B94AF ^ 1658744707));
					((Graph)(sequenceRuningGraph)).StartGraph((IUniAgent)(story), (IBlackboard)(localBlackboard), (Graph.UpdateMode)(num2), (Action<bool>)(action), (ETCancellationToken)(null), (((byte)num3)) != 0);
					TraceRt.ViewExit();
					((TriggerGroup)(this)).DispatchGraphStart();
					return;
				}
				}
				num = 1;
			}
		}

		private void OnTriggerExec(bool success)
		{
			int num = 9;
			Action<StoryFinishInfo> action = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					((TriggerGroup)(this)).DispatchGraphFinish(((success ? ((byte)1) : ((byte)0))) != 0);
					Action<StoryFinishInfo> action2 = ((Story)(((TriggerGroup)(this)).story)).OnStoryFinish;
					if (action2 == null)
					{
						action = action2;
						num = 10;
					}
					else
					{
						action = action2;
						num = 8;
					}
					break;
				}
				case 2:
					if (num2 == ((TriggerGroup)(this)).GroupInfo.graphs.Count - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 5;
						break;
					}
					return;
				case 6:
					if (((Entity)(((TriggerGroup)(this)).story)).IsDisposed)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					num2 = ((TriggerGroup)(this)).GroupInfo.graphs.IndexOf(m_sequenceRuningGraph);
					if (num2 != -1)
					{
						num = 1;
						break;
					}
					goto IL_0253;
				case 10:
					return;
				default:
					if (((TriggerGroup)(this)).story == null)
					{
						return;
					}
					num = 6;
					break;
				case 7:
					((TriggerGroup)(this)).RunSequenceTrigger((TriggerGraph)(((TriggerGroup)(this)).GroupInfo.graphs[ExprUtility.Add((num2), (1))]));
					return;
				case 3:
					if (((Story)(((TriggerGroup)(this)).story)).IsDisposing || !success)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					if (num2 < ((TriggerGroup)(this)).GroupInfo.graphs.Count - (1))
					{
						num = 7;
						break;
					}
					goto IL_0253;
				case 5:
					((Story)(((TriggerGroup)(this)).story)).OssReportData.DelayTime = Mathf.CeilToInt((Time.realtimeSinceStartup - ((Story)(((TriggerGroup)(this)).story)).StartTime));
					num = ((((Story)(((TriggerGroup)(this)).story)).OnStoryFinishReport != null) ? 11 : 0);
					break;
				case 8:
					action(((Story)(((TriggerGroup)(this)).story)).StoryFinishInfo);
					return;
				case 11:
					{
						((ETTask)(((TriggerGroup)(this)).FinishWithReport())).Coroutine();
						return;
					}
					IL_0253:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<FinishWithReport>d__16))]
		private unsafe ETTask FinishWithReport()
		{
			<FinishWithReport>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TriggerGroup.<FinishWithReport>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void DispatchGraphStart()
		{
			int num = 2;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				default:
					scene = ((Entity)(this)).DomainScene();
					if (((TriggerGroup)(this)).story == null)
					{
						num = 1;
					}
					else
					{
						num = ((scene == null) ? 0 : 3);
					}
					break;
				case 1:
					Log.LogWarning((string)("DispatchGraphStart: story is null"));
					return;
				case 0:
					Log.LogWarning((string)("DispatchGraphStart: domainScene is null"));
					return;
				case 3:
				{
					Evt_OnStoryGraphStart evt_OnStoryGraphStart = new Evt_OnStoryGraphStart
					{
						StoryID = ((Story)(((TriggerGroup)(this)).story)).StoryId,
						SystemType = ((Story)(((TriggerGroup)(this)).story)).SystemType
					};
					((EventDispatcherComponent)(((Entity)(scene)).GetComponent<EventDispatcherComponent>())).FireEvent((evt_OnStoryGraphStart));
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene2 = scene;
					TraceRt.ViewEnter((473071973));
					((EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_OnStoryGraphStart));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		private void DispatchGraphFinish(bool success)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((TriggerGroup)(this)).story != null) ? 1 : 0);
					break;
				case 0:
					Log.LogWarning((string)("DispatchGraphFinish: story is null"));
					return;
				case 1:
				{
					Scene scene = ((Entity)(this)).DomainScene();
					Evt_OnStoryGraphFinished evt_OnStoryGraphFinished = new Evt_OnStoryGraphFinished
					{
						Success = success,
						StoryID = ((Story)(((TriggerGroup)(this)).story)).StoryId,
						SystemType = ((Story)(((TriggerGroup)(this)).story)).SystemType,
						OssReportData = ((Story)(((TriggerGroup)(this)).story)).OssReportData,
						IsReviewing = ((Story)(((TriggerGroup)(this)).story)).IsReviewing,
						IsGMPlayback = ((Story)(((TriggerGroup)(this)).story)).IsGMPlayback
					};
					((EventDispatcherComponent)(((Entity)(scene)).GetComponent<EventDispatcherComponent>())).FireEvent((evt_OnStoryGraphFinished));
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					TraceRt.ViewEnter((ExprUtility.Multiply((-1045398739), (-763676353))));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_OnStoryGraphFinished));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}
	}
}
