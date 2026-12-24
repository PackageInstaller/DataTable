namespace VGame.YIUI.PlotRecap
{
	[PanelEvent]
	public sealed class PlotRecapPanel : PlotRecapPanelBase, IYIUIOpen<int, Cfg.Cultivation.EScriptType>, IYIUIOpen
	{
		private struct ScriptOption
		{
			public int ScriptId;

			public string Name;

			public bool Unlocked;
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct StoryRefNodeComparer : IComparer<StoryRefNode>
		{
			public int Compare(StoryRefNode x, StoryRefNode y)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return x.storyId.CompareTo(y.storyId);
					}
					int num2 = x.StoryLevel.CompareTo(y.StoryLevel);
					if (num2 == 0)
					{
						num = 0;
						continue;
					}
					return num2;
				}
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<ProgressTask> <>9__59_0;

			internal int <RefreshProgressRewardAsync>b__59_0(ProgressTask a, ProgressTask b)
			{
				return ((ProgressTask)(a)).Progress.CompareTo(((ProgressTask)(b)).Progress);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass30_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<BackAsync>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass30_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass30_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 3 : 1);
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
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0082;
							default:
								eTTask = ((ETTask)(((BasePanel)(obj.<>4__this)).CloseAsync((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0082;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									obj.closed = (byte)(1) != 0;
									break;
								}
								IL_0082:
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

			public PlotRecapPanel <>4__this;

			public bool closed;

			[AsyncStateMachine(typeof(<<BackAsync>b__0>d))]
			internal unsafe ETTask <BackAsync>b__0()
			{
				<<BackAsync>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass32_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<PlayReviewStory>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass32_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass32_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 1 : 4);
						ETTask eTTask = default;
						ETTask eTTask2 = default;
						object obj3 = default;
						Func<ETTask> func = default;
						while (true)
						{
							object obj2;
							switch (num2)
							{
							case 5:
								obj2 = null;
								goto IL_0263;
							default:
								num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 10 : 12);
								continue;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00be;
							case 7:
								eTTask2 = (ETTask)obj3;
								if (eTTask2 != null)
								{
									num2 = 11;
									continue;
								}
								goto IL_01af;
							case 0:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 12:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0155;
							case 10:
							{
								Func<ETTask> func2 = obj.closePopup;
								if (func2 == null)
								{
									func = func2;
									num2 = 5;
								}
								else
								{
									func = func2;
									num2 = 3;
								}
								continue;
							}
							case 11:
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_00be;
							case 3:
								obj2 = func();
								goto IL_0263;
							case 9:
								eTTask = ((ETTask)(((PlotRecapPanel)(obj.<>4__this)).HidePanelAsync())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0155;
							case 2:
								((ETTask)(eTTask)).GetResult();
								goto IL_01af;
							case 6:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 8:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00be:
								num2 = 2;
								continue;
								IL_0155:
								num2 = 8;
								continue;
								IL_0263:
								obj3 = obj2;
								num2 = 7;
								continue;
								IL_01af:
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

			public Func<ETTask> closePopup;

			public PlotRecapPanel <>4__this;

			[AsyncStateMachine(typeof(<<PlayReviewStory>b__0>d))]
			internal unsafe ETTask <PlayReviewStory>b__0()
			{
				<<PlayReviewStory>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BackAsync>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPanel <>4__this;

			private <>c__DisplayClass30_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = 2;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							plotRecapPanel._returning = (byte)(1) != 0;
							break;
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							<>8__1 = new <>c__DisplayClass30_0();
							<>8__1.<>4__this = <>4__this;
							if (plotRecapPanel._returning)
							{
								goto end_IL_0032;
							}
							num2 = 0;
							continue;
						}
						try
						{
							num2 = ((num != 0) ? 4 : 10);
							while (true)
							{
								switch (num2)
								{
								case 2:
									((ETTask)(eTTask)).GetResult();
									goto IL_02ea;
								case 7:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 6:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 0:
									if (!<>8__1.closed)
									{
										num2 = 5;
										break;
									}
									goto end_IL_00c9;
								case 8:
									<>8__1.closed = (byte)(0) != 0;
									if (plotRecapPanel._playAnyStory)
									{
										num2 = 9;
										break;
									}
									goto IL_02ea;
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0181;
								case 3:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_00c9;
								case 10:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0143;
								case 5:
									eTTask = ((ETTask)(((BasePanel)(plotRecapPanel)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 6;
										break;
									}
									goto IL_0181;
								case 9:
									eTTask = ((ETTask)(SystemStoryUtil.PlayLobbyStory((string)("CommonLoadingPanel"), (Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<>c__DisplayClass30_0.<<BackAsync>b__0>d))] () =>
									{
										<>c__DisplayClass30_0.<<BackAsync>b__0>d obj = default;
										obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
										obj.<>4__this = <>8__1;
										obj.<>1__state = -1;
										((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
										return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
									})), (LobbyDisplayRequest)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 7;
										break;
									}
									goto IL_0143;
								default:
									{
										num2 = ((num == (1)) ? 1 : 8);
										break;
									}
									IL_02ea:
									num2 = 0;
									break;
									IL_0143:
									num2 = 2;
									break;
									IL_0181:
									num2 = 3;
									break;
								}
								continue;
								end_IL_00c9:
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
								default:
									if (num < 0)
									{
										goto IL_0350;
									}
									break;
								case 1:
									plotRecapPanel._returning = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									break;
								}
								break;
								IL_0350:
								num2 = 1;
							}
						}
						break;
						continue;
						end_IL_0032:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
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
		private struct <ClaimStoryArchiveRewardAsync>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ProgressRewardShowData data;

			public PlotRecapPanel <>4__this;

			private DormitoryComponent <dorm>5__2;

			private StoryArchiveProgressData <progressData>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 11 : 6);
					ZoneStoryArchiveTaskRewardResp zoneStoryArchiveTaskRewardResp = default;
					ETTask eTTask = default;
					int num3 = default;
					ETTask<ZoneStoryArchiveTaskRewardResp> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowAwardNotifyUI evt_ShowAwardNotifyUI = new Evt_ShowAwardNotifyUI
							{
								AwardItems = ((AwardNotify)(((ZoneStoryArchiveTaskRewardResp)(zoneStoryArchiveTaskRewardResp)).AwardNotify)).AwardItem
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((-773033427), (259974818))));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowAwardNotifyUI));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_03b5;
						}
						case 15:
							if (((ZoneStoryArchiveTaskRewardResp)(zoneStoryArchiveTaskRewardResp)).AwardNotify != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_036d;
						case 14:
							((ETTask)(eTTask)).GetResult();
							goto IL_036d;
						case 8:
						{
							ProgressRewardShowData value = plotRecapPanel._rewardShows[num3];
							value.Status = PlotRecapPanel.GetStoryArchiveTaskStatus((value.TaskId), (StoryArchiveProgressData)(<progressData>5__3));
							plotRecapPanel._rewardShows[num3] = value;
							num3 += 1;
							goto IL_028c;
						}
						case 12:
							<progressData>5__3.TaskStatusMap[data.TaskId] = ((ZoneStoryArchiveTaskRewardResp)(zoneStoryArchiveTaskRewardResp)).TaskStatus;
							goto IL_01ed;
						case 1:
							num3 = 0;
							goto IL_028c;
						case 7:
							zoneStoryArchiveTaskRewardResp = ((ETTask<ZoneStoryArchiveTaskRewardResp>)(eTTask2)).GetResult();
							if (zoneStoryArchiveTaskRewardResp != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							<dorm>5__2.PageProgressData.TryGetValue(plotRecapPanel._scriptId, out <progressData>5__3);
							if (<progressData>5__3 != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_01ed;
						case 13:
							num2 = ((num3 < plotRecapPanel._rewardShows.Count) ? 8 : 3);
							continue;
						default:
							num2 = ((num != (1)) ? 2 : 4);
							continue;
						case 11:
							eTTask2 = (ETTask<ZoneStoryArchiveTaskRewardResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011e;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							<dorm>5__2 = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
							eTTask2 = ((ETTask<ZoneStoryArchiveTaskRewardResp>)(((DormitoryComponent)(<dorm>5__2)).RequestStoryArchiveTaskReward((data.TaskId)))).GetAwaiter();
							if (!((ETTask<ZoneStoryArchiveTaskRewardResp>)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_011e;
						case 9:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03b5;
						case 3:
							{
								((YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim>)(plotRecapPanel._rewardLoop)).SetDataRefresh((IList<ProgressRewardShowData>)(plotRecapPanel._rewardShows));
								((PlotRecapPanel)(plotRecapPanel)).RefreshProgressDividerLineVisible();
								break;
							}
							IL_011e:
							num2 = 7;
							continue;
							IL_028c:
							num2 = 13;
							continue;
							IL_03b5:
							num2 = 14;
							continue;
							IL_036d:
							num2 = 1;
							continue;
							IL_01ed:
							num2 = 15;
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
					<dorm>5__2 = null;
					<progressData>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<dorm>5__2 = null;
				<progressData>5__3 = null;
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
		private struct <FlushPreExecutionDeferredAsync>d__35 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007e;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_007e;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								DialogueUtil.TryCallPreExecution((ICutsceneNode)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_007e:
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
		private struct <HidePanel>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPanel <>4__this;

			private int <foreverCode>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (plotRecapPanel._belongSystemType != ESystemType.Unknown)
							{
								num2 = 5;
								continue;
							}
							goto IL_013f;
						case 2:
							<foreverCode>5__2 = ((PanelMgr)(plotRecapPanel.m_PanelMgr)).BanLayerOptionForever();
							eTTask = ((ETTask)(((UIBase)(plotRecapPanel)).PlayByAnimEventHide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ed;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)((int)plotRecapPanel._belongSystemType));
							goto IL_013f;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ed;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((PanelMgr)(plotRecapPanel.m_PanelMgr)).RecoverLayerOptionForever((<foreverCode>5__2));
								break;
							}
							IL_013f:
							num2 = 2;
							continue;
							IL_00ed:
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
		private struct <HidePanelAsync>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 16);
					StoryDetailView storyDetailView2 = default;
					ETTask eTTask = default;
					GameObject gameObject2 = default;
					PltoTreeView pltoTreeView = default;
					RectTransform rectTransform = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
						{
							StoryDetailView storyDetailView = plotRecapPanel._storyDetailView;
							if (storyDetailView == null)
							{
								storyDetailView2 = storyDetailView;
								num2 = 12;
							}
							else
							{
								storyDetailView2 = storyDetailView;
								num2 = 1;
							}
							continue;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f7;
						case 9:
							((GameObject)(gameObject2)).SetActive((((byte)(0))) != 0);
							goto case 7;
						case 0:
							((PltoTreeView)(pltoTreeView)).HideTreeStructureRootForCache();
							goto case 12;
						case 8:
						{
							GameObject gameObject = ((UnityEngine.Component)(rectTransform)).gameObject;
							if ((object)gameObject == null)
							{
								gameObject2 = gameObject;
								num2 = 10;
							}
							else
							{
								gameObject2 = gameObject;
								num2 = 9;
							}
							continue;
						}
						case 1:
							((StoryDetailView)(storyDetailView2)).HideContentRootForCache();
							goto case 12;
						case 12:
						case 15:
							num2 = 14;
							continue;
						case 7:
						case 10:
							num2 = 4;
							continue;
						case 14:
						{
							RectTransform rectTransform2 = ((PlotRecapPanelBase)(plotRecapPanel)).u_ComUI_PlotRecapRectTransform;
							if ((object)rectTransform2 == null)
							{
								rectTransform = rectTransform2;
								num2 = 7;
							}
							else
							{
								rectTransform = rectTransform2;
								num2 = 8;
							}
							continue;
						}
						case 4:
							eTTask = ((ETTask)(((PlotRecapPanel)(plotRecapPanel)).HidePanel())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00f7;
						case 13:
						{
							PltoTreeView plotTreeView = plotRecapPanel._plotTreeView;
							if (plotTreeView == null)
							{
								pltoTreeView = plotTreeView;
								num2 = 15;
							}
							else
							{
								pltoTreeView = plotTreeView;
								num2 = 0;
							}
							continue;
						}
						default:
							plotRecapPanel._playAnyStory = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							num2 = ((plotRecapPanel._scriptType == (Cfg.Cultivation.EScriptType)(1)) ? 13 : 5);
							continue;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							if (plotRecapPanel._scriptType == Cfg.Cultivation.EScriptType.Cultivation)
							{
								num2 = 11;
								continue;
							}
							goto case 12;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f7:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitDropdownAsync>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPanel <>4__this;

			private PlotRecapComponent <plotRecap>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 5);
					ETTask eTTask = default;
					int num4 = default;
					int num5 = default;
					bool flag = default;
					TMP_Dropdown_WithLocker tMP_Dropdown_WithLocker = default;
					List<TMP_Dropdown.OptionData> list3 = default;
					int num3 = default;
					int num6 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
						{
							((ETTask)(eTTask)).GetResult();
							if (plotRecapPanel._scriptType == Cfg.Cultivation.EScriptType.Cultivation)
							{
								num2 = 0;
								continue;
							}
							switch (0)
							{
							}
							List<CultivationStoryScriptDetailData> list2 = new List<CultivationStoryScriptDetailData>();
							((PlotRecapComponent)(<plotRecap>5__2)).GetStoryScripts((List<CultivationStoryScriptDetailData>)(list2));
							List<CultivationStoryScriptDetailData>.Enumerator enumerator2 = list2.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0319:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 1:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_02fd;
											}
											num2 = 0;
											continue;
										}
										CultivationStoryScriptDetailData current2 = enumerator2.Current;
										plotRecapPanel._scriptOptions.Add(new ScriptOption
										{
											ScriptId = ((CultivationStoryScriptDetailData)(current2)).ScriptID,
											Name = ((PlotRecapPanel)(plotRecapPanel)).BuildScriptName((((CultivationStoryScriptDetailData)(current2)).ScriptID)),
											Unlocked = (((CultivationStoryScriptDetailData)(current2)).ScriptStatus == (EnumCultivateScriptStatus)2)
										});
										goto IL_0319;
										continue;
										end_IL_02fd:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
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
							break;
						}
						case 1:
							Log.LogError((string)("[PlotRecapPanel] PlotRecapComponent 未初始化"));
							goto end_IL_0037;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0134;
						default:
							plotRecapPanel._scriptOptions.Clear();
							<plotRecap>5__2 = ((Entity)(YIUIComponent.ClientScene)).PlotRecapComp();
							num2 = ((<plotRecap>5__2 != null) ? 4 : 1);
							continue;
						case 4:
							eTTask = ((ETTask)(((PlotRecapComponent)(<plotRecap>5__2)).EnsureScriptDataAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0134;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								List<CultivationCycleScriptDetailData> list = new List<CultivationCycleScriptDetailData>();
								((PlotRecapComponent)(<plotRecap>5__2)).GetCycleScripts((List<CultivationCycleScriptDetailData>)(list));
								List<CultivationCycleScriptDetailData>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0257:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 0;
													continue;
												}
												goto end_IL_01c2;
											}
											CultivationCycleScriptDetailData current = enumerator.Current;
											plotRecapPanel._scriptOptions.Add(new ScriptOption
											{
												ScriptId = ((CultivationCycleScriptDetailData)(current)).ScriptID,
												Name = ((PlotRecapPanel)(plotRecapPanel)).BuildScriptName((((CultivationCycleScriptDetailData)(current)).ScriptID)),
												Unlocked = (((CultivationCycleScriptDetailData)(current)).ScriptStatus == (EnumCultivateScriptStatus)2)
											});
											goto IL_0257;
											continue;
											end_IL_01c2:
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
											if (num < 0)
											{
												goto IL_0289;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0289:
										num2 = 0;
									}
								}
								break;
							}
							IL_0134:
							num2 = 3;
							continue;
						}
						num2 = 8;
						while (true)
						{
							switch (num2)
							{
							case 4:
								if (num4 >= plotRecapPanel._scriptOptions.Count)
								{
									goto IL_061f;
								}
								num2 = 9;
								break;
							case 12:
								num5 = num4;
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								goto IL_061f;
							case 10:
								((TMP_Dropdown)(tMP_Dropdown_WithLocker)).SetValueWithoutNotify((num5));
								plotRecapPanel._lastValidDropdownIndex = num5;
								((TMP_Dropdown_WithLocker)(tMP_Dropdown_WithLocker)).SetUnlockedGetter((Func<int, bool>)(new Func<int, bool>(plotRecapPanel.IsScriptUnlocked)));
								if (!plotRecapPanel._dropdownInited)
								{
									num2 = 13;
									break;
								}
								goto end_IL_03f7;
							default:
								tMP_Dropdown_WithLocker = ((VGame.YIUI.PlotRecap.Item_DropdownMenuBase)(((PlotRecapPanelBase)(plotRecapPanel)).u_UIItem_DropdownMenu)).u_ComDropdownMenu;
								list3 = new List<TMP_Dropdown.OptionData>(plotRecapPanel._scriptOptions.Count);
								num3 = 0;
								goto IL_055e;
							case 14:
								num6 = 0;
								goto IL_04ba;
							case 2:
								list3.Add(new TMP_Dropdown.OptionData(plotRecapPanel._scriptOptions[num3].Name));
								num3 += 1;
								goto IL_055e;
							case 6:
								num5 = num6;
								goto IL_05c8;
							case 1:
								((TMP_Dropdown)(tMP_Dropdown_WithLocker)).ClearOptions();
								((TMP_Dropdown)(tMP_Dropdown_WithLocker)).AddOptions((List<TMP_Dropdown.OptionData>)(list3));
								num5 = 0;
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								num4 = 0;
								goto IL_068e;
							case 3:
								if (num6 >= plotRecapPanel._scriptOptions.Count)
								{
									goto IL_05c8;
								}
								num2 = 7;
								break;
							case 13:
								((UnityEvent<int>)(((TMP_Dropdown)(tMP_Dropdown_WithLocker)).onValueChanged)).AddListener((UnityAction<int>)(new UnityAction<int>(plotRecapPanel.OnDropdownChanged)));
								plotRecapPanel._dropdownInited = (byte)(1) != 0;
								goto end_IL_03f7;
							case 5:
								num4 = ExprUtility.Add((num4), (1));
								goto IL_068e;
							case 11:
								num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_04ba;
							case 7:
								num2 = (((PlotRecapPanel)(plotRecapPanel)).IsScriptUnlocked((num6)) ? 6 : 11);
								break;
							case 9:
								num2 = ((plotRecapPanel._scriptOptions[num4].ScriptId == plotRecapPanel._scriptId) ? 12 : 5);
								break;
							case 0:
								{
									num2 = ((num3 >= plotRecapPanel._scriptOptions.Count) ? 1 : 2);
									break;
								}
								IL_055e:
								num2 = 0;
								break;
								IL_05c8:
								num2 = 10;
								break;
								IL_061f:
								if (!flag)
								{
									num2 = 14;
									break;
								}
								goto IL_05c8;
								IL_068e:
								num2 = 4;
								break;
								IL_04ba:
								num2 = 3;
								break;
							}
							continue;
							end_IL_03f7:
							break;
						}
						break;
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
					<plotRecap>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<plotRecap>5__2 = null;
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
		private struct <OnCloseTween>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 13);
					ETTask eTTask = default;
					ETTask eTTask3 = default;
					ETTask eTTask2 = default;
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
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 16 : 5);
							continue;
						case 8:
							if (plotRecapPanel._scriptType == (Cfg.Cultivation.EScriptType)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 2;
								continue;
							}
							goto IL_037c;
						case 3:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							if (((StoryDetailView)(plotRecapPanel._storyDetailView)).HasCachedContent)
							{
								num2 = 7;
								continue;
							}
							goto IL_016e;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 2:
							if (plotRecapPanel._plotTreeView != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_037c;
						case 15:
							eTTask3 = ((PltoTreeView)(plotRecapPanel._plotTreeView)).PlayDisappearAsync();
							goto IL_037c;
						case 0:
						{
							ETTask[] array = new ETTask[2];
							array[0] = eTTask2;
							array[ExprUtility.Xor((-2097817526), (-2097817525))] = eTTask3;
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						case 12:
							if (((PltoTreeView)(plotRecapPanel._plotTreeView)).HasCachedContent)
							{
								num2 = 15;
								continue;
							}
							goto IL_037c;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 14:
							if (plotRecapPanel._storyDetailView != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_016e;
						case 7:
							eTTask3 = ((StoryDetailView)(plotRecapPanel._storyDetailView)).PlayDisappearAsync();
							goto IL_037c;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01be;
						case 5:
							eTTask2 = ((PlotRecapPanel)(plotRecapPanel)).<>n__0();
							eTTask3 = null;
							if (plotRecapPanel._scriptType == Cfg.Cultivation.EScriptType.Cultivation)
							{
								num2 = 14;
								continue;
							}
							goto IL_016e;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 6:
							{
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_01be;
							}
							IL_016e:
							num2 = 8;
							continue;
							IL_01be:
							num2 = 4;
							continue;
							IL_037c:
							num2 = ((eTTask3 == null) ? 6 : 0);
							continue;
						}
						num2 = 10;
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
		private struct <OnOpen>d__27 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0070;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0070;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0070:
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
		private struct <OnOpen>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Cfg.Cultivation.EScriptType p2;

			public PlotRecapPanel <>4__this;

			public int p1;

			private bool <reuse>5__2;

			private PlotRecapComponent <plotRecap>5__3;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = 0;
					VGame.Model.StoryTreeGraph storyTreeGraph = default;
					ETTask<VGame.Model.StoryTreeGraph> eTTask = default;
					HashSet<int> hashSet = default;
					UIAnimationAdapter uIAnimationAdapter2 = default;
					ETTask<HashSet<int>> eTTask2 = default;
					List<ETTask> list = default;
					ETTask eTTask3 = default;
					PlotRecapComponent plotRecapComponent2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)2)
							{
								num2 = 4;
								continue;
							}
							break;
						case 2:
							plotRecapPanel._scriptType = p2;
							plotRecapPanel._scriptId = p1;
							plotRecapPanel._playAnyStory = (byte)(0) != 0;
							plotRecapPanel._returning = (byte)(0) != 0;
							plotRecapPanel._isReturnFromStoryReview = (byte)(0) != 0;
							plotRecapPanel._openContentPrepared = (byte)(0) != 0;
							plotRecapPanel._deferChildAppearOnOpenTween = (byte)(0) != 0;
							break;
						case 4:
							if (p2 != Cfg.Cultivation.EScriptType.Cultivation)
							{
								num2 = 1;
								continue;
							}
							goto IL_0134;
						case 1:
							if (p2 != (Cfg.Cultivation.EScriptType)(1))
							{
								num2 = 3;
								continue;
							}
							goto IL_0134;
						case 3:
							{
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								goto end_IL_0032;
							}
							IL_0134:
							num2 = 2;
							continue;
						}
						try
						{
							switch (num)
							{
							case 0:
								num2 = 12;
								goto IL_014d;
							default:
								num2 = 9;
								goto IL_014d;
							case 1:
								num2 = 13;
								goto IL_014d;
							case 2:
								break;
								IL_014d:
								while (true)
								{
									switch (num2)
									{
									case 8:
										storyTreeGraph = ((ETTask<VGame.Model.StoryTreeGraph>)(eTTask)).GetResult();
										hashSet = ((PlotRecapPanel)(plotRecapPanel)).GetUnlockedStoryIds((plotRecapPanel._scriptId));
										goto IL_023a;
									case 4:
										Log.LogWarning((string)("[PlotRecapPanel] 剧情树加载失败: scriptId={0}"), (plotRecapPanel._scriptId));
										((PlotRecapPanel)(plotRecapPanel)).ClearProgress();
										goto IL_02e7;
									case 2:
										((UIAnimationAdapter)(uIAnimationAdapter2)).SampleInitHide();
										goto case 7;
									case 6:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									default:
									{
										<reuse>5__2 = ((PlotRecapPanel)(plotRecapPanel)).ShouldReuseCachedView((plotRecapPanel._scriptId));
										((PlotRecapPanel)(plotRecapPanel)).PrepareCachedViewsBeforeOpen(((<reuse>5__2 ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
										UIAnimationAdapter uIAnimationAdapter = ((PlotRecapPanelBase)(plotRecapPanel)).u_ComUIAnimationAdapter;
										if ((object)uIAnimationAdapter == null)
										{
											uIAnimationAdapter2 = uIAnimationAdapter;
											num2 = 7;
										}
										else
										{
											uIAnimationAdapter2 = uIAnimationAdapter;
											num2 = 2;
										}
										continue;
									}
									case 10:
										((ETTask<HashSet<int>>)(eTTask2)).GetResult();
										eTTask = ((ETTask<VGame.Model.StoryTreeGraph>)(((PlotRecapComponent)(<plotRecap>5__3)).GetStoryTreeAsync((plotRecapPanel._scriptId)))).GetAwaiter();
										if (!((ETTask<VGame.Model.StoryTreeGraph>)(eTTask)).IsCompleted)
										{
											num2 = 6;
											continue;
										}
										goto IL_038c;
									case 7:
										num2 = 11;
										continue;
									case 11:
										<plotRecap>5__3 = ((Entity)(YIUIComponent.ClientScene)).PlotRecapComp();
										storyTreeGraph = null;
										hashSet = null;
										if (<plotRecap>5__3 != null)
										{
											num2 = 5;
											continue;
										}
										goto IL_023a;
									case 12:
										eTTask2 = (ETTask<HashSet<int>>)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_033e;
									case 1:
										((PlotRecapPanel)(plotRecapPanel)).BindHeader((VGame.Model.StoryTreeGraph)(storyTreeGraph), (HashSet<int>)(hashSet));
										goto IL_02e7;
									case 0:
										break;
									case 3:
										num = (<>1__state = 0);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
										return;
									case 5:
										eTTask2 = ((ETTask<HashSet<int>>)(((PlotRecapComponent)(<plotRecap>5__3)).EnsureUnlockedStoryIdsAsync((plotRecapPanel._scriptId)))).GetAwaiter();
										if (!((ETTask<HashSet<int>>)(eTTask2)).IsCompleted)
										{
											num2 = 3;
											continue;
										}
										goto IL_033e;
									case 13:
										{
											eTTask = (ETTask<VGame.Model.StoryTreeGraph>)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_038c;
										}
										IL_033e:
										num2 = 10;
										continue;
										IL_02e7:
										num2 = 0;
										continue;
										IL_038c:
										num2 = 8;
										continue;
										IL_023a:
										num2 = ((storyTreeGraph != null) ? 1 : 4);
										continue;
									}
									break;
								}
								<_>5__4 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
								break;
							}
							try
							{
								num2 = 3;
								while (true)
								{
									switch (num2)
									{
									case 7:
										num = (<>1__state = 2);
										<>u__1 = eTTask3;
										((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
										return;
									case 1:
										((PlotRecapComponent)(plotRecapComponent2)).SubmitEnterRecapOss();
										goto case 5;
									default:
										num2 = ((num != 2) ? 4 : 0);
										continue;
									case 5:
										num2 = 6;
										continue;
									case 4:
									{
										list.Add(((PlotRecapPanel)(plotRecapPanel)).InitDropdownAsync());
										bool flag2 = (byte)(1) != 0;
										plotRecapPanel._deferChildAppearOnOpenTween = flag2;
										list.Add(((PlotRecapPanel)(plotRecapPanel)).OpenViewAndRenderAsync((VGame.Model.StoryTreeGraph)(storyTreeGraph), (HashSet<int>)(hashSet), ((<reuse>5__2 ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0));
										list.Add(((PlotRecapPanel)(plotRecapPanel)).RefreshProgressRewardAsync());
										eTTask3 = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
										if (!((ETTask)(eTTask3)).IsCompleted)
										{
											num2 = 7;
											continue;
										}
										goto IL_04f2;
									}
									case 2:
									{
										((ETTask)(eTTask3)).GetResult();
										PlotRecapComponent plotRecapComponent = <plotRecap>5__3;
										if (plotRecapComponent == null)
										{
											plotRecapComponent2 = plotRecapComponent;
											num2 = 5;
										}
										else
										{
											plotRecapComponent2 = plotRecapComponent;
											num2 = 1;
										}
										continue;
									}
									case 0:
										eTTask3 = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_04f2;
									case 6:
										{
											flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											break;
										}
										IL_04f2:
										num2 = 2;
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
									default:
										if (num < 0)
										{
											goto IL_0645;
										}
										break;
									case 0:
										((IDisposable)<_>5__4/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0645:
									num2 = 0;
								}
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
									plotRecapPanel._openContentPrepared = (byte)(1) != 0;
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
						end_IL_0032:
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
		private struct <OnOpenTween>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPanel <>4__this;

			private ETTask <tweenTask>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel CS$<>8__locals8 = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 9, 
						2 => 6, 
						1 => 13, 
						_ => 12, 
					};
					ETTask eTTask = default;
					PltoTreeView pltoTreeView = default;
					StoryDetailView storyDetailView = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
						{
							((ETTask)(eTTask)).GetResult();
							PltoTreeView plotTreeView = CS$<>8__locals8._plotTreeView;
							if (plotTreeView == null)
							{
								pltoTreeView = plotTreeView;
								num2 = 16;
							}
							else
							{
								pltoTreeView = plotTreeView;
								num2 = 8;
							}
							continue;
						}
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f6;
						case 7:
							eTTask = ((ETTask)(PlotRecapPanel.WaitFramesAsync((3)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_01c6;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c6;
						case 18:
							((ETTask)(eTTask)).GetResult();
							if (CS$<>8__locals8._deferChildAppearOnOpenTween)
							{
								num2 = 0;
								continue;
							}
							goto case 1;
						case 0:
							CS$<>8__locals8._deferChildAppearOnOpenTween = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							num2 = ((CS$<>8__locals8._scriptType != (Cfg.Cultivation.EScriptType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 10 : 7);
							continue;
						case 15:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
						{
							StoryDetailView storyDetailView2 = CS$<>8__locals8._storyDetailView;
							if (storyDetailView2 == null)
							{
								storyDetailView = storyDetailView2;
								num2 = 1;
							}
							else
							{
								storyDetailView = storyDetailView2;
								num2 = 11;
							}
							continue;
						}
						case 4:
							eTTask = ((ETTask)(<tweenTask>5__2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_00f6;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
						case 16:
							num2 = 4;
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c8;
						case 10:
							if (CS$<>8__locals8._scriptType == Cfg.Cultivation.EScriptType.Cultivation)
							{
								num2 = 5;
								continue;
							}
							goto case 1;
						default:
							<tweenTask>5__2 = ((PlotRecapPanel)(CS$<>8__locals8)).<>n__1();
							eTTask = ((ETTask)(ETTaskWaitUntil.WaitUntil((Func<bool>)((Func<bool>)(() => CS$<>8__locals8._openContentPrepared)), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00c8;
						case 8:
							((PltoTreeView)(pltoTreeView)).ReplayAppearAnims();
							goto case 1;
						case 11:
							((StoryDetailView)(storyDetailView)).ReplayAppearAnims();
							goto case 1;
						case 17:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f6:
							num2 = 17;
							continue;
							IL_00c8:
							num2 = 18;
							continue;
							IL_01c6:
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
					<tweenTask>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<tweenTask>5__2 = null;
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
		private struct <OpenViewAndRenderAsync>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool reuse;

			public PlotRecapPanel <>4__this;

			public HashSet<int> unlockedIds;

			public VGame.Model.StoryTreeGraph graph;

			public bool deferAppearOnOpenTween;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 28 : 26);
					PltoTreeView pltoTreeView = default;
					ETTask<PltoTreeView> eTTask2 = default;
					ETTask<StoryDetailView> eTTask = default;
					PlotRecapPanel plotRecapPanel3 = default;
					StoryDetailView storyDetailView2 = default;
					PlotRecapPanel plotRecapPanel2 = default;
					HashSet<int> lastRenderedUnlockedIds = default;
					while (true)
					{
						PlotRecapPanel plotRecapPanel4;
						HashSet<int> hashSet;
						switch (num2)
						{
						case 20:
							if (plotRecapPanel._scriptType == (Cfg.Cultivation.EScriptType)(1))
							{
								num2 = 30;
								continue;
							}
							goto IL_01cc;
						case 15:
							((PltoTreeView)(pltoTreeView)).ClearCachedContent();
							break;
						case 7:
							break;
						case 24:
							break;
						case 30:
							eTTask2 = ((ETTask<PltoTreeView>)(((BasePanel)(plotRecapPanel)).OpenViewAsync<PltoTreeView>())).GetAwaiter();
							if (!((ETTask<PltoTreeView>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_044c;
						case 21:
						{
							StoryDetailView storyDetailView = ((ETTask<StoryDetailView>)(eTTask)).GetResult();
							plotRecapPanel._storyDetailView = storyDetailView;
							num2 = ((graph != null) ? 17 : 27);
							continue;
						}
						case 12:
						{
							PltoTreeView plotTreeView2 = ((ETTask<PltoTreeView>)(eTTask2)).GetResult();
							plotRecapPanel._plotTreeView = plotTreeView2;
							num2 = ((graph == null) ? 2 : 5);
							continue;
						}
						case 3:
							eTTask = ((ETTask<StoryDetailView>)(((BasePanel)(plotRecapPanel)).OpenViewAsync<StoryDetailView>())).GetAwaiter();
							if (!((ETTask<StoryDetailView>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01c0;
						case 25:
							plotRecapPanel4 = plotRecapPanel3;
							hashSet = new HashSet<int>();
							goto IL_0566;
						case 26:
							eTTask = (ETTask<StoryDetailView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c0;
						case 29:
							plotRecapPanel._lastRenderedTreeId = plotRecapPanel._scriptId;
							if (unlockedIds == null)
							{
								plotRecapPanel3 = plotRecapPanel;
								num2 = 25;
							}
							else
							{
								plotRecapPanel3 = plotRecapPanel;
								num2 = 10;
							}
							continue;
						case 11:
							if (!((PlotRecapPanel)(plotRecapPanel)).UnlockSetUnchanged((HashSet<int>)(unlockedIds)))
							{
								num2 = 13;
								continue;
							}
							goto IL_0180;
						case 23:
							if (!deferAppearOnOpenTween)
							{
								num2 = 8;
								continue;
							}
							goto IL_01cc;
						case 5:
							num2 = (reuse ? 23 : 19);
							continue;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 27:
						{
							StoryDetailView storyDetailView3 = plotRecapPanel._storyDetailView;
							if (storyDetailView3 == null)
							{
								storyDetailView2 = storyDetailView3;
								num2 = 7;
							}
							else
							{
								storyDetailView2 = storyDetailView3;
								num2 = 14;
							}
							continue;
						}
						case 8:
							((PltoTreeView)(plotRecapPanel._plotTreeView)).ReplayAppearAnims();
							goto IL_01cc;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							eTTask2 = (ETTask<PltoTreeView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_044c;
						case 10:
							plotRecapPanel4 = plotRecapPanel3;
							hashSet = new HashSet<int>(unlockedIds);
							goto IL_0566;
						case 2:
						{
							PltoTreeView plotTreeView = plotRecapPanel._plotTreeView;
							if (plotTreeView == null)
							{
								pltoTreeView = plotTreeView;
								num2 = 24;
							}
							else
							{
								pltoTreeView = plotTreeView;
								num2 = 15;
							}
							continue;
						}
						case 19:
							((PltoTreeView)(plotRecapPanel._plotTreeView)).RenderTree((VGame.Model.StoryTreeGraph)(graph), (HashSet<int>)(unlockedIds), ((((deferAppearOnOpenTween ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							goto IL_01cc;
						case 17:
							num2 = (deferAppearOnOpenTween ? 22 : 18);
							continue;
						case 18:
							((StoryDetailView)(plotRecapPanel._storyDetailView)).RenderList((VGame.Model.StoryTreeGraph)(graph), (HashSet<int>)(unlockedIds));
							goto IL_01cc;
						case 22:
							((StoryDetailView)(plotRecapPanel._storyDetailView)).BindList((VGame.Model.StoryTreeGraph)(graph), (HashSet<int>)(unlockedIds));
							((StoryDetailView)(plotRecapPanel._storyDetailView)).HideContentRootForCache();
							goto IL_01cc;
						case 13:
							reuse = (byte)(0) != 0;
							goto IL_0180;
						case 14:
							((StoryDetailView)(storyDetailView2)).ClearCachedContent();
							break;
						case 9:
							num2 = ((plotRecapPanel._scriptType == Cfg.Cultivation.EScriptType.Cultivation) ? 3 : 20);
							continue;
						default:
							num2 = ((num != (1)) ? 0 : 16);
							continue;
						case 0:
							if (reuse)
							{
								num2 = 11;
								continue;
							}
							goto IL_0180;
						case 4:
							{
								plotRecapPanel2._lastRenderedUnlockedIds = lastRenderedUnlockedIds;
								break;
							}
							IL_0180:
							num2 = 9;
							continue;
							IL_0566:
							lastRenderedUnlockedIds = hashSet;
							plotRecapPanel2 = plotRecapPanel4;
							num2 = 4;
							continue;
							IL_01c0:
							num2 = 21;
							continue;
							IL_01cc:
							num2 = 29;
							continue;
							IL_044c:
							num2 = 12;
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
		private struct <PlayReviewStory>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> closePopup;

			public PlotRecapPanel <>4__this;

			public int storyId;

			public int branchId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 11 : 5);
					<>c__DisplayClass32_0 obj = default;
					PlotRecapComponent plotRecapComponent = default;
					List<int> list = default;
					CBasic cBasic = default;
					ETTask eTTask = default;
					ETTask eTTask2 = default;
					int num4 = default;
					LogicStartArgs logicArgs = default;
					Func<ETTask> func2 = default;
					object obj2 = default;
					while (true)
					{
						int num3;
						object obj3;
						switch (num2)
						{
						case 8:
						{
							obj = new <>c__DisplayClass32_0();
							obj.closePopup = closePopup;
							obj.<>4__this = <>4__this;
							plotRecapComponent = ((Entity)(YIUIComponent.ClientScene)).PlotRecapComp();
							list = new List<int>(((PlotRecapComponent)(plotRecapComponent)).GetCachedReadNodes((storyId)));
							CBasic cBasic2 = ((TBBasic)(((Tables)(CfgManager.tables)).TBBasic)).GetOrDefault((storyId));
							if (cBasic2 == null)
							{
								cBasic = cBasic2;
								num2 = 0;
							}
							else
							{
								cBasic = cBasic2;
								num2 = 9;
							}
							continue;
						}
						case 9:
							num3 = (((CBasic)(cBasic)).UnCheckNodeReaded ? 1 : 0);
							goto IL_0308;
						case 10:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0101;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if ((uint)(num - (1)) > (uint)(1))
							{
								num2 = 8;
								continue;
							}
							break;
						case 3:
						{
							bool flag = (byte)num4 != 0;
							num2 = ((list.Count != 0 || flag) ? 2 : 4);
							continue;
						}
						case 2:
							((PlotRecapComponent)(plotRecapComponent)).SubmitReplayRecapOss((storyId));
							logicArgs = new LogicStartArgs(storyId, (ESystemType)(0), ExprUtility.Multiply((-1691519837), (0)), 0, null, null, null, null, null, (byte)(0) != 0);
							((PanelMgr)(plotRecapPanel.m_PanelMgr)).FreezePanelStackManagement((((byte)(1))) != 0);
							break;
						case 7:
							obj3 = func2();
							goto IL_0332;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0101;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 12:
							obj3 = null;
							goto IL_0332;
						case 13:
							eTTask2 = (ETTask)obj2;
							if (eTTask2 == null)
							{
								goto end_IL_0037;
							}
							num2 = 10;
							continue;
						case 4:
						{
							Func<ETTask> func = obj.closePopup;
							if (func == null)
							{
								func2 = func;
								num2 = 12;
							}
							else
							{
								func2 = func;
								num2 = 7;
							}
							continue;
						}
						case 0:
							{
								num3 = 0;
								goto IL_0308;
							}
							IL_0308:
							num4 = num3;
							num2 = 3;
							continue;
							IL_0332:
							obj2 = obj3;
							num2 = 13;
							continue;
							IL_0101:
							num2 = 6;
							continue;
						}
						try
						{
							num2 = 6;
							while (true)
							{
								switch (num2)
								{
								case 2:
									((ETTask)(eTTask)).GetResult();
									eTTask = ((ETTask)(((PlotRecapPanel)(plotRecapPanel)).ShowPanelAsync())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_03c7;
								case 7:
									num2 = ((num == 2) ? 5 : 3);
									continue;
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0535;
								case 4:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									num2 = ((num != (1)) ? 7 : 0);
									continue;
								case 3:
								{
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene clientScene = YIUIComponent.ClientScene;
									Evt_PlayStoryReview evt_PlayStoryReview = new Evt_PlayStoryReview(storyId, branchId, list, logicArgs, new List<int>())
									{
										PrepareTask = obj.<PlayReviewStory>b__0,
										LoadingPanelName = "BlackScreenLoadingPanel"
									};
									TraceRt.ViewEnter((477445675));
									ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_PlayStoryReview));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(eTTask3)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_0535;
								}
								case 5:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_03c7;
								case 1:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 8:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_03c7:
									num2 = 8;
									continue;
									IL_0535:
									num2 = 2;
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
								default:
									if (num < 0)
									{
										goto IL_0594;
									}
									break;
								case 0:
									((PanelMgr)(plotRecapPanel.m_PanelMgr)).UnfreezePanelStackManagement();
									break;
								}
								break;
								IL_0594:
								num2 = 0;
							}
						}
						break;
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
		private struct <RefreshAfterSwitchAsync>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int scriptId;

			public PlotRecapPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 9, 
						2 => 0, 
						0 => 3, 
						_ => 7, 
					};
					ETTask eTTask = default;
					ETTask<HashSet<int>> eTTask2 = default;
					PlotRecapComponent plotRecapComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							eTTask2 = ((ETTask<HashSet<int>>)(((PlotRecapComponent)(plotRecapComponent)).EnsureUnlockedStoryIdsAsync((scriptId)))).GetAwaiter();
							if (!((ETTask<HashSet<int>>)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_008e;
						case 5:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PlotRecapPanel)(plotRecapPanel)).RefreshProgressRewardAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0073;
						case 11:
							eTTask = ((ETTask)(((PlotRecapPanel)(plotRecapPanel)).RefreshContentAsync((scriptId), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01d5;
						default:
							plotRecapComponent = ((Entity)(YIUIComponent.ClientScene)).PlotRecapComp();
							if (plotRecapComponent != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_01ed;
						case 3:
							eTTask2 = (ETTask<HashSet<int>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008e;
						case 4:
							((ETTask<HashSet<int>>)(eTTask2)).GetResult();
							goto IL_01ed;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0073;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d5;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01ed:
							num2 = 11;
							continue;
							IL_01d5:
							num2 = 5;
							continue;
							IL_008e:
							num2 = 4;
							continue;
							IL_0073:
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
		private struct <RefreshContentAsync>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPanel <>4__this;

			public int scriptId;

			public bool keepViewState;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 5);
					PltoTreeView pltoTreeView4 = default;
					PltoTreeView pltoTreeView3 = default;
					bool flag = default;
					HashSet<int> hashSet = default;
					PlotRecapPanel plotRecapPanel4 = default;
					VGame.Model.StoryTreeGraph storyTreeGraph = default;
					PltoTreeView pltoTreeView2 = default;
					PlotRecapComponent plotRecapComponent = default;
					StoryDetailView storyDetailView2 = default;
					ETTask<VGame.Model.StoryTreeGraph> eTTask = default;
					StoryDetailView storyDetailView4 = default;
					PltoTreeView pltoTreeView = default;
					PlotRecapPanel plotRecapPanel2 = default;
					HashSet<int> lastRenderedUnlockedIds = default;
					while (true)
					{
						PlotRecapPanel plotRecapPanel3;
						HashSet<int> hashSet2;
						switch (num2)
						{
						case 20:
						{
							PltoTreeView plotTreeView4 = plotRecapPanel._plotTreeView;
							if (plotTreeView4 == null)
							{
								pltoTreeView4 = plotTreeView4;
								num2 = 33;
							}
							else
							{
								pltoTreeView4 = plotTreeView4;
								num2 = 4;
							}
							continue;
						}
						case 31:
						{
							PltoTreeView plotTreeView3 = plotRecapPanel._plotTreeView;
							if (plotTreeView3 == null)
							{
								pltoTreeView3 = plotTreeView3;
								num2 = 13;
							}
							else
							{
								pltoTreeView3 = plotTreeView3;
								num2 = 0;
							}
							continue;
						}
						case 3:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto IL_036c;
						case 26:
							Log.LogWarning((string)("[PlotRecapPanel] 剧情树加载失败: scriptId={0}"), (scriptId));
							((PlotRecapPanel)(plotRecapPanel)).ClearProgress();
							break;
						case 24:
							plotRecapPanel._lastRenderedTreeId = scriptId;
							if (hashSet == null)
							{
								plotRecapPanel4 = plotRecapPanel;
								num2 = 29;
							}
							else
							{
								plotRecapPanel4 = plotRecapPanel;
								num2 = 22;
							}
							continue;
						case 6:
						case 10:
						case 13:
						case 18:
						case 25:
							num2 = 24;
							continue;
						case 21:
							if (keepViewState)
							{
								if (!flag)
								{
									num2 = 20;
									continue;
								}
								goto case 33;
							}
							num2 = (flag ? 27 : 9);
							continue;
						case 4:
							((PltoTreeView)(pltoTreeView4)).RenderTree((VGame.Model.StoryTreeGraph)(storyTreeGraph), (HashSet<int>)(hashSet), (((byte)(0))) != 0);
							goto case 33;
						case 17:
							((PltoTreeView)(pltoTreeView2)).RenderTree((VGame.Model.StoryTreeGraph)(storyTreeGraph), (HashSet<int>)(hashSet), (((byte)(1))) != 0);
							goto case 6;
						default:
							plotRecapComponent = ((Entity)(YIUIComponent.ClientScene)).PlotRecapComp();
							num2 = ((plotRecapComponent == null) ? 15 : 14);
							continue;
						case 33:
							num2 = 31;
							continue;
						case 7:
							((StoryDetailView)(storyDetailView2)).ReplayAppearAnims();
							goto case 6;
						case 0:
							((PltoTreeView)(pltoTreeView3)).ReplayAppearAnimsFromRecordedLevel((((byte)(1))) != 0);
							goto case 6;
						case 2:
						{
							StoryDetailView storyDetailView = plotRecapPanel._storyDetailView;
							if (storyDetailView == null)
							{
								storyDetailView2 = storyDetailView;
								num2 = 6;
							}
							else
							{
								storyDetailView2 = storyDetailView;
								num2 = 7;
							}
							continue;
						}
						case 12:
							storyTreeGraph = ((ETTask<VGame.Model.StoryTreeGraph>)(eTTask)).GetResult();
							num2 = ((storyTreeGraph != null) ? 16 : 26);
							continue;
						case 22:
							plotRecapPanel3 = plotRecapPanel4;
							hashSet2 = new HashSet<int>(hashSet);
							goto IL_0561;
						case 15:
							Log.LogError((string)("[PlotRecapPanel] PlotRecapComponent 未初始化，无法取剧情树"));
							((PlotRecapPanel)(plotRecapPanel)).ClearProgress();
							break;
						case 19:
							((StoryDetailView)(storyDetailView4)).RenderList((VGame.Model.StoryTreeGraph)(storyTreeGraph), (HashSet<int>)(hashSet));
							goto case 6;
						case 16:
							hashSet = ((PlotRecapPanel)(plotRecapPanel)).GetUnlockedStoryIds((scriptId));
							flag = ((PlotRecapPanel)(plotRecapPanel)).ShouldReuseCachedView((scriptId));
							if (flag)
							{
								num2 = 30;
								continue;
							}
							goto IL_036c;
						case 23:
							if (plotRecapPanel._scriptType != Cfg.Cultivation.EScriptType.Cultivation)
							{
								num2 = 21;
							}
							else
							{
								num2 = (flag ? 2 : 11);
							}
							continue;
						case 14:
							eTTask = ((ETTask<VGame.Model.StoryTreeGraph>)(((PlotRecapComponent)(plotRecapComponent)).GetStoryTreeAsync((scriptId)))).GetAwaiter();
							if (!((ETTask<VGame.Model.StoryTreeGraph>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0443;
						case 11:
						{
							StoryDetailView storyDetailView3 = plotRecapPanel._storyDetailView;
							if (storyDetailView3 == null)
							{
								storyDetailView4 = storyDetailView3;
								num2 = 10;
							}
							else
							{
								storyDetailView4 = storyDetailView3;
								num2 = 19;
							}
							continue;
						}
						case 27:
						{
							PltoTreeView plotTreeView2 = plotRecapPanel._plotTreeView;
							if (plotTreeView2 == null)
							{
								pltoTreeView = plotTreeView2;
								num2 = 18;
							}
							else
							{
								pltoTreeView = plotTreeView2;
								num2 = 32;
							}
							continue;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
						{
							PltoTreeView plotTreeView = plotRecapPanel._plotTreeView;
							if (plotTreeView == null)
							{
								pltoTreeView2 = plotTreeView;
								num2 = 25;
							}
							else
							{
								pltoTreeView2 = plotTreeView;
								num2 = 17;
							}
							continue;
						}
						case 32:
							((PltoTreeView)(pltoTreeView)).ReplayAppearAnims();
							goto case 6;
						case 30:
							if (!((PlotRecapPanel)(plotRecapPanel)).UnlockSetUnchanged((HashSet<int>)(hashSet)))
							{
								num2 = 3;
								continue;
							}
							goto IL_036c;
						case 5:
							eTTask = (ETTask<VGame.Model.StoryTreeGraph>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0443;
						case 29:
							plotRecapPanel3 = plotRecapPanel4;
							hashSet2 = new HashSet<int>();
							goto IL_0561;
						case 28:
							{
								plotRecapPanel2._lastRenderedUnlockedIds = lastRenderedUnlockedIds;
								((PlotRecapPanel)(plotRecapPanel)).BindHeader((VGame.Model.StoryTreeGraph)(storyTreeGraph), (HashSet<int>)(hashSet));
								break;
							}
							IL_036c:
							num2 = 23;
							continue;
							IL_0443:
							num2 = 12;
							continue;
							IL_0561:
							lastRenderedUnlockedIds = hashSet2;
							plotRecapPanel2 = plotRecapPanel3;
							num2 = 28;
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
		private struct <RefreshProgressRewardAsync>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPanel <>4__this;

			private int <scriptId>5__2;

			private CPlotProgress <plot>5__3;

			private StoryArchiveProgressData <progressData>5__4;

			private DormitoryComponent <dorm>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						<scriptId>5__2 = plotRecapPanel._scriptId;
						<plot>5__3 = null;
						List<CPlotProgress>.Enumerator enumerator = ((TBPlotProgress)(((Tables)(CfgManager.tables)).TBPlotProgress)).DataList.GetEnumerator();
						try
						{
							ModuleScript moduleScript = default;
							CPlotProgress current = default;
							while (true)
							{
								IL_00ca:
								num2 = 2;
								while (true)
								{
									switch (num2)
									{
									case 1:
										if (((ModuleScript)(moduleScript)).ScriptID == <scriptId>5__2)
										{
											num2 = 0;
											continue;
										}
										break;
									case 0:
										<plot>5__3 = current;
										goto end_IL_0092;
									default:
										current = enumerator.Current;
										moduleScript = ((CPlotProgress)(current)).ModuleSystem as ModuleScript;
										if (moduleScript != null)
										{
											num2 = 1;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num2 = 3;
											continue;
										}
										goto end_IL_0092;
									}
									goto IL_00ca;
									continue;
									end_IL_0092:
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
										goto IL_0169;
									}
									break;
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0169:
								num2 = 0;
							}
						}
						num2 = 13;
					}
					else
					{
						num2 = 1;
					}
					CPlotProgress cPlotProgress3 = default;
					ETTask<bool> eTTask = default;
					Comparison<ProgressTask> comparison = default;
					List<ProgressTask> list3 = default;
					List<ProgressTask> list2 = default;
					object obj6 = default;
					CPlotProgress cPlotProgress2 = default;
					object obj3 = default;
					List<ProgressRewardShowData> list6 = default;
					ref ProgressRewardShowData reference3 = default;
					int curProgress = default;
					ProgressRewardShowData item = default;
					cfg.TaskConf.Reward reward = default;
					ProgressTask current2 = default;
					List<ProgressRewardShowData> list4 = default;
					ref ProgressRewardShowData reference = default;
					cfg.TaskConf.CTaskData cTaskData = default;
					object obj2 = default;
					StoryArchiveProgressData storyArchiveProgressData2 = default;
					int num4 = default;
					while (true)
					{
						object obj5;
						object obj4;
						List<ProgressTask> list8;
						List<ProgressTask> list9;
						Comparison<ProgressTask> comparison2;
						switch (num2)
						{
						case 5:
							if (<scriptId>5__2 != plotRecapPanel._scriptId)
							{
								goto end_IL_017a;
							}
							num2 = 17;
							continue;
						case 3:
							obj5 = null;
							goto IL_0454;
						default:
						{
							<progressData>5__4 = null;
							CPlotProgress cPlotProgress4 = <plot>5__3;
							if (cPlotProgress4 == null)
							{
								cPlotProgress3 = cPlotProgress4;
								num2 = 10;
							}
							else
							{
								cPlotProgress3 = cPlotProgress4;
								num2 = 6;
							}
							continue;
						}
						case 9:
							<dorm>5__5 = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
							eTTask = ((ETTask<bool>)(((DormitoryComponent)(<dorm>5__5)).RefreshStoryArchiveProgress((2), (<scriptId>5__2), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0283;
						case 10:
							obj4 = null;
							goto IL_042a;
						case 16:
							list8 = new List<ProgressTask>(((CPlotProgress)(<plot>5__3)).ProgressTask);
							list9 = list8;
							comparison2 = <>c.<>9__59_0;
							if (comparison2 == null)
							{
								comparison = comparison2;
								list3 = list9;
								list2 = list8;
								num2 = 2;
								continue;
							}
							break;
						case 8:
							<dorm>5__5.PageProgressData.TryGetValue(<scriptId>5__2, out <progressData>5__4);
							goto IL_0383;
						case 14:
							if (obj6 != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_0750;
						case 0:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 8;
								continue;
							}
							goto IL_0383;
						case 17:
							<dorm>5__5 = null;
							goto IL_02ff;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0283;
						case 12:
							obj5 = ((CPlotProgress)(cPlotProgress2)).ProgressTask;
							goto IL_0454;
						case 2:
							list8 = list2;
							list9 = list3;
							comparison2 = (<>c.<>9__59_0 = (ProgressTask a, ProgressTask b) => ((ProgressTask)(a)).Progress.CompareTo(((ProgressTask)(b)).Progress));
							break;
						case 15:
							if (obj3 != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_02ff;
						case 6:
							obj4 = ((CPlotProgress)(cPlotProgress3)).ProgressTask;
							goto IL_042a;
						case 4:
						{
							plotRecapPanel._rewardShows.Clear();
							CPlotProgress cPlotProgress = <plot>5__3;
							if (cPlotProgress == null)
							{
								cPlotProgress2 = cPlotProgress;
								num2 = 3;
							}
							else
							{
								cPlotProgress2 = cPlotProgress;
								num2 = 12;
							}
							continue;
						}
						case 7:
							{
								List<ProgressTask> list = list2;
								list3.Sort(comparison);
								List<ProgressTask>.Enumerator enumerator2 = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0664:
										num2 = 0;
										while (true)
										{
											List<ProgressRewardShowData> list5;
											ref ProgressRewardShowData reference2;
											int num3;
											object obj;
											switch (num2)
											{
											case 0:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_04a1;
												}
												num2 = 8;
												continue;
											case 2:
											{
												List<ProgressRewardShowData> list7 = list6;
												reference3.CurProgress = curProgress;
												item.ItemId = ((cfg.TaskConf.Reward)(reward)).ItemId;
												item.Count = ((cfg.TaskConf.Reward)(reward)).Count;
												item.Status = PlotRecapPanel.GetStoryArchiveTaskStatus((((ProgressTask)(current2)).TaskID), (StoryArchiveProgressData)(<progressData>5__4));
												list7.Add(item);
												break;
											}
											case 3:
												list5 = list4;
												reference2 = ref reference;
												num3 = 0;
												goto IL_06b1;
											case 1:
												if (((cfg.TaskConf.CTaskData)(cTaskData)).RewardList.Count != 0)
												{
													num2 = 5;
													continue;
												}
												break;
											case 4:
												if (obj2 != null)
												{
													num2 = 1;
													continue;
												}
												break;
											case 7:
												list5 = list4;
												reference2 = ref reference;
												num3 = storyArchiveProgressData2.CurProgress;
												goto IL_06b1;
											default:
												current2 = enumerator2.Current;
												cTaskData = ((cfg.TaskConf.TbTaskData)(((Tables)(CfgManager.tables)).TbTaskData)).GetOrDefault((((ProgressTask)(current2)).TaskID));
												if (cTaskData != null)
												{
													num2 = 6;
													continue;
												}
												obj = null;
												goto IL_067f;
											case 6:
												obj = ((cfg.TaskConf.CTaskData)(cTaskData)).RewardList;
												goto IL_067f;
											case 5:
												{
													reward = ((cfg.TaskConf.CTaskData)(cTaskData)).RewardList[0];
													List<ProgressRewardShowData> rewardShows = plotRecapPanel._rewardShows;
													item = new ProgressRewardShowData
													{
														TaskId = ((ProgressTask)(current2)).TaskID,
														Progress = ((ProgressTask)(current2)).Progress
													};
													StoryArchiveProgressData storyArchiveProgressData = <progressData>5__4;
													if (storyArchiveProgressData == null)
													{
														storyArchiveProgressData2 = storyArchiveProgressData;
														reference = ref item;
														list4 = rewardShows;
														num2 = 3;
													}
													else
													{
														storyArchiveProgressData2 = storyArchiveProgressData;
														reference = ref item;
														list4 = rewardShows;
														num2 = 7;
													}
													continue;
												}
												IL_067f:
												obj2 = obj;
												num2 = 4;
												continue;
												IL_06b1:
												curProgress = num3;
												reference3 = ref reference2;
												list6 = list5;
												num2 = 2;
												continue;
											}
											goto IL_0664;
											continue;
											end_IL_04a1:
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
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
								num2 = 0;
								goto IL_0716;
							}
							IL_042a:
							obj3 = obj4;
							num2 = 15;
							continue;
							IL_0283:
							num2 = 0;
							continue;
							IL_02ff:
							num2 = 4;
							continue;
							IL_0454:
							obj6 = obj5;
							num2 = 14;
							continue;
							IL_0750:
							num2 = 2;
							goto IL_0716;
							IL_0716:
							while (true)
							{
								switch (num2)
								{
								default:
									num4 = 0;
									goto IL_0747;
								case 3:
								{
									ProgressRewardShowData value = plotRecapPanel._rewardShows[num4];
									value.NextProgress = plotRecapPanel._rewardShows[num4 + ExprUtility.Xor((-2097817526), (-2097817525))].Progress;
									plotRecapPanel._rewardShows[num4] = value;
									num4 += 1;
									goto IL_0747;
								}
								case 1:
									if (num4 < ExprUtility.Subtract((plotRecapPanel._rewardShows.Count), (1)))
									{
										num2 = 3;
										continue;
									}
									break;
								case 2:
									{
										((YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim>)(plotRecapPanel._rewardLoop)).SetDataRefresh((IList<ProgressRewardShowData>)(plotRecapPanel._rewardShows));
										((PlotRecapPanel)(plotRecapPanel)).RefreshProgressDividerLineVisible();
										goto end_IL_0716;
									}
									IL_0747:
									num2 = 1;
									continue;
								}
								goto IL_0750;
								continue;
								end_IL_0716:
								break;
							}
							goto end_IL_017a;
							IL_0383:
							num2 = 5;
							continue;
						}
						comparison = comparison2;
						list3 = list9;
						list2 = list8;
						num2 = 7;
						continue;
						end_IL_017a:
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
					<plot>5__3 = null;
					<progressData>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<plot>5__3 = null;
				<progressData>5__4 = null;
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
		private struct <ShowPanel>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPanel <>4__this;

			private int <foreverCode>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							<foreverCode>5__2 = ((PanelMgr)(plotRecapPanel.m_PanelMgr)).BanLayerOptionForever();
							eTTask = ((ETTask)(((UIBase)(plotRecapPanel)).PlayByAnimEventShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c7;
						case 5:
							((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)((int)plotRecapPanel._belongSystemType));
							goto IL_010e;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (plotRecapPanel._belongSystemType != ESystemType.Unknown)
							{
								num2 = 5;
								continue;
							}
							goto IL_010e;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c7;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((PanelMgr)(plotRecapPanel.m_PanelMgr)).RecoverLayerOptionForever((<foreverCode>5__2));
								((PanelMgr)(plotRecapPanel.m_PanelMgr)).UnfreezePanelStackManagement();
								break;
							}
							IL_00c7:
							num2 = 0;
							continue;
							IL_010e:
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
		private struct <ShowPanelAndRefreshAsync>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPanel <>4__this;

			private bool <keepViewStateOnReviewReturn>5__2;

			private object <>u__1;

			private ETTask <refreshTask>5__3;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							<keepViewStateOnReviewReturn>5__2 = plotRecapPanel._isReturnFromStoryReview;
							break;
						default:
							if ((uint)num > (uint)ExprUtility.Add((2018297415), (-2018297411)))
							{
								goto IL_0073;
							}
							break;
						}
						break;
						IL_0073:
						num2 = 0;
					}
					try
					{
						num2 = num switch
						{
							0 => 7, 
							3 => 8, 
							2 => 1, 
							1 => 9, 
							4 => 11, 
							_ => 13, 
						};
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 7:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_04d2;
							case 4:
								eTTask = ((ETTask)(((PlotRecapPanel)(plotRecapPanel)).ShowPanel())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_04d2;
							case 3:
								((ETTask)(eTTask)).GetResult();
								eTTask = ((ETTask)(PlotRecapPanel.WaitFramesAsync((3)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 17;
									continue;
								}
								goto IL_040a;
							case 6:
								num = (<>1__state = 4);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 11:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0196;
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_04ba;
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_040a;
							case 15:
								((ETTask)(eTTask)).GetResult();
								eTTask = ((ETTask)(((PlotRecapPanel)(plotRecapPanel)).RefreshContentAsync((plotRecapPanel._scriptId), ((<keepViewStateOnReviewReturn>5__2 ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 14;
									continue;
								}
								goto IL_0239;
							case 5:
								<refreshTask>5__3 = ((PlotRecapPanel)(plotRecapPanel)).RefreshContentAsync((plotRecapPanel._scriptId), ((<keepViewStateOnReviewReturn>5__2 ? ((byte)1) : ((byte)0))) != 0);
								eTTask = ((ETTask)(((PlotRecapPanel)(plotRecapPanel)).ShowPanel())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_04ba;
							default:
								((PlotRecapPanel)(plotRecapPanel)).PrepareCachedViewsBeforeOpen((((byte)(1))) != 0, ((<keepViewStateOnReviewReturn>5__2 ? ((byte)1) : ((byte)0))) != 0);
								num2 = ((plotRecapPanel._scriptType != (Cfg.Cultivation.EScriptType)(1)) ? 5 : 4);
								continue;
							case 14:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 12:
								((ETTask)(eTTask)).GetResult();
								break;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0239;
							case 17:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								((ETTask)(eTTask)).GetResult();
								eTTask = ((ETTask)(<refreshTask>5__3)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_0196;
							case 10:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 16:
								{
									((ETTask)(eTTask)).GetResult();
									<refreshTask>5__3 = null;
									break;
								}
								IL_040a:
								num2 = 15;
								continue;
								IL_04d2:
								num2 = 3;
								continue;
								IL_0239:
								num2 = 12;
								continue;
								IL_04ba:
								num2 = 0;
								continue;
								IL_0196:
								num2 = 16;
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
								plotRecapPanel._isReturnFromStoryReview = (byte)(0) != 0;
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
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
		private struct <ShowPanelAsync>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotRecapPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotRecapPanel plotRecapPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 7);
					ETTask eTTask = default;
					RectTransform rectTransform2 = default;
					GameObject gameObject2 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
						{
							GameObject gameObject = ((UnityEngine.Component)(rectTransform2)).gameObject;
							if ((object)gameObject == null)
							{
								gameObject2 = gameObject;
								num2 = 5;
							}
							else
							{
								gameObject2 = gameObject;
								num2 = 1;
							}
							continue;
						}
						case 1:
							((GameObject)(gameObject2)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto case 4;
						default:
						{
							plotRecapPanel._isReturnFromStoryReview = (byte)(1) != 0;
							((GameObject)(((GameObject)(plotRecapPanel.OwnerGameObject)).gameObject)).SetActive((((byte)(1))) != 0);
							RectTransform rectTransform = ((PlotRecapPanelBase)(plotRecapPanel)).u_ComUI_PlotRecapRectTransform;
							if ((object)rectTransform == null)
							{
								rectTransform2 = rectTransform;
								num2 = 4;
							}
							else
							{
								rectTransform2 = rectTransform;
								num2 = 3;
							}
							continue;
						}
						case 6:
							eTTask = ((ETTask)(((PlotRecapPanel)(plotRecapPanel)).ShowPanelAndRefreshAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0154;
						case 4:
						case 5:
							num2 = 6;
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0154;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((PlotRecapPanel)(plotRecapPanel)).FlushPreExecutionDeferredAsync())).Coroutine();
								break;
							}
							IL_0154:
							num2 = 8;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitFramesAsync>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int frameCount;

			private int <i>5__2;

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
						case 4:
							if (<i>5__2 < frameCount)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0030;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014a;
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_014a;
						default:
							<i>5__2 = 0;
							break;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								int num3 = <i>5__2;
								<i>5__2 = num3 + (1);
								break;
							}
							IL_014a:
							num2 = 5;
							continue;
						}
						num2 = 4;
						continue;
						end_IL_0030:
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

		private static int s_DebugInstanceSeq;

		private bool _playAnyStory;

		private bool _returning;

		private bool _isReturnFromStoryReview;

		private bool _openContentPrepared;

		private bool _deferChildAppearOnOpenTween;

		private const int StoryTreeAppearDelayFrames = 3;

		private int _debugInstanceId;

		private Cfg.Cultivation.EScriptType _scriptType;

		private int _scriptId;

		private int _lastRenderedTreeId;

		private HashSet<int> _lastRenderedUnlockedIds;

		private StoryDetailView _storyDetailView;

		private PltoTreeView _plotTreeView;

		private readonly List<ScriptOption> _scriptOptions = new List<ScriptOption>();

		private bool _dropdownInited;

		private int _lastValidDropdownIndex;

		private readonly List<ProgressRewardShowData> _rewardShows = new List<ProgressRewardShowData>();

		private YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim> _rewardLoop;

		private ESystemType _belongSystemType;

		public override EPanelOption PanelOption => (EPanelOption)36;

		protected override void Initialize()
		{
			int num = 0;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 2;
					continue;
				case 1:
					((EventDispatcherComponent)(((Entity)(scene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PlotRecapPlayReviewStory>)(new Action<Evt_PlotRecapPlayReviewStory>(OnPlayReviewStory)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 3;
				case 2:
					_rewardLoop = new YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim>(((PlotRecapPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, RewardItemRenderer);
					((YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim>)(_rewardLoop)).CanDrag = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				}
				_debugInstanceId = (s_DebugInstanceSeq += 1);
				((Panel_Back)(((PlotRecapPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)((System.Action)(() =>
				{
					((ETTask)(((PlotRecapPanel)(this)).BackAsync())).Coroutine();
				})));
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 3;
				}
				else
				{
					scene = clientScene;
					num = 1;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 3;
			PlotRecapComponent plotRecapComponent = default;
			Scene scene4 = default;
			Scene scene2 = default;
			Scene scene3 = default;
			while (true)
			{
				Scene scene;
				switch (num)
				{
				case 1:
					plotRecapComponent = ((Entity)(scene4)).PlotRecapComp();
					if (plotRecapComponent != null)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					scene = scene2;
					break;
				case 4:
					((PlotRecapComponent)(plotRecapComponent)).ClearOssEnterChannel();
					return;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					Scene clientScene2 = YIUIComponent.ClientScene;
					if (clientScene2 == null)
					{
						scene3 = clientScene2;
						scene2 = clientScene;
						num = 0;
					}
					else
					{
						scene3 = clientScene2;
						scene2 = clientScene;
						num = 2;
					}
					continue;
				}
				case 2:
					scene = scene2;
					((EventDispatcherComponent)(((Entity)(scene3)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PlotRecapPlayReviewStory>)(new Action<Evt_PlotRecapPlayReviewStory>(OnPlayReviewStory)));
					break;
				}
				scene4 = scene;
				num = 1;
			}
		}

		protected override void OnClose()
		{
			((PlotRecapPanel)(this)).HideOtherViewImmediate((BaseView)(_plotTreeView));
			((PlotRecapPanel)(this)).HideOtherViewImmediate((BaseView)(_storyDetailView));
			u_CurrentOpenView = null;
			_playAnyStory = (byte)(0) != 0;
			_returning = (byte)(0) != 0;
			_isReturnFromStoryReview = (byte)(0) != 0;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__26))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__27))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			_belongSystemType = ((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).CurSystemTypeDomain;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__29))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BackAsync>d__30))]
		private unsafe ETTask BackAsync()
		{
			<BackAsync>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnPlayReviewStory(Evt_PlotRecapPlayReviewStory evt)
		{
			((ETTask)(((PlotRecapPanel)(this)).PlayReviewStory((evt.StoryId), (evt.BranchId), (Func<ETTask>)(evt.ClosePopupCallback)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayReviewStory>d__32))]
		private unsafe ETTask PlayReviewStory(int storyId, int branchId = -1, Func<ETTask> closePopup = null)
		{
			<PlayReviewStory>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.storyId = storyId;
			obj.branchId = branchId;
			obj.closePopup = closePopup;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HidePanelAsync>d__33))]
		public unsafe ETTask HidePanelAsync()
		{
			<HidePanelAsync>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowPanelAsync>d__34))]
		private unsafe ETTask ShowPanelAsync()
		{
			<ShowPanelAsync>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<FlushPreExecutionDeferredAsync>d__35))]
		private unsafe ETTask FlushPreExecutionDeferredAsync()
		{
			<FlushPreExecutionDeferredAsync>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowPanelAndRefreshAsync>d__36))]
		private unsafe ETTask ShowPanelAndRefreshAsync()
		{
			<ShowPanelAndRefreshAsync>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitFramesAsync>d__37))]
		private unsafe static ETTask WaitFramesAsync(int frameCount)
		{
			<WaitFramesAsync>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.frameCount = frameCount;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HidePanel>d__38))]
		public unsafe ETTask HidePanel()
		{
			<HidePanel>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowPanel>d__39))]
		public unsafe ETTask ShowPanel()
		{
			<ShowPanel>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenViewAndRenderAsync>d__40))]
		private unsafe ETTask OpenViewAndRenderAsync(VGame.Model.StoryTreeGraph graph, HashSet<int> unlockedIds, bool reuse, bool deferAppearOnOpenTween = false)
		{
			<OpenViewAndRenderAsync>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.graph = graph;
			obj.unlockedIds = unlockedIds;
			obj.reuse = reuse;
			obj.deferAppearOnOpenTween = deferAppearOnOpenTween;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PrepareCachedViewsBeforeOpen(bool reuse, bool keepViewState = false)
		{
			int num = 14;
			StoryDetailView storyDetailView = default;
			StoryDetailView storyDetailView5 = default;
			PltoTreeView pltoTreeView3 = default;
			PltoTreeView pltoTreeView4 = default;
			PltoTreeView pltoTreeView2 = default;
			StoryDetailView storyDetailView2 = default;
			PltoTreeView pltoTreeView = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					((PlotRecapPanel)(this)).HideOtherViewImmediate((BaseView)(_storyDetailView));
					StoryDetailView storyDetailView6 = _storyDetailView;
					if (storyDetailView6 == null)
					{
						storyDetailView = storyDetailView6;
						num = 15;
					}
					else
					{
						storyDetailView = storyDetailView6;
						num = 13;
					}
					break;
				}
				case 6:
					if (_scriptType == (Cfg.Cultivation.EScriptType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					return;
				case 11:
					if (reuse)
					{
						if (keepViewState)
						{
							return;
						}
						num = 0;
					}
					else
					{
						num = 3;
					}
					break;
				default:
					num = ((_scriptType != Cfg.Cultivation.EScriptType.Cultivation) ? 6 : 18);
					break;
				case 5:
					((StoryDetailView)(storyDetailView5)).HideContentRootForCache();
					return;
				case 16:
					if (reuse)
					{
						if (keepViewState)
						{
							return;
						}
						num = 21;
					}
					else
					{
						num = 2;
					}
					break;
				case 8:
					return;
				case 21:
				{
					StoryDetailView storyDetailView4 = _storyDetailView;
					if (storyDetailView4 == null)
					{
						storyDetailView5 = storyDetailView4;
						num = 10;
					}
					else
					{
						storyDetailView5 = storyDetailView4;
						num = 5;
					}
					break;
				}
				case 9:
					((PltoTreeView)(pltoTreeView3)).ClearCachedContent();
					return;
				case 13:
					((StoryDetailView)(storyDetailView)).ClearCachedContent();
					goto case 15;
				case 22:
				{
					PltoTreeView plotTreeView4 = _plotTreeView;
					if (plotTreeView4 == null)
					{
						pltoTreeView4 = plotTreeView4;
						num = 11;
					}
					else
					{
						pltoTreeView4 = plotTreeView4;
						num = 17;
					}
					break;
				}
				case 4:
					return;
				case 0:
				{
					PltoTreeView plotTreeView3 = _plotTreeView;
					if (plotTreeView3 == null)
					{
						pltoTreeView2 = plotTreeView3;
						num = 19;
					}
					else
					{
						pltoTreeView2 = plotTreeView3;
						num = 12;
					}
					break;
				}
				case 15:
					if (!keepViewState)
					{
						num = 22;
						break;
					}
					goto case 11;
				case 2:
				{
					StoryDetailView storyDetailView3 = _storyDetailView;
					if (storyDetailView3 == null)
					{
						storyDetailView2 = storyDetailView3;
						num = 4;
					}
					else
					{
						storyDetailView2 = storyDetailView3;
						num = 7;
					}
					break;
				}
				case 10:
					return;
				case 20:
					((PltoTreeView)(pltoTreeView)).ClearCachedContent();
					goto case 16;
				case 17:
					((PltoTreeView)(pltoTreeView4)).ResetScale();
					goto case 11;
				case 7:
					((StoryDetailView)(storyDetailView2)).ClearCachedContent();
					return;
				case 19:
					return;
				case 3:
				{
					PltoTreeView plotTreeView2 = _plotTreeView;
					if (plotTreeView2 == null)
					{
						pltoTreeView3 = plotTreeView2;
						num = 8;
					}
					else
					{
						pltoTreeView3 = plotTreeView2;
						num = 9;
					}
					break;
				}
				case 12:
					((PltoTreeView)(pltoTreeView2)).PrepareMaskedForReplayAppear();
					return;
				case 18:
				{
					((PlotRecapPanel)(this)).HideOtherViewImmediate((BaseView)(_plotTreeView));
					PltoTreeView plotTreeView = _plotTreeView;
					if (plotTreeView == null)
					{
						pltoTreeView = plotTreeView;
						num = 16;
					}
					else
					{
						pltoTreeView = plotTreeView;
						num = 20;
					}
					break;
				}
				}
			}
		}

		private bool ShouldReuseCachedView(int scriptId)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					if (scriptId > 0)
					{
						num = 10;
						break;
					}
					goto IL_0092;
				case 4:
					num = ((_plotTreeView != null) ? 7 : 6);
					break;
				case 11:
					return ((StoryDetailView)(_storyDetailView)).HasCachedContent;
				case 10:
					if (scriptId == _lastRenderedTreeId)
					{
						num = 8;
						break;
					}
					goto IL_0092;
				case 7:
					return ((PltoTreeView)(_plotTreeView)).HasCachedContent;
				case 8:
					num = ((_scriptType == Cfg.Cultivation.EScriptType.Cultivation) ? 5 : 9);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 5:
					num = ((_storyDetailView != null) ? 11 : 1);
					break;
				case 9:
					num = ((_scriptType == (Cfg.Cultivation.EScriptType)(1)) ? 4 : 0);
					break;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_0092:
					num = 2;
					break;
				}
			}
		}

		private bool UnlockSetUnchanged(HashSet<int> curIds)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((HashSet<int>)(_lastRenderedUnlockedIds)).SetEquals((IEnumerable<int>)(curIds));
				case 1:
					return (byte)(0) != 0;
				}
				num = ((_lastRenderedUnlockedIds == null || curIds == null) ? 1 : 0);
			}
		}

		private void HideOtherViewImmediate(BaseView other)
		{
			if (other == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((UIBase)(other)).SetActive((((byte)(0))) != 0);
					if (u_CurrentOpenView == other)
					{
						break;
					}
					return;
				case 0:
					u_CurrentOpenView = null;
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__45))]
		public unsafe ETTask<bool> OnOpen(int p1, Cfg.Cultivation.EScriptType p2)
		{
			<OnOpen>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<InitDropdownAsync>d__46))]
		private unsafe ETTask InitDropdownAsync()
		{
			<InitDropdownAsync>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnDropdownChanged(int index)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (index >= _scriptOptions.Count)
					{
						return;
					}
					num = 4;
					break;
				case 2:
				{
					((TMP_Dropdown)(((VGame.YIUI.PlotRecap.Item_DropdownMenuBase)(((PlotRecapPanelBase)(this)).u_UIItem_DropdownMenu)).u_ComDropdownMenu)).SetValueWithoutNotify((_lastValidDropdownIndex));
					string text = Lang.GetText((300913), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((157212879));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					num = (((PlotRecapPanel)(this)).IsScriptUnlocked((index)) ? 1 : 2);
					break;
				default:
					if (index < 0)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					_lastValidDropdownIndex = index;
					_scriptId = _scriptOptions[index].ScriptId;
					((ETTask)(((PlotRecapPanel)(this)).RefreshAfterSwitchAsync((_scriptId)))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshAfterSwitchAsync>d__48))]
		private unsafe ETTask RefreshAfterSwitchAsync(int scriptId)
		{
			<RefreshAfterSwitchAsync>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scriptId = scriptId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool IsScriptUnlocked(int index)
		{
						goto __obf_state_375_default;
			__obf_state_375_2:
				if (index >= _scriptOptions.Count)
				{
					goto IL_0062;
				}
				goto __obf_state_375_0;
			__obf_state_375_default:
				if (index >= 0)
				{
					goto __obf_state_375_2;
				}
				goto IL_0062;
			__obf_state_375_1:
				return (byte)(0) != 0;
			__obf_state_375_0:
				{
					return _scriptOptions[index].Unlocked;
				}
			IL_0062:
				goto __obf_state_375_1;


		}

		private string BuildScriptName(int scriptId)
		{
			int num = 1;
			string text;
			while (true)
			{
				switch (num)
				{
				default:
					text = CultivationViewUtil.GetScriptName((scriptId));
					if (string.IsNullOrEmpty(text))
					{
						goto IL_003e;
					}
					break;
				case 0:
					text = scriptId.ToString();
					break;
				}
				break;
				IL_003e:
				num = 0;
			}
			return text;
		}

		[AsyncStateMachine(typeof(<RefreshContentAsync>d__51))]
		public unsafe ETTask RefreshContentAsync(int scriptId, bool keepViewState = false)
		{
			<RefreshContentAsync>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scriptId = scriptId;
			obj.keepViewState = keepViewState;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void BindHeader(VGame.Model.StoryTreeGraph graph, HashSet<int> unlockedIds)
		{
			List<StoryRefNode> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((TMP_Text)(((PlotRecapPanelBase)(this)).u_ComStoryName)).text = (string)(((PlotRecapPanel)(this)).BuildScriptName((_scriptId)));
					goto IL_00a1;
				case 0:
					list = ((PlotRecapPanel)(this)).CollectSortedStoryNodes((VGame.Model.StoryTreeGraph)(graph));
					num2 = 0;
					if (unlockedIds != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					if ((UnityEngine.Object)(((PlotRecapPanelBase)(this)).u_ComStoryName) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					goto IL_00a1;
				case 3:
					{
						List<StoryRefNode>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0105:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
									{
										StoryRefNode current = enumerator.Current;
										if (((HashSet<int>)(unlockedIds)).Contains((current.storyId)))
										{
											num = 1;
											continue;
										}
										break;
									}
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00bd;
										}
										num = 2;
										continue;
									case 1:
										num2 += 1;
										break;
									}
									goto IL_0105;
									continue;
									end_IL_00bd:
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
					IL_00a1:
					num = 0;
					continue;
				}
				break;
			}
			num = 3;
						goto __obf_state_376_1;
			__obf_state_376_1:
				((TMP_Text)(((PlotRecapPanelBase)(this)).u_ComStoryProgressDen)).text = (string)(list.Count.ToString());
				return;
			__obf_state_376_0:
				((TMP_Text)(((PlotRecapPanelBase)(this)).u_ComStoryProgressNum)).text = (string)(num2.ToString());
				goto IL_0177;
			__obf_state_376_default:
				if ((UnityEngine.Object)(((PlotRecapPanelBase)(this)).u_ComStoryProgressNum) != (UnityEngine.Object)(null))
				{
					goto __obf_state_376_0;
				}
				goto IL_0177;
			__obf_state_376_2:
				{
					if ((UnityEngine.Object)(((PlotRecapPanelBase)(this)).u_ComStoryProgressDen) != (UnityEngine.Object)(null))
					{
						goto __obf_state_376_1;
					}
					return;
				}
			IL_0177:
				goto __obf_state_376_2;


		}

		private void ClearProgress()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(((PlotRecapPanelBase)(this)).u_ComStoryProgressDen) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((TMP_Text)(((PlotRecapPanelBase)(this)).u_ComStoryProgressNum)).text = (string)("0");
					break;
				case 2:
					((TMP_Text)(((PlotRecapPanelBase)(this)).u_ComStoryProgressDen)).text = (string)("0");
					return;
				default:
					if ((UnityEngine.Object)(((PlotRecapPanelBase)(this)).u_ComStoryProgressNum) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 1;
			}
		}

		private List<StoryRefNode> CollectSortedStoryNodes(VGame.Model.StoryTreeGraph graph)
		{
			int num = 2;
			List<StoryRefNode> list = default;
			object obj2 = default;
			StoryRefNode storyRefNode = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = ((Graph)(graph)).allNodes;
					goto IL_005e;
				default:
					list = new List<StoryRefNode>();
					if (graph != null)
					{
						num = 1;
						break;
					}
					obj = null;
					goto IL_005e;
				case 0:
					if (obj2 != null)
					{
						num = 3;
						break;
					}
					return list;
				case 3:
					{
						List<Node>.Enumerator enumerator = ((Graph)(graph)).allNodes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00a5:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (storyRefNode.storyId > 0)
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0083;
										}
										num = 3;
										continue;
									case 2:
										list.Add(storyRefNode);
										break;
									default:
										storyRefNode = enumerator.Current as StoryRefNode;
										if (storyRefNode != null)
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_00a5;
									continue;
									end_IL_0083:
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
						default:
							list.Sort(default(StoryRefNodeComparer));
							return list;
						}
					}
					IL_005e:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		private HashSet<int> BuildFakeUnlockedIds(VGame.Model.StoryTreeGraph graph)
		{
			switch (0)
			{
			default:
			{
				HashSet<int> hashSet = new HashSet<int>();
				List<StoryRefNode> list = ((PlotRecapPanel)(this)).CollectSortedStoryNodes((VGame.Model.StoryTreeGraph)(graph));
				int num = 0;
				int num2 = -2147483648;
				List<StoryRefNode>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					StoryRefNode current = default;
					while (true)
					{
						IL_010a:
						int num3 = 2;
						while (true)
						{
							switch (num3)
							{
							case 1:
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num3 = 0;
									continue;
								}
								goto end_IL_0053;
							default:
								current = enumerator.Current;
								if (current.StoryLevel != num2)
								{
									num3 = 3;
									continue;
								}
								goto IL_0070;
							case 4:
								if (num > 2)
								{
									goto end_IL_0053;
								}
								num3 = 1;
								continue;
							case 3:
								{
									num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525))));
									num2 = current.StoryLevel;
									goto IL_0070;
								}
								IL_0070:
								num3 = 4;
								continue;
							}
							((HashSet<int>)(hashSet)).Add((current.storyId));
							goto IL_010a;
							continue;
							end_IL_0053:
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
				return hashSet;
			}
			}
		}

		private HashSet<int> GetUnlockedStoryIds(int storyTreeId)
		{
			int num = 0;
			PlotRecapComponent plotRecapComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Warning((string)("[PlotRecapPanel] PlotRecapComponent 为空，按空集处理"));
					return new HashSet<int>();
				default:
					plotRecapComponent = ((Entity)(YIUIComponent.ClientScene)).PlotRecapComp();
					num = ((plotRecapComponent == null) ? 2 : 1);
					break;
				case 1:
					return ((PlotRecapComponent)(plotRecapComponent)).GetCachedUnlockedStoryIds((storyTreeId));
				}
			}
		}

		private void RewardItemRenderer(int index, ProgressRewardShowData data, Item_CommonAwardClaim item, bool select)
		{
			((Item_CommonAwardClaim)(item)).SetRewardClickHandler((Action<ProgressRewardShowData>)(new Action<ProgressRewardShowData>(OnProgressRewardClaim)));
			((Item_CommonAwardClaim)(item)).UpdateData((data), (((index == _rewardShows.Count - ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<RefreshProgressRewardAsync>d__59))]
		private unsafe ETTask RefreshProgressRewardAsync()
		{
			<RefreshProgressRewardAsync>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnProgressRewardClaim(ProgressRewardShowData data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (data.Status != (EProgressRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((PlotRecapPanel)(this)).ClaimStoryArchiveRewardAsync((data)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<ClaimStoryArchiveRewardAsync>d__61))]
		private unsafe ETTask ClaimStoryArchiveRewardAsync(ProgressRewardShowData data)
		{
			<ClaimStoryArchiveRewardAsync>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshProgressDividerLineVisible()
		{
			int num = 4;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((_rewardShows[num2].Count <= ExprUtility.Multiply((-1691519837), (0))) ? 5 : 6);
					break;
				case 6:
					flag = (byte)(1) != 0;
					goto IL_00dc;
				case 0:
					if (num2 >= _rewardShows.Count)
					{
						goto IL_00dc;
					}
					num = 3;
					break;
				case 2:
					flag = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002d;
				case 5:
					num2 += 1;
					goto IL_002d;
				default:
					if (!(UnityEngine.Object)(((PlotRecapPanelBase)(this)).u_ComImg_lineRectTransform) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 1:
					{
						((GameObject)(((UnityEngine.Component)(((PlotRecapPanelBase)(this)).u_ComImg_lineRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00dc:
					num = 1;
					break;
					IL_002d:
					num = 0;
					break;
				}
			}
		}

		private static EProgressRewardStatus GetStoryArchiveTaskStatus(int taskId, StoryArchiveProgressData progressData)
		{
			object obj = progressData?.TaskStatusMap;
			int num = 1;
			EnumTaskStatusType enumTaskStatusType = default;
			int value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (obj != null)
					{
						num = 6;
						break;
					}
					goto IL_00a3;
				case 2:
					enumTaskStatusType = (EnumTaskStatusType)value;
					num = ((enumTaskStatusType != (EnumTaskStatusType)(1)) ? 5 : 3);
					break;
				case 6:
					if (progressData.TaskStatusMap.TryGetValue(taskId, out value))
					{
						num = 2;
						break;
					}
					goto IL_00a3;
				case 3:
					return (EProgressRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525));
				case 5:
					if (enumTaskStatusType != (EnumTaskStatusType)2)
					{
						num = 4;
						break;
					}
					return (EProgressRewardStatus)2;
				case 0:
					return (EProgressRewardStatus)(0);
				case 4:
					{
						return (EProgressRewardStatus)ExprUtility.Multiply((-1691519837), (0));
					}
					IL_00a3:
					num = 0;
					break;
				}
			}
		}
	}
}
