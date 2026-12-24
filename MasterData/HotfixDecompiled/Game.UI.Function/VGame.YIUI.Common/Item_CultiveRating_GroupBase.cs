namespace VGame.YIUI.Common
{
	public abstract class Item_CultiveRating_GroupBase : BaseComponent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventAddGrowthAction>d__57 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 3 : 1);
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
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c6;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00c6;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c6:
							num2 = 0;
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

		public const string ResName = "Item_CultiveRating_Group";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CultiveRating_Group.prefab";

		public YIUIPrefabSlot u_ComSlotYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComText_AttributeNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_AttributeValueTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_AttributeAddedValueTextMeshProUGUI { get; private set; }

		public Item_CultiveRating_Cell u_UIItem_CultiveRating_Cell { get; private set; }

		public UITaskEventP0 u_EventAddGrowth { get; private set; }

		protected UITaskEventHandleP0 u_EventAddGrowthHandle { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		public UIEventP0 u_EventClickName { get; private set; }

		protected UIEventHandleP0 u_EventClickNameHandle { get; private set; }

		public UIEventP0 u_EventClickValue { get; private set; }

		protected UIEventHandleP0 u_EventClickValueHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CultiveRating_GroupBase)(this)).u_ComSlotYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlotYIUIPrefabSlot")));
			((Item_CultiveRating_GroupBase)(this)).u_ComText_AttributeNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_AttributeNameTextMeshProUGUI")));
			((Item_CultiveRating_GroupBase)(this)).u_ComText_AttributeValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_AttributeValueTextMeshProUGUI")));
			((Item_CultiveRating_GroupBase)(this)).u_ComText_AttributeAddedValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_AttributeAddedValueTextMeshProUGUI")));
			((Item_CultiveRating_GroupBase)(this)).u_EventAddGrowth = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventAddGrowth")));
			((Item_CultiveRating_GroupBase)(this)).u_EventAddGrowthHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_CultiveRating_GroupBase)(this)).u_EventAddGrowth)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventAddGrowthAction))));
			((Item_CultiveRating_GroupBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_CultiveRating_GroupBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CultiveRating_GroupBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
			((Item_CultiveRating_GroupBase)(this)).u_EventClickName = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickName")));
			((Item_CultiveRating_GroupBase)(this)).u_EventClickNameHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CultiveRating_GroupBase)(this)).u_EventClickName)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickNameAction))));
			((Item_CultiveRating_GroupBase)(this)).u_EventClickValue = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickValue")));
			((Item_CultiveRating_GroupBase)(this)).u_EventClickValueHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CultiveRating_GroupBase)(this)).u_EventClickValue)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickValueAction))));
			((Item_CultiveRating_GroupBase)(this)).u_UIItem_CultiveRating_Cell = (Item_CultiveRating_Cell)(YIUIFactory.InstantiateResetToFullScreen<Item_CultiveRating_Cell>((RectTransform)(((Item_CultiveRating_GroupBase)(this)).u_ComSlotYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CultiveRating_Cell"), (UIBase)(((Item_CultiveRating_GroupBase)(this)).u_UIItem_CultiveRating_Cell));
			((Item_CultiveRating_GroupBase)(this)).u_ComSlotYIUIPrefabSlot.rumTimeChildUIBase = ((Item_CultiveRating_GroupBase)(this)).u_UIItem_CultiveRating_Cell;
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Item_CultiveRating_GroupBase)(this)).u_EventAddGrowth)).Remove((UITaskEventHandleP0)(((Item_CultiveRating_GroupBase)(this)).u_EventAddGrowthHandle));
			((UIEventP0)(((Item_CultiveRating_GroupBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_CultiveRating_GroupBase)(this)).u_EventClickHandle));
			((UIEventP0)(((Item_CultiveRating_GroupBase)(this)).u_EventClickName)).Remove((UIEventHandleP0)(((Item_CultiveRating_GroupBase)(this)).u_EventClickNameHandle));
			((UIEventP0)(((Item_CultiveRating_GroupBase)(this)).u_EventClickValue)).Remove((UIEventHandleP0)(((Item_CultiveRating_GroupBase)(this)).u_EventClickValueHandle));
		}

		[AsyncStateMachine(typeof(<OnEventAddGrowthAction>d__57))]
		protected unsafe virtual ETTask OnEventAddGrowthAction()
		{
			<OnEventAddGrowthAction>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnEventClickAction()
		{
		}

		protected virtual void OnEventClickNameAction()
		{
		}

		protected virtual void OnEventClickValueAction()
		{
		}
	}
}
