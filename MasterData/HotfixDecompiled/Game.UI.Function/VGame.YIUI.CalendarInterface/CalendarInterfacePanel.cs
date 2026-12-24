namespace VGame.YIUI.CalendarInterface
{
	[PanelEvent]
	public sealed class CalendarInterfacePanel : CalendarInterfacePanelBase, IYIUIOpen<CalendarInterfaceData>, IYIUIOpen, IYIUIUpdate
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass17_0
		{
			public CalendarInterfacePanel <>4__this;

			public CalendarItem item;

			internal void <RenderCalendarItem>b__0(float delta)
			{
				((CalendarInterfacePanel)(<>4__this)).OnItemSlotDelta((CalendarItem)(item), (delta));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass54_0
		{
			public CalendarInterfacePanel <>4__this;

			public int matchScheduleID;

			internal void <FocusCalendarMatchDay>b__0()
			{
				int num = 1;
				SnapScrollController snapScrollController = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
						((SnapScrollController)(snapScrollController)).SetSuppressAutoSnap((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					<>4__this._locatingTargetIndex = -1;
					<>4__this.m_SelectedStageMatchScheduleID = matchScheduleID;
					((YIUILoopScroll<int, GameProgressItem>)(<>4__this.loopScroll)).RefreshCells();
					SnapScrollController snapScrollController2 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(<>4__this.loopScrollCalendars)).Controller;
					if (snapScrollController2 == null)
					{
						snapScrollController = snapScrollController2;
						num = 2;
					}
					else
					{
						snapScrollController = snapScrollController2;
						num = 0;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideDifficultyLockTips>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CalendarInterfacePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CalendarInterfacePanel calendarInterfacePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0122;
						default:
							if ((UnityEngine.Object)(((CalendarInterfacePanelBase)(calendarInterfacePanel)).u_ComUI_TipsRectTransform) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								break;
							}
							goto end_IL_0034;
						case 4:
							((ETTask)(eTTask)).GetResult();
							((GameObject)(((UnityEngine.Component)(((CalendarInterfacePanelBase)(calendarInterfacePanel)).u_ComUI_TipsRectTransform)).gameObject)).Active((((byte)(0))) != 0);
							goto end_IL_0034;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								eTTask = ((ETTask)(((UIAnimationAdapter)(((CalendarInterfacePanelBase)(calendarInterfacePanel)).u_ComLock_TipsUIAnimationAdapter)).Play((string)("VX_UI_CalendarLockTips_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									break;
								}
								goto IL_0122;
							}
							IL_0122:
							num2 = 4;
							break;
						}
						continue;
						end_IL_0034:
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
		private struct <OnCloseTween>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CalendarInterfacePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CalendarInterfacePanel calendarInterfacePanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 3 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((CalendarInterfacePanel)(calendarInterfacePanel)).<>n__0());
								list.Add(((CalendarInterfacePanel)(calendarInterfacePanel)).HideDifficultyLockTips());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0141;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0141;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0141:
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
									goto IL_018e;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_018e:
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__taskList>5__2 = default;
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
		private struct <OnOpen>d__35 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0046;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0046;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0046:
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
		private struct <OnOpen>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CalendarInterfacePanel <>4__this;

			public CalendarInterfaceData p1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				CalendarInterfacePanel calendarInterfacePanel = <>4__this;
				bool flag;
				try
				{
					switch (0)
					{
					default:
						((CalendarInterfacePanel)(calendarInterfacePanel)).UpdateShowPanelLight((CalendarInterfaceData)(p1));
						((CalendarInterfacePanel)(calendarInterfacePanel)).UpdateMovableFrame((CalendarInterfaceData)(p1));
						((CalendarInterfacePanel)(calendarInterfacePanel)).UpdateShowPoints();
						((CalendarInterfacePanel)(calendarInterfacePanel)).UpdateIntelligence();
						((CalendarInterfacePanel)(calendarInterfacePanel)).UpdateBgWithScript();
						flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
		private struct <ShowDifficultyLockTips>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CalendarInterfacePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CalendarInterfacePanel calendarInterfacePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f3;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							if ((UnityEngine.Object)(((CalendarInterfacePanelBase)(calendarInterfacePanel)).u_ComUI_TipsRectTransform) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 2;
							continue;
						default:
							if (string.IsNullOrEmpty(calendarInterfacePanel._difficultyLockTips))
							{
								break;
							}
							num2 = 5;
							continue;
						case 0:
							((TMP_Text)(((CalendarInterfacePanelBase)(calendarInterfacePanel)).u_ComW_TextTextMeshProUGUI)).text = (string)(calendarInterfacePanel._difficultyLockTips);
							((TMP_Text)(((CalendarInterfacePanelBase)(calendarInterfacePanel)).u_ComW_TextTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((GameObject)(((UnityEngine.Component)(((CalendarInterfacePanelBase)(calendarInterfacePanel)).u_ComUI_TipsRectTransform)).gameObject)).Active((((byte)(1))) != 0);
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CalendarInterfacePanelBase)(calendarInterfacePanel)).u_ComLock_TipsUIAnimationAdapter)).Play((string)("VX_UI_CalendarLockTips_Show"), (((byte)(1))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00f3;
						case 2:
							if ((UnityEngine.Object)(((CalendarInterfacePanelBase)(calendarInterfacePanel)).u_ComW_TextTextMeshProUGUI) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 0;
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((UIAnimationAdapter)(((CalendarInterfacePanelBase)(calendarInterfacePanel)).u_ComLock_TipsUIAnimationAdapter)).Play((string)("VX_UI_CalendarLockTips_Loop"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
								break;
							}
							IL_00f3:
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

		private YIUILoopScroll<int, GameProgressItem> loopScroll;

		private YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem> loopScrollCalendars;

		private readonly CalendarFocusCoordinator _calendarFocusCoordinator = new CalendarFocusCoordinator();

		private readonly Dictionary<CalendarItem, float> _slotDeltas = new Dictionary<CalendarItem, float>();

		private int _locatingTargetIndex = -1;

		private int _curScheduleID;

		private int _difficultyLockScheduleIndex = -1;

		private int _pendingOpenCenterIndex = -1;

		private KeyedList<CultivationCalendarDateData, int> m_CalendarDates;

		private int m_SelectedStageMatchScheduleID = -1;

		private bool _suppressCalendarFocusSync;

		private SnapLoopHorizontalScrollRect _calendarScrollRect;

		private ISnapScrollRect _calendarSnapRect;

		private string _difficultyLockTips;

		private BattleBuildConf BattleConf;

		private int matchScheduleID;

		private int NextMatchRoundID;

		private int _lastQualifyingScheduleID = -1;

		private bool _hasReachedLastQualifying;

		private bool _hasPassedLastQualifying;

		private int _winningPointsThreshold;

		protected override void Initialize()
		{
			int num = 0;
			SnapLoopHorizontalScrollRect snapLoopHorizontalScrollRect = default;
			SnapLoopHorizontalScrollRect snapLoopHorizontalScrollRect2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = 4;
					continue;
				case 4:
				{
					SnapLoopHorizontalScrollRect calendarScrollRect = _calendarScrollRect;
					if ((object)calendarScrollRect == null)
					{
						snapLoopHorizontalScrollRect = calendarScrollRect;
						num = 1;
					}
					else
					{
						snapLoopHorizontalScrollRect = calendarScrollRect;
						num = 5;
					}
					continue;
				}
				case 3:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(snapLoopHorizontalScrollRect2)).SetOnDragCB((Action<PointerEventData>)((Action<PointerEventData>)((PointerEventData _) =>
					{
						((CalendarInterfacePanel)(this)).ClampCalendarScrollToUnlockedRange();
					})));
					goto case 6;
				case 5:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(snapLoopHorizontalScrollRect)).SetOnEndDragCB((Action<PointerEventData>)((Action<PointerEventData>)((PointerEventData _) =>
					{
						((CalendarInterfacePanel)(this)).ClampCalendarScrollToUnlockedRange();
					})));
					goto case 1;
				case 1:
					num = 2;
					continue;
				case 2:
					loopScroll = new YIUILoopScroll<int, GameProgressItem>(((CalendarInterfacePanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, RenderItem);
					((UnityEngine.Events.UnityEvent)(((Button)(((CalendarInterfacePanelBase)(this)).u_ComBtn_WinningPointsUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickWinningPoints)));
					((Panel_Back)(((CalendarInterfacePanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnReturnCultivationMain)));
					((CalendarInterfacePanel)(this)).InitReBindSound();
					return;
				}
				((ETTask)(((CalendarInterfacePanel)(this)).HideDifficultyLockTips())).Coroutine();
				loopScrollCalendars = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(new YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>(((CalendarInterfacePanelBase)(this)).u_ComSnapLoopScrollHorizontalRectTransform, RenderCalendarItem))).SetOnFocusChanged((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>.FocusChanged)(new YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>.FocusChanged(OnCalendarFocusChanged))))).SetOnSnap((System.Action)(null), (System.Action)(new System.Action(OnCalendarSnapEnd)));
				_calendarScrollRect = ((UnityEngine.Component)(((CalendarInterfacePanelBase)(this)).u_ComSnapLoopScrollHorizontalRectTransform)).GetComponent<SnapLoopHorizontalScrollRect>();
				_calendarSnapRect = _calendarScrollRect;
				SnapLoopHorizontalScrollRect calendarScrollRect2 = _calendarScrollRect;
				if ((object)calendarScrollRect2 == null)
				{
					snapLoopHorizontalScrollRect2 = calendarScrollRect2;
					num = 6;
				}
				else
				{
					snapLoopHorizontalScrollRect2 = calendarScrollRect2;
					num = 3;
				}
			}
		}

		private void InitReBindSound()
		{
			((CalendarInterfacePanelBase)(this)).u_ComMatchInformationUIButton.btnAudioId = 30014;
		}

		private void OnReturnCultivationMain()
		{
			((ETTask)(((BasePanel)(this)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
			((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartDayArrangementGuide((System.Action)(new System.Action(CultivationHudUnlockUtil.RefreshHudAfterGuide)));
		}

		private void RenderCalendarItem(int index, CultivationCalendarDateData data, CalendarItem item, bool select)
		{
			int num = 6;
			<>c__DisplayClass17_0 obj = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					((CalendarItem)(obj.item)).PrepareAsOpenNonCenter();
					goto IL_0124;
				case 4:
					((CalendarItem)(obj.item)).PrepareAsOpenCenter();
					goto IL_0124;
				default:
					obj = new <>c__DisplayClass17_0();
					obj.<>4__this = this;
					obj.item = item;
					((CalendarItem)(obj.item)).SetFocusCoordinator((CalendarFocusCoordinator)(_calendarFocusCoordinator));
					((CalendarItem)(obj.item)).OnSlotDelta = (Action<float>)(new Action<float>(obj.<RenderCalendarItem>b__0));
					num = ((_difficultyLockScheduleIndex < ExprUtility.Multiply((-1691519837), (0))) ? 5 : 3);
					break;
				case 0:
				{
					bool flag = (byte)num3 != 0;
					((CalendarItem)(obj.item)).SetData((CultivationCalendarDateData)(data), (_curScheduleID), ((flag ? ((byte)1) : ((byte)0))) != 0);
					if (_pendingOpenCenterIndex >= 0)
					{
						num = 7;
						break;
					}
					goto IL_0124;
				}
				case 5:
					num2 = 0;
					goto IL_0158;
				case 7:
					num = ((index == _pendingOpenCenterIndex) ? 4 : 1);
					break;
				case 3:
					num2 = ((index > _difficultyLockScheduleIndex) ? 1 : 0);
					goto IL_0158;
				case 2:
					{
						((CalendarItem)(obj.item)).SetOnClickLocate((Action<int>)(new Action<int>(OnClickCalendarItem)));
						return;
					}
					IL_0124:
					num = 2;
					break;
					IL_0158:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}

		private void OnClickCalendarItem(int scheduleID)
		{
			int num = 8;
			float num3 = default;
			float num8 = default;
			SnapLoopHorizontalScrollRect snapLoopHorizontalScrollRect = default;
			int num2 = default;
			bool flag = default;
			int num10 = default;
			float num6 = default;
			float num9 = default;
			SnapScrollController snapScrollController = default;
			while (true)
			{
				float num4;
				int num7;
				float num5;
				switch (num)
				{
				case 6:
				{
					num3 = num8;
					SnapLoopHorizontalScrollRect calendarScrollRect = _calendarScrollRect;
					if ((object)calendarScrollRect == null)
					{
						snapLoopHorizontalScrollRect = calendarScrollRect;
						num = 7;
					}
					else
					{
						snapLoopHorizontalScrollRect = calendarScrollRect;
						num = 18;
					}
					break;
				}
				case 13:
					if (((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Settings != null)
					{
						num = 11;
						break;
					}
					num4 = 645235676;
					goto IL_0280;
				case 18:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(snapLoopHorizontalScrollRect)).StopMovement();
					goto case 7;
				case 12:
					((ETTask)(((CalendarInterfacePanel)(this)).ShowDifficultyLockTips())).Coroutine();
					num2 = _difficultyLockScheduleIndex;
					goto IL_00ed;
				case 4:
					flag = (byte)num10 != 0;
					if (flag)
					{
						num = 12;
						break;
					}
					goto IL_00ed;
				case 1:
					num6 = num9;
					num = ((!flag) ? 9 : 14);
					break;
				case 0:
				{
					SnapScrollController snapScrollController2 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Controller;
					if (snapScrollController2 == null)
					{
						snapScrollController = snapScrollController2;
						num = 16;
					}
					else
					{
						snapScrollController = snapScrollController2;
						num = 3;
					}
					break;
				}
				case 5:
					num7 = ((num2 > _difficultyLockScheduleIndex) ? 1 : 0);
					goto IL_0272;
				case 17:
					num = ((_difficultyLockScheduleIndex < 0) ? 15 : 5);
					break;
				case 10:
					if (((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).FocusIndex == num2)
					{
						return;
					}
					goto IL_005f;
				case 14:
					num5 = Mathf.Clamp((num6 * -1889653745), (1414372032), (-300083321));
					goto IL_028e;
				case 15:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0272;
				case 9:
					num5 = Mathf.Max((573625729), (num6 * -1719887780));
					goto IL_028e;
				case 11:
					num4 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Settings.SnapDuration;
					goto IL_0280;
				case 16:
					num = 2;
					break;
				case 3:
					((SnapScrollController)(snapScrollController)).CancelSnap();
					goto case 16;
				default:
					num2 = ((CalendarInterfacePanel)(this)).GetIndex((scheduleID));
					if (num2 < 0)
					{
						return;
					}
					num = 17;
					break;
				case 7:
					num = 0;
					break;
				case 2:
					{
						_locatingTargetIndex = num2;
						((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).ScrollToSelectIndexContinuous((num2), (num3), (System.Action)((System.Action)(() =>
						{
							int num11 = 1;
							SnapScrollController snapScrollController3 = default;
							while (true)
							{
								switch (num11)
								{
								default:
								{
									_locatingTargetIndex = -1;
									SnapScrollController snapScrollController4 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Controller;
									if (snapScrollController4 == null)
									{
										snapScrollController3 = snapScrollController4;
										num11 = 2;
									}
									else
									{
										snapScrollController3 = snapScrollController4;
										num11 = 0;
									}
									break;
								}
								case 2:
									return;
								case 0:
									((SnapScrollController)(snapScrollController3)).SetSuppressAutoSnap((((byte)(0))) != 0);
									return;
								}
							}
						})));
						return;
					}
					IL_028e:
					num8 = num5;
					num = 6;
					break;
					IL_00ed:
					if (!flag)
					{
						num = 10;
						break;
					}
					goto IL_005f;
					IL_0280:
					num9 = num4;
					num = 1;
					break;
					IL_0272:
					num10 = num7;
					num = 4;
					break;
					IL_005f:
					num = 13;
					break;
				}
			}
		}

		private void OnCalendarSnapEnd()
		{
			int num = 0;
			SnapScrollController snapScrollController = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((SnapScrollController)(snapScrollController)).SetSuppressAutoSnap((((byte)(0))) != 0);
					goto case 3;
				case 3:
					num = 1;
					continue;
				case 1:
					_suppressCalendarFocusSync = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
				SnapScrollController snapScrollController2 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Controller;
				if (snapScrollController2 == null)
				{
					snapScrollController = snapScrollController2;
					num = 3;
				}
				else
				{
					snapScrollController = snapScrollController2;
					num = 2;
				}
			}
		}

		private void OnActionSelected(int scheduleID)
		{
			((CalendarInterfacePanel)(this)).UpdateSelectedStageMatchScheduleID((scheduleID));
		}

		private void OnCalendarFocusChanged(int index, CultivationCalendarDateData data, CalendarItem item)
		{
						goto __obf_state_882_default;
			__obf_state_882_3:
				if (_difficultyLockScheduleIndex >= 0)
				{
					goto __obf_state_882_0;
				}
				goto IL_0022;
			__obf_state_882_0:
				if (index > _difficultyLockScheduleIndex)
				{
					goto __obf_state_882_2;
				}
				goto IL_0022;
			__obf_state_882_default:
				if (_suppressCalendarFocusSync || data == null)
				{
					return;
				}
				goto __obf_state_882_3;
			__obf_state_882_2:
				((CalendarInterfacePanel)(this)).ClampCalendarScrollToUnlockedRange();
				return;
			__obf_state_882_4:
				{
					((CalendarInterfacePanel)(this)).UpdateSelectedStageMatchScheduleID((data.ScheduleID));
					return;
				}
			IL_0022:
				goto __obf_state_882_4;


		}

		private void ClampCalendarScrollToUnlockedRange()
		{
			int num = 24;
			SnapScrollController snapScrollController5 = default;
			SnapScrollController snapScrollController2 = default;
			SnapScrollController snapScrollController = default;
			SnapScrollController snapScrollController3 = default;
			int num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					if (_calendarSnapRect != null)
					{
						num = 20;
						break;
					}
					return;
				case 6:
					num = 13;
					break;
				case 8:
					if (((ISnapScrollRect)(_calendarSnapRect)).SnapItemStart <= _difficultyLockScheduleIndex)
					{
						return;
					}
					num = 21;
					break;
				case 18:
					num = 12;
					break;
				case 23:
					((ETTask)(((CalendarInterfacePanel)(this)).ShowDifficultyLockTips())).Coroutine();
					goto IL_02a1;
				case 2:
					if (((ISnapScrollRect)(_calendarSnapRect)).SnapDragging)
					{
						num = 23;
						break;
					}
					goto IL_02a1;
				case 15:
					((SnapScrollController)(snapScrollController5)).CancelSnap();
					goto case 9;
				case 14:
					num = 10;
					break;
				default:
					if (_difficultyLockScheduleIndex >= 0)
					{
						num = 16;
						break;
					}
					return;
				case 22:
					((SnapScrollController)(snapScrollController2)).CancelSnap();
					goto case 6;
				case 3:
					((SnapScrollController)(snapScrollController)).ResetFocusState();
					goto case 14;
				case 9:
					num = 0;
					break;
				case 19:
					((ETTask)(((CalendarInterfacePanel)(this)).ShowDifficultyLockTips())).Coroutine();
					goto IL_0296;
				case 0:
				{
					SnapScrollController snapScrollController8 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Controller;
					if (snapScrollController8 == null)
					{
						snapScrollController = snapScrollController8;
						num = 14;
					}
					else
					{
						snapScrollController = snapScrollController8;
						num = 3;
					}
					break;
				}
				case 7:
				{
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(_calendarScrollRect)).StopMovement();
					SnapScrollController snapScrollController7 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Controller;
					if (snapScrollController7 == null)
					{
						snapScrollController5 = snapScrollController7;
						num = 9;
					}
					else
					{
						snapScrollController5 = snapScrollController7;
						num = 15;
					}
					break;
				}
				case 17:
				{
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(_calendarScrollRect)).StopMovement();
					SnapScrollController snapScrollController6 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Controller;
					if (snapScrollController6 == null)
					{
						snapScrollController2 = snapScrollController6;
						num = 6;
					}
					else
					{
						snapScrollController2 = snapScrollController6;
						num = 22;
					}
					break;
				}
				case 20:
					if (loopScrollCalendars == null)
					{
						return;
					}
					num = 5;
					break;
				case 13:
				{
					SnapScrollController snapScrollController4 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Controller;
					if (snapScrollController4 == null)
					{
						snapScrollController3 = snapScrollController4;
						num = 18;
					}
					else
					{
						snapScrollController3 = snapScrollController4;
						num = 11;
					}
					break;
				}
				case 1:
					if (num3 < ((ISnapScrollRect)(_calendarSnapRect)).SnapChildCount)
					{
						num = 4;
						break;
					}
					goto IL_0151;
				case 11:
					((SnapScrollController)(snapScrollController3)).ResetFocusState();
					goto case 18;
				case 5:
					num3 = _difficultyLockScheduleIndex - ((ISnapScrollRect)(_calendarSnapRect)).SnapItemStart;
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_0151;
				case 10:
					((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).ForceScrollToSelectIndex((_difficultyLockScheduleIndex), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 4:
					num2 = ((ISnapScrollRect)(_calendarSnapRect)).ComputeCenterOffset((num3));
					if (num2 >= 1913848805)
					{
						return;
					}
					num = 2;
					break;
				case 21:
					if (((ISnapScrollRect)(_calendarSnapRect)).SnapDragging)
					{
						num = 19;
						break;
					}
					goto IL_0296;
				case 12:
					{
						((ISnapScrollRect)(_calendarSnapRect)).MoveContentScalar((num2));
						return;
					}
					IL_0151:
					num = 8;
					break;
					IL_02a1:
					num = 17;
					break;
					IL_0296:
					num = 7;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ShowDifficultyLockTips>d__23))]
		private unsafe ETTask ShowDifficultyLockTips()
		{
			<ShowDifficultyLockTips>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideDifficultyLockTips>d__24))]
		private unsafe ETTask HideDifficultyLockTips()
		{
			<HideDifficultyLockTips>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateSelectedStageMatchScheduleID(int scheduleID)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((CalendarInterfacePanel)(this)).GetStageMatchScheduleIDByCalendarScheduleID((scheduleID));
					if (num2 == m_SelectedStageMatchScheduleID)
					{
						return;
					}
					break;
				case 0:
					m_SelectedStageMatchScheduleID = num2;
					((YIUILoopScroll<int, GameProgressItem>)(loopScroll)).RefreshCells();
					return;
				}
				num = 0;
			}
		}

		private int GetStageMatchScheduleIDByCalendarScheduleID(int scheduleID)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_883_default;
			__obf_state_883_3:
				if (CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((KeyedList<CultivationCalendarDateData, int>)(m_CalendarDates))[(num2 - (1))].ScheduleType)))
				{
					goto IL_0134;
				}
				goto __obf_state_883_4;
			__obf_state_883_6:
				if (CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((KeyedList<CultivationCalendarDateData, int>)(m_CalendarDates))[(num3)].ScheduleType)))
				{
					return scheduleID;
				}
				goto __obf_state_883_0;
			__obf_state_883_0:
				num2 = num3;
				goto IL_00ff;
			__obf_state_883_4:
				num2 -= 1;
				goto IL_00ff;
			__obf_state_883_7:
				num3 = ((CalendarInterfacePanel)(this)).GetIndex((scheduleID));
				if (num3 >= 0)
				{
					goto __obf_state_883_6;
				}
				return -1;
			__obf_state_883_default:
				if (m_CalendarDates != null)
				{
					goto __obf_state_883_7;
				}
				return -1;
			__obf_state_883_2:
				if (num2 > 0)
				{
					goto __obf_state_883_3;
				}
				goto IL_0134;
			__obf_state_883_1:
				{
					return ((CalendarInterfacePanel)(this)).GetStageMatchScheduleID((num2), (KeyedList<CultivationCalendarDateData, int>)(m_CalendarDates));
				}
			IL_00ff:
				goto __obf_state_883_2;
			IL_0134:
				goto __obf_state_883_1;


		}

		private int GetStageMatchScheduleID(int stageStart, KeyedList<CultivationCalendarDateData, int> dates)
		{
			int num = 1;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_00d4;
					}
					goto IL_0129;
				case 7:
					if (num4 < 0)
					{
						return num2;
					}
					return num4;
				default:
					num2 = -1;
					num4 = -1;
					num3 = stageStart;
					goto IL_014a;
				case 2:
					num4 = ((KeyedList<CultivationCalendarDateData, int>)(dates))[(num3)].ScheduleID;
					goto IL_00d4;
				case 0:
					if (num3 >= ((KeyedList<CultivationCalendarDateData, int>)(dates)).Count)
					{
						goto IL_0129;
					}
					num = 4;
					break;
				case 4:
					num = ((!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((KeyedList<CultivationCalendarDateData, int>)(dates))[(num3)].ScheduleType))) ? 3 : 5);
					break;
				case 6:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_014a;
				case 5:
					{
						num2 = ((KeyedList<CultivationCalendarDateData, int>)(dates))[(num3)].ScheduleID;
						if (CultivationUtil.IsKnockOutMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((KeyedList<CultivationCalendarDateData, int>)(dates))[(num3)].ScheduleType)))
						{
							num = 2;
							break;
						}
						goto IL_00d4;
					}
					IL_00d4:
					num = 6;
					break;
					IL_0129:
					num = 7;
					break;
					IL_014a:
					num = 0;
					break;
				}
			}
		}

		protected override void Start()
		{
		}

		public void OnUpdate()
		{
			((CalendarInterfacePanel)(this)).CompensateCenterDrift();
		}

		private void OnItemSlotDelta(CalendarItem item, float delta)
		{
			if (item != null)
			{
				switch (0)
				{
				}
				_slotDeltas.TryGetValue(item, out var value);
				_slotDeltas[item] = value + delta;
			}
		}

		private void CompensateCenterDrift()
		{
			int num = 8;
			SnapScrollController snapScrollController = default;
			CalendarItem calendarItem = default;
			object obj3 = default;
			object obj6 = default;
			int num8 = default;
			RectTransform rectTransform = default;
			GameObject gameObject = default;
			object obj = default;
			KeyValuePair<CalendarItem, float> current = default;
			int num5 = default;
			float num6 = default;
			while (true)
			{
				int num7;
				object obj4;
				object obj5;
				switch (num)
				{
				case 13:
					_slotDeltas.Clear();
					return;
				case 23:
					_slotDeltas.Clear();
					return;
				case 9:
					num = (((SnapScrollController)(snapScrollController)).IsDriving ? 16 : 18);
					break;
				case 18:
					num7 = (((SnapScrollController)(snapScrollController)).IsSnapping ? 1 : 0);
					goto IL_0340;
				case 15:
					if ((UnityEngine.Object)(_calendarScrollRect) == (UnityEngine.Object)(null))
					{
						goto IL_02db;
					}
					num = 4;
					break;
				case 20:
					if ((UnityEngine.Object)(calendarItem.OwnerGameObject) == (UnityEngine.Object)(null))
					{
						goto IL_0151;
					}
					num = 17;
					break;
				case 1:
					if (loopScrollCalendars == null)
					{
						obj4 = null;
						goto IL_034e;
					}
					num = 21;
					break;
				case 0:
					snapScrollController = (SnapScrollController)obj3;
					num = ((snapScrollController != null) ? 9 : 5);
					break;
				case 5:
					num7 = 0;
					goto IL_0340;
				case 2:
					_locatingTargetIndex = -1;
					_slotDeltas.Clear();
					return;
				case 6:
					_slotDeltas.Clear();
					return;
				case 3:
					if (_calendarSnapRect != null)
					{
						num = 15;
						break;
					}
					goto IL_02db;
				case 21:
					obj4 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).GetItemByIndex((_locatingTargetIndex), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_034e;
				case 11:
					obj5 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Controller;
					goto IL_0332;
				case 22:
					_slotDeltas.Clear();
					return;
				case 14:
					calendarItem = (CalendarItem)obj6;
					if (calendarItem != null)
					{
						num = 20;
						break;
					}
					goto IL_0151;
				case 16:
					num7 = 1;
					goto IL_0340;
				case 7:
					if (_locatingTargetIndex >= 0)
					{
						num = 19;
						break;
					}
					goto IL_01e9;
				default:
					if (_slotDeltas.Count != 0)
					{
						num = 10;
						break;
					}
					return;
				case 12:
					if (num8 == 0)
					{
						num = 2;
						break;
					}
					goto IL_01e9;
				case 19:
					if (loopScrollCalendars != null)
					{
						num = 11;
						break;
					}
					obj5 = null;
					goto IL_0332;
				case 10:
					num = ((_locatingTargetIndex < 0) ? 22 : 7);
					break;
				case 4:
					rectTransform = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(_calendarScrollRect)).content;
					num = ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null) ? 13 : 1);
					break;
				case 17:
					{
						int num2 = ((Transform)(((GameObject)(calendarItem.OwnerGameObject)).transform)).GetSiblingIndex();
						float num3 = 1913848805;
						float num4 = 1913848805;
						Dictionary<CalendarItem, float>.Enumerator enumerator = _slotDeltas.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0433:
								num = 5;
								while (true)
								{
									object obj2;
									switch (num)
									{
									case 3:
										gameObject = (GameObject)obj;
										if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										obj2 = current.Key.OwnerGameObject;
										goto IL_049e;
									case 1:
										num4 = current.Value;
										break;
									case 7:
										if (num5 == num2)
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current.Key == null)
										{
											obj2 = null;
											goto IL_049e;
										}
										num = 0;
										continue;
									case 2:
										num5 = ((Transform)(((GameObject)(gameObject)).transform)).GetSiblingIndex();
										num = ((num5 >= num2) ? 7 : 4);
										continue;
									case 5:
										if (enumerator.MoveNext())
										{
											num = 6;
											continue;
										}
										goto end_IL_039d;
									case 4:
										{
											num3 += current.Value;
											break;
										}
										IL_049e:
										obj = obj2;
										num = 3;
										continue;
									}
									goto IL_0433;
									continue;
									end_IL_039d:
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
								num6 = num3 + num4 * 1671585825;
								_slotDeltas.Clear();
								if (Mathf.Abs((num6)) < 755033775)
								{
									return;
								}
								break;
							case 1:
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
								((ISnapScrollRect)(_calendarSnapRect)).MoveContentScalar((0f - num6));
								return;
							}
							num = 1;
						}
					}
					IL_0340:
					num8 = num7;
					num = 12;
					break;
					IL_034e:
					obj6 = obj4;
					num = 14;
					break;
					IL_0151:
					num = 23;
					break;
					IL_01e9:
					num = 3;
					break;
					IL_0332:
					obj3 = obj5;
					num = 0;
					break;
					IL_02db:
					num = 6;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((CalendarFocusCoordinator)(_calendarFocusCoordinator)).Reset();
			_locatingTargetIndex = -1;
			_slotDeltas.Clear();
		}

		protected override void OnDestroy()
		{
						goto __obf_state_884_default;
			__obf_state_884_default:
				((Panel_Back)(((CalendarInterfacePanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(null));
				if ((UnityEngine.Object)(_calendarScrollRect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_884_2;
				}
				goto IL_001a;
			__obf_state_884_2:
				((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(_calendarScrollRect)).SetOnDragCB((Action<PointerEventData>)(null));
				((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(_calendarScrollRect)).SetOnEndDragCB((Action<PointerEventData>)(null));
				goto IL_001a;
			__obf_state_884_0:
				{
					((UnityEngine.Events.UnityEvent)(((Button)(((CalendarInterfacePanelBase)(this)).u_ComBtn_WinningPointsUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickWinningPoints)));
					return;
				}
			IL_001a:
				goto __obf_state_884_0;


		}

		[AsyncStateMachine(typeof(<OnOpen>d__35))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__36))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventMatchInformationAction()
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_OpenBattleTeamEditor evt_OpenBattleTeamEditor = new Evt_OpenBattleTeamEditor
			{
				bInStory = ((byte)(1) != 0)
			};
			TraceRt.ViewEnter((0x4CAEED2E ^ 1586901867));
			((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_OpenBattleTeamEditor));
			TraceRt.ViewExit();
		}

		protected override void OnEventBacktrackAction()
		{
		}

		private void OnClickWinningPoints()
		{
			string content = ZString.Format((string)(Lang.GetText((300684), (((byte)(0))) != 0)), (((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetWinningPointsThreshold()));
			PopupData popupData = new PopupData
			{
				Title = Lang.GetText((300683), (((byte)(0))) != 0),
				DependentItems = new List<string> { CalendarInterfacePanelBase.ScheduleRulesGroup },
				ContentPrefabPath = CalendarInterfacePanelBase.ScheduleRulesGroup,
				Style = (MessageBoxStyle)(4),
				UIType = typeof(ScheduleRulesGroup),
				SetupUIAction = (object o) =>
				{
					int num = 0;
					ScheduleRulesGroup scheduleRulesGroup = default;
					while (true)
					{
						switch (num)
						{
						default:
							scheduleRulesGroup = o as ScheduleRulesGroup;
							if (scheduleRulesGroup == null)
							{
								return;
							}
							break;
						case 1:
							((ScheduleRulesGroup)(scheduleRulesGroup)).SetData((string)(content));
							return;
						}
						num = 1;
					}
				},
				PopupState = (CommonPopupState)2
			};
			TraceRt.ViewEnter((481196572));
			UIHelper.ShowPopup((PopupData)(popupData));
			TraceRt.ViewExit();
		}

		private void UpdateShowPanelLight(CalendarInterfaceData data)
		{
			if (data != null)
			{
				switch (0)
				{
				}
				_curScheduleID = data.ScheduleID;
				((CalendarInterfacePanel)(this)).UpdateShowEventBackground((CalendarInterfaceData)(data));
			}
		}

		private void UpdateMovableFrame(CalendarInterfaceData data)
		{
			int num = 8;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			int num3 = default;
			string text = default;
			CultivationComponent cultivationComponent = default;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			List<int> list = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			CalendarInterfacePanel calendarInterfacePanel4 = default;
			int num2 = default;
			int num8 = default;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			CalendarInterfacePanel calendarInterfacePanel6 = default;
			CultivationCalendarDateData item = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			CalendarInterfacePanel calendarInterfacePanel2 = default;
			int winningPointsThreshold = default;
			object obj2 = default;
			object obj = default;
			CalendarInterfacePanel calendarInterfacePanel = default;
			int hasReachedLastQualifying = default;
			while (true)
			{
				int num5;
				CalendarInterfacePanel calendarInterfacePanel3;
				int num6;
				string text2;
				object obj3;
				CalendarInterfacePanel calendarInterfacePanel5;
				int num7;
				switch (num)
				{
				case 2:
					if (CultivationUtil.IsFriendlyMatchScheduleType((cfg.Cultivation.EScheduleType)((int)cultivationCalendarDateData.ScheduleType)))
					{
						num = 24;
						break;
					}
					goto IL_00d9;
				case 14:
					num3 += 1;
					goto IL_0591;
				case 10:
					((TMP_Text)(((CalendarInterfacePanelBase)(this)).u_ComMatchInformationTxtTextMeshProUGUI)).text = (string)(ZString.Concat((string)(text), (string)("情报")));
					((GameObject)(((UnityEngine.Component)(((CalendarInterfacePanelBase)(this)).u_ComMatchInformationImg_SpecialRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((CalendarInterfacePanelBase)(this)).u_ComMatchInformationImg_NormalRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					goto IL_059d;
				case 17:
					cultivationCalendarDateData = ((KeyedList<CultivationCalendarDateData, int>)(m_CalendarDates))[(num3)];
					if (CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)cultivationCalendarDateData.ScheduleType)))
					{
						num = 7;
						break;
					}
					goto IL_03a5;
				case 11:
				{
					int num4 = ((CalendarInterfacePanel)(this)).GetIndex((data.ScheduleID));
					if (num4 >= 0)
					{
						num5 = num4;
						goto IL_064e;
					}
					num = 0;
					break;
				}
				default:
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationArchiveComponent = ((CultivationComponent)(cultivationComponent)).ArchiveComp();
					m_CalendarDates = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetCalendarDates();
					((CalendarInterfacePanel)(this)).UpdateDifficultyLockScheduleIndex((CultivationComponent)(cultivationComponent));
					list = new List<int>();
					_lastQualifyingScheduleID = -1;
					if (m_CalendarDates != null)
					{
						num = 4;
						break;
					}
					goto IL_0535;
				case 26:
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					if (cultivationScriptComponent == null)
					{
						calendarInterfacePanel4 = this;
						num = 28;
					}
					else
					{
						calendarInterfacePanel4 = this;
						num = 3;
					}
					break;
				case 28:
					calendarInterfacePanel3 = calendarInterfacePanel4;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0622;
				case 5:
					num2 = Mathf.Min((num2), (_difficultyLockScheduleIndex));
					goto IL_00b8;
				case 16:
					num2 = num8;
					if (_difficultyLockScheduleIndex >= 0)
					{
						num = 5;
						break;
					}
					goto IL_00b8;
				case 6:
					text2 = YIUIL10N.GetText((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).CalendarBattleName));
					goto IL_0640;
				case 15:
					obj3 = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).ScriptID));
					goto IL_0632;
				case 13:
					calendarInterfacePanel5 = calendarInterfacePanel6;
					num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_05f6;
				case 24:
					_lastQualifyingScheduleID = cultivationCalendarDateData.ScheduleID;
					goto IL_00d9;
				case 27:
					_hasPassedLastQualifying = CultivationUtil.IsKnockOutMatchScheduleType((cfg.Cultivation.EScheduleType)((int)item.ScheduleType));
					if (!_hasPassedLastQualifying)
					{
						calendarInterfacePanel6 = this;
						num = 23;
					}
					else
					{
						calendarInterfacePanel6 = this;
						num = 13;
					}
					break;
				case 22:
					if (num3 < ((KeyedList<CultivationCalendarDateData, int>)(m_CalendarDates)).Count)
					{
						num = 17;
						break;
					}
					goto IL_0535;
				case 0:
					num5 = 0;
					goto IL_064e;
				case 7:
					list.Add(cultivationCalendarDateData.ScheduleID);
					goto IL_03a5;
				case 23:
					calendarInterfacePanel5 = calendarInterfacePanel6;
					num7 = (((CultivationArchiveComponent)(cultivationArchiveComponent)).IsLastPointsMatchDay() ? 1 : 0);
					goto IL_05f6;
				case 20:
					_hasPassedLastQualifying = (byte)(0) != 0;
					_hasReachedLastQualifying = (byte)(0) != 0;
					goto IL_0295;
				case 9:
					if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type == (cfg.Cultivation.EScriptType)(1))
					{
						num = 10;
						break;
					}
					goto IL_01d5;
				case 3:
					calendarInterfacePanel3 = calendarInterfacePanel4;
					num6 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetWinningPointsThreshold();
					goto IL_0622;
				case 18:
					((TMP_Text)(((CalendarInterfacePanelBase)(this)).u_ComMatchInformationTxtTextMeshProUGUI_1)).text = (string)(ZString.Concat((string)(text), (string)("情报")));
					((GameObject)(((UnityEngine.Component)(((CalendarInterfacePanelBase)(this)).u_ComMatchInformationImg_SpecialRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((CalendarInterfacePanelBase)(this)).u_ComMatchInformationImg_NormalRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					goto IL_059d;
				case 1:
					calendarInterfacePanel2._winningPointsThreshold = winningPointsThreshold;
					NextMatchRoundID = (matchScheduleID = data.MatchScheduleID);
					cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((NextMatchRoundID));
					if (cCultivationSchedule != null)
					{
						num = 15;
						break;
					}
					obj3 = null;
					goto IL_0632;
				case 12:
					text = (string)obj2;
					if (cCultivationScript != null)
					{
						num = 9;
						break;
					}
					goto IL_01d5;
				case 29:
					cCultivationScript = (cfg.Cultivation.CCultivationScript)obj;
					if (cCultivationSchedule != null)
					{
						num = 6;
						break;
					}
					text2 = string.Empty;
					goto IL_0640;
				case 21:
					calendarInterfacePanel._hasReachedLastQualifying = (byte)hasReachedLastQualifying != 0;
					goto IL_0295;
				case 4:
					num3 = 0;
					goto IL_0591;
				case 19:
					item = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetNextMatchCalendarDate().Item1;
					num = ((item == null) ? 20 : 27);
					break;
				case 25:
					{
						_pendingOpenCenterIndex = num2;
						((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).SetDataRefresh((IList<CultivationCalendarDateData>)(m_CalendarDates), (num2), (((byte)(1))) != 0);
						_pendingOpenCenterIndex = -1;
						m_SelectedStageMatchScheduleID = ((CalendarInterfacePanel)(this)).GetStageMatchScheduleIDByCalendarScheduleID((data.ScheduleID));
						((YIUILoopScroll<int, GameProgressItem>)(loopScroll)).SetDataRefresh((IList<int>)(list));
						return;
					}
					IL_059d:
					num = 11;
					break;
					IL_0535:
					num = 19;
					break;
					IL_0591:
					num = 22;
					break;
					IL_01d5:
					num = 18;
					break;
					IL_0295:
					num = 26;
					break;
					IL_064e:
					num8 = num5;
					num = 16;
					break;
					IL_00d9:
					num = 14;
					break;
					IL_05f6:
					hasReachedLastQualifying = num7;
					calendarInterfacePanel = calendarInterfacePanel5;
					num = 21;
					break;
					IL_0632:
					obj = obj3;
					num = 29;
					break;
					IL_0640:
					obj2 = text2;
					num = 12;
					break;
					IL_03a5:
					num = 2;
					break;
					IL_00b8:
					num = 25;
					break;
					IL_0622:
					winningPointsThreshold = num6;
					calendarInterfacePanel2 = calendarInterfacePanel3;
					num = 1;
					break;
				}
			}
		}

		private void UpdateDifficultyLockScheduleIndex(CultivationComponent cultivationComp)
		{
			int num = 9;
			List<cfg.Cultivation.ScriptDifficultyItem> list = default;
			object obj2 = default;
			int num2 = default;
			cfg.Cultivation.ScriptDifficultyItem scriptDifficultyItem = default;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					list = (List<cfg.Cultivation.ScriptDifficultyItem>)obj2;
					if (list != null)
					{
						num = 12;
						break;
					}
					return;
				case 6:
					num2 = ((cfg.Cultivation.ScriptDifficultyItem)(scriptDifficultyItem)).LockScheduleID;
					if (((cfg.Cultivation.ScriptDifficultyItem)(scriptDifficultyItem)).LockTextID > 0)
					{
						num = 11;
						break;
					}
					goto IL_0188;
				case 13:
					obj = null;
					goto IL_02b3;
				case 11:
					_difficultyLockTips = Lang.GetText((((cfg.Cultivation.ScriptDifficultyItem)(scriptDifficultyItem)).LockTextID), (((byte)(0))) != 0);
					goto IL_0188;
				case 1:
					Log.LogError((string)("[CalendarInterfacePanel] 找不到难度锁定日程 ScriptID={0}, Difficulty={1}, LockScheduleID={2}"), (num4), (num5), (num2));
					return;
				default:
					_difficultyLockScheduleIndex = -1;
					_difficultyLockTips = string.Empty;
					((ETTask)(((CalendarInterfacePanel)(this)).HideDifficultyLockTips())).Coroutine();
					if (cultivationComp != null)
					{
						num = 10;
						break;
					}
					return;
				case 0:
					_difficultyLockScheduleIndex = ((CalendarInterfacePanel)(this)).GetIndex((num2));
					if (_difficultyLockScheduleIndex < 0)
					{
						num = 1;
						break;
					}
					return;
				case 7:
					num3 += 1;
					goto IL_0119;
				case 2:
					if (((cfg.Cultivation.ScriptDifficultyItem)(scriptDifficultyItem)).Difficulty == num5)
					{
						num = 6;
						break;
					}
					goto IL_01d5;
				case 4:
					if (num3 < list.Count)
					{
						num = 8;
						break;
					}
					goto IL_0188;
				case 10:
					if (m_CalendarDates == null)
					{
						return;
					}
					num = 3;
					break;
				case 8:
					scriptDifficultyItem = list[num3];
					if (scriptDifficultyItem != null)
					{
						num = 2;
						break;
					}
					goto IL_01d5;
				case 3:
				{
					num4 = ((CultivationComponent)(cultivationComp)).GetScriptID((((byte)(1))) != 0);
					num5 = ((CultivationComponent)(cultivationComp)).GetScriptDifficulty();
					cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty2 = ((cfg.Cultivation.TbCultivationScriptDifficulty)(((Tables)(CfgManager.tables)).TbCultivationScriptDifficulty)).GetOrDefault((num4));
					if (cCultivationScriptDifficulty2 == null)
					{
						cCultivationScriptDifficulty = cCultivationScriptDifficulty2;
						num = 13;
					}
					else
					{
						cCultivationScriptDifficulty = cCultivationScriptDifficulty2;
						num = 14;
					}
					break;
				}
				case 12:
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0119;
				case 14:
					{
						obj = ((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptDifficultyItemList;
						goto IL_02b3;
					}
					IL_0188:
					if (num2 != 0)
					{
						num = 0;
						break;
					}
					return;
					IL_02b3:
					obj2 = obj;
					num = 5;
					break;
					IL_01d5:
					num = 7;
					break;
					IL_0119:
					num = 4;
					break;
				}
			}
		}

		private int GetIndex(int scheduleID)
		{
			int num2 = default;
						goto __obf_state_885_default;
			__obf_state_885_default:
				if (m_CalendarDates == null)
				{
					return -1;
				}
				goto __obf_state_885_0;
			__obf_state_885_3:
				if (((KeyedList<CultivationCalendarDateData, int>)(m_CalendarDates))[(num2)].ScheduleID != scheduleID)
				{
					goto __obf_state_885_1;
				}
				return num2;
			__obf_state_885_0:
				num2 = 0;
				goto IL_007d;
			__obf_state_885_4:
				if (num2 < ((KeyedList<CultivationCalendarDateData, int>)(m_CalendarDates)).Count)
				{
					goto __obf_state_885_3;
				}
				return -1;
			__obf_state_885_1:
				{
					num2 = ExprUtility.Add((num2), (1));
					goto IL_007d;
				}
			IL_007d:
				goto __obf_state_885_4;


		}

		private int GetCalendarMatchDayIndex(int matchScheduleID)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((KeyedList<CultivationCalendarDateData, int>)(m_CalendarDates))[(num2)].ScheduleType)))
					{
						return -1;
					}
					return num2;
				}
				num2 = ((CalendarInterfacePanel)(this)).GetIndex((matchScheduleID));
				if (num2 < 0)
				{
					return -1;
				}
				num = 1;
			}
		}

		private void RenderItem(int index, int data, GameProgressItem item, bool select)
		{
			int num = 3;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					num4 = ((CalendarInterfacePanel)(this)).GetIndex((data));
					num = ((_difficultyLockScheduleIndex >= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 1);
					break;
				case 0:
					num3 = ((num4 > _difficultyLockScheduleIndex) ? 1 : 0);
					goto IL_0082;
				case 1:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0082;
				case 2:
					{
						bool flag = (byte)num2 != 0;
						bool flag2 = data == _lastQualifyingScheduleID;
						((GameProgressItem)(item)).Update((data), (matchScheduleID), (m_SelectedStageMatchScheduleID), ((flag ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0, ((_hasReachedLastQualifying ? ((byte)1) : ((byte)0))) != 0, (_winningPointsThreshold));
						((GameProgressItem)(item)).SetOnClcik((Action<int>)(new Action<int>(SnapToSelectCalendarItem)));
						return;
					}
					IL_0082:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		private void SnapToSelectCalendarItem(int matchScheduleID)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 > _difficultyLockScheduleIndex)
					{
						num = 1;
						continue;
					}
					goto IL_00c5;
				case 1:
					((ETTask)(((CalendarInterfacePanel)(this)).ShowDifficultyLockTips())).Coroutine();
					num2 = _difficultyLockScheduleIndex;
					matchScheduleID = ((KeyedList<CultivationCalendarDateData, int>)(m_CalendarDates))[(num2)].ScheduleID;
					goto IL_00c5;
				case 0:
					if (_difficultyLockScheduleIndex >= 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c5;
				case 4:
					{
						((CalendarInterfacePanel)(this)).FocusCalendarMatchDay((num2), (matchScheduleID));
						return;
					}
					IL_00c5:
					num = 4;
					continue;
				}
				num2 = ((CalendarInterfacePanel)(this)).GetCalendarMatchDayIndex((matchScheduleID));
				if (num2 < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				num = 0;
			}
		}

		private void FocusCalendarMatchDay(int index, int matchScheduleID)
		{
			int num = 5;
			<>c__DisplayClass54_0 obj = default;
			SnapScrollController snapScrollController = default;
			SnapLoopHorizontalScrollRect snapLoopHorizontalScrollRect = default;
			float num4 = default;
			float num2 = default;
			while (true)
			{
				float num5;
				switch (num)
				{
				case 2:
					num = 6;
					break;
				default:
					obj = new <>c__DisplayClass54_0();
					obj.<>4__this = this;
					obj.matchScheduleID = matchScheduleID;
					if (((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Settings == null)
					{
						num5 = 645235676;
						goto IL_010d;
					}
					num = 3;
					break;
				case 1:
				{
					SnapScrollController snapScrollController2 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Controller;
					if (snapScrollController2 == null)
					{
						snapScrollController = snapScrollController2;
						num = 2;
					}
					else
					{
						snapScrollController = snapScrollController2;
						num = 4;
					}
					break;
				}
				case 3:
					num5 = ((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).Settings.SnapDuration;
					goto IL_010d;
				case 7:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(snapLoopHorizontalScrollRect)).StopMovement();
					goto case 0;
				case 0:
					num = 1;
					break;
				case 4:
					((SnapScrollController)(snapScrollController)).CancelSnap();
					goto case 2;
				case 8:
				{
					float num3 = num4;
					num2 = Mathf.Max((573625729), (num3 * -1719887780));
					SnapLoopHorizontalScrollRect calendarScrollRect = _calendarScrollRect;
					if ((object)calendarScrollRect == null)
					{
						snapLoopHorizontalScrollRect = calendarScrollRect;
						num = 0;
					}
					else
					{
						snapLoopHorizontalScrollRect = calendarScrollRect;
						num = 7;
					}
					break;
				}
				case 6:
					{
						_locatingTargetIndex = index;
						((YIUISnapLoopScroll<CultivationCalendarDateData, CalendarItem>)(loopScrollCalendars)).ScrollToSelectIndexContinuous((index), (num2), (System.Action)(new System.Action(obj.<FocusCalendarMatchDay>b__0)));
						return;
					}
					IL_010d:
					num4 = num5;
					num = 8;
					break;
				}
			}
		}

		private void UpdateShowEventBackground(CalendarInterfaceData data)
		{
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
						goto __obf_state_886_default;
			__obf_state_886_default:
				cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((data.ScheduleID));
				if (cCultivationSchedule == null)
				{
					return;
				}
				goto __obf_state_886_1;
			__obf_state_886_1:
				cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).ScriptID));
				if (cCultivationScript != null)
				{
					goto __obf_state_886_0;
				}
				return;
			__obf_state_886_0:
				((TMP_Text)(((CalendarInterfacePanelBase)(this)).u_ComEventBackgroundTxtTextMeshProUGUI)).text = (string)(Lang.GetText((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).FlavorStoryText), (((byte)(0))) != 0));
				return;


		}

		private void UpdateShowPoints()
		{
			int num = 0;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					num2 = (_hasPassedLastQualifying ? 1 : 0);
					goto IL_009d;
				case 2:
				{
					bool flag = (byte)num3 != 0;
					((GameObject)(((UnityEngine.Component)(((CalendarInterfacePanelBase)(this)).u_ComLeftTopRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						return;
					}
					num = 3;
					break;
				}
				default:
					num = (CultivationHudUnlockUtil.ShouldHideScoreMatchAndWinningPoints() ? 4 : 1);
					break;
				case 4:
					num2 = 1;
					goto IL_009d;
				case 3:
					{
						((TMP_Text)(((CalendarInterfacePanelBase)(this)).u_ComTxt_WinningPointsValue)).text = (string)(CultivationViewUtil.GetWinningPointsText());
						((TMP_Text)(((CalendarInterfacePanelBase)(this)).u_ComTxt_WinningTitle)).text = (string)(CultivationViewUtil.GetCalenderDes());
						return;
					}
					IL_009d:
					num3 = num2;
					num = 2;
					break;
				}
			}
		}

		private void UpdateIntelligence()
		{
			(EBattleIntelType, int) tuple = ((DungeonComponent)(((Entity)(((Entity)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ClientScene())).GetComponent<DungeonComponent>())).GetEnemyInfoUnlockStatus();
			((TMP_Text)(((CalendarInterfacePanelBase)(this)).u_ComTxt_ScoreTextMeshProUGUI)).text = (string)(ZString.Concat((string)(tuple.Item2.ToString()), (string)("/"), (((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).IntelligenceMaxCount)));
		}

		private void UpdateBgWithScript()
		{
			int num = 0;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			int num2 = default;
			cfg.common.Texture texture = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogError((string)("[CalendarInterfacePanel] 背景配置未找到 calendarBg={0}"), (string)(((cfg.Cultivation.CCultivationScript)(cCultivationScript)).CalendarBg));
					return;
				case 1:
					Log.LogError((string)("[CalendarInterfacePanel] 脚本配置未找到 scriptID={0}"), (num2));
					return;
				default:
					num2 = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((num2));
					num = ((cCultivationScript != null) ? 3 : 1);
					break;
				case 3:
					texture = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(((cfg.Cultivation.CCultivationScript)(cCultivationScript)).CalendarBg));
					num = ((texture == null) ? 2 : 4);
					break;
				case 4:
					VGame.YIUI.TextureLoader.SetTextureSync((Image)(((CalendarInterfacePanelBase)(this)).u_ComBgImageImage), (string)(((cfg.common.Texture)(texture)).Path), (string)("CalendarInterfacePanel"), (((byte)(0))) != 0);
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__59))]
		public unsafe ETTask<bool> OnOpen(CalendarInterfaceData p1)
		{
			<OnOpen>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
