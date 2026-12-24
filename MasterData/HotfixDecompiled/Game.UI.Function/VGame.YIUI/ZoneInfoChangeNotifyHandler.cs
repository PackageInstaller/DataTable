namespace VGame.YIUI
{
	[MessageHandler(SceneType.Client)]
	public class ZoneInfoChangeNotifyHandler : MessageHandler<Scene, ZoneInfoChangeNotify>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<NotifyFcmChanged>b__5_0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> closeAction;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num != 0) ? 3 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00dd;
							default:
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00dd;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									SDKUtil.LogoutGame((((byte)(0))) != 0);
									break;
								}
								IL_00dd:
								num2 = 2;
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

			public static readonly <>c <>9 = new <>c();

			public static Func<MessageBoxStyle, Func<ETTask>, ETTask> <>9__5_0;

			[AsyncStateMachine(typeof(<<NotifyFcmChanged>b__5_0>d))]
			internal unsafe ETTask <NotifyFcmChanged>b__5_0(MessageBoxStyle style, Func<ETTask> closeAction)
			{
				<<NotifyFcmChanged>b__5_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.closeAction = closeAction;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ZoneInfoChangeNotifyHandler <>4__this;

			public ZoneInfoChangeNotify resp;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneInfoChangeNotifyHandler zoneInfoChangeNotifyHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a0;
						case 2:
							((ETTask)(eTTask)).GetResult();
							((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifyAntiData((ZoneInfoChangeNotify)(resp));
							((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifyFcmChanged((ZoneInfoChangeNotify)(resp));
							if (!((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifyQuitGame((Scene)(scene), (ZoneInfoChangeNotify)(resp)))
							{
								num2 = 5;
								continue;
							}
							break;
						default:
							Log.LogInfo((string)("[Lobby][Network] 协议 {0}({1}) 接收成功"), (string)("ZoneCsInfoChangeNotify"), ((uint)ExprUtility.Multiply((70161085), (-457262657))));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01a0;
						case 3:
							ZoneCultivateNotifyHandler.Apply((Scene)(scene), (ZoneCultivatInfoMsg)(((ZoneInfoChangeNotify)(resp)).CultivateInfo));
							goto IL_011b;
						case 5:
							((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifyPlayerChanged((Scene)(scene), (ZoneInfoChangeNotify)(resp));
							((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifyItemChanged((Scene)(scene), (ZoneInfoChangeNotify)(resp));
							((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifyVtuberChanged((Scene)(scene), (ZoneInfoChangeNotify)(resp));
							((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifySystemInfoChanged((Scene)(scene), (ZoneInfoChangeNotify)(resp));
							((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifyMailListChanged((Scene)(scene), (ZoneInfoChangeNotify)(resp));
							((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifyChatMessageChanged((Scene)(scene), (ZoneInfoChangeNotify)(resp));
							((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifyZoneRoomInfo((Scene)(scene), (ZoneInfoChangeNotify)(resp));
							((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifySystemStoryChanged((Scene)(scene), (ZoneInfoChangeNotify)(resp));
							((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifyAchievementChanged((Scene)(scene), (ZoneInfoChangeNotify)(resp));
							if (((ZoneInfoChangeNotify)(resp)).CultivateInfo != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_011b;
						case 4:
							{
								((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneInfoChangeNotify)(resp)).VideoKeyInfo), (string)("ZoneInfoChangeNotify"));
								((ZoneInfoChangeNotifyHandler)(zoneInfoChangeNotifyHandler)).NotifyRedDotChanged((Scene)(scene), (ZoneInfoChangeNotify)(resp));
								break;
							}
							IL_011b:
							num2 = 4;
							continue;
							IL_01a0:
							num2 = 2;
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, ZoneInfoChangeNotify resp)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.resp = resp;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void NotifyAntiData(ZoneInfoChangeNotify info)
		{
			int num = 4;
			TssSDKModule tssSDKModule = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					TssSDKModule tssSDKModule2 = ((SDKManager)(SDKManager.Instance)).GetModule<TssSDKModule>();
					if (tssSDKModule2 == null)
					{
						tssSDKModule = tssSDKModule2;
						num = 0;
					}
					else
					{
						tssSDKModule = tssSDKModule2;
						num = 3;
					}
					break;
				}
				case 0:
					return;
				case 1:
					if (string.IsNullOrEmpty(((ZoneInfoChangeNotify)(info)).AntiData))
					{
						return;
					}
					num = 2;
					break;
				default:
					if (!((ZoneInfoChangeNotify)(info)).HasAntiData)
					{
						return;
					}
					num = 1;
					break;
				case 3:
					((TssSDKModule)(tssSDKModule)).OnRecvServerData((string)(((ZoneInfoChangeNotify)(info)).AntiData));
					return;
				}
			}
		}

		private void NotifyAchievementChanged(Scene scene, ZoneInfoChangeNotify info)
		{
			int num = 0;
			RepeatedField<ZoneAchievementInfo> repeatedField = default;
			CAchievement cAchievement = default;
			ZoneAchievementInfo current = default;
			int num3 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((RepeatedField<ZoneAchievementInfo>)(repeatedField)).Count == 0)
					{
						return;
					}
					num = 2;
					break;
				default:
					repeatedField = ((ZoneInfoChangeNotify)(info)).AchieveList;
					if (repeatedField == null)
					{
						return;
					}
					num = 1;
					break;
				case 2:
				{
					using (IEnumerator<ZoneAchievementInfo> enumerator = repeatedField.GetEnumerator())
					{
						while (true)
						{
							IL_0101:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 0:
									cAchievement = ((TbAchievement)(((Tables)(CfgManager.tables)).TbAchievement)).GetOrDefault((((ZoneAchievementInfo)(current)).AchieveId));
									num = ((cAchievement == null) ? 5 : 2);
									continue;
								case 4:
									num3 = AchievementRedPointHelper.GetRedDotKeyByShowType((EShowType)((int)((CAchievement)(cAchievement)).ShowType));
									if (num3 >= 0)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
								{
									int num2 = RedDotHelper.GetCount((num3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
									RedDotHelper.SetCount((num3), (ExprUtility.Add((num2), (1))));
									break;
								}
								case 2:
									UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(ZString.Concat((string)("已获得成就 "), (string)(((CAchievement)(cAchievement)).Name)), (ELeftTopTips)2, (ELeftTopTipsIcon)(0), null, (ELeftTopTipsStatus)(1), 3000, 30045, 0, 0, ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0)));
									if (AchievementItemData.HasClaimableReward((((ZoneAchievementInfo)(current)).AchieveId)))
									{
										num = 4;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (((ZoneAchievementInfo)(current)).State == (1))
									{
										num = 0;
										continue;
									}
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 6;
										continue;
									}
									goto end_IL_0068;
								case 5:
									Log.LogError((string)("[成就推送] 配置缺失 AchieveId={0}"), (((ZoneAchievementInfo)(current)).AchieveId));
									break;
								}
								goto IL_0101;
								continue;
								end_IL_0068:
								break;
							}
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
							((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_AchievementDataChanged
							{
								AchieveList = repeatedField
							}));
							return;
						}
						AchievementRedPointHelper.RequestRefresh();
						EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
						if (eventDispatcherComponent2 == null)
						{
							eventDispatcherComponent = eventDispatcherComponent2;
							num = 1;
						}
						else
						{
							eventDispatcherComponent = eventDispatcherComponent2;
							num = 0;
						}
					}
				}
				}
			}
		}

		private void NotifySystemStoryChanged(Scene scene, ZoneInfoChangeNotify info)
		{
			int num = 0;
			RepeatedField<ZoneSystemStoryItem> repeatedField = default;
			while (true)
			{
				switch (num)
				{
				default:
					repeatedField = ((ZoneInfoChangeNotify)(info)).NewSystemStoryList;
					if (repeatedField == null)
					{
						return;
					}
					break;
				case 1:
					((SystemStoryComponent)(((Entity)(scene)).SystemStoryComp())).SyncFromSystemStoryNotify((IEnumerable<ZoneSystemStoryItem>)(repeatedField));
					return;
				}
				num = 1;
			}
		}

		private void NotifyZoneRoomInfo(Scene scene, ZoneInfoChangeNotify zoneInfoChangeNotify)
		{
			int num = 1;
			ZoneRoomInfoMsg zoneRoomInfoMsg = default;
			while (true)
			{
				switch (num)
				{
				default:
					zoneRoomInfoMsg = ((ZoneInfoChangeNotify)(zoneInfoChangeNotify)).RoomInfo;
					if (zoneRoomInfoMsg == null)
					{
						return;
					}
					break;
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Evt_ZoneInfoChangeNotify evt_ZoneInfoChangeNotify = new Evt_ZoneInfoChangeNotify
					{
						zoneRoomInfoMsg = zoneRoomInfoMsg
					};
					TraceRt.ViewEnter((ExprUtility.Add((867396812), (-374300185))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ZoneInfoChangeNotify));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}

		private unsafe void NotifyFcmChanged(ZoneInfoChangeNotify info)
		{
			int num = 5;
			ZoneFcmInfoMsg zoneFcmInfoMsg = default;
			Func<MessageBoxStyle, Func<ETTask>, ETTask> callback = default;
			PopupData popupData4 = default;
			PopupData popupData2 = default;
			while (true)
			{
				PopupData popupData;
				PopupData popupData3;
				Func<MessageBoxStyle, Func<ETTask>, ETTask> func;
				switch (num)
				{
				case 2:
					if (!string.IsNullOrEmpty(((ZoneFcmNotifyOpenUrlInfo)(((ZoneFcmInfoMsg)(zoneFcmInfoMsg)).OpenUrlInfo)).Url))
					{
						num = 3;
						break;
					}
					return;
				case 10:
				{
					PopupData popupData6 = new PopupData
					{
						Title = ((ZoneFcmNotifyTipsInfo)(((ZoneFcmInfoMsg)(zoneFcmInfoMsg)).TipsInfo)).Title,
						ContentText = ((ZoneFcmNotifyTipsInfo)(((ZoneFcmInfoMsg)(zoneFcmInfoMsg)).TipsInfo)).Msg,
						Style = (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)),
						PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525))
					};
					TraceRt.ViewEnter((220543908));
					UIHelper.ShowTopPopup((PopupData)(popupData6));
					TraceRt.ViewExit();
					return;
				}
				default:
					zoneFcmInfoMsg = ((ZoneInfoChangeNotify)(info)).FcmInfo;
					if (zoneFcmInfoMsg == null)
					{
						return;
					}
					num = 1;
					break;
				case 8:
					popupData = new PopupData
					{
						Title = ((ZoneFcmNotifyLogoutInfo)(((ZoneFcmInfoMsg)(zoneFcmInfoMsg)).LogoutInfo)).Title,
						ContentText = ((ZoneFcmNotifyLogoutInfo)(((ZoneFcmInfoMsg)(zoneFcmInfoMsg)).LogoutInfo)).Msg,
						Style = (MessageBoxStyle)(1),
						PopupState = (CommonPopupState)ExprUtility.Xor((-2097817526), (-2097817525))
					};
					popupData3 = popupData;
					func = <>c.<>9__5_0;
					if (func == null)
					{
						callback = func;
						popupData4 = popupData3;
						popupData2 = popupData;
						num = 6;
						break;
					}
					goto IL_02ee;
				case 0:
					if (((ZoneFcmInfoMsg)(zoneFcmInfoMsg)).OpenUrlInfo != null)
					{
						num = 2;
						break;
					}
					return;
				case 9:
					if (((ZoneFcmInfoMsg)(zoneFcmInfoMsg)).TipsInfo != null)
					{
						num = 10;
						break;
					}
					return;
				case 4:
				{
					PopupData popupData5 = popupData2;
					popupData4.Callback = callback;
					TraceRt.ViewEnter((181702559));
					UIHelper.ShowTopPopup((PopupData)(popupData5));
					TraceRt.ViewExit();
					return;
				}
				case 7:
					if (((ZoneFcmInfoMsg)(zoneFcmInfoMsg)).LogoutInfo != null)
					{
						num = 8;
						break;
					}
					return;
				case 3:
					Application.OpenURL((string)(((ZoneFcmNotifyOpenUrlInfo)(((ZoneFcmInfoMsg)(zoneFcmInfoMsg)).OpenUrlInfo)).Url));
					return;
				case 6:
					popupData = popupData2;
					popupData3 = popupData4;
					func = (<>c.<>9__5_0 = [AsyncStateMachine(typeof(<>c.<<NotifyFcmChanged>b__5_0>d))] (MessageBoxStyle style, Func<ETTask> closeAction) =>
					{
						<>c.<<NotifyFcmChanged>b__5_0>d obj = default;
						obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
						obj.closeAction = closeAction;
						obj.<>1__state = -1;
						((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
						return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
					});
					goto IL_02ee;
				case 1:
					{
						Log.LogInfo((string)(ZString.Concat((string)("FcmNotify: "), (string)(zoneFcmInfoMsg.ToString()))));
						int num2 = ((ZoneFcmInfoMsg)(zoneFcmInfoMsg)).InstructionType;
						switch (num2 - ExprUtility.Xor((-2097817526), (-2097817525)))
						{
						case 1:
							num = 7;
							break;
						default:
							return;
						case 0:
							num = 9;
							break;
						case 2:
							num = 0;
							break;
						}
						break;
					}
					IL_02ee:
					callback = func;
					popupData4 = popupData3;
					popupData2 = popupData;
					num = 4;
					break;
				}
			}
		}

		private bool NotifyQuitGame(Scene clientScene, ZoneInfoChangeNotify info)
		{
			int num = 2;
			PlayerComponent playerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					playerComponent = ((Entity)(YIUIComponent.ClientScene)).PlayerComp();
					if (!string.IsNullOrEmpty(((PlayerComponent)(playerComponent)).Name))
					{
						num = 8;
						break;
					}
					goto IL_00da;
				case 4:
					return (byte)(0) != 0;
				default:
					num = ((((ZoneInfoChangeNotify)(info)).PlayerInfo != null) ? 1 : 4);
					break;
				case 8:
					if (!string.IsNullOrEmpty(((PlayerInfoChangeMsg)(((ZoneInfoChangeNotify)(info)).PlayerInfo)).Name))
					{
						num = 7;
						break;
					}
					goto IL_00da;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((PlayerInfoChangeMsg)(((ZoneInfoChangeNotify)(info)).PlayerInfo)).HasName) ? 6 : 3);
					break;
				case 7:
					if (((PlayerComponent)(playerComponent)).Name != ((PlayerInfoChangeMsg)(((ZoneInfoChangeNotify)(info)).PlayerInfo)).Name)
					{
						num = 5;
						break;
					}
					goto IL_00da;
				case 5:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					TraceRt.ViewEnter((ExprUtility.Multiply((1545343435), (1002939235))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
					TraceRt.ViewExit();
					return (byte)(1) != 0;
				}
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_00da:
					num = 0;
					break;
				}
			}
		}

		private void NotifyPlayerChanged(Scene clientScene, ZoneInfoChangeNotify info)
		{
			int num = 7;
			PlayerInfoChangeMsg playerInfoChangeMsg = default;
			bool flag = default;
			bool flag2 = default;
			bool flag3 = default;
			PlayerComponent playerComponent = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					playerInfoChangeMsg = ((ZoneInfoChangeNotify)(info)).PlayerInfo;
					flag = ((PlayerInfoChangeMsg)(playerInfoChangeMsg)).HasPhysical;
					flag2 = ((PlayerInfoChangeMsg)(playerInfoChangeMsg)).HasLastPhysicalTime;
					flag3 = ((PlayerInfoChangeMsg)(playerInfoChangeMsg)).HasMaxPhysical;
					if (!flag && !flag2 && !flag3)
					{
						return;
					}
					num = 8;
					break;
				case 6:
					((VGame.Model.PlayerPhysicalInfo)(((PlayerComponent)(playerComponent)).PlayerPhysicalInfo)).LastPhysicalTime = (((PlayerInfoChangeMsg)(playerInfoChangeMsg)).LastPhysicalTime);
					goto IL_0077;
				case 4:
					((VGame.Model.PlayerPhysicalInfo)(((PlayerComponent)(playerComponent)).PlayerPhysicalInfo)).Physical = (((PlayerInfoChangeMsg)(playerInfoChangeMsg)).Physical);
					goto IL_008e;
				case 9:
					((BackpackComponent)(((Entity)(clientScene)).BackpackComp())).SetItemCount((1002000001), (((PlayerInfoChangeMsg)(playerInfoChangeMsg)).Physical));
					goto IL_00d9;
				case 2:
					return;
				case 8:
					Log.LogInfo((string)(ZString.Format((string)("[体力推送] source={0} hasPhysical={1} physical={2} hasLastPhysicalTime={3} lastPhysicalTime={4} hasMaxPhysical={5} maxPhysical={6}"), (((ZoneInfoChangeNotify)(info)).Source), ((flag ? ((byte)1) : ((byte)0))) != 0, (((PlayerInfoChangeMsg)(playerInfoChangeMsg)).Physical), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (((PlayerInfoChangeMsg)(playerInfoChangeMsg)).LastPhysicalTime), ((flag3 ? ((byte)1) : ((byte)0))) != 0, (((PlayerInfoChangeMsg)(playerInfoChangeMsg)).MaxPhysical))));
					playerComponent = ((Entity)(clientScene)).PlayerComp();
					if (((PlayerComponent)(playerComponent)).PlayerPhysicalInfo != null)
					{
						if (flag)
						{
							num = 4;
							break;
						}
						goto IL_008e;
					}
					goto IL_01dd;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(clientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 3;
					}
					break;
				}
				default:
					if (((ZoneInfoChangeNotify)(info)).PlayerInfo == null)
					{
						return;
					}
					num = 5;
					break;
				case 0:
					((VGame.Model.PlayerPhysicalInfo)(((PlayerComponent)(playerComponent)).PlayerPhysicalInfo)).MaxPhysical = (((PlayerInfoChangeMsg)(playerInfoChangeMsg)).MaxPhysical);
					goto IL_01dd;
				case 3:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
						return;
					}
					IL_0077:
					if (flag3)
					{
						num = 0;
						break;
					}
					goto IL_01dd;
					IL_00d9:
					num = 1;
					break;
					IL_01dd:
					if (flag)
					{
						num = 9;
						break;
					}
					goto IL_00d9;
					IL_008e:
					if (flag2)
					{
						num = 6;
						break;
					}
					goto IL_0077;
				}
			}
		}

		private void NotifyItemChanged(Scene clientScene, ZoneInfoChangeNotify info)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ZoneInfoChangeNotify)(info)).ItemNotify == null)
					{
						return;
					}
					break;
				case 0:
					((BackpackComponent)(((Entity)(clientScene)).BackpackComp())).UpdateItemList((RepeatedField<ItemMsg>)(((ZoneInfoChangeNotify)(info)).ItemNotify));
					return;
				}
				num = 0;
			}
		}

		private void NotifyVtuberChanged(Scene clientScene, ZoneInfoChangeNotify info)
		{
						goto __obf_state_140_default;
			__obf_state_140_0:
				if (((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(((ZoneInfoChangeNotify)(info)).VtuberIpcharacterList)).Count != 0)
				{
					goto __obf_state_140_2;
				}
				return;
			__obf_state_140_default:
				if (((ZoneInfoChangeNotify)(info)).VtuberIpcharacterList == null)
				{
					return;
				}
				goto __obf_state_140_0;
			__obf_state_140_2:
				((DormitoryComponent)(((Entity)(clientScene)).DormitoryComp())).SyncFromZoneVtuberLivingQuartersNotify((IEnumerable<PlayerVtuberIpCharacterInfoMsg>)(((ZoneInfoChangeNotify)(info)).VtuberIpcharacterList));
				return;


		}

		private void NotifySystemInfoChanged(Scene clientScene, ZoneInfoChangeNotify info)
		{
			int num = 6;
			RepeatedField<PlayerSystemStatusInfoMsg> repeatedField = default;
			FunctionUnlockComponent functionUnlockComponent = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				default:
					repeatedField = ((ZoneInfoChangeNotify)(info)).SystemInfoList;
					if (repeatedField != null)
					{
						num = 5;
						break;
					}
					return;
				case 5:
					if (((RepeatedField<PlayerSystemStatusInfoMsg>)(repeatedField)).Count != 0)
					{
						num = 1;
						break;
					}
					return;
				case 3:
				{
					((FunctionUnlockComponent)(functionUnlockComponent)).SyncAndEnqueuePending((IList<PlayerSystemStatusInfoMsg>)(repeatedField));
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					break;
				}
				case 2:
					Log.LogError((string)("[FunctionUnlock] FunctionUnlockComponent not exist, cannot sync system info"));
					return;
				case 1:
					Log.LogInfo((string)("[FunctionUnlock] <<< received server push, system count={0}"), (((RepeatedField<PlayerSystemStatusInfoMsg>)(repeatedField)).Count));
					functionUnlockComponent = ((Entity)(clientScene)).FunctionUnlockComp();
					num = ((functionUnlockComponent == null) ? 2 : 3);
					break;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				}
			}
		}

		private void NotifyMailListChanged(Scene clientScene, ZoneInfoChangeNotify info)
		{
			int num = 8;
			MailInfoListMsg mailInfoListMsg = default;
			RepeatedField<MailInfoMsg> repeatedField2 = default;
			int? num3 = default;
			int valueOrDefault = default;
			object obj = default;
			while (true)
			{
				int? num2;
				string text2;
				switch (num)
				{
				case 2:
				{
					MailInfoListMsg mailInfoListMsg2 = ((ZoneMailInfoMsg)(((ZoneInfoChangeNotify)(info)).MailInfo)).MailList;
					if (mailInfoListMsg2 == null)
					{
						mailInfoListMsg = mailInfoListMsg2;
						num = 5;
					}
					else
					{
						mailInfoListMsg = mailInfoListMsg2;
						num = 7;
					}
					break;
				}
				default:
					if (((ZoneInfoChangeNotify)(info)).MailInfo == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					num2 = ((RepeatedField<MailInfoMsg>)(repeatedField2)).Count;
					goto IL_0174;
				case 3:
					num2 = null;
					goto IL_0174;
				case 0:
				{
					int? num4 = num3;
					valueOrDefault = num4.GetValueOrDefault();
					if (((ZoneMailInfoMsg)(((ZoneInfoChangeNotify)(info)).MailInfo)).Type == (1))
					{
						text2 = "系统";
						goto IL_0182;
					}
					num = 4;
					break;
				}
				case 5:
					num2 = null;
					goto IL_0174;
				case 7:
				{
					RepeatedField<MailInfoMsg> repeatedField = ((MailInfoListMsg)(mailInfoListMsg)).MailList;
					if (repeatedField == null)
					{
						repeatedField2 = repeatedField;
						num = 3;
					}
					else
					{
						repeatedField2 = repeatedField;
						num = 1;
					}
					break;
				}
				case 4:
					text2 = ((((ZoneMailInfoMsg)(((ZoneInfoChangeNotify)(info)).MailInfo)).Type != 2) ? "未知" : "收藏");
					goto IL_0182;
				case 6:
					{
						string text = (string)obj;
						Log.Info((string)(ZString.Format((string)("[邮件] <<< 收到服务器推送: Type={0}({1}), 数量={2}"), (((ZoneMailInfoMsg)(((ZoneInfoChangeNotify)(info)).MailInfo)).Type), (string)(text), (valueOrDefault))));
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Evt_MailListNotify evt_MailListNotify = new Evt_MailListNotify
						{
							Message = ((ZoneMailInfoMsg)(((ZoneInfoChangeNotify)(info)).MailInfo)).MailList,
							Type = ((ZoneMailInfoMsg)(((ZoneInfoChangeNotify)(info)).MailInfo)).Type,
							HasMore = ((ZoneMailInfoMsg)(((ZoneInfoChangeNotify)(info)).MailInfo)).HasMore
						};
						TraceRt.ViewEnter((ExprUtility.Multiply((-207019671), (488611479))));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_MailListNotify));
						TraceRt.ViewExit();
						return;
					}
					IL_0182:
					obj = text2;
					num = 6;
					break;
					IL_0174:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}

		private void NotifyChatMessageChanged(Scene clientScene, ZoneInfoChangeNotify info)
		{
			int num = 0;
			SocialContactPanel socialContactPanel = default;
			YIUI_SocialContactComponent yIUI_SocialContactComponent2 = default;
			object obj4 = default;
			ZoneChatRoleInfoMsg zoneChatRoleInfoMsg2 = default;
			ZoneChatInfoMsg current2 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				List<ZoneChatInfoMsg> list;
				switch (num)
				{
				case 1:
					if (((RepeatedField<ZoneChatInfoMsg>)(((ZoneInfoChangeNotify)(info)).ChatInfoList)).Count == 0)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (((ZoneInfoChangeNotify)(info)).ChatInfoList != null)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					{
						list = new List<ZoneChatInfoMsg>();
						using (IEnumerator<ZoneChatInfoMsg> enumerator = ((ZoneInfoChangeNotify)(info)).ChatInfoList.GetEnumerator())
						{
							while (true)
							{
								IL_009c:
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
										goto end_IL_0080;
									}
									ZoneChatInfoMsg current = enumerator.Current;
									list.Add(current);
									goto IL_009c;
									continue;
									end_IL_0080:
									break;
								}
								break;
							}
						}
						if (clientScene != null)
						{
							num = 3;
							goto IL_00de;
						}
						goto IL_01a1;
					}
					IL_01a1:
					num = 2;
					goto IL_00de;
					IL_00de:
					while (true)
					{
						switch (num)
						{
						case 2:
							socialContactPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<SocialContactPanel>();
							num = ((socialContactPanel == null) ? 0 : 5);
							continue;
						case 5:
							((SocialContactPanel)(socialContactPanel)).OnChatNotifyReceived((List<ZoneChatInfoMsg>)(list));
							return;
						case 4:
							break;
						default:
							yIUI_SocialContactComponent2 = ((Entity)(clientScene)).GetComponent<YIUI_SocialContactComponent>();
							if (yIUI_SocialContactComponent2 == null)
							{
								num = 1;
								continue;
							}
							goto IL_01ad;
						case 1:
						{
							int num2 = 0;
							TraceRt.ViewEnter((520798046));
							YIUI_SocialContactComponent yIUI_SocialContactComponent = ((Entity)(clientScene)).AddComponent<YIUI_SocialContactComponent>((((byte)num2)) != 0);
							TraceRt.ViewExit();
							yIUI_SocialContactComponent2 = yIUI_SocialContactComponent;
							goto IL_01ad;
						}
						case 0:
							{
								List<ZoneChatInfoMsg>.Enumerator enumerator2 = list.GetEnumerator();
								try
								{
									while (true)
									{
										num = 4;
										while (true)
										{
											object obj3;
											object obj5;
											switch (num)
											{
											case 0:
												obj3 = obj4;
												obj5 = ((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg2)).Name;
												goto IL_02c0;
											case 4:
												if (enumerator2.MoveNext())
												{
													num = 5;
													continue;
												}
												return;
											default:
												current2 = enumerator2.Current;
												if (((ZoneChatInfoMsg)(current2)).Channel == (1))
												{
													num = 1;
													continue;
												}
												break;
											case 1:
											{
												ZoneChatRoleInfoMsg zoneChatRoleInfoMsg = ((ZoneChatInfoMsg)(current2)).Sender;
												if (zoneChatRoleInfoMsg == null)
												{
													zoneChatRoleInfoMsg2 = zoneChatRoleInfoMsg;
													obj4 = "[SocialContact] 收到新消息: ";
													num = 2;
												}
												else
												{
													zoneChatRoleInfoMsg2 = zoneChatRoleInfoMsg;
													obj4 = "[SocialContact] 收到新消息: ";
													num = 0;
												}
												continue;
											}
											case 2:
												obj3 = obj4;
												obj5 = null;
												goto IL_02c0;
											case 3:
												{
													Log.Info((string)((string)obj + (string)obj2 + ": " + ((ZoneChatInfoMsg)(current2)).Content));
													break;
												}
												IL_02c0:
												obj2 = obj5;
												obj = obj3;
												num = 3;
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							IL_01ad:
							num = 4;
							continue;
						}
						break;
					}
					((YIUI_SocialContactComponent)(yIUI_SocialContactComponent2)).OnChatNotifyReceived((List<ZoneChatInfoMsg>)(list));
					goto IL_01a1;
				}
			}
		}

		private void NotifyRedDotChanged(Scene clientScene, ZoneInfoChangeNotify info)
		{
			int num = 1;
			int num3 = default;
			ZoneRedPoint zoneRedPoint = default;
			object obj = default;
			int num12 = default;
			int num11 = default;
			int num10 = default;
			int num9 = default;
			int num8 = default;
			object obj2 = default;
			int num13 = default;
			int num14 = default;
			int num15 = default;
			int num16 = default;
			int num17 = default;
			int num18 = default;
			while (true)
			{
				object obj3;
				int num21;
				int num22;
				int num23;
				int num24;
				int num25;
				int num26;
				switch (num)
				{
				case 0:
					if (((RepeatedField<ZoneRedPoint>)(((ZoneInfoChangeNotify)(info)).RedPointList)).Count == 0)
					{
						return;
					}
					num = 9;
					break;
				case 6:
					num3 += 1;
					goto IL_00f0;
				default:
					if (((ZoneInfoChangeNotify)(info)).RedPointList == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					num = ((num3 < ((RepeatedField<ZoneRedPoint>)(((ZoneInfoChangeNotify)(info)).RedPointList)).Count) ? 5 : 7);
					break;
				case 5:
					zoneRedPoint = ((RepeatedField<ZoneRedPoint>)(((ZoneInfoChangeNotify)(info)).RedPointList))[(num3)];
					if (zoneRedPoint != null)
					{
						num = 4;
						break;
					}
					goto IL_00c0;
				case 8:
					obj3 = obj;
					num21 = num12;
					num22 = num11;
					num23 = num10;
					num24 = num9;
					num25 = num8;
					num26 = 0;
					goto IL_0290;
				case 10:
					obj3 = obj;
					num21 = num12;
					num22 = num11;
					num23 = num10;
					num24 = num9;
					num25 = num8;
					num26 = ((RepeatedField<int>)(((ZoneRedPoint)(zoneRedPoint)).RedSysList)).Count;
					goto IL_0290;
				case 9:
					Log.Info((string)(ZString.Format((string)("[红点推送] <<< 收到服务器推送，红点数量={0}"), (((RepeatedField<ZoneRedPoint>)(((ZoneInfoChangeNotify)(info)).RedPointList)).Count))));
					((RedPointComponent)(((Entity)(clientScene)).RedPointComp())).SyncFromRedPointList((IEnumerable<ZoneRedPoint>)(((ZoneInfoChangeNotify)(info)).RedPointList));
					num3 = 0;
					goto IL_00f0;
				case 3:
				{
					Log.Info((string)(ZString.Format((string)(obj2), (num13), (num14), (num15), (num16), (num17), (num18))));
					int num19 = ((ZoneRedPoint)(zoneRedPoint)).RedPointId;
					int num20 = RedDotHelper.FilterBySystemUnlock((num19), (((ZoneRedPoint)(zoneRedPoint)).RedFlag));
					RedDotHelper.SetCount((num19), (num20));
					goto IL_00c0;
				}
				case 4:
				{
					int num2 = num3 + (1);
					int num4 = ((RepeatedField<ZoneRedPoint>)(((ZoneInfoChangeNotify)(info)).RedPointList)).Count;
					int num5 = ((ZoneRedPoint)(zoneRedPoint)).RedPointId;
					int num6 = ((ZoneRedPoint)(zoneRedPoint)).RedFlag;
					int num7 = ((ZoneRedPoint)(zoneRedPoint)).Priority;
					if (((ZoneRedPoint)(zoneRedPoint)).RedSysList == null)
					{
						num8 = num7;
						num9 = num6;
						num10 = num5;
						num11 = num4;
						num12 = num2;
						obj = "[红点推送] [{0}/{1}] RedPointId={2}, RedFlag={3}, Priority={4}, RedSysListCount={5}";
						num = 8;
					}
					else
					{
						num8 = num7;
						num9 = num6;
						num10 = num5;
						num11 = num4;
						num12 = num2;
						obj = "[红点推送] [{0}/{1}] RedPointId={2}, RedFlag={3}, Priority={4}, RedSysListCount={5}";
						num = 10;
					}
					break;
				}
				case 7:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Evt_RedDotPushed evt_RedDotPushed = new Evt_RedDotPushed
						{
							RedPoints = new List<ZoneRedPoint>(((ZoneInfoChangeNotify)(info)).RedPointList)
						};
						TraceRt.ViewEnter((0x3832C32C ^ 999214655));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_RedDotPushed));
						TraceRt.ViewExit();
						return;
					}
					IL_00f0:
					num = 2;
					break;
					IL_0290:
					num18 = num26;
					num17 = num25;
					num16 = num24;
					num15 = num23;
					num14 = num22;
					num13 = num21;
					obj2 = obj3;
					num = 3;
					break;
					IL_00c0:
					num = 6;
					break;
				}
			}
		}
	}
}
