namespace VGame.FunctionView
{
	public abstract class SendPhoneMsgNodeHandler<T> : AExecTriggerNodeHandler<T> where T : SendPhoneMsgNode
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public SendPhoneMsgNodeHandler<T> <>4__this;

			public T node;

			public ulong msgBaseUID;

			public bool isImmortal;

			public Dictionary<int, EReviewChoiceBlockReason> reviewBlockReasons;

			internal void <ExecAsync>b__0(Evt_SendChatInfoToFriend param)
			{
				<>4__this.OnNextMsg(node, param);
			}

			internal void <ExecAsync>b__1(Evt_CurDirectoryIdChange param)
			{
				<>4__this.OnCurDirectoryIdChange(node, param);
			}

			internal ChatOptionItemData <ExecAsync>b__2(int id, int index)
			{
				ChatOptionItemData result = default;
				ChatItemData chatItemData = new ChatItemData
				{
					ItemType = (ChatItemType)ExprUtility.Multiply((-1691519837), (0))
				};
				PhoneTxt phoneMsg;
				if (!Lang.IsPhoneTextPureString((id), (((byte)(0))) != 0))
				{
					string text = Lang.GetPhoneText((id), (((byte)(0))) != 0);
					TraceRt.ViewEnter((182117439));
					phoneMsg = (PhoneTxt)(string)(text);
					TraceRt.ViewExit();
				}
				else
				{
					TraceRt.ViewEnter((386812436));
					phoneMsg = (PhoneTxt)(id);
					TraceRt.ViewExit();
				}
				chatItemData.PhoneMsg = phoneMsg;
				chatItemData.ID = msgBaseUID | (uint)index;
				chatItemData.Reject = node.reject;
				chatItemData.NoticeRejectDelay = node.noticeRejectDelay;
				chatItemData.isSendOver = ((node.senderID == PhoneCommon.SelfId) ? 1 : 0) == 0;
				chatItemData.immortal = isImmortal;
				result.chatItemData = chatItemData;
				result.ReviewBlockReason = ((reviewBlockReasons != null && reviewBlockReasons.TryGetValue(index, out var value)) ? ((int)value) : (0));
				return result;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SendPhoneMsgNodeHandler<T> <>4__this;

			public T node;

			public Flow flow;

			private <>c__DisplayClass4_0 <>8__1;

			private Story <story>5__2;

			private StoryComponent <storyComponent>5__3;

			private ulong <msgUID>5__4;

			private bool <playDefaultMsgSound>5__5;

			private bool <silence>5__6;

			private ChatItemData <sendChatData>5__7;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				SendPhoneMsgNodeHandler<T> sendPhoneMsgNodeHandler = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_03cf;
					}
					ETTask<bool> awaiter2;
					if (num == (1))
					{
						awaiter2 = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0830;
					}
					<>8__1 = new <>c__DisplayClass4_0();
					<>8__1.<>4__this = <>4__this;
					<>8__1.node = node;
					if (!((FlowNode)(<>8__1.node)).isPreparing)
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_CloseFullScreenBlockUI evt_CloseFullScreenBlockUI = new Evt_CloseFullScreenBlockUI((EUILayer)ExprUtility.Multiply((-1691519837), (0)));
						TraceRt.ViewEnter((68619151));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseFullScreenBlockUI));
						TraceRt.ViewExit();
						<>8__1.node.cachedFlow = this.flow;
						if (SendPhoneMsgNodeHandler<T>.IsFriendInGroup(<>8__1.node))
						{
							<story>5__2 = ((Node)(<>8__1.node)).GraphAgent<Story>();
							((Story)(<story>5__2)).isPhoneStory = (((byte)(1))) != 0;
							<>8__1.isImmortal = ((Story)(<story>5__2)).IsImmortalPhoneStory();
							<storyComponent>5__3 = ((Entity)(((Node)(<>8__1.node)).ClientScene())).GetComponent<StoryComponent>();
							StoryComponent storyComponent = <storyComponent>5__3;
							TraceRt.ViewEnter((504849572));
							StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetOrAddComponent<StoryPhoneComponent>();
							TraceRt.ViewExit();
							((StoryPhoneComponent)(storyPhoneComponent)).CurrentPhoneNode = (Node)(<>8__1.node);
							Log.LogInfo((string)("[SendPhoneMsgNodeHandler] 设置 CurrentPhoneNode: type={0}, skipAsDefault={1}"), (string)(<>8__1.node.GetType().Name), ((<>8__1.node.skipAsDefault ? ((byte)1) : ((byte)0))) != 0);
							<msgUID>5__4 = ((Node)(<>8__1.node)).GetUID64();
							<>8__1.msgBaseUID = (ulong)ExprUtility.And(((long)<msgUID>5__4), ((long)PhoneConst.TEXT_NODE_MSG_BASE_MASK));
							<playDefaultMsgSound>5__5 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							if (<>8__1.node.senderID != PhoneCommon.SelfId)
							{
								if (!((StoryComponent)(<storyComponent>5__3)).TryAddSenderStory((<>8__1.node.senderID), (((Story)(<story>5__2)).StoryId)))
								{
									awaiter = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
									if (!((ETTask)(awaiter)).IsCompleted)
									{
										num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
										<>u__1 = awaiter;
										<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									goto IL_03cf;
								}
								goto IL_03db;
							}
							<playDefaultMsgSound>5__5 = (byte)(0) != 0;
							((StoryComponent)(<storyComponent>5__3)).SetPhoneStoryStatus((((Story)(<story>5__2)).StoryId), (EPhoneStoryStatus)(ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_04b7;
						}
						Log.LogError((string)("[SendPhoneMsgNodeHandler] 发送人为动态群组(TEAMGROUP)，但发言人不在群内，跳过本条消息: GroupId={0}, friendID={1}, isDynamicFriend={2}"), (<>8__1.node.senderID), (<>8__1.node.friendID), ((<>8__1.node.isDynamicFriend ? ((byte)1) : ((byte)0))) != 0);
						FlowOutput output = <>8__1.node.output;
						Flow flow = this.flow;
						TraceRt.ViewEnter((ExprUtility.Add((-226830363), (634853005))));
						((FlowOutput)(output)).Call((flow));
						TraceRt.ViewExit();
					}
					goto end_IL_000e;
					IL_04b7:
					if (<>8__1.node.noticeRejectDelay == -1)
					{
						<>8__1.node.noticeRejectDelay = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).REJECTDELAY;
					}
					<silence>5__6 = (byte)(((int?)(((Node)(<>8__1.node)).graph as TriggerGraph)?.SilentPhoneMsg) ?? (0)) != 0;
					<sendChatData>5__7 = new ChatItemData
					{
						directory = ((SendPhoneMsgNode)(<>8__1.node)).CreateDirectoryFriend(),
						ID = <msgUID>5__4,
						IsRead = <>8__1.node.msgRead,
						Reject = ((!<>8__1.node.reject) ? ((byte)(0) != 0) : (<>8__1.node.senderID == PhoneCommon.SelfId)),
						NoticeRejectDelay = <>8__1.node.noticeRejectDelay,
						isSendOver = (((<>8__1.node.senderID == PhoneCommon.SelfId) ? 1 : 0) == 0),
						immortal = <>8__1.isImmortal
					};
					sendPhoneMsgNodeHandler.OnFillSendChatData(<>8__1.node, <sendChatData>5__7);
					int num2 = (int)Math.Clamp(<>8__1.node.msgInputDelayMS, 0, ExprUtility.Multiply((1818923289), (1456587991)));
					int num3 = (int)Math.Clamp(<>8__1.node.msgDelayMS, ExprUtility.Multiply((-1691519837), (0)), 2147483647);
					if ((num2 > 0 || num3 > ExprUtility.Multiply((-1691519837), (0))) && !<silence>5__6)
					{
						ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene2 = YIUIComponent.ClientScene;
						Evt_WaitMsg evt_WaitMsg = new Evt_WaitMsg
						{
							WaitInputTime = num2,
							WaitMsgTime = num3,
							SenderID = <>8__1.node.senderID
						};
						TraceRt.ViewEnter((522074973));
						((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_WaitMsg));
						TraceRt.ViewExit();
						LogicTimerComponent logicTimerComponent = ET.Singleton<LogicTimerComponent>.Instance;
						FP fP = (ExprUtility.Divide(((long)num2 + (long)num3), (474423589)));
						TraceRt.ViewEnter((ExprUtility.Add((1906864233), (-1842818067))));
						ETTask<bool> eTTask = ((LogicTimerComponent)(logicTimerComponent)).WaitAsync((fP), (ETCancellationToken)(null));
						TraceRt.ViewExit();
						awaiter2 = ((ETTask<bool>)(eTTask)).GetAwaiter();
						if (!((ETTask<bool>)(awaiter2)).IsCompleted)
						{
							num = (<>1__state = 1);
							<>u__1 = awaiter2;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0830;
					}
					goto IL_0875;
					IL_0830:
					((ETTask<bool>)(awaiter2)).GetResult();
					StoryComponent storyComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent2 == null || ((StoryComponent)(storyComponent2)).GetPhoneStoryInfo().Status != (EPhoneStoryStatus)(4))
					{
						goto IL_0875;
					}
					goto end_IL_000e;
					IL_03cf:
					((ETTask)(awaiter)).GetResult();
					goto IL_03db;
					IL_0b75:
					ChatInfo chatInfo = new ChatInfo
					{
						chatItemData = <sendChatData>5__7,
						chatOptionItemDatas = ((IEnumerable<ChatOptionItemData>)(((IEnumerable<int>)(<>8__1.node.choiceIds)).Select((Func<int, int, ChatOptionItemData>)((Func<int, int, ChatOptionItemData>)((int id, int index) =>
						{
							ChatOptionItemData result = default;
							ChatItemData chatItemData = new ChatItemData
							{
								ItemType = (ChatItemType)ExprUtility.Multiply((-1691519837), (0))
							};
							PhoneTxt phoneMsg;
							if (!Lang.IsPhoneTextPureString((id), (((byte)(0))) != 0))
							{
								string text = Lang.GetPhoneText((id), (((byte)(0))) != 0);
								TraceRt.ViewEnter((182117439));
								phoneMsg = (PhoneTxt)(string)(text);
								TraceRt.ViewExit();
							}
							else
							{
								TraceRt.ViewEnter((386812436));
								phoneMsg = (PhoneTxt)(id);
								TraceRt.ViewExit();
							}
							chatItemData.PhoneMsg = phoneMsg;
							chatItemData.ID = <>8__1.msgBaseUID | (uint)index;
							chatItemData.Reject = <>8__1.node.reject;
							chatItemData.NoticeRejectDelay = <>8__1.node.noticeRejectDelay;
							chatItemData.isSendOver = ((<>8__1.node.senderID == PhoneCommon.SelfId) ? 1 : 0) == 0;
							chatItemData.immortal = <>8__1.isImmortal;
							result.chatItemData = chatItemData;
							result.ReviewBlockReason = ((<>8__1.reviewBlockReasons != null && <>8__1.reviewBlockReasons.TryGetValue(index, out var value)) ? ((int)value) : (0));
							return result;
						}))))).ToList(),
						OptionsDelayMS = (<silence>5__6 ? ExprUtility.Multiply((-1691519837), (0)) : <>8__1.node.msgOptionsDelayMS)
					};
					ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene3 = YIUIComponent.ClientScene;
					Evt_SendChatInfoToMe evt_SendChatInfoToMe = new Evt_SendChatInfoToMe
					{
						chatInfo = chatInfo,
						isDefaultSend = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
						isPlayDefaultSound = <playDefaultMsgSound>5__5
					};
					TraceRt.ViewEnter((522880259));
					((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (evt_SendChatInfoToMe));
					TraceRt.ViewExit();
					CPhoneStoryMusic cPhoneStoryMusic = ((TbPhoneStoryMusic)(((Tables)(CfgManager.tables)).TbPhoneStoryMusic)).Get((((Story)(<story>5__2)).StoryId), ((long)<msgUID>5__4));
					if (cPhoneStoryMusic != null)
					{
						VGameAudioManager vGameAudioManager = VGameAudioManager.Instance;
						if (vGameAudioManager != null)
						{
							((VGameAudioManager)(vGameAudioManager)).PlayBGMList((List<AudioPlayInfo>)(((CPhoneStoryMusic)(cPhoneStoryMusic)).AudioList), (HashSet<ulong>)(null));
						}
					}
					StoryComponent storyComponent3 = <storyComponent>5__3;
					TraceRt.ViewEnter((222430556));
					StoryPhoneComponent storyPhoneComponent2 = ((Entity)(storyComponent3)).GetOrAddComponent<StoryPhoneComponent>();
					TraceRt.ViewExit();
					int num4 = ((BindableProperty<int>)(((StoryPhoneComponent)(storyPhoneComponent2)).CurDirectoryId)).Value;
					if (<>8__1.node.choiceIds.Count == 0)
					{
						if (((uint)((num4 == <>8__1.node.senderID || num4 == <>8__1.node.toID) ? (1) : (<>8__1.node.msgRead ? 1 : 0)) | (<silence>5__6 ? 1u : 0u)) != 0)
						{
							<>8__1.node.waitingSenderUIOpenID = -1;
							if (!sendPhoneMsgNodeHandler.WaitExternalContinue(<>8__1.node) && !sendPhoneMsgNodeHandler.ReviewBlockIfUnreachable(<>8__1.node, <>8__1.node.output))
							{
								sendPhoneMsgNodeHandler.OnNodeFinish(<>8__1.node, (byte)(0) != 0);
								FlowOutput output2 = <>8__1.node.output;
								Flow flow2 = this.flow;
								TraceRt.ViewEnter((354001075));
								((FlowOutput)(output2)).Call((flow2));
								TraceRt.ViewExit();
							}
						}
						else
						{
							<>8__1.node.waitingSenderUIOpenID = <>8__1.node.senderID;
							Log.LogInfo((string)("storyid={0} wait sender ui open senderID={1} toID={2} curUIDirectoryID={3}"), (((Story)(<story>5__2)).StoryId), (<>8__1.node.senderID), (<>8__1.node.toID), (num4));
						}
					}
					goto end_IL_000e;
					IL_03db:
					EPhoneStoryStatus status = ((StoryComponent)(<storyComponent>5__3)).GetPhoneStoryInfo().Status;
					<playDefaultMsgSound>5__5 &= status == (EPhoneStoryStatus)(0);
					if (status != (EPhoneStoryStatus)(4) && ((StoryComponent)(<storyComponent>5__3)).GetPhoneStoryInfo().Status != (EPhoneStoryStatus)ExprUtility.Add((2018297415), (-2018297411)))
					{
						((StoryComponent)(<storyComponent>5__3)).SetPhoneStoryStatus((((Story)(<story>5__2)).StoryId), (EPhoneStoryStatus)(2));
					}
					goto IL_04b7;
					IL_0875:
					<>8__1.node._onNextMsgHandler = (Evt_SendChatInfoToFriend param) =>
					{
						<>8__1.<>4__this.OnNextMsg(<>8__1.node, param);
					};
					<>8__1.node._onCurDirectoryIdChangeHandler = (Evt_CurDirectoryIdChange param) =>
					{
						<>8__1.<>4__this.OnCurDirectoryIdChange(<>8__1.node, param);
					};
					((EventDispatcherComponent)(<>8__1.node.eventDispatcherComp)).RegisterEvent((Action<Evt_OnChoiceSelected>)(new Action<Evt_OnChoiceSelected>(<>8__1.node.OnChoiceSelected)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(<>8__1.node.eventDispatcherComp)).RegisterEvent((Action<Evt_SendChatInfoToFriend>)(<>8__1.node._onNextMsgHandler), (((byte)(0))) != 0);
					((EventDispatcherComponent)(<>8__1.node.eventDispatcherComp)).RegisterEvent((Action<Evt_CurDirectoryIdChange>)(<>8__1.node._onCurDirectoryIdChangeHandler), (((byte)(0))) != 0);
					<>8__1.reviewBlockReasons = null;
					Story story = <story>5__2;
					StoryReviewSession storyReviewSession = ((story != null) ? ((Story)(story)).ReviewSession : null);
					if (storyReviewSession == null || ((StoryReviewSession)(storyReviewSession)).IsAdditionStory || <>8__1.node.choiceIds.Count <= 0)
					{
						goto IL_0b75;
					}
					for (int num5 = ExprUtility.Multiply((-1691519837), (0)); num5 < <>8__1.node.outSelectionFlows.Count; num5 += 1)
					{
						EReviewChoiceBlockReason eReviewChoiceBlockReason = ((StoryReviewSession)(storyReviewSession)).GetPinBlockReason((FlowOutput)(<>8__1.node.outSelectionFlows[num5]));
						if (eReviewChoiceBlockReason != EReviewChoiceBlockReason.None)
						{
							if (<>8__1.reviewBlockReasons == null)
							{
								<>8__1.reviewBlockReasons = new Dictionary<int, EReviewChoiceBlockReason>();
							}
							<>8__1.reviewBlockReasons[num5] = eReviewChoiceBlockReason;
						}
					}
					if (<>8__1.reviewBlockReasons == null || <>8__1.reviewBlockReasons.Count != <>8__1.node.outSelectionFlows.Count)
					{
						goto IL_0b75;
					}
					Log.LogError((string)("[StoryReview]手机剧情选项全部不可选，无法推进，直接结束当前手机剧情。storyId:{0} node:{1} nodeIndex:{2}"), (((Story)(<story>5__2)).StoryId), (string)(<>8__1.node.GetType().Name), (((AScriptBase)(<>8__1.node)).NodeIndex));
					sendPhoneMsgNodeHandler.OnNodeFinish(<>8__1.node, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
					StoryComponent storyComponent4 = ((Entity)(<story>5__2)).GetParent<StoryComponent>();
					if (storyComponent4 != null)
					{
						((StoryComponent)(storyComponent4)).StopStoryForReviewAbort((Story)(<story>5__2));
					}
					end_IL_000e:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					<>8__1 = null;
					<story>5__2 = null;
					<storyComponent>5__3 = null;
					<sendChatData>5__7 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				<>8__1 = null;
				<story>5__2 = null;
				<storyComponent>5__3 = null;
				<sendChatData>5__7 = null;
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

		protected override void RegisterCustomPorts(T flowNode)
		{
			flowNode.outSelectionFlows = new List<FlowOutput>();
			if (Threader.applicationIsPlaying)
			{
				flowNode.outSelectionFlows.Clear();
				for (int i = ExprUtility.Multiply((-1691519837), (0)); i < flowNode.choiceIds.Count; i += 1)
				{
					List<FlowOutput> outSelectionFlows = flowNode.outSelectionFlows;
					string text = flowNode.choiceNames[i];
					string text2 = flowNode.choiceIds[i].ToString();
					TraceRt.ViewEnter((349006469));
					FlowOutput item = ((FlowNode)(flowNode)).AddFlowOutput((string)(text), (string)(text2));
					TraceRt.ViewExit();
					outSelectionFlows.Add(item);
				}
				return;
			}
			flowNode.outSelectionFlows.Clear();
			flowNode.choiceNames.Clear();
			for (int num = 0; num < flowNode.choiceIds.Count; num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))))
			{
				cfg.common.Text text3 = ((TbPhoneText)(((Tables)(CfgManager.tables)).TbPhoneText)).GetOrDefault((flowNode.choiceIds[num]));
				flowNode.choiceNames.Add((text3 != null) ? Lang.GetPhoneText((flowNode.choiceIds[num]), (((byte)(0))) != 0) : flowNode.choiceIds[num].ToString());
				List<FlowOutput> outSelectionFlows2 = flowNode.outSelectionFlows;
				string text4 = flowNode.choiceNames[num];
				string text5 = flowNode.choiceIds[num].ToString();
				TraceRt.ViewEnter((269583251));
				FlowOutput item2 = ((FlowNode)(flowNode)).AddFlowOutput((string)(text4), (string)(text5));
				TraceRt.ViewExit();
				outSelectionFlows2.Add(item2);
			}
		}

		public override void OnGraphStarted(T flowNode)
		{
			flowNode.eventDispatcherComp = ((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>();
		}

		public override FlowNode GetSimulatedNextNode(T flowNode)
		{
			return PhoneSkipHelper.GetSkipDefaultNextNode((FlowNode)(flowNode));
		}

		public override void OnGraphStoped(T flowNode)
		{
			OnNodeFinish(flowNode, (byte)(1) != 0);
		}

		[AsyncStateMachine(typeof(SendPhoneMsgNodeHandler<>.<ExecAsync>d__4))]
		protected unsafe override ETTask ExecAsync(Flow flow, T node)
		{
			<ExecAsync>d__4 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.flow = flow;
			stateMachine.node = node;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		protected abstract void OnFillSendChatData(T node, ChatItemData chatItemData);

		private static PhoneDirectory ResolveTeamGroupDynamicMemberCfg(int cfgPos)
		{
			if (cfgPos <= ExprUtility.Multiply((-1691519837), (0)))
			{
				return null;
			}
			int num = ExprUtility.Subtract((cfgPos), (1));
			IStoryDataProvider storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
			if (storyDataProvider == null)
			{
				return null;
			}
			int num2 = (int)((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((num));
			int num3 = ((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetPhoneId((num2));
			if (num3 <= 0)
			{
				return null;
			}
			return ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((num3));
		}

		private static bool IsFriendInGroup(T node)
		{
			PhoneDirectory phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((node.senderID));
			if (phoneDirectory == null || ((PhoneDirectory)(phoneDirectory)).Type != (DirectoryType)2)
			{
				return (byte)(1) != 0;
			}
			int num;
			if (node.isDynamicFriend)
			{
				PhoneDirectory phoneDirectory2 = ResolveTeamGroupDynamicMemberCfg(node.friendID);
				num = ((phoneDirectory2 != null) ? ((PhoneDirectory)(phoneDirectory2)).ID : (0));
			}
			else
			{
				num = node.friendID;
			}
			if (num <= 0)
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			return PhoneGroupMemberBridge.IsContactInGroup((node.senderID), (num));
		}

		protected virtual bool WaitExternalContinue(T node)
		{
			return (byte)(0) != 0;
		}

		protected bool ReviewBlockIfUnreachable(T node, FlowOutput pin)
		{
			Story story = ((Node)(node)).GraphAgent<Story>();
			StoryReviewSession storyReviewSession = ((story != null) ? ((Story)(story)).ReviewSession : null);
			if (storyReviewSession == null || ((StoryReviewSession)(storyReviewSession)).IsAdditionStory)
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			if (pin == null || ((StoryReviewSession)(storyReviewSession)).IsPinReachable((FlowOutput)(pin)))
			{
				return (byte)(0) != 0;
			}
			Log.LogError((string)("[StoryReview]手机剧情引脚不可达，拦截推进并结束剧情。storyId:{0} node:{1} nodeIndex:{2}"), (((Story)(story)).StoryId), (string)(node.GetType().Name), (((AScriptBase)(node)).NodeIndex));
			StoryComponent storyComponent = ((Entity)(story)).GetParent<StoryComponent>();
			if (storyComponent != null)
			{
				((StoryComponent)(storyComponent)).StopStoryForReviewAbort((Story)(story));
			}
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		protected void ContinueFromExternal(T node)
		{
			if (!ReviewBlockIfUnreachable(node, node.output))
			{
				OnNodeFinish(node, (byte)(0) != 0);
				FlowOutput output = node.output;
				Flow cachedFlow = node.cachedFlow;
				TraceRt.ViewEnter((1950952572 ^ 0x6E8DB8BF));
				((FlowOutput)(output)).Call((cachedFlow));
				TraceRt.ViewExit();
			}
		}

		private void OnNodeFinish(T node, bool stopped = false)
		{
			((EventDispatcherComponent)(node.eventDispatcherComp)).UnRegisterEvent((Action<Evt_OnChoiceSelected>)(new Action<Evt_OnChoiceSelected>(node.OnChoiceSelected)));
			((EventDispatcherComponent)(node.eventDispatcherComp)).UnRegisterEvent((Action<Evt_SendChatInfoToFriend>)(node._onNextMsgHandler));
			((EventDispatcherComponent)(node.eventDispatcherComp)).UnRegisterEvent((Action<Evt_CurDirectoryIdChange>)(node._onCurDirectoryIdChangeHandler));
			Story story = ((Node)(node)).GraphAgent<Story>();
			int num = ((Story)(story)).StoryId;
			System.Type typeFromHandle = typeof(T);
			TraceRt.ViewEnter((534183174));
			string text = ((Node)(node)).name;
			TraceRt.ViewExit();
			Log.LogInfo((string)("SendPhoneMsgNode OnNodeFinish storyID={0} {1}-{2}"), (num), (System.Type)(typeFromHandle), (string)(text));
		}

		public void OnCurDirectoryIdChange(T node, Evt_CurDirectoryIdChange param)
		{
			bool flag = ((param.CurDirectoryId == node.senderID) ? ((byte)(1) != 0) : (param.CurDirectoryId == node.toID));
			Log.LogInfo((string)("OnCurDirectoryIdChange {0} {1} bPhoneMsgUIOpen={2} choiceIds.Count={3}"), (node.waitingSenderUIOpenID), (param.CurDirectoryId), ((flag ? ((byte)1) : ((byte)0))) != 0, (node.choiceIds.Count));
			if (ExprUtility.And(((node.choiceIds.Count == 0) ? 1 : 0), (flag ? 1 : 0)) != 0)
			{
				node.waitingSenderUIOpenID = -1;
				if (!WaitExternalContinue(node) && !ReviewBlockIfUnreachable(node, node.output))
				{
					OnNodeFinish(node, (byte)(0) != 0);
					FlowOutput output = node.output;
					Flow cachedFlow = node.cachedFlow;
					TraceRt.ViewEnter((ExprUtility.Add((704432635), (-382020995))));
					((FlowOutput)(output)).Call((cachedFlow));
					TraceRt.ViewExit();
				}
			}
		}

		public void OnNextMsg(T node, Evt_SendChatInfoToFriend param)
		{
			if (node == null)
			{
				return;
			}
			Scene scene = ((Node)(node)).ClientScene();
			StoryComponent storyComponent = ((scene != null) ? ((Entity)(scene)).GetComponent<StoryComponent>() : null);
			if (storyComponent == null)
			{
				return;
			}
			TraceRt.ViewEnter((267496874));
			StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetOrAddComponent<StoryPhoneComponent>();
			TraceRt.ViewExit();
			int num = ((BindableProperty<int>)(((StoryPhoneComponent)(storyPhoneComponent)).CurDirectoryId)).Value;
			Story story = ((Node)(node)).GraphAgent<Story>();
			if (((num == node.senderID) ? (1) : ((num == node.toID) ? 1 : 0)) == 0)
			{
				System.Type typeFromHandle = typeof(T);
				TraceRt.ViewEnter((252627974));
				string text = ((Node)(node)).name;
				TraceRt.ViewExit();
				Log.LogInfo((string)("{0}-{1} bPhoneMsgUIOpen=false, nextMsg() return, storyID={2}"), (System.Type)(typeFromHandle), (string)(text), ((story != null) ? new int?(((Story)(story)).StoryId) : ((int?)null)));
				return;
			}
			int selectIdx = param.SelectIdx;
			if (selectIdx >= ExprUtility.Multiply((-1691519837), (0)) && selectIdx < node.outSelectionFlows.Count)
			{
				StoryReviewSession storyReviewSession = ((story != null) ? ((Story)(story)).ReviewSession : null);
				if (storyReviewSession != null && !((StoryReviewSession)(storyReviewSession)).IsAdditionStory && !((StoryReviewSession)(storyReviewSession)).IsPinReachable((FlowOutput)(node.outSelectionFlows[selectIdx])))
				{
					int? num2 = ((story != null) ? new int?(((Story)(story)).StoryId) : ((int?)null));
					TraceRt.ViewEnter((94495034));
					string text2 = ((Node)(node)).name;
					TraceRt.ViewExit();
					Log.LogInfo((string)("[StoryReview]玩家选择了不可达选项，表现已完成，直接结束当前手机剧情。storyId:{0} node:{1} selectIdx:{2}"), (num2), (string)(text2), (selectIdx));
					if (story != null)
					{
						StoryComponent storyComponent2 = ((Entity)(story)).GetParent<StoryComponent>();
						if (storyComponent2 != null)
						{
							((StoryComponent)(storyComponent2)).StopStoryForReviewAbort((Story)(story));
						}
					}
				}
				else
				{
					if (node.senderID == PhoneCommon.SelfId)
					{
						((StoryComponent)(storyComponent)).SetPhoneStoryStatus((((Story)(story)).StoryId), (EPhoneStoryStatus)(2));
					}
					Log.LogInfo((string)("{0} selectMsgIdx={1}"), (System.Type)(typeof(T)), (selectIdx));
					OnNodeFinish(node, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
					FlowOutput flowOutput = node.outSelectionFlows[selectIdx];
					Flow cachedFlow = node.cachedFlow;
					TraceRt.ViewEnter((526459902));
					((FlowOutput)(flowOutput)).Call((cachedFlow));
					TraceRt.ViewExit();
				}
			}
			else
			{
				System.Type typeFromHandle2 = typeof(T);
				TraceRt.ViewEnter((415354399));
				string text3 = ((Node)(node)).name;
				TraceRt.ViewExit();
				Log.LogError((string)("{0}-{1} selectMsgIdx={2} invalid, outSelectionFlows.Count={3} storyID={4}"), (System.Type)(typeFromHandle2), (string)(text3), (selectIdx), (node.outSelectionFlows.Count), ((story != null) ? new int?(((Story)(story)).StoryId) : ((int?)null)));
			}
		}
	}
}
