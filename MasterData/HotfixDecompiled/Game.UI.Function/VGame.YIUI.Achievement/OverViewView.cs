namespace VGame.YIUI.Achievement
{
	public sealed class OverViewView : OverViewViewBase, IYIUIOpen<List<OverViewItemData>, int, int, int, Action<int>>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClaimRewardAsync>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OverViewView <>4__this;

			private int <claimId>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OverViewView overViewView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 16 : 12);
					Action<int> action = default;
					OverViewView overViewView3 = default;
					NetworkResult<ZoneAchievementRewardResp> networkResult = default;
					OverViewView overViewView5 = default;
					int progressOver = default;
					ETTask eTTask = default;
					ETTask<NetworkResult<ZoneAchievementRewardResp>> eTTask2 = default;
					ZoneAchievementRewardResp zoneAchievementRewardResp = default;
					AwardNotify awardNotify = default;
					object obj = default;
					while (true)
					{
						object obj2;
						OverViewView overViewView4;
						OverViewView overViewView2;
						int num3;
						switch (num2)
						{
						case 1:
							obj2 = null;
							goto IL_05ce;
						case 21:
							action(overViewView.progressOver);
							goto case 9;
						case 18:
							overViewView4 = overViewView3;
							if (((ZoneAchievementRewardResp)(((NetworkResult<ZoneAchievementRewardResp>*)((nint)(&networkResult)))->Data)).Id == 0)
							{
								goto IL_05ea;
							}
							overViewView3 = overViewView4;
							num2 = 8;
							break;
						case 10:
						{
							overViewView5.progressOver = progressOver;
							Action<int> action2 = overViewView.action;
							if (action2 == null)
							{
								action = action2;
								num2 = 9;
							}
							else
							{
								action = action2;
								num2 = 21;
							}
							break;
						}
						case 15:
						{
							int num4 = 0;
							int num5 = 0;
							TraceRt.ViewEnter((86169523));
							UIHelper.ShowTips((string)("成就进度领取失败"), (TipsMode)(num4), (num5));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 17 : 22);
							break;
						case 2:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							RedDotHelper.SetCount((ERedDot)(3), (1));
							goto end_IL_0037;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0358;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 11:
						{
							ZoneAchievementRewardResp zoneAchievementRewardResp2 = ((NetworkResult<ZoneAchievementRewardResp>*)((nint)(&networkResult)))->Data;
							if (zoneAchievementRewardResp2 == null)
							{
								zoneAchievementRewardResp = zoneAchievementRewardResp2;
								num2 = 1;
							}
							else
							{
								zoneAchievementRewardResp = zoneAchievementRewardResp2;
								num2 = 5;
							}
							break;
						}
						case 16:
							eTTask2 = (ETTask<NetworkResult<ZoneAchievementRewardResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0188;
						case 22:
							if (((UIDataValueBase<bool>)(((OverViewViewBase)(overViewView)).u_DataShowRewardBtn)).GetValue())
							{
								num2 = 19;
								break;
							}
							goto end_IL_0037;
						case 24:
							RedDotHelper.SetCount((ERedDot)(3), (ExprUtility.Multiply((-1691519837), (0))));
							goto end_IL_0037;
						case 23:
							eTTask = ((ETTask)(((OverViewView)(overViewView)).ShowProgressOver((overViewView.progressOver), (overViewView.overViewItemDatas[ExprUtility.Multiply((-1691519837), (0))].CurrentValue)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_0358;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneAchievementRewardResp>>)(eTTask2)).GetResult();
							num2 = ((!((NetworkResult<ZoneAchievementRewardResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 15 : 11);
							break;
						case 19:
						{
							List<CAchievementProgress> list = ((TbAchievementProgress)(((Tables)(CfgManager.tables)).TbAchievementProgress)).DataList;
							<claimId>5__2 = ((OverViewView)(overViewView)).GetSmallestGreaterThan((List<CAchievementProgress>)(list), (overViewView.progressOver));
							ZoneAchievementRewardReq zoneAchievementRewardReq = new ZoneAchievementRewardReq();
							((ZoneAchievementRewardReq)(zoneAchievementRewardReq)).Id = (<claimId>5__2);
							((ZoneAchievementRewardReq)(zoneAchievementRewardReq)).Type = (2);
							ZoneAchievementRewardReq zoneAchievementRewardReq2 = zoneAchievementRewardReq;
							eTTask2 = ((ETTask<NetworkResult<ZoneAchievementRewardResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneAchievementRewardResp>(((uint)(51412995)), (IMsg)(zoneAchievementRewardReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAchievementRewardResp>>)(eTTask2)).IsCompleted)
							{
								num2 = 13;
								break;
							}
							goto IL_0188;
						}
						case 3:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowAwardNotifyUI evt_ShowAwardNotifyUI = new Evt_ShowAwardNotifyUI
							{
								AwardItems = ((AwardNotify)(awardNotify)).AwardItem
							};
							TraceRt.ViewEnter((18492083));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowAwardNotifyUI));
							TraceRt.ViewExit();
							goto IL_01f7;
						}
						case 9:
							num2 = 23;
							break;
						case 25:
							overViewView2 = overViewView3;
							num3 = <claimId>5__2;
							goto IL_0606;
						case 14:
							((ETTask)(eTTask)).GetResult();
							num2 = (((UIDataValueBase<bool>)(((OverViewViewBase)(overViewView)).u_DataShowRewardBtn)).GetValue() ? 7 : 24);
							break;
						case 5:
							obj2 = ((ZoneAchievementRewardResp)(zoneAchievementRewardResp)).AwardNofity;
							goto IL_05ce;
						case 20:
							overViewView4 = overViewView;
							if (((NetworkResult<ZoneAchievementRewardResp>*)((nint)(&networkResult)))->Data != null)
							{
								overViewView3 = overViewView4;
								num2 = 18;
								break;
							}
							goto IL_05ea;
						case 4:
							awardNotify = (AwardNotify)obj;
							if (awardNotify != null)
							{
								num2 = 6;
								break;
							}
							goto IL_01f7;
						case 6:
							if (((RepeatedField<ItemMsg>)(((AwardNotify)(awardNotify)).AwardItem)).Count > 0)
							{
								num2 = 3;
								break;
							}
							goto IL_01f7;
						case 8:
							{
								overViewView2 = overViewView3;
								num3 = ((ZoneAchievementRewardResp)(((NetworkResult<ZoneAchievementRewardResp>*)((nint)(&networkResult)))->Data)).Id;
								goto IL_0606;
							}
							IL_0358:
							num2 = 14;
							break;
							IL_05ce:
							obj = obj2;
							num2 = 4;
							break;
							IL_0606:
							progressOver = num3;
							overViewView5 = overViewView2;
							num2 = 10;
							break;
							IL_01f7:
							num2 = 20;
							break;
							IL_0188:
							num2 = 0;
							break;
							IL_05ea:
							overViewView3 = overViewView4;
							num2 = 25;
							break;
						}
						continue;
						end_IL_0037:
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
		private struct <OnCloseTween>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OverViewView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OverViewView overViewView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<_taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 3 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((OverViewView)(overViewView)).PlayListHideAnimAsync());
								list.Add(((UIBase)(overViewView)).PlayByCustomAnimEvent((string)("ClickHide")));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0107;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0107;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0107:
								num2 = 0;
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
							case 0:
								((IDisposable)<_taskList>5__2/*cast due to constrained. prefix*/).Dispose();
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
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<_taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<_taskList>5__2 = default;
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
		private struct <OnOpen>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0073;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0073;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0073:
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
		private struct <OnOpen>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public OverViewView <>4__this;

			public List<OverViewItemData> _overViewItemDatas;

			public int cur;

			public int target;

			public int progressOver;

			public Action<int> action;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OverViewView overViewView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							overViewView.progressOver = progressOver;
							overViewView.action = action;
							num2 = ((!((UIDataValueBase<bool>)(((OverViewViewBase)(overViewView)).u_DataShowRewardBtn)).GetValue()) ? 4 : 5);
							continue;
						case 5:
							RedDotHelper.SetCount((ERedDot)(3), (1));
							goto IL_01cb;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((OverViewView)(overViewView)).InitializeData((List<OverViewItemData>)(_overViewItemDatas), (cur), (target));
							eTTask = ((ETTask)(((OverViewView)(overViewView)).ShowProgressOver((progressOver), (cur)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ad;
						case 4:
							RedDotHelper.SetCount((ERedDot)(3), (0));
							goto IL_01cb;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ad;
						case 0:
							{
								((ETTask)(((OverViewView)(overViewView)).PlayShowWithListAsync())).Coroutine();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00ad:
							num2 = 2;
							continue;
							IL_01cb:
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
		private struct <OnOpenTween>d__29 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0094;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0094;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0094:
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
		private struct <PlayShowWithListAsync>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OverViewView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OverViewView overViewView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0050;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((UIBase)(overViewView)).PlayByCustomAnimEvent((string)("ClickShow")))).Coroutine();
								((ETTask)(((UIBase)(overViewView)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(2), (0)))).Coroutine();
								((OverViewView)(overViewView)).PlayListShowAnim();
								break;
							}
							IL_0050:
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
		private struct <ShowProgressOver>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OverViewView <>4__this;

			public int progressOver;

			public int cur;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OverViewView overViewView = <>4__this;
				try
				{
					int num3 = default;
					int num4 = default;
					int num2;
					if (num != 0)
					{
						num2 = 2;
						List<CAchievementProgress> list = default;
						CAchievementProgress current = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num3 = 0;
								if (list != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0453;
							default:
								list = ((TbAchievementProgress)(((Tables)(CfgManager.tables)).TbAchievementProgress)).DataList;
								num4 = ((OverViewView)(overViewView)).GetSmallestGreaterThan((List<CAchievementProgress>)(list), (progressOver));
								if (num4 == -1)
								{
									num2 = 1;
									continue;
								}
								num2 = 1;
								break;
							case 0:
								{
									List<CAchievementProgress>.Enumerator enumerator = list.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0123:
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												case 2:
													num3 = ((CAchievementProgress)(current)).Progress;
													break;
												default:
													current = enumerator.Current;
													if (((CAchievementProgress)(current)).Progress > num3)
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
													goto end_IL_00d1;
												}
												goto IL_0123;
												continue;
												end_IL_00d1:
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
											default:
												if (num < ExprUtility.Multiply((-1691519837), (0)))
												{
													goto IL_0178;
												}
												break;
											case 0:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_0178:
											num2 = 0;
										}
									}
									goto IL_0453;
								}
								IL_0453:
								num2 = 11;
								break;
							}
							break;
						}
					}
					else
					{
						num2 = 13;
					}
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					PooledUIElementCollection<Item_GoodsNew> pooledUIElementCollection = default;
					Btn_Common_Big btn_Common_Big2 = default;
					bool flag = default;
					Btn_Common_Big btn_Common_Big7 = default;
					object obj = default;
					Btn_Common_Big btn_Common_Big5 = default;
					Btn_Common_Big btn_Common_Big6 = default;
					int num6 = default;
					while (true)
					{
						Btn_Common_Big btn_Common_Big3;
						string text;
						Btn_Common_Big btn_Common_Big4;
						int num5;
						switch (num2)
						{
						case 7:
							((UnityEngine.UI.Slider)(((OverViewViewBase)(overViewView)).u_ComSliderItem2Slider)).value = (1908845755);
							((UIDataValueBase<int>)(((OverViewViewBase)(overViewView)).u_DataRewardNeed)).SetValue((num3), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((UIDataValueBase<int>)(((OverViewViewBase)(overViewView)).u_DataRewardCurrent)).SetValue((num3), (((byte)(0))) != 0, (((byte)(1))) != 0);
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							if (((OverViewViewBase)(overViewView)).u_UIBtn_Common_Big != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_02b3;
						case 15:
							((PooledUIElementCollection<Item_GoodsNew>)(pooledUIElementCollection)).Clear();
							goto case 2;
						case 18:
							btn_Common_Big3 = btn_Common_Big2;
							text = "领取奖励";
							goto IL_0646;
						case 8:
							Log.LogError((string)("[成就] 成就进度奖励表缺少配置，已跳过，Progress={0}"), (num4));
							break;
						case 6:
							flag = ((cur < ((CAchievementProgress)(overViewView.cfg)).Progress) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							if (((OverViewViewBase)(overViewView)).u_UIBtn_Common_Big != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0330;
						case 21:
						{
							((Btn_Common_Big)(btn_Common_Big7)).SetBtnName((string)(obj));
							Btn_Common_Big btn_Common_Big8 = ((OverViewViewBase)(overViewView)).u_UIBtn_Common_Big;
							if (!flag)
							{
								btn_Common_Big5 = btn_Common_Big8;
								num2 = 10;
							}
							else
							{
								btn_Common_Big5 = btn_Common_Big8;
								num2 = 19;
							}
							continue;
						}
						default:
						{
							PooledUIElementCollection<Item_GoodsNew> rewardsList = overViewView.rewardsList;
							if (rewardsList == null)
							{
								pooledUIElementCollection = rewardsList;
								num2 = 2;
							}
							else
							{
								pooledUIElementCollection = rewardsList;
								num2 = 15;
							}
							continue;
						}
						case 10:
							btn_Common_Big4 = btn_Common_Big5;
							num5 = 2;
							goto IL_0672;
						case 9:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<cfg.Achievement.Reward>)(((CAchievementProgress)(overViewView.cfg)).RewardList), (PooledUIElementCollection<Item_GoodsNew>)(overViewView.rewardsList), (Action<cfg.Achievement.Reward, Item_GoodsNew, int>)(new Action<global::cfg.Achievement.Reward, Item_GoodsNew, int>(overViewView.SetDataAction)), (RectTransform)(((OverViewViewBase)(overViewView)).u_ComNode_LayoutRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0602;
						case 3:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							num2 = 6;
							continue;
						case 2:
							num2 = 5;
							continue;
						case 16:
							((Btn_Common_Big)(btn_Common_Big6)).SetBtnState((Btn_Common_Big.EBtn_Cultivation_BigState)(num6));
							((Btn_Common_Big)(((OverViewViewBase)(overViewView)).u_UIBtn_Common_Big)).SetBtnInteractable(((flag ? ((byte)1) : ((byte)0))) != 0);
							goto IL_0330;
						case 12:
							((GameObject)(((OverViewViewBase)(overViewView)).u_UIBtn_Common_Big.OwnerGameObject)).SetActive((((byte)(0))) != 0);
							goto IL_02b3;
						case 20:
							((UIDataValueBase<bool>)(((OverViewViewBase)(overViewView)).u_DataShowRewardBtn)).SetValue((((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
							{
								break;
							}
							num2 = 7;
							continue;
						case 19:
							btn_Common_Big4 = btn_Common_Big5;
							num5 = 0;
							goto IL_0672;
						case 13:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0602;
						case 14:
							btn_Common_Big3 = btn_Common_Big2;
							text = "未达成";
							goto IL_0646;
						case 1:
							overViewView.cfg = ((TbAchievementProgress)(((Tables)(CfgManager.tables)).TbAchievementProgress)).GetOrDefault((num4));
							num2 = ((overViewView.cfg == null) ? 8 : 9);
							continue;
						case 0:
						{
							((GameObject)(((OverViewViewBase)(overViewView)).u_UIBtn_Common_Big.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							Btn_Common_Big btn_Common_Big = ((OverViewViewBase)(overViewView)).u_UIBtn_Common_Big;
							if (!flag)
							{
								btn_Common_Big2 = btn_Common_Big;
								num2 = 14;
							}
							else
							{
								btn_Common_Big2 = btn_Common_Big;
								num2 = 18;
							}
							continue;
						}
						case 17:
							{
								((UIDataValueBase<bool>)(((OverViewViewBase)(overViewView)).u_DataShowRewardBtn)).SetValue(((flag ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
								((UnityEngine.UI.Slider)(((OverViewViewBase)(overViewView)).u_ComSliderItem2Slider)).value = (Mathf.Clamp01(((float)cur / (float)((CAchievementProgress)(overViewView.cfg)).Progress)));
								((UIDataValueBase<int>)(((OverViewViewBase)(overViewView)).u_DataRewardNeed)).SetValue((((CAchievementProgress)(overViewView.cfg)).Progress), (((byte)(0))) != 0, (((byte)(1))) != 0);
								((UIDataValueBase<int>)(((OverViewViewBase)(overViewView)).u_DataRewardCurrent)).SetValue((Math.Min(cur, ((CAchievementProgress)(overViewView.cfg)).Progress)), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								break;
							}
							IL_0330:
							num2 = 17;
							continue;
							IL_0646:
							obj = text;
							btn_Common_Big7 = btn_Common_Big3;
							num2 = 21;
							continue;
							IL_0602:
							num2 = 3;
							continue;
							IL_0672:
							num6 = num5;
							btn_Common_Big6 = btn_Common_Big4;
							num2 = 16;
							continue;
							IL_02b3:
							num2 = 20;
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

		private const string AnimEventClickShow = "ClickShow";

		private const string AnimEventClickHide = "ClickHide";

		private int progressOver;

		private Action<int> action;

		private YIUILoopScroll<OverViewItemData, Item_AchieveProgress> _loopScroll;

		private List<OverViewItemData> overViewItemDatas;

		private CAchievementProgress cfg;

		private PooledUIElementCollection<Item_GoodsNew> rewardsList;

		protected override void Initialize()
		{
			int num = 3;
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect2 = default;
			object obj2 = default;
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = null;
					goto IL_015a;
				case 7:
					loopVerticalScrollRect2 = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)obj2;
					num = ((!(UnityEngine.Object)(loopVerticalScrollRect2) == (UnityEngine.Object)(null)) ? 2 : 6);
					continue;
				case 1:
					obj = ((UnityEngine.Component)(loopVerticalScrollRect)).GetComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>();
					goto IL_015a;
				case 6:
					Log.Error((string)("[成就] OverViewView 缺少 LoopVerticalScrollRect 组件绑定，请检查 u_ComLoopScrollVerticalLoopVerticalScrollRect"));
					return;
				case 5:
					((Btn_Common_Big)(((OverViewViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)("领取奖励"));
					((Btn_Common_Big)(((OverViewViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnEventOnRewardAction)));
					return;
				case 2:
					_loopScroll = new YIUILoopScroll<OverViewItemData, Item_AchieveProgress>(loopVerticalScrollRect2, ItemRenderer);
					num = ((((OverViewViewBase)(this)).u_UIBtn_Common_Big != null) ? 5 : 0);
					continue;
				case 0:
					{
						Log.Error((string)("[成就] OverViewView 绑定 u_UIBtn_Common_Big 失败：请对 OverViewView.prefab 重跑自动检查所有+生成，修复 Btn_Common_Big 子表引用"));
						return;
					}
					IL_015a:
					obj2 = obj;
					num = 7;
					continue;
				}
				rewardsList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_GoodsNew>((UIBase)(this));
				UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect3 = ((OverViewViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect;
				if ((object)loopVerticalScrollRect3 == null)
				{
					loopVerticalScrollRect = loopVerticalScrollRect3;
					num = 4;
				}
				else
				{
					loopVerticalScrollRect = loopVerticalScrollRect3;
					num = 1;
				}
			}
		}

		private void InitializeData(List<OverViewItemData> _overViewItemDatas, int cur, int target)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((YIUILoopScroll<OverViewItemData, Item_AchieveProgress>)(_loopScroll)).SetDataRefresh((IList<OverViewItemData>)(overViewItemDatas));
					goto IL_0039;
				case 1:
					((YIUILoopScroll<OverViewItemData, Item_AchieveProgress>)(_loopScroll)).SetDataRefresh((IList<OverViewItemData>)(overViewItemDatas.GetRange(ExprUtility.Xor((-2097817526), (-2097817525)), overViewItemDatas.Count - ExprUtility.Xor((-2097817526), (-2097817525)))));
					goto IL_0039;
				case 2:
					{
						((OverViewView)(this)).SetVisibleItemRootsActive((((byte)(0))) != 0);
						return;
					}
					IL_0039:
					num = 2;
					continue;
				}
				overViewItemDatas = _overViewItemDatas;
				((UIDataValueBase<int>)(((OverViewViewBase)(this)).u_DataNeedNum)).SetValue((target), (((byte)(0))) != 0, (((byte)(1))) != 0);
				((UIDataValueBase<int>)(((OverViewViewBase)(this)).u_DataCurrentNum)).SetValue((cur), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
				((OverViewView)(this)).ApplyHeaderProgress((cur), (target));
				num = ((overViewItemDatas.Count <= (1)) ? 3 : 1);
			}
		}

		public void RefreshOpened(List<OverViewItemData> data, int cur, int target, int claimedProgress)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((YIUILoopScroll<OverViewItemData, Item_AchieveProgress>)(_loopScroll)).SetDataRefresh((IList<OverViewItemData>)(overViewItemDatas));
					goto IL_0025;
				case 1:
					overViewItemDatas = data;
					((UIDataValueBase<int>)(((OverViewViewBase)(this)).u_DataNeedNum)).SetValue((target), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					((UIDataValueBase<int>)(((OverViewViewBase)(this)).u_DataCurrentNum)).SetValue((cur), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((OverViewView)(this)).ApplyHeaderProgress((cur), (target));
					num = ((overViewItemDatas.Count > ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 0);
					break;
				default:
					if (_loopScroll != null && data != null)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					((YIUILoopScroll<OverViewItemData, Item_AchieveProgress>)(_loopScroll)).SetDataRefresh((IList<OverViewItemData>)(overViewItemDatas.GetRange(ExprUtility.Xor((-2097817526), (-2097817525)), ExprUtility.Subtract((overViewItemDatas.Count), (ExprUtility.Xor((-2097817526), (-2097817525)))))));
					goto IL_0025;
				case 3:
					{
						progressOver = claimedProgress;
						((ETTask)(((OverViewView)(this)).ShowProgressOver((claimedProgress), (cur)))).Coroutine();
						return;
					}
					IL_0025:
					num = 3;
					break;
				}
			}
		}

		private void PlayListShowAnim()
		{
			int num = 0;
			YIUILoopScroll<OverViewItemData, Item_AchieveProgress> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((ETTask)(((YIUILoopScroll<OverViewItemData, Item_AchieveProgress>)(yIUILoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
					return;
				}
				((OverViewView)(this)).SetVisibleItemRootsActive((((byte)(1))) != 0);
				YIUILoopScroll<OverViewItemData, Item_AchieveProgress> loopScroll = _loopScroll;
				if (loopScroll == null)
				{
					yIUILoopScroll = loopScroll;
					num = 2;
				}
				else
				{
					yIUILoopScroll = loopScroll;
					num = 1;
				}
			}
		}

		private ETTask PlayListHideAnimAsync()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((YIUILoopScroll<OverViewItemData, Item_AchieveProgress>)(_loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (((byte)(0))) != 0);
				case 0:
					return ETTask.CompletedTask;
				}
				num = ((_loopScroll != null) ? 1 : 0);
			}
		}

		private void SetVisibleItemRootsActive(bool active)
		{
			int num = 2;
			Item_AchieveProgress item_AchieveProgress2 = default;
			int num2 = default;
			GameObject gameObject = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					obj = item_AchieveProgress2.OwnerGameObject;
					break;
				case 6:
				{
					Item_AchieveProgress item_AchieveProgress = ((YIUILoopScroll<OverViewItemData, Item_AchieveProgress>)(_loopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (item_AchieveProgress == null)
					{
						item_AchieveProgress2 = item_AchieveProgress;
						num = 5;
					}
					else
					{
						item_AchieveProgress2 = item_AchieveProgress;
						num = 7;
					}
					continue;
				}
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00e1;
				case 8:
					gameObject = (GameObject)obj2;
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_00bc;
				case 1:
					num2 = ((YIUILoopScroll<OverViewItemData, Item_AchieveProgress>)(_loopScroll)).ItemStart;
					goto IL_00e1;
				case 3:
					((GameObject)(gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00bc;
				default:
					if (_loopScroll != null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					if (num2 < ((YIUILoopScroll<OverViewItemData, Item_AchieveProgress>)(_loopScroll)).ItemEnd)
					{
						num = 6;
						continue;
					}
					return;
				case 5:
					{
						obj = null;
						break;
					}
					IL_00e1:
					num = 0;
					continue;
					IL_00bc:
					num = 4;
					continue;
				}
				obj2 = obj;
				num = 8;
			}
		}

		private void ApplyHeaderProgress(int cur, int target)
		{
			int num = 3;
			UnityEngine.UI.Slider slider3 = default;
			UnityEngine.UI.Slider slider = default;
			float num2 = default;
			while (true)
			{
				UnityEngine.UI.Slider slider2;
				float num3;
				switch (num)
				{
				case 0:
					slider2 = slider3;
					num3 = 1913848805;
					goto IL_00b2;
				case 2:
				{
					UnityEngine.UI.Slider slider4 = ((OverViewViewBase)(this)).u_ComSliderItemSlider;
					if (target <= ExprUtility.Multiply((-1691519837), (0)))
					{
						slider3 = slider4;
						num = 0;
					}
					else
					{
						slider3 = slider4;
						num = 4;
					}
					break;
				}
				case 4:
					slider2 = slider3;
					num3 = Mathf.Clamp01((ExprUtility.Divide((cur), (target))));
					goto IL_00b2;
				default:
					if ((UnityEngine.Object)(((OverViewViewBase)(this)).u_ComSliderItemSlider) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 1:
					{
						((UnityEngine.UI.Slider)(slider)).value = (num2);
						return;
					}
					IL_00b2:
					num2 = num3;
					slider = slider2;
					num = 1;
					break;
				}
			}
		}

		public void OnCurrentNumChanged(int newNum, int oldNum)
		{
			((UIDataValueBase<int>)(((OverViewViewBase)(this)).u_DataCurrentNum)).GetValue();
			((UIDataValueBase<int>)(((OverViewViewBase)(this)).u_DataNeedNum)).GetValue();
		}

		private void ItemRenderer(int index, OverViewItemData data, Item_AchieveProgress item, bool select)
		{
			((Item_AchieveProgress)(item)).UpdateData((OverViewItemData)(data));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			int num = 1;
			PooledUIElementCollection<Item_GoodsNew> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((PooledUIElementCollection<Item_GoodsNew>)(pooledUIElementCollection)).Clear();
					return;
				}
				PooledUIElementCollection<Item_GoodsNew> pooledUIElementCollection2 = rewardsList;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 2;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 0;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 0;
			PooledUIElementCollection<Item_GoodsNew> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 2;
					continue;
				case 1:
					((PooledUIElementCollection<Item_GoodsNew>)(pooledUIElementCollection)).Dispose();
					goto case 3;
				case 2:
					rewardsList = null;
					return;
				}
				PooledUIElementCollection<Item_GoodsNew> pooledUIElementCollection2 = rewardsList;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 3;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__19))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventOnRewardAction()
		{
			((ETTask)(((OverViewView)(this)).ClaimRewardAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<ClaimRewardAsync>d__21))]
		private unsafe ETTask ClaimRewardAsync()
		{
			<ClaimRewardAsync>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__22))]
		public unsafe ETTask<bool> OnOpen(List<OverViewItemData> _overViewItemDatas, int cur, int target, int progressOver, Action<int> action)
		{
			<OnOpen>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj._overViewItemDatas = _overViewItemDatas;
			obj.cur = cur;
			obj.target = target;
			obj.progressOver = progressOver;
			obj.action = action;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowWithListAsync>d__23))]
		private unsafe ETTask PlayShowWithListAsync()
		{
			<PlayShowWithListAsync>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowProgressOver>d__26))]
		private unsafe ETTask ShowProgressOver(int progressOver, int cur)
		{
			<ShowProgressOver>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.progressOver = progressOver;
			obj.cur = cur;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetDataAction(global::cfg.Achievement.Reward data, Item_GoodsNew item, int arg3)
		{
			((Item_GoodsNew)(item)).InitializeData((cfg.Achievement.Reward)(data));
			((Item_GoodsNew)(item)).ChangeStatus2();
		}

		public int GetSmallestGreaterThan(List<CAchievementProgress> numbers, int target)
		{
			if (numbers != null)
			{
				int num = 1;
				int num2 = default;
				CAchievementProgress current = default;
				CAchievementProgress current2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (numbers.Count != 0)
						{
							if (target == 0)
							{
								goto IL_0040;
							}
							num = 1;
							goto IL_00ff;
						}
						break;
					case 0:
						{
							num2 = 2147483647;
							List<CAchievementProgress>.Enumerator enumerator = numbers.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00c2:
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (((CAchievementProgress)(current)).Progress < num2)
											{
												num = 0;
												continue;
											}
											break;
										case 1:
											if (enumerator.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_0065;
										case 0:
											num2 = ((CAchievementProgress)(current)).Progress;
											break;
										}
										goto IL_00c2;
										continue;
										end_IL_0065:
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
							goto IL_00ff;
						}
						IL_00ff:
						switch (num)
						{
						default:
							if (num2 != 2147483647)
							{
								return num2;
							}
							return -1;
						case 1:
						{
							int num3 = 2147483647;
							bool flag = (byte)(0) != 0;
							List<CAchievementProgress>.Enumerator enumerator = numbers.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01c4:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 3:
											num3 = ((CAchievementProgress)(current2)).Progress;
											flag = (byte)(1) != 0;
											break;
										case 0:
											if (((CAchievementProgress)(current2)).Progress < num3)
											{
												num = 3;
												continue;
											}
											break;
										case 1:
											if (enumerator.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_0162;
										default:
											current2 = enumerator.Current;
											if (((CAchievementProgress)(current2)).Progress > target)
											{
												num = 0;
												continue;
											}
											break;
										}
										goto IL_01c4;
										continue;
										end_IL_0162:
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
								return -1;
							}
							return num3;
						}
						}
					}
					break;
					IL_0040:
					num = 0;
				}
			}
			return -1;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__29))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__30))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public ETTask PlayHideWithListAsync()
		{
			return ((BaseWindow)(this)).OnCloseTween();
		}
	}
}
