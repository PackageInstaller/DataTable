namespace VGame.YIUI.VtuberBlessMission
{
	[PanelEvent]
	public sealed class VtuberBlessMissionPanel : VtuberBlessMissionPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public VtuberBlessMissionPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VtuberBlessMissionPanel vtuberBlessMissionPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((VtuberBlessMissionPanel)(vtuberBlessMissionPanel)).RequestBlessDetailAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ef;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ef;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((VtuberBlessMissionPanel)(vtuberBlessMissionPanel)).RefreshMissionList();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00ef:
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
		private struct <RequestBlessDetailAsync>d__7 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 1);
					ActivityCenterComponent activityCenterComponent = default;
					ETTask<bool> eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							if (activityCenterComponent == null)
							{
								break;
							}
							num2 = 0;
							continue;
						case 0:
							eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(activityCenterComponent)).RequestActDetail((num3)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_009d;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009d;
						default:
							num3 = FestivalBlessContentHelper.GetBlessActId();
							if (num3 > 0)
							{
								num2 = 4;
								continue;
							}
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_009d:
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

		private YIUILoopScroll<ZoneActTaskDataItemMsg, Item_Festival_Mission> missionScroll;

		private readonly List<ZoneActTaskDataItemMsg> missionTaskList = new List<ZoneActTaskDataItemMsg>();

		protected override void Initialize()
		{
			missionScroll = new YIUILoopScroll<ZoneActTaskDataItemMsg, Item_Festival_Mission>(((VtuberBlessMissionPanelBase)(this)).u_ComScroll_MissionListLoopVerticalScrollRect, RenderMissionItem);
			((Panel_Back)(((VtuberBlessMissionPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(CloseMissionPanel)));
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_VtuberBlessRefreshMission>)(new Action<Evt_UI_VtuberBlessRefreshMission>(OnRefreshMission)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_VtuberBlessRefreshMission>)(new Action<Evt_UI_VtuberBlessRefreshMission>(OnRefreshMission)));
		}

		private void CloseMissionPanel()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__6))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestBlessDetailAsync>d__7))]
		private unsafe ETTask RequestBlessDetailAsync()
		{
			<RequestBlessDetailAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RenderMissionItem(int index, ZoneActTaskDataItemMsg data, Item_Festival_Mission item, bool select)
		{
			((Item_Festival_Mission)(item)).SetData((ZoneActTaskDataItemMsg)(data), (index));
		}

		private void OnRefreshMission(Evt_UI_VtuberBlessRefreshMission evt)
		{
			((VtuberBlessMissionPanel)(this)).RefreshMissionList();
		}

		private void RefreshMissionList()
		{
			FestivalBlessContentHelper.GetBlessTaskList((List<ZoneActTaskDataItemMsg>)(missionTaskList));
			Log.LogInfo((string)("[VtuberBless] RefreshMissionList 任务数量={0}"), (missionTaskList.Count));
			((YIUILoopScroll<ZoneActTaskDataItemMsg, Item_Festival_Mission>)(missionScroll)).SetDataRefresh((IList<ZoneActTaskDataItemMsg>)(missionTaskList));
		}
	}
}
