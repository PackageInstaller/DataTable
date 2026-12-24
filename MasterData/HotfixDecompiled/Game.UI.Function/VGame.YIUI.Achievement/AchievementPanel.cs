namespace VGame.YIUI.Achievement
{
	[PanelEvent]
	public sealed class AchievementPanel : AchievementPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AchievementPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AchievementPanel achievementPanel = <>4__this;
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
						int num2 = ((num == 0) ? 3 : 7);
						StoryView storyView = default;
						ETTask eTTask = default;
						OverViewView overViewView = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								storyView = achievementPanel.u_CurrentOpenView as StoryView;
								if (storyView != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_01a9;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0126;
							case 2:
								list.Add(((OverViewView)(overViewView)).PlayHideWithListAsync());
								goto IL_01a9;
							case 0:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_0126;
							case 5:
								list.Add(((VGame.YIUI.Achievement.StoryView)(storyView)).PlayHideWithListAsync());
								goto IL_01a9;
							case 6:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((AchievementPanel)(achievementPanel)).<>n__1());
								list.Add(((YIUILoopScroll<string, Item_Tab>)(achievementPanel._noticeItemScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								overViewView = achievementPanel.u_CurrentOpenView as OverViewView;
								num2 = ((overViewView != null) ? 2 : 4);
								continue;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0126:
								num2 = 1;
								continue;
								IL_01a9:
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
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_0270;
								}
								break;
							case 1:
								((IDisposable)<_taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0270:
							num2 = 1;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public AchievementPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AchievementPanel achievementPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((AchievementPanel)(achievementPanel)).RefreshNoticeList((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								((AchievementPanel)(achievementPanel)).SetTabItemRootsActive((((byte)(0))) != 0);
								((AchievementPanel)(achievementPanel)).RedDotShow();
								((ETTask)(((AchievementPanel)(achievementPanel)).PrewarmStoryViewAsync())).Coroutine();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0050:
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
		private struct <OnOpenTween>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AchievementPanel <>4__this;

			private ETTask <panelShowTask>5__2;

			private int <i>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AchievementPanel achievementPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 0);
					ETTask eTTask = default;
					YIUILoopScroll<string, Item_Tab> yIUILoopScroll = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
						{
							((ETTask)(eTTask)).GetResult();
							int num3 = <i>5__3;
							<i>5__3 = ExprUtility.Add((num3), (1));
							goto IL_0231;
						}
						case 10:
							((ETTask)(((YIUILoopScroll<string, Item_Tab>)(yIUILoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
							goto case 11;
						case 11:
							num2 = 12;
							continue;
						case 12:
							((AchievementPanel)(achievementPanel)).TabSelect((achievementPanel._selectedIndex));
							eTTask = ((ETTask)(<panelShowTask>5__2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00c0;
						case 2:
							num2 = ((<i>5__3 >= 5) ? 7 : 3);
							continue;
						case 3:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0331;
						case 13:
							<panelShowTask>5__2 = ((AchievementPanel)(achievementPanel)).<>n__0();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30170), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							<i>5__3 = 0;
							goto IL_0231;
						case 7:
						{
							((AchievementPanel)(achievementPanel)).SetTabItemRootsActive((((byte)(1))) != 0);
							YIUILoopScroll<string, Item_Tab> noticeItemScroll = achievementPanel._noticeItemScroll;
							if (noticeItemScroll == null)
							{
								yIUILoopScroll = noticeItemScroll;
								num2 = 11;
							}
							else
							{
								yIUILoopScroll = noticeItemScroll;
								num2 = 10;
							}
							continue;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 1 : 13);
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c0;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0331;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0231:
							num2 = 2;
							continue;
							IL_00c0:
							num2 = 6;
							continue;
							IL_0331:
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
					<panelShowTask>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<panelShowTask>5__2 = null;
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
		private struct <PrewarmStoryViewAsync>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AchievementPanel <>4__this;

			private AchievementCategory <category>5__2;

			private List<AchievementItemData> <data>5__3;

			private int <cur>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AchievementPanel achievementPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 12 : 10);
					StoryView storyView = default;
					ETTask<StoryView> eTTask = default;
					int num4 = default;
					AchievementItemData achievementItemData = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							storyView = ((ETTask<VGame.YIUI.Achievement.StoryView>)(eTTask)).GetResult();
							if (storyView == null)
							{
								break;
							}
							num2 = 6;
							continue;
						case 3:
							<category>5__2 = achievementPanel._categories[0];
							<data>5__3 = <category>5__2.Items;
							<cur>5__4 = 0;
							num4 = 0;
							goto IL_0144;
						case 9:
							if (achievementItemData.Status == (AchievementItemStatus)2)
							{
								goto IL_0085;
							}
							goto IL_0236;
						case 8:
							num4 += 1;
							goto IL_0144;
						case 11:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							eTTask = (ETTask<StoryView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0264;
						default:
							if (achievementPanel._storyViewPrewarmed)
							{
								break;
							}
							num2 = 7;
							continue;
						case 1:
							eTTask = ((ETTask<VGame.YIUI.Achievement.StoryView>)(((BasePanel)(achievementPanel)).GetView<VGame.YIUI.Achievement.StoryView>())).GetAwaiter();
							if (!((ETTask<VGame.YIUI.Achievement.StoryView>)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0264;
						case 7:
							if (achievementPanel._categories.Count == 0)
							{
								break;
							}
							num2 = 3;
							continue;
						case 0:
							achievementItemData = <data>5__3[num4];
							if (achievementItemData.Status != (AchievementItemStatus)(1))
							{
								num2 = 9;
								continue;
							}
							goto IL_0085;
						case 4:
							num2 = ((num4 >= <data>5__3.Count) ? 1 : 0);
							continue;
						case 5:
						{
							int num3 = <cur>5__4;
							<cur>5__4 = ExprUtility.Add((num3), (1));
							goto IL_0236;
						}
						case 6:
							{
								((VGame.YIUI.Achievement.StoryView)(storyView)).Prewarm((List<AchievementItemData>)(<data>5__3), (<cur>5__4), (<data>5__3.Count), (string)(<category>5__2.DisplayName), (<category>5__2.RedDotKey));
								achievementPanel._storyViewPrewarmed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0085:
							num2 = 5;
							continue;
							IL_0236:
							num2 = 8;
							continue;
							IL_0144:
							num2 = 4;
							continue;
							IL_0264:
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
					<category>5__2 = null;
					<data>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<category>5__2 = null;
				<data>5__3 = null;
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
		private struct <RequestNetworkAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AchievementPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AchievementPanel achievementPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 5);
					NetworkResult<ZoneAchievementInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneAchievementInfoResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
						{
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((391126984));
							UIHelper.ShowTips((string)("无成就数据"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							break;
						}
						case 0:
						{
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((112411150));
							UIHelper.ShowTips((string)("请求成就数据失败"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 2:
							networkResult = ((ETTask<NetworkResult<ZoneAchievementInfoResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneAchievementInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 0 : 6);
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							num2 = ((((RepeatedField<ZoneAchievementInfo>)(((ZoneAchievementInfoResp)(((NetworkResult<ZoneAchievementInfoResp>*)((nint)(&networkResult)))->Data)).AchieveList)).Count > 0) ? 3 : 4);
							continue;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneAchievementInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015c;
						default:
						{
							ZoneAchievementInfoReq zoneAchievementInfoReq = new ZoneAchievementInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneAchievementInfoResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneAchievementInfoResp>(((uint)51412993), (IMsg)(zoneAchievementInfoReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAchievementInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_015c;
						}
						case 3:
							{
								achievementPanel._categories = AchievementCategoryProvider.GetOrdered();
								achievementPanel.progressOver = ((ZoneAchievementInfoResp)(((NetworkResult<ZoneAchievementInfoResp>*)((nint)(&networkResult)))->Data)).ProgressAwardMaxId;
								achievementPanel.achieveNum = 0;
								((AchievementPanel)(achievementPanel)).GetAchieveMentData((RepeatedField<ZoneAchievementInfo>)(((ZoneAchievementInfoResp)(((NetworkResult<ZoneAchievementInfoResp>*)((nint)(&networkResult)))->Data)).AchieveList));
								((AchievementPanel)(achievementPanel)).InitializeData();
								break;
							}
							IL_015c:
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

		private int progressOver;

		private int achieveNum;

		private YIUILoopScroll<string, Item_Tab> _noticeItemScroll;

		private int _selectedIndex = -1;

		private Item_Tab _selectedTap;

		private Action<int> progressChange;

		private bool _storyViewPrewarmed;

		private const int Play_ui_system_achievement_enter = 30170;

		private List<AchievementCategory> _categories = new List<AchievementCategory>();

		public List<OverViewItemData> overViewItems = new List<OverViewItemData>();

		private void SetTabItemRootsActive(bool active)
		{
			GameObject gameObject = default;
			Item_Tab item_Tab2 = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					obj = null;
					break;
				case 6:
					((GameObject)(gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0035;
				case 3:
					obj = item_Tab2.OwnerGameObject;
					break;
				case 8:
					gameObject = (GameObject)obj2;
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_0035;
				case 5:
					num2 = ((YIUILoopScroll<string, Item_Tab>)(_noticeItemScroll)).ItemStart;
					goto IL_0053;
				case 1:
					if (num2 < ((YIUILoopScroll<string, Item_Tab>)(_noticeItemScroll)).ItemEnd)
					{
						num = 4;
						continue;
					}
					return;
				default:
					if (_noticeItemScroll == null)
					{
						return;
					}
					num = 5;
					continue;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0053;
				case 4:
					{
						Item_Tab item_Tab = ((YIUILoopScroll<string, Item_Tab>)(_noticeItemScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
						if (item_Tab == null)
						{
							item_Tab2 = item_Tab;
							num = 2;
						}
						else
						{
							item_Tab2 = item_Tab;
							num = 3;
						}
						continue;
					}
					IL_0035:
					num = 0;
					continue;
					IL_0053:
					num = 1;
					continue;
				}
				obj2 = obj;
				num = 8;
			}
		}

		[AsyncStateMachine(typeof(<RequestNetworkAsync>d__10))]
		public unsafe override ETTask RequestNetworkAsync()
		{
			<RequestNetworkAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void GetAchieveMentData(RepeatedField<ZoneAchievementInfo> dataAchieveList)
		{
			switch (0)
			{
			default:
			{
				int num;
				using (IEnumerator<ZoneAchievementInfo> enumerator = dataAchieveList.GetEnumerator())
				{
					while (true)
					{
						IL_0066:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0029;
								}
								num = 1;
								continue;
							default:
							{
								ZoneAchievementInfo current = enumerator.Current;
								if (((AchievementPanel)(this)).GetAchievementType((ZoneAchievementInfo)(current)))
								{
									num = 2;
									continue;
								}
								break;
							}
							case 2:
								achieveNum = ExprUtility.Add((achieveNum), (ExprUtility.Xor((-2097817526), (-2097817525))));
								break;
							}
							goto IL_0066;
							continue;
							end_IL_0029:
							break;
						}
						break;
					}
				}
				num = 1;
				int num2 = default;
								goto __obf_state_1134_default;
				__obf_state_1134_default:
					num2 = 0;
					goto IL_0120;
				__obf_state_1134_2:
					AchievementItemData.SortForDisplay((List<AchievementItemData>)(_categories[num2].Items));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0120;
				__obf_state_1134_0:
					{
						if (num2 < _categories.Count)
						{
							goto __obf_state_1134_2;
						}
						return;
					}
				IL_0120:
					goto __obf_state_1134_0;


			}
			}
		}

		private unsafe bool GetAchievementType(ZoneAchievementInfo item)
		{
			int num = 4;
			CAchievement cAchievement = default;
			AchievementCategory achievementCategory = default;
			while (true)
			{
				switch (num)
				{
				default:
					cAchievement = ((TbAchievement)(((Tables)(CfgManager.tables)).TbAchievement)).GetOrDefault((((ZoneAchievementInfo)(item)).AchieveId));
					num = ((cAchievement == null) ? 3 : 0);
					break;
				case 3:
					Log.LogError((string)("[成就] 成就表缺少配置，已跳过，AchieveId={0}"), (((ZoneAchievementInfo)(item)).AchieveId));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					Log.LogError((string)("[成就] 成就分类不存在，已跳过，AchieveId={0}，ShowType={1}"), (((ZoneAchievementInfo)(item)).AchieveId), (EShowType)((int)((CAchievement)(cAchievement)).ShowType));
					return (byte)(0) != 0;
				case 0:
					num = ((!AchievementCategoryProvider.TryGet((List<AchievementCategory>)(_categories), (EShowType)((int)((CAchievement)(cAchievement)).ShowType), out achievementCategory)) ? 2 : 1);
					break;
				case 1:
				{
					AchievementItemData achievementItemData = new AchievementItemData();
					((AchievementItemData)(achievementItemData)).ApplyServerInfo((ZoneAchievementInfo)(item));
					achievementItemData.Order = ((CAchievement)(cAchievement)).Order;
					achievementCategory.Items.Add(achievementItemData);
					return (byte)(1) != 0;
				}
				}
			}
		}

		protected override void Initialize()
		{
			_noticeItemScroll = new YIUILoopScroll<string, Item_Tab>(((AchievementPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, NoticeItemRenderer);
			((YIUILoopScroll<string, Item_Tab>)(_noticeItemScroll)).SetOnClickInfo((string)("u_EventClickTab"), (YIUILoopScroll<string, Item_Tab>.OnClickItemEvent)(new YIUILoopScroll<string, Item_Tab>.OnClickItemEvent(OnTabItemClick)));
			((AchievementPanel)(this)).InitializeData();
		}

		public void RedDotShow()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (overViewItems.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					AchievementRedPointHelper.RefreshOverviewRedPoint((overViewItems[0].CurrentValue), (progressOver));
					return;
				case 2:
					num = ((num2 >= _categories.Count) ? 1 : 0);
					break;
				default:
					num2 = 0;
					goto IL_0083;
				case 0:
					{
						AchievementRedPointHelper.RefreshRedPoint((_categories[num2].RedDotKey), (List<AchievementItemData>)(_categories[num2].Items));
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0083;
					}
					IL_0083:
					num = 2;
					break;
				}
			}
		}

		private void NoticeItemRenderer(int index, string data, Item_Tab item, bool select)
		{
			if (item == null)
			{
				return;
			}
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (index - ExprUtility.Xor((-2097817526), (-2097817525)) < _categories.Count)
					{
						num = 2;
						break;
					}
					return;
				default:
				{
					bool flag = index == _selectedIndex;
					((Item_Tab)(item)).SetData((string)(data), ((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 0;
						break;
					}
					goto IL_0091;
				}
				case 3:
					((Item_Tab)(item)).SetRedDot((ERedDot)(3));
					return;
				case 2:
					((Item_Tab)(item)).SetRedDot((ERedDot)(_categories[ExprUtility.Subtract((index), (1))].RedDotKey));
					return;
				case 0:
					{
						_selectedTap = item;
						goto IL_0091;
					}
					IL_0091:
					num = ((index != 0) ? 1 : 3);
					break;
				}
			}
		}

		private void OnTabItemClick(int index, string data, Item_Tab item, bool select)
		{
						goto __obf_state_1135_default;
			__obf_state_1135_0:
				if (_selectedTap != item)
				{
					goto __obf_state_1135_1;
				}
				goto IL_00c7;
			__obf_state_1135_1:
				((ETTask)(((Item_Tab)(_selectedTap)).PlayAnimByName((((byte)(0))) != 0))).Coroutine();
				goto IL_00c7;
			__obf_state_1135_default:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30043), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
				if (_selectedTap != null)
				{
					goto __obf_state_1135_0;
				}
				goto IL_00c7;
			__obf_state_1135_3:
				{
					_selectedTap = item;
					((ETTask)(((Item_Tab)(_selectedTap)).PlayAnimByName((((byte)(1))) != 0))).Coroutine();
					_selectedIndex = index;
					((AchievementPanel)(this)).TabSelect((index));
					return;
				}
			IL_00c7:
				goto __obf_state_1135_3;


		}

		public void InitializeData()
		{
			int num3 = default;
			int num2 = default;
			OverViewItemData overViewItemData = default;
			AchievementItemData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					overViewItems.Clear();
					num3 = 0;
					num2 = 0;
					goto IL_0188;
				case 0:
					{
						AchievementCategory achievementCategory = _categories[num2];
						overViewItemData = new OverViewItemData();
						overViewItemData.Id = (int)achievementCategory.ShowType;
						overViewItemData.Name = achievementCategory.DisplayName;
						overViewItemData.NeedValue = achievementCategory.Items.Count;
						List<AchievementItemData>.Enumerator enumerator = achievementCategory.Items.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0123:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current.Status != (AchievementItemStatus)(1))
										{
											num = 1;
											continue;
										}
										goto IL_00ff;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a8;
										}
										num = 2;
										continue;
									case 3:
										overViewItemData.CurrentValue += 1;
										break;
									case 1:
										{
											if (current.Status != (AchievementItemStatus)2)
											{
												break;
											}
											goto IL_00ff;
										}
										IL_00ff:
										num = 3;
										continue;
									}
									goto IL_0123;
									continue;
									end_IL_00a8:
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
						goto IL_0173;
					}
					IL_01ad:
					overViewItems.Add(overViewItemData);
					num3 = ExprUtility.Add((num3), (overViewItemData.CurrentValue));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0188;
					IL_0188:
					num = 1;
					goto IL_0173;
					IL_0173:
					while (true)
					{
						switch (num)
						{
						case 1:
							if (num2 >= _categories.Count)
							{
								goto IL_01e6;
							}
							goto end_IL_0173;
						case 2:
						{
							OverViewItemData item = new OverViewItemData
							{
								Id = ExprUtility.Multiply((-1691519837), (0)),
								Name = "已获得成就",
								NeedValue = achieveNum,
								CurrentValue = num3
							};
							overViewItems.Insert(0, item);
							return;
						}
						}
						goto IL_01ad;
						IL_01e6:
						num = 2;
						continue;
						end_IL_0173:
						break;
					}
					num = 0;
					break;
				}
			}
		}

		private void TabSelect(int tabIndex)
		{
			int num = ((tabIndex != 0) ? 2 : 0);
						goto __obf_state_1136_1;
			__obf_state_1136_default:
				((ETTask<BaseView>)(((BasePanel)(this)).OpenViewAsync<List<OverViewItemData>, int, int, int, Action<int>>((string)(((EAchievementPanelViewEnum)(1)/*cast due to constrained. prefix*/).ToString()), (List<OverViewItemData>)(overViewItems), (overViewItems[0].CurrentValue), (overViewItems[0].NeedValue), (progressOver), (Action<int>)(progressChange)))).Coroutine();
				return;
			__obf_state_1136_2:
				if (tabIndex - ExprUtility.Xor((-2097817526), (-2097817525)) < _categories.Count)
				{
					goto __obf_state_1136_3;
				}
				return;
			__obf_state_1136_3:
				if (tabIndex < overViewItems.Count)
				{
					goto __obf_state_1136_1;
				}
				return;
			__obf_state_1136_1:
				{
					AchievementCategory achievementCategory = _categories[tabIndex - (1)];
					EAchievementPanelViewEnum eAchievementPanelViewEnum = (EAchievementPanelViewEnum)2;
					((ETTask<BaseView>)(((BasePanel)(this)).OpenViewAsync<List<AchievementItemData>, int, int, string, int>((string)(eAchievementPanelViewEnum.ToString()), (List<AchievementItemData>)(achievementCategory.Items), (overViewItems[tabIndex].CurrentValue), (overViewItems[tabIndex].NeedValue), (string)(achievementCategory.DisplayName), (achievementCategory.RedDotKey)))).Coroutine();
					return;
				}


		}

		protected override void OnEnable()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_AchievementDataChanged>)(new Action<Evt_AchievementDataChanged>(OnAchievementDataChanged)), (((byte)(0))) != 0);
					return;
				}
				progressChange = (Action<int>)Delegate.Combine(progressChange, new Action<int>(ProGressChange));
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		private void ProGressChange(int obj)
		{
			progressOver = obj;
		}

		protected override void OnDisable()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_AchievementDataChanged>)(new Action<Evt_AchievementDataChanged>(OnAchievementDataChanged)));
					return;
				}
				progressChange = (Action<int>)Delegate.Remove(progressChange, new Action<int>(ProGressChange));
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		protected override void OnClose()
		{
			_selectedIndex = ExprUtility.Multiply((-1691519837), (0));
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__25))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PrewarmStoryViewAsync>d__26))]
		private unsafe ETTask PrewarmStoryViewAsync()
		{
			<PrewarmStoryViewAsync>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__27))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(8));
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(8));
		}

		private void RefreshNoticeList(bool playAnim = true)
		{
			int num = 3;
			List<string> list = default;
			int num3 = default;
			YIUILoopScroll<string, Item_Tab> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 10;
					break;
				case 8:
					_selectedIndex = -1;
					return;
				case 6:
					((ETTask)(((YIUILoopScroll<string, Item_Tab>)(_noticeItemScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
					return;
				case 1:
					list.Add(_categories[num3].DisplayName);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0041;
				case 9:
					((YIUILoopScroll<string, Item_Tab>)(yIUILoopScroll)).SetDataRefresh((IList<string>)(list));
					goto case 2;
				case 10:
					num = ((list.Count == 0) ? 8 : 11);
					break;
				case 11:
					if (_selectedIndex < 0)
					{
						num = 7;
						break;
					}
					goto IL_0065;
				default:
					list = new List<string>();
					list.Add("总览");
					num3 = 0;
					goto IL_0041;
				case 5:
					num = ((num3 >= _categories.Count) ? 0 : 1);
					break;
				case 4:
				{
					int num2 = (_selectedIndex = Mathf.Clamp((_selectedIndex), (0), (ExprUtility.Subtract((list.Count), (1)))));
					((YIUILoopScroll<string, Item_Tab>)(_noticeItemScroll)).ScrollToCellImmediately((num2));
					if (playAnim)
					{
						num = 6;
						break;
					}
					return;
				}
				case 7:
					_selectedIndex = 0;
					goto IL_0065;
				case 0:
					{
						YIUILoopScroll<string, Item_Tab> noticeItemScroll = _noticeItemScroll;
						if (noticeItemScroll == null)
						{
							yIUILoopScroll = noticeItemScroll;
							num = 2;
						}
						else
						{
							yIUILoopScroll = noticeItemScroll;
							num = 9;
						}
						break;
					}
					IL_0041:
					num = 5;
					break;
					IL_0065:
					num = 4;
					break;
				}
			}
		}

		private unsafe void OnAchievementDataChanged(Evt_AchievementDataChanged evt)
		{
			switch (0)
			{
			default:
			{
				int num;
				using (IEnumerator<ZoneAchievementInfo> enumerator = evt.AchieveList.GetEnumerator())
				{
					List<AchievementItemData> items = default;
					int num2 = default;
					ZoneAchievementInfo current = default;
					bool flag = default;
					CAchievement cAchievement = default;
					AchievementCategory achievementCategory = default;
					while (true)
					{
						IL_01b8:
						num = 5;
						while (true)
						{
							switch (num)
							{
							case 4:
								((AchievementItemData)(items[num2])).ApplyServerInfo((ZoneAchievementInfo)(current));
								flag = (byte)(1) != 0;
								goto IL_0206;
							case 3:
								achieveNum += 1;
								break;
							case 0:
								if (AchievementCategoryProvider.TryGet((List<AchievementCategory>)(_categories), (EShowType)((int)((CAchievement)(cAchievement)).ShowType), out achievementCategory))
								{
									num = 8;
									continue;
								}
								break;
							case 5:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0035;
							default:
								current = enumerator.Current;
								cAchievement = ((TbAchievement)(((Tables)(CfgManager.tables)).TbAchievement)).GetOrDefault((((ZoneAchievementInfo)(current)).AchieveId));
								if (cAchievement != null)
								{
									num = 0;
									continue;
								}
								break;
							case 1:
								num2 += 1;
								goto IL_017b;
							case 9:
								if (num2 < items.Count)
								{
									num = 6;
									continue;
								}
								goto IL_0206;
							case 8:
								items = achievementCategory.Items;
								flag = (byte)(0) != 0;
								num2 = 0;
								goto IL_017b;
							case 7:
								if (((AchievementPanel)(this)).GetAchievementType((ZoneAchievementInfo)(current)))
								{
									num = 3;
									continue;
								}
								break;
							case 6:
								{
									num = ((items[num2].AchievementID == ((ZoneAchievementInfo)(current)).AchieveId) ? 4 : 1);
									continue;
								}
								IL_0206:
								if (!flag)
								{
									num = 7;
									continue;
								}
								break;
								IL_017b:
								num = 9;
								continue;
							}
							goto IL_01b8;
							continue;
							end_IL_0035:
							break;
						}
						break;
					}
				}
				num = 0;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num3 = 0;
						goto IL_028e;
					case 3:
						AchievementItemData.SortForDisplay((List<AchievementItemData>)(_categories[num3].Items));
						num3 += 1;
						goto IL_028e;
					case 1:
						num = ((num3 >= _categories.Count) ? 2 : 3);
						break;
					case 2:
						{
							((AchievementPanel)(this)).RecalculateOverViewItems();
							((AchievementPanel)(this)).RedDotShow();
							((AchievementPanel)(this)).RefreshOpenedView();
							return;
						}
						IL_028e:
						num = 1;
						break;
					}
				}
			}
			}
		}

		private void RefreshOpenedView()
		{
			int num = 11;
			StoryView storyView = default;
			OverViewView overViewView = default;
			BaseView baseView = default;
			BaseView baseView2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (overViewItems.Count == 0)
					{
						return;
					}
					num = 2;
					break;
				case 9:
					if (_selectedIndex - (1) < _categories.Count)
					{
						num = 7;
						break;
					}
					return;
				case 0:
				{
					OverViewItemData overViewItemData = overViewItems[_selectedIndex];
					((VGame.YIUI.Achievement.StoryView)(storyView)).RefreshOpened((List<AchievementItemData>)(_categories[_selectedIndex - (1)].Items), (overViewItemData.CurrentValue), (overViewItemData.NeedValue));
					return;
				}
				case 12:
					if (!((GameObject)(overViewView.OwnerGameObject)).activeSelf)
					{
						return;
					}
					num = 6;
					break;
				case 5:
					if (((GameObject)(storyView.OwnerGameObject)).activeSelf)
					{
						num = 0;
						break;
					}
					return;
				case 10:
				{
					bool flag;
					(flag, baseView) = ((BasePanel)(this)).ExistView<OverViewView>();
					if (!flag)
					{
						return;
					}
					num = 8;
					break;
				}
				case 4:
				{
					bool flag2;
					(flag2, baseView2) = ((BasePanel)(this)).ExistView<VGame.YIUI.Achievement.StoryView>();
					if (flag2)
					{
						num = 3;
						break;
					}
					return;
				}
				case 6:
					((OverViewView)(overViewView)).RefreshOpened((List<OverViewItemData>)(overViewItems), (overViewItems[ExprUtility.Multiply((-1691519837), (0))].CurrentValue), (overViewItems[0].NeedValue), (progressOver));
					return;
				case 2:
					num = ((_selectedIndex != 0) ? 9 : 10);
					break;
				case 8:
					overViewView = baseView as OverViewView;
					if (overViewView == null)
					{
						return;
					}
					num = 12;
					break;
				case 3:
					storyView = baseView2 as StoryView;
					if (storyView != null)
					{
						num = 5;
						break;
					}
					return;
				default:
					if (_selectedIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					return;
				case 7:
					if (_selectedIndex < overViewItems.Count)
					{
						num = 4;
						break;
					}
					return;
				}
			}
		}

		private void RecalculateOverViewItems()
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			OverViewItemData overViewItemData = default;
			AchievementItemData current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_01e8;
				default:
					if (overViewItems.Count == _categories.Count + (1))
					{
						num = 1;
						break;
					}
					return;
				case 0:
					{
						AchievementCategory achievementCategory = _categories[num2];
						overViewItemData = overViewItems[num2 + ExprUtility.Xor((-2097817526), (-2097817525))];
						overViewItemData.NeedValue = achievementCategory.Items.Count;
						overViewItemData.CurrentValue = 0;
						List<AchievementItemData>.Enumerator enumerator = achievementCategory.Items.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0104:
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current.Status != (AchievementItemStatus)ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 0;
											continue;
										}
										goto IL_013e;
									case 0:
										if (current.Status != (AchievementItemStatus)2)
										{
											break;
										}
										goto IL_013e;
									case 1:
									{
										OverViewItemData overViewItemData2 = overViewItemData;
										overViewItemData2.CurrentValue = ExprUtility.Add((overViewItemData2.CurrentValue), (1));
										break;
									}
									case 3:
										{
											if (enumerator.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_00eb;
										}
										IL_013e:
										num = 1;
										continue;
									}
									goto IL_0104;
									continue;
									end_IL_00eb:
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
						goto IL_01ca;
					}
					IL_01ca:
					while (true)
					{
						switch (num)
						{
						case 0:
							goto IL_0213;
						case 2:
							overViewItems[ExprUtility.Multiply((-1691519837), (0))].NeedValue = achieveNum;
							overViewItems[0].CurrentValue = num3;
							return;
						}
						break;
						IL_0213:
						if (num2 >= _categories.Count)
						{
							num = 2;
							continue;
						}
						goto IL_004c;
					}
					num3 = ExprUtility.Add((num3), (overViewItemData.CurrentValue));
					num2 += 1;
					goto IL_01e8;
					IL_004c:
					num = 0;
					break;
					IL_01e8:
					num = 0;
					goto IL_01ca;
				}
			}
		}

		public void OnAchievementClaimed()
		{
			((AchievementPanel)(this)).RecalculateOverViewItems();
			((AchievementPanel)(this)).RedDotShow();
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__35))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((AchievementPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_Tab.prefab");
		}
	}
}
