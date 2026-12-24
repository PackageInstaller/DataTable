namespace VGame.YIUI.Dorm
{
	public abstract class Item_UnlockRewardBase : BaseComponent
	{
		public enum EUnlockrewards
		{
			claimed,
			unlocked,
			receive,
			notachieved
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventOnClickAction>d__45 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d5;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d5;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d5:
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

		public const string PkgName = "Dorm";

		public const string ResName = "Item_UnlockReward";

		public const string ResLoadPath = "VGameUI/Dorm/Prefabs/DependentRes/Item_UnlockReward.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComNode_AwardUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_LvNumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_AwardRectTransform { get; private set; }

		public RectTransform u_ComSlot_AwardRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComImageYIUIPrefabSlot { get; private set; }

		public Item_CommonItem_1 u_UIItem_CommonItem_1 { get; private set; }

		public UITaskEventP0 u_EventOnClick { get; private set; }

		protected UITaskEventHandleP0 u_EventOnClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_UnlockRewardBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_UnlockRewardBase)(this)).u_ComNode_AwardUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNode_AwardUIStateBinder")));
			((Item_UnlockRewardBase)(this)).u_ComTxt_LvNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LvNumTextMeshProUGUI")));
			((Item_UnlockRewardBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
			((Item_UnlockRewardBase)(this)).u_ComNode_AwardRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_AwardRectTransform")));
			((Item_UnlockRewardBase)(this)).u_ComSlot_AwardRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSlot_AwardRectTransform")));
			((Item_UnlockRewardBase)(this)).u_ComImageYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComImageYIUIPrefabSlot")));
			((Item_UnlockRewardBase)(this)).u_EventOnClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventOnClick")));
			((Item_UnlockRewardBase)(this)).u_EventOnClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_UnlockRewardBase)(this)).u_EventOnClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventOnClickAction))));
			((Item_UnlockRewardBase)(this)).u_UIItem_CommonItem_1 = (Item_CommonItem_1)(YIUIFactory.InstantiateResetToFullScreen<Item_CommonItem_1>((RectTransform)(((Item_UnlockRewardBase)(this)).u_ComImageYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CommonItem_1"), (UIBase)(((Item_UnlockRewardBase)(this)).u_UIItem_CommonItem_1));
			((Item_UnlockRewardBase)(this)).u_ComImageYIUIPrefabSlot.rumTimeChildUIBase = ((Item_UnlockRewardBase)(this)).u_UIItem_CommonItem_1;
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Item_UnlockRewardBase)(this)).u_EventOnClick)).Remove((UITaskEventHandleP0)(((Item_UnlockRewardBase)(this)).u_EventOnClickHandle));
		}

		[AsyncStateMachine(typeof(<OnEventOnClickAction>d__45))]
		protected unsafe virtual ETTask OnEventOnClickAction()
		{
			<OnEventOnClickAction>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void ApplyStateUnlockrewards(EUnlockrewards stateEnum)
		{
			((UIStateBinder)(((Item_UnlockRewardBase)(this)).u_ComNode_AwardUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
