namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_Btn_HostBase : BaseComponent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAsyncAction>d__30 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0041;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0041;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0041:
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

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_Btn_Host";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_Btn_Host.prefab";

		public UIButton u_ComItem_Btn_HostUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_BtnTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		public UITaskEventP0 u_EventClickAsync { get; private set; }

		protected UITaskEventHandleP0 u_EventClickAsyncHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Btn_HostBase)(this)).u_ComItem_Btn_HostUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItem_Btn_HostUIButton")));
			((Item_Btn_HostBase)(this)).u_ComTxt_BtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnTextMeshProUGUI")));
			((Item_Btn_HostBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_Btn_HostBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Btn_HostBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
			((Item_Btn_HostBase)(this)).u_EventClickAsync = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClickAsync")));
			((Item_Btn_HostBase)(this)).u_EventClickAsyncHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_Btn_HostBase)(this)).u_EventClickAsync)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickAsyncAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_Btn_HostBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_Btn_HostBase)(this)).u_EventClickHandle));
			((UITaskEventP0)(((Item_Btn_HostBase)(this)).u_EventClickAsync)).Remove((UITaskEventHandleP0)(((Item_Btn_HostBase)(this)).u_EventClickAsyncHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventClickAsyncAction>d__30))]
		protected unsafe virtual ETTask OnEventClickAsyncAction()
		{
			<OnEventClickAsyncAction>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
