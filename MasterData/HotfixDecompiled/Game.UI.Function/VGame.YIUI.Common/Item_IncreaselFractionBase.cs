namespace VGame.YIUI.Common
{
	public abstract class Item_IncreaselFractionBase : BaseComponent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAction>d__25 : IAsyncStateMachine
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
							goto IL_007b;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_007b;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_007b:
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

		public const string PkgName = "Common";

		public const string ResName = "Item_IncreaselFraction";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_IncreaselFraction.prefab";

		public UIStateBinder u_ComItem_IncreaselFractionActiveState { get; private set; }

		public UIStateBinder u_ComItem_IncreaselFractionTypeState { get; private set; }

		public TextMeshProUGUI u_ComText_LevelTextMeshProUGUI { get; private set; }

		public UITaskEventP0 u_EventClick { get; private set; }

		protected UITaskEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_IncreaselFractionBase)(this)).u_ComItem_IncreaselFractionActiveState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_IncreaselFractionActiveState")));
			((Item_IncreaselFractionBase)(this)).u_ComItem_IncreaselFractionTypeState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_IncreaselFractionTypeState")));
			((Item_IncreaselFractionBase)(this)).u_ComText_LevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_LevelTextMeshProUGUI")));
			((Item_IncreaselFractionBase)(this)).u_EventClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClick")));
			((Item_IncreaselFractionBase)(this)).u_EventClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_IncreaselFractionBase)(this)).u_EventClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Item_IncreaselFractionBase)(this)).u_EventClick)).Remove((UITaskEventHandleP0)(((Item_IncreaselFractionBase)(this)).u_EventClickHandle));
		}

		[AsyncStateMachine(typeof(<OnEventClickAction>d__25))]
		protected unsafe virtual ETTask OnEventClickAction()
		{
			<OnEventClickAction>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
