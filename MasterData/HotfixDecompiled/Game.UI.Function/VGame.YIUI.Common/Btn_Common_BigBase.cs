namespace VGame.YIUI.Common
{
	public abstract class Btn_Common_BigBase : BaseComponent
	{
		public enum Etype
		{
			黄色,
			白色,
			灰色,
			黑色
		}

		public enum EWithNumber
		{
			NoNummber,
			WithNummber
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventOnClickAsyncAction>d__46 : IAsyncStateMachine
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
							goto IL_00b2;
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
							goto IL_00b2;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b2:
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

		public const string ResName = "Btn_Common_Big";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Big.prefab";

		public UIStateBinder u_ComBtn_Cultivation_BigUIStateBinder { get; private set; }

		public UIStateBinder u_ComWithNumber { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public RectTransform u_ComNode_CirclesRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_BtnTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumberTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventOnClick { get; private set; }

		protected UIEventHandleP0 u_EventOnClickHandle { get; private set; }

		public UITaskEventP0 u_EventOnClickAsync { get; private set; }

		protected UITaskEventHandleP0 u_EventOnClickAsyncHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_Common_BigBase)(this)).u_ComBtn_Cultivation_BigUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_Cultivation_BigUIStateBinder")));
			((Btn_Common_BigBase)(this)).u_ComWithNumber = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComWithNumber")));
			((Btn_Common_BigBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((Btn_Common_BigBase)(this)).u_ComNode_CirclesRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_CirclesRectTransform")));
			((Btn_Common_BigBase)(this)).u_ComTxt_BtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnTextMeshProUGUI")));
			((Btn_Common_BigBase)(this)).u_ComTxt_NumberTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumberTextMeshProUGUI")));
			((Btn_Common_BigBase)(this)).u_EventOnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnClick")));
			((Btn_Common_BigBase)(this)).u_EventOnClickHandle = (UIEventHandleP0)(((UIEventP0)(((Btn_Common_BigBase)(this)).u_EventOnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnClickAction))));
			((Btn_Common_BigBase)(this)).u_EventOnClickAsync = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventOnClickAsync")));
			((Btn_Common_BigBase)(this)).u_EventOnClickAsyncHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Btn_Common_BigBase)(this)).u_EventOnClickAsync)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventOnClickAsyncAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Btn_Common_BigBase)(this)).u_EventOnClick)).Remove((UIEventHandleP0)(((Btn_Common_BigBase)(this)).u_EventOnClickHandle));
			((UITaskEventP0)(((Btn_Common_BigBase)(this)).u_EventOnClickAsync)).Remove((UITaskEventHandleP0)(((Btn_Common_BigBase)(this)).u_EventOnClickAsyncHandle));
		}

		protected virtual void OnEventOnClickAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventOnClickAsyncAction>d__46))]
		protected unsafe virtual ETTask OnEventOnClickAsyncAction()
		{
			<OnEventOnClickAsyncAction>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((Btn_Common_BigBase)(this)).u_ComBtn_Cultivation_BigUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateWithNumber(EWithNumber stateEnum)
		{
			((UIStateBinder)(((Btn_Common_BigBase)(this)).u_ComWithNumber)).ApplyState(((int)stateEnum));
		}
	}
}
