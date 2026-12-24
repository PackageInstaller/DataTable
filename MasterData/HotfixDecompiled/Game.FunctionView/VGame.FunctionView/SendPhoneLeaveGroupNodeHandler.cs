namespace VGame.FunctionView
{
	public class SendPhoneLeaveGroupNodeHandler : AExecTriggerNodeHandler<SendPhoneLeaveGroupNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SendPhoneLeaveGroupNode node;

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
					int num2 = ((num != 0) ? 12 : 15);
					ChatItemData chatItemData7 = default;
					ChatItemData chatItemData6 = default;
					int num3 = default;
					LeaveGroupMessageData leaveGroupMessageData = default;
					PhoneDirectory phoneDirectory2 = default;
					PhoneDirectory phoneDirectory = default;
					string text = default;
					cfg.common.Text text2 = default;
					ETTask eTTask = default;
					StoryComponent storyComponent2 = default;
					ChatItemData chatItemData2 = default;
					ChatItemData chatItemData3 = default;
					PhoneTxt phoneMsg = default;
					while (true)
					{
						ChatItemData chatItemData9;
						ChatItemData chatItemData8;
						PhoneTxt phoneTxt;
						switch (num2)
						{
						case 18:
						{
							chatItemData9 = chatItemData7;
							chatItemData8 = chatItemData6;
							int num4 = num3;
							TraceRt.ViewEnter((454761823));
							phoneTxt = (PhoneTxt)(num4);
							TraceRt.ViewExit();
							goto IL_07f3;
						}
						case 24:
							leaveGroupMessageData = PhoneMessageConditionBridge.ParseContentByMessageGroupId<LeaveGroupMessageData>((node.messageGroupID), (node.GroupId));
							if (leaveGroupMessageData != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_05ee;
						case 2:
							phoneDirectory2 = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((node.GroupId));
							phoneDirectory = SendPhoneLeaveGroupNodeHandler.ResolveMemberCfg((node.MemberId), ((node.IsDynamicMember ? ((byte)1) : ((byte)0))) != 0);
							if (phoneDirectory2 != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_06e0;
						case 14:
							num3 = ((LeaveGroupMessageData)(leaveGroupMessageData)).SystemMessageID;
							goto IL_05ee;
						case 5:
							text = null;
							if (((cfg.common.Text)(text2)).Zh.Contains("{GroupMember}"))
							{
								num2 = 21;
								continue;
							}
							goto IL_05e2;
						case 16:
							if (node.showUITip)
							{
								num2 = 22;
								continue;
							}
							goto IL_06e0;
						case 1:
							text2 = ((TbPhoneText)(((Tables)(CfgManager.tables)).TbPhoneText)).GetOrDefault((num3));
							if (text2 != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_06e0;
						case 6:
							if (((LeaveGroupMessageData)(leaveGroupMessageData)).SystemMessageID > 0)
							{
								num2 = 14;
								continue;
							}
							goto IL_05ee;
						case 25:
							if (node.delaySeconds > 1913848805)
							{
								num2 = 17;
								continue;
							}
							goto IL_0612;
						case 20:
							num2 = ((!SendPhoneLeaveGroupNodeHandler.IsLeaveMemberInGroup((SendPhoneLeaveGroupNode)(node))) ? 11 : 25);
							continue;
						case 13:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto IL_0612;
						case 17:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)(node.delaySeconds * 474423589)), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0105;
						case 9:
						{
							chatItemData9 = chatItemData7;
							chatItemData8 = chatItemData6;
							string text3 = text;
							TraceRt.ViewEnter((432408578));
							phoneTxt = (PhoneTxt)(string)(text3);
							TraceRt.ViewExit();
							goto IL_07f3;
						}
						default:
						{
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene3 = YIUIComponent.ClientScene;
							Evt_CloseFullScreenBlockUI evt_CloseFullScreenBlockUI = new Evt_CloseFullScreenBlockUI((EUILayer)(0));
							TraceRt.ViewEnter((78425058));
							((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (evt_CloseFullScreenBlockUI));
							TraceRt.ViewExit();
							storyComponent2 = ((Entity)(((Node)(node)).ClientScene())).GetComponent<StoryComponent>();
							if (storyComponent2 != null)
							{
								num2 = 23;
								continue;
							}
							goto IL_033c;
						}
						case 19:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_PhoneLeaveGroup evt_PhoneLeaveGroup = new Evt_PhoneLeaveGroup
							{
								GroupId = node.GroupId,
								MemberId = node.MemberId,
								MemberIsDynamic = node.IsDynamicMember
							};
							TraceRt.ViewEnter((120963655));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_PhoneLeaveGroup));
							TraceRt.ViewExit();
							Log.LogInfo((string)(ZString.Format((string)("[SendPhoneLeaveGroupNodeHandler] 发布退出群聊事件: GroupId={0}, MemberId={1}, IsDynamic={2}"), (node.GroupId), (node.MemberId), ((node.IsDynamicMember ? ((byte)1) : ((byte)0))) != 0)));
							num3 = node.tipTextId;
							if (node.useMessageGroup)
							{
								num2 = 24;
								continue;
							}
							goto IL_05ee;
						}
						case 11:
						{
							Log.LogError((string)(ZString.Format((string)("[SendPhoneLeaveGroupNodeHandler] 退出成员已不在群聊中，跳过退出操作: GroupId={0}, MemberId={1}, IsDynamic={2}"), (node.GroupId), (node.MemberId), ((node.IsDynamicMember ? ((byte)1) : ((byte)0))) != 0)));
							FlowOutput output2 = node.output;
							Flow flow2 = this.flow;
							TraceRt.ViewEnter((77369541));
							((FlowOutput)(output2)).Call((flow2));
							TraceRt.ViewExit();
							break;
						}
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0105;
						case 4:
							if (((PhoneDirectory)(phoneDirectory2)).Type != (DirectoryType)(1))
							{
								num2 = 8;
								continue;
							}
							goto IL_04a1;
						case 23:
						{
							StoryComponent storyComponent = storyComponent2;
							TraceRt.ViewEnter((162088986));
							StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetOrAddComponent<StoryPhoneComponent>();
							TraceRt.ViewExit();
							((StoryPhoneComponent)(storyPhoneComponent)).CurrentPhoneNode = (Node)(node);
							goto IL_033c;
						}
						case 22:
							if (num3 > 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_06e0;
						case 0:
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
								chatItemData6 = chatItemData5;
								chatItemData7 = chatItemData5;
								num2 = 9;
							}
							else
							{
								chatItemData6 = chatItemData5;
								chatItemData7 = chatItemData5;
								num2 = 18;
							}
							continue;
						}
						case 8:
							if (((PhoneDirectory)(phoneDirectory2)).Type == (DirectoryType)2)
							{
								goto IL_04a1;
							}
							goto IL_06e0;
						case 21:
							text = ((cfg.common.Text)(text2)).Zh.Replace("{GroupMember}", ((PhoneDirectory)(phoneDirectory)).Name);
							goto IL_05e2;
						case 7:
						{
							ChatItemData chatItemData = chatItemData2;
							chatItemData3.PhoneMsg = phoneMsg;
							ChatItemData chatItemData4 = chatItemData;
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_SendChatInfoToMe evt_SendChatInfoToMe = new Evt_SendChatInfoToMe
							{
								chatInfo = new ChatInfo
								{
									chatItemData = chatItemData4,
									chatOptionItemDatas = new List<ChatOptionItemData>(),
									OptionsDelayMS = 0
								}
							};
							TraceRt.ViewEnter((377623664));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SendChatInfoToMe));
							TraceRt.ViewExit();
							Log.LogInfo((string)(ZString.Format((string)("[SendPhoneLeaveGroupNodeHandler] 发送系统消息: {0}"), (string)(text))));
							goto IL_06e0;
						}
						case 3:
							{
								Log.LogInfo((string)(ZString.Format((string)("[SendPhoneLeaveGroupNodeHandler] 退出群聊: GroupId={0}"), (node.GroupId))));
								FlowOutput output = node.output;
								Flow flow = this.flow;
								TraceRt.ViewEnter((495371507));
								((FlowOutput)(output)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_06e0:
							num2 = 3;
							continue;
							IL_04a1:
							if (phoneDirectory != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_06e0;
							IL_07f3:
							phoneMsg = phoneTxt;
							chatItemData3 = chatItemData8;
							chatItemData2 = chatItemData9;
							num2 = 7;
							continue;
							IL_05ee:
							num2 = 16;
							continue;
							IL_033c:
							num2 = 20;
							continue;
							IL_05e2:
							num2 = 0;
							continue;
							IL_0105:
							num2 = 10;
							continue;
							IL_0612:
							num2 = 19;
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

		private static PhoneDirectory ResolveTeamGroupDynamicMemberCfg(int cfgPos)
		{
			IStoryDataProvider storyDataProvider = default;
			int num3 = default;
			int num2 = default;
						goto __obf_state_239_default;
			__obf_state_239_3:
				{
					int num4 = (int)((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((num3));
					num2 = ((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetPhoneId((num4));
					if (num2 > 0)
					{
						goto __obf_state_239_2;
					}
					return null;
				}
			__obf_state_239_1:
				num3 = cfgPos - (1);
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider != null)
				{
					goto __obf_state_239_3;
				}
				return null;
			__obf_state_239_default:
				if (cfgPos > 0)
				{
					goto __obf_state_239_1;
				}
				return null;
			__obf_state_239_2:
				return ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((num2));


		}

		private static PhoneDirectory ResolveMemberCfg(int memberId, bool isDynamic)
		{
			return ((!isDynamic) ? 0 : 1) switch
			{
				0 => ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((memberId)), 
				_ => SendPhoneLeaveGroupNodeHandler.ResolveTeamGroupDynamicMemberCfg((memberId)), 
			};
		}

		private static bool IsLeaveMemberInGroup(SendPhoneLeaveGroupNode node)
		{
			int num = 5;
			int num2 = default;
			PhoneDirectory phoneDirectory = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 1:
					num2 = node.MemberId;
					goto IL_0099;
				case 3:
					phoneDirectory = SendPhoneLeaveGroupNodeHandler.ResolveTeamGroupDynamicMemberCfg((node.MemberId));
					num = ((phoneDirectory != null) ? 6 : 8);
					break;
				case 0:
					num2 = num4;
					goto IL_0099;
				case 8:
					num3 = 0;
					goto IL_00e1;
				default:
					num = (node.IsDynamicMember ? 3 : 1);
					break;
				case 6:
					num3 = ((PhoneDirectory)(phoneDirectory)).ID;
					goto IL_00e1;
				case 2:
					num = ((num2 > 0) ? 4 : 7);
					break;
				case 4:
					{
						return PhoneGroupMemberBridge.IsContactInGroup((node.GroupId), (num2));
					}
					IL_0099:
					num = 2;
					break;
					IL_00e1:
					num4 = num3;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, SendPhoneLeaveGroupNode node)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SendPhoneLeaveGroupNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
