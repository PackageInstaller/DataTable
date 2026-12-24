namespace VGame.YIUI.Phone
{
	[FriendOf(typeof(YIUI_PhoneComponent))]
	[FriendOf(typeof(YIUI_PhoneComponent))]
	public static class YIUI_PhoneComponentSystem
	{
		[Event(SceneType.Client)]
		public class OnEvt_PhoneRename : AEvent<Evt_PhoneRename>
		{
			protected override void Run(Scene scene, Evt_PhoneRename evt)
			{
				((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).PhoneRename((evt));
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_PhoneLeaveGroup : AEvent<Evt_PhoneLeaveGroup>
		{
			protected override void Run(Scene scene, Evt_PhoneLeaveGroup evt)
			{
				((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).PhoneLeaveGroup((evt));
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_PhoneJoinGroup : AEvent<Evt_PhoneJoinGroup>
		{
			protected override void Run(Scene scene, Evt_PhoneJoinGroup evt)
			{
				((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).PhoneJoinGroup((evt));
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_PhoneStoryFinish : AEvent<Evt_PhoneStoryFinish>
		{
			protected override void Run(Scene scene, Evt_PhoneStoryFinish evt)
			{
				((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).PhoneStoryFinish((evt));
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_SaveChatInfoToMe : AEvent<Evt_SendChatInfoToMe>
		{
			protected override void Run(Scene scene, Evt_SendChatInfoToMe evt)
			{
				((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).OnEvt_SendChatInfoToMe((evt));
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_SaveChatInfoListToMe : AEvent<Evt_SaveChatInfoToMe>
		{
			protected override void Run(Scene scene, Evt_SaveChatInfoToMe evt)
			{
				((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).OnEvt_SendChatInfoListToMe((evt));
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_WaitMsg : AEvent<Evt_WaitMsg>
		{
			protected override void Run(Scene scene, Evt_WaitMsg evt)
			{
				((BindableProperty<WaitForMsgData>)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>().WaitMsgTimeProperty)).SetValueAndForceNotify((new WaitForMsgData
				{
					WaitInputTime = evt.WaitInputTime,
					WaitTime = evt.WaitMsgTime,
					SenderID = evt.SenderID
				}));
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_SaveDirectoryChatg : AEvent<Evt_SaveDirectoryChat>
		{
			protected override void Run(Scene scene, Evt_SaveDirectoryChat evt)
			{
				((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).SaveDirectoryChat((evt.directoryId));
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_DeletePhoneHistory : AEvent<Evt_DeletePhoneHistory>
		{
			protected override void Run(Scene scene, Evt_DeletePhoneHistory evt)
			{
				((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).DeletePhoneHistory();
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_AddPhoneMsg : AEvent<Evt_AddPhoneMsg>
		{
			protected override void Run(Scene scene, Evt_AddPhoneMsg evt)
			{
				((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).AddMsg((ChatItemData)(evt.chatItemData), (((byte)(0))) != 0);
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((PhoneConst.Play_ui_system_phone_message_send_inside), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
			}
		}

		[Event(SceneType.Client)]
		public class OnMsgChangeEvent : AEvent<Evt_MsgChange>
		{
			protected override void Run(Scene scene, Evt_MsgChange evt)
			{
				((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).OnEvt_MsgChange((evt));
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_InitPhoneImmortalHistory : AAsyncEvent<Evt_InitPhoneImmortalHistory>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num == 0) ? 3 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(((ChatDatasManager)(ChatDatasManager.Instance)).InitImmortalChatHistory())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0049;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0049;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0049:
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

			[AsyncStateMachine(typeof(<Run>d__0))]
			protected unsafe override ETTask Run(Scene scene, Evt_InitPhoneImmortalHistory evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_StoryReviewScopeEntered : AEvent<Evt_StoryReviewScopeEntered>
		{
			protected override void Run(Scene scene, Evt_StoryReviewScopeEntered evt)
			{
				int num = 0;
				YIUIComponent yIUIComponent = default;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 3:
						obj2 = ((Entity)(yIUIComponent)).GetComponent<YIUI_PhoneComponent>();
						goto IL_0054;
					case 2:
						obj2 = null;
						goto IL_0054;
					case 1:
						{
							((YIUI_PhoneComponent)(obj)).CaptureReviewGroupRuntime();
							return;
						}
						IL_0054:
						obj = obj2;
						num = 1;
						continue;
					}
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 2;
					}
					else
					{
						yIUIComponent = instance;
						num = 3;
					}
				}
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_StoryReviewScopeExited : AEvent<Evt_StoryReviewScopeExited>
		{
			protected override void Run(Scene scene, Evt_StoryReviewScopeExited evt)
			{
				int num = 0;
				YIUIComponent yIUIComponent = default;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 1:
						obj2 = null;
						goto IL_0068;
					case 3:
						obj2 = ((Entity)(yIUIComponent)).GetComponent<YIUI_PhoneComponent>();
						goto IL_0068;
					case 2:
						{
							((YIUI_PhoneComponent)(obj)).OnStoryReviewExited();
							return;
						}
						IL_0068:
						obj = obj2;
						num = 2;
						continue;
					}
					((ChatDatasManager)(ChatDatasManager.Instance)).OnStoryReviewExited();
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 1;
					}
					else
					{
						yIUIComponent = instance;
						num = 3;
					}
				}
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_StoryLogicGroupEndedClearPhone : AEvent<Evt_StoryLogicGroupEnded>
		{
			protected override void Run(Scene scene, Evt_StoryLogicGroupEnded evt)
			{
				int num = 8;
				YIUIComponent yIUIComponent = default;
				Scene scene2 = default;
				EPhoneStoryStatus status = default;
				StoryComponent storyComponent = default;
				object obj2 = default;
				object obj = default;
				while (true)
				{
					object obj4;
					object obj3;
					switch (num)
					{
					case 11:
						obj4 = null;
						goto IL_01c0;
					default:
						if (PhoneStorageContextUtil.IsInStoryReviewScope())
						{
							return;
						}
						num = 2;
						break;
					case 5:
						obj4 = ((Entity)(yIUIComponent)).GetComponent<YIUI_PhoneComponent>();
						goto IL_01c0;
					case 1:
					{
						Scene clientScene = YIUIComponent.ClientScene;
						if (clientScene == null)
						{
							scene2 = clientScene;
							num = 10;
						}
						else
						{
							scene2 = clientScene;
							num = 9;
						}
						break;
					}
					case 10:
						obj3 = null;
						goto IL_0199;
					case 9:
						obj3 = ((Entity)(scene2)).GetComponent<StoryComponent>();
						goto IL_0199;
					case 7:
						if (status != (EPhoneStoryStatus)(4))
						{
							return;
						}
						goto IL_00bd;
					case 6:
					{
						Log.LogInfo((string)("【{0}】 养成外剧情组结束，清除临时聊天记录 logicId {1} completed {2}"), (string)("ChatDatasManager"), (evt.LogicID), ((evt.Completed ? ((byte)1) : ((byte)0))) != 0);
						YIUIComponent instance = YIUIComponent.Instance;
						if (instance == null)
						{
							yIUIComponent = instance;
							num = 11;
						}
						else
						{
							yIUIComponent = instance;
							num = 5;
						}
						break;
					}
					case 4:
						if (((ChatDatasManager)(ChatDatasManager.Instance)).DropTransientLocalMessages())
						{
							num = 6;
							break;
						}
						return;
					case 3:
						status = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo().Status;
						if (status != EPhoneStoryStatus.None)
						{
							num = 7;
							break;
						}
						goto IL_00bd;
					case 12:
						storyComponent = (StoryComponent)obj2;
						if (storyComponent != null)
						{
							num = 3;
							break;
						}
						goto IL_00bd;
					case 2:
						if (PhoneStorageContextUtil.GetCultivationScriptId() <= 0)
						{
							num = 1;
							break;
						}
						return;
					case 0:
						{
							((YIUI_PhoneComponent)(obj)).ClearTransientPhoneData();
							return;
						}
						IL_0199:
						obj2 = obj3;
						num = 12;
						break;
						IL_01c0:
						obj = obj4;
						num = 0;
						break;
						IL_00bd:
						num = 4;
						break;
					}
				}
			}
		}

		[Event(SceneType.Client)]
		public class OnEvt_SaveHistory : AEvent<Evt_SavePhoneHistory>
		{
			protected override void Run(Scene scene, Evt_SavePhoneHistory evt)
			{
				EPhoneStoryStatus status = default;
				StoryComponent storyComponent = default;
				YIUI_PhoneComponent yIUI_PhoneComponent = default;
								goto __obf_state_430_default;
				__obf_state_430_5:
					if (status != (EPhoneStoryStatus)(4))
					{
						return;
					}
					goto IL_0053;
				__obf_state_430_default:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						return;
					}
					goto __obf_state_430_2;
				__obf_state_430_2:
					status = ((StoryComponent)(storyComponent)).GetPhoneStoryInfo().Status;
					if (status != EPhoneStoryStatus.None)
					{
						goto __obf_state_430_5;
					}
					goto IL_0053;
				__obf_state_430_0:
					yIUI_PhoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
					((YIUI_PhoneComponent)(yIUI_PhoneComponent)).RemoveChatOptionItemDatas();
					((YIUI_PhoneComponent)(yIUI_PhoneComponent)).ClearChatInfo();
					((YIUI_PhoneComponent)(yIUI_PhoneComponent)).ClearRedPoint();
					if (yIUI_PhoneComponent != null)
					{
						goto __obf_state_430_1;
					}
					goto IL_00bd;
				__obf_state_430_1:
					((YIUI_PhoneComponent)(yIUI_PhoneComponent)).SaveAllHistory();
					goto IL_00bd;
				__obf_state_430_3:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_SaveDirectoryChat evt_SaveDirectoryChat = new Evt_SaveDirectoryChat
						{
							directoryId = ((BindableProperty<int>)(((YIUI_PhoneComponent)(yIUI_PhoneComponent)).GetCurDirectoryId())).Value
						};
						TraceRt.ViewEnter((66955879));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SaveDirectoryChat));
						TraceRt.ViewExit();
						return;
					}
				IL_0053:
					goto __obf_state_430_0;
				IL_00bd:
					goto __obf_state_430_3;


			}
		}

		[EntitySystem]
		public class VGame_YIUI_Phone_YIUI_PhoneComponent_AwakeSystem : AwakeSystem<YIUI_PhoneComponent>
		{
			protected override void Awake(YIUI_PhoneComponent self)
			{
				YIUI_PhoneComponentSystem.Awake((YIUI_PhoneComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<FriendItemData, bool> <>9__22_0;

			public static Func<FriendItemData, bool> <>9__24_0;

			internal bool <ReloadFriendItemList>b__22_0(FriendItemData f)
			{
				return (f.RedPoint ? 1 : 0) == 0;
			}

			internal bool <RefreshFriendListDerived>b__24_0(FriendItemData f)
			{
				return (f.RedPoint ? 1 : 0) == 0;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass41_0
		{
			public YIUI_PhoneComponent self;

			public ChatItemData chatItemData;

			internal void <SetNewMsg>b__0(double residueTime, double elapseTime, double totalTime)
			{
				((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(self)).NewMsgProperty)).SetValueAndForceNotify((ChatItemData)(chatItemData));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendTeamGroupSetReq>d__80 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public YIUI_PhoneComponent self;

			public int groupId;

			public bool isModify;

			private Utf16ValueStringBuilder <sbMembers>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_00cf;
					}
					int num2 = 0;
					ZoneCultivatePhoneGorupInfo zoneCultivatePhoneGorupInfo2 = default;
					List<int> value = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							ZoneCultivatePhoneGorupInfo zoneCultivatePhoneGorupInfo = new ZoneCultivatePhoneGorupInfo();
							((ZoneCultivatePhoneGorupInfo)(zoneCultivatePhoneGorupInfo)).GroupId = (groupId);
							zoneCultivatePhoneGorupInfo2 = zoneCultivatePhoneGorupInfo;
							<sbMembers>5__2 = ZString.CreateStringBuilder();
							break;
						}
						case 2:
							Log.LogInfo((string)(ZString.Format((string)("[Story][TeamGroup][Sync] GroupId={0} 快照不存在，跳过同步"), (groupId))));
							goto end_IL_0030;
						default:
							num2 = (self.TeamGroupMemberSnapshot.TryGetValue(groupId, out value) ? 1 : 2);
							continue;
						}
						goto IL_00cf;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_00cf:
					try
					{
						if (num != 0)
						{
							if (value == null)
							{
								goto IL_0426;
							}
							num2 = 9;
						}
						else
						{
							num2 = 1;
						}
						goto IL_00db;
						IL_00db:
						ETTask<NetworkResult<ZoneCultivatePhoneGorupInfoResp>> eTTask = default;
						ZoneCultivatePhoneGorupInfoReq zoneCultivatePhoneGorupInfoReq = default;
						NetworkComponent networkComponent = default;
						int num3 = default;
						int num4 = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <sbMembers>5__2)))->Append((string)(", "));
								goto IL_0314;
							case 1:
								eTTask = (ETTask<NetworkResult<ZoneCultivatePhoneGorupInfoResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_037e;
							case 10:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 5:
								Log.LogError((string)(ZString.Format((string)("[Story][TeamGroup][Sync] 协议 {0}({1}) 发送失败, GroupId={2}"), (string)("ZoneCsCultivatePhoneGorupInfo"), ((uint)(0x42EE1712 ^ 1107179387)), (groupId))));
								goto end_IL_00db;
							case 6:
							{
								ZoneCultivatePhoneGorupInfoReq zoneCultivatePhoneGorupInfoReq2 = new ZoneCultivatePhoneGorupInfoReq();
								((ZoneCultivatePhoneGorupInfoReq)(zoneCultivatePhoneGorupInfoReq2)).IsModify = ((isModify ? ((byte)1) : ((byte)0))) != 0;
								zoneCultivatePhoneGorupInfoReq = zoneCultivatePhoneGorupInfoReq2;
								((RepeatedField<ZoneCultivatePhoneGorupInfo>)(((ZoneCultivatePhoneGorupInfoReq)(zoneCultivatePhoneGorupInfoReq)).GroupInfoList)).Add((ZoneCultivatePhoneGorupInfo)(zoneCultivatePhoneGorupInfo2));
								Log.LogInfo((string)(ZString.Format((string)("[Story][TeamGroup][Sync] 协议 {0}({1}) 发送开始, GroupId={2}, IsModify={3}, 成员数={4}, 成员列表=[{5}]"), (string)("ZoneCsCultivatePhoneGorupInfo"), ((uint)(0x42EE1712 ^ 1107179387)), (groupId), ((isModify ? ((byte)1) : ((byte)0))) != 0, (((RepeatedField<ZoneCultivatePhoneGorupCharacterInfo>)(((ZoneCultivatePhoneGorupInfo)(zoneCultivatePhoneGorupInfo2)).CharacterList)).Count), (string)(<sbMembers>5__2.ToString()))));
								networkComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>();
								num2 = ((networkComponent != null) ? 11 : 8);
								continue;
							}
							case 12:
								if (num3 < value.Count)
								{
									num2 = 3;
									continue;
								}
								break;
							case 8:
								Log.LogError((string)("[Story][TeamGroup][Sync] NetworkComponent 为空，无法同步成员列表"));
								goto end_IL_00db;
							case 0:
							{
								ref Utf16ValueStringBuilder reference = ref <sbMembers>5__2;
								cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)num4;
								((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->Append((string)(iPCharacterEnum.ToString()));
								num3 += 1;
								goto IL_01bb;
							}
							case 3:
							{
								num4 = value[num3];
								RepeatedField<ZoneCultivatePhoneGorupCharacterInfo> repeatedField = ((ZoneCultivatePhoneGorupInfo)(zoneCultivatePhoneGorupInfo2)).CharacterList;
								ZoneCultivatePhoneGorupCharacterInfo zoneCultivatePhoneGorupCharacterInfo = new ZoneCultivatePhoneGorupCharacterInfo();
								((ZoneCultivatePhoneGorupCharacterInfo)(zoneCultivatePhoneGorupCharacterInfo)).IpId = (num4);
								((RepeatedField<ZoneCultivatePhoneGorupCharacterInfo>)(repeatedField)).Add((ZoneCultivatePhoneGorupCharacterInfo)(zoneCultivatePhoneGorupCharacterInfo));
								if (num3 > ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 2;
									continue;
								}
								goto IL_0314;
							}
							case 11:
								eTTask = ((ETTask<NetworkResult<ZoneCultivatePhoneGorupInfoResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneCultivatePhoneGorupInfoResp>(((uint)(0x42EE1712 ^ 1107179387)), (IMsg)(zoneCultivatePhoneGorupInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneCultivatePhoneGorupInfoResp>>)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_037e;
							default:
								num3 = 0;
								goto IL_01bb;
							case 7:
							{
								NetworkResult<ZoneCultivatePhoneGorupInfoResp> networkResult = ((ETTask<NetworkResult<ZoneCultivatePhoneGorupInfoResp>>)(eTTask)).GetResult();
								num2 = ((!((NetworkResult<ZoneCultivatePhoneGorupInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 5 : 4);
								continue;
							}
							case 4:
								{
									Log.LogInfo((string)(ZString.Format((string)("[Story][TeamGroup][Sync] 协议 {0}({1}) 发送成功, GroupId={2}"), (string)("ZoneCsCultivatePhoneGorupInfo"), ((uint)(0x42EE1712 ^ 1107179387)), (groupId))));
									goto end_IL_00db;
								}
								IL_0314:
								num2 = 0;
								continue;
								IL_01bb:
								num2 = 12;
								continue;
								IL_037e:
								num2 = 7;
								continue;
							}
							goto IL_0426;
							continue;
							end_IL_00db:
							break;
						}
						goto end_IL_00cf;
						IL_0426:
						num2 = 6;
						goto IL_00db;
						end_IL_00cf:;
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<sbMembers>5__2/*cast due to constrained. prefix*/).Dispose();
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
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<sbMembers>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<sbMembers>5__2 = default;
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

		public static string CommonMessagePhoneRing = "Play_object_narrative_common_message_phonering";

		public const int TeamGroupLeaderId = 10000000;

		private static List<int> EnsureStaticList(YIUI_PhoneComponent self, int groupId, PhoneDirectory cfg)
		{
			int num = 0;
			List<int> value = default;
			List<int> list2 = default;
			while (true)
			{
				List<int> list;
				switch (num)
				{
				default:
					if (self.RuntimeGroupStaticMembers.TryGetValue(groupId, out value))
					{
						break;
					}
					if (cfg != null)
					{
						num = 5;
						continue;
					}
					goto IL_0090;
				case 2:
					value = list2;
					goto IL_0095;
				case 1:
					list = new List<int>(((PhoneDirectory)(cfg)).Parameter);
					goto IL_00e5;
				case 3:
					value = YIUI_PhoneComponentSystem.BuildTeamGroupDefaultStaticList((PhoneDirectory)(cfg));
					goto IL_0095;
				case 4:
					if (((PhoneDirectory)(cfg)).Parameter != null)
					{
						num = 1;
						continue;
					}
					goto IL_002a;
				case 5:
					if (((PhoneDirectory)(cfg)).Type == (DirectoryType)2)
					{
						num = 3;
						continue;
					}
					goto IL_0090;
				case 6:
					{
						self.RuntimeGroupStaticMembers[groupId] = value;
						break;
					}
					IL_002a:
					list = new List<int>();
					goto IL_00e5;
					IL_0090:
					if (cfg != null)
					{
						num = 4;
						continue;
					}
					goto IL_002a;
					IL_0095:
					num = 6;
					continue;
					IL_00e5:
					list2 = list;
					num = 2;
					continue;
				}
				break;
			}
			return value;
		}

		[EntitySystem]
		private static void Awake(this YIUI_PhoneComponent self)
		{
			((YIUI_PhoneComponent)(self)).EnsureFriendListContext();
			PhoneMessageConditionBridge.SetParser((IPhoneMessageConditionParser)(new PhoneMessageConditionHelper()));
			PhoneGroupMemberBridge.SetQuerier((IPhoneGroupMemberQuerier)(new PhoneGroupMemberHelper()));
		}

		private static bool IsFriendListPersistable(int scriptId, bool reviewing)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (reviewing ? 1 : 0) == 0;
				case 2:
					return (byte)(0) != 0;
				}
				num = ((scriptId <= ExprUtility.Multiply((-1691519837), (0))) ? 2 : 1);
			}
		}

		public static void EnsureFriendListContext(this YIUI_PhoneComponent self)
		{
			int num2 = default;
			bool flag = default;
						goto __obf_state_431_default;
			__obf_state_431_2:
				if (self.FriendListChange)
				{
					goto __obf_state_431_0;
				}
				goto IL_0066;
			__obf_state_431_1:
				YIUI_PhoneComponentSystem.SaveFriendItemHistory((YIUI_PhoneComponent)(self), (self.FriendListScriptId));
				goto IL_0066;
			__obf_state_431_6:
				if (self.FriendListScriptId == num2)
				{
					goto __obf_state_431_5;
				}
				goto IL_0090;
			__obf_state_431_0:
				if (YIUI_PhoneComponentSystem.IsFriendListPersistable((self.FriendListScriptId), ((self.FriendListReviewing ? ((byte)1) : ((byte)0))) != 0))
				{
					goto __obf_state_431_1;
				}
				goto IL_0066;
			__obf_state_431_default:
				num2 = PhoneStorageContextUtil.GetCultivationScriptId();
				flag = PhoneStorageContextUtil.IsInStoryReviewScope();
				if (self.FriendListContextInited)
				{
					goto __obf_state_431_6;
				}
				goto IL_0090;
			__obf_state_431_5:
				if (self.FriendListReviewing == flag)
				{
					return;
				}
				goto IL_0090;
			__obf_state_431_7:
				if (self.FriendListContextInited)
				{
					goto __obf_state_431_2;
				}
				goto IL_0066;
			__obf_state_431_3:
				{
					Log.LogInfo((string)("【{0}】 联系人列表上下文切换 scriptId {1} -> {2}, reviewing {3} -> {4}"), (string)("YIUI_PhoneComponent"), (self.FriendListScriptId), (num2), ((self.FriendListReviewing ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
					self.FriendListScriptId = num2;
					self.FriendListReviewing = flag;
					self.FriendListContextInited = (byte)(1) != 0;
					YIUI_PhoneComponentSystem.ReloadFriendItemList((YIUI_PhoneComponent)(self));
					return;
				}
			IL_0090:
				goto __obf_state_431_7;
			IL_0066:
				goto __obf_state_431_3;


		}

		public static void OnStoryReviewExited(this YIUI_PhoneComponent self)
		{
			if (self == null)
			{
				return;
			}
						goto __obf_state_432_default;
			__obf_state_432_0:
				Log.LogInfo((string)("【{0}】 剧情回顾结束，重建联系人列表 scriptId {1}"), (string)("YIUI_PhoneComponent"), (PhoneStorageContextUtil.GetCultivationScriptId()));
				self.FriendListReviewing = (byte)(0) != 0;
				self.FriendListScriptId = PhoneStorageContextUtil.GetCultivationScriptId();
				self.FriendListContextInited = (byte)(1) != 0;
				YIUI_PhoneComponentSystem.ReloadFriendItemList((YIUI_PhoneComponent)(self));
				self.FriendListChange = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				goto IL_002a;
			__obf_state_432_4:
				if (self.FriendListReviewing)
				{
					goto __obf_state_432_0;
				}
				goto IL_002a;
			__obf_state_432_default:
				if (!((Entity)(self)).IsDisposed)
				{
					goto __obf_state_432_1;
				}
				return;
			__obf_state_432_1:
				if (self.FriendListContextInited)
				{
					goto __obf_state_432_4;
				}
				goto IL_002a;
			__obf_state_432_2:
				{
					((YIUI_PhoneComponent)(self)).RollbackReviewGroupRuntime();
					return;
				}
			IL_002a:
				goto __obf_state_432_2;


		}

		public static void ClearTransientPhoneData(this YIUI_PhoneComponent self)
		{
			if (self == null)
			{
				return;
			}
						goto __obf_state_433_default;
			__obf_state_433_default:
				if (((Entity)(self)).IsDisposed)
				{
					return;
				}
				goto __obf_state_433_0;
			__obf_state_433_0:
				((YIUI_PhoneComponent)(self)).EnsureFriendListContext();
				if (YIUI_PhoneComponentSystem.IsFriendListPersistable((self.FriendListScriptId), ((self.FriendListReviewing ? ((byte)1) : ((byte)0))) != 0))
				{
					return;
				}
				goto __obf_state_433_2;
			__obf_state_433_2:
				Log.LogInfo((string)("【{0}】 养成外剧情结束，清除临时联系人列表与群成员运行时状态"), (string)("YIUI_PhoneComponent"));
				YIUI_PhoneComponentSystem.ReloadFriendItemList((YIUI_PhoneComponent)(self));
				self.RuntimeGroupStaticMembers.Clear();
				self.RuntimeGroupDynamicMembers.Clear();
				self.TeamGroupMemberSnapshot.Clear();
				((HashSet<int>)(self.NewStoryDirectorys)).Clear();
				self.currnetChatItemDataList = new List<ChatItemData>();
				self.FriendListChange = (byte)(0) != 0;
				return;


		}

		private static void ReloadFriendItemList(this YIUI_PhoneComponent self)
		{
			int num = 0;
			List<FriendItemData> list2 = default;
			FriendItemHistoryData friendItemHistoryData = default;
			object obj3 = default;
			bool flag = default;
			Func<FriendItemData, bool> func = default;
			List<FriendItemData> list = default;
			object obj2 = default;
			while (true)
			{
				List<FriendItemData> list3;
				Func<FriendItemData, bool> func2;
				object obj;
				switch (num)
				{
				case 1:
					list2.AddRange(friendItemHistoryData.FriendItemDatas);
					goto IL_00ef;
				case 5:
					if (obj3 != null)
					{
						num = 1;
						break;
					}
					goto IL_00ef;
				case 2:
					YIUI_PhoneComponentSystem.RestoreTeamGroupSnapshot((YIUI_PhoneComponent)(self), (FriendItemHistoryData)(friendItemHistoryData));
					YIUI_PhoneComponentSystem.MergeImmortalFriendItems((YIUI_PhoneComponent)(self), ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					list3 = self.friendItemDataList;
					func2 = <>c.<>9__22_0;
					if (func2 == null)
					{
						func = func2;
						list = list3;
						num = 8;
						break;
					}
					goto IL_0175;
				case 8:
					list3 = list;
					func2 = (<>c.<>9__22_0 = (FriendItemData f) => (f.RedPoint ? 1 : 0) == 0);
					goto IL_0175;
				case 7:
					obj = YIUI_PhoneComponentSystem.LoadFriendItemHistory((self.FriendListScriptId));
					goto IL_014c;
				case 6:
					friendItemHistoryData = (FriendItemHistoryData)obj2;
					list2 = self.friendItemDataList;
					if (list2 != null)
					{
						list2.Clear();
						goto IL_00db;
					}
					num = 3;
					break;
				default:
					flag = YIUI_PhoneComponentSystem.IsFriendListPersistable((self.FriendListScriptId), ((self.FriendListReviewing ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 7;
						break;
					}
					obj = null;
					goto IL_014c;
				case 3:
					list2 = (self.friendItemDataList = new List<FriendItemData>());
					goto IL_00db;
				case 4:
					{
						((IList<FriendItemData>)(list)).OrderSelf((Func<FriendItemData, bool>)(func), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						self.FriendListChange = (byte)(1) != 0;
						return;
					}
					IL_014c:
					obj2 = obj;
					num = 6;
					break;
					IL_00db:
					obj3 = friendItemHistoryData?.FriendItemDatas;
					num = 5;
					break;
					IL_00ef:
					num = 2;
					break;
					IL_0175:
					func = func2;
					list = list3;
					num = 4;
					break;
				}
			}
		}

		private static bool MergeImmortalFriendItems(this YIUI_PhoneComponent self, bool overwritePreview)
		{
			int num = 0;
			List<FriendItemData> friendItemDataList = default;
			KeyValuePair<int, ChatItemData> current = default;
			int key = default;
			FriendItemData friendItemData = default;
			ChatItemData value = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					friendItemDataList = self.friendItemDataList;
					num = ((friendItemDataList == null) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
				{
					bool result = (byte)(0) != 0;
					Dictionary<int, ChatItemData> dictionary = new Dictionary<int, ChatItemData>();
					((ChatDatasManager)(ChatDatasManager.Instance)).CollectImmortalRecentMsgs((Dictionary<int, ChatItemData>)(dictionary));
					Dictionary<int, ChatItemData>.Enumerator enumerator = dictionary.GetEnumerator();
					try
					{
						while (true)
						{
							num = 9;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									key = current.Key;
									if (key != PhoneCommon.SelfId)
									{
										num = 1;
										continue;
									}
									break;
								case 2:
									friendItemData.RecentMsg = value.PhoneMsg;
									friendItemData.RedPoint = (value.IsRead ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
									result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									goto IL_0221;
								case 6:
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									if (overwritePreview)
									{
										num = 2;
										continue;
									}
									goto IL_0221;
								case 8:
									if (num2 >= friendItemDataList.Count)
									{
										goto IL_0221;
									}
									num = 0;
									continue;
								case 7:
									if (friendItemData.DirectoryId == key)
									{
										num = 6;
										continue;
									}
									goto IL_0239;
								case 3:
									friendItemDataList.Add(new FriendItemData
									{
										DirectoryId = key,
										RecentMsg = value.PhoneMsg,
										RedPoint = ((value.IsRead ? 1 : 0) == 0)
									});
									result = (byte)(1) != 0;
									break;
								case 4:
									num2 += 1;
									goto IL_022d;
								case 0:
									friendItemData = friendItemDataList[num2];
									if (friendItemData != null)
									{
										num = 7;
										continue;
									}
									goto IL_0239;
								case 9:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									return result;
								case 1:
									{
										value = current.Value;
										flag = (byte)(0) != 0;
										num2 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_022d;
									}
									IL_0221:
									if (!flag)
									{
										num = 3;
										continue;
									}
									break;
									IL_022d:
									num = 8;
									continue;
									IL_0239:
									num = 4;
									continue;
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
		}

		public static void RefreshFriendListDerived(this YIUI_PhoneComponent self)
		{
			int num = 1;
			Func<FriendItemData, bool> func = default;
			List<FriendItemData> list = default;
			while (true)
			{
				List<FriendItemData> list2;
				Func<FriendItemData, bool> func2;
				switch (num)
				{
				case 0:
					list2 = self.friendItemDataList;
					func2 = <>c.<>9__24_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 3;
						break;
					}
					goto IL_00af;
				default:
				{
					((YIUI_PhoneComponent)(self)).EnsureFriendListContext();
					bool flag = (YIUI_PhoneComponentSystem.IsFriendListPersistable((self.FriendListScriptId), ((self.FriendListReviewing ? ((byte)1) : ((byte)0))) != 0) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					if (YIUI_PhoneComponentSystem.MergeImmortalFriendItems((YIUI_PhoneComponent)(self), ((flag ? ((byte)1) : ((byte)0))) != 0))
					{
						num = 0;
						break;
					}
					return;
				}
				case 3:
					list2 = list;
					func2 = (<>c.<>9__24_0 = (FriendItemData f) => (f.RedPoint ? 1 : 0) == 0);
					goto IL_00af;
				case 2:
					{
						((IList<FriendItemData>)(list)).OrderSelf((Func<FriendItemData, bool>)(func), (((byte)(0))) != 0);
						self.FriendListChange = (byte)(1) != 0;
						return;
					}
					IL_00af:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		private static void MigrateLegacyFriendItemHistory(int scriptId)
		{
			int num = 6;
			LocalStorageComponent localStorageComponent = default;
			FriendItemHistoryData friendItemHistoryData = default;
			string text2 = default;
			string text = default;
			Scene scene = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					if (scriptId <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 7:
				{
					string text3 = ZString.Format((string)("FriendItemHistoryData/{0}"), (scriptId));
					((LocalStorageComponent)(localStorageComponent)).SaveAccountFile((FriendItemHistoryData)(friendItemHistoryData), (string)(text3));
					return;
				}
				case 1:
					text2 = "FriendItemHistoryData";
					text = ((LocalStorageComponent)(localStorageComponent)).FormatAccountStoragePath((string)(text2));
					if (string.IsNullOrEmpty(text))
					{
						return;
					}
					num = 2;
					continue;
				case 4:
				{
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 9;
					}
					else
					{
						scene = scene2;
						num = 3;
					}
					continue;
				}
				case 0:
					localStorageComponent = (LocalStorageComponent)obj2;
					if (localStorageComponent == null)
					{
						return;
					}
					num = 8;
					continue;
				case 5:
					friendItemHistoryData = ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<FriendItemHistoryData>((string)(text2), (((byte)(0))) != 0);
					((LocalStorageComponent)(localStorageComponent)).DeleteAccountFile((string)(text2));
					if (friendItemHistoryData != null)
					{
						num = 7;
						continue;
					}
					return;
				case 8:
					if (localStorageComponent.CurrentUid == 0L)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					if (File.Exists(text))
					{
						num = 5;
						continue;
					}
					return;
				case 3:
					obj = ((Entity)(scene)).LocalStorageComp();
					break;
				case 9:
					obj = null;
					break;
				}
				obj2 = obj;
				num = 0;
			}
		}

		private static FriendItemHistoryData LoadFriendItemHistory(int scriptId)
		{
			int num = 1;
			string text2 = default;
			LocalStorageComponent localStorageComponent = default;
			object obj2 = default;
			string text = default;
			Scene scene2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					if (!File.Exists(text2))
					{
						goto IL_00f7;
					}
					num = 2;
					break;
				case 4:
					localStorageComponent = (LocalStorageComponent)obj2;
					if (localStorageComponent != null)
					{
						num = 5;
						break;
					}
					goto IL_00ad;
				default:
					if (scriptId <= 0)
					{
						return null;
					}
					num = 6;
					break;
				case 8:
					obj = null;
					goto IL_0113;
				case 7:
					text = ZString.Format((string)("FriendItemHistoryData/{0}"), (scriptId));
					text2 = ((LocalStorageComponent)(localStorageComponent)).FormatAccountStoragePath((string)(text));
					if (!string.IsNullOrEmpty(text2))
					{
						num = 3;
						break;
					}
					goto IL_00f7;
				case 5:
					if (localStorageComponent.CurrentUid == 0L)
					{
						goto IL_00ad;
					}
					num = 7;
					break;
				case 0:
					obj = ((Entity)(scene2)).LocalStorageComp();
					goto IL_0113;
				case 6:
				{
					YIUI_PhoneComponentSystem.MigrateLegacyFriendItemHistory((scriptId));
					Scene scene = SceneUtil.FirstClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 8;
					}
					else
					{
						scene2 = scene;
						num = 0;
					}
					break;
				}
				case 2:
					{
						return ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<FriendItemHistoryData>((string)(text), (((byte)(0))) != 0);
					}
					IL_00ad:
					return null;
					IL_00f7:
					return null;
					IL_0113:
					obj2 = obj;
					num = 4;
					break;
				}
			}
		}

		private static void SaveFriendItemHistory(this YIUI_PhoneComponent self, int scriptId)
		{
			int num = 2;
			Scene scene = default;
			LocalStorageComponent localStorageComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = ((Entity)(scene)).LocalStorageComp();
					goto IL_008d;
				case 1:
				{
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 4;
					}
					else
					{
						scene = scene2;
						num = 0;
					}
					break;
				}
				default:
					if (scriptId > 0)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					localStorageComponent = (LocalStorageComponent)obj2;
					if (localStorageComponent == null)
					{
						return;
					}
					num = 5;
					break;
				case 4:
					obj = null;
					goto IL_008d;
				case 5:
					{
						YIUI_PhoneComponentSystem.MigrateLegacyFriendItemHistory((scriptId));
						((LocalStorageComponent)(localStorageComponent)).SaveAccountFile((FriendItemHistoryData)(new FriendItemHistoryData
						{
							FriendItemDatas = self.friendItemDataList,
							TeamGroupMemberSnapshot = YIUI_PhoneComponentSystem.BuildTeamGroupSnapshotEntries((YIUI_PhoneComponent)(self))
						}), (string)(ZString.Format((string)("FriendItemHistoryData/{0}"), (scriptId))));
						self.FriendListChange = (byte)(0) != 0;
						return;
					}
					IL_008d:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		private static List<FriendItemData> GetFriendItemListHistory(this YIUI_PhoneComponent self)
		{
			FriendItemHistoryData friendItemHistoryData = default;
						goto __obf_state_434_default;
			__obf_state_434_2:
				if (friendItemHistoryData.FriendItemDatas != null)
				{
					goto __obf_state_434_0;
				}
				goto IL_0022;
			__obf_state_434_default:
				friendItemHistoryData = YIUI_PhoneComponentSystem.LoadFriendItemHistory((self.FriendListScriptId));
				if (friendItemHistoryData != null)
				{
					goto __obf_state_434_2;
				}
				goto IL_0022;
			__obf_state_434_0:
				{
					return friendItemHistoryData.FriendItemDatas;
				}
			IL_0022:
				return new List<FriendItemData>();


		}

		public static void ChangePhoneView(this YIUI_PhoneComponent self, EPhonePanelViewEnum ePhonePanelViewEnum)
		{
			((BindableProperty<EPhonePanelViewEnum>)(self.CurrentView)).SetValueAndForceNotify((EPhonePanelViewEnum)((int)ePhonePanelViewEnum));
		}

		public static void OnEvt_SendChatInfoToMe(this YIUI_PhoneComponent self, Evt_SendChatInfoToMe evt_SendChatInfoToMe)
		{
						goto __obf_state_435_default;
			__obf_state_435_3:
				((YIUI_PhoneComponent)(self)).AddChatInfo((ChatInfo)(evt_SendChatInfoToMe.chatInfo));
				goto IL_0085;
			__obf_state_435_1:
				((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(2), (string)(CommonMessagePhoneRing), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
				return;
			__obf_state_435_default:
				if (!self.IsOpen)
				{
					goto __obf_state_435_2;
				}
				goto IL_00b0;
			__obf_state_435_0:
				if (evt_SendChatInfoToMe.isPlayDefaultSound)
				{
					goto __obf_state_435_1;
				}
				return;
			__obf_state_435_2:
				{
					if (!evt_SendChatInfoToMe.isDefaultSend)
					{
						goto IL_0085;
					}
					goto IL_00b0;
				}
			IL_0085:
				goto __obf_state_435_0;
			IL_00b0:
				goto __obf_state_435_3;


		}

		public static void OnEvt_SendChatInfoListToMe(this YIUI_PhoneComponent self, Evt_SaveChatInfoToMe evt_SendChatInfoToMe)
		{
			int num = 2;
			ChatInfo chatInfo = default;
			int num2 = default;
			List<ChatItemData> list = default;
			int count = default;
			ChatItemData chatItemData2 = default;
			FriendItemData current2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					chatInfo = evt_SendChatInfoToMe.chatInfo[0];
					num2 = -1;
					list = null;
					if (chatInfo != null)
					{
						num = 7;
						break;
					}
					goto IL_005f;
				default:
					((YIUI_PhoneComponent)(self)).EnsureFriendListContext();
					self.IsOpen = (byte)(0) != 0;
					if (evt_SendChatInfoToMe.chatInfo.Count == 0)
					{
						return;
					}
					num = 5;
					break;
				case 0:
					list = ((ChatDatasManager)(ChatDatasManager.Instance)).GetChatDatas((num2));
					if (list.Count > 0)
					{
						num = 9;
						break;
					}
					goto IL_005f;
				case 9:
					count = list.Count;
					chatItemData2 = list[count - (1)];
					if (chatItemData2.GetType() == chatInfo.chatItemData.GetType())
					{
						num = 6;
						break;
					}
					goto IL_005f;
				case 6:
					if (chatItemData2.ID == chatInfo.chatItemData.ID)
					{
						num = 8;
						break;
					}
					goto IL_005f;
				case 7:
					num = ((chatInfo.chatItemData.directory.DirectoryId == PhoneCommon.SelfId) ? 3 : 4);
					break;
				case 4:
					num2 = chatInfo.chatItemData.directory.DirectoryId;
					goto IL_0214;
				case 8:
					list[count - (1)] = chatInfo.chatItemData;
					evt_SendChatInfoToMe.chatInfo.RemoveAt(0);
					Log.LogInfo((string)("Evt_SaveChatInfoToMe remove first item  count{0}  msg{1}"), (evt_SendChatInfoToMe.chatInfo.Count), (PhoneTxt)(list[count - (1)].PhoneMsg));
					goto IL_005f;
				case 3:
					num2 = chatInfo.chatItemData.directory.To;
					goto IL_0214;
				case 1:
					{
						List<ChatInfo>.Enumerator enumerator = evt_SendChatInfoToMe.chatInfo.GetEnumerator();
						try
						{
							while (true)
							{
								IL_026a:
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
										goto end_IL_024e;
									}
									ChatInfo current = enumerator.Current;
									((ChatDatasManager)(ChatDatasManager.Instance)).Add((ChatItemData)(current.chatItemData));
									Log.LogInfo((string)("Evt_SaveChatInfoToMe Add item  msg{0}"), (PhoneTxt)(current.chatItemData.PhoneMsg));
									goto IL_026a;
									continue;
									end_IL_024e:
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
						if (list == null)
						{
							return;
						}
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (list.Count > 0)
								{
									break;
								}
								return;
							case 1:
							{
								FriendItemData friendItemData = null;
								List<ChatItemData> list2 = list;
								ChatItemData chatItemData = list2[list2.Count - (1)];
								List<FriendItemData>.Enumerator enumerator2 = self.friendItemDataList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_03b2:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 1:
												friendItemData = current2;
												goto end_IL_036b;
											case 0:
												if (enumerator2.MoveNext())
												{
													num = 2;
													continue;
												}
												goto end_IL_036b;
											}
											current2 = enumerator2.Current;
											if (current2.DirectoryId == num2)
											{
												num = 1;
												continue;
											}
											goto IL_03b2;
											continue;
											end_IL_036b:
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
								num = ((friendItemData == null) ? 2 : 1);
								while (true)
								{
									switch (num)
									{
									default:
									{
										List<ChatItemData> list3 = list;
										if (list3[list3.Count - ExprUtility.Xor((-2097817526), (-2097817525))].directory.DirectoryId != PhoneCommon.SelfId)
										{
											break;
										}
										return;
									}
									case 1:
										friendItemData.RecentMsg = chatItemData.PhoneMsg;
										return;
									case 0:
										self.friendItemDataList.Add(new FriendItemData
										{
											DirectoryId = chatItemData.directory.DirectoryId,
											RedPoint = ((YIUI_PhoneComponent)(self)).CheckRedPoint((ChatItemData)(chatItemData)),
											RecentMsg = chatItemData.PhoneMsg
										});
										return;
									}
									num = 0;
								}
							}
							}
							num = 1;
						}
					}
					IL_005f:
					num = 1;
					break;
					IL_0214:
					num = 0;
					break;
				}
			}
		}

		public unsafe static void PhoneStoryFinish(this YIUI_PhoneComponent self, Evt_PhoneStoryFinish evt)
		{
			switch (0)
			{
			default:
			{
				HashSet<int>.Enumerator enumerator = self.NewStoryDirectorys.GetEnumerator();
				try
				{
					int num3 = default;
					List<ChatItemData> list2 = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								num3 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
								list2 = ((ChatDatasManager)(ChatDatasManager.Instance)).GetChatDatas((num3));
								if (list2.Count != 0)
								{
									num = 4;
									continue;
								}
								break;
							case 0:
							{
								ChatItemData chatItemData = new ChatItemData
								{
									ItemType = (ChatItemType)7
								};
								int num2 = num3;
								TraceRt.ViewEnter((501738023));
								DirectoryFriend directory = (DirectoryFriend)(num2);
								TraceRt.ViewExit();
								chatItemData.directory = directory;
								((YIUI_PhoneComponent)(self)).AddMsg((ChatItemData)(chatItemData), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							case 4:
								if (list2.Count > ExprUtility.Multiply((-1691519837), (0)))
								{
									num = 1;
									continue;
								}
								goto IL_0088;
							case 2:
								if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 1:
								{
									List<ChatItemData> list = list2;
									if (list[list.Count - ExprUtility.Xor((-2097817526), (-2097817525))].ItemType == (ChatItemType)7)
									{
										break;
									}
									goto IL_0088;
								}
								IL_0088:
								num = 0;
								continue;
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

		public static void PhoneRename(this YIUI_PhoneComponent self, Evt_PhoneRename evt)
		{
			int num;
			FriendItemData item;
			switch (0)
			{
			default:
				{
					((YIUI_PhoneComponent)(self)).EnsureFriendListContext();
					bool flag = (byte)(0) != 0;
					List<FriendItemData>.Enumerator enumerator = self.friendItemDataList.GetEnumerator();
					try
					{
						FriendItemData current = default;
						while (true)
						{
							IL_00eb:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_004c;
								case 1:
									current.RenameId = evt.RenameId;
									self.FriendListChange = (byte)(1) != 0;
									flag = (byte)(1) != 0;
									Log.LogInfo((string)(ZString.Format((string)("[改名] 找到联系人 DirectoryId={0}, RenameId={1}"), (evt.GroupId), (evt.RenameId))));
									goto end_IL_004c;
								}
								current = enumerator.Current;
								if (current.DirectoryId == evt.GroupId)
								{
									num = 1;
									continue;
								}
								goto IL_00eb;
								continue;
								end_IL_004c:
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
					if (!flag)
					{
						num = 1;
						goto IL_0133;
					}
					goto IL_0144;
				}
				IL_0144:
				num = 0;
				goto IL_0133;
				IL_0133:
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((evt));
					return;
				}
				item = new FriendItemData
				{
					DirectoryId = evt.GroupId,
					RenameId = evt.RenameId
				};
				self.friendItemDataList.Add(item);
				self.FriendListChange = (byte)(1) != 0;
				Log.LogInfo((string)(ZString.Format((string)("[改名] 联系人列表中没有该群聊，添加新记录: DirectoryId={0}, RenameId={1}"), (evt.GroupId), (evt.RenameId))));
				goto IL_0144;
			}
		}

		public static void PhoneLeaveGroup(this YIUI_PhoneComponent self, Evt_PhoneLeaveGroup evt)
		{
			int num = 9;
			PhoneDirectory phoneDirectory = default;
			int num4 = default;
			bool flag = default;
			int num5 = default;
			List<int> list = default;
			int num3 = default;
			List<int> list2 = default;
			while (true)
			{
				List<int> list3;
				int num2;
				switch (num)
				{
				case 1:
					list3 = YIUI_PhoneComponentSystem.EnsureDynamicList((YIUI_PhoneComponent)(self), (evt.GroupId), (PhoneDirectory)(phoneDirectory));
					goto IL_03de;
				case 2:
					num = ((!evt.MemberIsDynamic) ? 18 : 12);
					break;
				case 6:
					self.friendItemDataList.RemoveAt(num4);
					Log.LogInfo((string)(ZString.Format((string)("[退出群聊] 已从联系人列表移除群聊ID: {0}"), (evt.GroupId))));
					goto IL_0175;
				case 7:
					if (((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)(1) && !flag)
					{
						num = 5;
						break;
					}
					goto IL_0175;
				case 10:
					YIUI_PhoneComponentSystem.OnTeamGroupDynamicLeave((YIUI_PhoneComponent)(self), (evt.GroupId), (evt.MemberId), (num5));
					goto IL_00aa;
				case 19:
					if (num4 < 0)
					{
						goto IL_0175;
					}
					num = 8;
					break;
				case 14:
					list3 = YIUI_PhoneComponentSystem.EnsureStaticList((YIUI_PhoneComponent)(self), (evt.GroupId), (PhoneDirectory)(phoneDirectory));
					goto IL_03de;
				case 5:
					if (evt.MemberId == PhoneCommon.SelfId)
					{
						num = 17;
						break;
					}
					goto IL_0175;
				case 4:
					if (((PhoneDirectory)(phoneDirectory)).Type != (DirectoryType)2)
					{
						goto IL_0398;
					}
					goto IL_03a4;
				case 11:
					num5 = list.IndexOf(evt.MemberId);
					list.RemoveAt(num5);
					Log.LogInfo((string)(ZString.Format((string)("[退出群聊] 成员ID/位置: {0}(IsDynamic={1}) 退出群聊ID: {2}, 剩余同类成员数: {3}"), (evt.MemberId), ((flag ? ((byte)1) : ((byte)0))) != 0, (evt.GroupId), (list.Count))));
					if (flag)
					{
						num = 10;
						break;
					}
					goto IL_00aa;
				default:
					((YIUI_PhoneComponent)(self)).EnsureFriendListContext();
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((evt.GroupId));
					if (phoneDirectory != null)
					{
						num = 0;
						break;
					}
					goto IL_0398;
				case 16:
					Log.LogInfo((string)(ZString.Format((string)("[退出群聊] 成员ID/位置={0}(IsDynamic={1}) 已不在群聊ID={2} 中，无事发生"), (evt.MemberId), ((flag ? ((byte)1) : ((byte)0))) != 0, (evt.GroupId))));
					return;
				case 17:
					num4 = ExprUtility.Subtract((self.friendItemDataList.Count), (1));
					goto IL_01bf;
				case 3:
					Log.LogWarning((string)(ZString.Format((string)("[退出群聊] 群聊ID={0} 不存在或类型不是群聊"), (evt.GroupId))));
					return;
				case 15:
					flag = (byte)num3 != 0;
					num = (flag ? 1 : 14);
					break;
				case 8:
					num = ((self.friendItemDataList[num4].DirectoryId != evt.GroupId) ? 21 : 6);
					break;
				case 0:
					if (((PhoneDirectory)(phoneDirectory)).Type != (DirectoryType)(1))
					{
						num = 4;
						break;
					}
					goto IL_03a4;
				case 13:
					list = list2;
					num = (list.Contains(evt.MemberId) ? 11 : 16);
					break;
				case 21:
					num4 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01bf;
				case 18:
					num2 = 0;
					goto IL_03d0;
				case 12:
					num2 = ((((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)2) ? 1 : 0);
					goto IL_03d0;
				case 20:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((evt));
						return;
					}
					IL_03d0:
					num3 = num2;
					num = 15;
					break;
					IL_00aa:
					num = 7;
					break;
					IL_01bf:
					num = 19;
					break;
					IL_03de:
					list2 = list3;
					num = 13;
					break;
					IL_0398:
					num = 3;
					break;
					IL_03a4:
					num = 2;
					break;
					IL_0175:
					num = 20;
					break;
				}
			}
		}

		public static void PhoneJoinGroup(this YIUI_PhoneComponent self, Evt_PhoneJoinGroup evt)
		{
			int num = 9;
			List<int> list2 = default;
			List<int> list3 = default;
			bool flag2 = default;
			int num3 = default;
			PhoneDirectory phoneDirectory = default;
			while (true)
			{
				int num2;
				List<int> list;
				FriendItemData item;
				switch (num)
				{
				case 5:
					list2 = list3;
					num = (list2.Contains(evt.JoinMemberId) ? 7 : 8);
					break;
				case 2:
					flag2 = (byte)num3 != 0;
					num = ((!flag2) ? 0 : 13);
					break;
				case 8:
					list2.Add(evt.JoinMemberId);
					Log.LogInfo((string)(ZString.Format((string)("[加入群聊] 拉群成员ID/位置: {0} 邀请成员ID/位置: {1}(IsDynamic={2}) 加入群聊ID: {3}, 当前同类成员数: {4}"), (evt.GroupMemberId), (evt.JoinMemberId), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (evt.GroupId), (list2.Count))));
					if (flag2)
					{
						num = 1;
						break;
					}
					goto IL_022b;
				case 11:
					num2 = ((((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)2) ? 1 : 0);
					goto IL_028a;
				default:
					((YIUI_PhoneComponent)(self)).EnsureFriendListContext();
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((evt.GroupId));
					if (phoneDirectory != null)
					{
						num = 14;
						break;
					}
					goto IL_0068;
				case 14:
					if (((PhoneDirectory)(phoneDirectory)).Type != (DirectoryType)(1))
					{
						num = 4;
						break;
					}
					goto IL_01a2;
				case 1:
					YIUI_PhoneComponentSystem.OnTeamGroupDynamicJoin((YIUI_PhoneComponent)(self), (evt.GroupId), (evt.JoinMemberId), (List<int>)(list2));
					goto IL_022b;
				case 0:
					list = YIUI_PhoneComponentSystem.EnsureStaticList((YIUI_PhoneComponent)(self), (evt.GroupId), (PhoneDirectory)(phoneDirectory));
					goto IL_0298;
				case 3:
					num = (evt.JoinMemberIsDynamic ? 11 : 12);
					break;
				case 12:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_028a;
				case 4:
					if (((PhoneDirectory)(phoneDirectory)).Type != (DirectoryType)2)
					{
						goto IL_0068;
					}
					goto IL_01a2;
				case 10:
					Log.LogWarning((string)(ZString.Format((string)("[加入群聊] 群聊ID={0} 不存在或类型不是群聊"), (evt.GroupId))));
					return;
				case 13:
					list = YIUI_PhoneComponentSystem.EnsureDynamicList((YIUI_PhoneComponent)(self), (evt.GroupId), (PhoneDirectory)(phoneDirectory));
					goto IL_0298;
				case 7:
					Log.LogInfo((string)(ZString.Format((string)("[加入群聊] 成员ID/位置={0}(IsDynamic={1}) 已在群聊ID={2} 中，无事发生"), (evt.JoinMemberId), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (evt.GroupId))));
					return;
				case 6:
					{
						bool flag = (byte)(0) != 0;
						List<FriendItemData>.Enumerator enumerator = self.friendItemDataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_030b:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										goto end_IL_02c8;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_02c8;
									}
									if (enumerator.Current.DirectoryId == evt.GroupId)
									{
										num = 2;
										continue;
									}
									goto IL_030b;
									continue;
									end_IL_02c8:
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
						if (!flag)
						{
							num = 0;
							goto IL_036e;
						}
						goto IL_037f;
					}
					IL_0068:
					num = 10;
					break;
					IL_037f:
					num = 1;
					goto IL_036e;
					IL_036e:
					switch (num)
					{
					case 1:
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((evt));
						return;
					}
					item = new FriendItemData
					{
						DirectoryId = evt.GroupId,
						RenameId = 0
					};
					self.friendItemDataList.Add(item);
					Log.LogInfo((string)(ZString.Format((string)("[加入群聊] 已添加群聊ID: {0} 到联系人列表"), (evt.GroupId))));
					goto IL_037f;
					IL_028a:
					num3 = num2;
					num = 2;
					break;
					IL_0298:
					list3 = list;
					num = 5;
					break;
					IL_022b:
					num = 6;
					break;
					IL_01a2:
					num = 3;
					break;
				}
			}
		}

		public static string GetDirectoryName(this YIUI_PhoneComponent self, int directoryId)
		{
			int num = 1;
			string text = default;
			PhoneDirectory phoneDirectory = default;
			(bool, string) tuple = default;
			FriendItemData current = default;
			int num12 = default;
			List<SpeakerPosition> list = default;
			int num3 = default;
			int num6 = default;
			int num8 = default;
			List<int> value = default;
			int count = default;
			int num11 = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = string.Empty;
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directoryId));
					num = ((phoneDirectory != null) ? 2 : 0);
					break;
				case 0:
					Log.LogWarning((string)(ZString.Format((string)("[GetDirectoryName] 找不到配置: directoryId={0}"), (directoryId))));
					return text;
				case 2:
				{
					List<FriendItemData>.Enumerator enumerator = self.friendItemDataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_010a:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 3:
									tuple = PhoneHelper.GetPhoneTextName((current.RenameId));
									if (tuple.Item1)
									{
										num = 1;
										continue;
									}
									goto end_IL_0096;
								case 0:
									text = tuple.Item2;
									goto end_IL_0096;
								case 1:
									if (!string.IsNullOrEmpty(tuple.Item2))
									{
										num = 0;
										continue;
									}
									goto end_IL_0096;
								case 4:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0096;
									}
									num = 2;
									continue;
								}
								current = enumerator.Current;
								if (current.DirectoryId == directoryId)
								{
									num = 3;
									continue;
								}
								goto IL_010a;
								continue;
								end_IL_0096:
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
					num = 11;
					while (true)
					{
						int num2;
						int num4;
						int count2;
						switch (num)
						{
						case 8:
							if (string.IsNullOrEmpty(text))
							{
								num = 10;
								continue;
							}
							goto IL_02e1;
						case 17:
							if (!(text == "(0)"))
							{
								num = 21;
								continue;
							}
							goto IL_0441;
						case 1:
							num = ((((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)(1)) ? 5 : 0);
							continue;
						case 15:
						{
							int num13 = num12;
							List<SpeakerPosition> list2 = ((PhoneDirectory)(phoneDirectory)).DynamicParameter;
							if (list2 == null)
							{
								list = list2;
								num3 = num13;
								num = 4;
							}
							else
							{
								list = list2;
								num3 = num13;
								num = 22;
							}
							continue;
						}
						case 10:
							text = ZString.Format((string)("群聊{0}"), (directoryId));
							goto IL_02e1;
						case 18:
						{
							int num5 = num6;
							int num7 = num8;
							int num9 = num5 + num7;
							text = ZString.Concat((string)(text), (string)(ZString.Format((string)("({0})"), (num9))));
							goto IL_0311;
						}
						default:
							if (string.IsNullOrEmpty(text))
							{
								num = 3;
								continue;
							}
							goto IL_02bb;
						case 0:
							if (((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)2)
							{
								num = 8;
								continue;
							}
							goto IL_0311;
						case 14:
							num2 = num12;
							num4 = value.Count;
							goto IL_0537;
						case 6:
							text = ZString.Format((string)("群聊{0}"), (directoryId));
							goto IL_03eb;
						case 3:
							text = ((PhoneDirectory)(phoneDirectory)).Name;
							goto IL_02bb;
						case 12:
							count2 = YIUI_PhoneComponentSystem.BuildTeamGroupDefaultStaticList((PhoneDirectory)(phoneDirectory)).Count;
							goto IL_04ed;
						case 7:
							text = ZString.Concat((string)(text), (string)(ZString.Format((string)("({0})"), (count))));
							goto IL_0311;
						case 16:
						{
							if (self.RuntimeGroupStaticMembers.TryGetValue(directoryId, out var value2))
							{
								count2 = value2.Count;
								goto IL_04ed;
							}
							num = 12;
							continue;
						}
						case 13:
							if (!string.IsNullOrEmpty(text))
							{
								num = 17;
								continue;
							}
							goto IL_0441;
						case 19:
							Log.LogWarning((string)(ZString.Format((string)("[GetDirectoryName] 群聊名称为空: directoryId={0}, Name='{1}', Type={2}, ParameterCount={3}"), (directoryId), (string)(((PhoneDirectory)(phoneDirectory)).Name), (DirectoryType)((int)((PhoneDirectory)(phoneDirectory)).Type), (((PhoneDirectory)(phoneDirectory)).Parameter.Count))));
							break;
						case 9:
						{
							int num10 = num11;
							if (!self.RuntimeGroupDynamicMembers.TryGetValue(directoryId, out value))
							{
								num12 = num10;
								num = 15;
							}
							else
							{
								num12 = num10;
								num = 14;
							}
							continue;
						}
						case 2:
							count = self.RuntimeGroupStaticMembers[directoryId].Count;
							goto IL_04d6;
						case 4:
							num2 = num3;
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0537;
						case 20:
							count = ((PhoneDirectory)(phoneDirectory)).Parameter.Count;
							if (self.RuntimeGroupStaticMembers.ContainsKey(directoryId))
							{
								num = 2;
								continue;
							}
							goto IL_04d6;
						case 5:
							if (string.IsNullOrEmpty(text))
							{
								num = 6;
								continue;
							}
							goto IL_03eb;
						case 21:
							if (!text.StartsWith("("))
							{
								break;
							}
							goto IL_0441;
						case 22:
							{
								num2 = num3;
								num4 = list.Count;
								goto IL_0537;
							}
							IL_0311:
							num = 13;
							continue;
							IL_04d6:
							num = 7;
							continue;
							IL_02e1:
							num = 16;
							continue;
							IL_04ed:
							num11 = count2;
							num = 9;
							continue;
							IL_03eb:
							num = 20;
							continue;
							IL_0537:
							num8 = num4;
							num6 = num2;
							num = 18;
							continue;
							IL_0441:
							num = 19;
							continue;
							IL_02bb:
							num = 1;
							continue;
						}
						break;
					}
					return text;
				}
				}
			}
		}

		public static void AddChatInfo(this YIUI_PhoneComponent self, ChatInfo chatInfo)
		{
			int num = 2;
			int friendId = default;
			ChatItemData chatItemData = default;
			int friendId2 = default;
			Scene scene = default;
			bool flag2 = default;
			int num10 = default;
			PhoneDirectory phoneDirectory = default;
			List<int> list3 = default;
			StoryComponent storyComponent = default;
			object obj = default;
			List<int> list = default;
			int num6 = default;
			bool flag3 = default;
			int num9 = default;
			List<int> list2 = default;
			bool flag = default;
			int num5 = default;
			IStoryDataProvider storyDataProvider = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				int num11;
				int num8;
				int num7;
				int num4;
				switch (num)
				{
				case 27:
					if (friendId != chatItemData.directory.DirectoryId)
					{
						num = 8;
						continue;
					}
					goto IL_02f4;
				case 3:
					if (chatInfo.chatOptionItemDatas != null)
					{
						num = 4;
						continue;
					}
					goto IL_027b;
				case 10:
					Log.Error((string)(ZString.Format((string)("不存在的联系人ID:{0} 消息忽略"), (chatItemData.directory.DirectoryId))));
					return;
				case 11:
					obj2 = null;
					goto IL_051d;
				case 12:
					num11 = 0;
					goto IL_04f3;
				case 23:
					Log.LogError((string)(ZString.Format((string)("[群聊消息拦截] 发送者ID:{0} 不在群聊ID:{1} 的运行时静态成员列表中，消息被忽略"), (friendId2), (chatItemData.directory.DirectoryId))));
					return;
				case 21:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 11;
					}
					else
					{
						scene = clientScene;
						num = 7;
					}
					continue;
				}
				case 18:
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_052b;
				case 20:
					num7 = 1;
					goto IL_0547;
				case 30:
					num4 = 1;
					goto IL_0539;
				case 1:
					if (chatItemData.directory.FriendId == PhoneCommon.SelfId)
					{
						num = 3;
						continue;
					}
					goto IL_027b;
				case 17:
				{
					int to = chatItemData.directory.To;
					ChatItemData chatItemData2 = chatItemData;
					TraceRt.ViewEnter((308942899));
					DirectoryFriend directory = (DirectoryFriend)(to);
					TraceRt.ViewExit();
					chatItemData2.directory = directory;
					chatItemData.directory.FriendId = PhoneCommon.SelfId;
					goto IL_02da;
				}
				case 9:
					flag2 = (byte)num10 != 0;
					num = ((((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)(1)) ? 15 : 29);
					continue;
				case 7:
					obj2 = ((Entity)(scene)).GetComponent<StoryComponent>();
					goto IL_051d;
				case 13:
					if (!list3.Contains(friendId))
					{
						num = 24;
						continue;
					}
					goto IL_01fd;
				case 22:
					storyComponent = (StoryComponent)obj;
					num = ((storyComponent == null) ? 18 : 16);
					continue;
				case 16:
					num8 = (((StoryComponent)(storyComponent)).IsPhoneStoryReviewing() ? 1 : 0);
					goto IL_052b;
				case 29:
					if (((PhoneDirectory)(phoneDirectory)).Type == (DirectoryType)2)
					{
						num = 26;
						continue;
					}
					goto IL_06dc;
				case 24:
					num7 = (list.Contains(friendId) ? 1 : 0);
					goto IL_0547;
				default:
					chatItemData = chatInfo.chatItemData;
					if (chatItemData.directory.DirectoryId == PhoneCommon.SelfId)
					{
						num = 17;
						continue;
					}
					goto IL_02da;
				case 28:
					if (chatItemData.directory.DirectoryId != friendId2)
					{
						num = 23;
						continue;
					}
					goto IL_06dc;
				case 25:
					if (num6 == 0)
					{
						num = 13;
						continue;
					}
					goto IL_01fd;
				case 4:
					num11 = ((chatInfo.chatOptionItemDatas.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_04f3;
				case 0:
					flag3 = (byte)num9 != 0;
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((chatItemData.directory.DirectoryId));
					num = ((phoneDirectory != null) ? 21 : 10);
					continue;
				case 19:
					if (!list2.Contains(friendId2))
					{
						num = 28;
						continue;
					}
					goto IL_06dc;
				case 26:
					list3 = YIUI_PhoneComponentSystem.EnsureStaticList((YIUI_PhoneComponent)(self), (chatItemData.directory.DirectoryId), (PhoneDirectory)(phoneDirectory));
					list = YIUI_PhoneComponentSystem.EnsureDynamicList((YIUI_PhoneComponent)(self), (chatItemData.directory.DirectoryId), (PhoneDirectory)(phoneDirectory));
					((YIUI_PhoneComponent)(self)).EnsureTeamGroupSnapshot((chatItemData.directory.DirectoryId), (PhoneDirectory)(phoneDirectory));
					friendId = chatItemData.directory.FriendId;
					if (friendId != PhoneCommon.SelfId)
					{
						num = 27;
						continue;
					}
					goto IL_02f4;
				case 14:
					flag = (byte)num5 != 0;
					if (!flag)
					{
						num = 5;
						continue;
					}
					goto IL_06cd;
				case 5:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider != null)
					{
						num = 6;
						continue;
					}
					goto IL_06cd;
				case 8:
					num4 = ((friendId == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0539;
				case 15:
					list2 = YIUI_PhoneComponentSystem.EnsureStaticList((YIUI_PhoneComponent)(self), (chatItemData.directory.DirectoryId), (PhoneDirectory)(phoneDirectory));
					friendId2 = chatItemData.directory.FriendId;
					if (!flag2)
					{
						num = 19;
						continue;
					}
					goto IL_06dc;
				case 6:
					{
						List<int>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0608:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (num3 == friendId)
										{
											num = 4;
											continue;
										}
										break;
									case 4:
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										goto end_IL_0567;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0567;
										}
										num = 0;
										continue;
									case 1:
										num3 = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetPhoneId((num2));
										if (num3 > 0)
										{
											num = 3;
											continue;
										}
										break;
									default:
									{
										int current = enumerator.Current;
										num2 = (int)((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((current - (1)));
										if (num2 > 0)
										{
											num = 1;
											continue;
										}
										break;
									}
									}
									goto IL_0608;
									continue;
									end_IL_0567:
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
						goto IL_06cd;
					}
					IL_02f4:
					num = 30;
					continue;
					IL_06cd:
					if (!flag2 && !flag)
					{
						num = 1;
						break;
					}
					goto IL_06dc;
					IL_0539:
					num6 = num4;
					num = 25;
					continue;
					IL_0547:
					num5 = num7;
					num = 14;
					continue;
					IL_052b:
					num10 = num8;
					num = 9;
					continue;
					IL_027b:
					num = 12;
					continue;
					IL_06dc:
					num = 0;
					break;
					IL_04f3:
					num9 = num11;
					num = 0;
					continue;
					IL_051d:
					obj = obj2;
					num = 22;
					continue;
					IL_01fd:
					num = 20;
					continue;
					IL_02da:
					num = 1;
					continue;
				}
				break;
			}
			switch (num)
			{
			default:
				Log.LogError((string)(ZString.Format((string)("[TEAMGROUP消息拦截] 发送者ID/位置:{0} 既不在静态列表也不在动态列表中（GroupId:{1}），消息被忽略"), (friendId), (chatItemData.directory.DirectoryId))));
				break;
			case 0:
				self.DirectoryIdChatOptionsDic[chatItemData.directory.DirectoryId] = chatInfo.chatOptionItemDatas;
				YIUI_PhoneComponentSystem.EnsureFriendItemData((YIUI_PhoneComponent)(self), (ChatItemData)(chatItemData));
				((BindableProperty<ChatInfo>)(((YIUI_PhoneComponent)(self)).ChatInfoProperty)).SetValueAndForceNotify((ChatInfo)(chatInfo));
				((YIUI_PhoneComponent)(self)).AddMsg((ChatItemData)(chatItemData), ((flag3 ? ((byte)1) : ((byte)0))) != 0);
				break;
			}
		}

		private unsafe static void EnsureFriendItemData(this YIUI_PhoneComponent self, ChatItemData chatItemData)
		{
			int num = 3;
			int directoryId = default;
			ChatItemData chatItemData2 = default;
			string empty = default;
			object obj2 = default;
			List<ChatItemData> list = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (chatItemData.ItemType != (ChatItemType)6)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					directoryId = chatItemData.directory.DirectoryId;
					if (directoryId != PhoneCommon.SelfId)
					{
						num = 4;
						break;
					}
					return;
				default:
					if (self.friendItemDataList == null)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					if (chatItemData.ItemType != (ChatItemType)7)
					{
						num = 2;
						break;
					}
					return;
				case 4:
				{
					List<FriendItemData>.Enumerator enumerator = self.friendItemDataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00bc:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00ab;
									}
									num = 1;
									continue;
								}
								if (enumerator.Current.DirectoryId == directoryId)
								{
									return;
								}
								goto IL_00bc;
								continue;
								end_IL_00ab:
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
						object obj;
						switch (num)
						{
						case 4:
							YIUI_PhoneComponentSystem.ConvertToRecentMsg((ChatItemData)(chatItemData2), ref empty);
							goto IL_0247;
						case 0:
						{
							List<FriendItemData> friendItemDataList = self.friendItemDataList;
							FriendItemData friendItemData = new FriendItemData
							{
								DirectoryId = directoryId,
								RedPoint = ((YIUI_PhoneComponent)(self)).CheckRedPoint((ChatItemData)(chatItemData))
							};
							string text = empty;
							TraceRt.ViewEnter((0x10D4E597 ^ 316329251));
							PhoneTxt recentMsg = (PhoneTxt)(string)(text);
							TraceRt.ViewExit();
							friendItemData.RecentMsg = recentMsg;
							friendItemDataList.Add(friendItemData);
							self.FriendListChange = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							Log.LogInfo((string)(ZString.Format((string)("[好友列表] 收到消息时新建联系人 DirectoryId={0}"), (directoryId))));
							return;
						}
						case 1:
							chatItemData2 = (ChatItemData)obj2;
							if (chatItemData2 != null)
							{
								num = 4;
								continue;
							}
							goto IL_0247;
						default:
							empty = string.Empty;
							list = ((ChatDatasManager)(ChatDatasManager.Instance)).GetChatDatas((directoryId));
							if (list == null)
							{
								obj = null;
								break;
							}
							num = 3;
							continue;
						case 3:
							{
								obj = YIUI_PhoneComponentSystem.GetRecentChatItem((List<ChatItemData>)(list));
								break;
							}
							IL_0247:
							num = 0;
							continue;
						}
						obj2 = obj;
						num = 1;
					}
				}
				}
			}
		}

		public static void AddMsg(this YIUI_PhoneComponent self, ChatItemData chatItemData, bool isWaitSelfSend = false)
		{
			int num;
			if (!isWaitSelfSend)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00eb;
			IL_00eb:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					YIUI_PhoneComponentSystem.SetNewMsg((YIUI_PhoneComponent)(self), (ChatItemData)(chatItemData));
					goto IL_00e0;
				case 1:
					((HashSet<int>)(self.NewStoryDirectorys)).Add((chatItemData.directory.DirectoryId));
					return;
				case 3:
					YIUI_PhoneComponentSystem.OnHandleFriendItemData((YIUI_PhoneComponent)(self), (ChatItemData)(chatItemData));
					((YIUI_PhoneComponent)(self)).ResetHasRedPoint();
					YIUI_PhoneComponentSystem.OnHandleWithdraw((YIUI_PhoneComponent)(self), (ChatItemData)(chatItemData));
					if (!isWaitSelfSend)
					{
						num = 2;
						continue;
					}
					goto IL_00e0;
				case 0:
					((ChatDatasManager)(ChatDatasManager.Instance)).Add((ChatItemData)(chatItemData));
					break;
				default:
					if (chatItemData.ItemType != (ChatItemType)5)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					{
						if (chatItemData.directory.DirectoryId != PhoneCommon.SelfId)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_00e0:
					num = 5;
					continue;
				}
				break;
			}
			goto IL_00eb;
		}

		private static void SetNewMsg(this YIUI_PhoneComponent self, ChatItemData chatItemData)
		{
			<>c__DisplayClass41_0 obj = default;
						goto __obf_state_436_default;
			__obf_state_436_2:
				if (obj.chatItemData.ItemType == (ChatItemType)7)
				{
					goto IL_003a;
				}
				goto __obf_state_436_0;
			__obf_state_436_1:
				((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add((YIUI_PhoneComponent.ShowEndOrLineDelay), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(obj.<SetNewMsg>b__0)), (((byte)(0))) != 0);
				return;
			__obf_state_436_default:
				obj = new <>c__DisplayClass41_0();
				obj.self = self;
				obj.chatItemData = chatItemData;
				if (obj.chatItemData.ItemType != (ChatItemType)6)
				{
					goto __obf_state_436_2;
				}
				goto IL_003a;
			__obf_state_436_0:
				{
					((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(obj.self)).NewMsgProperty)).SetValueAndForceNotify((ChatItemData)(obj.chatItemData));
					return;
				}
			IL_003a:
				goto __obf_state_436_1;


		}

		private static void OnHandleWithdraw(this YIUI_PhoneComponent self, ChatItemData chatItemData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (chatItemData.ItemType != (ChatItemType)5)
					{
						return;
					}
					break;
				case 1:
					YIUI_PhoneComponentSystem.HandleWithdraw((YIUI_PhoneComponent)(self), (ChatItemData)(chatItemData));
					return;
				}
				num = 1;
			}
		}

		private static void HandleWithdraw(this YIUI_PhoneComponent self, ChatItemData chatItemData)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			string text = default;
			PhoneDirectory phoneDirectory = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((chatItemData.WithdrawMsgIds[num2] == self.currnetChatItemDataList[num3].ID) ? 0 : 5);
					break;
				case 1:
				{
					string text2 = text + "撤回了消息";
					TraceRt.ViewEnter((0x2910E50D ^ 636909911));
					PhoneTxt phoneMsg = (PhoneTxt)(string)(text2);
					TraceRt.ViewExit();
					chatItemData.PhoneMsg = phoneMsg;
					self.currnetChatItemDataList.RemoveAt(num3);
					self.currnetChatItemDataList.Insert(num3, chatItemData);
					goto IL_01ce;
				}
				case 9:
					if (num2 >= chatItemData.WithdrawMsgIds.Length)
					{
						goto IL_01ce;
					}
					num = 4;
					break;
				case 2:
					if (num3 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 8;
					break;
				default:
					num3 = self.currnetChatItemDataList.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01f3;
				case 8:
					num2 = 0;
					goto IL_017c;
				case 6:
					text = ((PhoneDirectory)(phoneDirectory)).Name;
					goto IL_012e;
				case 7:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01f3;
				case 0:
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((self.currnetChatItemDataList[num3].directory.FriendId));
					text = string.Empty;
					if (phoneDirectory != null)
					{
						num = 6;
						break;
					}
					goto IL_012e;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_017c;
					}
					IL_012e:
					num = 1;
					break;
					IL_017c:
					num = 9;
					break;
					IL_01f3:
					num = 2;
					break;
					IL_01ce:
					num = 7;
					break;
				}
			}
		}

		public static void OnEvt_MsgChange(this YIUI_PhoneComponent self, Evt_MsgChange evt)
		{
			int num = 3;
			int num3 = default;
			ChatItemData chatItemData = default;
			int num4 = default;
			FriendItemData current = default;
			List<ChatItemData> list = default;
			int num2 = default;
			List<ChatItemData> list3 = default;
			DirectoryFriend directoryFriend = default;
			FriendItemData current2 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num3 = -1;
					if (chatItemData == null)
					{
						num = 2;
						break;
					}
					num = 11;
					goto IL_02fd;
				case 0:
					num = ((self.currnetChatItemDataList[num4].ID == evt.ChangeMsgId) ? 7 : 10);
					break;
				case 10:
					num4 -= 1;
					goto IL_0077;
				default:
					num = ((evt.ChangeMsgId != 0L) ? 4 : 5);
					break;
				case 2:
					if (self.friendItemDataList != null)
					{
						num = 8;
						break;
					}
					goto IL_036d;
				case 5:
					Log.LogError((string)("[变更信息] ChangeMsgId=0，忽略"));
					return;
				case 7:
					chatItemData = self.currnetChatItemDataList[num4];
					chatItemData.PhoneMsg = evt.NewMsg;
					goto IL_00d7;
				case 4:
					chatItemData = null;
					if (self.currnetChatItemDataList != null)
					{
						num = 1;
						break;
					}
					goto IL_00d7;
				case 6:
					if (num4 >= 0)
					{
						num = 0;
						break;
					}
					goto IL_00d7;
				case 1:
					num4 = self.currnetChatItemDataList.Count - (1);
					goto IL_0077;
				case 8:
					{
						List<FriendItemData>.Enumerator enumerator = self.friendItemDataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_026f:
								num = 4;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										list = ((ChatDatasManager)(ChatDatasManager.Instance)).GetChatDatas((current.DirectoryId));
										if (list != null)
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										chatItemData = list[num2];
										chatItemData.PhoneMsg = evt.NewMsg;
										num3 = current.DirectoryId;
										goto IL_022e;
									case 2:
										num2 -= 1;
										goto IL_0208;
									case 5:
										num = ((list[num2].ID == evt.ChangeMsgId) ? 0 : 2);
										continue;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0183;
									case 6:
										if (num2 >= 0)
										{
											num = 5;
											continue;
										}
										goto IL_022e;
									case 3:
										{
											num2 = ExprUtility.Subtract((list.Count), (1));
											goto IL_0208;
										}
										IL_0208:
										num = 6;
										continue;
										IL_022e:
										if (chatItemData == null)
										{
											break;
										}
										goto end_IL_0183;
									}
									goto IL_026f;
									continue;
									end_IL_0183:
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
						goto IL_036d;
					}
					IL_0077:
					num = 6;
					break;
					IL_00d7:
					num = 9;
					break;
					IL_02fd:
					while (true)
					{
						int num5;
						switch (num)
						{
						case 8:
							((HashSet<ulong>)(self.PendingSeenChangeMsgIds)).Add((chatItemData.ID));
							goto IL_03a1;
						case 9:
							list3 = ((ChatDatasManager)(ChatDatasManager.Instance)).GetChatDatas((num3));
							if (list3 != null)
							{
								num = 7;
								continue;
							}
							goto IL_057b;
						case 0:
							if (num3 > 0)
							{
								num = 9;
								continue;
							}
							goto IL_057b;
						case 4:
							break;
						case 5:
							Log.LogError((string)("[变更信息] 目标消息不存在 ID:{0}，已跳过"), (evt.ChangeMsgId));
							YIUI_PhoneComponentSystem.ReleaseSeenConfirm((YIUI_PhoneComponent)(self), (evt));
							return;
						case 7:
							if (list3.Count > 0)
							{
								num = 2;
								continue;
							}
							goto IL_057b;
						default:
						{
							DirectoryFriend directory = chatItemData.directory;
							if (directory == null)
							{
								directoryFriend = directory;
								num = 1;
							}
							else
							{
								directoryFriend = directory;
								num = 3;
							}
							continue;
						}
						case 3:
							num5 = directoryFriend.DirectoryId;
							goto IL_04a5;
						case 1:
							num5 = -1;
							goto IL_04a5;
						case 2:
						{
							List<ChatItemData> list2 = list3;
							if (list2[list2.Count - (1)].ID == chatItemData.ID)
							{
								num = 6;
								continue;
							}
							goto IL_057b;
						}
						case 10:
							if (evt.NeedConfirmSeen)
							{
								num = 8;
								continue;
							}
							goto IL_03a1;
						case 6:
							{
								List<FriendItemData>.Enumerator enumerator = self.friendItemDataList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_04ff:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 1:
												current2.RecentMsg = evt.NewMsg;
												self.FriendListChange = (byte)(1) != 0;
												goto end_IL_04c8;
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_04c8;
												}
												num = 2;
												continue;
											}
											current2 = enumerator.Current;
											if (current2.DirectoryId == num3)
											{
												num = 1;
												continue;
											}
											goto IL_04ff;
											continue;
											end_IL_04c8:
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
								goto IL_057b;
							}
							IL_04a5:
							num6 = num5;
							num = 4;
							continue;
							IL_03a1:
							num = 0;
							continue;
							IL_057b:
							switch (0)
							{
							}
							((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(self)).MsgChangeProperty)).SetValueAndForceNotify((ChatItemData)(chatItemData));
							return;
						}
						break;
					}
					num3 = num6;
					goto IL_036d;
					IL_036d:
					num = ((chatItemData != null) ? 10 : 5);
					goto IL_02fd;
				}
			}
		}

		private static void ReleaseSeenConfirm(this YIUI_PhoneComponent self, Evt_MsgChange evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!evt.NeedConfirmSeen)
					{
						return;
					}
					break;
				case 1:
					((HashSet<ulong>)(self.PendingSeenChangeMsgIds)).Remove((evt.ChangeMsgId));
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_MsgChangeSeen
					{
						MsgId = evt.ChangeMsgId
					}));
					return;
				}
				num = 1;
			}
		}

		private unsafe static void OnHandleFriendItemData(this YIUI_PhoneComponent self, ChatItemData chatItemData)
		{
			int num = 0;
			FriendItemData current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (chatItemData.ItemType != (ChatItemType)7)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					if (!chatItemData.isSendOver)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (chatItemData.ItemType != (ChatItemType)6)
					{
						num = 2;
						break;
					}
					return;
				case 1:
				{
					((YIUI_PhoneComponent)(self)).EnsureFriendListContext();
					self.FriendListChange = (byte)(1) != 0;
					string empty = string.Empty;
					bool flag = YIUI_PhoneComponentSystem.ConvertToRecentMsg((ChatItemData)(chatItemData), ref empty);
					List<FriendItemData>.Enumerator enumerator = self.friendItemDataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_010b:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00b3;
									}
									num = 2;
									continue;
								default:
									goto IL_00ec;
								case 3:
								{
									FriendItemData friendItemData = current;
									string text = empty;
									TraceRt.ViewEnter((393682377));
									PhoneTxt recentMsg = (PhoneTxt)(string)(text);
									TraceRt.ViewExit();
									friendItemData.RecentMsg = recentMsg;
									break;
								}
								case 1:
									current.RedPoint = ((YIUI_PhoneComponent)(self)).CheckRedPoint((ChatItemData)(chatItemData));
									return;
								}
								goto IL_0162;
								IL_00ec:
								current = enumerator.Current;
								if (chatItemData.directory.DirectoryId != current.DirectoryId)
								{
									goto IL_010b;
								}
								if (flag)
								{
									num = 3;
									continue;
								}
								goto IL_0162;
								IL_0162:
								num = 1;
								continue;
								end_IL_00b3:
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
					while (true)
					{
						switch (num)
						{
						default:
							if (chatItemData.directory.DirectoryId != PhoneCommon.SelfId)
							{
								break;
							}
							return;
						case 0:
						{
							List<FriendItemData> friendItemDataList = self.friendItemDataList;
							FriendItemData friendItemData2 = new FriendItemData
							{
								DirectoryId = chatItemData.directory.DirectoryId,
								RedPoint = ((YIUI_PhoneComponent)(self)).CheckRedPoint((ChatItemData)(chatItemData))
							};
							string text2 = empty;
							TraceRt.ViewEnter((352876347));
							PhoneTxt recentMsg2 = (PhoneTxt)(string)(text2);
							TraceRt.ViewExit();
							friendItemData2.RecentMsg = recentMsg2;
							friendItemDataList.Add(friendItemData2);
							return;
						}
						}
						num = 0;
					}
				}
				}
			}
		}

		public static bool CheckRedPoint(this YIUI_PhoneComponent self, ChatItemData chatItemData)
		{
						goto __obf_state_437_default;
			__obf_state_437_2:
				if (chatItemData.IsRead)
				{
					goto IL_0038;
				}
				goto __obf_state_437_0;
			__obf_state_437_1:
				return ((YIUI_PhoneComponent)(self)).GetChatOptionItemDatas((chatItemData.directory.DirectoryId)).Count > ExprUtility.Multiply((-1691519837), (0));
			__obf_state_437_default:
				if (((BindableProperty<int>)(((YIUI_PhoneComponent)(self)).GetCurDirectoryId())).Value != chatItemData.directory.DirectoryId)
				{
					goto __obf_state_437_2;
				}
				goto IL_0038;
			__obf_state_437_0:
				{
					return (byte)(1) != 0;
				}
			IL_0038:
				goto __obf_state_437_1;


		}

		public static BindableProperty<int> GetCurDirectoryId(this YIUI_PhoneComponent self)
		{
			StoryComponent storyComponent2 = default;
						goto __obf_state_438_default;
			__obf_state_438_0:
				{
					Scene scene = ((Entity)(self)).ClientScene();
					int num2 = 1;
					int num3 = 0;
					TraceRt.ViewEnter((269490430));
					StoryComponent storyComponent3 = ((Entity)(scene)).AddComponent<StoryComponent, bool>((((byte)num2)) != 0, (((byte)num3)) != 0);
					TraceRt.ViewExit();
					storyComponent2 = storyComponent3;
					goto IL_001a;
				}
			__obf_state_438_default:
				storyComponent2 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<StoryComponent>();
				if (storyComponent2 == null)
				{
					goto __obf_state_438_0;
				}
				goto IL_001a;
			__obf_state_438_1:
				{
					StoryComponent storyComponent = storyComponent2;
					TraceRt.ViewEnter((468529511));
					StoryPhoneComponent storyPhoneComponent = ((Entity)(storyComponent)).GetOrAddComponent<StoryPhoneComponent>();
					TraceRt.ViewExit();
					return ((StoryPhoneComponent)(storyPhoneComponent)).CurDirectoryId;
				}
			IL_001a:
				goto __obf_state_438_1;


		}

		public static void ResetHasRedPoint(this YIUI_PhoneComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (self.friendItemDataList == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (!self.FriendListChange)
					{
						return;
					}
					num = 0;
					break;
				case 2:
				{
					List<FriendItemData>.Enumerator enumerator = self.friendItemDataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0090:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									((BindableProperty<bool>)(self.HasRedPoint)).Value = (((byte)(1))) != 0;
									return;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_005c;
								}
								if (enumerator.Current.RedPoint)
								{
									num = 0;
									continue;
								}
								goto IL_0090;
								continue;
								end_IL_005c:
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
					((BindableProperty<bool>)(self.HasRedPoint)).Value = (((byte)(0))) != 0;
					return;
				}
				}
			}
		}

		public static void ClearRedPoint(this YIUI_PhoneComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.friendItemDataList == null)
					{
						return;
					}
					break;
				case 1:
				{
					List<FriendItemData>.Enumerator enumerator = self.friendItemDataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0083:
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
									goto end_IL_0045;
								}
								enumerator.Current.RedPoint = (byte)(0) != 0;
								goto IL_0083;
								continue;
								end_IL_0045:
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
					((BindableProperty<bool>)(self.HasRedPoint)).Value = (((byte)(0))) != 0;
					return;
				}
				}
				num = 1;
			}
		}

		public static void SetIsRead(this YIUI_PhoneComponent self, FriendItemData friendItemData)
		{
			bool flag = ((YIUI_PhoneComponent)(self)).GetChatOptionItemDatas((friendItemData.DirectoryId)).Count > ExprUtility.Multiply((-1691519837), (0));
			self.FriendListChange = ((friendItemData.RedPoint == flag) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			friendItemData.RedPoint = flag;
			((YIUI_PhoneComponent)(self)).ResetHasRedPoint();
		}

		private static bool ConvertToRecentMsg(ChatItemData chatItemData, ref string newRecentMsg)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					Emoji emoji = ((TbEmoji)(((Tables)(CfgManager.tables)).TbEmoji)).Get((chatItemData.EmojiId));
					newRecentMsg = ZString.Format((string)("[emoji:{0}]"), (string)(((Emoji)(emoji)).Name));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				case 1:
					return (byte)(0) != 0;
				case 6:
					newRecentMsg = " [链接分享]";
					return (byte)(1) != 0;
				case 4:
					newRecentMsg = EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(chatItemData.PhoneMsg)));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					newRecentMsg = EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(chatItemData.PhoneMsg)));
					return (byte)(1) != 0;
				case 7:
					newRecentMsg = "图片";
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = chatItemData.ItemType switch
				{
					ChatItemType.System => 1, 
					ChatItemType.Characters => 4, 
					ChatItemType.Link => 6, 
					ChatItemType.Withdraw => 0, 
					ChatItemType.Image => 7, 
					ChatItemType.Emoji => 5, 
					_ => 3, 
				};
			}
		}

		public static void SaveAllHistory(this YIUI_PhoneComponent self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (YIUI_PhoneComponentSystem.IsFriendListPersistable((self.FriendListScriptId), ((self.FriendListReviewing ? ((byte)1) : ((byte)0))) != 0))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					YIUI_PhoneComponentSystem.SaveFriendItemHistory((YIUI_PhoneComponent)(self), (self.FriendListScriptId));
					return;
				}
				((YIUI_PhoneComponent)(self)).EnsureFriendListContext();
				if (!self.FriendListChange)
				{
					return;
				}
				num = 0;
			}
		}

		public static void SaveHistory(this YIUI_PhoneComponent self, int directoryId)
		{
			int num = 7;
			int num3 = default;
			FriendItemData friendItemData = default;
			int num2 = default;
			List<FriendItemData> list = default;
			bool flag = default;
			Scene scene = default;
			LocalStorageComponent localStorageComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 8:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_008f;
				case 3:
					friendItemData = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01fc;
				case 13:
					friendItemData = self.friendItemDataList[num2];
					goto IL_0132;
				case 4:
					list.Add(friendItemData);
					goto IL_0283;
				case 15:
					num = ((self.friendItemDataList[num2].DirectoryId != directoryId) ? 2 : 13);
					break;
				case 10:
					flag = (byte)(1) != 0;
					list[num3] = friendItemData;
					goto IL_01b8;
				case 11:
					num = ((list[num3].DirectoryId != directoryId) ? 8 : 10);
					break;
				case 14:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					list = YIUI_PhoneComponentSystem.GetFriendItemListHistory((YIUI_PhoneComponent)(self));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008f;
				case 2:
					num2 += 1;
					goto IL_01fc;
				case 16:
				{
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 0;
					}
					else
					{
						scene = scene2;
						num = 6;
					}
					break;
				}
				case 5:
					if (num3 < list.Count)
					{
						num = 11;
						break;
					}
					goto IL_01b8;
				case 12:
					if (num2 < self.friendItemDataList.Count)
					{
						num = 15;
						break;
					}
					goto IL_0132;
				case 17:
					if (YIUI_PhoneComponentSystem.IsFriendListPersistable((self.FriendListScriptId), ((self.FriendListReviewing ? ((byte)1) : ((byte)0))) != 0))
					{
						num = 3;
						break;
					}
					return;
				case 6:
					obj2 = ((Entity)(scene)).LocalStorageComp();
					goto IL_02b9;
				case 0:
					obj2 = null;
					goto IL_02b9;
				default:
					((YIUI_PhoneComponent)(self)).EnsureFriendListContext();
					if (!self.FriendListChange)
					{
						return;
					}
					num = 17;
					break;
				case 1:
					localStorageComponent = (LocalStorageComponent)obj;
					if (localStorageComponent == null)
					{
						return;
					}
					num = 9;
					break;
				case 9:
					{
						YIUI_PhoneComponentSystem.MigrateLegacyFriendItemHistory((self.FriendListScriptId));
						((LocalStorageComponent)(localStorageComponent)).SaveAccountFile((FriendItemHistoryData)(new FriendItemHistoryData
						{
							FriendItemDatas = list,
							TeamGroupMemberSnapshot = YIUI_PhoneComponentSystem.BuildTeamGroupSnapshotEntries((YIUI_PhoneComponent)(self))
						}), (string)(ZString.Format((string)("FriendItemHistoryData/{0}"), (self.FriendListScriptId))));
						return;
					}
					IL_02b9:
					obj = obj2;
					num = 1;
					break;
					IL_01fc:
					num = 12;
					break;
					IL_0283:
					num = 16;
					break;
					IL_0132:
					if (friendItemData == null)
					{
						return;
					}
					num = 14;
					break;
					IL_008f:
					num = 5;
					break;
					IL_01b8:
					if (!flag)
					{
						num = 4;
						break;
					}
					goto IL_0283;
				}
			}
		}

		public static void DeletePhoneHistory(this YIUI_PhoneComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					Log.Info((string)(">>DeletePhoneHistory"));
					((YIUI_PhoneComponent)(self)).EnsureFriendListContext();
					((ChatDatasManager)(ChatDatasManager.Instance)).DeleteAll();
					if (!PhoneStorageContextUtil.IsInStoryReviewScope())
					{
						YIUI_PhoneComponentSystem.DeleteAllFriendItemHistoryFiles();
					}
					break;
				case 0:
					YIUI_PhoneComponentSystem.ReloadFriendItemList((YIUI_PhoneComponent)(self));
					((YIUI_PhoneComponent)(self)).UpdateFriendList((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					self.currnetChatItemDataList = new List<ChatItemData>();
					self.RuntimeGroupStaticMembers.Clear();
					self.RuntimeGroupDynamicMembers.Clear();
					self.TeamGroupMemberSnapshot.Clear();
					self.FriendListChange = (byte)(1) != 0;
					((YIUI_PhoneComponent)(self)).SaveAllHistory();
					((BindableProperty<int>)(((YIUI_PhoneComponent)(self)).GetCurDirectoryId())).DispatchValueChangeEvent();
					return;
				}
				num = 0;
			}
		}

		private static void DeleteAllFriendItemHistoryFiles()
		{
			int num = 4;
			Scene scene2 = default;
			LocalStorageComponent localStorageComponent = default;
			object obj2 = default;
			string text2 = default;
			string text3 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					Scene scene = SceneUtil.FirstClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 0;
					}
					else
					{
						scene2 = scene;
						num = 2;
					}
					break;
				}
				case 0:
					obj = null;
					goto IL_0092;
				case 5:
					localStorageComponent = (LocalStorageComponent)obj2;
					if (localStorageComponent != null)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					if (localStorageComponent.CurrentUid != 0L)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					obj = ((Entity)(scene2)).LocalStorageComp();
					goto IL_0092;
				case 1:
					{
						string text = ((LocalStorageComponent)(localStorageComponent)).FormatAccountStorageFolder((string)("FriendItemHistoryData"));
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									Directory.Delete(text, (byte)(1) != 0);
									break;
								default:
									if (!string.IsNullOrEmpty(text))
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									if (Directory.Exists(text))
									{
										num = 0;
										continue;
									}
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
							{
								Exception ex2 = ex;
								Log.LogError((string)("【{0}】 删除联系人列表目录失败，路径 {1}，操作异常 {2}"), (string)("YIUI_PhoneComponent"), (string)(text), (Exception)(ex2));
								break;
							}
							}
						}
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								((LocalStorageComponent)(localStorageComponent)).DeleteAccountFile((string)(text2));
								return;
							case 1:
								if (File.Exists(text3))
								{
									num = 0;
									continue;
								}
								return;
							}
							text2 = "FriendItemHistoryData";
							text3 = ((LocalStorageComponent)(localStorageComponent)).FormatAccountStoragePath((string)(text2));
							if (!string.IsNullOrEmpty(text3))
							{
								num = 1;
								continue;
							}
							return;
						}
					}
					IL_0092:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}

		public static void UpdateFriendList(this YIUI_PhoneComponent self, bool resetRename = false)
		{
			int num = 4;
			int num2 = default;
			FriendItemData friendItemData = default;
			ChatItemData chatItemData = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					self.friendItemDataList.RemoveAt(num2);
					goto IL_0053;
				case 2:
					friendItemData.RecentMsg = chatItemData.PhoneMsg;
					friendItemData.RedPoint = (chatItemData.IsRead ? 1 : 0) == 0;
					goto IL_0053;
				case 1:
					num = ((num2 < 0) ? 5 : 3);
					break;
				case 3:
					friendItemData = self.friendItemDataList[num2];
					if (resetRename)
					{
						num = 7;
						break;
					}
					goto IL_0174;
				default:
					((YIUI_PhoneComponent)(self)).EnsureFriendListContext();
					num2 = self.friendItemDataList.Count - (1);
					goto IL_00a0;
				case 6:
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00a0;
				case 7:
					friendItemData.RenameId = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0174;
				case 0:
					chatItemData = YIUI_PhoneComponentSystem.GetRecentChatItem((List<ChatItemData>)(((ChatDatasManager)(ChatDatasManager.Instance)).GetChatDatas((friendItemData.DirectoryId))));
					num = ((chatItemData != null) ? 2 : 8);
					break;
				case 5:
					{
						self.FriendListChange = (byte)(1) != 0;
						return;
					}
					IL_0053:
					num = 6;
					break;
					IL_00a0:
					num = 1;
					break;
					IL_0174:
					num = 0;
					break;
				}
			}
		}

		public static ChatItemData GetRecentChatItem(List<ChatItemData> chatList)
		{
			ChatItemData chatItemData = default;
			int num2 = default;
						goto __obf_state_439_default;
			__obf_state_439_5:
				if (chatItemData.ItemType != (ChatItemType)7)
				{
					goto __obf_state_439_2;
				}
				goto IL_0052;
			__obf_state_439_default:
				num2 = chatList.Count - (1);
				goto IL_00a8;
			__obf_state_439_0:
				chatItemData = chatList[num2];
				if (chatItemData.ItemType != (ChatItemType)6)
				{
					goto __obf_state_439_5;
				}
				goto IL_0052;
			__obf_state_439_3:
				if (num2 >= 0)
				{
					goto __obf_state_439_0;
				}
				return null;
			__obf_state_439_2:
				if (chatItemData.isSendOver)
				{
					return chatItemData;
				}
				goto IL_0052;
			__obf_state_439_4:
				{
					num2 -= 1;
					goto IL_00a8;
				}
			IL_00a8:
				goto __obf_state_439_3;
			IL_0052:
				goto __obf_state_439_4;


		}

		public static List<ChatOptionItemData> GetChatOptionItemDatas(this YIUI_PhoneComponent self)
		{
			return ((YIUI_PhoneComponent)(self)).GetChatOptionItemDatas((((BindableProperty<int>)(((YIUI_PhoneComponent)(self)).GetCurDirectoryId())).Value));
		}

		public static List<ChatOptionItemData> GetChatOptionItemDatas(this YIUI_PhoneComponent self, int directoryId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.DirectoryIdChatOptionsDic.ContainsKey(directoryId))
					{
						return new List<ChatOptionItemData>();
					}
					break;
				case 1:
					return self.DirectoryIdChatOptionsDic[directoryId];
				}
				num = 1;
			}
		}

		public static void ClearChatInfo(this YIUI_PhoneComponent self)
		{
						goto __obf_state_440_default;
			__obf_state_440_1:
				((BindableProperty<ChatInfo>)(((YIUI_PhoneComponent)(self)).ChatInfoProperty)).Value.OptionsDelayMS = 0;
				goto IL_0091;
			__obf_state_440_2:
				((BindableProperty<ChatInfo>)(((YIUI_PhoneComponent)(self)).ChatInfoProperty)).Value.chatOptionItemDatas?.Clear();
				goto __obf_state_440_1;
			__obf_state_440_default:
				if (((YIUI_PhoneComponent)(self)).ChatInfoProperty != null)
				{
					goto __obf_state_440_3;
				}
				goto IL_0091;
			__obf_state_440_3:
				if (((BindableProperty<ChatInfo>)(((YIUI_PhoneComponent)(self)).ChatInfoProperty)).Value != null)
				{
					goto __obf_state_440_2;
				}
				goto IL_0091;
			__obf_state_440_0:
				{
					((BindableProperty<int>)(((YIUI_PhoneComponent)(self)).OptionSelectIdx)).Value = (-1);
					((BindableProperty<ChatInfo>)(((YIUI_PhoneComponent)(self)).ChatInfoProperty)).DispatchValueChangeEvent();
					return;
				}
			IL_0091:
				goto __obf_state_440_0;


		}

		public static void RemoveChatOptionItemDatas(this YIUI_PhoneComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.DirectoryIdChatOptionsDic.ContainsKey(((BindableProperty<int>)(((YIUI_PhoneComponent)(self)).GetCurDirectoryId())).Value))
					{
						return;
					}
					break;
				case 0:
					self.DirectoryIdChatOptionsDic.Remove(((BindableProperty<int>)(((YIUI_PhoneComponent)(self)).GetCurDirectoryId())).Value);
					return;
				}
				num = 0;
			}
		}

		public static void SaveDirectoryChat(this YIUI_PhoneComponent self, int directoryId)
		{
			((YIUI_PhoneComponent)(self)).PhoneStoryFinish((default));
			((YIUI_PhoneComponent)(self)).SaveHistory((directoryId));
			((ChatDatasManager)(ChatDatasManager.Instance)).Save((directoryId));
		}

		public static List<int> BuildTeamGroupDefaultStaticList(PhoneDirectory cfg)
		{
			int num = ((cfg == null) ? 5 : 6);
			List<int> list2 = default;
			int? num2 = default;
			List<int> list = default;
			object obj = default;
			int current = default;
			while (true)
			{
				int? num3;
				object obj2;
				switch (num)
				{
				case 0:
					num3 = null;
					goto IL_0123;
				case 3:
					obj2 = ((PhoneDirectory)(cfg)).Parameter;
					goto IL_0131;
				case 6:
				{
					List<int> list3 = ((PhoneDirectory)(cfg)).Parameter;
					if (list3 == null)
					{
						list2 = list3;
						num = 0;
					}
					else
					{
						list2 = list3;
						num = 2;
					}
					continue;
				}
				default:
					num3 = null;
					goto IL_0123;
				case 7:
				{
					int? num4 = num2;
					list = new List<int>(num4.GetValueOrDefault() + (1)) { ExprUtility.Multiply((844946979), (919615360)) };
					if (cfg == null)
					{
						obj2 = null;
						goto IL_0131;
					}
					num = 3;
					continue;
				}
				case 2:
					num3 = list2.Count;
					goto IL_0123;
				case 1:
					if (obj != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						List<int>.Enumerator enumerator = ((PhoneDirectory)(cfg)).Parameter.GetEnumerator();
						try
						{
							while (true)
							{
								IL_018b:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										list.Add(current);
										break;
									default:
										current = enumerator.Current;
										if (!list.Contains(current))
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0159;
									}
									goto IL_018b;
									continue;
									end_IL_0159:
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
					IL_0123:
					num2 = num3;
					num = 7;
					continue;
					IL_0131:
					obj = obj2;
					num = 1;
					continue;
				}
				break;
			}
			return list;
		}

		private static List<int> EnsureDynamicList(YIUI_PhoneComponent self, int groupId, PhoneDirectory cfg)
		{
			int num = 0;
			List<int> value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((PhoneDirectory)(cfg)).DynamicParameter != null)
					{
						num = 2;
						continue;
					}
					goto IL_0115;
				case 1:
					value = new List<int>();
					if (cfg != null)
					{
						num = 3;
						continue;
					}
					goto IL_0115;
				default:
					if (!self.RuntimeGroupDynamicMembers.TryGetValue(groupId, out value))
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						List<SpeakerPosition>.Enumerator enumerator = ((PhoneDirectory)(cfg)).DynamicParameter.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00a7:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_008c;
										}
										num = 1;
										continue;
									}
									SpeakerPosition current = enumerator.Current;
									value.Add((int)current);
									goto IL_00a7;
									continue;
									end_IL_008c:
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
						goto IL_0115;
					}
					IL_0115:
					switch (0)
					{
					}
					self.RuntimeGroupDynamicMembers[groupId] = value;
					break;
				}
				break;
			}
			return value;
		}

		private static void RestoreTeamGroupSnapshot(YIUI_PhoneComponent self, FriendItemHistoryData historyData)
		{
			self.TeamGroupMemberSnapshot.Clear();
		}

		public static void EnsureTeamGroupSnapshot(this YIUI_PhoneComponent self, int directoryId, PhoneDirectory directoryCfg)
		{
			if (directoryCfg == null)
			{
				return;
			}
			int num = 0;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PhoneDirectory)(directoryCfg)).Type != (DirectoryType)2)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if (!self.TeamGroupMemberSnapshot.ContainsKey(directoryId))
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					List<int> list = YIUI_PhoneComponentSystem.EnsureDynamicList((YIUI_PhoneComponent)(self), (directoryId), (PhoneDirectory)(directoryCfg));
					IStoryDataProvider storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					List<int> list2 = new List<int>(list.Count);
					List<int>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b6:
							num = 2;
							while (true)
							{
								int num3;
								switch (num)
								{
								case 3:
									num3 = (int)((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((num2));
									break;
								case 1:
									goto IL_00d6;
								case 0:
									num3 = 0;
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0097;
									}
									num = 4;
									continue;
								default:
									num2 = enumerator.Current - (1);
									num = ((storyDataProvider == null) ? 0 : 3);
									continue;
								}
								num4 = num3;
								num = 1;
								continue;
								IL_00d6:
								int item = num4;
								list2.Add(item);
								goto IL_00b6;
								continue;
								end_IL_0097:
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
					self.TeamGroupMemberSnapshot[directoryId] = list2;
					self.FriendListChange = (byte)(1) != 0;
					Log.LogInfo((string)(ZString.Format((string)("[Story][TeamGroup]Save member. GroupId={0}, 动态成员数={1}"), (directoryId), (list2.Count))));
					((YIUI_PhoneComponent)(self)).SyncTeamGroupMembersToServer((directoryId), (((byte)(1))) != 0);
					return;
				}
				}
			}
		}

		public static int GetTeamGroupMemberIpId(this YIUI_PhoneComponent self, int directoryId, int cfgPos)
		{
			int num = 8;
			List<int> value2 = default;
			int num3 = default;
			int num4 = default;
			List<int> value = default;
			PhoneDirectory phoneDirectory = default;
			int num2 = default;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (self.RuntimeGroupDynamicMembers.TryGetValue(directoryId, out value2))
					{
						num = 13;
						break;
					}
					goto IL_0166;
				case 15:
					num3 = 0;
					goto IL_00eb;
				case 5:
					if (num4 < value.Count)
					{
						num = 11;
						break;
					}
					goto IL_0166;
				case 3:
					if (num3 < ((PhoneDirectory)(phoneDirectory)).DynamicParameter.Count)
					{
						num = 1;
						break;
					}
					goto IL_01e4;
				case 2:
					num = ((((PhoneDirectory)(phoneDirectory)).DynamicParameter[num3] != (SpeakerPosition)cfgPos) ? 4 : 0);
					break;
				default:
					if (self.TeamGroupMemberSnapshot.TryGetValue(directoryId, out value))
					{
						num = 6;
						break;
					}
					goto IL_01e4;
				case 7:
					num2 = cfgPos - (1);
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 12 : 14);
					break;
				case 4:
					num3 += 1;
					goto IL_00eb;
				case 13:
					num4 = value2.IndexOf(cfgPos);
					if (num4 >= 0)
					{
						num = 5;
						break;
					}
					goto IL_0166;
				case 11:
					return value[num4];
				case 1:
					if (num3 < value.Count)
					{
						num = 2;
						break;
					}
					goto IL_01e4;
				case 0:
					return value[num3];
				case 9:
					if (((PhoneDirectory)(phoneDirectory)).DynamicParameter != null)
					{
						num = 15;
						break;
					}
					goto IL_01e4;
				case 10:
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directoryId));
					if (phoneDirectory != null)
					{
						num = 9;
						break;
					}
					goto IL_01e4;
				case 14:
					return ExprUtility.Multiply((-1691519837), (0));
				case 12:
					{
						return (int)((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((num2));
					}
					IL_00eb:
					num = 3;
					break;
					IL_01e4:
					num = 7;
					break;
					IL_0166:
					num = 10;
					break;
				}
			}
		}

		public static bool TryGetTeamGroupMemberPos(this YIUI_PhoneComponent self, int directoryId, int ipId, out int cfgPos)
		{
			int num = 4;
			List<int> value = default;
			int num2 = default;
			PhoneDirectory phoneDirectory = default;
			List<int> value2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					cfgPos = value[num2];
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					if (num2 < ((PhoneDirectory)(phoneDirectory)).DynamicParameter.Count)
					{
						num = 3;
						break;
					}
					goto IL_0073;
				case 2:
					num2 = value2.IndexOf(ipId);
					num = ((num2 >= 0) ? 9 : 10);
					break;
				default:
					cfgPos = 0;
					num = (self.TeamGroupMemberSnapshot.TryGetValue(directoryId, out value2) ? 2 : 8);
					break;
				case 1:
					phoneDirectory = ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((directoryId));
					if (phoneDirectory != null)
					{
						num = 11;
						break;
					}
					goto IL_0073;
				case 9:
					if (self.RuntimeGroupDynamicMembers.TryGetValue(directoryId, out value))
					{
						num = 5;
						break;
					}
					goto IL_017f;
				case 5:
					if (num2 < value.Count)
					{
						num = 7;
						break;
					}
					goto IL_017f;
				case 10:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 11:
					if (((PhoneDirectory)(phoneDirectory)).DynamicParameter != null)
					{
						num = 6;
						break;
					}
					goto IL_0073;
				case 3:
					{
						cfgPos = (int)((PhoneDirectory)(phoneDirectory)).DynamicParameter[num2];
						return (byte)(1) != 0;
					}
					IL_0073:
					num = 0;
					break;
					IL_017f:
					num = 1;
					break;
				}
			}
		}

		public static PhoneDirectory GetTeamGroupMemberDirectory(this YIUI_PhoneComponent self, int directoryId, int cfgPos)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num3 = ((YIUI_PhoneComponent)(self)).GetTeamGroupMemberIpId((directoryId), (cfgPos));
					num2 = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetPhoneId((num3));
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return null;
					}
					break;
				}
				case 1:
					return ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((num2));
				}
				num = 1;
			}
		}

		private static List<TeamGroupMemberSnapshotEntry> BuildTeamGroupSnapshotEntries(YIUI_PhoneComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (self.TeamGroupMemberSnapshot.Count == 0)
					{
						goto IL_0039;
					}
					num = 2;
					break;
				default:
					if (self.TeamGroupMemberSnapshot != null)
					{
						num = 0;
						break;
					}
					goto IL_0039;
				case 2:
					{
						List<TeamGroupMemberSnapshotEntry> list = new List<TeamGroupMemberSnapshotEntry>(self.TeamGroupMemberSnapshot.Count);
						Dictionary<int, List<int>>.Enumerator enumerator = self.TeamGroupMemberSnapshot.GetEnumerator();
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
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return list;
									}
									break;
								}
								KeyValuePair<int, List<int>> current = enumerator.Current;
								list.Add(new TeamGroupMemberSnapshotEntry
								{
									DirectoryId = current.Key,
									IpIds = new List<int>(current.Value)
								});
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
					IL_0039:
					return null;
				}
			}
		}

		private static void OnTeamGroupDynamicJoin(YIUI_PhoneComponent self, int groupId, int joinMemberId, List<int> runtimeList)
		{
			int num = 2;
			IStoryDataProvider storyDataProvider = default;
			int num5 = default;
			List<int> value = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 3:
					num4 = 0;
					goto IL_00ca;
				case 1:
					num4 = (int)((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((num5));
					goto IL_00ca;
				case 5:
					num5 = ExprUtility.Subtract((joinMemberId), (1));
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 3 : 1);
					break;
				default:
					if (!self.TeamGroupMemberSnapshot.TryGetValue(groupId, out value))
					{
						return;
					}
					num = 4;
					break;
				case 4:
					if (value.Count < runtimeList.Count)
					{
						num = 5;
						break;
					}
					return;
				case 0:
					{
						int num2 = num3;
						value.Add(num2);
						self.FriendListChange = (byte)(1) != 0;
						Log.LogInfo((string)(ZString.Format((string)("[Story][TeamGroup][加入群聊] GroupId={0}, 位置={1}, IPId={2}"), (groupId), (joinMemberId), (num2))));
						((YIUI_PhoneComponent)(self)).SyncTeamGroupMembersToServer((groupId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_00ca:
					num3 = num4;
					num = 0;
					break;
				}
			}
		}

		private static void OnTeamGroupDynamicLeave(YIUI_PhoneComponent self, int groupId, int memberId, int idx)
		{
			List<int> value = default;
						goto __obf_state_441_default;
			__obf_state_441_2:
				if (idx >= value.Count)
				{
					return;
				}
				goto __obf_state_441_0;
			__obf_state_441_3:
				if (idx < 0)
				{
					return;
				}
				goto __obf_state_441_2;
			__obf_state_441_default:
				if (self.TeamGroupMemberSnapshot.TryGetValue(groupId, out value))
				{
					goto __obf_state_441_3;
				}
				return;
			__obf_state_441_0:
				value.RemoveAt(idx);
				self.FriendListChange = (byte)(1) != 0;
				Log.LogInfo((string)(ZString.Format((string)("[Story][TeamGroup][退出群聊] GroupId={0}, 位置={1}, 剩余快照数={2}"), (groupId), (memberId), (value.Count))));
				((YIUI_PhoneComponent)(self)).SyncTeamGroupMembersToServer((groupId), (((byte)(1))) != 0);
				return;


		}

		public static void CaptureReviewGroupRuntime(this YIUI_PhoneComponent self)
		{
			if (self == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Entity)(self)).IsDisposed)
					{
						return;
					}
					break;
				case 1:
				{
					PhoneGroupRuntimeSnapshot phoneGroupRuntimeSnapshot = new PhoneGroupRuntimeSnapshot();
					YIUI_PhoneComponentSystem.DeepCopyGroupMembers((Dictionary<int, List<int>>)(self.RuntimeGroupStaticMembers), (Dictionary<int, List<int>>)(phoneGroupRuntimeSnapshot.StaticMembers));
					YIUI_PhoneComponentSystem.DeepCopyGroupMembers((Dictionary<int, List<int>>)(self.RuntimeGroupDynamicMembers), (Dictionary<int, List<int>>)(phoneGroupRuntimeSnapshot.DynamicMembers));
					YIUI_PhoneComponentSystem.DeepCopyGroupMembers((Dictionary<int, List<int>>)(self.TeamGroupMemberSnapshot), (Dictionary<int, List<int>>)(phoneGroupRuntimeSnapshot.TeamGroupSnapshot));
					self.ReviewGroupRuntimeSnapshot = phoneGroupRuntimeSnapshot;
					Log.LogInfo((string)("【{0}】 进入剧情回顾，快照群成员运行时状态 静态群 {1} / 动态群 {2} / 成员快照 {3}"), (string)("YIUI_PhoneComponent"), (phoneGroupRuntimeSnapshot.StaticMembers.Count), (phoneGroupRuntimeSnapshot.DynamicMembers.Count), (phoneGroupRuntimeSnapshot.TeamGroupSnapshot.Count));
					return;
				}
				}
				num = 1;
			}
		}

		public static void RollbackReviewGroupRuntime(this YIUI_PhoneComponent self)
		{
			if (self == null)
			{
				return;
			}
			int num = 3;
			PhoneGroupRuntimeSnapshot reviewGroupRuntimeSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					reviewGroupRuntimeSnapshot = self.ReviewGroupRuntimeSnapshot;
					self.ReviewGroupRuntimeSnapshot = null;
					num = ((reviewGroupRuntimeSnapshot != null) ? 0 : 2);
					break;
				case 2:
					self.RuntimeGroupStaticMembers.Clear();
					self.RuntimeGroupDynamicMembers.Clear();
					self.TeamGroupMemberSnapshot.Clear();
					Log.LogInfo((string)("【{0}】 剧情回顾结束，无进入时快照，清空群成员运行时状态"), (string)("YIUI_PhoneComponent"));
					return;
				default:
					if (((Entity)(self)).IsDisposed)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					YIUI_PhoneComponentSystem.RestoreGroupMembers((Dictionary<int, List<int>>)(self.RuntimeGroupStaticMembers), (Dictionary<int, List<int>>)(reviewGroupRuntimeSnapshot.StaticMembers));
					YIUI_PhoneComponentSystem.RestoreGroupMembers((Dictionary<int, List<int>>)(self.RuntimeGroupDynamicMembers), (Dictionary<int, List<int>>)(reviewGroupRuntimeSnapshot.DynamicMembers));
					YIUI_PhoneComponentSystem.RestoreGroupMembers((Dictionary<int, List<int>>)(self.TeamGroupMemberSnapshot), (Dictionary<int, List<int>>)(reviewGroupRuntimeSnapshot.TeamGroupSnapshot));
					Log.LogInfo((string)("【{0}】 剧情回顾结束，回滚群成员运行时状态 静态群 {1} / 动态群 {2} / 成员快照 {3}"), (string)("YIUI_PhoneComponent"), (reviewGroupRuntimeSnapshot.StaticMembers.Count), (reviewGroupRuntimeSnapshot.DynamicMembers.Count), (reviewGroupRuntimeSnapshot.TeamGroupSnapshot.Count));
					return;
				}
			}
		}

		private static void DeepCopyGroupMembers(Dictionary<int, List<int>> source, Dictionary<int, List<int>> target)
		{
			int num = 0;
			Dictionary<int, List<int>> dictionary2 = default;
			int num3 = default;
			KeyValuePair<int, List<int>> current = default;
			object value = default;
			int key2 = default;
			Dictionary<int, List<int>> dictionary3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					target.Clear();
					if (source == null)
					{
						return;
					}
					break;
				case 1:
				{
					Dictionary<int, List<int>>.Enumerator enumerator = source.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								Dictionary<int, List<int>> dictionary;
								int num2;
								object obj;
								switch (num)
								{
								case 2:
									goto end_IL_0041;
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 4;
									continue;
								case 0:
									dictionary = dictionary2;
									num2 = num3;
									obj = new List<int>(current.Value);
									break;
								default:
								{
									current = enumerator.Current;
									int key = current.Key;
									if (current.Value != null)
									{
										num3 = key;
										dictionary2 = target;
										num = 0;
									}
									else
									{
										num3 = key;
										dictionary2 = target;
										num = 3;
									}
									continue;
								}
								case 3:
									dictionary = dictionary2;
									num2 = num3;
									obj = null;
									break;
								}
								value = obj;
								key2 = num2;
								dictionary3 = dictionary;
								num = 2;
								continue;
								end_IL_0041:
								break;
							}
							dictionary3[key2] = (List<int>)value;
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

		private static void RestoreGroupMembers(Dictionary<int, List<int>> target, Dictionary<int, List<int>> snapshot)
		{
			KeyValuePair<int, List<int>> current = default;
			int num2 = default;
			Dictionary<int, List<int>> dictionary = default;
			object value = default;
			int key2 = default;
			Dictionary<int, List<int>> dictionary3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					target.Clear();
					if (snapshot == null)
					{
						return;
					}
					break;
				case 0:
				{
					Dictionary<int, List<int>>.Enumerator enumerator = snapshot.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								Dictionary<int, List<int>> dictionary2;
								int num3;
								object obj;
								switch (num)
								{
								case 1:
									goto end_IL_0041;
								default:
								{
									current = enumerator.Current;
									int key = current.Key;
									if (current.Value != null)
									{
										num2 = key;
										dictionary = target;
										num = 3;
									}
									else
									{
										num2 = key;
										dictionary = target;
										num = 4;
									}
									continue;
								}
								case 4:
									dictionary2 = dictionary;
									num3 = num2;
									obj = null;
									break;
								case 3:
									dictionary2 = dictionary;
									num3 = num2;
									obj = new List<int>(current.Value);
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								value = obj;
								key2 = num3;
								dictionary3 = dictionary2;
								num = 1;
								continue;
								end_IL_0041:
								break;
							}
							dictionary3[key2] = (List<int>)value;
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

		public static void SyncTeamGroupMembersToServer(this YIUI_PhoneComponent self, int groupId, bool isModify)
		{
			int num;
			if (isModify)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0055;
			IL_0055:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogInfo((string)("【{0}】 剧情回顾中，跳过群成员同步 GroupId={1}"), (string)("YIUI_PhoneComponent"), (groupId));
					return;
				case 1:
					((ETTask)(YIUI_PhoneComponentSystem.SendTeamGroupSetReq((YIUI_PhoneComponent)(self), (groupId), ((isModify ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					return;
				}
				if (!PhoneStorageContextUtil.IsInStoryReviewScope())
				{
					break;
				}
				num = 0;
			}
			goto IL_0055;
		}

		[AsyncStateMachine(typeof(<SendTeamGroupSetReq>d__80))]
		private unsafe static ETTask SendTeamGroupSetReq(YIUI_PhoneComponent self, int groupId, bool isModify)
		{
			<SendTeamGroupSetReq>d__80 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.groupId = groupId;
			obj.isModify = isModify;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
