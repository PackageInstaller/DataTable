namespace VGame.YIUI.DormStory
{
	[PanelEvent]
	public class DormStoryPanel : DormStoryPanelBase, IYIUIOpen<cfg.ip_character.IPCharacterEnum>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct ProgressTaskComparer : IComparer<ProgressTask>
		{
			public int Compare(ProgressTask x, ProgressTask y)
			{
				return ((ProgressTask)(x)).Progress.CompareTo(((ProgressTask)(y)).Progress);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClaimStoryArchiveRewardAsync>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ProgressRewardShowData data;

			public DormStoryPanel <>4__this;

			private DormitoryComponent <dorm>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormStoryPanel dormStoryPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 1, 
						2 => 0, 
						0 => 11, 
						_ => 12, 
					};
					ZoneStoryArchiveTaskRewardResp zoneStoryArchiveTaskRewardResp = default;
					ETTask<ZoneStoryArchiveTaskRewardResp> eTTask3 = default;
					ETTask eTTask = default;
					StoryArchiveProgressData value = default;
					while (true)
					{
						switch (num2)
						{
						case 14:
							if (((ZoneStoryArchiveTaskRewardResp)(zoneStoryArchiveTaskRewardResp)).AwardNotify != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_02a7;
						default:
							<dorm>5__2 = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
							eTTask3 = ((ETTask<ZoneStoryArchiveTaskRewardResp>)(((DormitoryComponent)(<dorm>5__2)).RequestStoryArchiveTaskReward((data.TaskId)))).GetAwaiter();
							if (!((ETTask<ZoneStoryArchiveTaskRewardResp>)(eTTask3)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_01f9;
						case 11:
							eTTask3 = (ETTask<ZoneStoryArchiveTaskRewardResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f9;
						case 4:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto IL_02a7;
						case 9:
						{
							int key = ((DormStoryPanel)(dormStoryPanel)).ProgressCacheKey((EDormStoryTabType)((int)dormStoryPanel._currentTabType));
							if (<dorm>5__2.PageProgressData.TryGetValue(key, out value))
							{
								num2 = 5;
								continue;
							}
							goto IL_01b3;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03ca;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028f;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((DormStoryPanel)(dormStoryPanel)).RefreshRewardListFromCache();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_028f;
						case 13:
							zoneStoryArchiveTaskRewardResp = ((ETTask<ZoneStoryArchiveTaskRewardResp>)(eTTask3)).GetResult();
							if (zoneStoryArchiveTaskRewardResp == null)
							{
								break;
							}
							num2 = 9;
							continue;
						case 2:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowAwardNotifyUI evt_ShowAwardNotifyUI = new Evt_ShowAwardNotifyUI
							{
								AwardItems = ((AwardNotify)(((ZoneStoryArchiveTaskRewardResp)(zoneStoryArchiveTaskRewardResp)).AwardNotify)).AwardItem
							};
							TraceRt.ViewEnter((378961560));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowAwardNotifyUI));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_03ca;
						}
						case 5:
							value.TaskStatusMap[data.TaskId] = ((ZoneStoryArchiveTaskRewardResp)(zoneStoryArchiveTaskRewardResp)).TaskStatus;
							goto IL_01b3;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02a7:
							num2 = 6;
							continue;
							IL_01f9:
							num2 = 13;
							continue;
							IL_028f:
							num2 = 3;
							continue;
							IL_03ca:
							num2 = 8;
							continue;
							IL_01b3:
							num2 = 14;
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<dorm>5__2 = null;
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
		private struct <HideForReviewPlay>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormStoryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormStoryPanel dormStoryPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0131;
						case 1:
							dormStoryPanel._hiddenForReview = (byte)(1) != 0;
							((DormStoryPanel)(dormStoryPanel)).SetActiveForReview((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0131;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (dormStoryPanel._hiddenForReview)
							{
								break;
							}
							num2 = 1;
							continue;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0131:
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
		private struct <InitTabs>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormStoryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormStoryPanel dormStoryPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00be;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							dormStoryPanel._contentEmpty = (byte)(0) != 0;
							((DormStoryPanel)(dormStoryPanel)).ShowEmptyNode((((byte)(0))) != 0);
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<DormStoryTabConfig>)(new List<DormStoryTabConfig>(dormStoryPanel._tabConfigs)), (PooledUIElementCollection<TabItem>)(dormStoryPanel._tabItems), (Action<DormStoryTabConfig, TabItem, int>)(new Action<DormStoryTabConfig, TabItem, int>(dormStoryPanel.SetTabItemData)), (RectTransform)(((DormStoryPanelBase)(dormStoryPanel)).u_ComContentYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00be;
						case 0:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_00be:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormStoryPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <task>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormStoryPanel dormStoryPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<task>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 3 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0214;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((UIAnimationAdapter)(((DormStoryPanelBase)(dormStoryPanel)).u_ComUIAnimationAdapter)).Play((string)("UI_DormStoryPanel_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0));
								list.Add(((UIAnimationAdapter)(((DormStoryPanelBase)(dormStoryPanel)).u_ComUIAnimationAdapter_1)).Play((string)("UI_commonCircleBlueDecoBg_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								list.Add(((DormStoryPanel)(dormStoryPanel)).PlayProgressAndAwardsHide());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0214;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0214:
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
								((IDisposable)<task>5__2/*cast due to constrained. prefix*/).Dispose();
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<task>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<task>5__2 = default;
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
		private struct <OnOpen>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DormStoryPanel <>4__this;

			public cfg.ip_character.IPCharacterEnum ip;

			private int <preloadVersion>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormStoryPanel dormStoryPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 8 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_017a;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0390;
						case 6:
							((ETTask)(eTTask)).GetResult();
							dormStoryPanel._ignoreTabSwitch = (byte)(0) != 0;
							if (dormStoryPanel._tabItems != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0384;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 9 : 10);
							continue;
						case 5:
							dormStoryPanel._contentEmpty = (byte)(0) != 0;
							((DormStoryPanel)(dormStoryPanel)).ShowEmptyNode((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((TabItem)(((PooledUIElementCollection<TabItem>)(dormStoryPanel._tabItems))[(0)])).SelectWithoutNotify();
							((ToggleGroup)(((DormStoryPanelBase)(dormStoryPanel)).u_ComContentToggleGroup)).allowSwitchOff = (((byte)(0))) != 0;
							((DormitoryComponent)(((Entity)(YIUIComponent.ClientScene)).DormitoryComp())).PrefetchDormStoryCache((cfg.ip_character.IPCharacterEnum)((int)ip));
							<preloadVersion>5__2 = (dormStoryPanel._otherViewPreloadVersion = ExprUtility.Add((dormStoryPanel._otherViewPreloadVersion), (ExprUtility.Xor((-2097817526), (-2097817525)))));
							eTTask = ((ETTask)(((DormStoryPanel)(dormStoryPanel)).SwitchViewAaync((EDormStoryTabType)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_017a;
						case 1:
							if (((PooledUIElementCollection<TabItem>)(dormStoryPanel._tabItems)).Count == 0)
							{
								goto IL_0384;
							}
							num2 = 5;
							continue;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							dormStoryPanel._ipCharacterEnum = ip;
							dormStoryPanel._component.CurrentIP = ip;
							dormStoryPanel._ignoreTabSwitch = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							dormStoryPanel._progressReady = (byte)(0) != 0;
							((DormStoryPanel)(dormStoryPanel)).SetProgressVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							eTTask = ((ETTask)(((DormStoryPanel)(dormStoryPanel)).InitTabs())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0390;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((DormStoryPanel)(dormStoryPanel)).PreloadOtherStoryViews((<preloadVersion>5__2)))).Coroutine();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0384:
							num2 = 3;
							continue;
							IL_0390:
							num2 = 6;
							continue;
							IL_017a:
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
		private struct <OnOpen>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DormStoryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormStoryPanel dormStoryPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((DormStoryPanel)(dormStoryPanel)).InitTabs())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b0;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00b0:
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
		private struct <OnOpenTween>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormStoryPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <task>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormStoryPanel dormStoryPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<task>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 1 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0097;
							case 3:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((UIAnimationAdapter)(((DormStoryPanelBase)(dormStoryPanel)).u_ComUIAnimationAdapter)).Play((string)("UI_DormStoryPanel_Show"), (((byte)(1))) != 0, (0), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0));
								list.Add(((UIAnimationAdapter)(((DormStoryPanelBase)(dormStoryPanel)).u_ComUIAnimationAdapter_1)).Play((string)("UI_commonCircleBlueDecoBg_Show"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0097;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									((ETTask)(((UIAnimationAdapter)(((DormStoryPanelBase)(dormStoryPanel)).u_ComUIAnimationAdapter)).Play((string)("UI_DormStoryPanel_Loop"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
									((ETTask)(((UIAnimationAdapter)(((DormStoryPanelBase)(dormStoryPanel)).u_ComUIAnimationAdapter_1)).Play((string)("UI_commonCircleBlueDecoBg_Loop"), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
									break;
								}
								IL_0097:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)<task>5__2/*cast due to constrained. prefix*/).Dispose();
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
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<task>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<task>5__2 = default;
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
		private struct <PlayProgressAndAwardsHide>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormStoryPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <task>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormStoryPanel dormStoryPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<task>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 3 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01bd;
							default:
								list.Add(((UIAnimationAdapter)(((DormStoryPanelBase)(dormStoryPanel)).u_ComUIAnimationAdapter_2)).Play((string)("UI_DormStoryPanel_NodeProgress_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0));
								((DormStoryPanel)(dormStoryPanel)).AddAwardItemAnimTasks((List<ETTask>)(list), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_01bd;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01bd:
								num2 = 2;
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
								((IDisposable)<task>5__2/*cast due to constrained. prefix*/).Dispose();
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<task>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<task>5__2 = default;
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
		private struct <PlayProgressAndAwardsShow>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormStoryPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <task>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormStoryPanel dormStoryPanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<task>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 3 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_009b;
							default:
								list.Add(((UIAnimationAdapter)(((DormStoryPanelBase)(dormStoryPanel)).u_ComUIAnimationAdapter_2)).Play((string)("UI_DormStoryPanel_NodeProgress_Show"), (((byte)(1))) != 0, (0), (((byte)(1))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0));
								((DormStoryPanel)(dormStoryPanel)).AddAwardItemAnimTasks((List<ETTask>)(list), (((byte)(1))) != 0);
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_009b;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_009b:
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
							default:
								if (num < 0)
								{
									goto IL_01ff;
								}
								break;
							case 0:
								((IDisposable)<task>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01ff:
							num2 = 0;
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
					<task>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<task>5__2 = default;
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
		private struct <PreloadOtherStoryViews>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormStoryPanel <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormStoryPanel dormStoryPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 8, 
						0 => 1, 
						1 => 2, 
						_ => 0, 
					};
					ETTask<ScoreLineView> eTTask3 = default;
					ETTask<MemoryFragView> eTTask2 = default;
					ETTask<StageView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask3 = ((ETTask<ScoreLineView>)(((BasePanel)(dormStoryPanel)).GetView<ScoreLineView>())).GetAwaiter();
							if (!((ETTask<ScoreLineView>)(eTTask3)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0132;
						case 11:
							eTTask2 = ((ETTask<MemoryFragView>)(((BasePanel)(dormStoryPanel)).GetView<MemoryFragView>())).GetAwaiter();
							if (!((ETTask<MemoryFragView>)(eTTask2)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_02bc;
						case 1:
							eTTask3 = (ETTask<ScoreLineView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0132;
						case 4:
							eTTask = ((ETTask<StageView>)(((BasePanel)(dormStoryPanel)).GetView<StageView>())).GetAwaiter();
							if (!((ETTask<StageView>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_01c5;
						case 6:
							((ETTask<ScoreLineView>)(eTTask3)).GetResult();
							if (version == dormStoryPanel._otherViewPreloadVersion)
							{
								num2 = 11;
								continue;
							}
							break;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							eTTask2 = (ETTask<MemoryFragView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02bc;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 3:
							((ETTask<MemoryFragView>)(eTTask2)).GetResult();
							if (version == dormStoryPanel._otherViewPreloadVersion)
							{
								num2 = 4;
								continue;
							}
							break;
						case 8:
							eTTask = (ETTask<StageView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c5;
						case 9:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								((ETTask<StageView>)(eTTask)).GetResult();
								break;
							}
							IL_0132:
							num2 = 6;
							continue;
							IL_02bc:
							num2 = 3;
							continue;
							IL_01c5:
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
		private struct <ShowAfterReviewPlay>d__66 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormStoryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormStoryPanel dormStoryPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((DormStoryPanel)(dormStoryPanel)).SetActiveForReview((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							dormStoryPanel._hiddenForReview = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00a6;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a6;
						default:
							if (dormStoryPanel._hiddenForReview)
							{
								num2 = 0;
								continue;
							}
							break;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a6:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SwitchViewAaync>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormStoryPanel <>4__this;

			public EDormStoryTabType tabType;

			private int <showVersion>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormStoryPanel dormStoryPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 33, 
						4 => 6, 
						1 => 5, 
						3 => 22, 
						0 => 30, 
						_ => 42, 
					};
					ETTask eTTask = default;
					ETTask<ScoreLineView> eTTask3 = default;
					ETTask<StageView> eTTask5 = default;
					StageView stageView = default;
					bool flag = default;
					int num9 = default;
					StoryView storyView = default;
					MemoryFragView memoryFragView = default;
					ETTask<MemoryFragView> eTTask2 = default;
					ScoreLineView scoreLineView = default;
					int num10 = default;
					int num4 = default;
					ETTask<StoryView> eTTask4 = default;
					DormitoryComponent dormitoryComponent = default;
					int num8 = default;
					while (true)
					{
						int num7;
						int num3;
						int num6;
						int num5;
						switch (num2)
						{
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto IL_03bb;
						case 4:
							num = (<>1__state = 2);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						case 30:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03c7;
						case 16:
							num = (<>1__state = 4);
							<>u__1 = eTTask5;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask5, ref this);
							return;
						case 28:
							num7 = (((StageView)(stageView)).HasContent ? 1 : 0);
							break;
						case 31:
							flag = (byte)num9 != 0;
							goto IL_0752;
						case 18:
							eTTask5 = ((ETTask<StageView>)(((BasePanel)(dormStoryPanel)).OpenViewAsync<StageView, cfg.ip_character.IPCharacterEnum>((cfg.ip_character.IPCharacterEnum)((int)dormStoryPanel._ipCharacterEnum)))).GetAwaiter();
							if (!((ETTask<StageView>)(eTTask5)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_05fe;
						case 27:
							num2 = (ScoreLineView.HasScoreLine((cfg.ip_character.IPCharacterEnum)((int)dormStoryPanel._ipCharacterEnum)) ? 25 : 39);
							continue;
						case 33:
							eTTask3 = (ETTask<ScoreLineView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0397;
						case 37:
							num3 = (((VGame.YIUI.DormStory.StoryView)(storyView)).HasContent ? 1 : 0);
							goto IL_08dc;
						case 25:
							eTTask3 = ((ETTask<ScoreLineView>)(((BasePanel)(dormStoryPanel)).OpenViewAsync<ScoreLineView, cfg.ip_character.IPCharacterEnum>((cfg.ip_character.IPCharacterEnum)((int)dormStoryPanel._ipCharacterEnum)))).GetAwaiter();
							if (!((ETTask<ScoreLineView>)(eTTask3)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0397;
						case 21:
							if (<showVersion>5__2 != dormStoryPanel._progressShowVersion)
							{
								goto end_IL_0037;
							}
							num2 = 7;
							continue;
						case 19:
							memoryFragView = ((ETTask<MemoryFragView>)(eTTask2)).GetResult();
							num2 = ((memoryFragView == null) ? 10 : 2);
							continue;
						case 20:
							num6 = (((ScoreLineView)(scoreLineView)).HasContent ? 1 : 0);
							goto IL_08ea;
						case 36:
							flag = (byte)num10 != 0;
							goto IL_0752;
						case 10:
							num5 = 1;
							goto IL_08f8;
						case 9:
							flag = (byte)num4 != 0;
							goto IL_0752;
						case 11:
							((DormStoryPanel)(dormStoryPanel)).SetContentEmpty(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							if (tabType == (EDormStoryTabType)2)
							{
								num2 = 40;
								continue;
							}
							goto IL_040f;
						case 38:
							storyView = ((ETTask<VGame.YIUI.DormStory.StoryView>)(eTTask4)).GetResult();
							num2 = ((storyView != null) ? 37 : 35);
							continue;
						case 26:
							if (<showVersion>5__2 == dormStoryPanel._progressShowVersion)
							{
								num2 = 11;
								continue;
							}
							goto end_IL_0037;
						case 13:
							eTTask = ((ETTask)(((DormitoryComponent)(dormitoryComponent)).EnsureDormStoryTabAsync((cfg.ip_character.IPCharacterEnum)((int)dormStoryPanel._ipCharacterEnum), (DormNavigation)((int)DormStoryPanel.ToDormNavigation((EDormStoryTabType)((int)tabType)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_03c7;
						case 41:
							((ETTask)(((DormStoryPanel)(dormStoryPanel)).PlayProgressAndAwardsShow())).Coroutine();
							goto end_IL_0037;
						case 17:
							if (dormStoryPanel._progressReady)
							{
								num2 = 41;
								continue;
							}
							goto end_IL_0037;
						case 29:
							flag = (byte)num8 != 0;
							goto IL_0752;
						case 5:
							eTTask4 = (ETTask<StoryView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0107;
						case 1:
							num7 = 1;
							break;
						case 22:
							eTTask2 = (ETTask<MemoryFragView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0360;
						case 24:
							num6 = 1;
							goto IL_08ea;
						case 7:
							((DormStoryPanel)(dormStoryPanel)).ApplyProgressFromCache((EDormStoryTabType)((int)tabType));
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							switch (tabType)
							{
							case EDormStoryTabType.Story:
								num2 = 15;
								continue;
							case EDormStoryTabType.GirlGroup:
								num2 = 27;
								continue;
							case EDormStoryTabType.Stage:
								num2 = 18;
								continue;
							case EDormStoryTabType.MemoryFragments:
								num2 = 32;
								continue;
							}
							goto IL_0752;
						case 2:
							num5 = (((MemoryFragView)(memoryFragView)).HasContent ? 1 : 0);
							goto IL_08f8;
						case 23:
							scoreLineView = ((ETTask<ScoreLineView>)(eTTask3)).GetResult();
							num2 = ((scoreLineView == null) ? 24 : 20);
							continue;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 35:
							num3 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_08dc;
						case 6:
							eTTask5 = (ETTask<StageView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05fe;
						case 39:
							((BasePanel)(dormStoryPanel)).CloseView<ScoreLineView>((((byte)(0))) != 0);
							flag = (byte)(0) != 0;
							goto IL_0752;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask4;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask4, ref this);
							return;
						case 3:
							((DormStoryPanel)(dormStoryPanel)).RefreshMemoryFragProgressFromView();
							goto IL_040f;
						case 34:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						default:
							<showVersion>5__2 = (dormStoryPanel._progressShowVersion += 1);
							dormStoryPanel._currentTabType = tabType;
							dormStoryPanel._contentEmpty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((DormStoryPanel)(dormStoryPanel)).ShowEmptyNode((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							dormStoryPanel._progressReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((DormStoryPanel)(dormStoryPanel)).SetProgressVisible((((byte)(0))) != 0);
							((DormStoryPanel)(dormStoryPanel)).CloseOtherViewsImmediate((EDormStoryTabType)((int)tabType));
							dormitoryComponent = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
							if (dormitoryComponent != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_03bb;
						case 14:
							stageView = ((ETTask<StageView>)(eTTask5)).GetResult();
							num2 = ((stageView != null) ? 28 : 1);
							continue;
						case 15:
							eTTask4 = ((ETTask<VGame.YIUI.DormStory.StoryView>)(((BasePanel)(dormStoryPanel)).OpenViewAsync<VGame.YIUI.DormStory.StoryView, cfg.ip_character.IPCharacterEnum>((cfg.ip_character.IPCharacterEnum)((int)dormStoryPanel._ipCharacterEnum)))).GetAwaiter();
							if (!((ETTask<VGame.YIUI.DormStory.StoryView>)(eTTask4)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0107;
						case 32:
							eTTask2 = ((ETTask<MemoryFragView>)(((BasePanel)(dormStoryPanel)).OpenViewAsync<MemoryFragView, cfg.ip_character.IPCharacterEnum>((cfg.ip_character.IPCharacterEnum)((int)dormStoryPanel._ipCharacterEnum)))).GetAwaiter();
							if (!((ETTask<MemoryFragView>)(eTTask2)).IsCompleted)
							{
								num2 = 34;
								continue;
							}
							goto IL_0360;
						case 40:
							{
								if (dormStoryPanel._progressReady)
								{
									num2 = 3;
									continue;
								}
								goto IL_040f;
							}
							IL_03c7:
							num2 = 12;
							continue;
							IL_08dc:
							num4 = num3;
							num2 = 9;
							continue;
							IL_0397:
							num2 = 23;
							continue;
							IL_0360:
							num2 = 19;
							continue;
							IL_0107:
							num2 = 38;
							continue;
							IL_03bb:
							num2 = 21;
							continue;
							IL_05fe:
							num2 = 14;
							continue;
							IL_040f:
							if (flag)
							{
								num2 = 17;
								continue;
							}
							goto end_IL_0037;
							IL_0752:
							num2 = 26;
							continue;
							IL_08f8:
							num8 = num5;
							num2 = 29;
							continue;
							IL_08ea:
							num10 = num6;
							num2 = 36;
							continue;
						}
						num9 = num7;
						num2 = 31;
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

		private List<DormStoryTabConfig> _tabConfigs = new List<DormStoryTabConfig>
		{
			new DormStoryTabConfig
			{
				TabType = (EDormStoryTabType)(0),
				Title = "个人故事"
			},
			new DormStoryTabConfig
			{
				TabType = (EDormStoryTabType)ExprUtility.Xor((-2097817526), (-2097817525)),
				Title = "差分线"
			},
			new DormStoryTabConfig
			{
				TabType = (EDormStoryTabType)2,
				Title = "回忆碎片"
			},
			new DormStoryTabConfig
			{
				TabType = (EDormStoryTabType)3,
				Title = "舞台"
			}
		};

		private PooledUIElementCollection<TabItem> _tabItems;

		private readonly List<ProgressRewardShowData> _rewardShows = new List<ProgressRewardShowData>();

		private YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim> _rewardLoop;

		private YIUI_DormStoryComponent _component;

		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		private EDormStoryTabType _currentTabType;

		private bool _contentEmpty;

		private bool _hiddenForReview;

		private bool _skipLifecycleForReview;

		private int _progressShowVersion;

		private int _otherViewPreloadVersion;

		private bool _progressReady;

		private bool _ignoreTabSwitch;

		private const string Show = "UI_DormStoryPanel_Show";

		private const string Hide = "UI_DormStoryPanel_Hide";

		private const string Loop = "UI_DormStoryPanel_Loop";

		private const string DecoShow = "UI_commonCircleBlueDecoBg_Show";

		private const string DecoLoop = "UI_commonCircleBlueDecoBg_Loop";

		private const string DecoHide = "UI_commonCircleBlueDecoBg_Hide";

		private const string ProgressShow = "UI_DormStoryPanel_NodeProgress_Show";

		private const string ProgressHide = "UI_DormStoryPanel_NodeProgress_Hide";

		private bool _isClickBackBtn;

		protected override void Initialize()
		{
			YIUIComponent instance = YIUIComponent.Instance;
			TraceRt.ViewEnter((196773925));
			YIUI_DormStoryComponent component = ((Entity)(instance)).GetOrAddComponent<YIUI_DormStoryComponent>();
			TraceRt.ViewExit();
			_component = component;
			_rewardLoop = new YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim>(((DormStoryPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, RewardItemRenderer);
			((YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim>)(_rewardLoop)).SetOnClickInfo((string)("u_EventClick"), (YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim>.OnClickItemEvent)(new YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim>.OnClickItemEvent(OnAwardItemClick)));
			((Panel_Back)(((DormStoryPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnClickBack)));
			_tabItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<TabItem>((UIBase)(this));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__24))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__25))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__26))]
		public unsafe ETTask<bool> OnOpen(cfg.ip_character.IPCharacterEnum ip)
		{
			<OnOpen>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.ip = ip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnable()
		{
			((UIBase)(this)).OnEnable();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(3));
		}

		public void SetContentEmpty(bool empty)
		{
			_contentEmpty = empty;
			((DormStoryPanel)(this)).ShowEmptyNode(((empty ? ((byte)1) : ((byte)0))) != 0);
			((DormStoryPanel)(this)).SetCurrentContentViewVisible(((((empty ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
			((DormStoryPanel)(this)).SetProgressVisible(((((empty ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetFilterEmpty(bool empty)
		{
			((DormStoryPanel)(this)).ShowEmptyNode(((empty ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ShowEmptyNode(bool empty)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((DormStoryPanelBase)(this)).u_ComNode_EmptyRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((DormStoryPanelBase)(this)).u_ComNode_EmptyRectTransform)).gameObject)).SetActive(((empty ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void SetCurrentContentViewVisible(bool visible)
		{
			int num = 1;
			BaseView baseView = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((UIBase)(baseView)).ActiveSelf != visible)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((UIBase)(baseView)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				baseView = ((DormStoryPanel)(this)).GetCurrentContentView();
				if (baseView != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void SetProgressVisible(bool visible)
		{
			int num;
			if (visible)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_008b;
			IL_008b:
			num = 4;
			goto IL_000b;
			IL_000b:
			GameObject gameObject = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					if (((GameObject)(gameObject)).activeSelf == visible)
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					if (!(UnityEngine.Object)(((DormStoryPanelBase)(this)).u_ComUIAnimationAdapter_2) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_00c6;
					}
					num = 3;
					continue;
				case 3:
					obj2 = ((UnityEngine.Component)(((DormStoryPanelBase)(this)).u_ComUIAnimationAdapter_2)).gameObject;
					goto IL_00c6;
				case 0:
					gameObject = (GameObject)obj;
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					continue;
				case 1:
					{
						((GameObject)(gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00c6:
					obj = obj2;
					num = 0;
					continue;
				}
				break;
			}
			if (!_progressReady)
			{
				return;
			}
			goto IL_008b;
		}

		private BaseView GetCurrentContentView()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					var (flag2, result2) = ((BasePanel)(this)).ExistView<VGame.YIUI.DormStory.StoryView>();
					if (flag2)
					{
						return result2;
					}
					return null;
				case 1:
					var (flag3, result3) = ((BasePanel)(this)).ExistView<ScoreLineView>();
					if (!flag3)
					{
						return null;
					}
					return result3;
				case 4:
					var (flag4, result4) = ((BasePanel)(this)).ExistView<MemoryFragView>();
					if (!flag4)
					{
						return null;
					}
					return result4;
				case 3:
					var (flag, result) = ((BasePanel)(this)).ExistView<StageView>();
					if (!flag)
					{
						return null;
					}
					return result;
				}
				switch (_currentTabType)
				{
				case EDormStoryTabType.GirlGroup:
					num = 1;
					break;
				case EDormStoryTabType.Story:
					num = 2;
					break;
				case EDormStoryTabType.Stage:
					num = 3;
					break;
				case EDormStoryTabType.MemoryFragments:
					num = 4;
					break;
				default:
					return null;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__34))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnDisable()
		{
						goto __obf_state_692_default;
			__obf_state_692_default:
				if (!_isClickBackBtn)
				{
					goto __obf_state_692_0;
				}
				goto IL_0026;
			__obf_state_692_2:
				_isClickBackBtn = (byte)(0) != 0;
				if (!_skipLifecycleForReview)
				{
					goto __obf_state_692_1;
				}
				return;
			__obf_state_692_0:
				((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(3));
				goto IL_0026;
			__obf_state_692_1:
				{
					_hiddenForReview = (byte)(0) != 0;
					return;
				}
			IL_0026:
				goto __obf_state_692_2;


		}

		protected override void OnClose()
		{
						goto __obf_state_693_default;
			__obf_state_693_1:
				if (((PooledUIElementCollection<TabItem>)(_tabItems)).Count > (int)_currentTabType)
				{
					goto __obf_state_693_0;
				}
				goto IL_0048;
			__obf_state_693_0:
				((TabItem)(((PooledUIElementCollection<TabItem>)(_tabItems))[((int)_currentTabType)])).SetIsOnWithoutNotify((((byte)(0))) != 0);
				goto IL_0048;
			__obf_state_693_default:
				_otherViewPreloadVersion += 1;
				_hiddenForReview = (byte)(0) != 0;
				_ignoreTabSwitch = (byte)(1) != 0;
				_progressReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((DormStoryPanel)(this)).SetProgressVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((ToggleGroup)(((DormStoryPanelBase)(this)).u_ComContentToggleGroup)).allowSwitchOff = (((byte)(1))) != 0;
				if (_tabItems != null)
				{
					goto __obf_state_693_1;
				}
				goto IL_0048;
			__obf_state_693_2:
				{
					_contentEmpty = (byte)(0) != 0;
					((DormStoryPanel)(this)).ShowEmptyNode((((byte)(0))) != 0);
					((DormStoryPanel)(this)).CloseAllViews((((byte)(0))) != 0);
					return;
				}
			IL_0048:
				goto __obf_state_693_2;


		}

		protected override void OnDestroy()
		{
			int num = 3;
			PooledUIElementCollection<TabItem> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 2:
					((PooledUIElementCollection<TabItem>)(pooledUIElementCollection)).Dispose();
					goto case 0;
				case 1:
					_tabItems = null;
					_rewardShows.Clear();
					return;
				}
				PooledUIElementCollection<TabItem> tabItems = _tabItems;
				if (tabItems == null)
				{
					pooledUIElementCollection = tabItems;
					num = 0;
				}
				else
				{
					pooledUIElementCollection = tabItems;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<InitTabs>d__38))]
		private unsafe ETTask InitTabs()
		{
			<InitTabs>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetTabItemData(DormStoryTabConfig cfg, TabItem item, int index)
		{
			((TabItem)(item)).Setup((cfg), (ToggleGroup)(((DormStoryPanelBase)(this)).u_ComContentToggleGroup), (Action<EDormStoryTabType>)(new Action<EDormStoryTabType>(SwitchView)));
		}

		private void SwitchView(EDormStoryTabType tabType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_ignoreTabSwitch)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((DormStoryPanel)(this)).SwitchViewAaync((EDormStoryTabType)((int)tabType)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<SwitchViewAaync>d__41))]
		private unsafe ETTask SwitchViewAaync(EDormStoryTabType tabType)
		{
			<SwitchViewAaync>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tabType = tabType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CloseOtherViewsImmediate(EDormStoryTabType keep)
		{
			int num;
			if (keep != EDormStoryTabType.Story)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0046;
			IL_0046:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 6:
					if (keep != (EDormStoryTabType)2)
					{
						num = 0;
						continue;
					}
					goto IL_00a8;
				case 4:
					((BasePanel)(this)).CloseView<StageView>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 2:
					if (keep != (EDormStoryTabType)3)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					((BasePanel)(this)).CloseView<MemoryFragView>((((byte)(0))) != 0);
					goto IL_00a8;
				case 3:
					if (keep != (EDormStoryTabType)(1))
					{
						num = 5;
						continue;
					}
					goto IL_0109;
				case 5:
					{
						((BasePanel)(this)).CloseView<ScoreLineView>((((byte)(0))) != 0);
						goto IL_0109;
					}
					IL_0109:
					num = 6;
					continue;
					IL_00a8:
					num = 2;
					continue;
				}
				break;
			}
			((BasePanel)(this)).CloseView<VGame.YIUI.DormStory.StoryView>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			goto IL_0046;
		}

		private void CloseAllViews(bool tween = true)
		{
			((BasePanel)(this)).CloseView<VGame.YIUI.DormStory.StoryView>(((tween ? ((byte)1) : ((byte)0))) != 0);
			((BasePanel)(this)).CloseView<ScoreLineView>(((tween ? ((byte)1) : ((byte)0))) != 0);
			((BasePanel)(this)).CloseView<MemoryFragView>(((tween ? ((byte)1) : ((byte)0))) != 0);
			((BasePanel)(this)).CloseView<StageView>(((tween ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<PreloadOtherStoryViews>d__44))]
		private unsafe ETTask PreloadOtherStoryViews(int version)
		{
			<PreloadOtherStoryViews>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RewardItemRenderer(int index, ProgressRewardShowData data, Item_CommonAwardClaim item, bool select)
		{
			bool flag = index == _rewardShows.Count - (1);
			((Item_CommonAwardClaim)(item)).SetRewardClickHandler((Action<ProgressRewardShowData>)(new Action<ProgressRewardShowData>(OnProgressRewardClaim)));
			((Item_CommonAwardClaim)(item)).UpdateData((data), ((flag ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayProgressAndAwardsShow>d__46))]
		private unsafe ETTask PlayProgressAndAwardsShow()
		{
			<PlayProgressAndAwardsShow>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayProgressAndAwardsHide>d__47))]
		private unsafe ETTask PlayProgressAndAwardsHide()
		{
			<PlayProgressAndAwardsHide>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void AddAwardItemAnimTasks(List<ETTask> taskList, bool show)
		{
			int num = 3;
			List<ETTask> list2 = default;
			Item_CommonAwardClaim item_CommonAwardClaim = default;
			int num2 = default;
			List<ETTask> list3 = default;
			ETTask item = default;
			while (true)
			{
				List<ETTask> list;
				ETTask eTTask;
				switch (num)
				{
				case 0:
					list = list2;
					eTTask = ((Item_CommonAwardClaim)(item_CommonAwardClaim)).PlayShowAnimation();
					break;
				default:
					if (_rewardLoop == null)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					item_CommonAwardClaim = ((YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim>)(_rewardLoop)).GetItemByIndex((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (item_CommonAwardClaim != null)
					{
						num = 6;
						continue;
					}
					goto IL_00b3;
				case 7:
					list3.Add(item);
					goto IL_00b3;
				case 8:
					list = list2;
					eTTask = ((Item_CommonAwardClaim)(item_CommonAwardClaim)).PlayHideAnimation();
					break;
				case 1:
					num2 = 0;
					goto IL_00be;
				case 6:
					if (!show)
					{
						list2 = taskList;
						num = 8;
					}
					else
					{
						list2 = taskList;
						num = 0;
					}
					continue;
				case 4:
					if (num2 < ((YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim>)(_rewardLoop)).ItemCount)
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					{
						num2 += 1;
						goto IL_00be;
					}
					IL_00b3:
					num = 5;
					continue;
					IL_00be:
					num = 4;
					continue;
				}
				item = eTTask;
				list3 = list;
				num = 7;
			}
		}

		private void OnClickBack()
		{
			_isClickBackBtn = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).CloseTopPanelInPanelStackAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0))).Coroutine();
		}

		private void OnAwardItemClick(int index, ProgressRewardShowData data, Item_CommonAwardClaim item, bool select)
		{
		}

		private void OnProgressRewardClaim(ProgressRewardShowData data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (data.Status != (EProgressRewardStatus)(1))
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((DormStoryPanel)(this)).ClaimStoryArchiveRewardAsync((data)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<ClaimStoryArchiveRewardAsync>d__52))]
		private unsafe ETTask ClaimStoryArchiveRewardAsync(ProgressRewardShowData data)
		{
			<ClaimStoryArchiveRewardAsync>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshRewardListFromCache()
		{
			int num = 4;
			int num2 = default;
			StoryArchiveProgressData value2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003b;
				default:
				{
					int key = ((DormStoryPanel)(this)).ProgressCacheKey((EDormStoryTabType)((int)_currentTabType));
					if (((Entity)(YIUIComponent.ClientScene)).DormitoryComp().PageProgressData.TryGetValue(key, out value2))
					{
						num = 1;
						break;
					}
					return;
				}
				case 3:
					num = ((num2 < _rewardShows.Count) ? 2 : 0);
					break;
				case 2:
				{
					ProgressRewardShowData value = _rewardShows[num2];
					value.Status = DormStoryPanel.GetStoryArchiveTaskStatus((value.TaskId), (StoryArchiveProgressData)(value2));
					value.CurProgress = value2.CurProgress;
					_rewardShows[num2] = value;
					num2 += 1;
					goto IL_003b;
				}
				case 0:
					{
						((YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim>)(_rewardLoop)).SetDataRefresh((IList<ProgressRewardShowData>)(_rewardShows));
						return;
					}
					IL_003b:
					num = 3;
					break;
				}
			}
		}

		private void ApplyProgressFromCache(EDormStoryTabType tabType)
		{
			int num = 1;
			DormStoryPanel dormStoryPanel3 = default;
			DormStoryPanel dormStoryPanel = default;
			int num2 = default;
			while (true)
			{
				DormStoryPanel dormStoryPanel2;
				int num3;
				switch (num)
				{
				case 2:
					dormStoryPanel2 = dormStoryPanel3;
					num3 = 1;
					goto IL_00b5;
				case 0:
					dormStoryPanel2 = dormStoryPanel3;
					num3 = 0;
					goto IL_00b5;
				case 3:
					{
						((DormStoryPanelBase)(dormStoryPanel)).ApplyStatereadState((DormStoryPanelBase.EreadState)(num2));
						((YIUILoopScroll<ProgressRewardShowData, Item_CommonAwardClaim>)(_rewardLoop)).SetDataRefresh((IList<ProgressRewardShowData>)(_rewardShows));
						return;
					}
					IL_00b5:
					num2 = num3;
					dormStoryPanel = dormStoryPanel2;
					num = 3;
					continue;
				}
				(int, int) tuple = ((DormStoryPanel)(this)).BuildStoryArchiveRewardsFromCache((DormNavigation)((int)DormStoryPanel.ToDormNavigation((EDormStoryTabType)((int)tabType))), (cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum));
				_progressReady = (byte)(1) != 0;
				((DormStoryPanel)(this)).UpdateCollectionProgress((tuple.Item1), (tuple.Item2));
				if (_rewardShows.Count != 0)
				{
					dormStoryPanel3 = this;
					num = 2;
				}
				else
				{
					dormStoryPanel3 = this;
					num = 0;
				}
			}
		}

		private void RefreshMemoryFragProgressFromView()
		{
			int num = 2;
			MemoryFragView memoryFragView = default;
			BaseView baseView = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((MemoryFragView)(memoryFragView)).TotalNodeCount > 0)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					memoryFragView = baseView as MemoryFragView;
					if (memoryFragView != null)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					((DormStoryPanel)(this)).UpdateCollectionProgress((((MemoryFragView)(memoryFragView)).UnlockedNodeCount), (((MemoryFragView)(memoryFragView)).TotalNodeCount));
					return;
				}
				bool flag;
				(flag, baseView) = ((BasePanel)(this)).ExistView<MemoryFragView>();
				if (!flag)
				{
					return;
				}
				num = 1;
			}
		}

		public void RefreshCollectionProgress()
		{
						goto __obf_state_694_default;
			__obf_state_694_default:
				if (_currentTabType == (EDormStoryTabType)2)
				{
					goto __obf_state_694_2;
				}
				return;
			__obf_state_694_2:
				if (!_progressReady)
				{
					return;
				}
				goto __obf_state_694_1;
			__obf_state_694_1:
				((DormStoryPanel)(this)).RefreshMemoryFragProgressFromView();
				return;


		}

		private void UpdateCollectionProgress(int curProgress, int maxProgress)
		{
			((TMP_Text)(((DormStoryPanelBase)(this)).u_ComTxt_Num1TextMeshProUGUI)).text = (string)(curProgress.ToString());
			((TMP_Text)(((DormStoryPanelBase)(this)).u_ComTxt_Num2TextMeshProUGUI)).text = (string)(maxProgress.ToString());
		}

		private int ProgressCacheKey(EDormStoryTabType tabType)
		{
			return DormitoryComponentSystem.StoryArchiveProgressKey(((int)DormStoryPanel.ToDormNavigation((EDormStoryTabType)((int)tabType))), ((int)_ipCharacterEnum));
		}

		private (int cur, int max) BuildStoryArchiveRewardsFromCache(DormNavigation nav, cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 17;
			int num2 = default;
			int num12 = default;
			StoryArchiveProgressData value = default;
			ref ProgressRewardShowData reference3 = default;
			object obj3 = default;
			cfg.TaskConf.CTaskData cTaskData = default;
			ProgressTask progressTask = default;
			int num9 = default;
			int num10 = default;
			int num11 = default;
			List<ProgressTask> list = default;
			cfg.TaskConf.CTaskData cTaskData2 = default;
			int num6 = default;
			CPlotProgress cPlotProgress = default;
			int num4 = default;
			DormitoryComponent dormitoryComponent = default;
			int num8 = default;
			object obj4 = default;
			ProgressRewardShowData value2 = default;
			int item = default;
			int num7 = default;
			ref ProgressRewardShowData reference = default;
			int nextProgress = default;
			while (true)
			{
				int num3;
				ref ProgressRewardShowData reference2;
				int num13;
				object obj2;
				int num5;
				object obj;
				switch (num)
				{
				case 5:
					num2 = num12;
					if (value == null)
					{
						num = 30;
						break;
					}
					num3 = value.MaxProgress;
					goto IL_065a;
				case 6:
					reference2 = ref reference3;
					num13 = 0;
					goto IL_06a0;
				case 11:
					if (obj3 != null)
					{
						num = 14;
						break;
					}
					goto IL_02d8;
				case 8:
				{
					cfg.TaskConf.Reward reward = ((cfg.TaskConf.CTaskData)(cTaskData)).RewardList[0];
					_rewardShows.Add(new ProgressRewardShowData
					{
						TaskId = ((ProgressTask)(progressTask)).TaskID,
						Progress = ((ProgressTask)(progressTask)).Progress,
						CurProgress = num2,
						ItemId = ((cfg.TaskConf.Reward)(reward)).ItemId,
						Count = ((cfg.TaskConf.Reward)(reward)).Count,
						IsLast = (((num9 < ExprUtility.Subtract((num10), (1))) ? 1 : 0) == 0),
						Status = DormStoryPanel.GetStoryArchiveTaskStatus((((ProgressTask)(progressTask)).TaskID), (StoryArchiveProgressData)(value))
					});
					num9 += 1;
					goto IL_0640;
				}
				case 10:
					num = ((num11 >= list.Count) ? 24 : 18);
					break;
				case 9:
					cTaskData2 = ((cfg.TaskConf.TbTaskData)(((Tables)(CfgManager.tables)).TbTaskData)).GetOrDefault((((ProgressTask)(list[num6])).TaskID));
					if (cTaskData2 != null)
					{
						num = 27;
						break;
					}
					obj2 = null;
					goto IL_0668;
				case 23:
					list = new List<ProgressTask>(((CPlotProgress)(cPlotProgress)).ProgressTask);
					list.Sort(default(ProgressTaskComparer));
					num9 = 0;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_042b;
				default:
					num4 = (int)nav;
					dormitoryComponent = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
					cPlotProgress = DormStoryPanel.FindPlotProgress((DormNavigation)((int)nav), (cfg.ip_character.IPCharacterEnum)((int)ip));
					_rewardShows.Clear();
					num = ((cPlotProgress == null) ? 4 : 26);
					break;
				case 27:
					obj2 = ((cfg.TaskConf.CTaskData)(cTaskData2)).RewardList;
					goto IL_0668;
				case 7:
					num = ((num6 < list.Count) ? 9 : 22);
					break;
				case 29:
					num11 = ExprUtility.Add((num11), (1));
					goto IL_04d4;
				case 24:
					num8 = 0;
					goto IL_01ca;
				case 2:
					reference2 = ref reference3;
					num13 = _rewardShows[num8 + ExprUtility.Xor((-2097817526), (-2097817525))].Progress;
					goto IL_06a0;
				case 28:
					if (obj4 != null)
					{
						num = 12;
						break;
					}
					goto IL_0640;
				case 20:
					value2 = _rewardShows[num8];
					if (num8 + ExprUtility.Xor((-2097817526), (-2097817525)) >= _rewardShows.Count)
					{
						reference3 = ref value2;
						num = 6;
					}
					else
					{
						reference3 = ref value2;
						num = 2;
					}
					break;
				case 0:
					item = num7;
					num = ((((CPlotProgress)(cPlotProgress)).ProgressTask != null) ? 23 : 13);
					break;
				case 19:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_064c;
				case 3:
					reference.NextProgress = nextProgress;
					_rewardShows[num8] = value2;
					num8 = ExprUtility.Add((num8), (1));
					goto IL_01ca;
				case 15:
					num10 = ExprUtility.Add((num10), (1));
					goto IL_02d8;
				case 22:
					num11 = 0;
					goto IL_04d4;
				case 13:
					return (cur: num2, max: item);
				case 18:
					progressTask = list[num11];
					cTaskData = ((cfg.TaskConf.TbTaskData)(((Tables)(CfgManager.tables)).TbTaskData)).GetOrDefault((((ProgressTask)(progressTask)).TaskID));
					if (cTaskData == null)
					{
						obj = null;
						goto IL_0676;
					}
					num = 16;
					break;
				case 1:
					num = ((num8 < _rewardShows.Count) ? 20 : 21);
					break;
				case 14:
					if (((cfg.TaskConf.CTaskData)(cTaskData2)).RewardList.Count != 0)
					{
						num = 15;
						break;
					}
					goto IL_02d8;
				case 12:
					if (((cfg.TaskConf.CTaskData)(cTaskData)).RewardList.Count != 0)
					{
						num = 8;
						break;
					}
					goto IL_0640;
				case 25:
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_042b;
				case 26:
					dormitoryComponent.PageProgressData.TryGetValue(DormitoryComponentSystem.StoryArchiveProgressKey((num4), ((int)ip)), out value);
					if (value == null)
					{
						num = 19;
						break;
					}
					num5 = value.CurProgress;
					goto IL_064c;
				case 16:
					obj = ((cfg.TaskConf.CTaskData)(cTaskData)).RewardList;
					goto IL_0676;
				case 30:
					num3 = 0;
					goto IL_065a;
				case 4:
					return (cur: ExprUtility.Multiply((-1691519837), (0)), max: 0);
				case 21:
					{
						return (cur: num2, max: item);
					}
					IL_065a:
					num7 = num3;
					num = 0;
					break;
					IL_042b:
					num = 7;
					break;
					IL_0676:
					obj4 = obj;
					num = 28;
					break;
					IL_02d8:
					num = 25;
					break;
					IL_064c:
					num12 = num5;
					num = 5;
					break;
					IL_0668:
					obj3 = obj2;
					num = 11;
					break;
					IL_06a0:
					nextProgress = num13;
					reference = ref reference2;
					num = 3;
					break;
					IL_01ca:
					num = 1;
					break;
					IL_04d4:
					num = 10;
					break;
					IL_0640:
					num = 29;
					break;
				}
			}
		}

		private static EProgressRewardStatus GetStoryArchiveTaskStatus(int taskId, StoryArchiveProgressData progressData)
		{
			object obj = progressData?.TaskStatusMap;
			int num = 5;
			int value = default;
			EnumTaskStatusType enumTaskStatusType = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!progressData.TaskStatusMap.TryGetValue(taskId, out value))
					{
						goto IL_002c;
					}
					num = 6;
					break;
				case 6:
					enumTaskStatusType = (EnumTaskStatusType)value;
					num = ((enumTaskStatusType == (EnumTaskStatusType)(1)) ? 1 : 3);
					break;
				case 0:
					return (EProgressRewardStatus)ExprUtility.Multiply((-1691519837), (0));
				default:
					if (obj != null)
					{
						num = 2;
						break;
					}
					goto IL_002c;
				case 1:
					return (EProgressRewardStatus)(1);
				case 3:
					if (enumTaskStatusType != (EnumTaskStatusType)2)
					{
						num = 4;
						break;
					}
					return (EProgressRewardStatus)2;
				case 4:
					{
						return (EProgressRewardStatus)(0);
					}
					IL_002c:
					num = 0;
					break;
				}
			}
		}

		private static CPlotProgress FindPlotProgress(DormNavigation nav, cfg.ip_character.IPCharacterEnum ip)
		{
			switch (0)
			{
			default:
			{
				List<CPlotProgress>.Enumerator enumerator = ((TBPlotProgress)(((Tables)(CfgManager.tables)).TBPlotProgress)).DataList.GetEnumerator();
				try
				{
					ModuleDorm moduleDorm = default;
					CPlotProgress current = default;
					while (true)
					{
						IL_00bc:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (((ModuleDorm)(moduleDorm)).IpId == ip)
								{
									num = 4;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_004a;
								}
								num = 1;
								continue;
							case 4:
								return current;
							case 3:
								if (((ModuleDorm)(moduleDorm)).DormNavigation == nav)
								{
									num = 2;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								moduleDorm = ((CPlotProgress)(current)).ModuleSystem as ModuleDorm;
								if (moduleDorm != null)
								{
									num = 3;
									continue;
								}
								break;
							}
							goto IL_00bc;
							continue;
							end_IL_004a:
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

		private static DormNavigation ToDormNavigation(EDormStoryTabType tabType)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (DormNavigation)2;
				case 2:
					return (DormNavigation)ExprUtility.Xor((-2097817526), (-2097817525));
				case 1:
					return (DormNavigation)3;
				case 3:
					return (DormNavigation)(4);
				}
				num = ExprUtility.Subtract(((int)tabType), (1)) switch
				{
					0 => 0, 
					2 => 3, 
					1 => 1, 
					_ => 2, 
				};
			}
		}

		public void RefreshOrder()
		{
			((BasePanel)(this)).RefreshRendererSortingOrder();
		}

		[AsyncStateMachine(typeof(<HideForReviewPlay>d__65))]
		public unsafe ETTask HideForReviewPlay()
		{
			<HideForReviewPlay>d__65 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowAfterReviewPlay>d__66))]
		public unsafe ETTask ShowAfterReviewPlay()
		{
			<ShowAfterReviewPlay>d__66 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetActiveForReview(bool active)
		{
			switch (0)
			{
			}
			_skipLifecycleForReview = (byte)(1) != 0;
			try
			{
				switch (0)
				{
				}
				((UIBase)(this)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			}
			finally
			{
				switch (0)
				{
				default:
					_skipLifecycleForReview = (byte)(0) != 0;
					break;
				}
			}
		}
	}
}
