namespace VGame.YIUI.CharacterUnlock
{
	public abstract class CharacterUnlockPopupViewBase : BaseView
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventConfirmAction>d__60 : IAsyncStateMachine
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
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0044;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0044;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0044:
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
		private struct <OnEventDetailAction>d__59 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b6;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b6;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b6:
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

		public const string PkgName = "CharacterUnlock";

		public const string ResName = "CharacterUnlockPopupView";

		public const string ResLoadPath = "VGameUI/CharacterUnlock/Prefabs/CharacterUnlockPopupView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(1);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public UIDataValueString u_DataCostName { get; private set; }

		public UIDataValueString u_DataName { get; private set; }

		public UIDataValueListInt u_DataCostNum { get; private set; }

		public UIDataValueString u_DataPName { get; private set; }

		public UIDataValueBool u_DataIsPop { get; private set; }

		public UIDataValueString u_DataCostText { get; private set; }

		public UITaskEventP0 u_EventDetail { get; private set; }

		protected UITaskEventHandleP0 u_EventDetailHandle { get; private set; }

		public UITaskEventP0 u_EventConfirm { get; private set; }

		protected UITaskEventHandleP0 u_EventConfirmHandle { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CharacterUnlockPopupViewBase)(this)).u_DataCostName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataCostName")));
			((CharacterUnlockPopupViewBase)(this)).u_DataName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataName")));
			((CharacterUnlockPopupViewBase)(this)).u_DataCostNum = (UIDataValueListInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueListInt>((string)("u_DataCostNum")));
			((CharacterUnlockPopupViewBase)(this)).u_DataPName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataPName")));
			((CharacterUnlockPopupViewBase)(this)).u_DataIsPop = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataIsPop")));
			((CharacterUnlockPopupViewBase)(this)).u_DataCostText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataCostText")));
			((CharacterUnlockPopupViewBase)(this)).u_EventDetail = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventDetail")));
			((CharacterUnlockPopupViewBase)(this)).u_EventDetailHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((CharacterUnlockPopupViewBase)(this)).u_EventDetail)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventDetailAction))));
			((CharacterUnlockPopupViewBase)(this)).u_EventConfirm = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventConfirm")));
			((CharacterUnlockPopupViewBase)(this)).u_EventConfirmHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((CharacterUnlockPopupViewBase)(this)).u_EventConfirm)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventConfirmAction))));
			((CharacterUnlockPopupViewBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((CharacterUnlockPopupViewBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((CharacterUnlockPopupViewBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((CharacterUnlockPopupViewBase)(this)).u_EventDetail)).Remove((UITaskEventHandleP0)(((CharacterUnlockPopupViewBase)(this)).u_EventDetailHandle));
			((UITaskEventP0)(((CharacterUnlockPopupViewBase)(this)).u_EventConfirm)).Remove((UITaskEventHandleP0)(((CharacterUnlockPopupViewBase)(this)).u_EventConfirmHandle));
			((UIEventP0)(((CharacterUnlockPopupViewBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((CharacterUnlockPopupViewBase)(this)).u_EventCloseHandle));
		}

		[AsyncStateMachine(typeof(<OnEventDetailAction>d__59))]
		protected unsafe virtual ETTask OnEventDetailAction()
		{
			<OnEventDetailAction>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventConfirmAction>d__60))]
		protected unsafe virtual ETTask OnEventConfirmAction()
		{
			<OnEventConfirmAction>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
