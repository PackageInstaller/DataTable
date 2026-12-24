namespace VGame.FunctionView
{
	public class SendPhoneJoinGroupNodeHandler : AExecTriggerNodeHandler<SendPhoneJoinGroupNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SendPhoneJoinGroupNode node;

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
					int num2 = ((num != 0) ? 10 : 18);
					ETTask eTTask = default;
					PhoneDirectory phoneDirectory3 = default;
					int num3 = default;
					ChatItemData chatItemData6 = default;
					ChatItemData chatItemData8 = default;
					string text = default;
					cfg.common.Text text3 = default;
					int num4 = default;
					JoinGroupMessageData joinGroupMessageData = default;
					StoryComponent storyComponent = default;
					PhoneDirectory phoneDirectory = default;
					PhoneDirectory phoneDirectory2 = default;
					ChatItemData chatItemData2 = default;
					ChatItemData chatItemData3 = default;
					PhoneTxt phoneMsg = default;
					while (true)
					{
						ChatItemData chatItemData5;
						ChatItemData chatItemData7;
						PhoneTxt phoneTxt;
						switch (num2)
						{
						case 13:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)(node.delaySeconds * 474423589)), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_05b0;
						case 14:
							if (((PhoneDirectory)(phoneDirectory3)).Type != (DirectoryType)(1))
							{
								num2 = 30;
								continue;
							}
							goto IL_02b9;
						case 6:
							if (num3 > 0)
							{
								num2 = 15;
								continue;
							}
							goto IL_020e;
						case 28:
						{
							chatItemData5 = chatItemData6;
							chatItemData7 = chatItemData8;
							int num6 = num3;
							TraceRt.ViewEnter((369851852));
							phoneTxt = (PhoneTxt)(num6);
							TraceRt.ViewExit();
							goto IL_0a7f;
						}
						case 0:
							text = null;
							if (!((cfg.common.Text)(text3)).Zh.Contains("{GroupMember}"))
							{
								num2 = 31;
								continue;
							}
							goto IL_02a1;
						case 12:
							if (num4 > 0)
							{
								num2 = 20;
								continue;
							}
							goto IL_037f;
						case 9:
						{
							chatItemData5 = chatItemData6;
							chatItemData7 = chatItemData8;
							string text2 = text;
							TraceRt.ViewEnter((39449575));
							phoneTxt = (PhoneTxt)(string)(text2);
							TraceRt.ViewExit();
							goto IL_0a7f;
						}
						case 4:
							num2 = (SendPhoneJoinGroupNodeHandler.IsJoinMemberAlreadyInGroup((SendPhoneJoinGroupNode)(node)) ? 8 : 7);
							continue;
						case 2:
							if (((JoinGroupMessageData)(joinGroupMessageData)).SystemMessageID > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 29;
								continue;
							}
							goto IL_076c;
						case 24:
							joinGroupMessageData = PhoneMessageConditionBridge.ParseContentByMessageGroupId<JoinGroupMessageData>((node.messageGroupID), (node.GroupId));
							if (joinGroupMessageData != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0a53;
						case 3:
							if (((JoinGroupMessageData)(joinGroupMessageData)).JoinMessageID > 0)
							{
								num2 = 23;
								continue;
							}
							goto IL_0a53;
						case 19:
						{
							StoryComponent storyComponent2 = storyComponent;
							TraceRt.ViewEnter((516537826));
							StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent2)).GetOrAddComponent<StoryPhoneComponent>();
							TraceRt.ViewExit();
							((StoryPhoneComponent)(storyPhoneComponent)).CurrentPhoneNode = (Node)(node);
							goto IL_02e6;
						}
						case 25:
							text = ((cfg.common.Text)(text3)).Zh.Replace("{GroupMember}", ((PhoneDirectory)(phoneDirectory)).Name).Replace("{JoinMember}", ((PhoneDirectory)(phoneDirectory2)).Name);
							goto IL_0760;
						default:
						{
							ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene4 = YIUIComponent.ClientScene;
							Evt_CloseFullScreenBlockUI evt_CloseFullScreenBlockUI = new Evt_CloseFullScreenBlockUI((EUILayer)(0));
							TraceRt.ViewEnter((135322682));
							((ET.EventSystem)(eventSystem4)).Publish((Scene)(clientScene4), (evt_CloseFullScreenBlockUI));
							TraceRt.ViewExit();
							storyComponent = ((Entity)(((Node)(node)).ClientScene())).GetComponent<StoryComponent>();
							if (storyComponent != null)
							{
								num2 = 19;
								continue;
							}
							goto IL_02e6;
						}
						case 22:
							text3 = ((TbPhoneText)(((Tables)(CfgManager.tables)).TbPhoneText)).GetOrDefault((num3));
							if (text3 != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_020e;
						case 15:
							phoneDirectory3 = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((node.GroupId));
							phoneDirectory = SendPhoneJoinGroupNodeHandler.ResolveMemberCfg((node.GroupMemberId), ((node.IsDynamicGroupMember ? ((byte)1) : ((byte)0))) != 0);
							phoneDirectory2 = SendPhoneJoinGroupNodeHandler.ResolveMemberCfg((node.JoinMemberId), ((node.IsDynamicJoinMember ? ((byte)1) : ((byte)0))) != 0);
							if (phoneDirectory3 != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_020e;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_0295;
						case 31:
							if (((cfg.common.Text)(text3)).Zh.Contains("{JoinMember}"))
							{
								goto IL_02a1;
							}
							goto IL_0760;
						case 30:
							if (((PhoneDirectory)(phoneDirectory3)).Type != (DirectoryType)2)
							{
								goto IL_020e;
							}
							goto IL_02b9;
						case 7:
							if (node.delaySeconds > 1913848805)
							{
								num2 = 13;
								continue;
							}
							goto IL_0295;
						case 11:
						{
							ulong iD2 = ((Node)(node)).GetUID64();
							ChatItemData chatItemData11 = new ChatItemData
							{
								directory = new DirectoryFriend
								{
									DirectoryId = node.GroupId,
									FriendId = node.GroupId,
									To = PhoneCommon.SelfId
								},
								ID = iD2,
								IsRead = ((byte)(1) != 0),
								ItemType = (ChatItemType)(4)
							};
							if (text != null)
							{
								chatItemData8 = chatItemData11;
								chatItemData6 = chatItemData11;
								num2 = 9;
							}
							else
							{
								chatItemData8 = chatItemData11;
								chatItemData6 = chatItemData11;
								num2 = 28;
							}
							continue;
						}
						case 23:
							num4 = ((JoinGroupMessageData)(joinGroupMessageData)).JoinMessageID;
							goto IL_0a53;
						case 21:
						{
							ulong iD = ((Node)(node)).GetUID64();
							ChatItemData chatItemData9 = new ChatItemData
							{
								directory = new DirectoryFriend
								{
									DirectoryId = node.GroupId,
									FriendId = node.JoinMemberId,
									To = PhoneCommon.SelfId
								},
								ID = iD,
								IsRead = ((byte)(1) != 0),
								ItemType = (ChatItemType)ExprUtility.Multiply((-1691519837), (0))
							};
							int num5 = num4;
							TraceRt.ViewEnter((335879572));
							PhoneTxt phoneMsg2 = (PhoneTxt)(num5);
							TraceRt.ViewExit();
							chatItemData9.PhoneMsg = phoneMsg2;
							ChatItemData chatItemData10 = chatItemData9;
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene3 = YIUIComponent.ClientScene;
							Evt_SendChatInfoToMe evt_SendChatInfoToMe2 = new Evt_SendChatInfoToMe
							{
								chatInfo = new ChatInfo
								{
									chatItemData = chatItemData10,
									chatOptionItemDatas = new List<ChatOptionItemData>(),
									OptionsDelayMS = ExprUtility.Multiply((-1691519837), (0))
								}
							};
							TraceRt.ViewEnter((213443360));
							((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (evt_SendChatInfoToMe2));
							TraceRt.ViewExit();
							goto IL_037f;
						}
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 18:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05b0;
						case 26:
							if (node.showUITip)
							{
								num2 = 6;
								continue;
							}
							goto IL_020e;
						case 8:
						{
							Log.LogWarning((string)(ZString.Format((string)("[SendPhoneJoinGroupNodeHandler] 加入成员已在群聊中，跳过加入操作: GroupId={0}, JoinMemberId={1}, IsDynamic={2}"), (node.GroupId), (node.JoinMemberId), ((node.IsDynamicJoinMember ? ((byte)1) : ((byte)0))) != 0)));
							FlowOutput output2 = node.output;
							Flow flow2 = this.flow;
							TraceRt.ViewEnter((384342685));
							((FlowOutput)(output2)).Call((flow2));
							TraceRt.ViewExit();
							break;
						}
						case 17:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_PhoneJoinGroup evt_PhoneJoinGroup = new Evt_PhoneJoinGroup
							{
								GroupId = node.GroupId,
								GroupMemberId = node.GroupMemberId,
								GroupMemberIsDynamic = node.IsDynamicGroupMember,
								JoinMemberId = node.JoinMemberId,
								JoinMemberIsDynamic = node.IsDynamicJoinMember
							};
							TraceRt.ViewEnter((713055608 ^ 0x3CEAB027));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_PhoneJoinGroup));
							TraceRt.ViewExit();
							Log.LogInfo((string)(ZString.Format((string)("[SendPhoneJoinGroupNodeHandler] 发布加入群聊事件: GroupId={0}, JoinMemberId={1}, IsDynamic={2}"), (node.GroupId), (node.JoinMemberId), ((node.IsDynamicJoinMember ? ((byte)1) : ((byte)0))) != 0)));
							num3 = node.tipTextId;
							num4 = node.joinMemberMsgId;
							if (node.useMessageGroup)
							{
								num2 = 24;
								continue;
							}
							goto IL_0a53;
						}
						case 20:
							if (SendPhoneJoinGroupNodeHandler.ResolveMemberCfg((node.JoinMemberId), ((node.IsDynamicJoinMember ? ((byte)1) : ((byte)0))) != 0) != null)
							{
								num2 = 21;
								continue;
							}
							goto IL_037f;
						case 27:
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
							TraceRt.ViewEnter((220432758));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SendChatInfoToMe));
							TraceRt.ViewExit();
							Log.LogInfo((string)(ZString.Format((string)("[SendPhoneJoinGroupNodeHandler] 发送系统消息: {0}"), (string)(text))));
							goto IL_020e;
						}
						case 29:
							num3 = ((JoinGroupMessageData)(joinGroupMessageData)).SystemMessageID;
							goto IL_076c;
						case 5:
							{
								FlowOutput output = node.output;
								Flow flow = this.flow;
								TraceRt.ViewEnter((52116556));
								((FlowOutput)(output)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_020e:
							num2 = 12;
							continue;
							IL_02b9:
							if (phoneDirectory != null && phoneDirectory2 != null)
							{
								num2 = 22;
								continue;
							}
							goto IL_020e;
							IL_037f:
							num2 = 5;
							continue;
							IL_0295:
							num2 = 17;
							continue;
							IL_02a1:
							num2 = 25;
							continue;
							IL_0760:
							num2 = 11;
							continue;
							IL_02e6:
							num2 = 4;
							continue;
							IL_0a7f:
							phoneMsg = phoneTxt;
							chatItemData3 = chatItemData7;
							chatItemData2 = chatItemData5;
							num2 = 27;
							continue;
							IL_0a53:
							num2 = 26;
							continue;
							IL_05b0:
							num2 = 1;
							continue;
							IL_076c:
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
						goto __obf_state_238_default;
			__obf_state_238_default:
				if (cfgPos <= 0)
				{
					return null;
				}
				goto __obf_state_238_3;
			__obf_state_238_2:
				{
					int num4 = (int)((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((num3));
					num2 = ((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetPhoneId((num4));
					if (num2 <= 0)
					{
						return null;
					}
					goto __obf_state_238_0;
				}
			__obf_state_238_3:
				num3 = cfgPos - (1);
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider == null)
				{
					return null;
				}
				goto __obf_state_238_2;
			__obf_state_238_0:
				return ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((num2));


		}

		private static PhoneDirectory ResolveMemberCfg(int memberId, bool isDynamic)
		{
			return ((!isDynamic) ? 1 : 0) switch
			{
				1 => ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((memberId)), 
				_ => SendPhoneJoinGroupNodeHandler.ResolveTeamGroupDynamicMemberCfg((memberId)), 
			};
		}

		private static bool IsJoinMemberAlreadyInGroup(SendPhoneJoinGroupNode node)
		{
			int num = 5;
			int num2 = default;
			int num3 = default;
			PhoneDirectory phoneDirectory = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 3:
					num2 = num3;
					goto IL_00ca;
				default:
					num = ((!node.IsDynamicJoinMember) ? 1 : 7);
					break;
				case 2:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ff;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					phoneDirectory = SendPhoneJoinGroupNodeHandler.ResolveTeamGroupDynamicMemberCfg((node.JoinMemberId));
					num = ((phoneDirectory == null) ? 2 : 8);
					break;
				case 8:
					num4 = ((PhoneDirectory)(phoneDirectory)).ID;
					goto IL_00ff;
				case 0:
					num = ((num2 > 0) ? 4 : 6);
					break;
				case 1:
					num2 = node.JoinMemberId;
					goto IL_00ca;
				case 4:
					{
						return PhoneGroupMemberBridge.IsContactInGroup((node.GroupId), (num2));
					}
					IL_00ff:
					num3 = num4;
					num = 3;
					break;
					IL_00ca:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, SendPhoneJoinGroupNode node)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SendPhoneJoinGroupNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
