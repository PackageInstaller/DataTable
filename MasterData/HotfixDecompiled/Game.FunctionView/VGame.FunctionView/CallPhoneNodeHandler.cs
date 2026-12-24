namespace VGame.FunctionView
{
	public class CallPhoneNodeHandler : AExecTriggerNodeHandler<CallPhoneNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CallPhoneNode node;

			private unsafe void MoveNext()
			{
				bool flag;
				try
				{
					flag = 0 switch
					{
						_ => (((FlowNode)(node)).isPreparing ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)), 
					};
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

		private Flow _flow;

		private CallPhoneNode _node;

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(CallPhoneNode flowNode)
		{
			TraceRt.ViewEnter((0x67BF14B0 ^ 2092141159));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("接听"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
			TraceRt.ViewEnter((45227648));
			FlowOutput output2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("挂断"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output2 = output2;
			TraceRt.ViewEnter((342350674));
			FlowOutput output3 = ((FlowNode)(flowNode)).AddFlowOutput((string)("跳过"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output3 = output3;
		}

		[AsyncStateMachine(typeof(<Prepare>d__5))]
		public unsafe override ETTask<bool> Prepare(Flow flow, CallPhoneNode node)
		{
			<Prepare>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CallPhoneNodeHandler.<Prepare>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override FlowNode GetSimulatedNextNode(CallPhoneNode flowNode)
		{
			return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(flowNode.output));
		}

		protected override void Exec(Flow flow, CallPhoneNode node)
		{
			_flow = flow;
			_node = node;
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_CloseFullScreenBlockUI evt_CloseFullScreenBlockUI = new Evt_CloseFullScreenBlockUI((EUILayer)(0));
			TraceRt.ViewEnter((221217528));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseFullScreenBlockUI));
			TraceRt.ViewExit();
			Story story = ((Node)(_node)).GraphAgent<Story>();
			((Story)(story)).isPhoneStory = (((byte)(1))) != 0;
			StoryComponent storyComponent = ((Entity)(((Node)(_node)).ClientScene())).GetComponent<StoryComponent>();
			((StoryComponent)(storyComponent)).SetPhoneStoryStatus((((Story)(story)).StoryId), (EPhoneStoryStatus)(2));
			TraceRt.ViewEnter((ExprUtility.Multiply((941012627), (2006443888))));
			StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetOrAddComponent<StoryPhoneComponent>();
			TraceRt.ViewExit();
			((StoryPhoneComponent)(storyPhoneComponent)).CurrentPhoneNode = (Node)(_node);
			Log.LogInfo((string)("[SendPhoneJoinGroupNodeHandler] 设置 CurrentPhoneNode "));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AnswerCallPhone>)(new Action<Evt_AnswerCallPhone>(OnCallPhoneBack)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_CallPhone
			{
				DirectoryId = _node.senderID
			}));
		}

		private void OnCallPhoneBack(Evt_AnswerCallPhone data)
		{
			((CallPhoneNodeHandler)(this)).AnswerCallPhone((_flow), (CallPhoneNode)(_node), (data.AnswerCallPhone));
		}

		private unsafe void AnswerCallPhone(Flow flow, CallPhoneNode flowNode, int answerCallPhone)
		{
			int num = 5;
			StoryComponent storyComponent = default;
			Story story = default;
			EReviewChoiceBlockReason eReviewChoiceBlockReason = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					FlowOutput output2 = flowNode.output;
					Flow flow3 = flow;
					TraceRt.ViewEnter((15637885));
					((FlowOutput)(output2)).Call((flow3));
					TraceRt.ViewExit();
					goto IL_0065;
				}
				case 6:
					((StoryComponent)(storyComponent)).SetPhoneStoryStatus((((Story)(story)).StoryId), (EPhoneStoryStatus)(ExprUtility.Add((2018297415), (-2018297411))));
					goto IL_0065;
				case 2:
				{
					FlowOutput output3 = flowNode.output2;
					Flow flow4 = flow;
					TraceRt.ViewEnter((46814929));
					((FlowOutput)(output3)).Call((flow4));
					TraceRt.ViewExit();
					goto IL_0065;
				}
				case 8:
					num = ((answerCallPhone != ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 2);
					break;
				case 4:
				{
					FlowOutput output = flowNode.output3;
					Flow flow2 = flow;
					TraceRt.ViewEnter((239149929));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					goto IL_0065;
				}
				case 7:
					num = ((!((Port)(flowNode.output3)).isConnected) ? 3 : 4);
					break;
				default:
					if (CallPhoneNodeHandler.IsBlockedByReview((CallPhoneNode)(flowNode), (answerCallPhone), out *(EReviewChoiceBlockReason*)((UIntPtr)(&eReviewChoiceBlockReason))))
					{
						num = 1;
					}
					else
					{
						num = ((answerCallPhone != 0) ? 8 : 0);
					}
					break;
				case 3:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					story = ((Node)(((Flow*)((nint)(&flow)))->node)).GraphAgent<Story>();
					if (storyComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_0065;
				case 1:
					CallPhoneNodeHandler.ShowReviewBlockedTip((EReviewChoiceBlockReason)((int)eReviewChoiceBlockReason));
					return;
				case 9:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_AnswerCallPhone>)(new Action<Evt_AnswerCallPhone>(OnCallPhoneBack)));
						return;
					}
					IL_0065:
					num = 9;
					break;
				}
			}
		}

		public unsafe static bool TryBlockByReview(int answerCallPhone)
		{
			int num = 1;
			object obj4 = default;
			StoryPhoneComponent storyPhoneComponent = default;
			CallPhoneNode callPhoneNode = default;
			EReviewChoiceBlockReason eReviewChoiceBlockReason = default;
			object obj5 = default;
			Scene scene = default;
			object obj3 = default;
			while (true)
			{
				object obj6;
				object obj;
				switch (num)
				{
				case 0:
					obj6 = null;
					goto IL_0125;
				case 2:
					return (byte)(0) != 0;
				case 11:
				{
					StoryPhoneComponent storyPhoneComponent2 = ((Entity)(obj4)).GetComponent<StoryPhoneComponent>();
					if (storyPhoneComponent2 == null)
					{
						storyPhoneComponent = storyPhoneComponent2;
						num = 7;
					}
					else
					{
						storyPhoneComponent = storyPhoneComponent2;
						num = 8;
					}
					break;
				}
				case 3:
					obj = null;
					goto IL_0166;
				case 8:
					obj = ((StoryPhoneComponent)(storyPhoneComponent)).CurrentPhoneNode;
					goto IL_0166;
				case 6:
					num = ((!CallPhoneNodeHandler.IsBlockedByReview((CallPhoneNode)(callPhoneNode), (answerCallPhone), out *(EReviewChoiceBlockReason*)((UIntPtr)(&eReviewChoiceBlockReason)))) ? 4 : 10);
					break;
				case 12:
					callPhoneNode = obj5 as CallPhoneNode;
					num = ((callPhoneNode == null) ? 2 : 6);
					break;
				case 9:
					obj6 = ((Entity)(scene)).GetComponent<StoryComponent>();
					goto IL_0125;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 0;
					}
					else
					{
						scene = clientScene;
						num = 9;
					}
					break;
				}
				case 5:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						num = 3;
					}
					else
					{
						obj4 = obj2;
						num = 11;
					}
					break;
				}
				case 10:
					return CallPhoneNodeHandler.ShowReviewBlockedTip((EReviewChoiceBlockReason)((int)eReviewChoiceBlockReason));
				case 7:
					obj = null;
					goto IL_0166;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0166:
					obj5 = obj;
					num = 12;
					break;
					IL_0125:
					obj3 = obj6;
					num = 5;
					break;
				}
			}
		}

		private static bool IsBlockedByReview(CallPhoneNode flowNode, int answerCallPhone, out EReviewChoiceBlockReason blockReason)
		{
			int num = 8;
			Story story2 = default;
			StoryReviewSession storyReviewSession = default;
			object obj = default;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				object obj2;
				FlowOutput flowOutput3;
				switch (num)
				{
				case 3:
					obj2 = ((Story)(story2)).ReviewSession;
					goto IL_010f;
				case 9:
					return (byte)(0) != 0;
				case 1:
					storyReviewSession = (StoryReviewSession)obj;
					if (storyReviewSession != null)
					{
						num = 4;
						break;
					}
					goto IL_00bf;
				case 6:
					flowOutput3 = flowNode.output3;
					goto IL_011c;
				case 2:
					num = ((answerCallPhone != (1)) ? 6 : 7);
					break;
				default:
				{
					blockReason = (EReviewChoiceBlockReason)(0);
					Story story = ((Node)(flowNode)).GraphAgent<Story>();
					if (story == null)
					{
						story2 = story;
						num = 0;
					}
					else
					{
						story2 = story;
						num = 3;
					}
					break;
				}
				case 0:
					obj2 = null;
					goto IL_010f;
				case 4:
					if (!((StoryReviewSession)(storyReviewSession)).IsAdditionStory)
					{
						if (answerCallPhone != 0)
						{
							num = 2;
							break;
						}
						flowOutput3 = flowNode.output;
						goto IL_011c;
					}
					goto IL_00bf;
				case 7:
					flowOutput3 = flowNode.output2;
					goto IL_011c;
				case 5:
					{
						FlowOutput flowOutput = flowOutput2;
						blockReason = ((StoryReviewSession)(storyReviewSession)).GetPinBlockReason((FlowOutput)(flowOutput));
						return (uint)blockReason > (uint)(0);
					}
					IL_011c:
					flowOutput2 = flowOutput3;
					num = 5;
					break;
					IL_010f:
					obj = obj2;
					num = 1;
					break;
					IL_00bf:
					num = 9;
					break;
				}
			}
		}

		private static bool ShowReviewBlockedTip(EReviewChoiceBlockReason blockReason)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num3 = 0;
					goto IL_00dd;
				case 2:
					num = ((blockReason != (EReviewChoiceBlockReason)2) ? 6 : 5);
					break;
				case 5:
					num3 = 300798;
					goto IL_00dd;
				case 3:
					num3 = 300797;
					goto IL_00dd;
				case 0:
					num2 = num3;
					num = ((num2 == 0) ? 7 : 4);
					break;
				default:
					num = ((blockReason != (EReviewChoiceBlockReason)(1)) ? 2 : 3);
					break;
				case 4:
					{
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("TipsPanel"), (string)(Lang.GetText((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (TipsMode)(1), (EWindowOpenOption)(0)))).Coroutine();
						return (byte)(1) != 0;
					}
					IL_00dd:
					num = 0;
					break;
				}
			}
		}
	}
}
