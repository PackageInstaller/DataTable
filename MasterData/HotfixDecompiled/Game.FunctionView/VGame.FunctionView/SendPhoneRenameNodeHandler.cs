namespace VGame.FunctionView
{
	public class SendPhoneRenameNodeHandler : AExecTriggerNodeHandler<SendPhoneRenameNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SendPhoneRenameNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 7 : 15);
					cfg.common.Text text2 = default;
					int num3 = default;
					ETTask eTTask = default;
					int num5 = default;
					RenameGroupMemberMessageData renameGroupMemberMessageData = default;
					StoryComponent storyComponent2 = default;
					PhoneDirectory phoneDirectory = default;
					cfg.common.Text text4 = default;
					ChatItemData chatItemData7 = default;
					ChatItemData chatItemData6 = default;
					PhoneTxt phoneMsg = default;
					string text = default;
					ChatItemData chatItemData2 = default;
					ChatItemData chatItemData4 = default;
					while (true)
					{
						ChatItemData chatItemData;
						ChatItemData chatItemData3;
						PhoneTxt phoneTxt;
						switch (num2)
						{
						case 1:
							text2 = ((TbPhoneText)(((Tables)(CfgManager.tables)).TbPhoneText)).GetOrDefault((num3));
							if (text2 != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0461;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 16:
							num5 = ((RenameGroupMemberMessageData)(renameGroupMemberMessageData)).RenameID;
							num3 = ((RenameGroupMemberMessageData)(renameGroupMemberMessageData)).SystemMessageID;
							goto IL_05ce;
						case 18:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CloseFullScreenBlockUI evt_CloseFullScreenBlockUI = new Evt_CloseFullScreenBlockUI((EUILayer)(0));
							TraceRt.ViewEnter((408741344));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseFullScreenBlockUI));
							TraceRt.ViewExit();
							storyComponent2 = ((Entity)(((Node)(node)).ClientScene())).GetComponent<StoryComponent>();
							if (storyComponent2 != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0594;
						}
						case 8:
							if (node.msgDelayMS > 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_0641;
						case 3:
							if (((cfg.common.Text)(text2)).Zh.Contains("{JoinMember}"))
							{
								goto IL_0394;
							}
							goto IL_0661;
						case 19:
							num5 = node.RenameId;
							num3 = node.tipTextId;
							if (node.useMessageGroup)
							{
								num2 = 21;
								continue;
							}
							goto IL_05ce;
						case 12:
							phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((node.GroupId));
							text4 = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((num5));
							if (phoneDirectory != null && text4 != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0461;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0635;
						case 17:
						{
							ChatItemData chatItemData8 = chatItemData7;
							chatItemData6.PhoneMsg = phoneMsg;
							ChatItemData chatItemData9 = chatItemData8;
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene3 = YIUIComponent.ClientScene;
							Evt_SendChatInfoToMe evt_SendChatInfoToMe = new Evt_SendChatInfoToMe
							{
								chatInfo = new ChatInfo
								{
									chatItemData = chatItemData9,
									chatOptionItemDatas = new List<ChatOptionItemData>(),
									OptionsDelayMS = 0
								}
							};
							TraceRt.ViewEnter((409416534));
							((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (evt_SendChatInfoToMe));
							TraceRt.ViewExit();
							Log.LogInfo((string)(ZString.Format((string)("[SendPhoneRenameNodeHandler] 发送系统消息: {0}"), (string)(text))));
							goto IL_0461;
						}
						case 4:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((node.msgDelayMS), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0635;
						case 0:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_PhoneRename evt_PhoneRename = new Evt_PhoneRename
							{
								RenameId = num5,
								GroupId = node.GroupId
							};
							TraceRt.ViewEnter((161856933));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_PhoneRename));
							TraceRt.ViewExit();
							if (node.showUITip)
							{
								num2 = 14;
								continue;
							}
							goto IL_0461;
						}
						case 21:
							renameGroupMemberMessageData = PhoneMessageConditionBridge.ParseContentByMessageGroupId<RenameGroupMemberMessageData>((node.messageGroupID), (node.GroupId));
							if (renameGroupMemberMessageData != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_05ce;
						case 14:
							if (num3 > 0)
							{
								num2 = 12;
								continue;
							}
							goto IL_0461;
						case 6:
							text = ((cfg.common.Text)(text2)).Zh.Replace("{GroupMember}", ((PhoneDirectory)(phoneDirectory)).Name).Replace("{ChangeName}", ((cfg.common.Text)(text4)).Zh);
							goto IL_0661;
						case 10:
						{
							chatItemData = chatItemData2;
							chatItemData3 = chatItemData4;
							int num4 = num3;
							TraceRt.ViewEnter((46955555));
							phoneTxt = (PhoneTxt)(num4);
							TraceRt.ViewExit();
							goto IL_0701;
						}
						case 20:
							((ETTask)(eTTask)).GetResult();
							goto IL_0641;
						case 13:
						{
							ulong iD = ((Node)(node)).GetUID64();
							ChatItemData chatItemData5 = new ChatItemData
							{
								directory = new DirectoryFriend
								{
									DirectoryId = node.GroupId,
									FriendId = node.GroupId,
									To = PhoneCommon.SelfId
								},
								ID = iD,
								IsRead = ((byte)(1) != 0),
								ItemType = (ChatItemType)(4)
							};
							if (text != null)
							{
								chatItemData4 = chatItemData5;
								chatItemData2 = chatItemData5;
								num2 = 9;
							}
							else
							{
								chatItemData4 = chatItemData5;
								chatItemData2 = chatItemData5;
								num2 = 10;
							}
							continue;
						}
						case 9:
						{
							chatItemData = chatItemData2;
							chatItemData3 = chatItemData4;
							string text3 = text;
							TraceRt.ViewEnter((80838358));
							phoneTxt = (PhoneTxt)(string)(text3);
							TraceRt.ViewExit();
							goto IL_0701;
						}
						case 11:
							text = null;
							if (!((cfg.common.Text)(text2)).Zh.Contains("{GroupMember}"))
							{
								num2 = 3;
								continue;
							}
							goto IL_0394;
						default:
							if (!((FlowNode)(node)).isPreparing)
							{
								num2 = 18;
								continue;
							}
							break;
						case 2:
						{
							StoryComponent storyComponent = storyComponent2;
							TraceRt.ViewEnter((278022485));
							StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetOrAddComponent<StoryPhoneComponent>();
							TraceRt.ViewExit();
							((StoryPhoneComponent)(storyPhoneComponent)).CurrentPhoneNode = (Node)(node);
							Log.LogInfo((string)(ZString.Format((string)("[SendPhoneRenameNodeHandler] 设置 CurrentPhoneNode: skipAsDefault={0}"), ((node.skipAsDefault ? ((byte)1) : ((byte)0))) != 0)));
							goto IL_0594;
						}
						case 22:
							{
								FlowOutput output = node.output;
								Flow flow = this.flow;
								TraceRt.ViewEnter((34289715));
								((FlowOutput)(output)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_0394:
							num2 = 6;
							continue;
							IL_0661:
							num2 = 13;
							continue;
							IL_0701:
							phoneMsg = phoneTxt;
							chatItemData6 = chatItemData3;
							chatItemData7 = chatItemData;
							num2 = 17;
							continue;
							IL_0641:
							num2 = 19;
							continue;
							IL_0461:
							num2 = 22;
							continue;
							IL_0594:
							num2 = 8;
							continue;
							IL_0635:
							num2 = 20;
							continue;
							IL_05ce:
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

		[AsyncStateMachine(typeof(<ExecAsync>d__0))]
		protected unsafe override ETTask ExecAsync(Flow flow, SendPhoneRenameNode node)
		{
			<ExecAsync>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SendPhoneRenameNodeHandler.<ExecAsync>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
