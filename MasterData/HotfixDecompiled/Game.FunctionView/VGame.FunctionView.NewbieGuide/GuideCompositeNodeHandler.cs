namespace VGame.FunctionView.NewbieGuide
{
	public class GuideCompositeNodeHandler : AGuideFlowNodeHandler<GuideCompositeNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideCompositeNode node;

			public Flow flow;

			public GuideCompositeNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideCompositeNodeHandler guideCompositeNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 19 : 11);
					NewbieGuideStyleData newbieGuideStyleData3 = default;
					NewbieGuideStyleData newbieGuideStyleData2 = default;
					FlowOutput flowOutput4 = default;
					object obj12 = default;
					int num22 = default;
					int num24 = default;
					int num26 = default;
					List<GuideCompositePresent> list = default;
					int num9 = default;
					int num7 = default;
					int num5 = default;
					object obj5 = default;
					object obj3 = default;
					int num11 = default;
					int checkpointStepId = default;
					bool flag = default;
					BinderConnection binderConnection2 = default;
					ETTask eTTask = default;
					object obj9 = default;
					int num20 = default;
					int num19 = default;
					NewbieGuideComponent newbieGuideComponent2 = default;
					NewbieGuideStyleData newbieGuideStyleData7 = default;
					object obj6 = default;
					int num16 = default;
					int num15 = default;
					int num14 = default;
					int num13 = default;
					List<GuideHole> list2 = default;
					FlowOutput flowOutput3 = default;
					BinderConnection binderConnection3 = default;
					NewbieGuideStyleData newbieGuideStyleData5 = default;
					NewbieGuideStyleData newbieGuideStyleData6 = default;
					object obj8 = default;
					int num12 = default;
					FlowOutput flowOutput = default;
					object obj2 = default;
					while (true)
					{
						NewbieGuideStyleData newbieGuideStyleData8;
						NewbieGuideStyleData newbieGuideStyleData9;
						object obj10;
						int num3;
						object obj4;
						int num4;
						int num6;
						int num8;
						int num10;
						object obj;
						object obj13;
						int num27;
						int num28;
						int num29;
						object obj7;
						switch (num2)
						{
						case 12:
							newbieGuideStyleData8 = newbieGuideStyleData3;
							newbieGuideStyleData9 = newbieGuideStyleData2;
							obj10 = null;
							goto IL_06b7;
						case 26:
						{
							newbieGuideStyleData8 = newbieGuideStyleData3;
							newbieGuideStyleData9 = newbieGuideStyleData2;
							FlowOutput flowOutput6 = flowOutput4;
							TraceRt.ViewEnter((304646564));
							obj10 = ((Port)(flowOutput6)).GetFirstOutputConnection();
							TraceRt.ViewExit();
							goto IL_06b7;
						}
						default:
							node.cachedFlow = flow;
							((GuideCompositeNodeHandler)(guideCompositeNodeHandler)).RegisterEvent((GuideCompositeNode)(node));
							if (!(((Node)(node)).graph is GuideGraph guideGraph))
							{
								num2 = 3;
								continue;
							}
							num3 = guideGraph.GuideId;
							goto IL_05f9;
						case 22:
						{
							object obj11 = obj12;
							int num21 = num22;
							int num23 = num24;
							int num25 = num26;
							List<GuideCompositePresent> presents = node.Presents;
							if (presents == null)
							{
								list = presents;
								num9 = num25;
								num7 = num23;
								num5 = num21;
								obj5 = obj11;
								num2 = 16;
							}
							else
							{
								list = presents;
								num9 = num25;
								num7 = num23;
								num5 = num21;
								obj5 = obj11;
								num2 = 14;
							}
							continue;
						}
						case 18:
						{
							bool flag2 = GuideCompositeNodeHandler.KeepsPanel((Node)(obj3));
							bool seamlessEnterPending = guideCompositeNodeHandler._seamlessEnterPending;
							guideCompositeNodeHandler._seamlessEnterPending = (byte)(0) != 0;
							NewbieGuideStyleData newbieGuideStyleData = new NewbieGuideStyleData
							{
								GuideID = num11,
								StepID = checkpointStepId,
								Holes = node.Holes,
								Items = node.Presents,
								CompleteMode = node.CompleteMode,
								ClickDescPosition = node.ClickDescPosition,
								MaskSoftness = node.MaskSoftness,
								DelayMs = node.DelayMs,
								CompleteEventKey = node.CompleteEventKey,
								CompleteEventPanelPath = node.CompleteEventPanelPath,
								CompleteEventPath = node.CompleteEventPath,
								CompleteEventBindName = node.CompleteEventBindName,
								CompleteEventPreInvoke = node.CompleteEventPreInvoke,
								SeamlessNextOnSuccess = ((byte)ExprUtility.And((node.SeamlessNextOnSuccess ? 1 : 0), (flag ? 1 : 0)) != 0),
								SeamlessNextOnFailure = (node.SeamlessNextOnSuccess & flag2),
								EnterSeamlessly = seamlessEnterPending
							};
							FlowOutput failureOutput2 = node.failureOutput;
							if (failureOutput2 == null)
							{
								flowOutput4 = failureOutput2;
								newbieGuideStyleData2 = newbieGuideStyleData;
								newbieGuideStyleData3 = newbieGuideStyleData;
								num2 = 12;
							}
							else
							{
								flowOutput4 = failureOutput2;
								newbieGuideStyleData2 = newbieGuideStyleData;
								newbieGuideStyleData3 = newbieGuideStyleData;
								num2 = 26;
							}
							continue;
						}
						case 14:
							obj4 = obj5;
							num4 = num5;
							num6 = num7;
							num8 = num9;
							num10 = list.Count;
							goto IL_0731;
						case 5:
							obj = ((Connection)(binderConnection2)).targetNode;
							goto IL_0685;
						case 3:
							num3 = 0;
							goto IL_05f9;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_043e;
						case 1:
							num2 = 13;
							continue;
						case 20:
							obj13 = obj9;
							num27 = num20;
							num28 = num19;
							num29 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_06f1;
						case 24:
							((NewbieGuideComponent)(newbieGuideComponent2)).SetCurrentGuideStyleData((NewbieGuideStyleData)(newbieGuideStyleData7));
							goto case 1;
						case 9:
						{
							Log.Info((string)(ZString.Format((string)(obj6), (num16), (num15), (num14), (num13), (EGuideCompleteMode)((int)node.CompleteMode))));
							GuideNodeLayerBlock.BeginWaitPanel((string)("NewbieGuideStylePanel"), (string)("组合引导"));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_UI_NewbieGuideOpenComposite evt_UI_NewbieGuideOpenComposite = new Evt_UI_NewbieGuideOpenComposite
							{
								Data = newbieGuideStyleData7
							};
							TraceRt.ViewEnter((518899393));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_UI_NewbieGuideOpenComposite));
							TraceRt.ViewExit();
							ETTask eTTask3 = eTTask2;
							GuideNodeLayerBlock.ReleaseWhenEventDone((string)("NewbieGuideStylePanel"), (ETTask)(eTTask3), (string)("组合引导"));
							guideCompositeNodeHandler._panelOpened = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							NewbieGuideComponent newbieGuideComponent = ((Node)(node)).GraphAgent<NewbieGuideComponent>();
							if (newbieGuideComponent == null)
							{
								newbieGuideComponent2 = newbieGuideComponent;
								num2 = 1;
							}
							else
							{
								newbieGuideComponent2 = newbieGuideComponent;
								num2 = 24;
							}
							continue;
						}
						case 6:
							obj13 = obj9;
							num27 = num20;
							num28 = num19;
							num29 = list2.Count;
							goto IL_06f1;
						case 4:
							obj = null;
							goto IL_0685;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							obj7 = null;
							goto IL_063f;
						case 27:
							obj7 = null;
							goto IL_063f;
						case 16:
							obj4 = obj5;
							num4 = num5;
							num6 = num7;
							num8 = num9;
							num10 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0731;
						case 0:
						{
							FlowOutput flowOutput5 = flowOutput3;
							TraceRt.ViewEnter((380991405));
							BinderConnection binderConnection4 = ((Port)(flowOutput5)).GetFirstOutputConnection();
							TraceRt.ViewExit();
							if (binderConnection4 == null)
							{
								binderConnection3 = binderConnection4;
								num2 = 2;
							}
							else
							{
								binderConnection3 = binderConnection4;
								num2 = 8;
							}
							continue;
						}
						case 7:
						{
							NewbieGuideStyleData newbieGuideStyleData4 = newbieGuideStyleData5;
							newbieGuideStyleData6.FailurePinConnected = obj8 != null;
							newbieGuideStyleData7 = newbieGuideStyleData4;
							int num17 = num11;
							int num18 = checkpointStepId;
							List<GuideHole> holes = node.Holes;
							if (holes == null)
							{
								list2 = holes;
								num19 = num18;
								num20 = num17;
								obj9 = "[新手引导] 组合引导节点：请求展现 NewbieGuideStylePanel (GuideID{0} StepID{1} 挖孔{2} 表现{3} 完成方式{4})";
								num2 = 20;
							}
							else
							{
								list2 = holes;
								num19 = num18;
								num20 = num17;
								obj9 = "[新手引导] 组合引导节点：请求展现 NewbieGuideStylePanel (GuideID{0} StepID{1} 挖孔{2} 表现{3} 完成方式{4})";
								num2 = 6;
							}
							continue;
						}
						case 8:
							obj7 = ((Connection)(binderConnection3)).targetNode;
							goto IL_063f;
						case 15:
						{
							num11 = num12;
							checkpointStepId = node.CheckpointStepId;
							FlowOutput output = node.output;
							if (output == null)
							{
								flowOutput3 = output;
								num2 = 27;
							}
							else
							{
								flowOutput3 = output;
								num2 = 0;
							}
							continue;
						}
						case 13:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_043e;
						case 23:
						{
							FlowOutput flowOutput2 = flowOutput;
							TraceRt.ViewEnter((ExprUtility.Xor((376908767), (304411235))));
							BinderConnection binderConnection = ((Port)(flowOutput2)).GetFirstOutputConnection();
							TraceRt.ViewExit();
							if (binderConnection == null)
							{
								binderConnection2 = binderConnection;
								num2 = 4;
							}
							else
							{
								binderConnection2 = binderConnection;
								num2 = 5;
							}
							continue;
						}
						case 25:
						{
							flag = GuideCompositeNodeHandler.KeepsPanel((Node)(obj2));
							FlowOutput failureOutput = node.failureOutput;
							if (failureOutput == null)
							{
								flowOutput = failureOutput;
								num2 = 21;
							}
							else
							{
								flowOutput = failureOutput;
								num2 = 23;
							}
							continue;
						}
						case 21:
							obj = null;
							goto IL_0685;
						case 17:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_043e:
							num2 = 17;
							continue;
							IL_0685:
							obj3 = obj;
							num2 = 18;
							continue;
							IL_0731:
							num13 = num10;
							num14 = num8;
							num15 = num6;
							num16 = num4;
							obj6 = obj4;
							num2 = 9;
							continue;
							IL_06b7:
							obj8 = obj10;
							newbieGuideStyleData6 = newbieGuideStyleData9;
							newbieGuideStyleData5 = newbieGuideStyleData8;
							num2 = 7;
							continue;
							IL_05f9:
							num12 = num3;
							num2 = 15;
							continue;
							IL_063f:
							obj2 = obj7;
							num2 = 25;
							continue;
							IL_06f1:
							num26 = num29;
							num24 = num28;
							num22 = num27;
							obj12 = obj13;
							num2 = 22;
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
		private struct <FailureAfterCloseAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideCompositeNode node;

			public GuideCompositeNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideCompositeNodeHandler guideCompositeNodeHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 11);
					FlowOutput flowOutput = default;
					BinderConnection binderConnection2 = default;
					ETTask eTTask = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 4:
						{
							FlowOutput flowOutput2 = flowOutput;
							TraceRt.ViewEnter((60139496));
							BinderConnection binderConnection = ((Port)(flowOutput2)).GetFirstOutputConnection();
							TraceRt.ViewExit();
							if (binderConnection == null)
							{
								binderConnection2 = binderConnection;
								num2 = 0;
							}
							else
							{
								binderConnection2 = binderConnection;
								num2 = 5;
							}
							continue;
						}
						case 3:
							guideCompositeNodeHandler._seamlessEnterPending = (byte)(1) != 0;
							goto IL_0232;
						case 1:
							obj = null;
							goto IL_027c;
						case 9:
							((ETTask)(eTTask)).GetResult();
							guideCompositeNodeHandler._panelOpened = (byte)(0) != 0;
							goto IL_0232;
						case 5:
							obj = ((Connection)(binderConnection2)).targetNode;
							goto IL_027c;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((265201438));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0226;
						}
						case 10:
							if (node.SeamlessNextOnSuccess)
							{
								num2 = 3;
								continue;
							}
							goto IL_0232;
						default:
						{
							FlowOutput failureOutput = node.failureOutput;
							if (failureOutput == null)
							{
								flowOutput = failureOutput;
								num2 = 1;
							}
							else
							{
								flowOutput = failureOutput;
								num2 = 4;
							}
							continue;
						}
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0226;
						case 7:
							num2 = (GuideCompositeNodeHandler.KeepsPanel((Node)(obj2)) ? 10 : 12);
							continue;
						case 0:
							obj = null;
							goto IL_027c;
						case 2:
							{
								((AGuideFlowNodeHandler<GuideCompositeNode>)(guideCompositeNodeHandler)).CallFailure((node.cachedFlow), (GuideCompositeNode)(node));
								break;
							}
							IL_027c:
							obj2 = obj;
							num2 = 7;
							continue;
							IL_0232:
							num2 = 2;
							continue;
							IL_0226:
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
		private struct <FinishAfterCloseAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideCompositeNode node;

			public GuideCompositeNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideCompositeNodeHandler guideCompositeNodeHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 12);
					ETTask eTTask = default;
					BinderConnection binderConnection2 = default;
					object obj2 = default;
					FlowOutput flowOutput = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						default:
							num2 = ((num != (1)) ? 11 : 14);
							continue;
						case 2:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((ExprUtility.Add((-1442810306), (1818194295))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0221;
						}
						case 0:
							eTTask = ((ETTask)(((AGuideFlowNodeHandler<GuideCompositeNode>)(guideCompositeNodeHandler)).CompleteAsync((node.cachedFlow), (GuideCompositeNode)(node)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01a9;
						case 4:
							((ETTask)(eTTask)).GetResult();
							guideCompositeNodeHandler._panelOpened = (byte)(0) != 0;
							goto IL_0164;
						case 9:
							obj = ((Connection)(binderConnection2)).targetNode;
							goto IL_032f;
						case 13:
							if (!GuideCompositeNodeHandler.KeepsPanel((Node)(obj2)))
							{
								num2 = 2;
								continue;
							}
							goto IL_0164;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a9;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0221;
						case 5:
						{
							FlowOutput flowOutput2 = flowOutput;
							TraceRt.ViewEnter((ExprUtility.Xor((-1244436945), (-1362522237))));
							BinderConnection binderConnection = ((Port)(flowOutput2)).GetFirstOutputConnection();
							TraceRt.ViewExit();
							if (binderConnection == null)
							{
								binderConnection2 = binderConnection;
								num2 = 10;
							}
							else
							{
								binderConnection2 = binderConnection;
								num2 = 9;
							}
							continue;
						}
						case 10:
							obj = null;
							goto IL_032f;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
						{
							FlowOutput output = node.output;
							if (output == null)
							{
								flowOutput = output;
								num2 = 7;
							}
							else
							{
								flowOutput = output;
								num2 = 5;
							}
							continue;
						}
						case 7:
							obj = null;
							goto IL_032f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0221:
							num2 = 4;
							continue;
							IL_01a9:
							num2 = 3;
							continue;
							IL_032f:
							obj2 = obj;
							num2 = 13;
							continue;
							IL_0164:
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

		private const string CompositePanelName = "NewbieGuideStylePanel";

		private GuideCompositeNode _registeredNode;

		private bool _panelOpened;

		private bool _seamlessEnterPending;

		[AsyncStateMachine(typeof(<ExecAsync>d__4))]
		protected unsafe override ETTask ExecAsync(Flow flow, GuideCompositeNode node)
		{
			<ExecAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideCompositeNodeHandler.<ExecAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool KeepsPanel(Node next)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return next is GuideEventSwitchNode;
				case 2:
					return (byte)(1) != 0;
				}
				num = ((!(next is GuideCompositeNode)) ? 1 : 2);
			}
		}

		private void RegisterEvent(GuideCompositeNode node)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(node.OnNotifyFinish)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideNotifyFailure>)(new Action<Evt_NewbieGuideNotifyFailure>(node.OnNotifyFailure)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideStepAdvancing>)(new Action<Evt_NewbieGuideStepAdvancing>(OnStepAdvancing)), (((byte)(0))) != 0);
			_registeredNode = node;
		}

		private void UnRegisterEvent()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_registeredNode == null)
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(_registeredNode.OnNotifyFinish)));
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideNotifyFailure>)(new Action<Evt_NewbieGuideNotifyFailure>(_registeredNode.OnNotifyFailure)));
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideStepAdvancing>)(new Action<Evt_NewbieGuideStepAdvancing>(OnStepAdvancing)));
					_registeredNode = null;
					return;
				}
				num = 0;
			}
		}

		private void OnStepAdvancing(Evt_NewbieGuideStepAdvancing evt)
		{
			int num = 10;
			BinderConnection binderConnection2 = default;
			GuideCompositeNode registeredNode = default;
			FlowOutput flowOutput4 = default;
			FlowOutput flowOutput2 = default;
			GuideDelayNodeHandler guideDelayNodeHandler2 = default;
			GuideDelayNode guideDelayNode2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				FlowOutput flowOutput5;
				switch (num)
				{
				case 0:
					obj = ((Connection)(binderConnection2)).targetNode;
					goto IL_018b;
				case 2:
					obj = null;
					goto IL_018b;
				case 8:
					flowOutput5 = registeredNode.failureOutput;
					goto IL_014b;
				case 5:
				{
					FlowOutput flowOutput3 = flowOutput4;
					if (flowOutput3 == null)
					{
						flowOutput2 = flowOutput3;
						num = 9;
					}
					else
					{
						flowOutput2 = flowOutput3;
						num = 3;
					}
					break;
				}
				case 9:
					obj = null;
					goto IL_018b;
				case 4:
					if (evt.Success)
					{
						flowOutput5 = registeredNode.output;
						goto IL_014b;
					}
					num = 8;
					break;
				case 1:
					return;
				case 6:
					((GuideDelayNodeHandler)(guideDelayNodeHandler2)).PreRegisterWait((GuideDelayNode)(guideDelayNode2));
					return;
				case 7:
					guideDelayNode2 = obj2 as GuideDelayNode;
					if (guideDelayNode2 != null)
					{
						num = 11;
						break;
					}
					return;
				case 11:
				{
					GuideDelayNode guideDelayNode = guideDelayNode2;
					TraceRt.ViewEnter((14057926));
					GuideDelayNodeHandler guideDelayNodeHandler = ((Node)(guideDelayNode)).GetHandler<GuideDelayNodeHandler>();
					TraceRt.ViewExit();
					if (guideDelayNodeHandler == null)
					{
						guideDelayNodeHandler2 = guideDelayNodeHandler;
						num = 1;
					}
					else
					{
						guideDelayNodeHandler2 = guideDelayNodeHandler;
						num = 6;
					}
					break;
				}
				default:
					registeredNode = _registeredNode;
					if (registeredNode == null)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					{
						FlowOutput flowOutput = flowOutput2;
						TraceRt.ViewEnter((87531500));
						BinderConnection binderConnection = ((Port)(flowOutput)).GetFirstOutputConnection();
						TraceRt.ViewExit();
						if (binderConnection == null)
						{
							binderConnection2 = binderConnection;
							num = 2;
						}
						else
						{
							binderConnection2 = binderConnection;
							num = 0;
						}
						break;
					}
					IL_018b:
					obj2 = obj;
					num = 7;
					break;
					IL_014b:
					flowOutput4 = flowOutput5;
					num = 5;
					break;
				}
			}
		}

		internal void OnNodeFinish(GuideCompositeNode node)
		{
			int num = 3;
			object obj8 = default;
			object obj7 = default;
			GuideCompositeNode guideCompositeNode = default;
			NewbieGuideComponent newbieGuideComponent2 = default;
			object obj12 = default;
			object obj13 = default;
			object obj14 = default;
			object obj6 = default;
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				object obj9;
				object obj10;
				object obj11;
				object obj;
				object obj3;
				object obj5;
				switch (num)
				{
				case 10:
					obj9 = obj8;
					obj10 = obj7;
					obj11 = null;
					goto IL_012e;
				case 6:
				{
					string uID = node._UID;
					GuideCompositeNode registeredNode = _registeredNode;
					if (registeredNode == null)
					{
						guideCompositeNode = registeredNode;
						obj7 = uID;
						obj8 = "[新手引导] 完成回调来自非当前节点(残留监听)，忽略 回调节点:{0} 当前节点:{1}";
						num = 10;
					}
					else
					{
						guideCompositeNode = registeredNode;
						obj7 = uID;
						obj8 = "[新手引导] 完成回调来自非当前节点(残留监听)，忽略 回调节点:{0} 当前节点:{1}";
						num = 5;
					}
					break;
				}
				case 7:
					((NewbieGuideComponent)(newbieGuideComponent2)).ClearCurrentGuideStyleData();
					goto case 9;
				case 1:
					obj = obj12;
					obj3 = obj13;
					obj5 = obj14;
					if (obj5 == null)
					{
						obj6 = obj5;
						obj4 = obj3;
						obj2 = obj;
						num = 0;
						break;
					}
					goto IL_0150;
				case 5:
					obj9 = obj8;
					obj10 = obj7;
					obj11 = guideCompositeNode._UID;
					goto IL_012e;
				default:
					num = ((node != _registeredNode) ? 6 : 2);
					break;
				case 2:
				{
					((GuideCompositeNodeHandler)(this)).UnRegisterEvent();
					NewbieGuideComponent newbieGuideComponent = ((Node)(node)).GraphAgent<NewbieGuideComponent>();
					if (newbieGuideComponent == null)
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 9;
					}
					else
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 7;
					}
					break;
				}
				case 8:
					Log.Warning((string)(ZString.Format((string)(obj2), (string)(obj4), (string)(obj6))));
					return;
				case 9:
					num = 4;
					break;
				case 0:
					obj = obj2;
					obj3 = obj4;
					obj5 = "无";
					goto IL_0150;
				case 4:
					{
						((ETTask)(((GuideCompositeNodeHandler)(this)).FinishAfterCloseAsync((GuideCompositeNode)(node)))).Coroutine();
						return;
					}
					IL_012e:
					obj14 = obj11;
					obj13 = obj10;
					obj12 = obj9;
					num = 1;
					break;
					IL_0150:
					obj6 = obj5;
					obj4 = obj3;
					obj2 = obj;
					num = 8;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<FinishAfterCloseAsync>d__10))]
		private unsafe ETTask FinishAfterCloseAsync(GuideCompositeNode node)
		{
			<FinishAfterCloseAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideCompositeNodeHandler.<FinishAfterCloseAsync>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal void OnNodeFailure(GuideCompositeNode node, string reason)
		{
			int num = 2;
			NewbieGuideComponent newbieGuideComponent = default;
			GuideCompositeNode guideCompositeNode = default;
			object obj13 = default;
			object obj11 = default;
			object obj9 = default;
			object obj8 = default;
			object obj7 = default;
			object obj2 = default;
			object obj4 = default;
			object obj6 = default;
			while (true)
			{
				object obj10;
				object obj12;
				object obj14;
				object obj;
				object obj3;
				object obj5;
				switch (num)
				{
				case 0:
					((NewbieGuideComponent)(newbieGuideComponent)).ClearCurrentGuideStyleData();
					goto case 3;
				case 3:
					num = 1;
					break;
				case 9:
				{
					((GuideCompositeNodeHandler)(this)).UnRegisterEvent();
					NewbieGuideComponent newbieGuideComponent2 = ((Node)(node)).GraphAgent<NewbieGuideComponent>();
					if (newbieGuideComponent2 == null)
					{
						newbieGuideComponent = newbieGuideComponent2;
						num = 3;
					}
					else
					{
						newbieGuideComponent = newbieGuideComponent2;
						num = 0;
					}
					break;
				}
				case 8:
				{
					string uID = node._UID;
					GuideCompositeNode registeredNode = _registeredNode;
					if (registeredNode == null)
					{
						guideCompositeNode = registeredNode;
						obj13 = uID;
						obj11 = "[新手引导] 失败回调来自非当前节点(残留监听)，忽略 回调节点:{0} 当前节点:{1} 原因:{2}";
						num = 10;
					}
					else
					{
						guideCompositeNode = registeredNode;
						obj13 = uID;
						obj11 = "[新手引导] 失败回调来自非当前节点(残留监听)，忽略 回调节点:{0} 当前节点:{1} 原因:{2}";
						num = 7;
					}
					break;
				}
				case 7:
					obj10 = obj11;
					obj12 = obj13;
					obj14 = guideCompositeNode._UID;
					goto IL_011d;
				case 6:
					obj = obj9;
					obj3 = obj8;
					obj5 = "无";
					goto IL_013f;
				default:
					num = ((node == _registeredNode) ? 9 : 8);
					break;
				case 10:
					obj10 = obj11;
					obj12 = obj13;
					obj14 = null;
					goto IL_011d;
				case 4:
					Log.Warning((string)(ZString.Format((string)(obj9), (string)(obj8), (string)(obj7), (string)(reason))));
					return;
				case 5:
					obj = obj2;
					obj3 = obj4;
					obj5 = obj6;
					if (obj5 == null)
					{
						obj7 = obj5;
						obj8 = obj3;
						obj9 = obj;
						num = 6;
						break;
					}
					goto IL_013f;
				case 1:
					{
						Log.Warning((string)(ZString.Format((string)("[新手引导] 组合引导节点：执行失败({0})，关闭面板并走失败引脚"), (string)(reason))));
						((ETTask)(((GuideCompositeNodeHandler)(this)).FailureAfterCloseAsync((GuideCompositeNode)(node)))).Coroutine();
						return;
					}
					IL_013f:
					obj7 = obj5;
					obj8 = obj3;
					obj9 = obj;
					num = 4;
					break;
					IL_011d:
					obj6 = obj14;
					obj4 = obj12;
					obj2 = obj10;
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<FailureAfterCloseAsync>d__12))]
		private unsafe ETTask FailureAfterCloseAsync(GuideCompositeNode node)
		{
			<FailureAfterCloseAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideCompositeNodeHandler.<FailureAfterCloseAsync>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnGraphStoped(Node nodeBase)
		{
			int num = 4;
			NewbieGuideComponent newbieGuideComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((NewbieGuideComponent)(newbieGuideComponent2)).ClearCurrentGuideStyleData();
					goto case 0;
				default:
					_seamlessEnterPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (_registeredNode == null)
					{
						return;
					}
					num = 3;
					break;
				case 1:
				{
					Log.Warning((string)("[新手引导] 组合引导节点：图停止，节点主动关闭 NewbieGuideStylePanel"));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((347328083));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
					TraceRt.ViewExit();
					_panelOpened = (byte)(0) != 0;
					return;
				}
				case 3:
					if (nodeBase != _registeredNode)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					num = 5;
					break;
				case 2:
				{
					((GuideCompositeNodeHandler)(this)).UnRegisterEvent();
					NewbieGuideComponent newbieGuideComponent = ((Node)(nodeBase)).GraphAgent<NewbieGuideComponent>();
					if (newbieGuideComponent == null)
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 0;
					}
					else
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 6;
					}
					break;
				}
				case 5:
					if (_panelOpened)
					{
						num = 1;
						break;
					}
					return;
				}
			}
		}
	}
}
