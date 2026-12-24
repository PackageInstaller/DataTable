namespace VGame.YIUI.Common
{
	public abstract class Btn_Battle_CommonBigBase : BaseComponent
	{
		public enum Etype
		{
			Green,
			White,
			Grey,
			Black,
			Yellow
		}

		public enum EPT
		{
			PT,
			NoPT
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventETClickAction>d__42 : IAsyncStateMachine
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
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00ba;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ba;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ba:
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

		public const string PkgName = "Common";

		public const string ResName = "Btn_Battle_CommonBig";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Btn_Battle_CommonBig.prefab";

		public UIStateBinder u_ComBtn_Battle_CommonBigUIStateBinder { get; private set; }

		public UIStateBinder u_ComBtn_Battle_CommonBigUIStateBinder_1 { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		public UITaskEventP0 u_EventETClick { get; private set; }

		protected UITaskEventHandleP0 u_EventETClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_Battle_CommonBigBase)(this)).u_ComBtn_Battle_CommonBigUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_Battle_CommonBigUIStateBinder")));
			((Btn_Battle_CommonBigBase)(this)).u_ComBtn_Battle_CommonBigUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_Battle_CommonBigUIStateBinder_1")));
			((Btn_Battle_CommonBigBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((Btn_Battle_CommonBigBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((Btn_Battle_CommonBigBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Btn_Battle_CommonBigBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Btn_Battle_CommonBigBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Btn_Battle_CommonBigBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
			((Btn_Battle_CommonBigBase)(this)).u_EventETClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventETClick")));
			((Btn_Battle_CommonBigBase)(this)).u_EventETClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Btn_Battle_CommonBigBase)(this)).u_EventETClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventETClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Btn_Battle_CommonBigBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Btn_Battle_CommonBigBase)(this)).u_EventClickHandle));
			((UITaskEventP0)(((Btn_Battle_CommonBigBase)(this)).u_EventETClick)).Remove((UITaskEventHandleP0)(((Btn_Battle_CommonBigBase)(this)).u_EventETClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventETClickAction>d__42))]
		protected unsafe virtual ETTask OnEventETClickAction()
		{
			<OnEventETClickAction>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((Btn_Battle_CommonBigBase)(this)).u_ComBtn_Battle_CommonBigUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatePT(EPT stateEnum)
		{
			((UIStateBinder)(((Btn_Battle_CommonBigBase)(this)).u_ComBtn_Battle_CommonBigUIStateBinder_1)).ApplyState(((int)stateEnum));
		}
	}
}
