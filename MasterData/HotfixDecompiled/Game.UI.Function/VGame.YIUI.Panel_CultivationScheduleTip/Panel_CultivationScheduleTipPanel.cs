namespace VGame.YIUI.Panel_CultivationScheduleTip
{
	[PanelEvent]
	public sealed class Panel_CultivationScheduleTipPanel : Panel_CultivationScheduleTipPanelBase, IYIUIOpen<Panel_CultivationScheduleTipPanelData>, IYIUIOpen, IYIUIOpen<CultivationCharacterData, Transform>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Panel_CultivationScheduleTipPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_CultivationScheduleTipPanel panel_CultivationScheduleTipPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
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
						default:
							((ETTask)(((CultivationScheduleTip)(((Panel_CultivationScheduleTipPanelBase)(panel_CultivationScheduleTipPanel)).u_UICultivationScheduleTip)).PlayHideAnim())).Coroutine();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fd;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fd;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00fd:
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
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Panel_CultivationScheduleTipPanelData p1;

			public Panel_CultivationScheduleTipPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_CultivationScheduleTipPanel panel_CultivationScheduleTipPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							Log.Error((string)("[CultivationScheduleTip] character 为空"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 6:
							num2 = ((p1.character == null) ? 4 : 3);
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f0;
						case 5:
							((ETTask)(eTTask)).GetResult();
							num2 = ((p1 == null) ? 2 : 6);
							continue;
						case 2:
							Log.Error((string)("[CultivationScheduleTip] 打开参数为空"));
							flag = (byte)(0) != 0;
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f0;
						case 3:
							{
								panel_CultivationScheduleTipPanel._character = p1.character;
								panel_CultivationScheduleTipPanel._target = p1.target;
								panel_CultivationScheduleTipPanel._onClosed = p1.onClosed;
								((ClickEventPenetration)(((Panel_CultivationScheduleTipPanelBase)(panel_CultivationScheduleTipPanel)).u_ComCloseClickEventPenetration)).SetBlockRoot((Transform)(panel_CultivationScheduleTipPanel._target));
								((Panel_CultivationScheduleTipPanel)(panel_CultivationScheduleTipPanel)).RefreshContent();
								((Panel_CultivationScheduleTipPanel)(panel_CultivationScheduleTipPanel)).UpdatePosition();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00f0:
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
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Panel_CultivationScheduleTipPanel <>4__this;

			public CultivationCharacterData p1;

			public Transform p2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_CultivationScheduleTipPanel panel_CultivationScheduleTipPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((Panel_CultivationScheduleTipPanel)(panel_CultivationScheduleTipPanel)).OnOpen((Panel_CultivationScheduleTipPanelData)(new Panel_CultivationScheduleTipPanelData
							{
								character = p1,
								target = p2
							})))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_009b;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009b;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_009b:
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
		private struct <OnOpen>d__7 : IAsyncStateMachine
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
							goto IL_0098;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0098;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0098:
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
		private struct <OnOpenTween>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Panel_CultivationScheduleTipPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_CultivationScheduleTipPanel panel_CultivationScheduleTipPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((CultivationScheduleTip)(((Panel_CultivationScheduleTipPanelBase)(panel_CultivationScheduleTipPanel)).u_UICultivationScheduleTip)).PlayShowAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00f1;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f1;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f1:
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

		private CultivationCharacterData _character;

		private Transform _target;

		private System.Action _onClosed;

		protected override void Initialize()
		{
		}

		protected override void OnEnable()
		{
			YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(UpdatePosition)));
		}

		protected override void OnDisable()
		{
			switch (0)
			{
			}
			((ClickEventPenetration)(((Panel_CultivationScheduleTipPanelBase)(this)).u_ComCloseClickEventPenetration)).ClearBlockRoots();
			YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(UpdatePosition)));
			System.Action onClosed = _onClosed;
			_onClosed = null;
			_character = null;
			_target = null;
			onClosed?.Invoke();
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__8))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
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

		protected override void OnEventCloseAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(Panel_CultivationScheduleTipPanelData p1)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(CultivationCharacterData p1, Transform p2)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void RefreshContent()
		{
			int num = 4;
			CultivationDateData cultivationDateData = default;
			CultivationRestData cultivationRestData = default;
			CultivationLiveData cultivationLiveData = default;
			CultivationTrainingData cultivationTrainingData = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).u_ComSchedule_DateYIUIPrefabSlot)).gameObject)).SetActive(((((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(16)) ? ((byte)1) : ((byte)0))) != 0);
					((CultivationScheduleItem)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).UuiScheduleItemItemDate)).UpdateSchedule((IScheduleDetailData)(cultivationDateData));
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).u_ComSchedule_RestYIUIPrefabSlot)).gameObject)).SetActive(((((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(8)) ? ((byte)1) : ((byte)0))) != 0);
					((CultivationScheduleItem)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).UuiScheduleItemItemRest)).UpdateSchedule((IScheduleDetailData)(cultivationRestData));
					goto IL_0126;
				case 1:
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).u_ComSchedule_LiveYIUIPrefabSlot)).gameObject)).SetActive(((((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)) ? ((byte)1) : ((byte)0))) != 0);
					((CultivationScheduleItem)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).UuiScheduleItemItemLive)).UpdateSchedule((IScheduleDetailData)(cultivationLiveData));
					goto IL_00a2;
				case 5:
					((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).u_ComSchedule_TrainingYIUIPrefabSlot)).gameObject)).SetActive(((((CultivationCharacterData)(_character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411)))) ? ((byte)1) : ((byte)0))) != 0);
					((CultivationScheduleItem)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).UuiScheduleItemItemTraining)).UpdateSchedule((IScheduleDetailData)(cultivationTrainingData));
					goto IL_02c5;
				case 0:
					((Panel_CultivationScheduleTipPanel)(this)).SetScheduleActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = (((CultivationCharacterData)(_character)).IsScheduledAny() ? 6 : 3);
					break;
				case 3:
					((GameObject)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).u_ComText_NoScheduleRectTransform)).transform)).parent)).gameObject)).Active((((byte)(1))) != 0);
					return;
				default:
					if (_character != null)
					{
						num = 0;
						break;
					}
					return;
				case 6:
					{
						cultivationLiveData = ((Panel_CultivationScheduleTipPanel)(this)).GetScheduleData<CultivationLiveData>((cfg.Cultivation.ECharacterScheduleType)(2));
						cultivationTrainingData = ((Panel_CultivationScheduleTipPanel)(this)).GetScheduleData<CultivationTrainingData>((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))));
						cultivationRestData = ((Panel_CultivationScheduleTipPanel)(this)).GetScheduleData<CultivationRestData>((cfg.Cultivation.ECharacterScheduleType)(8));
						cultivationDateData = ((Panel_CultivationScheduleTipPanel)(this)).GetScheduleData<CultivationDateData>((cfg.Cultivation.ECharacterScheduleType)(16));
						if (cultivationLiveData != null)
						{
							num = 1;
							break;
						}
						goto IL_00a2;
					}
					IL_0126:
					if (cultivationDateData != null)
					{
						num = 7;
						break;
					}
					return;
					IL_02c5:
					if (cultivationRestData != null)
					{
						num = 2;
						break;
					}
					goto IL_0126;
					IL_00a2:
					if (cultivationTrainingData != null)
					{
						num = 5;
						break;
					}
					goto IL_02c5;
				}
			}
		}

		private void SetScheduleActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).u_ComSchedule_LiveYIUIPrefabSlot)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).u_ComSchedule_TrainingYIUIPrefabSlot)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).u_ComSchedule_RestYIUIPrefabSlot)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).u_ComSchedule_DateYIUIPrefabSlot)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(((CultivationScheduleTipBase)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).u_ComText_NoScheduleRectTransform)).transform)).parent)).gameObject)).Active((((byte)(0))) != 0);
		}

		private T GetScheduleData<T>(cfg.Cultivation.ECharacterScheduleType scheduleType) where T : class, IScheduleDetailData
		{
			CultivationScheduleComponent self = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
			int scheduleID = ((CultivationCharacterData)(_character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType));
			return self.GetSchedule<T>(scheduleID);
		}

		private void UpdatePosition()
		{
			((CultivationScheduleTip)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).SetShift((Transform)(_target));
			((CultivationScheduleTip)(((Panel_CultivationScheduleTipPanelBase)(this)).u_UICultivationScheduleTip)).UpdatePosition((Transform)(_target));
		}
	}
}
