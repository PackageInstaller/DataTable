namespace VGame.Function
{
	[FriendOf(typeof(ActivityCenterComponent))]
	[FriendOf(typeof(ActivityCenterComponent))]
	[FriendOf(typeof(ActivityCenterComponent))]
	[FriendOf(typeof(ActivityCenterComponent))]
	public static class ActivityCenterComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_ActivityCenterComponent_ResetSystem : ResetSystem<ActivityCenterComponent>
		{
			protected override void Reset(ActivityCenterComponent self)
			{
				ActivityCenterComponentSystem.Reset((ActivityCenterComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Model_ActivityCenterComponent_AwakeSystem : AwakeSystem<ActivityCenterComponent>
		{
			protected override void Awake(ActivityCenterComponent self)
			{
				ActivityCenterComponentSystem.Awake((ActivityCenterComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClaimActTaskReward>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int actId;

			public int taskId;

			public ActivityCenterComponent self;

			private Scene <scene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = num switch
					{
						2 => 2, 
						1 => 33, 
						0 => 30, 
						_ => 10, 
					};
					ETTask<bool> eTTask = default;
					object obj11 = default;
					int num19 = default;
					int num21 = default;
					int num23 = default;
					object obj15 = default;
					int num27 = default;
					int num29 = default;
					int num31 = default;
					RetInfo retInfo3 = default;
					AwardNotify awardNotify = default;
					ZoneActTaskRewardResp zoneActTaskRewardResp = default;
					object obj4 = default;
					int num10 = default;
					int num12 = default;
					int num14 = default;
					object obj9 = default;
					NetworkResult<ZoneActTaskRewardResp> networkResult = default;
					ActivityData activityData = default;
					object obj13 = default;
					int num7 = default;
					int num5 = default;
					object obj2 = default;
					int num3 = default;
					int num33 = default;
					RetInfo retInfo2 = default;
					ETTask<NetworkResult<ZoneActTaskRewardResp>> eTTask2 = default;
					ZoneActTaskRewardResp zoneActTaskRewardResp2 = default;
					object obj7 = default;
					int num15 = default;
					int num16 = default;
					int num17 = default;
					object obj8 = default;
					while (true)
					{
						object obj10;
						int num18;
						int num20;
						int num22;
						object obj12;
						int num32;
						object obj;
						int num4;
						int num6;
						int num8;
						object obj6;
						object obj3;
						int num9;
						int num11;
						int num13;
						object obj5;
						switch (num2)
						{
						case 20:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 22:
							obj10 = obj11;
							num18 = num19;
							num20 = num21;
							num22 = num23;
							obj12 = null;
							goto IL_0771;
						case 16:
						{
							object obj14 = obj15;
							int num26 = num27;
							int num28 = num29;
							int num30 = num31;
							if (retInfo3 == null)
							{
								num23 = num30;
								num21 = num28;
								num19 = num26;
								obj11 = obj14;
								num2 = 22;
							}
							else
							{
								num23 = num30;
								num21 = num28;
								num19 = num26;
								obj11 = obj14;
								num2 = 6;
							}
							continue;
						}
						case 27:
							awardNotify = ((ZoneActTaskRewardResp)(zoneActTaskRewardResp)).AwardNotify;
							if (awardNotify != null)
							{
								num2 = 19;
								continue;
							}
							goto IL_0607;
						case 0:
							Log.LogError((string)(obj4), (num10), (num12), (num14), (string)(obj9), (((NetworkResult<ZoneActTaskRewardResp>*)((nint)(&networkResult)))->ErrorCode));
							flag = (byte)(0) != 0;
							break;
						case 3:
							if (!((ActivityCenterComponent)(self)).HasClaimableTask((ActivityData)(activityData)))
							{
								num2 = 28;
								continue;
							}
							goto IL_05ef;
						case 12:
						{
							retInfo3 = (RetInfo)obj13;
							int num24 = actId;
							int num25 = taskId;
							if (retInfo3 == null)
							{
								num7 = num25;
								num5 = num24;
								obj2 = "[Act][Network] ClaimActTaskReward 接收失败 actId={0} taskId={1} retCode={2} retMsg={3} netError={4}";
								num2 = 17;
							}
							else
							{
								num7 = num25;
								num5 = num24;
								obj2 = "[Act][Network] ClaimActTaskReward 接收失败 actId={0} taskId={1} retCode={2} retMsg={3} netError={4}";
								num2 = 15;
							}
							continue;
						}
						case 7:
							((ETTask<bool>)(eTTask)).GetResult();
							((ActivityCenterComponent)(self)).ReevaluateActivity((actId));
							activityData = ((ActivityCenterComponent)(self)).GetActivity((actId));
							if (activityData != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_05ef;
						case 24:
							num3 = num33;
							num2 = ((num3 == 0) ? 27 : 9);
							continue;
						case 33:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_030a;
						case 26:
							eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(self)).RequestActDetail((actId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 29;
								continue;
							}
							goto IL_030a;
						case 28:
							eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(self)).RequestActStatusRefresh((actId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_01ef;
						case 32:
							num32 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_07cf;
						case 23:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneActTaskRewardResp>>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 18:
							((ETTask<bool>)(eTTask)).GetResult();
							goto IL_05ef;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ef;
						default:
						{
							ZoneActTaskRewardReq zoneActTaskRewardReq = new ZoneActTaskRewardReq();
							((ZoneActTaskRewardReq)(zoneActTaskRewardReq)).ActId = (actId);
							((ZoneActTaskRewardReq)(zoneActTaskRewardReq)).TaskId = (taskId);
							ZoneActTaskRewardReq zoneActTaskRewardReq2 = zoneActTaskRewardReq;
							Log.LogInfo((string)("[Act][Network] ClaimActTaskReward: actId={0} taskId={1}"), (actId), (taskId));
							<scene>5__2 = ((Entity)(self)).ClientScene();
							eTTask2 = ((ETTask<NetworkResult<ZoneActTaskRewardResp>>)(((NetworkComponent)(((Entity)(<scene>5__2)).GetComponent<NetworkComponent>())).SendAsync<ZoneActTaskRewardResp>(((uint)51470339), (IMsg)(zoneActTaskRewardReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneActTaskRewardResp>>)(eTTask2)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_032e;
						}
						case 25:
						{
							ZoneActTaskRewardResp zoneActTaskRewardResp3 = ((NetworkResult<ZoneActTaskRewardResp>*)((nint)(&networkResult)))->Data;
							if (zoneActTaskRewardResp3 == null)
							{
								zoneActTaskRewardResp2 = zoneActTaskRewardResp3;
								num2 = 8;
							}
							else
							{
								zoneActTaskRewardResp2 = zoneActTaskRewardResp3;
								num2 = 11;
							}
							continue;
						}
						case 15:
							obj = obj2;
							num4 = num5;
							num6 = num7;
							num8 = ((RetInfo)(retInfo3)).RetCode;
							goto IL_0735;
						case 4:
							num32 = 0;
							goto IL_07cf;
						case 11:
							obj6 = ((IResp)(zoneActTaskRewardResp2)).RetInfo;
							goto IL_0703;
						case 19:
							if (((RepeatedField<ItemMsg>)(((AwardNotify)(awardNotify)).AwardItem)).Count > 0)
							{
								num2 = 31;
								continue;
							}
							goto IL_0607;
						case 1:
							networkResult = ((ETTask<NetworkResult<ZoneActTaskRewardResp>>)(eTTask2)).GetResult();
							num2 = (((NetworkResult<ZoneActTaskRewardResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 21 : 25);
							continue;
						case 6:
							obj10 = obj11;
							num18 = num19;
							num20 = num21;
							num22 = num23;
							obj12 = ((RetInfo)(retInfo3)).RetMsg;
							goto IL_0771;
						case 30:
							eTTask2 = (ETTask<NetworkResult<ZoneActTaskRewardResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_032e;
						case 21:
						{
							zoneActTaskRewardResp = ((NetworkResult<ZoneActTaskRewardResp>*)((nint)(&networkResult)))->Data;
							RetInfo retInfo = ((ZoneActTaskRewardResp)(zoneActTaskRewardResp)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								num2 = 4;
							}
							else
							{
								retInfo2 = retInfo;
								num2 = 32;
							}
							continue;
						}
						case 31:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = <scene>5__2;
							Evt_ShowAwardNotifyUI evt_ShowAwardNotifyUI = new Evt_ShowAwardNotifyUI
							{
								AwardItems = ((AwardNotify)(awardNotify)).AwardItem
							};
							TraceRt.ViewEnter((284590648));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowAwardNotifyUI));
							TraceRt.ViewExit();
							goto IL_0607;
						}
						case 14:
							obj3 = obj7;
							num9 = num15;
							num11 = num16;
							num13 = num17;
							obj5 = obj8;
							if (obj5 == null)
							{
								obj9 = obj5;
								num14 = num13;
								num12 = num11;
								num10 = num9;
								obj4 = obj3;
								num2 = 13;
								continue;
							}
							goto IL_079d;
						case 8:
							obj6 = null;
							goto IL_0703;
						case 13:
							obj3 = obj4;
							num9 = num10;
							num11 = num12;
							num13 = num14;
							obj5 = string.Empty;
							goto IL_079d;
						case 17:
							obj = obj2;
							num4 = num5;
							num6 = num7;
							num8 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0735;
						case 29:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							Log.LogWarning((string)("[Act][Network] ClaimActTaskReward 失败 actId={0} taskId={1}, retCode: {2}"), (actId), (taskId), (num3));
							NetWorkUtils.ShowErrorMessageFromServer((string)(""), (num3), (Scene)(<scene>5__2), (System.Action)(null));
							flag = (byte)(0) != 0;
							break;
						case 5:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_079d:
							obj9 = obj5;
							num14 = num13;
							num12 = num11;
							num10 = num9;
							obj4 = obj3;
							num2 = 0;
							continue;
							IL_0607:
							num2 = 26;
							continue;
							IL_0703:
							obj13 = obj6;
							num2 = 12;
							continue;
							IL_0735:
							num31 = num8;
							num29 = num6;
							num27 = num4;
							obj15 = obj;
							num2 = 16;
							continue;
							IL_0771:
							obj8 = obj12;
							num17 = num22;
							num16 = num20;
							num15 = num18;
							obj7 = obj10;
							num2 = 14;
							continue;
							IL_032e:
							num2 = 1;
							continue;
							IL_07cf:
							num33 = num32;
							num2 = 24;
							continue;
							IL_05ef:
							num2 = 5;
							continue;
							IL_01ef:
							num2 = 18;
							continue;
							IL_030a:
							num2 = 7;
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<scene>5__2 = null;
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
		private struct <FetchVtuberChallengeDetailAsync>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ActivityCenterComponent self;

			public int actId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num == 0) ? 2 : 3);
							ETTask<bool> eTTask = default;
							while (true)
							{
								switch (num2)
								{
								default:
									eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(self)).RequestActDetail((actId)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0066;
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 2:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0066;
								case 1:
									{
										((ETTask<bool>)(eTTask)).GetResult();
										break;
									}
									IL_0066:
									num2 = 1;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_0164;
									}
									break;
								case 0:
									((HashSet<int>)(s_VtuberDetailFetching)).Remove((actId));
									break;
								}
								break;
								IL_0164:
								num2 = 0;
							}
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
		private struct <ReportNewGuideDayClicked>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int day;

			public ActivityCenterComponent self;

			public int actId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 8 : 10);
					ETTask<bool> eTTask = default;
					object obj4 = default;
					int num11 = default;
					int num10 = default;
					ZoneAct4Output zoneAct4Output = default;
					ZoneActRunCmdResp zoneActRunCmdResp = default;
					RetInfo retInfo = default;
					ETTask<ZoneActRunCmdResp> eTTask2 = default;
					ZoneActRunCmdOutput zoneActRunCmdOutput = default;
					object obj3 = default;
					object obj2 = default;
					int num5 = default;
					int num6 = default;
					int num7 = default;
					int num4 = default;
					while (true)
					{
						object obj;
						object obj5;
						int num12;
						int num13;
						int num14;
						int num3;
						switch (num2)
						{
						case 2:
							((ETTask<bool>)(eTTask)).GetResult();
							flag = (byte)(1) != 0;
							break;
						case 13:
							obj = null;
							goto IL_041e;
						case 1:
							obj5 = obj4;
							num12 = num11;
							num13 = num10;
							num14 = -1;
							goto IL_0450;
						case 5:
							obj5 = obj4;
							num12 = num11;
							num13 = num10;
							num14 = ((ZoneAct4Output)(zoneAct4Output)).RedPointFlag;
							goto IL_0450;
						case 21:
							num3 = 0;
							goto IL_03f4;
						case 19:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
						{
							RetInfo retInfo2 = ((ZoneActRunCmdResp)(zoneActRunCmdResp)).RetInfo;
							if (retInfo2 == null)
							{
								retInfo = retInfo2;
								num2 = 21;
							}
							else
							{
								retInfo = retInfo2;
								num2 = 9;
							}
							continue;
						}
						case 15:
						{
							ZoneActRunCmdInput zoneActRunCmdInput = new ZoneActRunCmdInput();
							ZoneAct4Input zoneAct4Input = new ZoneAct4Input();
							((ZoneAct4Input)(zoneAct4Input)).Day = (day);
							((ZoneActRunCmdInput)(zoneActRunCmdInput)).Act4Input = (ZoneAct4Input)(zoneAct4Input);
							ZoneActRunCmdInput zoneActRunCmdInput2 = zoneActRunCmdInput;
							eTTask2 = ((ETTask<ZoneActRunCmdResp>)(((ActivityCenterComponent)(self)).RunActCmd((actId), (ExprUtility.Xor((-2097817526), (-2097817525))), (ZoneActRunCmdInput)(zoneActRunCmdInput2)))).GetAwaiter();
							if (!((ETTask<ZoneActRunCmdResp>)(eTTask2)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_01f4;
						}
						case 11:
							eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(self)).RequestActDetail((actId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0332;
						case 18:
							zoneActRunCmdResp = ((ETTask<ZoneActRunCmdResp>)(eTTask2)).GetResult();
							if (zoneActRunCmdResp != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_033e;
						case 20:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneActRunCmdResp>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 8:
							eTTask2 = (ETTask<ZoneActRunCmdResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f4;
						case 12:
						{
							ZoneActRunCmdOutput zoneActRunCmdOutput2 = ((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput;
							if (zoneActRunCmdOutput2 == null)
							{
								zoneActRunCmdOutput = zoneActRunCmdOutput2;
								num2 = 13;
							}
							else
							{
								zoneActRunCmdOutput = zoneActRunCmdOutput2;
								num2 = 7;
							}
							continue;
						}
						case 0:
						{
							zoneAct4Output = (ZoneAct4Output)obj3;
							int num8 = actId;
							int num9 = day;
							if (zoneAct4Output == null)
							{
								num10 = num9;
								num11 = num8;
								obj4 = "[Act][SetDay] actId={0} sendDay={1} outFlag={2}";
								num2 = 1;
							}
							else
							{
								num10 = num9;
								num11 = num8;
								obj4 = "[Act][SetDay] actId={0} sendDay={1} outFlag={2}";
								num2 = 5;
							}
							continue;
						}
						case 6:
							Log.LogInfo((string)(obj2), (num5), (num6), (num7));
							num2 = ((zoneAct4Output != null) ? 17 : 11);
							continue;
						case 7:
							obj = ((ZoneActRunCmdOutput)(zoneActRunCmdOutput)).Act4Output;
							goto IL_041e;
						case 16:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0332;
						default:
							num2 = ((num == (1)) ? 4 : 15);
							continue;
						case 14:
							if (num4 == 0)
							{
								num2 = 12;
								continue;
							}
							goto IL_033e;
						case 9:
							num3 = ((RetInfo)(retInfo)).RetCode;
							goto IL_03f4;
						case 17:
							{
								ActivityCenterComponentSystem.ApplyAct4RedPointFlag((ActivityCenterComponent)(self), (actId), (((ZoneAct4Output)(zoneAct4Output)).RedPointFlag));
								flag = (byte)(1) != 0;
								break;
							}
							IL_01f4:
							num2 = 18;
							continue;
							IL_041e:
							obj3 = obj;
							num2 = 0;
							continue;
							IL_03f4:
							num4 = num3;
							num2 = 14;
							continue;
							IL_033e:
							num2 = 16;
							continue;
							IL_0450:
							num7 = num14;
							num6 = num13;
							num5 = num12;
							obj2 = obj5;
							num2 = 6;
							continue;
							IL_0332:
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
		private struct <ReportQuestionnaireRedDotRead>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ActivityCenterComponent self;

			public int shownActId;

			private List<int> <actIds>5__2;

			private int <cleared>5__3;

			private int <i>5__4;

			private int <actId>5__5;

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
						goto IL_0281;
					}
					if (!s_QuestionnaireRedDotReporting)
					{
						int num2 = 0;
						ActivityData activityData = default;
						ActivityData value = default;
						while (true)
						{
							switch (num2)
							{
							default:
								activityData = ((ActivityCenterComponent)(self)).GetActivity((shownActId));
								if (activityData == null)
								{
									goto end_IL_002d;
								}
								num2 = 3;
								continue;
							case 2:
								if (!activityData.IsVisibleInCenter)
								{
									goto end_IL_002d;
								}
								num2 = 1;
								continue;
							case 3:
								if (activityData.Type == (EActShowType)6)
								{
									num2 = 2;
									continue;
								}
								goto end_IL_002d;
							case 1:
								{
									<actIds>5__2 = new List<int>();
									Dictionary<int, ActivityData>.Enumerator enumerator = self.ActivityMap.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01cf:
											num2 = 3;
											while (true)
											{
												switch (num2)
												{
												case 1:
													if (value.IsVisibleInCenter)
													{
														num2 = 0;
														continue;
													}
													break;
												case 3:
													if (enumerator.MoveNext())
													{
														num2 = 2;
														continue;
													}
													goto end_IL_00e2;
												default:
													value = enumerator.Current.Value;
													if (value.Type == (EActShowType)6)
													{
														num2 = 1;
														continue;
													}
													break;
												case 0:
													if (((HashSet<int>)(self.PushedRedDotActIds)).Contains((value.ActId)))
													{
														num2 = 4;
														continue;
													}
													break;
												case 4:
													if (!((HashSet<int>)(self.ClosedRedDotActIds)).Contains((value.ActId)))
													{
														num2 = 5;
														continue;
													}
													break;
												case 5:
													<actIds>5__2.Add(value.ActId);
													break;
												}
												goto IL_01cf;
												continue;
												end_IL_00e2:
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
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 0:
											s_QuestionnaireRedDotReporting = (byte)(1) != 0;
											break;
										default:
											if (<actIds>5__2.Count != 0)
											{
												goto IL_0277;
											}
											goto end_IL_0237;
										}
										goto end_IL_002f;
										IL_0277:
										num2 = 0;
										continue;
										end_IL_0237:
										break;
									}
									goto end_IL_002d;
								}
								end_IL_002f:
								break;
							}
							goto IL_0281;
							continue;
							end_IL_002d:
							break;
						}
					}
					goto end_IL_0024;
					IL_0281:
					try
					{
						int num2 = ((num != 0) ? 3 : 8);
						ETTask<ZoneActRunCmdResp> eTTask = default;
						int num5 = default;
						RetInfo retInfo2 = default;
						ZoneActRunCmdResp zoneActRunCmdResp = default;
						while (true)
						{
							int num4;
							switch (num2)
							{
							case 8:
								eTTask = (ETTask<ZoneActRunCmdResp>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_04df;
							case 2:
								Log.LogWarning((string)("[Act][RedDot] 问卷点击上报失败 actId={0}"), (<actId>5__5));
								goto IL_049f;
							default:
								<cleared>5__3 = 0;
								<i>5__4 = 0;
								goto IL_02f8;
							case 0:
								num2 = ((<i>5__4 >= <actIds>5__2.Count) ? 9 : 14);
								continue;
							case 7:
							{
								((HashSet<int>)(self.PushedRedDotActIds)).Remove((<actId>5__5));
								((HashSet<int>)(self.ClosedRedDotActIds)).Add((<actId>5__5));
								int num3 = <cleared>5__3;
								<cleared>5__3 = num3 + (1);
								goto IL_049f;
							}
							case 10:
								if (num5 == 0)
								{
									num2 = 7;
									continue;
								}
								goto IL_055e;
							case 14:
								<actId>5__5 = <actIds>5__2[<i>5__4];
								eTTask = ((ETTask<ZoneActRunCmdResp>)(((ActivityCenterComponent)(self)).RunActCmd((<actId>5__5), (ExprUtility.Xor((-2097817526), (-2097817525))), (ZoneActRunCmdInput)(null)))).GetAwaiter();
								if (!((ETTask<ZoneActRunCmdResp>)(eTTask)).IsCompleted)
								{
									num2 = 11;
									continue;
								}
								goto IL_04df;
							case 11:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneActRunCmdResp>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 4:
								num4 = ((RetInfo)(retInfo2)).RetCode;
								goto IL_0586;
							case 6:
								zoneActRunCmdResp = ((ETTask<ZoneActRunCmdResp>)(eTTask)).GetResult();
								if (zoneActRunCmdResp != null)
								{
									num2 = 13;
									continue;
								}
								goto IL_055e;
							case 13:
							{
								RetInfo retInfo = ((ZoneActRunCmdResp)(zoneActRunCmdResp)).RetInfo;
								if (retInfo == null)
								{
									retInfo2 = retInfo;
									num2 = 5;
								}
								else
								{
									retInfo2 = retInfo;
									num2 = 4;
								}
								continue;
							}
							case 5:
								num4 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0586;
							case 9:
								if (<cleared>5__3 == 0)
								{
									break;
								}
								num2 = 12;
								continue;
							case 1:
							{
								int num3 = <i>5__4;
								<i>5__4 = num3 + (1);
								goto IL_02f8;
							}
							case 12:
								{
									Log.LogInfo((string)("[Act][RedDot] 问卷页签点击，清除红点 actId={0} 共 {1} 个"), (shownActId), (<cleared>5__3));
									((ActivityCenterComponent)(self)).RefreshActRedDots();
									break;
								}
								IL_04df:
								num2 = 6;
								continue;
								IL_02f8:
								num2 = 0;
								continue;
								IL_0586:
								num5 = num4;
								num2 = 10;
								continue;
								IL_055e:
								num2 = 2;
								continue;
								IL_049f:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_05d9;
								}
								break;
							case 0:
								s_QuestionnaireRedDotReporting = (byte)(0) != 0;
								break;
							}
							break;
							IL_05d9:
							num2 = 0;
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
					<actIds>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<actIds>5__2 = null;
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
		private struct <RequestActDetail>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ActivityCenterComponent self;

			public int actId;

			private ETTask <tail>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = 0;
					ETTask detailRequestTail = default;
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							flag = (byte)(0) != 0;
							goto end_IL_002b;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 3;
								continue;
							}
							break;
						case 3:
							num2 = (((HashSet<int>)(self.UnavailableActIds)).Contains((actId)) ? 2 : 1);
							continue;
						case 1:
							detailRequestTail = self.DetailRequestTail;
							<tail>5__2 = ETTask.Create((((byte)(0))) != 0);
							self.DetailRequestTail = <tail>5__2;
							break;
						}
						try
						{
							num2 = ((num != 0) ? 8 : 4);
							while (true)
							{
								switch (num2)
								{
								case 4:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0239;
								case 6:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02bb;
								case 3:
									eTTask2 = ((ETTask)(detailRequestTail)).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_0239;
								case 1:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 7:
									eTTask = ((ETTask<bool>)(ActivityCenterComponentSystem.SendActDetail((ActivityCenterComponent)(self), (actId)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_02bb;
								case 2:
									((ETTask)(eTTask2)).GetResult();
									goto IL_0155;
								case 0:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
									return;
								default:
									if (num != (1))
									{
										if (detailRequestTail != null)
										{
											num2 = 3;
											continue;
										}
										goto IL_0155;
									}
									num2 = 6;
									continue;
								case 5:
									{
										flag = ((ETTask<bool>)(eTTask)).GetResult();
										break;
									}
									IL_0239:
									num2 = 2;
									continue;
									IL_02bb:
									num2 = 5;
									continue;
									IL_0155:
									num2 = 7;
									continue;
								}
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
									((ETTask)(<tail>5__2)).SetResult();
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
						break;
						continue;
						end_IL_002b:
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
					<tail>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<tail>5__2 = null;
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
		private struct <RequestActList>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ActivityCenterComponent self;

			private Scene <scene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 10);
					RetInfo retInfo2 = default;
					NetworkResult<ZoneActGetListResp> networkResult = default;
					ETTask<NetworkResult<ZoneActGetListResp>> eTTask = default;
					int num4 = default;
					int num5 = default;
					ZoneActGetListResp zoneActGetListResp = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 7:
							num3 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_029f;
						case 9:
							networkResult = ((ETTask<NetworkResult<ZoneActGetListResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneActGetListResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 2 : 8);
							continue;
						case 3:
							num3 = 0;
							goto IL_029f;
						case 10:
							eTTask = (ETTask<NetworkResult<ZoneActGetListResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0277;
						default:
						{
							ZoneActGetListReq zoneActGetListReq = new ZoneActGetListReq();
							Log.LogInfo((string)("[Act][Network] RequestActList 开始"));
							<scene>5__2 = ((Entity)(self)).ClientScene();
							eTTask = ((ETTask<NetworkResult<ZoneActGetListResp>>)(((NetworkComponent)(((Entity)(<scene>5__2)).GetComponent<NetworkComponent>())).SendAsync<ZoneActGetListResp>(((uint)(51470337)), (IMsg)(zoneActGetListReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneActGetListResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0277;
						}
						case 5:
							num4 = num5;
							num2 = ((num4 != 0) ? 1 : 6);
							continue;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneActGetListResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							Log.LogWarning((string)("[Act][Network] RequestActList 失败, retCode: {0}"), (num4));
							NetWorkUtils.ShowErrorMessageFromServer((string)(""), (num4), (Scene)(<scene>5__2), (System.Action)(null));
							flag = (byte)(0) != 0;
							break;
						case 2:
						{
							zoneActGetListResp = ((NetworkResult<ZoneActGetListResp>*)((nint)(&networkResult)))->Data;
							RetInfo retInfo = ((ZoneActGetListResp)(zoneActGetListResp)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								num2 = 3;
							}
							else
							{
								retInfo2 = retInfo;
								num2 = 7;
							}
							continue;
						}
						case 8:
							Log.LogError((string)("[Act][Network] RequestActList 接收失败"));
							flag = (byte)(0) != 0;
							break;
						case 6:
							{
								((ActivityCenterComponent)(self)).ApplyServerState((RepeatedField<ZoneActBriefInfo>)(((ZoneActGetListResp)(zoneActGetListResp)).ActBriefList));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0277:
							num2 = 9;
							continue;
							IL_029f:
							num5 = num3;
							num2 = 5;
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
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
		private struct <RequestActStatusRefresh>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int actId;

			public ActivityCenterComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					ETTask<NetworkResult<ZoneActGetListResp>> eTTask = default;
					int num3 = default;
					int num4 = default;
					NetworkResult<ZoneActGetListResp> networkResult = default;
					RetInfo retInfo2 = default;
					ZoneActGetListResp zoneActGetListResp = default;
					while (true)
					{
						int num5;
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneActGetListResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							num3 = num4;
							num2 = ((num3 == 0) ? 2 : 10);
							continue;
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneActGetListResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneActGetListResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 6 : 9);
							continue;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneActGetListResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0215;
						case 4:
							num5 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_02ab;
						case 10:
							Log.LogWarning((string)("[Act][Network] RequestActStatusRefresh 失败 actId={0}, retCode: {1}"), (actId), (num3));
							flag = (byte)(0) != 0;
							break;
						default:
						{
							ZoneActGetListReq zoneActGetListReq = new ZoneActGetListReq();
							((RepeatedField<int>)(((ZoneActGetListReq)(zoneActGetListReq)).ActIdList)).Add((actId));
							Log.LogInfo((string)("[Act][Network] RequestActStatusRefresh: actId={0}"), (actId));
							eTTask = ((ETTask<NetworkResult<ZoneActGetListResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneActGetListResp>(((uint)(51470337)), (IMsg)(zoneActGetListReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneActGetListResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0215;
						}
						case 8:
							num5 = 0;
							goto IL_02ab;
						case 6:
							Log.LogError((string)("[Act][Network] RequestActStatusRefresh 接收失败 actId={0}"), (actId));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 9:
						{
							zoneActGetListResp = ((NetworkResult<ZoneActGetListResp>*)((nint)(&networkResult)))->Data;
							RetInfo retInfo = ((ZoneActGetListResp)(zoneActGetListResp)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								num2 = 8;
							}
							else
							{
								retInfo2 = retInfo;
								num2 = 4;
							}
							continue;
						}
						case 2:
							{
								ActivityCenterComponentSystem.ApplyActBriefRefresh((ActivityCenterComponent)(self), (RepeatedField<ZoneActBriefInfo>)(((ZoneActGetListResp)(zoneActGetListResp)).ActBriefList));
								flag = (byte)(1) != 0;
								break;
							}
							IL_02ab:
							num4 = num5;
							num2 = 0;
							continue;
							IL_0215:
							num2 = 7;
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
		private struct <RequestBlessCenter>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneActRunCmdResp> <>t__builder;

			public int ipId;

			public ActivityCenterComponent self;

			public int actId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneActRunCmdResp zoneActRunCmdResp;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<ZoneActRunCmdResp> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							ZoneActRunCmdInput zoneActRunCmdInput = new ZoneActRunCmdInput();
							ZoneAct3Input zoneAct3Input = new ZoneAct3Input();
							((ZoneAct3Input)(zoneAct3Input)).IpId = (ipId);
							((ZoneActRunCmdInput)(zoneActRunCmdInput)).Act3Input = (ZoneAct3Input)(zoneAct3Input);
							ZoneActRunCmdInput zoneActRunCmdInput2 = zoneActRunCmdInput;
							eTTask = ((ETTask<ZoneActRunCmdResp>)(((ActivityCenterComponent)(self)).RunActCmd((actId), (2), (ZoneActRunCmdInput)(zoneActRunCmdInput2)))).GetAwaiter();
							if (!((ETTask<ZoneActRunCmdResp>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00af;
						}
						case 1:
							eTTask = (ETTask<ZoneActRunCmdResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00af;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneActRunCmdResp>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								zoneActRunCmdResp = ((ETTask<ZoneActRunCmdResp>)(eTTask)).GetResult();
								break;
							}
							IL_00af:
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
					((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneActRunCmdResp)(zoneActRunCmdResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestBlessChangePage>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneActRunCmdResp> <>t__builder;

			public int ipId;

			public ActivityCenterComponent self;

			public int actId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneActRunCmdResp zoneActRunCmdResp;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<ZoneActRunCmdResp> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							ZoneActRunCmdInput zoneActRunCmdInput = new ZoneActRunCmdInput();
							ZoneAct3Input zoneAct3Input = new ZoneAct3Input();
							((ZoneAct3Input)(zoneAct3Input)).IpId = (ipId);
							((ZoneActRunCmdInput)(zoneActRunCmdInput)).Act3Input = (ZoneAct3Input)(zoneAct3Input);
							ZoneActRunCmdInput zoneActRunCmdInput2 = zoneActRunCmdInput;
							eTTask = ((ETTask<ZoneActRunCmdResp>)(((ActivityCenterComponent)(self)).RunActCmd((actId), (1), (ZoneActRunCmdInput)(zoneActRunCmdInput2)))).GetAwaiter();
							if (!((ETTask<ZoneActRunCmdResp>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00de;
						}
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneActRunCmdResp>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask<ZoneActRunCmdResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00de;
						case 0:
							{
								zoneActRunCmdResp = ((ETTask<ZoneActRunCmdResp>)(eTTask)).GetResult();
								break;
							}
							IL_00de:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneActRunCmdResp)(zoneActRunCmdResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestBlessLike>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneAct3BlessLikeResp> <>t__builder;

			public int actId;

			public long uniqueId;

			public int likeNum;

			public ActivityCenterComponent self;

			private Scene <scene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneAct3BlessLikeResp zoneAct3BlessLikeResp;
				try
				{
					int num2 = ((num != 0) ? 6 : 3);
					NetworkResult<ZoneAct3BlessLikeResp> networkResult = default;
					ETTask<NetworkResult<ZoneAct3BlessLikeResp>> eTTask = default;
					int num3 = default;
					ZoneAct3BlessLikeResp zoneAct3BlessLikeResp2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneAct3BlessLikeResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneAct3BlessLikeResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 2 : 0);
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneAct3BlessLikeResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneAct3BlessLikeResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							num3 = ((RetInfo)(((ZoneAct3BlessLikeResp)(zoneAct3BlessLikeResp2)).RetInfo)).RetCode;
							goto IL_00dc;
						case 7:
							Log.LogWarning((string)("[Act][Network] RequestBlessLike 失败 actId={0} uniqueId={1}, retCode: {2}"), (actId), (uniqueId), (num3));
							NetWorkUtils.ShowErrorMessageFromServer((string)(""), (num3), (Scene)(<scene>5__2), (System.Action)(null));
							goto IL_00e5;
						default:
						{
							ZoneAct3BlessLikeReq zoneAct3BlessLikeReq = new ZoneAct3BlessLikeReq();
							((ZoneAct3BlessLikeReq)(zoneAct3BlessLikeReq)).ActId = (actId);
							((ZoneAct3BlessLikeReq)(zoneAct3BlessLikeReq)).UniqueId = (uniqueId);
							((ZoneAct3BlessLikeReq)(zoneAct3BlessLikeReq)).LikeNum = (likeNum);
							ZoneAct3BlessLikeReq zoneAct3BlessLikeReq2 = zoneAct3BlessLikeReq;
							Log.LogInfo((string)("[Act][Network] RequestBlessLike: actId={0} uniqueId={1} likeNum={2}"), (actId), (uniqueId), (likeNum));
							<scene>5__2 = ((Entity)(self)).ClientScene();
							eTTask = ((ETTask<NetworkResult<ZoneAct3BlessLikeResp>>)(((NetworkComponent)(((Entity)(<scene>5__2)).GetComponent<NetworkComponent>())).SendAsync<ZoneAct3BlessLikeResp>(((uint)(51470354)), (IMsg)(zoneAct3BlessLikeReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAct3BlessLikeResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00b6;
						}
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneAct3BlessLikeResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b6;
						case 0:
							Log.LogError((string)("[Act][Network] RequestBlessLike 接收失败 actId={0} uniqueId={1}"), (actId), (uniqueId));
							zoneAct3BlessLikeResp = null;
							break;
						case 2:
							zoneAct3BlessLikeResp2 = ((NetworkResult<ZoneAct3BlessLikeResp>*)((nint)(&networkResult)))->Data;
							num3 = 0;
							if (((ZoneAct3BlessLikeResp)(zoneAct3BlessLikeResp2)).RetInfo != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_00dc;
						case 8:
							{
								zoneAct3BlessLikeResp = zoneAct3BlessLikeResp2;
								break;
							}
							IL_00e5:
							num2 = 8;
							continue;
							IL_00b6:
							num2 = 4;
							continue;
							IL_00dc:
							if (num3 != 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_00e5;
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder<ZoneAct3BlessLikeResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<scene>5__2 = null;
				((ETAsyncTaskMethodBuilder<ZoneAct3BlessLikeResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneAct3BlessLikeResp)(zoneAct3BlessLikeResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneAct3BlessLikeResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestBlessSend>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneAct3BlessSendResp> <>t__builder;

			public int actId;

			public int ipId;

			public string text;

			public bool aceCheck;

			public ActivityCenterComponent self;

			private Scene <scene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneAct3BlessSendResp zoneAct3BlessSendResp;
				try
				{
					int num2 = ((num != 0) ? 10 : 8);
					ZoneAct3BlessSendResp zoneAct3BlessSendResp2 = default;
					NetworkResult<ZoneAct3BlessSendResp> networkResult = default;
					int num5 = default;
					ETTask<NetworkResult<ZoneAct3BlessSendResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							zoneAct3BlessSendResp2 = ((NetworkResult<ZoneAct3BlessSendResp>*)((nint)(&networkResult)))->Data;
							num5 = ExprUtility.Multiply((-1691519837), (0));
							if (((ZoneAct3BlessSendResp)(zoneAct3BlessSendResp2)).RetInfo != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0167;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneAct3BlessSendResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneAct3BlessSendResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							eTTask = (ETTask<NetworkResult<ZoneAct3BlessSendResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015b;
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneAct3BlessSendResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneAct3BlessSendResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 4 : 2);
							continue;
						case 9:
							NetWorkUtils.ShowErrorMessageFromServer((string)(""), (num5), (Scene)(<scene>5__2), (System.Action)(null));
							goto IL_012c;
						case 6:
							num5 = ((RetInfo)(((ZoneAct3BlessSendResp)(zoneAct3BlessSendResp2)).RetInfo)).RetCode;
							goto IL_0167;
						case 0:
							Log.LogWarning((string)("[Act][Network] RequestBlessSend 失败 actId={0}, retCode: {1}"), (actId), (num5));
							num2 = (aceCheck ? 3 : 9);
							continue;
						case 4:
							Log.LogError((string)("[Act][Network] RequestBlessSend 接收失败 actId={0}"), (actId));
							zoneAct3BlessSendResp = null;
							break;
						case 3:
						{
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((10237823));
							UIHelper.ShowTips((string)("祝福内容违规不通过"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto IL_012c;
						}
						default:
						{
							ZoneAct3BlessSendReq zoneAct3BlessSendReq = new ZoneAct3BlessSendReq();
							((ZoneAct3BlessSendReq)(zoneAct3BlessSendReq)).ActId = (actId);
							((ZoneAct3BlessSendReq)(zoneAct3BlessSendReq)).IpId = (ipId);
							((ZoneAct3BlessSendReq)(zoneAct3BlessSendReq)).Text = (string)(text);
							((ZoneAct3BlessSendReq)(zoneAct3BlessSendReq)).AceCheck = ((aceCheck ? ((byte)1) : ((byte)0))) != 0;
							ZoneAct3BlessSendReq zoneAct3BlessSendReq2 = zoneAct3BlessSendReq;
							Log.LogInfo((string)("[Act][Network] RequestBlessSend: actId={0} ipId={1} aceCheck={2}"), (actId), (ipId), ((aceCheck ? ((byte)1) : ((byte)0))) != 0);
							<scene>5__2 = ((Entity)(self)).ClientScene();
							eTTask = ((ETTask<NetworkResult<ZoneAct3BlessSendResp>>)(((NetworkComponent)(((Entity)(<scene>5__2)).GetComponent<NetworkComponent>())).SendAsync<ZoneAct3BlessSendResp>(((uint)ExprUtility.Xor((-881070598), (-932540949))), (IMsg)(zoneAct3BlessSendReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAct3BlessSendResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_015b;
						}
						case 5:
							{
								zoneAct3BlessSendResp = zoneAct3BlessSendResp2;
								break;
							}
							IL_015b:
							num2 = 7;
							continue;
							IL_012c:
							num2 = 5;
							continue;
							IL_0167:
							if (num5 != 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_012c;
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder<ZoneAct3BlessSendResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
				((ETAsyncTaskMethodBuilder<ZoneAct3BlessSendResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneAct3BlessSendResp)(zoneAct3BlessSendResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneAct3BlessSendResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestVtuberCellBox>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneActRunCmdResp> <>t__builder;

			public int vtuberIpId;

			public ActivityCenterComponent self;

			public int actId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneActRunCmdResp zoneActRunCmdResp;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask<ZoneActRunCmdResp> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<ZoneActRunCmdResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bd;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneActRunCmdResp>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ZoneActRunCmdInput zoneActRunCmdInput = new ZoneActRunCmdInput();
							ZoneAct2Input zoneAct2Input = new ZoneAct2Input();
							((ZoneAct2Input)(zoneAct2Input)).VtuberIpId = (vtuberIpId);
							((ZoneActRunCmdInput)(zoneActRunCmdInput)).Act2Input = (ZoneAct2Input)(zoneAct2Input);
							ZoneActRunCmdInput zoneActRunCmdInput2 = zoneActRunCmdInput;
							eTTask = ((ETTask<ZoneActRunCmdResp>)(((ActivityCenterComponent)(self)).RunActCmd((actId), (ExprUtility.Xor((-2097817526), (-2097817525))), (ZoneActRunCmdInput)(zoneActRunCmdInput2)))).GetAwaiter();
							if (!((ETTask<ZoneActRunCmdResp>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00bd;
						}
						case 3:
							{
								zoneActRunCmdResp = ((ETTask<ZoneActRunCmdResp>)(eTTask)).GetResult();
								break;
							}
							IL_00bd:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneActRunCmdResp)(zoneActRunCmdResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RunActCmd>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneActRunCmdResp> <>t__builder;

			public int actId;

			public int cmdId;

			public ZoneActRunCmdInput input;

			public ActivityCenterComponent self;

			private Scene <scene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneActRunCmdResp zoneActRunCmdResp;
				try
				{
					int num2 = ((num != 0) ? 1 : 10);
					ZoneActRunCmdResp zoneActRunCmdResp2 = default;
					NetworkResult<ZoneActRunCmdResp> networkResult = default;
					RetInfo retInfo2 = default;
					ETTask<NetworkResult<ZoneActRunCmdResp>> eTTask = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						int num5;
						switch (num2)
						{
						case 3:
						{
							zoneActRunCmdResp2 = ((NetworkResult<ZoneActRunCmdResp>*)((nint)(&networkResult)))->Data;
							RetInfo retInfo = ((ZoneActRunCmdResp)(zoneActRunCmdResp2)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								num2 = 4;
							}
							else
							{
								retInfo2 = retInfo;
								num2 = 8;
							}
							continue;
						}
						case 10:
							eTTask = (ETTask<NetworkResult<ZoneActRunCmdResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c2;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneActRunCmdResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneActRunCmdResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneActRunCmdResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 3 : 6);
							continue;
						case 4:
							num5 = 0;
							goto IL_02d7;
						case 6:
							Log.LogError((string)("[Act][Network] RunActCmd 接收失败 actId={0} cmdId={1}"), (actId), (cmdId));
							zoneActRunCmdResp = null;
							break;
						case 8:
							num5 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_02d7;
						default:
						{
							ZoneActRunCmdReq zoneActRunCmdReq = new ZoneActRunCmdReq();
							((ZoneActRunCmdReq)(zoneActRunCmdReq)).ActId = (actId);
							((ZoneActRunCmdReq)(zoneActRunCmdReq)).CmdId = (cmdId);
							((ZoneActRunCmdReq)(zoneActRunCmdReq)).CmdInput = (ZoneActRunCmdInput)(input);
							ZoneActRunCmdReq zoneActRunCmdReq2 = zoneActRunCmdReq;
							Log.LogInfo((string)("[Act][Network] RunActCmd: actId={0} cmdId={1}"), (actId), (cmdId));
							<scene>5__2 = ((Entity)(self)).ClientScene();
							eTTask = ((ETTask<NetworkResult<ZoneActRunCmdResp>>)(((NetworkComponent)(((Entity)(<scene>5__2)).GetComponent<NetworkComponent>())).SendAsync<ZoneActRunCmdResp>(((uint)51470340), (IMsg)(zoneActRunCmdReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneActRunCmdResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00c2;
						}
						case 0:
							Log.LogWarning((string)("[Act][Network] RunActCmd 失败 actId={0} cmdId={1}, retCode: {2}"), (actId), (cmdId), (num3));
							NetWorkUtils.ShowErrorMessageFromServer((string)(""), (num3), (Scene)(<scene>5__2), (System.Action)(null));
							zoneActRunCmdResp = zoneActRunCmdResp2;
							break;
						case 9:
							num3 = num4;
							num2 = ((num3 == 0) ? 7 : 0);
							continue;
						case 7:
							{
								zoneActRunCmdResp = zoneActRunCmdResp2;
								break;
							}
							IL_02d7:
							num4 = num5;
							num2 = 9;
							continue;
							IL_00c2:
							num2 = 5;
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
				((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneActRunCmdResp)(zoneActRunCmdResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendActDetail>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int actId;

			public ActivityCenterComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					NetworkResult<ZoneActGetInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneActGetInfoResp>> eTTask = default;
					RetInfo retInfo2 = default;
					int num4 = default;
					while (true)
					{
						int num5;
						switch (num2)
						{
						case 6:
							networkResult = ((ETTask<NetworkResult<ZoneActGetInfoResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneActGetInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 2 : 8);
							continue;
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneActGetInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e9;
						default:
						{
							ZoneActGetInfoReq zoneActGetInfoReq = new ZoneActGetInfoReq();
							((ZoneActGetInfoReq)(zoneActGetInfoReq)).ActId = (actId);
							ZoneActGetInfoReq zoneActGetInfoReq2 = zoneActGetInfoReq;
							Log.LogInfo((string)("[Act][Network] RequestActDetail: actId={0}"), (actId));
							eTTask = ((ETTask<NetworkResult<ZoneActGetInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneActGetInfoResp>(((uint)(0x66C41F15 ^ 1708490519)), (IMsg)(zoneActGetInfoReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneActGetInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01e9;
						}
						case 0:
							num5 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_02ba;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneActGetInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							num5 = 0;
							goto IL_02ba;
						case 7:
							Log.LogError((string)("[Act][Network] RequestActDetail 网络失败 actId={0}, errorCode: {1}"), (actId), (((NetworkResult<ZoneActGetInfoResp>*)((nint)(&networkResult)))->ErrorCode));
							flag = (byte)(0) != 0;
							break;
						case 10:
						{
							int num3 = num4;
							Log.LogWarning((string)("[Act][Network] RequestActDetail 失败 actId={0}, retCode: {1}"), (actId), (num3));
							ActivityCenterComponentSystem.WithdrawUnavailableActivity((ActivityCenterComponent)(self), (actId));
							flag = (byte)(0) != 0;
							break;
						}
						case 2:
							num2 = ((((NetworkResult<ZoneActGetInfoResp>*)((nint)(&networkResult)))->Data != null) ? 4 : 7);
							continue;
						case 4:
						{
							RetInfo retInfo = ((ZoneActGetInfoResp)(((NetworkResult<ZoneActGetInfoResp>*)((nint)(&networkResult)))->Data)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								num2 = 9;
							}
							else
							{
								retInfo2 = retInfo;
								num2 = 0;
							}
							continue;
						}
						case 8:
							{
								ZoneActGetInfoResp zoneActGetInfoResp = ((NetworkResult<ZoneActGetInfoResp>*)((nint)(&networkResult)))->Data;
								flag = ActivityCenterComponentSystem.ApplyDetail((ActivityCenterComponent)(self), (actId), (ZoneActClientDetailInfo)(((ZoneActGetInfoResp)(zoneActGetInfoResp)).DetailInfo));
								break;
							}
							IL_01e9:
							num2 = 6;
							continue;
							IL_02ba:
							num4 = num5;
							num2 = 10;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitVtuberChallengeRedDotAsync>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public long delayMs;

			public ETCancellationToken token;

			public ActivityCenterComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					ETTask eTTask = default;
					KeyValuePair<int, ActivityData> current = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							if (((Entity)(self)).IsDisposed)
							{
								break;
							}
							num2 = 2;
							continue;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (!((ETCancellationToken)(token)).IsCancel())
							{
								num2 = 1;
								continue;
							}
							break;
						default:
							eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((delayMs), (ETCancellationToken)(token), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d0;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d0;
						case 2:
							{
								self.VtuberRedDotTimerToken = null;
								self.VtuberRedDotTimerTargetMs = ExprUtility.Multiply((-1691519837), (0));
								((ActivityCenterComponent)(self)).RefreshActRedDots();
								Dictionary<int, ActivityData>.Enumerator enumerator = self.ActivityMap.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0237:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 2:
											{
												EventSystem eventSystem = Singleton<EventSystem>.Instance;
												Scene scene = ((Entity)(self)).ClientScene();
												Evt_VtuberChallengeRedDotChanged evt_VtuberChallengeRedDotChanged = new Evt_VtuberChallengeRedDotChanged
												{
													ActId = current.Key
												};
												TraceRt.ViewEnter((454116017));
												((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_VtuberChallengeRedDotChanged));
												TraceRt.ViewExit();
												break;
											}
											default:
												current = enumerator.Current;
												if (current.Value.Type == (EActShowType)2)
												{
													num2 = 2;
													continue;
												}
												break;
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 0;
													continue;
												}
												goto end_IL_01cb;
											}
											goto IL_0237;
											continue;
											end_IL_01cb:
											break;
										}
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
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
								break;
							}
							IL_00d0:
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

		private static int s_PendingRestoreActId;

		private static readonly List<int> s_StashedActIds = new List<int>();

		private static bool s_HasStashed;

		private static int s_StashedFlag;

		private static bool s_QuestionnaireRedDotReporting;

		private static readonly HashSet<int> s_VtuberDetailFetching = new HashSet<int>();

		[EntitySystem]
		private static void Reset(this ActivityCenterComponent self)
		{
			((HashSet<int>)(self.PushedRedDotActIds)).Clear();
			((HashSet<int>)(self.ClosedRedDotActIds)).Clear();
			((HashSet<int>)(self.CompletedActIds)).Clear();
			((HashSet<int>)(self.UnavailableActIds)).Clear();
			self.EntryRedDotCount = -1;
			self.HasServerState = (byte)(0) != 0;
			self.DetailRequestTail = null;
			ActivityCenterComponentSystem.StopVtuberChallengeRedDotTimer((ActivityCenterComponent)(self));
		}

		public static void RefreshAllStatus(this ActivityCenterComponent self)
		{
			switch (0)
			{
			}
			Dictionary<int, ActivityData>.Enumerator enumerator = self.ActivityMap.GetEnumerator();
			try
			{
				while (true)
				{
					switch (0)
					{
					default:
					{
						if (!enumerator.MoveNext())
						{
							break;
						}
						switch (0)
						{
						}
						KeyValuePair<int, ActivityData> current = enumerator.Current;
						try
						{
							switch (0)
							{
							}
							ActivityCenterComponentSystem.RefreshStatus((ActivityCenterComponent)(self), (ActivityData)(current.Value));
						}
						catch (Exception ex)
						{
							switch (0)
							{
							}
							Exception ex2 = ex;
							Log.LogError((string)("[Act][Refresh] 活动状态刷新异常 actId={0} err={1}"), (current.Key), (string)(ex2.Message));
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
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			((ActivityCenterComponent)(self)).RefreshActRedDots();
		}

		private static void RefreshStatus(ActivityCenterComponent self, ActivityData data)
		{
			int num = 8;
			bool flag = default;
			ActivityData activityData2 = default;
			ActivityData activityData3 = default;
			int isCompleted = default;
			while (true)
			{
				ActivityData activityData;
				int num2;
				switch (num)
				{
				default:
					flag = ((IActivityLifecycleRule)(ActivityLifecycleRules.Get((ActivityData)(data)))).IsCompleted((ActivityData)(data));
					num = (flag ? 7 : 4);
					break;
				case 12:
					activityData = activityData2;
					num2 = (((HashSet<int>)(self.CompletedActIds)).Contains((data.ActId)) ? 1 : 0);
					goto IL_0230;
				case 5:
					num = ((data.ClaimableCount > 0) ? 10 : 13);
					break;
				case 6:
					((HashSet<int>)(self.CompletedActIds)).Remove((data.ActId));
					goto IL_0123;
				case 14:
					activityData3.IsCompleted = (byte)isCompleted != 0;
					data.IsVisibleInCenter = ActivityCenterComponentSystem.ShouldShowInCenter((ActivityData)(data));
					num = ((!data.IsVisibleInCenter) ? 9 : 0);
					break;
				case 0:
					num = (data.IsCompleted ? 2 : 5);
					break;
				case 13:
					data.Status = (EActivityStatus)(1);
					goto IL_008d;
				case 1:
					if (!flag)
					{
						activityData2 = data;
						num = 12;
					}
					else
					{
						activityData2 = data;
						num = 11;
					}
					break;
				case 4:
					if (data.Detail != null)
					{
						num = 6;
						break;
					}
					goto IL_0123;
				case 2:
					data.Status = (EActivityStatus)3;
					goto IL_008d;
				case 9:
					data.Status = (EActivityStatus)(0);
					data.Tag = (EActivityTag)ExprUtility.Multiply((-1691519837), (0));
					return;
				case 10:
					data.Status = (EActivityStatus)2;
					goto IL_008d;
				case 11:
					activityData = activityData2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0230;
				case 7:
					((HashSet<int>)(self.CompletedActIds)).Add((data.ActId));
					goto IL_0123;
				case 3:
					{
						data.Tag = ActivityCenterComponentSystem.CalcTag((ActivityCenterComponent)(self), (ActivityData)(data));
						return;
					}
					IL_0123:
					num = 1;
					break;
					IL_008d:
					num = 3;
					break;
					IL_0230:
					isCompleted = num2;
					activityData3 = activityData;
					num = 14;
					break;
				}
			}
		}

		private static EActivityTag CalcTag(ActivityCenterComponent self, ActivityData data)
		{
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((HashSet<int>)(self.SeenActIds)).Contains((data.ActId)))
					{
						return (EActivityTag)3;
					}
					num = 3;
					break;
				case 3:
					if (data.ClaimableCount <= 0)
					{
						num = 0;
						break;
					}
					return (EActivityTag)2;
				case 0:
					return (EActivityTag)(0);
				default:
					num = ((!data.IsCompleted) ? 1 : 4);
					break;
				case 4:
					return (EActivityTag)ExprUtility.Xor((-2097817526), (-2097817525));
				}
			}
		}

		public unsafe static void RefreshSortedList(this ActivityCenterComponent self)
		{
			switch (0)
			{
			default:
			{
				self.SortedList.Clear();
				Dictionary<int, ActivityData>.Enumerator enumerator = self.ActivityMap.GetEnumerator();
				int num;
				try
				{
					ActivityData value = default;
					while (true)
					{
						IL_006d:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 2:
								self.SortedList.Add(value);
								break;
							default:
								value = enumerator.Current.Value;
								if (value.IsVisibleInCenter)
								{
									num = 0;
									continue;
								}
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_003d;
								}
								num = 1;
								continue;
							case 0:
								if (value.Type != (EActShowType)6)
								{
									num = 2;
									continue;
								}
								break;
							}
							goto IL_006d;
							continue;
							end_IL_003d:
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
				ActivityData activityData = default;
				QuestionnaireDisplayData questionnaireDisplayData = default;
								goto __obf_state_0_2;
				__obf_state_0_default:
					activityData = QuestionnaireDataHelper.SelectBestAct((IEnumerable<ActivityData>)(self.ActivityMap.Values), (self.SelectedActId), out *(QuestionnaireDisplayData*)((UIntPtr)(&questionnaireDisplayData)));
					if (activityData != null)
					{
						goto __obf_state_0_0;
					}
					goto IL_0141;
				__obf_state_0_0:
					self.SortedList.Add(activityData);
					goto IL_0141;
				__obf_state_0_2:
					{
						ActivitySortUtil.Sort((List<ActivityData>)(self.SortedList));
						return;
					}
				IL_0141:
					goto __obf_state_0_2;


			}
			}
		}

		private static bool ShouldShowInCenter(ActivityData data)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				default:
					num = ((!ActivityStatusChecker.IsVisibleInCenter((ActivityData)(data))) ? 1 : 2);
					break;
				case 2:
					num = ((data.Type != (EActShowType)6) ? 0 : 3);
					break;
				case 4:
					return (byte)(1) != 0;
				case 3:
					num = ((data.Detail != null) ? 5 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					return QuestionnaireDataHelper.HasDisplayableQuestionnaire((ActivityData)(data));
				}
			}
		}

		public static void ReevaluateActivity(this ActivityCenterComponent self, int actId)
		{
			ActivityData activityData = default;
			bool isCompleted = default;
						goto __obf_state_1_default;
			__obf_state_1_default:
				activityData = ((ActivityCenterComponent)(self)).GetActivity((actId));
				if (activityData == null)
				{
					return;
				}
				goto __obf_state_1_3;
			__obf_state_1_3:
				isCompleted = activityData.IsCompleted;
				ActivityCenterComponentSystem.RefreshStatus((ActivityCenterComponent)(self), (ActivityData)(activityData));
				((ActivityCenterComponent)(self)).RefreshActRedDots();
				if (self.SortedList.Contains(activityData) == activityData.IsVisibleInCenter)
				{
					goto __obf_state_1_2;
				}
				goto IL_0030;
			__obf_state_1_2:
				if (isCompleted == activityData.IsCompleted)
				{
					return;
				}
				goto IL_0030;
			__obf_state_1_0:
				{
					Log.LogInfo((string)("[Act][Refresh] actId={0} 可见性={1} 完成={2}"), (actId), ((activityData.IsVisibleInCenter ? ((byte)1) : ((byte)0))) != 0, ((activityData.IsCompleted ? ((byte)1) : ((byte)0))) != 0);
					((ActivityCenterComponent)(self)).RefreshSortedList();
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					TraceRt.ViewEnter((305973443));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
					TraceRt.ViewExit();
					return;
				}
			IL_0030:
				goto __obf_state_1_0;


		}

		public static void SetPendingRestoreActId(int actId)
		{
			s_PendingRestoreActId = actId;
		}

		public static int ConsumePendingRestoreActId()
		{
			int result = s_PendingRestoreActId;
			s_PendingRestoreActId = 0;
			return result;
		}

		public static void SelectActivity(this ActivityCenterComponent self, int actId)
		{
			int num = 4;
			ActivityData activityData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					activityData.Tag = ActivityCenterComponentSystem.CalcTag((ActivityCenterComponent)(self), (ActivityData)(activityData));
					goto IL_003e;
				case 1:
					Log.LogError((string)("[Act][Select] 活动不存在 actId={0}"), (actId));
					return;
				default:
					num = ((!self.ActivityMap.ContainsKey(actId)) ? 1 : 3);
					break;
				case 3:
					self.SelectedActId = actId;
					((HashSet<int>)(self.SeenActIds)).Add((actId));
					activityData = self.ActivityMap[actId];
					if (activityData.Tag == (EActivityTag)3)
					{
						num = 2;
						break;
					}
					goto IL_003e;
				case 0:
					{
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = ((Entity)(self)).ClientScene();
						Evt_ActivityDataChanged evt_ActivityDataChanged = new Evt_ActivityDataChanged
						{
							ActId = actId
						};
						TraceRt.ViewEnter((208982533));
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ActivityDataChanged));
						TraceRt.ViewExit();
						return;
					}
					IL_003e:
					num = 0;
					break;
				}
			}
		}

		public static ActivityData GetActivity(this ActivityCenterComponent self, int actId)
		{
			self.ActivityMap.TryGetValue(actId, out var value);
			return value;
		}

		public static ActivityData FindActivityByType(this ActivityCenterComponent self, EActShowType type)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, ActivityData>.Enumerator enumerator = self.ActivityMap.GetEnumerator();
				try
				{
					ActivityData value = default;
					while (true)
					{
						IL_007d:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								return value;
							default:
								value = enumerator.Current.Value;
								if (value != null)
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0032;
								}
								num = 0;
								continue;
							case 2:
								if (value.Type == type)
								{
									num = 3;
									continue;
								}
								break;
							}
							goto IL_007d;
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
				return null;
			}
			}
		}

		public static int GetFinalBossPassMax(ZoneActClientDetailInfo detail)
		{
			int num = ((detail != null) ? 4 : 3);
			ZoneAct2Detail zoneAct2Detail2 = default;
			int? num3 = default;
			while (true)
			{
				int? num4;
				switch (num)
				{
				default:
					num4 = null;
					goto IL_0085;
				case 2:
					num4 = ((ZoneAct2Detail)(zoneAct2Detail2)).FinalBoosPassTaskCount;
					goto IL_0085;
				case 4:
				{
					ZoneAct2Detail zoneAct2Detail = ((ZoneActClientDetailInfo)(detail)).Act2Detail;
					if (zoneAct2Detail == null)
					{
						zoneAct2Detail2 = zoneAct2Detail;
						num = 1;
					}
					else
					{
						zoneAct2Detail2 = zoneAct2Detail;
						num = 2;
					}
					break;
				}
				case 1:
					num4 = null;
					goto IL_0085;
				case 0:
					{
						int? num2 = num3;
						return num2.GetValueOrDefault();
					}
					IL_0085:
					num3 = num4;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestActList>d__14))]
		public unsafe static ETTask<bool> RequestActList(this ActivityCenterComponent self)
		{
			<RequestActList>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<RequestActList>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestActDetail>d__15))]
		public unsafe static ETTask<bool> RequestActDetail(this ActivityCenterComponent self, int actId)
		{
			<RequestActDetail>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<RequestActDetail>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendActDetail>d__16))]
		private unsafe static ETTask<bool> SendActDetail(this ActivityCenterComponent self, int actId)
		{
			<SendActDetail>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<SendActDetail>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void WithdrawUnavailableActivity(this ActivityCenterComponent self, int actId)
		{
			int num = 0;
			ActivityData activityData = default;
			while (true)
			{
				switch (num)
				{
				default:
					((HashSet<int>)(self.UnavailableActIds)).Add((actId));
					activityData = ((ActivityCenterComponent)(self)).GetActivity((actId));
					if (activityData == null)
					{
						return;
					}
					break;
				case 1:
					activityData.IsServerVisible = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((ActivityCenterComponent)(self)).ReevaluateActivity((actId));
					return;
				}
				num = 1;
			}
		}

		private static bool ApplyDetail(this ActivityCenterComponent self, int actId, ZoneActClientDetailInfo detail)
		{
			int num = 2;
			ActivityData activityData = default;
			while (true)
			{
				switch (num)
				{
				default:
					activityData = ((ActivityCenterComponent)(self)).GetActivity((actId));
					num = ((activityData != null) ? 1 : 0);
					break;
				case 0:
					Log.LogError((string)("[Act][Network] RequestActDetail 本地活动不存在 actId={0}"), (actId));
					return (byte)(0) != 0;
				case 1:
				{
					activityData.Detail = detail;
					((ActivityCenterComponent)(self)).ReevaluateActivity((actId));
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					Evt_ActivityDataChanged evt_ActivityDataChanged = new Evt_ActivityDataChanged
					{
						ActId = actId
					};
					TraceRt.ViewEnter((473192584));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ActivityDataChanged));
					TraceRt.ViewExit();
					return (byte)(1) != 0;
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<RunActCmd>d__19))]
		public unsafe static ETTask<ZoneActRunCmdResp> RunActCmd(this ActivityCenterComponent self, int actId, int cmdId, ZoneActRunCmdInput input)
		{
			<RunActCmd>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.cmdId = cmdId;
			obj.input = input;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<RunActCmd>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestActStatusRefresh>d__20))]
		public unsafe static ETTask<bool> RequestActStatusRefresh(this ActivityCenterComponent self, int actId)
		{
			<RequestActStatusRefresh>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<RequestActStatusRefresh>d__20*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void ApplyActBriefRefresh(this ActivityCenterComponent self, RepeatedField<ZoneActBriefInfo> actBriefList)
		{
			if (actBriefList == null)
			{
				return;
			}
			int num = 0;
			ActivityData activityData = default;
			ZoneActBriefInfo current = default;
			bool isServerVisible = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((RepeatedField<ZoneActBriefInfo>)(actBriefList)).Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					bool flag = (byte)(0) != 0;
					using (IEnumerator<ZoneActBriefInfo> enumerator = actBriefList.GetEnumerator())
					{
						while (true)
						{
							IL_01d2:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 5:
									ActivityCenterComponentSystem.RefreshStatus((ActivityCenterComponent)(self), (ActivityData)(activityData));
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									Log.LogInfo((string)("[Act][Refresh] 单活动状态刷新 actId={0} status={1} serverDone={2} visible={3}"), (((ZoneActBriefInfo)(current)).Id), (((ZoneActBriefInfo)(current)).Status), ((activityData.ServerCompleted ? ((byte)1) : ((byte)0))) != 0, ((activityData.IsVisibleInCenter ? ((byte)1) : ((byte)0))) != 0);
									break;
								case 3:
									ActivityCenterComponentSystem.AddActivity((ActivityCenterComponent)(self), (ZoneActBriefInfo)(current));
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									break;
								case 1:
									if (isServerVisible == activityData.IsServerVisible)
									{
										break;
									}
									goto IL_00f5;
								case 0:
								{
									bool serverCompleted = activityData.ServerCompleted;
									isServerVisible = activityData.IsServerVisible;
									ActivityCenterComponentSystem.ApplyActStatus((ActivityData)(activityData), (EnumActStatus)(((ZoneActBriefInfo)(current)).Status));
									activityData.IsOperable = (uint)((ZoneActBriefInfo)(current)).IsOperable > (uint)ExprUtility.Multiply((-1691519837), (0));
									if (serverCompleted == activityData.ServerCompleted)
									{
										num = 1;
										continue;
									}
									goto IL_00f5;
								}
								default:
									current = enumerator.Current;
									activityData = ((ActivityCenterComponent)(self)).GetActivity((((ZoneActBriefInfo)(current)).Id));
									num = ((activityData == null) ? 3 : 0);
									continue;
								case 4:
									{
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_005d;
									}
									IL_00f5:
									num = 5;
									continue;
								}
								goto IL_01d2;
								continue;
								end_IL_005d:
								break;
							}
							break;
						}
					}
					if (flag)
					{
						switch (0)
						{
						}
						((ActivityCenterComponent)(self)).RefreshSortedList();
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = ((Entity)(self)).ClientScene();
						TraceRt.ViewEnter((500200920));
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
						TraceRt.ViewExit();
					}
					return;
				}
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<ClaimActTaskReward>d__22))]
		public unsafe static ETTask<bool> ClaimActTaskReward(this ActivityCenterComponent self, int actId, int taskId)
		{
			<ClaimActTaskReward>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.taskId = taskId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<ClaimActTaskReward>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReportNewGuideDayClicked>d__23))]
		public unsafe static ETTask<bool> ReportNewGuideDayClicked(this ActivityCenterComponent self, int actId, int day)
		{
			<ReportNewGuideDayClicked>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.day = day;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<ReportNewGuideDayClicked>d__23*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void ApplyAct4RedPointFlag(this ActivityCenterComponent self, int actId, int flag)
		{
			int num = 0;
			ActivityData activityData = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = null;
					goto IL_00ad;
				default:
				{
					ActivityData activityData2 = ((ActivityCenterComponent)(self)).GetActivity((actId));
					if (activityData2 == null)
					{
						activityData = activityData2;
						num = 3;
					}
					else
					{
						activityData = activityData2;
						num = 5;
					}
					break;
				}
				case 2:
					if (((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act4Detail == null)
					{
						num = 6;
						break;
					}
					goto IL_004f;
				case 5:
					obj2 = activityData.Detail;
					goto IL_00ad;
				case 6:
					((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act4Detail = (ZoneAct4Detail)(new ZoneAct4Detail());
					goto IL_004f;
				case 4:
					zoneActClientDetailInfo = (ZoneActClientDetailInfo)obj;
					if (zoneActClientDetailInfo == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					{
						((ZoneAct4Detail)(((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act4Detail)).RedPointFlag = (flag);
						Log.LogInfo((string)("[Act][SetDay] apply actId={0} flag={1} curDay={2}"), (actId), (flag), (((ZoneAct4Detail)(((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act4Detail)).CurDay));
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = ((Entity)(self)).ClientScene();
						Evt_ActivityDataChanged evt_ActivityDataChanged = new Evt_ActivityDataChanged
						{
							ActId = actId
						};
						TraceRt.ViewEnter((16774380));
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ActivityDataChanged));
						TraceRt.ViewExit();
						return;
					}
					IL_00ad:
					obj = obj2;
					num = 4;
					break;
					IL_004f:
					num = 1;
					break;
				}
			}
		}

		public static void ApplyServerState(this ActivityCenterComponent self, RepeatedField<ZoneActBriefInfo> actBriefList)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					self.ActivityMap.Clear();
					self.SortedList.Clear();
					if (actBriefList != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
				{
					using (IEnumerator<ZoneActBriefInfo> enumerator = actBriefList.GetEnumerator())
					{
						while (true)
						{
							IL_0060:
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
									goto end_IL_0050;
								}
								ZoneActBriefInfo current = enumerator.Current;
								ActivityCenterComponentSystem.AddActivity((ActivityCenterComponent)(self), (ZoneActBriefInfo)(current));
								goto IL_0060;
								continue;
								end_IL_0050:
								break;
							}
							break;
						}
					}
					break;
				}
				}
				break;
				IL_0016:
				num = 1;
			}
			switch (0)
			{
			}
			self.HasServerState = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((ActivityCenterComponent)(self)).RefreshAllStatus();
			((ActivityCenterComponent)(self)).RefreshSortedList();
			Log.LogInfo((string)("[Act][Network] 服务器活动列表落地 count={0}"), (self.ActivityMap.Count));
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(self)).ClientScene();
			TraceRt.ViewEnter((ExprUtility.Multiply((-404162933), (-126160157))));
			((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
			TraceRt.ViewExit();
		}

		private static void AddActivity(this ActivityCenterComponent self, ZoneActBriefInfo brief)
		{
			try
			{
				CActConfig cActConfig = default;
								goto __obf_state_2_default;
				__obf_state_2_default:
					cActConfig = ((ZoneActBriefInfo)(brief)).ActCfg;
					if (cActConfig != null)
					{
						goto __obf_state_2_1;
					}
					goto IL_003f;
				__obf_state_2_3:
					Log.LogWarning((string)("[Act][Network] 活动配置缺失或显示类型未配 actId={0}"), (((ZoneActBriefInfo)(brief)).Id));
					return;
				__obf_state_2_1:
					if (((CActConfig)(cActConfig)).ShowType != EActShowType.None)
					{
						goto __obf_state_2_2;
					}
					goto IL_003f;
				__obf_state_2_2:
					{
						ActivityData activityData = new ActivityData
						{
							ActId = ((CActConfig)(cActConfig)).Id,
							Type = ((CActConfig)(cActConfig)).ShowType,
							Cfg = cActConfig,
							Skin = ActivitySkin.FromCfg((CActConfig)(cActConfig)),
							IsOperable = ((uint)((ZoneActBriefInfo)(brief)).IsOperable > (uint)(0)),
							DisappearMode = ActivityCenterComponentSystem.ParseDisappearMode((((CActConfig)(cActConfig)).Disappear))
						};
						activityData.ServerCompleted = ((HashSet<int>)(self.CompletedActIds)).Contains((activityData.ActId));
						activityData.IsServerVisible = (((HashSet<int>)(self.UnavailableActIds)).Contains((activityData.ActId)) ? 1 : 0) == 0;
						ActivityCenterComponentSystem.ApplyActStatus((ActivityData)(activityData), (EnumActStatus)(((ZoneActBriefInfo)(brief)).Status));
						Log.LogInfo((string)("[Act][Probe] actId={0} briefStatus={1} serverDone={2} operable={3}"), (((ZoneActBriefInfo)(brief)).Id), (((ZoneActBriefInfo)(brief)).Status), ((activityData.ServerCompleted ? ((byte)1) : ((byte)0))) != 0, (((ZoneActBriefInfo)(brief)).IsOperable));
						self.ActivityMap[activityData.ActId] = activityData;
						return;
					}
				IL_003f:
					goto __obf_state_2_3;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)("[Act][Network] 活动数据落地异常 actId={0} err={1}"), (((ZoneActBriefInfo)(brief)).Id), (string)(ex2.Message));
			}
		}

		private static EActDisappearMode ParseDisappearMode(int value)
		{
			int num = ((value == 0) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (EActDisappearMode)(1);
				default:
					if (value != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return (EActDisappearMode)2;
					}
					break;
				case 2:
					return (EActDisappearMode)(0);
				}
				num = 1;
			}
		}

		private static void ApplyActStatus(ActivityData data, EnumActStatus status)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					data.ServerCompleted = (byte)(1) != 0;
					return;
				case 0:
					data.ClaimableCount = 1;
					return;
				case 3:
					data.IsServerVisible = (byte)(0) != 0;
					return;
				}
				switch (status - 2)
				{
				case EnumActStatus.EActStatNew:
					num = 0;
					break;
				case EnumActStatus.EActStatNormal:
					num = 1;
					break;
				default:
					return;
				case EnumActStatus.EActStatFinished:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestBlessSend>d__29))]
		public unsafe static ETTask<ZoneAct3BlessSendResp> RequestBlessSend(this ActivityCenterComponent self, int actId, int ipId, string text, bool aceCheck)
		{
			<RequestBlessSend>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneAct3BlessSendResp>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.ipId = ipId;
			obj.text = text;
			obj.aceCheck = aceCheck;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneAct3BlessSendResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<RequestBlessSend>d__29*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneAct3BlessSendResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestBlessLike>d__30))]
		public unsafe static ETTask<ZoneAct3BlessLikeResp> RequestBlessLike(this ActivityCenterComponent self, int actId, long uniqueId, int likeNum)
		{
			<RequestBlessLike>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneAct3BlessLikeResp>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.uniqueId = uniqueId;
			obj.likeNum = likeNum;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneAct3BlessLikeResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<RequestBlessLike>d__30*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneAct3BlessLikeResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestBlessChangePage>d__31))]
		public unsafe static ETTask<ZoneActRunCmdResp> RequestBlessChangePage(this ActivityCenterComponent self, int actId, int ipId)
		{
			<RequestBlessChangePage>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.ipId = ipId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<RequestBlessChangePage>d__31*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestBlessCenter>d__32))]
		public unsafe static ETTask<ZoneActRunCmdResp> RequestBlessCenter(this ActivityCenterComponent self, int actId, int ipId)
		{
			<RequestBlessCenter>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.ipId = ipId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<RequestBlessCenter>d__32*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestVtuberCellBox>d__33))]
		public unsafe static ETTask<ZoneActRunCmdResp> RequestVtuberCellBox(this ActivityCenterComponent self, int actId, int vtuberIpId)
		{
			<RequestVtuberCellBox>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>.Create();
			obj.self = self;
			obj.actId = actId;
			obj.vtuberIpId = vtuberIpId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<RequestVtuberCellBox>d__33*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneActRunCmdResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[EntitySystem]
		private static void Awake(this ActivityCenterComponent self)
		{
			if (s_HasStashed)
			{
				switch (0)
				{
				}
				s_HasStashed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((ActivityCenterComponent)(self)).ApplyPushedRedDots((List<int>)(s_StashedActIds), (s_StashedFlag));
				s_StashedActIds.Clear();
			}
		}

		public static void StashPushedRedDots(List<int> actIds, int flag)
		{
						goto __obf_state_3_default;
			__obf_state_3_default:
				if (flag > 0)
				{
					if (actIds != null)
					{
						goto __obf_state_3_0;
					}
					goto IL_002b;
				}
				goto __obf_state_3_3;
			__obf_state_3_0:
				s_StashedActIds.AddRange(actIds);
				goto IL_002b;
			__obf_state_3_3:
				s_StashedActIds.Clear();
				goto IL_002b;
			__obf_state_3_1:
				{
					s_StashedFlag = flag;
					s_HasStashed = (byte)(1) != 0;
					return;
				}
			IL_002b:
				goto __obf_state_3_1;


		}

		public static void ApplyPushedRedDots(this ActivityCenterComponent self, List<int> actIds, int flag)
		{
			int num = 5;
			object obj2 = default;
			int num6 = default;
			int num4 = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				object obj3;
				int num7;
				int num8;
				switch (num)
				{
				case 6:
					obj3 = obj2;
					num7 = num6;
					num8 = 0;
					goto IL_0154;
				default:
					if (flag <= 0)
					{
						num = 3;
						break;
					}
					if (actIds != null)
					{
						num = 1;
						break;
					}
					goto IL_00bd;
				case 1:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e3;
				case 0:
					obj3 = obj2;
					num7 = num6;
					num8 = actIds.Count;
					goto IL_0154;
				case 3:
					((HashSet<int>)(self.PushedRedDotActIds)).Clear();
					((HashSet<int>)(self.ClosedRedDotActIds)).Clear();
					goto IL_00bd;
				case 7:
					if (actIds != null)
					{
						num6 = flag;
						obj2 = "[Act][RedDot] 收到推送 flag={0} actIds={1} 累计标记={2} 已关闭={3}";
						num = 0;
					}
					else
					{
						num6 = flag;
						obj2 = "[Act][RedDot] 收到推送 flag={0} actIds={1} 累计标记={2} 已关闭={3}";
						num = 6;
					}
					break;
				case 4:
				{
					int num5 = actIds[num4];
					((HashSet<int>)(self.PushedRedDotActIds)).Add((num5));
					((HashSet<int>)(self.ClosedRedDotActIds)).Remove((num5));
					num4 += 1;
					goto IL_00e3;
				}
				case 8:
					if (num4 < actIds.Count)
					{
						num = 4;
						break;
					}
					goto IL_00bd;
				case 2:
					{
						Log.LogInfo((string)(obj), (num2), (num3), (((HashSet<int>)(self.PushedRedDotActIds)).Count), (((HashSet<int>)(self.ClosedRedDotActIds)).Count));
						((ActivityCenterComponent)(self)).RefreshActRedDots();
						return;
					}
					IL_00bd:
					num = 7;
					break;
					IL_0154:
					num3 = num8;
					num2 = num7;
					obj = obj3;
					num = 2;
					break;
					IL_00e3:
					num = 8;
					break;
				}
			}
		}

		public static bool HasClaimableTask(this ActivityCenterComponent self, ActivityData data)
		{
			int num;
			if (self != null && data != null)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00e4;
			IL_000b:
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			int num2 = default;
			object obj2 = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					num = ((((ZoneActTaskDataItemMsg)(((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField))[(num2)])).Status != (1)) ? 8 : 3);
					continue;
				case 9:
					num = ((num2 >= ((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count) ? 5 : 7);
					continue;
				case 4:
					num2 = 0;
					goto IL_011d;
				case 11:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj2;
					num = ((repeatedField != null) ? 4 : 10);
					continue;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 12:
					obj = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).TaskList;
					goto IL_019b;
				case 1:
					obj = null;
					goto IL_019b;
				case 6:
					return (byte)(1) != 0;
				case 3:
					return (byte)(1) != 0;
				case 8:
					num2 += 1;
					goto IL_011d;
				case 2:
				{
					ZoneActClientDetailInfo detail = data.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 1;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 12;
					}
					continue;
				}
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_011d:
					num = 9;
					continue;
					IL_019b:
					obj2 = obj;
					num = 11;
					continue;
				}
				if (data.Status == EActivityStatus.NotOpen)
				{
					break;
				}
				num = 2;
			}
			goto IL_00e4;
			IL_00e4:
			num = 6;
			goto IL_000b;
		}

		public static void CloseActRedDot(this ActivityCenterComponent self, int actId)
		{
						goto __obf_state_4_default;
			__obf_state_4_1:
				if (!((HashSet<int>)(self.ClosedRedDotActIds)).Add((actId)))
				{
					return;
				}
				goto __obf_state_4_0;
			__obf_state_4_default:
				if (!((HashSet<int>)(self.PushedRedDotActIds)).Contains((actId)))
				{
					return;
				}
				goto __obf_state_4_1;
			__obf_state_4_0:
				Log.LogInfo((string)("[Act][RedDot] actId={0} 业务侧关闭页签红点"), (actId));
				((ActivityCenterComponent)(self)).RefreshActRedDots();
				return;


		}

		[AsyncStateMachine(typeof(<ReportQuestionnaireRedDotRead>d__43))]
		public unsafe static ETTask ReportQuestionnaireRedDotRead(this ActivityCenterComponent self, int shownActId)
		{
			<ReportQuestionnaireRedDotRead>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.shownActId = shownActId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<ReportQuestionnaireRedDotRead>d__43*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ClearActRedDots(this ActivityCenterComponent self)
		{
			switch (0)
			{
			}
			((HashSet<int>)(self.PushedRedDotActIds)).Clear();
			((HashSet<int>)(self.ClosedRedDotActIds)).Clear();
			self.HasServerState = (byte)(0) != 0;
			self.EntryRedDotCount = -1;
			ActivityCenterComponentSystem.StopVtuberChallengeRedDotTimer((ActivityCenterComponent)(self));
			s_HasStashed = (byte)(0) != 0;
			s_StashedActIds.Clear();
			Dictionary<int, ActivityData>.Enumerator enumerator = self.ActivityMap.GetEnumerator();
			try
			{
				while (true)
				{
					IL_00d9:
					int num = 0;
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
							goto end_IL_008f;
						}
						ActivityCenterComponentSystem.WriteActRedDot((ActivityCenterComponent)(self), (ActivityData)(enumerator.Current.Value), (ExprUtility.Multiply((-1691519837), (0))));
						goto IL_00d9;
						continue;
						end_IL_008f:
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
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(self)).ClientScene();
			Evt_ActEntryRedDotChanged evt_ActEntryRedDotChanged = new Evt_ActEntryRedDotChanged
			{
				Count = 0
			};
			TraceRt.ViewEnter((ExprUtility.Add((-915940444), (1336725543))));
			((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ActEntryRedDotChanged));
			TraceRt.ViewExit();
		}

		public static void RefreshActRedDots(this ActivityCenterComponent self)
		{
			switch (0)
			{
			}
			Dictionary<int, ActivityData>.Enumerator enumerator = self.ActivityMap.GetEnumerator();
			try
			{
				while (true)
				{
					IL_006e:
					int num = 0;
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
							goto end_IL_002e;
						}
						KeyValuePair<int, ActivityData> current = enumerator.Current;
						ActivityCenterComponentSystem.WriteActRedDot((ActivityCenterComponent)(self), (ActivityData)(current.Value), (ActivityCenterComponentSystem.CalcActRedDot((ActivityCenterComponent)(self), (ActivityData)(current.Value))));
						goto IL_006e;
						continue;
						end_IL_002e:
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
			ActivityCenterComponentSystem.RefreshEntryRedDot((ActivityCenterComponent)(self));
			ActivityCenterComponentSystem.ScheduleVtuberChallengeRedDot((ActivityCenterComponent)(self));
			ActivityCenterComponentSystem.EnsureVtuberChallengeDetail((ActivityCenterComponent)(self));
		}

		private static int CalcActRedDot(ActivityCenterComponent self, ActivityData data)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 7:
					return ActivityCenterComponentSystem.CalcVtuberChallengeActRedDot((ActivityCenterComponent)(self), (ActivityData)(data));
				case 5:
					num = ((data.Type == (EActShowType)2) ? 7 : 3);
					break;
				case 0:
					return 0;
				case 2:
					return 0;
				case 3:
					num = ((!((HashSet<int>)(self.ClosedRedDotActIds)).Contains((data.ActId))) ? 8 : 0);
					break;
				case 8:
					num = ((!((HashSet<int>)(self.PushedRedDotActIds)).Contains((data.ActId))) ? 2 : 1);
					break;
				default:
					num = (data.IsVisibleInCenter ? 5 : 6);
					break;
				case 6:
					return 0;
				case 1:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				}
			}
		}

		private static int CalcVtuberChallengeActRedDot(ActivityCenterComponent self, ActivityData data)
		{
			int num = 5;
			object obj2 = default;
			LocalStorageComponent localStorageComponent3 = default;
			int num5 = default;
			ActivityData activityData3 = default;
			IReadOnlyList<CActivityInfo> readOnlyList3 = default;
			LocalStorageComponent localStorageComponent = default;
			int num2 = default;
			ActivityData activityData = default;
			IReadOnlyList<CActivityInfo> readOnlyList = default;
			long num3 = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			CActConfig cActConfig = default;
			while (true)
			{
				LocalStorageComponent localStorageComponent2;
				int num4;
				ActivityData activityData2;
				IReadOnlyList<CActivityInfo> readOnlyList2;
				long num6;
				object obj;
				switch (num)
				{
				case 1:
					num = ((!((HashSet<int>)(self.PushedRedDotActIds)).Contains((data.ActId))) ? 12 : 0);
					continue;
				case 7:
					num = ((obj2 != null) ? 4 : 6);
					continue;
				case 12:
					return 0;
				case 8:
					localStorageComponent2 = localStorageComponent3;
					num4 = num5;
					activityData2 = activityData3;
					readOnlyList2 = readOnlyList3;
					num6 = 0;
					goto IL_01f7;
				case 2:
					num = ((!VtuberChallengeRedDot.HasRedDot((LocalStorageComponent)(localStorageComponent), (num2), (ActivityData)(activityData), (IReadOnlyList<CActivityInfo>)(readOnlyList), (num3), (TimeHelper.ServerNow()))) ? 9 : 11);
					continue;
				case 9:
				{
					ZoneActClientDetailInfo detail = data.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 3;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 10;
					}
					continue;
				}
				case 13:
					localStorageComponent2 = localStorageComponent3;
					num4 = num5;
					activityData2 = activityData3;
					readOnlyList2 = readOnlyList3;
					num6 = ((CActConfig)(cActConfig)).EndTime;
					goto IL_01f7;
				case 14:
					return 0;
				case 3:
					obj = null;
					goto IL_0226;
				case 6:
					num = ((!((HashSet<int>)(self.ClosedRedDotActIds)).Contains((data.ActId))) ? 1 : 14);
					continue;
				case 4:
					return 0;
				case 10:
					obj = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act2Detail;
					goto IL_0226;
				case 11:
					return 1;
				case 0:
					{
						return ExprUtility.Xor((-2097817526), (-2097817525));
					}
					IL_0226:
					obj2 = obj;
					num = 7;
					continue;
					IL_01f7:
					num3 = num6;
					readOnlyList = readOnlyList2;
					activityData = activityData2;
					num2 = num4;
					localStorageComponent = localStorageComponent2;
					num = 2;
					continue;
				}
				LocalStorageComponent localStorageComponent4 = ((Entity)(self)).LocalStorageComp();
				int actId = data.ActId;
				IReadOnlyList<CActivityInfo> readOnlyList4 = ((ActivityCenterComponent)(self)).GetVtuberChallengeBatchConfigs();
				CActConfig cfg = data.Cfg;
				if (cfg == null)
				{
					cActConfig = cfg;
					readOnlyList3 = readOnlyList4;
					activityData3 = data;
					num5 = actId;
					localStorageComponent3 = localStorageComponent4;
					num = 8;
				}
				else
				{
					cActConfig = cfg;
					readOnlyList3 = readOnlyList4;
					activityData3 = data;
					num5 = actId;
					localStorageComponent3 = localStorageComponent4;
					num = 13;
				}
			}
		}

		private static void EnsureVtuberChallengeDetail(this ActivityCenterComponent self)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, ActivityData>.Enumerator enumerator = self.ActivityMap.GetEnumerator();
				try
				{
					ActivityData value = default;
					ZoneActClientDetailInfo zoneActClientDetailInfo = default;
					object obj = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							object obj2;
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 7;
								continue;
							default:
								value = enumerator.Current.Value;
								if (value.Type == (EActShowType)2)
								{
									num = 1;
									continue;
								}
								break;
							case 8:
								if (((HashSet<int>)(s_VtuberDetailFetching)).Add((value.ActId)))
								{
									num = 0;
									continue;
								}
								break;
							case 4:
							{
								ZoneActClientDetailInfo detail = value.Detail;
								if (detail == null)
								{
									zoneActClientDetailInfo = detail;
									num = 2;
								}
								else
								{
									zoneActClientDetailInfo = detail;
									num = 6;
								}
								continue;
							}
							case 1:
								if (value.IsVisibleInCenter)
								{
									num = 4;
									continue;
								}
								break;
							case 0:
								((ETTask)(ActivityCenterComponentSystem.FetchVtuberChallengeDetailAsync((ActivityCenterComponent)(self), (value.ActId)))).Coroutine();
								break;
							case 2:
								obj2 = null;
								goto IL_0159;
							case 6:
								obj2 = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act2Detail;
								goto IL_0159;
							case 5:
								{
									if (obj == null)
									{
										num = 8;
										continue;
									}
									break;
								}
								IL_0159:
								obj = obj2;
								num = 5;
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

		[AsyncStateMachine(typeof(<FetchVtuberChallengeDetailAsync>d__50))]
		private unsafe static ETTask FetchVtuberChallengeDetailAsync(ActivityCenterComponent self, int actId)
		{
			<FetchVtuberChallengeDetailAsync>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.actId = actId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<FetchVtuberChallengeDetailAsync>d__50*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void WriteActRedDot(ActivityCenterComponent self, ActivityData data, int count)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (data.RedDotCount == count)
					{
						return;
					}
					break;
				case 0:
				{
					Log.LogInfo((string)("[Act][RedDot] actId={0} 页签红点 {1}->{2}"), (data.ActId), (data.RedDotCount), (count));
					data.RedDotCount = count;
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					Evt_ActRedDotChanged evt_ActRedDotChanged = new Evt_ActRedDotChanged
					{
						ActId = data.ActId,
						Count = count
					};
					TraceRt.ViewEnter((44937482));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ActRedDotChanged));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}

		private static void RefreshEntryRedDot(this ActivityCenterComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.HasServerState)
					{
						return;
					}
					break;
				case 0:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					Dictionary<int, ActivityData>.Enumerator enumerator = self.ActivityMap.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b2:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_005f;
									}
									num = 2;
									continue;
								case 0:
									num2 = 1;
									goto end_IL_005f;
								}
								if (enumerator.Current.Value.RedDotCount > 0)
								{
									num = 0;
									continue;
								}
								goto IL_00b2;
								continue;
								end_IL_005f:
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
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							if (self.EntryRedDotCount == num2)
							{
								return;
							}
							break;
						case 1:
						{
							self.EntryRedDotCount = num2;
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							Evt_ActEntryRedDotChanged evt_ActEntryRedDotChanged = new Evt_ActEntryRedDotChanged
							{
								Count = num2
							};
							TraceRt.ViewEnter((356175265));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ActEntryRedDotChanged));
							TraceRt.ViewExit();
							return;
						}
						}
						num = 1;
					}
				}
				}
				num = 0;
			}
		}

		public static int GetVtuberChallengeActId(this ActivityCenterComponent self)
		{
			int num = 0;
			ActivityData activityData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 2:
					return activityData.ActId;
				}
				ActivityData activityData2 = ((ActivityCenterComponent)(self)).FindActivityByType((EActShowType)(2));
				if (activityData2 == null)
				{
					activityData = activityData2;
					num = 1;
				}
				else
				{
					activityData = activityData2;
					num = 2;
				}
			}
		}

		public static IReadOnlyList<CActivityInfo> GetVtuberChallengeBatchConfigs(this ActivityCenterComponent self)
		{
			int num = 2;
			PlayerComponent playerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 1:
					return playerComponent.VtuberChallengeBatchList;
				}
				PlayerComponent playerComponent2 = ((Entity)(((Entity)(self)).ClientScene())).PlayerComp();
				if (playerComponent2 == null)
				{
					playerComponent = playerComponent2;
					num = 0;
				}
				else
				{
					playerComponent = playerComponent2;
					num = 1;
				}
			}
		}

		public static bool IsVtuberBatchRedDot(this ActivityCenterComponent self, ZoneAct2BatchInfo batch)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return VtuberChallengeRedDot.IsBatchRedDot((LocalStorageComponent)(((Entity)(self)).LocalStorageComp()), (num2), (CActivityInfo)(((ZoneAct2BatchInfo)(batch)).ActivityInfo), (ZoneAct2BatchInfo)(batch), (TimeHelper.ServerNow()));
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num2 = ((ActivityCenterComponent)(self)).GetVtuberChallengeActId();
				num = ((num2 == 0 || batch == null) ? 1 : 0);
			}
		}

		public static bool IsVtuberProfileRedDot(this ActivityCenterComponent self, ZoneAct2BatchInfo batch, ZoneAct2VtuberBrief vtuber)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return VtuberChallengeRedDot.IsVtuberRedDot((LocalStorageComponent)(((Entity)(self)).LocalStorageComp()), (num2), (ZoneAct2BatchInfo)(batch), (ZoneAct2VtuberBrief)(vtuber), (TimeHelper.ServerNow()));
				case 0:
					return (byte)(0) != 0;
				}
				num2 = ((ActivityCenterComponent)(self)).GetVtuberChallengeActId();
				num = ((num2 == 0) ? 0 : 2);
			}
		}

		public static void MarkVtuberBatchRead(this ActivityCenterComponent self, ZoneAct2BatchInfo batch)
		{
			int num = 3;
			int num2 = default;
			CActivityInfo cActivityInfo = default;
			int valueOrDefault = default;
			int? num4 = default;
			while (true)
			{
				int? num5;
				switch (num)
				{
				default:
					num2 = ((ActivityCenterComponent)(self)).GetVtuberChallengeActId();
					num = ((batch == null) ? 6 : 4);
					break;
				case 0:
					num5 = null;
					goto IL_012e;
				case 4:
				{
					CActivityInfo cActivityInfo2 = ((ZoneAct2BatchInfo)(batch)).ActivityInfo;
					if (cActivityInfo2 == null)
					{
						cActivityInfo = cActivityInfo2;
						num = 0;
					}
					else
					{
						cActivityInfo = cActivityInfo2;
						num = 1;
					}
					break;
				}
				case 1:
					num5 = ((CActivityInfo)(cActivityInfo)).ID;
					goto IL_012e;
				case 6:
					num5 = null;
					goto IL_012e;
				case 2:
					if (VtuberChallengeRedDot.MarkBatchRead((LocalStorageComponent)(((Entity)(self)).LocalStorageComp()), (num2), (valueOrDefault)))
					{
						num = 5;
						break;
					}
					return;
				case 7:
				{
					int? num3 = num4;
					valueOrDefault = num3.GetValueOrDefault();
					if (num2 == 0 || valueOrDefault == 0)
					{
						return;
					}
					num = 2;
					break;
				}
				case 5:
					{
						Log.LogInfo((string)("[Act][VtuberRedDot] actId={0} batchId={1} 关卡入口已读"), (num2), (valueOrDefault));
						ActivityCenterComponentSystem.OnVtuberChallengeRedDotChanged((ActivityCenterComponent)(self), (num2));
						return;
					}
					IL_012e:
					num4 = num5;
					num = 7;
					break;
				}
			}
		}

		public static void MarkVtuberEntertainmentRead(this ActivityCenterComponent self, ZoneAct2BatchInfo batch)
		{
			int num = 2;
			int num2 = default;
			CActivityInfo cActivityInfo = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					Log.LogInfo((string)("[Act][VtuberRedDot] actId={0} batchId={1} 娱乐表演赛已读"), (num2), (((CActivityInfo)(cActivityInfo)).ID));
					ActivityCenterComponentSystem.OnVtuberChallengeRedDotChanged((ActivityCenterComponent)(self), (num2));
					return;
				case 3:
					obj = ((ZoneAct2BatchInfo)(batch)).ActivityInfo;
					goto IL_00b4;
				case 4:
					cActivityInfo = (CActivityInfo)obj2;
					if (num2 != 0 && cActivityInfo != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (VtuberChallengeRedDot.MarkEntertainmentRead((LocalStorageComponent)(((Entity)(self)).LocalStorageComp()), (num2), (CActivityInfo)(cActivityInfo)))
					{
						num = 0;
						break;
					}
					return;
				default:
					{
						num2 = ((ActivityCenterComponent)(self)).GetVtuberChallengeActId();
						if (batch != null)
						{
							num = 3;
							break;
						}
						obj = null;
						goto IL_00b4;
					}
					IL_00b4:
					obj2 = obj;
					num = 4;
					break;
				}
			}
		}

		public static void MarkVtuberQuestRead(this ActivityCenterComponent self, ZoneAct2BatchInfo batch, int ipId)
		{
			int num = 2;
			CActivityInfo cActivityInfo2 = default;
			int? num4 = default;
			int valueOrDefault = default;
			int num2 = default;
			while (true)
			{
				int? num3;
				switch (num)
				{
				case 4:
					num3 = null;
					goto IL_0127;
				case 6:
				{
					CActivityInfo cActivityInfo = ((ZoneAct2BatchInfo)(batch)).ActivityInfo;
					if (cActivityInfo == null)
					{
						cActivityInfo2 = cActivityInfo;
						num = 0;
					}
					else
					{
						cActivityInfo2 = cActivityInfo;
						num = 1;
					}
					break;
				}
				case 5:
				{
					int? num5 = num4;
					valueOrDefault = num5.GetValueOrDefault();
					if (num2 == 0 || valueOrDefault == 0)
					{
						return;
					}
					num = 3;
					break;
				}
				case 1:
					num3 = ((CActivityInfo)(cActivityInfo2)).ID;
					goto IL_0127;
				default:
					num2 = ((ActivityCenterComponent)(self)).GetVtuberChallengeActId();
					num = ((batch != null) ? 6 : 4);
					break;
				case 0:
					num3 = null;
					goto IL_0127;
				case 7:
					Log.LogInfo((string)("[Act][VtuberRedDot] actId={0} batchId={1} ipId={2} 主播出题红点已读"), (num2), (valueOrDefault), (ipId));
					ActivityCenterComponentSystem.OnVtuberChallengeRedDotChanged((ActivityCenterComponent)(self), (num2));
					return;
				case 3:
					{
						if (VtuberChallengeRedDot.MarkVtuberQuestRead((LocalStorageComponent)(((Entity)(self)).LocalStorageComp()), (num2), (valueOrDefault), (ipId)))
						{
							num = 7;
							break;
						}
						return;
					}
					IL_0127:
					num4 = num3;
					num = 5;
					break;
				}
			}
		}

		public static void MarkVtuberLiveRead(this ActivityCenterComponent self, ZoneAct2BatchInfo batch, int ipId)
		{
			int num = 2;
			CActivityInfo cActivityInfo = default;
			int? num4 = default;
			int valueOrDefault = default;
			int num3 = default;
			while (true)
			{
				int? num2;
				switch (num)
				{
				case 1:
					num2 = null;
					goto IL_0124;
				case 3:
				{
					CActivityInfo cActivityInfo2 = ((ZoneAct2BatchInfo)(batch)).ActivityInfo;
					if (cActivityInfo2 == null)
					{
						cActivityInfo = cActivityInfo2;
						num = 5;
					}
					else
					{
						cActivityInfo = cActivityInfo2;
						num = 4;
					}
					break;
				}
				case 0:
				{
					int? num5 = num4;
					valueOrDefault = num5.GetValueOrDefault();
					if (num3 == 0 || valueOrDefault == 0)
					{
						return;
					}
					num = 6;
					break;
				}
				case 7:
					Log.LogInfo((string)("[Act][VtuberRedDot] actId={0} batchId={1} ipId={2} 直播已读"), (num3), (valueOrDefault), (ipId));
					ActivityCenterComponentSystem.OnVtuberChallengeRedDotChanged((ActivityCenterComponent)(self), (num3));
					return;
				case 5:
					num2 = null;
					goto IL_0124;
				default:
					num3 = ((ActivityCenterComponent)(self)).GetVtuberChallengeActId();
					num = ((batch != null) ? 3 : 1);
					break;
				case 6:
					if (VtuberChallengeRedDot.MarkVtuberRead((LocalStorageComponent)(((Entity)(self)).LocalStorageComp()), (num3), (valueOrDefault), (ipId)))
					{
						num = 7;
						break;
					}
					return;
				case 4:
					{
						num2 = ((CActivityInfo)(cActivityInfo)).ID;
						goto IL_0124;
					}
					IL_0124:
					num4 = num2;
					num = 0;
					break;
				}
			}
		}

		public static int ClearVtuberChallengeRedDotRead(this ActivityCenterComponent self)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				default:
					num3 = VtuberChallengeRedDot.ClearAllRead((LocalStorageComponent)(((Entity)(self)).LocalStorageComp()));
					Log.LogInfo((string)("[Act][VtuberRedDot] 清除本地已读记录 {0} 条"), (num3));
					num = ((num3 > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					continue;
				case 1:
					((ActivityCenterComponent)(self)).RefreshActRedDots();
					num2 = ((ActivityCenterComponent)(self)).GetVtuberChallengeActId();
					if (num2 != 0)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					Evt_VtuberChallengeRedDotChanged evt_VtuberChallengeRedDotChanged = new Evt_VtuberChallengeRedDotChanged
					{
						ActId = num2
					};
					TraceRt.ViewEnter((0x3AC5038 ^ 215194663));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_VtuberChallengeRedDotChanged));
					TraceRt.ViewExit();
					break;
				}
				}
				break;
			}
			return num3;
		}

		private static void OnVtuberChallengeRedDotChanged(this ActivityCenterComponent self, int actId)
		{
			((ActivityCenterComponent)(self)).RefreshActRedDots();
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(self)).ClientScene();
			Evt_VtuberChallengeRedDotChanged evt_VtuberChallengeRedDotChanged = new Evt_VtuberChallengeRedDotChanged
			{
				ActId = actId
			};
			TraceRt.ViewEnter((302697011));
			((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_VtuberChallengeRedDotChanged));
			TraceRt.ViewExit();
		}

		private static void ScheduleVtuberChallengeRedDot(this ActivityCenterComponent self)
		{
			IReadOnlyList<CActivityInfo> readOnlyList5 = default;
			long num5 = default;
			ActivityData value = default;
			IReadOnlyList<CActivityInfo> readOnlyList3 = default;
			long num6 = default;
			IReadOnlyList<CActivityInfo> readOnlyList2 = default;
			CActConfig cActConfig = default;
			while (true)
			{
				switch (num)
				{
				default:
					readOnlyList5 = ((ActivityCenterComponent)(self)).GetVtuberChallengeBatchConfigs();
					num = ((!VtuberChallengeRedDot.HasBatchConfig((IReadOnlyList<CActivityInfo>)(readOnlyList5))) ? 0 : 1);
					break;
				case 0:
					ActivityCenterComponentSystem.StopVtuberChallengeRedDotTimer((ActivityCenterComponent)(self));
					return;
				case 1:
				{
					long num2 = TimeHelper.ServerNow();
					long num3 = 0;
					Dictionary<int, ActivityData>.Enumerator enumerator = self.ActivityMap.GetEnumerator();
					try
					{
						while (true)
						{
							IL_018b:
							num = 2;
							while (true)
							{
								IReadOnlyList<CActivityInfo> readOnlyList;
								long num4;
								switch (num)
								{
								case 6:
									if (num5 >= num3)
									{
										break;
									}
									goto IL_0197;
								default:
									value = enumerator.Current.Value;
									if (value.Type == (EActShowType)2)
									{
										num = 0;
										continue;
									}
									break;
								case 3:
									num5 = VtuberChallengeRedDot.GetNextChangeTimeMs((IReadOnlyList<CActivityInfo>)(readOnlyList3), (num6), (num2));
									if (num5 <= 0)
									{
										break;
									}
									if (num3 != 0L)
									{
										num = 6;
										continue;
									}
									goto IL_0197;
								case 4:
									readOnlyList = readOnlyList2;
									num4 = ((CActConfig)(cActConfig)).EndTime;
									goto IL_01be;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_008f;
								case 7:
								{
									IReadOnlyList<CActivityInfo> readOnlyList4 = readOnlyList5;
									CActConfig cfg = value.Cfg;
									if (cfg == null)
									{
										cActConfig = cfg;
										readOnlyList2 = readOnlyList4;
										num = 5;
									}
									else
									{
										cActConfig = cfg;
										readOnlyList2 = readOnlyList4;
										num = 4;
									}
									continue;
								}
								case 0:
									if (value.IsVisibleInCenter)
									{
										num = 7;
										continue;
									}
									break;
								case 5:
									{
										readOnlyList = readOnlyList2;
										num4 = 0;
										goto IL_01be;
									}
									IL_0197:
									num3 = num5;
									break;
									IL_01be:
									num6 = num4;
									readOnlyList3 = readOnlyList;
									num = 3;
									continue;
								}
								goto IL_018b;
								continue;
								end_IL_008f:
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
										goto __obf_state_5_2;
					__obf_state_5_2:
						ActivityCenterComponentSystem.StopVtuberChallengeRedDotTimer((ActivityCenterComponent)(self));
						if (num3 <= 0)
						{
							return;
						}
						goto __obf_state_5_0;
					__obf_state_5_default:
						if (num3 == self.VtuberRedDotTimerTargetMs)
						{
							return;
						}
						goto __obf_state_5_2;
					__obf_state_5_0:
						{
							ETCancellationToken eTCancellationToken = (self.VtuberRedDotTimerToken = new ETCancellationToken());
							self.VtuberRedDotTimerTargetMs = num3;
							((ETTask)(ActivityCenterComponentSystem.WaitVtuberChallengeRedDotAsync((ActivityCenterComponent)(self), (num3 - num2), (ETCancellationToken)(eTCancellationToken)))).Coroutine();
							return;
						}


				}
				}
			}
		}

		private static void StopVtuberChallengeRedDotTimer(this ActivityCenterComponent self)
		{
			int num = 3;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 2:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 0;
				case 1:
					self.VtuberRedDotTimerToken = null;
					self.VtuberRedDotTimerTargetMs = 0;
					return;
				}
				ETCancellationToken vtuberRedDotTimerToken = self.VtuberRedDotTimerToken;
				if (vtuberRedDotTimerToken == null)
				{
					eTCancellationToken = vtuberRedDotTimerToken;
					num = 0;
				}
				else
				{
					eTCancellationToken = vtuberRedDotTimerToken;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<WaitVtuberChallengeRedDotAsync>d__65))]
		private unsafe static ETTask WaitVtuberChallengeRedDotAsync(this ActivityCenterComponent self, long delayMs, ETCancellationToken token)
		{
			<WaitVtuberChallengeRedDotAsync>d__65 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.delayMs = delayMs;
			obj.token = token;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ActivityCenterComponentSystem.<WaitVtuberChallengeRedDotAsync>d__65*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static ActivityCenterComponent ActivityCenterComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<ActivityCenterComponent>();
		}

		public static void AssembleDomainComponents(this ActivityCenterComponent self)
		{
		}

		public static void DisassembleDomainComponents(this ActivityCenterComponent self)
		{
		}
	}
}
