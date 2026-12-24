namespace VGame.YIUI.ClaimReward
{
	[PanelEvent]
	public sealed class ClaimRewardPanel : ClaimRewardPanelBase, IYIUIOpen<ClaimRewardOpenArgs>, IYIUIOpen, IYIUIOpen<int>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnClaimClick>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ClaimRewardPanel <>4__this;

			public ClaimRewardItemData item;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ClaimRewardPanel claimRewardPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0247;
					}
					int num2 = 3;
					ActivityCenterComponent activityCenterComponent = default;
					ClaimRewardOpenArgs claimRewardOpenArgs = default;
					object obj2 = default;
					object obj3 = default;
					int num4 = default;
					while (true)
					{
						object obj;
						int num3;
						switch (num2)
						{
						case 5:
							activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							num2 = ((activityCenterComponent == null) ? 2 : 6);
							continue;
						case 9:
						{
							ClaimRewardOpenArgs args = claimRewardPanel.m_Args;
							if (args == null)
							{
								claimRewardOpenArgs = args;
								obj2 = "[ClaimReward] 领奖参数缺失，忽略点击 actId={0} taskId={1}";
								num2 = 12;
							}
							else
							{
								claimRewardOpenArgs = args;
								obj2 = "[ClaimReward] 领奖参数缺失，忽略点击 actId={0} taskId={1}";
								num2 = 7;
							}
							continue;
						}
						case 7:
							obj = obj2;
							num3 = claimRewardOpenArgs.ActId;
							goto IL_0236;
						case 0:
							Log.LogWarning((string)(obj3), (num4), (item.TaskId));
							goto end_IL_0037;
						case 1:
							if (claimRewardPanel.m_Args != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_020a;
						case 6:
							claimRewardPanel.m_Claiming = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 4:
							if (item.State == (EClaimRewardState)(1))
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						default:
							if (!claimRewardPanel.m_Claiming)
							{
								num2 = 11;
								continue;
							}
							goto end_IL_0037;
						case 10:
							if (item.TaskId <= 0)
							{
								goto IL_020a;
							}
							num2 = 5;
							continue;
						case 11:
							if (item == null)
							{
								goto end_IL_0037;
							}
							num2 = 4;
							continue;
						case 12:
							obj = obj2;
							num3 = 0;
							goto IL_0236;
						case 8:
							if (claimRewardPanel.m_Args.ActId > 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_020a;
						case 2:
							{
								Log.LogError((string)("[ClaimReward] ActivityCenterComponent 不存在"));
								goto end_IL_0037;
							}
							IL_020a:
							num2 = 9;
							continue;
							IL_0236:
							num4 = num3;
							obj3 = obj;
							num2 = 0;
							continue;
						}
						goto IL_0247;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0247:
					try
					{
						num2 = ((num == 0) ? 3 : 7);
						ETTask<bool> eTTask = default;
						ClaimRewardTabBar claimRewardTabBar = default;
						while (true)
						{
							switch (num2)
							{
							case 8:
								if (claimRewardPanel.m_RewardList == null)
								{
									break;
								}
								num2 = 6;
								continue;
							case 4:
								if (!((ETTask<bool>)(eTTask)).GetResult())
								{
									break;
								}
								num2 = 5;
								continue;
							case 5:
								if (!(UnityEngine.Object)(claimRewardPanel.OwnerGameObject) == (UnityEngine.Object)(null))
								{
									num2 = 8;
									continue;
								}
								break;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								((ClaimRewardTabBar)(claimRewardTabBar)).RefreshRedDots();
								break;
							default:
								eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(activityCenterComponent)).ClaimActTaskReward((claimRewardPanel.m_Args.ActId), (item.TaskId)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_029f;
							case 6:
							{
								item.State = (EClaimRewardState)2;
								((ClaimRewardRewardList)(claimRewardPanel.m_RewardList)).Refresh();
								ClaimRewardTabBar tabBar = claimRewardPanel.m_TabBar;
								if (tabBar == null)
								{
									claimRewardTabBar = tabBar;
									num2 = 0;
								}
								else
								{
									claimRewardTabBar = tabBar;
									num2 = 1;
								}
								continue;
							}
							case 0:
								break;
							case 3:
								{
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_029f;
								}
								IL_029f:
								num2 = 4;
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
								claimRewardPanel.m_Claiming = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					end_IL_002b:;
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ClaimRewardPanel <>4__this;

			public ClaimRewardOpenArgs args;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ClaimRewardPanel claimRewardPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					ETTask eTTask = default;
					ClaimRewardOpenArgs claimRewardOpenArgs = default;
					ClaimRewardPanel claimRewardPanel2 = default;
					int num4 = default;
					IReadOnlyList<ClaimRewardTabData> tabs = default;
					while (true)
					{
						ClaimRewardPanel claimRewardPanel3;
						ClaimRewardOpenArgs claimRewardOpenArgs2;
						int num3;
						switch (num2)
						{
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ab;
						case 8:
							((ClaimRewardRewardList)(claimRewardPanel.m_RewardList)).SetTab((ClaimRewardTabData)(null));
							goto IL_01e6;
						case 0:
							((ETTask)(((ClaimRewardPanel)(claimRewardPanel)).RefreshListNextFrame((claimRewardPanel.m_OpenVersion += 1)))).Coroutine();
							((ETTask)(((ClaimRewardBackground)(claimRewardPanel.m_Background)).ApplyAsync((string)(claimRewardPanel.m_Args.BackgroundPrefabPath)))).Coroutine();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01ab;
						case 10:
							((ClaimRewardPanel)(claimRewardPanel)).SelectTab((((ClaimRewardTabBar)(claimRewardPanel.m_TabBar)).SelectedIndex));
							goto IL_01e6;
						default:
							claimRewardPanel3 = claimRewardPanel;
							claimRewardOpenArgs2 = args;
							if (claimRewardOpenArgs2 == null)
							{
								claimRewardOpenArgs = claimRewardOpenArgs2;
								claimRewardPanel2 = claimRewardPanel3;
								num2 = 3;
								continue;
							}
							goto IL_031d;
						case 3:
							claimRewardPanel3 = claimRewardPanel2;
							claimRewardOpenArgs2 = new ClaimRewardOpenArgs();
							goto IL_031d;
						case 11:
						{
							int num5 = num4;
							((GameObject)(((UnityEngine.Component)(((ClaimRewardPanelBase)(claimRewardPanel)).u_ComPnl_LeftTapRectTransform)).gameObject)).SetActive((((num5 > ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
							claimRewardPanel.m_CurrentIndex = -1;
							((ClaimRewardTabBar)(claimRewardPanel.m_TabBar)).Build((IReadOnlyList<ClaimRewardTabData>)(tabs), (claimRewardPanel.m_Args.DefaultIndex));
							num2 = ((((ClaimRewardTabBar)(claimRewardPanel.m_TabBar)).SelectedIndex < ExprUtility.Multiply((-1691519837), (0))) ? 8 : 10);
							continue;
						}
						case 5:
							num3 = 0;
							goto IL_032d;
						case 1:
							num3 = tabs.Count;
							goto IL_032d;
						case 9:
							claimRewardPanel2.m_Args = claimRewardOpenArgs;
							((ClaimRewardPanel)(claimRewardPanel)).ApplyTitle((string)(claimRewardPanel.m_Args.TitleText));
							((ClaimRewardPanel)(claimRewardPanel)).ApplyCountdown((claimRewardPanel.m_Args.EndTimeMs));
							tabs = claimRewardPanel.m_Args.Tabs;
							num2 = ((tabs == null) ? 5 : 1);
							continue;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_032d:
							num4 = num3;
							num2 = 11;
							continue;
							IL_01e6:
							num2 = 0;
							continue;
							IL_01ab:
							num2 = 6;
							continue;
							IL_031d:
							claimRewardOpenArgs = claimRewardOpenArgs2;
							claimRewardPanel2 = claimRewardPanel3;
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
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int actId;

			public ClaimRewardPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ClaimRewardPanel claimRewardPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 13 : 15);
					YIUI_ClaimRewardComponent yIUI_ClaimRewardComponent2 = default;
					Scene scene = default;
					ActivityCenterComponent activityCenterComponent = default;
					ActivityData activityData = default;
					object obj5 = default;
					ClaimRewardOpenArgs claimRewardOpenArgs = default;
					object obj4 = default;
					ETTask<bool> eTTask = default;
					object obj3 = default;
					while (true)
					{
						object obj6;
						object obj;
						object obj2;
						switch (num2)
						{
						default:
						{
							YIUI_ClaimRewardComponent yIUI_ClaimRewardComponent = YIUI_ClaimRewardComponentSystem.GetClaimRewardComp();
							if (yIUI_ClaimRewardComponent == null)
							{
								yIUI_ClaimRewardComponent2 = yIUI_ClaimRewardComponent;
								num2 = 12;
							}
							else
							{
								yIUI_ClaimRewardComponent2 = yIUI_ClaimRewardComponent;
								num2 = 8;
							}
							continue;
						}
						case 4:
						{
							ActivityCenterComponent activityCenterComponent2 = ((Entity)(scene)).ActivityCenterComp();
							if (activityCenterComponent2 == null)
							{
								activityCenterComponent = activityCenterComponent2;
								num2 = 5;
							}
							else
							{
								activityCenterComponent = activityCenterComponent2;
								num2 = 10;
							}
							continue;
						}
						case 16:
							obj6 = ActivityClaimRewardHelper.BuildOpenArgs((ActivityData)(activityData), (string)(null), (Action<ClaimRewardTabData, ClaimRewardItemData>)(null));
							goto IL_02a6;
						case 9:
							Log.LogWarning((string)("[ClaimReward] 跳转未取到暂存参数且活动数据为空 actId={0}"), (actId));
							goto IL_022a;
						case 6:
							activityData = (ActivityData)obj5;
							if (activityData != null)
							{
								num2 = 16;
								continue;
							}
							obj6 = null;
							goto IL_02a6;
						case 3:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 0;
							}
							else
							{
								scene = clientScene;
								num2 = 4;
							}
							continue;
						}
						case 0:
							obj = null;
							goto IL_0298;
						case 10:
							obj = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((actId));
							goto IL_0298;
						case 8:
							obj2 = ((YIUI_ClaimRewardComponent)(yIUI_ClaimRewardComponent2)).TakeOpenArgs((actId));
							goto IL_0252;
						case 7:
							claimRewardOpenArgs = (ClaimRewardOpenArgs)obj4;
							if (claimRewardOpenArgs == null)
							{
								num2 = 3;
								continue;
							}
							goto IL_022a;
						case 14:
							eTTask = ((ETTask<bool>)(((ClaimRewardPanel)(claimRewardPanel)).OnOpen((ClaimRewardOpenArgs)(claimRewardOpenArgs)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0086;
						case 1:
							claimRewardOpenArgs = (ClaimRewardOpenArgs)obj3;
							if (claimRewardOpenArgs == null)
							{
								num2 = 9;
								continue;
							}
							goto IL_022a;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0086;
						case 12:
							obj2 = null;
							goto IL_0252;
						case 5:
							obj = null;
							goto IL_0298;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0086:
							num2 = 2;
							continue;
							IL_022a:
							num2 = 14;
							continue;
							IL_0252:
							obj4 = obj2;
							num2 = 7;
							continue;
							IL_0298:
							obj5 = obj;
							num2 = 6;
							continue;
							IL_02a6:
							obj3 = obj6;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ClaimRewardPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ClaimRewardPanel claimRewardPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((ClaimRewardPanel)(claimRewardPanel)).OnOpen((ClaimRewardOpenArgs)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00bb;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00bb:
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
		private struct <RefreshListNextFrame>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int version;

			public ClaimRewardPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ClaimRewardPanel claimRewardPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					ETTask eTTask = default;
					ClaimRewardRewardList claimRewardRewardList = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00e2;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e2;
						case 4:
							((ClaimRewardRewardList)(claimRewardRewardList)).Refresh();
							break;
						case 7:
						{
							ClaimRewardRewardList rewardList = claimRewardPanel.m_RewardList;
							if (rewardList == null)
							{
								claimRewardRewardList = rewardList;
								num2 = 1;
							}
							else
							{
								claimRewardRewardList = rewardList;
								num2 = 4;
							}
							continue;
						}
						case 6:
							((ETTask)(eTTask)).GetResult();
							if (version != claimRewardPanel.m_OpenVersion)
							{
								break;
							}
							num2 = 2;
							continue;
						case 2:
							if ((UnityEngine.Object)(claimRewardPanel.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 7;
							continue;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							break;
							IL_00e2:
							num2 = 6;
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

		private const string EndedText = "活动已结束";

		private const long DayMs = 86400000L;

		private const long HourMsValue = 3600000L;

		private const long MinuteMs = 60000L;

		private ClaimRewardOpenArgs m_Args;

		private ClaimRewardTabBar m_TabBar;

		private ClaimRewardRewardList m_RewardList;

		private ClaimRewardBackground m_Background;

		private int m_CurrentIndex = -1;

		private int m_CountdownGuid;

		private long m_EndTimeMs;

		private int m_OpenVersion;

		private bool m_Claiming;

		protected override void Initialize()
		{
			m_TabBar = new ClaimRewardTabBar(((ClaimRewardPanelBase)(this)).u_ComVGameToggleGruopVGameToggleGroup, OnTabSelected);
			m_RewardList = new ClaimRewardRewardList(((ClaimRewardPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, OnClaimClick, OnGoToClick);
			m_Background = new ClaimRewardBackground(((ClaimRewardPanelBase)(this)).u_ComBgCustomRectTransform, ((ClaimRewardPanelBase)(this)).u_ComBgRectTransform);
			((Panel_Back)(((ClaimRewardPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnClickBack)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(ClaimRewardOpenArgs args)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		public unsafe ETTask<bool> OnOpen(int actId)
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.actId = actId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnDisable()
		{
			((ClaimRewardPanel)(this)).StopCountdown();
		}

		protected unsafe override void OnEnable()
		{
						goto __obf_state_835_default;
			__obf_state_835_default:
				if (m_Args != null)
				{
					goto __obf_state_835_2;
				}
				return;
			__obf_state_835_1:
				if (m_CountdownGuid == 0)
				{
					goto __obf_state_835_3;
				}
				return;
			__obf_state_835_3:
				((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref m_CountdownGuid, (1124146265), (-690150853), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(OnCountdownTick)), (((byte)(1))) != 0);
				return;
			__obf_state_835_2:
				if (m_EndTimeMs > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_835_1;
				}
				return;


		}

		protected override void OnDestroy()
		{
			int num = 2;
			ClaimRewardBackground claimRewardBackground = default;
			ClaimRewardTabBar claimRewardTabBar = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((ClaimRewardBackground)(claimRewardBackground)).Release();
					goto case 4;
				case 4:
					num = 3;
					break;
				case 0:
					num = 1;
					break;
				default:
				{
					((ClaimRewardPanel)(this)).StopCountdown();
					ClaimRewardBackground background = m_Background;
					if (background == null)
					{
						claimRewardBackground = background;
						num = 4;
					}
					else
					{
						claimRewardBackground = background;
						num = 5;
					}
					break;
				}
				case 3:
				{
					m_Background = null;
					ClaimRewardTabBar tabBar = m_TabBar;
					if (tabBar == null)
					{
						claimRewardTabBar = tabBar;
						num = 0;
					}
					else
					{
						claimRewardTabBar = tabBar;
						num = 6;
					}
					break;
				}
				case 6:
					((ClaimRewardTabBar)(claimRewardTabBar)).Clear();
					goto case 0;
				case 1:
					m_TabBar = null;
					m_RewardList = null;
					m_Args = null;
					return;
				}
			}
		}

		public void RefreshCurrentTab()
		{
			int num = 0;
			ClaimRewardRewardList claimRewardRewardList = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((ClaimRewardRewardList)(claimRewardRewardList)).Refresh();
					return;
				}
				ClaimRewardRewardList rewardList = m_RewardList;
				if (rewardList == null)
				{
					claimRewardRewardList = rewardList;
					num = 2;
				}
				else
				{
					claimRewardRewardList = rewardList;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshListNextFrame>d__21))]
		private unsafe ETTask RefreshListNextFrame(int version)
		{
			<RefreshListNextFrame>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnTabSelected(int index)
		{
			((ClaimRewardPanel)(this)).SelectTab((index));
		}

		private void SelectTab(int index)
		{
			int num = 7;
			ClaimRewardOpenArgs claimRewardOpenArgs = default;
			IReadOnlyList<ClaimRewardTabData> readOnlyList = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = claimRewardOpenArgs.Tabs;
					goto IL_00ce;
				case 4:
					if (index >= 0)
					{
						num = 0;
						continue;
					}
					goto IL_008e;
				case 6:
					m_CurrentIndex = -1;
					((ClaimRewardRewardList)(m_RewardList)).SetTab((ClaimRewardTabData)(null));
					return;
				case 5:
					obj2 = null;
					goto IL_00ce;
				case 3:
					readOnlyList = (IReadOnlyList<ClaimRewardTabData>)obj;
					if (readOnlyList != null)
					{
						num = 4;
						continue;
					}
					goto IL_008e;
				case 0:
					if (index < readOnlyList.Count)
					{
						num = 1;
						continue;
					}
					goto IL_008e;
				case 1:
					{
						m_CurrentIndex = index;
						((ClaimRewardRewardList)(m_RewardList)).SetTab((ClaimRewardTabData)(readOnlyList[index]));
						return;
					}
					IL_00ce:
					obj = obj2;
					num = 3;
					continue;
					IL_008e:
					num = 6;
					continue;
				}
				ClaimRewardOpenArgs args = m_Args;
				if (args == null)
				{
					claimRewardOpenArgs = args;
					num = 5;
				}
				else
				{
					claimRewardOpenArgs = args;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnClaimClick>d__24))]
		private unsafe ETTask OnClaimClick(ClaimRewardItemData item)
		{
			<OnClaimClick>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.item = item;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnGoToClick(ClaimRewardItemData item)
		{
			int num = 1;
			Action<ClaimRewardTabData, ClaimRewardItemData> action = default;
			ClaimRewardTabData claimRewardTabData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 3:
				{
					Action<ClaimRewardTabData, ClaimRewardItemData> onGoTo = m_Args.OnGoTo;
					if (onGoTo == null)
					{
						action = onGoTo;
						num = 0;
					}
					else
					{
						action = onGoTo;
						num = 2;
					}
					break;
				}
				default:
					claimRewardTabData = ((ClaimRewardPanel)(this)).GetCurrentTab();
					if (claimRewardTabData != null && item != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					action(claimRewardTabData, item);
					return;
				}
			}
		}

		private ClaimRewardTabData GetCurrentTab()
		{
			int num = 5;
			IReadOnlyList<ClaimRewardTabData> readOnlyList = default;
			object obj2 = default;
			ClaimRewardOpenArgs claimRewardOpenArgs = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					readOnlyList = (IReadOnlyList<ClaimRewardTabData>)obj2;
					if (readOnlyList != null)
					{
						num = 2;
						continue;
					}
					goto IL_003e;
				case 4:
					obj = null;
					goto IL_00b1;
				case 1:
					obj = claimRewardOpenArgs.Tabs;
					goto IL_00b1;
				case 0:
					if (m_CurrentIndex < readOnlyList.Count)
					{
						num = 6;
						continue;
					}
					goto IL_003e;
				case 2:
					if (m_CurrentIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					goto IL_003e;
				case 6:
					{
						return readOnlyList[m_CurrentIndex];
					}
					IL_00b1:
					obj2 = obj;
					num = 3;
					continue;
					IL_003e:
					return null;
				}
				ClaimRewardOpenArgs args = m_Args;
				if (args == null)
				{
					claimRewardOpenArgs = args;
					num = 4;
				}
				else
				{
					claimRewardOpenArgs = args;
					num = 1;
				}
			}
		}

		private void ApplyTitle(string title)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(title))
					{
						break;
					}
					return;
				case 0:
					((TMP_Text)(((ClaimRewardPanelBase)(this)).u_ComTxt_MainTitleTextMeshProUGUI)).text = (string)(title);
					return;
				}
				num = 0;
			}
		}

		private unsafe void ApplyCountdown(long endTimeMs)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					((ClaimRewardPanel)(this)).StopCountdown();
					m_EndTimeMs = endTimeMs;
					bool flag = endTimeMs > ExprUtility.Multiply((-1691519837), (0));
					((GameObject)(((UnityEngine.Component)(((ClaimRewardPanelBase)(this)).u_ComNode_TimeRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((ClaimRewardPanel)(this)).RefreshTimeText();
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref m_CountdownGuid, (1124146265), (-690150853), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(OnCountdownTick)), (((byte)(1))) != 0);
					return;
				}
				num = 1;
			}
		}

		private unsafe void StopCountdown()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_CountdownGuid == 0)
					{
						return;
					}
					break;
				case 1:
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove(ref m_CountdownGuid);
					return;
				}
				num = 1;
			}
		}

		private void OnCountdownTick(double residueTime, double elapseTime, double totalTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ClaimRewardPanel)(this)).RefreshTimeText() <= 0)
					{
						break;
					}
					return;
				case 1:
					((ClaimRewardPanel)(this)).StopCountdown();
					return;
				}
				num = 1;
			}
		}

		private long RefreshTimeText()
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI3 = default;
			long num2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ClaimRewardPanel.FormatRemain((num2));
					goto IL_007c;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "活动已结束";
					goto IL_007c;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return num2;
					}
					IL_007c:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					continue;
				}
				num2 = m_EndTimeMs - TimeHelper.ServerNow();
				TextMeshProUGUI textMeshProUGUI4 = ((ClaimRewardPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI;
				if (num2 <= 0)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 3;
				}
			}
		}

		private static string FormatRemain(long remainMs)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((remainMs >= 86400000) ? 5 : 0);
					break;
				case 3:
					num = ((remainMs >= ExprUtility.Xor((1566064387), (1566102883))) ? 2 : 1);
					break;
				case 4:
					return ZString.Format((string)("0天{0}小时"), (remainMs / 3600000));
				case 2:
					return ZString.Format((string)("0小时{0}分钟"), (remainMs / ExprUtility.Xor((1566064387), (1566102883))));
				case 5:
					return ZString.Format((string)("{0}天{1}小时"), (ExprUtility.Divide((remainMs), (86400000))), (remainMs % (86400000) / 3600000));
				case 0:
					num = ((remainMs < 3600000) ? 3 : 4);
					break;
				case 1:
					return ZString.Format((string)("0分钟{0}秒"), (remainMs / (1000)));
				}
			}
		}

		private void OnClickBack()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}
	}
}
