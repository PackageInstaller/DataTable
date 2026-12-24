namespace VGame.YIUI.Common
{
	public abstract class Item_CultiveRating_BoardBase : BaseComponent
	{
		public enum Esize
		{
			State0_normal,
			State1_schedule
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventAddGrowthAction>d__49 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 0 : 2);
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
							goto IL_0070;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0070;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0070:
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

		public const string PkgName = "Common";

		public const string ResName = "Item_CultiveRating_Board";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CultiveRating_Board.prefab";

		public YIUIPrefabSlot u_ComSlot_Rating_Group_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Rating_Group_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Rating_Group_3YIUIPrefabSlot { get; private set; }

		public UIStateBinder u_ComSize { get; private set; }

		public Item_CultiveRating_Group u_UIItem_CultiveRating_Group_1 { get; private set; }

		public Item_CultiveRating_Group u_UIItem_CultiveRating_Group_2 { get; private set; }

		public Item_CultiveRating_Group u_UIItem_CultiveRating_Group_3 { get; private set; }

		public UITaskEventP0 u_EventAddGrowth { get; private set; }

		protected UITaskEventHandleP0 u_EventAddGrowthHandle { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CultiveRating_BoardBase)(this)).u_ComSlot_Rating_Group_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Rating_Group_1YIUIPrefabSlot")));
			((Item_CultiveRating_BoardBase)(this)).u_ComSlot_Rating_Group_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Rating_Group_2YIUIPrefabSlot")));
			((Item_CultiveRating_BoardBase)(this)).u_ComSlot_Rating_Group_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Rating_Group_3YIUIPrefabSlot")));
			((Item_CultiveRating_BoardBase)(this)).u_ComSize = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSize")));
			((Item_CultiveRating_BoardBase)(this)).u_EventAddGrowth = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventAddGrowth")));
			((Item_CultiveRating_BoardBase)(this)).u_EventAddGrowthHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_CultiveRating_BoardBase)(this)).u_EventAddGrowth)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventAddGrowthAction))));
			((Item_CultiveRating_BoardBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_CultiveRating_BoardBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CultiveRating_BoardBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
			((Item_CultiveRating_BoardBase)(this)).u_UIItem_CultiveRating_Group_1 = (Item_CultiveRating_Group)(YIUIFactory.InstantiateResetToFullScreen<Item_CultiveRating_Group>((RectTransform)(((Item_CultiveRating_BoardBase)(this)).u_ComSlot_Rating_Group_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CultiveRating_Group_1"), (UIBase)(((Item_CultiveRating_BoardBase)(this)).u_UIItem_CultiveRating_Group_1));
			((Item_CultiveRating_BoardBase)(this)).u_ComSlot_Rating_Group_1YIUIPrefabSlot.rumTimeChildUIBase = ((Item_CultiveRating_BoardBase)(this)).u_UIItem_CultiveRating_Group_1;
			((Item_CultiveRating_BoardBase)(this)).u_UIItem_CultiveRating_Group_2 = (Item_CultiveRating_Group)(YIUIFactory.InstantiateResetToFullScreen<Item_CultiveRating_Group>((RectTransform)(((Item_CultiveRating_BoardBase)(this)).u_ComSlot_Rating_Group_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CultiveRating_Group_2"), (UIBase)(((Item_CultiveRating_BoardBase)(this)).u_UIItem_CultiveRating_Group_2));
			((Item_CultiveRating_BoardBase)(this)).u_ComSlot_Rating_Group_2YIUIPrefabSlot.rumTimeChildUIBase = ((Item_CultiveRating_BoardBase)(this)).u_UIItem_CultiveRating_Group_2;
			((Item_CultiveRating_BoardBase)(this)).u_UIItem_CultiveRating_Group_3 = (Item_CultiveRating_Group)(YIUIFactory.InstantiateResetToFullScreen<Item_CultiveRating_Group>((RectTransform)(((Item_CultiveRating_BoardBase)(this)).u_ComSlot_Rating_Group_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CultiveRating_Group_3"), (UIBase)(((Item_CultiveRating_BoardBase)(this)).u_UIItem_CultiveRating_Group_3));
			((Item_CultiveRating_BoardBase)(this)).u_ComSlot_Rating_Group_3YIUIPrefabSlot.rumTimeChildUIBase = ((Item_CultiveRating_BoardBase)(this)).u_UIItem_CultiveRating_Group_3;
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Item_CultiveRating_BoardBase)(this)).u_EventAddGrowth)).Remove((UITaskEventHandleP0)(((Item_CultiveRating_BoardBase)(this)).u_EventAddGrowthHandle));
			((UIEventP0)(((Item_CultiveRating_BoardBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_CultiveRating_BoardBase)(this)).u_EventClickHandle));
		}

		[AsyncStateMachine(typeof(<OnEventAddGrowthAction>d__49))]
		protected unsafe virtual ETTask OnEventAddGrowthAction()
		{
			<OnEventAddGrowthAction>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnEventClickAction()
		{
		}

		protected virtual void ApplyStatesize(Esize stateEnum)
		{
			((UIStateBinder)(((Item_CultiveRating_BoardBase)(this)).u_ComSize)).ApplyState(((int)stateEnum));
		}
	}
}
