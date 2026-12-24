namespace VGame.YIUI.VtuberBlessMain
{
	[PanelEvent]
	public sealed class VtuberBlessMainPanel : VtuberBlessMainPanelBase, IYIUIOpen<ActivityData>, IYIUIOpen, IYIUIOpen<ActivityData, int>, IYIUIOpen<int>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public VtuberBlessMainPanel <>4__this;

			public int tabIndex;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VtuberBlessMainPanel vtuberBlessMainPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 4 : 5);
					ETTask<bool> eTTask = default;
					ActivityData activityData = default;
					ActivityCenterComponent activityCenterComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = ((ETTask<bool>)(((VtuberBlessMainPanel)(vtuberBlessMainPanel)).OnOpen((ActivityData)(activityData), (tabIndex)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0127;
						default:
							activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							activityData = null;
							if (activityCenterComponent != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_010f;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0127;
						case 2:
							activityData = ((ActivityCenterComponent)(activityCenterComponent)).FindActivityByType((EActShowType)(3));
							goto IL_010f;
						case 0:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0127:
							num2 = 0;
							continue;
							IL_010f:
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

			public VtuberBlessMainPanel <>4__this;

			public int tabIndex;

			public ActivityData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VtuberBlessMainPanel vtuberBlessMainPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((VtuberBlessMainPanel)(vtuberBlessMainPanel)).ApplyOpenTab((tabIndex));
							eTTask = ((ETTask<bool>)(((VtuberBlessMainPanel)(vtuberBlessMainPanel)).OnOpen((ActivityData)(data)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fa;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fa;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00fa:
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
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ActivityData data;

			public VtuberBlessMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VtuberBlessMainPanel vtuberBlessMainPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 7 : 6);
					List<int> list = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							vtuberBlessMainPanel.selectedCharacterIp = (cfg.ip_character.IPCharacterEnum)list[vtuberBlessMainPanel.selectedRoleIndex];
							((YIUILoopScroll<int, Item_Festival_RoleList_Cell>)(vtuberBlessMainPanel.roleScroll)).SetDataRefresh((IList<int>)(list), (vtuberBlessMainPanel.selectedRoleIndex));
							((VtuberBlessMainPanel)(vtuberBlessMainPanel)).SetToWhoName(((int)vtuberBlessMainPanel.selectedCharacterIp));
							goto IL_011a;
						default:
							num2 = ((data == null) ? 4 : 3);
							continue;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 8:
							vtuberBlessMainPanel.selectedCharacterIp = (cfg.ip_character.IPCharacterEnum)(0);
							((YIUILoopScroll<int, Item_Festival_RoleList_Cell>)(vtuberBlessMainPanel.roleScroll)).SetDataRefresh((IList<int>)(list));
							((TMP_Text)(((VtuberBlessMainPanelBase)(vtuberBlessMainPanel)).u_ComTxt_ToWhoTextMeshProUGUI)).text = (string)(string.Empty);
							goto IL_011a;
						case 5:
							((ETTask)(((YIUILoopScroll<int, Item_Festival_RoleList_Cell>)(vtuberBlessMainPanel.roleScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
							((VGameToggleGroup)(((VtuberBlessMainPanelBase)(vtuberBlessMainPanel)).u_ComTabsGroupVGameToggleGroup)).SetSelectedIndex((vtuberBlessMainPanel.currentSelectIndex));
							((VtuberBlessMainPanel)(vtuberBlessMainPanel)).ApplyCurrentTab();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_02ad;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							vtuberBlessMainPanel.blessActivity = data;
							((VtuberBlessMainPanel)(vtuberBlessMainPanel)).SetRedDotCount((data.RedDotCount));
							list = ((VtuberBlessMainPanel)(vtuberBlessMainPanel)).GetServerRoleIpList();
							((YIUILoopScroll<int, Item_Festival_RoleList_Cell>)(vtuberBlessMainPanel.roleScroll)).ClearSelect((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							vtuberBlessMainPanel.selectedRoleIndex = ((VtuberBlessMainPanel)(vtuberBlessMainPanel)).FindFirstUnlockedRoleIndex((List<int>)(list));
							num2 = ((vtuberBlessMainPanel.selectedRoleIndex < 0) ? 8 : 0);
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ad;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_011a:
							num2 = 5;
							continue;
							IL_02ad:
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
		private struct <OpenViewByTab>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int index;

			public VtuberBlessMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VtuberBlessMainPanel vtuberBlessMainPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 4, 
						1 => 3, 
						0 => 9, 
						_ => 11, 
					};
					ETTask<SelectedBlessingsView> eTTask = default;
					ETTask<DailyBlessingsView> eTTask3 = default;
					ETTask<BaseView> eTTask2 = default;
					EVtuberBlessMainPanelViewEnum eVtuberBlessMainPanelViewEnum = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_UI_VtuberBlessRefreshSelectedData
							{
								CharacterIp = vtuberBlessMainPanel.selectedCharacterIp
							}));
							goto end_IL_0037;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							((ETTask<DailyBlessingsView>)(eTTask3)).GetResult();
							if (vtuberBlessMainPanel.pendingTabIndex >= 0)
							{
								goto end_IL_0037;
							}
							num2 = 10;
							break;
						case 10:
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_UI_VtuberBlessRefreshDailyData
							{
								CharacterIp = vtuberBlessMainPanel.selectedCharacterIp
							}));
							goto end_IL_0037;
						case 4:
							eTTask2 = (ETTask<BaseView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b1;
						case 8:
							eTTask2 = ((ETTask<BaseView>)(((BasePanel)(vtuberBlessMainPanel)).OpenViewAsync((string)(eVtuberBlessMainPanelViewEnum.ToString())))).GetAwaiter();
							if (!((ETTask<BaseView>)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_02b1;
						case 6:
							eTTask3 = ((ETTask<DailyBlessingsView>)(((BasePanel)(vtuberBlessMainPanel)).OpenViewAsync<DailyBlessingsView>())).GetAwaiter();
							if (!((ETTask<DailyBlessingsView>)(eTTask3)).IsCompleted)
							{
								num2 = 13;
								break;
							}
							goto IL_01d3;
						case 7:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 3:
							eTTask3 = (ETTask<DailyBlessingsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d3;
						case 2:
							num2 = ((eVtuberBlessMainPanelViewEnum == (EVtuberBlessMainPanelViewEnum)2) ? 6 : 8);
							break;
						case 5:
							((ETTask<BaseView>)(eTTask2)).GetResult();
							goto end_IL_0037;
						case 14:
							((ETTask<SelectedBlessingsView>)(eTTask)).GetResult();
							if (vtuberBlessMainPanel.pendingTabIndex >= 0)
							{
								goto end_IL_0037;
							}
							num2 = 12;
							break;
						case 13:
							num = (<>1__state = 1);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask3, ref this);
							return;
						default:
						{
							int num3 = index;
							index = ExprUtility.Add((num3), (1));
							eVtuberBlessMainPanelViewEnum = (EVtuberBlessMainPanelViewEnum)index;
							num2 = ((eVtuberBlessMainPanelViewEnum == (EVtuberBlessMainPanelViewEnum)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 2);
							break;
						}
						case 0:
							eTTask = ((ETTask<SelectedBlessingsView>)(((BasePanel)(vtuberBlessMainPanel)).OpenViewAsync<SelectedBlessingsView>())).GetAwaiter();
							if (!((ETTask<SelectedBlessingsView>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_00b3;
						case 9:
							{
								eTTask = (ETTask<SelectedBlessingsView>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00b3;
							}
							IL_00b3:
							num2 = 14;
							break;
							IL_02b1:
							num2 = 5;
							break;
							IL_01d3:
							num2 = 15;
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
		private struct <SwitchLatestViewAsync>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VtuberBlessMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VtuberBlessMainPanel vtuberBlessMainPanel = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						vtuberBlessMainPanel.switchingView = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					int num2;
					try
					{
						if (num != 0)
						{
							goto IL_010c;
						}
						num2 = 4;
						goto IL_0078;
						IL_0078:
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0126;
							default:
							{
								int pendingTabIndex = vtuberBlessMainPanel.pendingTabIndex;
								vtuberBlessMainPanel.pendingTabIndex = -1;
								eTTask = ((ETTask)(((VtuberBlessMainPanel)(vtuberBlessMainPanel)).OpenViewByTab((pendingTabIndex)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0126;
							}
							case 3:
								if (vtuberBlessMainPanel.pendingTabIndex < 0)
								{
									goto end_IL_0078;
								}
								num2 = 2;
								continue;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0126:
								num2 = 1;
								continue;
							}
							goto IL_010c;
							continue;
							end_IL_0078:
							break;
						}
						goto end_IL_006c;
						IL_010c:
						num2 = 3;
						goto IL_0078;
						end_IL_006c:;
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								vtuberBlessMainPanel.switchingView = (byte)(0) != 0;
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
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(((VtuberBlessMainPanel)(vtuberBlessMainPanel)).SwitchLatestViewAsync())).Coroutine();
							break;
						default:
							if (vtuberBlessMainPanel.pendingTabIndex >= 0)
							{
								num2 = 1;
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

		private ActivityData blessActivity;

		private const string TabClickSound = "Play_ui_system_common_entrance_middle";

		private int currentSelectIndex;

		private int previousSelectIndex = -1;

		private int pendingTabIndex = -1;

		private bool switchingView;

		private int selectedRoleIndex = -1;

		private cfg.ip_character.IPCharacterEnum selectedCharacterIp;

		private readonly Dictionary<int, UIStateBinder> tabBinders = new Dictionary<int, UIStateBinder>();

		private YIUILoopScroll<int, Item_Festival_RoleList_Cell> roleScroll;

		private const int MyBlessingTabIndex = 2;

		protected override void Initialize()
		{
			((VGameToggleGroup)(((VtuberBlessMainPanelBase)(this)).u_ComTabsGroupVGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnTabSelected)));
			((VGameToggleGroup)(((VtuberBlessMainPanelBase)(this)).u_ComTabsGroupVGameToggleGroup)).SetBeforeSelectChanged((Func<int, bool>)(new Func<int, bool>(OnBeforeTabSelected)));
			((VtuberBlessMainPanel)(this)).CollectTabBinders();
			((VtuberBlessMainPanel)(this)).RefreshTabTexts();
			roleScroll = new YIUILoopScroll<int, Item_Festival_RoleList_Cell>(((VtuberBlessMainPanelBase)(this)).u_ComScroll_RoleListLoopHorizontalScrollRect, RenderRoleItem);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_VtuberBlessSelectRole>)(new Action<Evt_UI_VtuberBlessSelectRole>(OnSelectRole)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_VtuberBlessMissionRedDot>)(new Action<Evt_UI_VtuberBlessMissionRedDot>(OnMissionRedDot)), (((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_VtuberBlessSelectRole>)(new Action<Evt_UI_VtuberBlessSelectRole>(OnSelectRole)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_VtuberBlessMissionRedDot>)(new Action<Evt_UI_VtuberBlessMissionRedDot>(OnMissionRedDot)));
		}

		private void OnMissionRedDot(Evt_UI_VtuberBlessMissionRedDot evt)
		{
			((VtuberBlessMainPanel)(this)).SetRedDotCount((evt.Count));
		}

		protected override void OnOpenTweenEnd()
		{
			UIAlphaController[] array = default;
			int num2 = default;
						goto __obf_state_165_default;
			__obf_state_165_default:
				((BasePanel)(this)).OnOpenTweenEnd();
				((VtuberBlessMainPanel)(this)).SetTabState((currentSelectIndex), (VtuberBlessMainPanelBase.EIsSelect)(ExprUtility.Multiply((-1691519837), (0))));
				array = ((UnityEngine.Component)(((VGameToggleGroup)(((VtuberBlessMainPanelBase)(this)).u_ComTabsGroupVGameToggleGroup)).VGameToggles[currentSelectIndex])).GetComponentsInChildren<UIAlphaController>((((byte)(1))) != 0);
				num2 = 0;
				goto IL_0099;
			__obf_state_165_0:
				((UIAlphaController)(array[num2])).Alpha = (1908845755);
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0099;
			__obf_state_165_2:
				{
					if (num2 < array.Length)
					{
						goto __obf_state_165_0;
					}
					return;
				}
			IL_0099:
				goto __obf_state_165_2;


		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(int tabIndex)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.tabIndex = tabIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		public unsafe ETTask<bool> OnOpen(ActivityData data, int tabIndex)
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.tabIndex = tabIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		public unsafe ETTask<bool> OnOpen(ActivityData data)
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetRedDotCount(int count)
		{
			((VGameRedDotBindSingle)(((VtuberBlessMainPanelBase)(this)).u_ComRedDotVGameRedDotBindSingle)).ApplyCount((count));
		}

		private void ApplyOpenTab(int tabIndex)
		{
			int count = default;
						goto __obf_state_166_default;
			__obf_state_166_default:
				count = ((VGameToggleGroup)(((VtuberBlessMainPanelBase)(this)).u_ComTabsGroupVGameToggleGroup)).VGameToggles.Count;
				if (tabIndex >= 0)
				{
					goto __obf_state_166_2;
				}
				goto IL_007f;
			__obf_state_166_2:
				if (tabIndex < count)
				{
					goto IL_001e;
				}
				goto IL_007f;
			__obf_state_166_0:
				tabIndex = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001e;
			__obf_state_166_3:
				{
					previousSelectIndex = currentSelectIndex;
					currentSelectIndex = tabIndex;
					return;
				}
			IL_001e:
				goto __obf_state_166_3;
			IL_007f:
				goto __obf_state_166_0;


		}

		private void RefreshTabTexts()
		{
			((TMP_Text)(((VtuberBlessMainPanelBase)(this)).u_ComTxt_Tab_NormalTextMeshProUGUI)).text = (string)(Lang.GetText((1500038), (((byte)(0))) != 0));
			((TMP_Text)(((VtuberBlessMainPanelBase)(this)).u_ComTxt_Tab_SelectedTextMeshProUGUI)).text = (string)(Lang.GetText((1500038), (((byte)(0))) != 0));
			((TMP_Text)(((VtuberBlessMainPanelBase)(this)).u_ComTxt_Tab_NormalTextMeshProUGUI_1)).text = (string)(Lang.GetText((1500039), (((byte)(0))) != 0));
			((TMP_Text)(((VtuberBlessMainPanelBase)(this)).u_ComTxt_Tab_SelectedTextMeshProUGUI_1)).text = (string)(Lang.GetText((ExprUtility.Multiply((-1429881663), (31459911))), (((byte)(0))) != 0));
			((TMP_Text)(((VtuberBlessMainPanelBase)(this)).u_ComTxt_Tab_NormalTextMeshProUGUI_2)).text = (string)(Lang.GetText((ExprUtility.Multiply((1368154219), (2119298200))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			((TMP_Text)(((VtuberBlessMainPanelBase)(this)).u_ComTxt_Tab_SelectedTextMeshProUGUI_2)).text = (string)(Lang.GetText((ExprUtility.Multiply((1368154219), (2119298200))), (((byte)(0))) != 0));
			((VtuberBlessMainPanel)(this)).RefreshTitle();
			((TMP_Text)(((VtuberBlessMainPanelBase)(this)).u_ComTxt_BtnTextMeshProUGUI)).text = (string)(Lang.GetText((1500043), (((byte)(0))) != 0));
		}

		private void CollectTabBinders()
		{
			int num = 0;
			int num2 = default;
			List<VGameToggle> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= list.Count)
					{
						return;
					}
					num = 1;
					continue;
				default:
					tabBinders.Clear();
					list = ((VGameToggleGroup)(((VtuberBlessMainPanelBase)(this)).u_ComTabsGroupVGameToggleGroup)).VGameToggles;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
					tabBinders[num2] = ((UnityEngine.Component)(list[num2])).GetComponent<UIStateBinder>();
					num2 += 1;
					break;
				}
				num = 2;
			}
		}

		private bool OnBeforeTabSelected(int index)
		{
						goto __obf_state_167_default;
			__obf_state_167_0:
				((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(ExprUtility.Multiply((-1691519837), (0))), (string)("Play_ui_system_common_entrance_middle"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_009d;
			__obf_state_167_default:
				if (index != currentSelectIndex)
				{
					goto __obf_state_167_0;
				}
				goto IL_009d;
			__obf_state_167_2:
				{
					return (byte)(1) != 0;
				}
			IL_009d:
				goto __obf_state_167_2;


		}

		private void OnTabSelected(int index)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (currentSelectIndex == index)
					{
						return;
					}
					break;
				case 0:
					previousSelectIndex = currentSelectIndex;
					currentSelectIndex = index;
					((VtuberBlessMainPanel)(this)).ApplyCurrentTab();
					return;
				}
				num = 0;
			}
		}

		private void ApplyCurrentTab()
		{
						goto __obf_state_168_default;
			__obf_state_168_1:
				((VtuberBlessMainPanel)(this)).SetTabState((previousSelectIndex), (VtuberBlessMainPanelBase.EIsSelect)(1));
				goto IL_001a;
			__obf_state_168_default:
				((VtuberBlessMainPanel)(this)).PlayBlessingContentSwitchAnim((previousSelectIndex), (currentSelectIndex));
				((VtuberBlessMainPanel)(this)).RequestSwitchView((currentSelectIndex));
				if (previousSelectIndex != currentSelectIndex)
				{
					goto __obf_state_168_1;
				}
				goto IL_001a;
			__obf_state_168_2:
				{
					((VtuberBlessMainPanel)(this)).SetTabState((currentSelectIndex), (VtuberBlessMainPanelBase.EIsSelect)(0));
					((VtuberBlessMainPanel)(this)).RefreshTitle();
					((UIStateBinder)(((VtuberBlessMainPanelBase)(this)).u_ComViewChange)).ApplyState((currentSelectIndex));
					return;
				}
			IL_001a:
				goto __obf_state_168_2;


		}

		private void PlayBlessingContentSwitchAnim(int prevIndex, int curIndex)
		{
						goto __obf_state_169_default;
			__obf_state_169_1:
				((ETTask)(((UIAnimationAdapter)(((VtuberBlessMainPanelBase)(this)).u_ComVtuberBlessMainPanelUIAnimationAdapter)).PlayByCustomAnimEvent((string)("UI_VtuberBlessMainPanel_BlessingContentHide")))).Coroutine();
				return;
			__obf_state_169_default:
				if (curIndex == 2)
				{
					goto __obf_state_169_4;
				}
				goto IL_0075;
			__obf_state_169_2:
				if (prevIndex == 2)
				{
					goto __obf_state_169_0;
				}
				return;
			__obf_state_169_4:
				if (prevIndex != 2)
				{
					goto __obf_state_169_1;
				}
				goto IL_0075;
			__obf_state_169_5:
				((ETTask)(((UIAnimationAdapter)(((VtuberBlessMainPanelBase)(this)).u_ComVtuberBlessMainPanelUIAnimationAdapter)).PlayByCustomAnimEvent((string)("UI_VtuberBlessMainPanel_BlessingContentShow")))).Coroutine();
				return;
			__obf_state_169_0:
				{
					if (curIndex != 2)
					{
						goto __obf_state_169_5;
					}
					return;
				}
			IL_0075:
				goto __obf_state_169_2;


		}

		private void RefreshTitle()
		{
			int num = 3;
			EVtuberBlessMainPanelViewEnum eVtuberBlessMainPanelViewEnum = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					eVtuberBlessMainPanelViewEnum = (EVtuberBlessMainPanelViewEnum)(currentSelectIndex + ExprUtility.Xor((-2097817526), (-2097817525)));
					num2 = 0;
					num = ((eVtuberBlessMainPanelViewEnum != (EVtuberBlessMainPanelViewEnum)(1)) ? 1 : 0);
					break;
				case 0:
					num2 = ExprUtility.Multiply((2035599155), (-1029408173));
					goto IL_00b3;
				case 2:
					if (num2 > 0)
					{
						num = 5;
						break;
					}
					return;
				case 4:
					num2 = ExprUtility.Xor((1612491485), (1611286871));
					goto IL_00b3;
				case 1:
					if (eVtuberBlessMainPanelViewEnum == (EVtuberBlessMainPanelViewEnum)2)
					{
						num = 4;
						break;
					}
					goto IL_00b3;
				case 5:
					{
						((TMP_Text)(((VtuberBlessMainPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
						return;
					}
					IL_00b3:
					num = 2;
					break;
				}
			}
		}

		private void SetTabState(int index, EIsSelect select)
		{
			int num = 1;
			UIStateBinder value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (tabBinders.TryGetValue(index, out value))
					{
						break;
					}
					return;
				case 0:
					((UIStateBinder)(value)).ApplyState(((int)select));
					return;
				}
				num = 0;
			}
		}

		private void RequestSwitchView(int index)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					pendingTabIndex = index;
					if (switchingView)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((VtuberBlessMainPanel)(this)).SwitchLatestViewAsync())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<SwitchLatestViewAsync>d__29))]
		private unsafe ETTask SwitchLatestViewAsync()
		{
			<SwitchLatestViewAsync>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenViewByTab>d__30))]
		private unsafe ETTask OpenViewByTab(int index)
		{
			<OpenViewByTab>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickHelpBtnAction()
		{
			VtuberBlessMainPanel.ShowRulesPopup((ActivityData)(blessActivity));
		}

		public static void ShowRulesPopup(ActivityData data)
		{
			List<(string title, string content)> contentList = new List<(string, string)>();
			contentList.Add((Lang.GetText((1500107), (((byte)(0))) != 0), Lang.GetText((ExprUtility.Add((-311257401), (312757437))), (((byte)(0))) != 0)));
			PopupData popupData = new PopupData
			{
				Title = ActivityName.GetRuleTitle((ActivityData)(data)),
				CloseOnClickBackground = ((byte)(1) != 0),
				Style = (MessageBoxStyle)(4),
				PopupState = (CommonPopupState)2,
				ContentPrefabPath = "VGameUI/Common/Prefabs/Item/ScrollRulesGroup.prefab",
				UIType = typeof(ScrollRulesGroup),
				SetupUIAction = (object ui) =>
				{
					int num = 1;
					ScrollRulesGroup scrollRulesGroup = default;
					while (true)
					{
						switch (num)
						{
						default:
							scrollRulesGroup = ui as ScrollRulesGroup;
							if (scrollRulesGroup == null)
							{
								return;
							}
							break;
						case 0:
							((ScrollRulesGroup)(scrollRulesGroup)).SetData((List<(string title, string content)>)(contentList));
							return;
						}
						num = 0;
					}
				}
			};
			TraceRt.ViewEnter((179833583));
			UIHelper.ShowPopup((PopupData)(popupData));
			TraceRt.ViewExit();
		}

		protected override void OnEventClickTaskBtnAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<VtuberBlessMissionPanel>((EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		private List<int> GetServerRoleIpList()
		{
			int num = 4;
			int num3 = default;
			List<int> list = default;
			int num2 = default;
			ZoneActVtuberBlessCenter zoneActVtuberBlessCenter = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = 0;
					goto IL_0028;
				case 1:
					list.Add(num2);
					goto IL_00ec;
				case 3:
					if (num3 < ((RepeatedField<int>)(((ZoneActVtuberBlessCenter)(zoneActVtuberBlessCenter)).IpIdList)).Count)
					{
						num = 0;
						continue;
					}
					return list;
				case 5:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0028;
				case 0:
					{
						num2 = ((RepeatedField<int>)(((ZoneActVtuberBlessCenter)(zoneActVtuberBlessCenter)).IpIdList))[(num3)];
						if (num2 > 0)
						{
							num = 1;
							continue;
						}
						goto IL_00ec;
					}
					IL_0028:
					num = 3;
					continue;
					IL_00ec:
					num = 5;
					continue;
				}
				list = new List<int>();
				zoneActVtuberBlessCenter = ((VtuberBlessMainPanel)(this)).GetBlessCenter();
				if (zoneActVtuberBlessCenter != null)
				{
					num = 2;
					continue;
				}
				return list;
			}
		}

		private ZoneAct3Detail GetAct3Detail()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (blessActivity.Detail == null)
					{
						return null;
					}
					break;
				case 1:
					return ((ZoneActClientDetailInfo)(blessActivity.Detail)).Act3Detail;
				}
				num = 1;
			}
		}

		private ZoneActVtuberBlessCenter GetBlessCenter()
		{
			int num = 0;
			ZoneAct3Detail zoneAct3Detail = default;
			while (true)
			{
				switch (num)
				{
				default:
					zoneAct3Detail = ((VtuberBlessMainPanel)(this)).GetAct3Detail();
					if (zoneAct3Detail == null)
					{
						return null;
					}
					break;
				case 1:
					return ((ZoneAct3Detail)(zoneAct3Detail)).BlessCenter;
				}
				num = 1;
			}
		}

		private bool IsRoleUnlocked(int ipId)
		{
			return FestivalBlessContentHelper.IsBlessRoleUnlocked((ipId));
		}

		private void SetToWhoName(int ipId)
		{
			((TMP_Text)(((VtuberBlessMainPanelBase)(this)).u_ComTxt_ToWhoTextMeshProUGUI)).text = (string)("TO: " + ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetCharacterName((ipId)));
		}

		private void OnSelectRole(Evt_UI_VtuberBlessSelectRole evt)
		{
			EVtuberBlessMainPanelViewEnum eVtuberBlessMainPanelViewEnum = default;
						goto __obf_state_170_default;
			__obf_state_170_0:
				eVtuberBlessMainPanelViewEnum = (EVtuberBlessMainPanelViewEnum)(currentSelectIndex + (1));
				if (eVtuberBlessMainPanelViewEnum != (EVtuberBlessMainPanelViewEnum)3)
				{
					goto __obf_state_170_2;
				}
				return;
			__obf_state_170_default:
				if (evt.RoleCell == null)
				{
					return;
				}
				goto __obf_state_170_0;
			__obf_state_170_2:
				selectedRoleIndex = ((Item_Festival_RoleList_Cell)(evt.RoleCell)).DataIndex;
				selectedCharacterIp = ((Item_Festival_RoleList_Cell)(evt.RoleCell)).CharacterIp;
				((YIUILoopScroll<int, Item_Festival_RoleList_Cell>)(roleScroll)).ClearSelect((((byte)(0))) != 0);
				((YIUILoopScroll<int, Item_Festival_RoleList_Cell>)(roleScroll)).OnClickItem((((Item_Festival_RoleList_Cell)(evt.RoleCell)).DataIndex));
				((VtuberBlessMainPanel)(this)).SetToWhoName(((int)selectedCharacterIp));
				((VtuberBlessMainPanel)(this)).FireCurrentRoleData((EVtuberBlessMainPanelViewEnum)((int)eVtuberBlessMainPanelViewEnum), (cfg.ip_character.IPCharacterEnum)((int)((Item_Festival_RoleList_Cell)(evt.RoleCell)).CharacterIp));
				return;


		}

		private void FireCurrentRoleData(EVtuberBlessMainPanelViewEnum view, cfg.ip_character.IPCharacterEnum characterIp)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((view == (EVtuberBlessMainPanelViewEnum)(1)) ? 2 : 1);
					break;
				case 2:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_UI_VtuberBlessRefreshSelectedData
					{
						CharacterIp = characterIp
					}));
					return;
				case 3:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_UI_VtuberBlessRefreshDailyData
					{
						CharacterIp = characterIp
					}));
					return;
				case 1:
					if (view == (EVtuberBlessMainPanelViewEnum)2)
					{
						num = 3;
						break;
					}
					return;
				}
			}
		}

		private void RenderRoleItem(int index, int ipId, Item_Festival_RoleList_Cell item, bool select)
		{
			((Item_Festival_RoleList_Cell)(item)).SetData((cfg.ip_character.IPCharacterEnum)(ipId), ((((VtuberBlessMainPanel)(this)).IsRoleUnlocked((ipId)) ? ((byte)1) : ((byte)0))) != 0, (index), ((select ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnEventClickChangeBatchBlessBtnAction()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_UI_VtuberBlessRefreshDailyData
			{
				CharacterIp = selectedCharacterIp
			}));
		}

		private int FindFirstUnlockedRoleIndex(List<int> roles)
		{
			int num2 = default;
						goto __obf_state_171_default;
			__obf_state_171_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_006a;
			__obf_state_171_3:
				if (num2 < roles.Count)
				{
					goto __obf_state_171_0;
				}
				return -1;
			__obf_state_171_default:
				num2 = 0;
				goto IL_006a;
			__obf_state_171_0:
				{
					if (((VtuberBlessMainPanel)(this)).IsRoleUnlocked((roles[num2])))
					{
						return num2;
					}
					goto __obf_state_171_1;
				}
			IL_006a:
				goto __obf_state_171_3;


		}
	}
}
