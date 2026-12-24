namespace VGame.YIUI.CultivationNightHealing
{
	public abstract class NightHealingEndViewBase : BaseView
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventCloseAction>d__41 : IAsyncStateMachine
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
								num2 = 3;
								continue;
							}
							goto IL_00cf;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cf;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00cf:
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

		public const string PkgName = "CultivationNightHealing";

		public const string ResName = "NightHealingEndView";

		public const string ResLoadPath = "VGameUI/CultivationNightHealing/Prefabs/NightHealingEndView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComNightHealingEndViewUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_titleTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_EndPressureYIUIMatchUIElementSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_IconDesYIUIMatchUIElementSlot { get; private set; }

		public UIDataValueInt u_DataPressureGradeType { get; private set; }

		public UITaskEventP0 u_EventClose { get; private set; }

		protected UITaskEventHandleP0 u_EventCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((NightHealingEndViewBase)(this)).u_ComNightHealingEndViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComNightHealingEndViewUIAnimationAdapter")));
			((NightHealingEndViewBase)(this)).u_ComTxt_titleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_titleTextMeshProUGUI")));
			((NightHealingEndViewBase)(this)).u_ComSlot_EndPressureYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_EndPressureYIUIMatchUIElementSlot")));
			((NightHealingEndViewBase)(this)).u_ComSlot_IconDesYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_IconDesYIUIMatchUIElementSlot")));
			((NightHealingEndViewBase)(this)).u_DataPressureGradeType = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataPressureGradeType")));
			((NightHealingEndViewBase)(this)).u_EventClose = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClose")));
			((NightHealingEndViewBase)(this)).u_EventCloseHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((NightHealingEndViewBase)(this)).u_EventClose)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((NightHealingEndViewBase)(this)).u_EventClose)).Remove((UITaskEventHandleP0)(((NightHealingEndViewBase)(this)).u_EventCloseHandle));
		}

		[AsyncStateMachine(typeof(<OnEventCloseAction>d__41))]
		protected unsafe virtual ETTask OnEventCloseAction()
		{
			<OnEventCloseAction>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
