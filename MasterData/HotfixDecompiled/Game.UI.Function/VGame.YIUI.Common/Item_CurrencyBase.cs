namespace VGame.YIUI.Common
{
	public abstract class Item_CurrencyBase : BaseComponent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventAddCurrencyClickAction>d__49 : IAsyncStateMachine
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
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00b0;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b0:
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

		public const string ResName = "Item_Currency";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Currency.prefab";

		public Animator u_ComItem_CurrencyAnimator { get; private set; }

		public RectTransform u_ComImg_ResIconRectTransform { get; private set; }

		public Image u_ComImg_ResIconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_BtnRectTransform { get; private set; }

		public UIButton u_ComBtn_AddButton { get; private set; }

		public YIUIPrefabSlot u_ComGameObjectYIUIPrefabSlot { get; private set; }

		public UITaskEventP0 u_EventAddCurrencyClick { get; private set; }

		protected UITaskEventHandleP0 u_EventAddCurrencyClickHandle { get; private set; }

		public UIEventP0 u_EventClickItemIcon { get; private set; }

		protected UIEventHandleP0 u_EventClickItemIconHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CurrencyBase)(this)).u_ComItem_CurrencyAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_CurrencyAnimator")));
			((Item_CurrencyBase)(this)).u_ComImg_ResIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_ResIconRectTransform")));
			((Item_CurrencyBase)(this)).u_ComImg_ResIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ResIconImage")));
			((Item_CurrencyBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_CurrencyBase)(this)).u_ComNode_BtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_BtnRectTransform")));
			((Item_CurrencyBase)(this)).u_ComBtn_AddButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_AddButton")));
			((Item_CurrencyBase)(this)).u_ComGameObjectYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObjectYIUIPrefabSlot")));
			((Item_CurrencyBase)(this)).u_EventAddCurrencyClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventAddCurrencyClick")));
			((Item_CurrencyBase)(this)).u_EventAddCurrencyClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_CurrencyBase)(this)).u_EventAddCurrencyClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventAddCurrencyClickAction))));
			((Item_CurrencyBase)(this)).u_EventClickItemIcon = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickItemIcon")));
			((Item_CurrencyBase)(this)).u_EventClickItemIconHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CurrencyBase)(this)).u_EventClickItemIcon)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickItemIconAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Item_CurrencyBase)(this)).u_EventAddCurrencyClick)).Remove((UITaskEventHandleP0)(((Item_CurrencyBase)(this)).u_EventAddCurrencyClickHandle));
			((UIEventP0)(((Item_CurrencyBase)(this)).u_EventClickItemIcon)).Remove((UIEventHandleP0)(((Item_CurrencyBase)(this)).u_EventClickItemIconHandle));
		}

		[AsyncStateMachine(typeof(<OnEventAddCurrencyClickAction>d__49))]
		protected unsafe virtual ETTask OnEventAddCurrencyClickAction()
		{
			<OnEventAddCurrencyClickAction>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnEventClickItemIconAction()
		{
		}
	}
}
