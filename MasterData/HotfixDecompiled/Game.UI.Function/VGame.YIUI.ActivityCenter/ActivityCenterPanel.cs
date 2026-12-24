namespace VGame.YIUI.ActivityCenter
{
	[PanelEvent]
	public sealed class ActivityCenterPanel : ActivityCenterPanelBase, IYIUIBack, IYIUIOpen<int>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ActivityCenterPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityCenterPanel activityCenterPanel = <>4__this;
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
						int num2 = ((num == 0) ? 7 : 3);
						List<ETTask> list4 = default;
						ETTask eTTask = default;
						List<ETTask> list2 = default;
						ETTask item = default;
						while (true)
						{
							List<ETTask> list5;
							ETTask eTTask2;
							switch (num2)
							{
							case 6:
								list5 = list4;
								eTTask2 = ((ActivityViewSwitcher)(activityCenterPanel.m_Switcher)).PauseCurrentAsync();
								goto IL_01e7;
							case 7:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00e8;
							case 8:
								list5 = list4;
								eTTask2 = ((ActivityViewSwitcher)(activityCenterPanel.m_Switcher)).HideCurrentAsync();
								goto IL_01e7;
							case 2:
							{
								List<ETTask> list3 = list;
								if (!activityCenterPanel.m_StackHidden)
								{
									list4 = list3;
									num2 = 8;
								}
								else
								{
									list4 = list3;
									num2 = 6;
								}
								continue;
							}
							default:
								list.Add(((ActivityCenterPanel)(activityCenterPanel)).<>n__0());
								if (activityCenterPanel.m_Switcher != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_0137;
							case 4:
								list2.Add(item);
								goto IL_0137;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00e8;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00e8:
								num2 = 5;
								continue;
								IL_0137:
								num2 = 1;
								continue;
								IL_01e7:
								item = eTTask2;
								list2 = list5;
								num2 = 4;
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
		private struct <OpenAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ActivityCenterPanel <>4__this;

			public int actId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityCenterPanel activityCenterPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 11 : 8);
					ETTask eTTask = default;
					ActivityViewSwitcher activityViewSwitcher = default;
					ActivityRefreshCenter activityRefreshCenter2 = default;
					int num4 = default;
					int num3 = default;
					ActivityCenterComponent activityCenterComponent = default;
					ActivityRefreshCenter activityRefreshCenter3 = default;
					object obj2 = default;
					while (true)
					{
						ActivityRefreshCenter activityRefreshCenter;
						object obj;
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
						{
							((Panel_Back)(((ActivityCenterPanelBase)(activityCenterPanel)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(activityCenterPanel.BackToLobby)));
							activityCenterPanel.m_StackHidden = (byte)(0) != 0;
							ActivityViewSwitcher switcher = activityCenterPanel.m_Switcher;
							if (switcher == null)
							{
								activityViewSwitcher = switcher;
								num2 = 1;
							}
							else
							{
								activityViewSwitcher = switcher;
								num2 = 5;
							}
							continue;
						}
						case 0:
							activityRefreshCenter = activityRefreshCenter2;
							obj = null;
							goto IL_0346;
						case 5:
							((ActivityViewSwitcher)(activityViewSwitcher)).Clear();
							goto case 1;
						case 7:
							num4 = 0;
							goto IL_02e7;
						case 3:
						{
							((ActivityCenterPanel)(activityCenterPanel)).PreselectTab((num4));
							((ActivityTabList)(activityCenterPanel.m_Tabs)).Refresh((num4));
							((ETTask)(((ActivityCenterPanel)(activityCenterPanel)).PlayTabsShowAsync())).Coroutine();
							((ETTask)(((ActivityCenterPanel)(activityCenterPanel)).SelectInitialTabAsync((num3)))).Coroutine();
							((ActivityExpiredPrompt)(activityCenterPanel.m_ExpiredPrompt)).Reset();
							ActivityRefreshCenter refreshCenter = activityCenterPanel.m_RefreshCenter;
							ActivityCenterComponent activityCenterComponent2 = ((ActivityCenterPanel)(activityCenterPanel)).GetActivityCenter();
							if (activityCenterComponent2 == null)
							{
								activityCenterComponent = activityCenterComponent2;
								activityRefreshCenter2 = refreshCenter;
								num2 = 0;
							}
							else
							{
								activityCenterComponent = activityCenterComponent2;
								activityRefreshCenter2 = refreshCenter;
								num2 = 6;
							}
							continue;
						}
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ac;
						case 1:
							num2 = 10;
							continue;
						case 2:
							((ActivityRefreshCenter)(activityRefreshCenter3)).Sync((List<ActivityData>)(obj2));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00ac;
						case 10:
							activityCenterPanel.m_Tabs = new ActivityTabList(((ActivityCenterPanelBase)(activityCenterPanel)).u_ComLoopScrollVerticalLoopVerticalScrollRect, activityCenterPanel.GetActivityCenter, activityCenterPanel.OnTabSelected);
							activityCenterPanel.m_Switcher = new ActivityViewSwitcher(((ActivityCenterPanel)(activityCenterPanel)).GetViewRoot(), activityCenterPanel.m_Tabs, activityCenterPanel.GetActivityCenter, activityCenterPanel.ApplyFrameworkSkin);
							activityCenterPanel.m_RefreshCenter = new ActivityRefreshCenter(activityCenterPanel.m_ExpiredPrompt.Show);
							num3 = ((ActivityCenterPanel)(activityCenterPanel)).ResolveTargetActId((actId));
							num4 = ((ActivityViewSwitcher)(activityCenterPanel.m_Switcher)).GetIndex((num3));
							if (num4 < 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_02e7;
						case 6:
							activityRefreshCenter = activityRefreshCenter2;
							obj = activityCenterComponent.SortedList;
							goto IL_0346;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0346:
							obj2 = obj;
							activityRefreshCenter3 = activityRefreshCenter;
							num2 = 2;
							continue;
							IL_00ac:
							num2 = 9;
							continue;
							IL_02e7:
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
		private struct <PlayTabsShowAsync>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ActivityCenterPanel <>4__this;

			private ActivityTabList <tabs>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityCenterPanel activityCenterPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							<tabs>5__2 = activityCenterPanel.m_Tabs;
							if (<tabs>5__2 != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 3:
							((ActivityTabList)(<tabs>5__2)).SnapSelection();
							eTTask = ((ETTask)(((ActivityTabList)(<tabs>5__2)).PlayTabsAnim((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_019e;
						case 0:
							if (<tabs>5__2 == activityCenterPanel.m_Tabs)
							{
								num2 = 4;
								continue;
							}
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019e;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (activityCenterPanel.m_Tabs == null)
							{
								break;
							}
							num2 = 0;
							continue;
						case 4:
							{
								((ActivityTabList)(<tabs>5__2)).SnapSelection();
								break;
							}
							IL_019e:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<tabs>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<tabs>5__2 = null;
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
		private struct <SelectInitialTabAsync>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ActivityCenterPanel <>4__this;

			public int actId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActivityCenterPanel activityCenterPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 9);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							if (((ETTask<bool>)(eTTask2)).GetResult())
							{
								break;
							}
							num2 = 5;
							continue;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 10 : 6);
							continue;
						case 8:
							Log.LogWarning((string)("[Act][Center] 跳转指定的活动不在展示列表，回落到首个页签 actId={0}"), (actId));
							goto IL_010d;
						case 5:
							if (actId > 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_010d;
						case 6:
							eTTask2 = ((ETTask<bool>)(((ActivityViewSwitcher)(activityCenterPanel.m_Switcher)).TrySwitchToAsync((actId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0145;
						case 0:
							eTTask = ((ETTask)(((ActivityViewSwitcher)(activityCenterPanel.m_Switcher)).SelectFirstAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_006c;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						case 4:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0145;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_006c:
							num2 = 1;
							continue;
							IL_0145:
							num2 = 7;
							continue;
							IL_010d:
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

		private const string ViewRootName = "ActivityViewRoot";

		private readonly ActivityExpiredPrompt m_ExpiredPrompt = new ActivityExpiredPrompt();

		private ActivityTabList m_Tabs;

		private ActivityViewSwitcher m_Switcher;

		private ActivityRefreshCenter m_RefreshCenter;

		private bool m_StackHidden;

		protected override ETTask<bool> OnOpen()
		{
			return ((ActivityCenterPanel)(this)).OpenAsync((ExprUtility.Multiply((-1691519837), (0))));
		}

		public ETTask<bool> OnOpen(int actId)
		{
			return ((ActivityCenterPanel)(this)).OpenAsync((actId));
		}

		[AsyncStateMachine(typeof(<OpenAsync>d__8))]
		private unsafe ETTask<bool> OpenAsync(int actId)
		{
			<OpenAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.actId = actId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__9))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnable()
		{
			int num = 0;
			ActivityTabList activityTabList = default;
			ActivityViewSwitcher activityViewSwitcher = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((ActivityTabList)(activityTabList)).RefreshVisibleRedDots();
					goto case 1;
				default:
					if (!m_StackHidden)
					{
						return;
					}
					num = 2;
					break;
				case 3:
				{
					ActivityViewSwitcher switcher = m_Switcher;
					if (switcher == null)
					{
						activityViewSwitcher = switcher;
						num = 4;
					}
					else
					{
						activityViewSwitcher = switcher;
						num = 6;
					}
					break;
				}
				case 2:
				{
					m_StackHidden = (byte)(0) != 0;
					ActivityTabList tabs = m_Tabs;
					if (tabs == null)
					{
						activityTabList = tabs;
						num = 1;
					}
					else
					{
						activityTabList = tabs;
						num = 5;
					}
					break;
				}
				case 4:
					return;
				case 1:
					num = 3;
					break;
				case 6:
					((ETTask)(((ActivityViewSwitcher)(activityViewSwitcher)).ResumeCurrentAsync())).Coroutine();
					return;
				}
			}
		}

		protected override void OnClose()
		{
			int num = 2;
			ActivityRefreshCenter activityRefreshCenter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((ActivityRefreshCenter)(activityRefreshCenter)).Release();
					return;
				}
				ActivityRefreshCenter refreshCenter = m_RefreshCenter;
				if (refreshCenter == null)
				{
					activityRefreshCenter = refreshCenter;
					num = 1;
				}
				else
				{
					activityRefreshCenter = refreshCenter;
					num = 0;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 5;
			ActivityRefreshCenter activityRefreshCenter = default;
			ActivityViewSwitcher activityViewSwitcher = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					ActivityRefreshCenter refreshCenter = m_RefreshCenter;
					if (refreshCenter == null)
					{
						activityRefreshCenter = refreshCenter;
						num = 3;
					}
					else
					{
						activityRefreshCenter = refreshCenter;
						num = 4;
					}
					break;
				}
				case 1:
					((ActivityViewSwitcher)(activityViewSwitcher)).Clear();
					goto case 0;
				case 4:
					((ActivityRefreshCenter)(activityRefreshCenter)).Release();
					goto case 3;
				case 3:
					num = 2;
					break;
				case 0:
					num = 6;
					break;
				case 2:
				{
					m_RefreshCenter = null;
					ActivityViewSwitcher switcher = m_Switcher;
					if (switcher == null)
					{
						activityViewSwitcher = switcher;
						num = 0;
					}
					else
					{
						activityViewSwitcher = switcher;
						num = 1;
					}
					break;
				}
				case 6:
					m_Switcher = null;
					m_Tabs = null;
					return;
				}
			}
		}

		protected override void OnEventCloseAction()
		{
			((ActivityCenterPanel)(this)).BackToLobby();
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(0x7FE0CA88 ^ 2145438343));
		}

		private void OnTabSelected(ActivityData data)
		{
			ActivityCenterComponent activityCenterComponent = default;
						goto __obf_state_1095_default;
			__obf_state_1095_default:
				if (m_Switcher == null)
				{
					return;
				}
				goto __obf_state_1095_3;
			__obf_state_1095_2:
				((ETTask)(((ActivityCenterComponent)(activityCenterComponent)).ReportQuestionnaireRedDotRead((data.ActId)))).Coroutine();
				goto IL_0082;
			__obf_state_1095_4:
				activityCenterComponent = ((ActivityCenterPanel)(this)).GetActivityCenter();
				if (activityCenterComponent != null)
				{
					goto __obf_state_1095_2;
				}
				goto IL_0082;
			__obf_state_1095_3:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30014), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				if (data != null)
				{
					goto __obf_state_1095_5;
				}
				goto IL_0082;
			__obf_state_1095_5:
				if (data.Type == (EActShowType)6)
				{
					goto __obf_state_1095_4;
				}
				goto IL_0082;
			__obf_state_1095_1:
				{
					((ETTask)(((ActivityViewSwitcher)(m_Switcher)).SwitchAsync((ActivityData)(data)))).Coroutine();
					return;
				}
			IL_0082:
				goto __obf_state_1095_1;


		}

		private void PreselectTab(int index)
		{
			int actId = default;
			ActivityCenterComponent activityCenterComponent = default;
						goto __obf_state_1096_default;
			__obf_state_1096_3:
				actId = activityCenterComponent.SortedList[index].ActId;
				if (activityCenterComponent.SelectedActId == actId)
				{
					return;
				}
				goto __obf_state_1096_1;
			__obf_state_1096_4:
				if (index >= activityCenterComponent.SortedList.Count)
				{
					return;
				}
				goto __obf_state_1096_3;
			__obf_state_1096_0:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1096_4;
				}
				return;
			__obf_state_1096_default:
				activityCenterComponent = ((ActivityCenterPanel)(this)).GetActivityCenter();
				if (activityCenterComponent == null)
				{
					return;
				}
				goto __obf_state_1096_0;
			__obf_state_1096_1:
				((ActivityCenterComponent)(activityCenterComponent)).SelectActivity((actId));
				return;


		}

		[AsyncStateMachine(typeof(<PlayTabsShowAsync>d__17))]
		private unsafe ETTask PlayTabsShowAsync()
		{
			<PlayTabsShowAsync>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SelectInitialTabAsync>d__18))]
		private unsafe ETTask SelectInitialTabAsync(int actId)
		{
			<SelectInitialTabAsync>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.actId = actId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int ResolveTargetActId(int jumpActId)
		{
			switch (0)
			{
			default:
			{
				int result = ActivityCenterComponentSystem.ConsumePendingRestoreActId();
				if (jumpActId > ExprUtility.Multiply((-1691519837), (0)))
				{
					return jumpActId;
				}
				return result;
			}
			}
		}

		private RectTransform GetViewRoot()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return OwnerRectTransform;
				}
				RectTransform rectTransform = ((Transform)(OwnerRectTransform)).FindChildByName((string)("ActivityViewRoot")) as RectTransform;
				if (!(UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return rectTransform;
			}
		}

		private void ApplyFrameworkSkin(ActivityData data)
		{
		}

		private ActivityCenterComponent GetActivityCenter()
		{
			return ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
		}

		public void OnActivityListChanged()
		{
			int num = 7;
			ActivityViewSwitcher activityViewSwitcher2 = default;
			ActivityTabList activityTabList = default;
			ActivityCenterComponent activityCenterComponent = default;
			ActivityViewSwitcher activityViewSwitcher = default;
			ActivityRefreshCenter activityRefreshCenter = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = 4;
					break;
				case 10:
					num = 1;
					break;
				case 1:
				{
					ActivityViewSwitcher switcher2 = m_Switcher;
					if (switcher2 == null)
					{
						activityViewSwitcher2 = switcher2;
						num = 8;
					}
					else
					{
						activityViewSwitcher2 = switcher2;
						num = 11;
					}
					break;
				}
				case 13:
					((ActivityTabList)(activityTabList)).Refresh((((ActivityTabList)(m_Tabs)).IndexOf((activityCenterComponent.SelectedActId))));
					goto case 10;
				case 8:
					num = 2;
					break;
				case 0:
					activityCenterComponent = ((ActivityCenterPanel)(this)).GetActivityCenter();
					if (activityCenterComponent != null)
					{
						num = 9;
						break;
					}
					return;
				default:
					if (!((UIBase)(this)).ActiveSelf)
					{
						return;
					}
					num = 0;
					break;
				case 11:
					((ActivityViewSwitcher)(activityViewSwitcher2)).EnsureSelected();
					goto case 8;
				case 9:
				{
					ActivityViewSwitcher switcher = m_Switcher;
					if (switcher == null)
					{
						activityViewSwitcher = switcher;
						num = 5;
					}
					else
					{
						activityViewSwitcher = switcher;
						num = 3;
					}
					break;
				}
				case 3:
					((ActivityViewSwitcher)(activityViewSwitcher)).RecycleNotIn((List<ActivityData>)(activityCenterComponent.SortedList));
					goto case 5;
				case 2:
				{
					ActivityRefreshCenter refreshCenter = m_RefreshCenter;
					if (refreshCenter == null)
					{
						activityRefreshCenter = refreshCenter;
						num = 12;
					}
					else
					{
						activityRefreshCenter = refreshCenter;
						num = 6;
					}
					break;
				}
				case 4:
				{
					ActivityTabList tabs = m_Tabs;
					if (tabs == null)
					{
						activityTabList = tabs;
						num = 10;
					}
					else
					{
						activityTabList = tabs;
						num = 13;
					}
					break;
				}
				case 12:
					return;
				case 6:
					((ActivityRefreshCenter)(activityRefreshCenter)).Sync((List<ActivityData>)(activityCenterComponent.SortedList));
					return;
				}
			}
		}

		public void OnActRedDotChanged(int actId)
		{
			int num = 0;
			ActivityTabList activityTabList = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				default:
					if (((UIBase)(this)).ActiveSelf)
					{
						num = 3;
						break;
					}
					return;
				case 3:
				{
					ActivityTabList tabs = m_Tabs;
					if (tabs == null)
					{
						activityTabList = tabs;
						num = 1;
					}
					else
					{
						activityTabList = tabs;
						num = 2;
					}
					break;
				}
				case 2:
					((ActivityTabList)(activityTabList)).RefreshRedDot((actId));
					return;
				}
			}
		}

		public void OnActivityDataChanged(int actId)
		{
			int num = 7;
			ActivityCenterComponent activityCenterComponent = default;
			ActivityData activityData = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					if (((ActivityViewSwitcher)(m_Switcher)).IsSwitching((actId)))
					{
						return;
					}
					num = 2;
					break;
				case 0:
					obj = null;
					goto IL_00cb;
				case 1:
					obj = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((actId));
					goto IL_00cb;
				case 2:
				{
					ActivityCenterComponent activityCenterComponent2 = ((ActivityCenterPanel)(this)).GetActivityCenter();
					if (activityCenterComponent2 == null)
					{
						activityCenterComponent = activityCenterComponent2;
						num = 0;
					}
					else
					{
						activityCenterComponent = activityCenterComponent2;
						num = 1;
					}
					break;
				}
				case 6:
					activityData = (ActivityData)obj2;
					if (activityData == null)
					{
						return;
					}
					num = 5;
					break;
				default:
					if (((UIBase)(this)).ActiveSelf)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					if (m_Switcher == null)
					{
						return;
					}
					num = 4;
					break;
				case 5:
					{
						((ActivityViewSwitcher)(m_Switcher)).RefreshActivity((actId), (ActivityData)(activityData));
						return;
					}
					IL_00cb:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		private void BackToLobby()
		{
			SystemDomainComponent systemDomainComponent = default;
						goto __obf_state_1097_default;
			__obf_state_1097_default:
				systemDomainComponent = ((Entity)(YIUIComponent.ClientScene)).SystemDomainComp();
				if (systemDomainComponent == null)
				{
					return;
				}
				goto __obf_state_1097_2;
			__obf_state_1097_2:
				if (((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)(17)))
				{
					goto __obf_state_1097_1;
				}
				return;
			__obf_state_1097_1:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((499375003));
					ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}


		}

		public void DoBackClose(PanelInfo info)
		{
			m_StackHidden = (byte)(1) != 0;
		}

		public void DoBackAdd(PanelInfo info)
		{
		}

		public void DoBackHome(PanelInfo info)
		{
			((ActivityCenterPanel)(this)).BackToLobby();
		}
	}
}
