namespace VGame.YIUI.Common
{
	public abstract class Item_CultiveRating_CellBase : BaseComponent
	{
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

		public const string ResName = "Item_CultiveRating_Cell";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CultiveRating_Cell.prefab";

		public TextMeshProUGUI u_ComText_GradeTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_AddUIButton { get; private set; }

		public CanvasGroup u_ComBtn_AddCanvasGroup { get; private set; }

		public ProceduralImage u_ComImg_AttributeOriginProceduralImage { get; private set; }

		public ProceduralImage u_ComImg_AttributeModifiedProceduralImage { get; private set; }

		public Animator u_ComItem_CultiveRating_CellAnimator { get; private set; }

		public RectTransform u_ComClickRectTransform { get; private set; }

		public UITaskEventP0 u_EventAddGrowth { get; private set; }

		protected UITaskEventHandleP0 u_EventAddGrowthHandle { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CultiveRating_CellBase)(this)).u_ComText_GradeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_GradeTextMeshProUGUI")));
			((Item_CultiveRating_CellBase)(this)).u_ComBtn_AddUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_AddUIButton")));
			((Item_CultiveRating_CellBase)(this)).u_ComBtn_AddCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComBtn_AddCanvasGroup")));
			((Item_CultiveRating_CellBase)(this)).u_ComImg_AttributeOriginProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComImg_AttributeOriginProceduralImage")));
			((Item_CultiveRating_CellBase)(this)).u_ComImg_AttributeModifiedProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComImg_AttributeModifiedProceduralImage")));
			((Item_CultiveRating_CellBase)(this)).u_ComItem_CultiveRating_CellAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_CultiveRating_CellAnimator")));
			((Item_CultiveRating_CellBase)(this)).u_ComClickRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComClickRectTransform")));
			((Item_CultiveRating_CellBase)(this)).u_EventAddGrowth = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventAddGrowth")));
			((Item_CultiveRating_CellBase)(this)).u_EventAddGrowthHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_CultiveRating_CellBase)(this)).u_EventAddGrowth)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventAddGrowthAction))));
			((Item_CultiveRating_CellBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_CultiveRating_CellBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CultiveRating_CellBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Item_CultiveRating_CellBase)(this)).u_EventAddGrowth)).Remove((UITaskEventHandleP0)(((Item_CultiveRating_CellBase)(this)).u_EventAddGrowthHandle));
			((UIEventP0)(((Item_CultiveRating_CellBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_CultiveRating_CellBase)(this)).u_EventClickHandle));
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
	}
}
