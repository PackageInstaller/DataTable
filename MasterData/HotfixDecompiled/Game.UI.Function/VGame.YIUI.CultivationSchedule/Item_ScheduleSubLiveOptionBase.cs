namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_ScheduleSubLiveOptionBase : BaseComponent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAction>d__109 : IAsyncStateMachine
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
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ca;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ca;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ca:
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

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_ScheduleSubLiveOption";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_ScheduleSubLiveOption.prefab";

		public VerticalLayoutGroup u_ComItem_ScheduleSubLiveOptionVerticalLayoutGroup { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComPanel_FreeRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_Free { get; private set; }

		public Image u_ComU_Free_HeadImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_FreeTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_SelectFrameRectTransform { get; private set; }

		public RectTransform u_ComPanel_RequireRectTransform { get; private set; }

		public RectTransform u_ComU_LiveRequireNone { get; private set; }

		public RectTransform u_ComLiveRequire { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_SpecialityGroupYIUIMatchUIElementSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_List2_Content_2YIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComPanel_ExpCardListRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_ExpCardList { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public RectTransform u_ComImg_DisableMaskRectTransform { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComSpecialHeadRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Pressure { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_Head_SmallYIUIMatchUIElementSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_LabelYIUIPrefabSlot { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public Item_Schedule_Option_Label u_UIItem_Schedule_Option_Label { get; private set; }

		public UITaskEventP0 u_EventClick { get; private set; }

		protected UITaskEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComItem_ScheduleSubLiveOptionVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComItem_ScheduleSubLiveOptionVerticalLayoutGroup")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComPanel_FreeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_FreeRectTransform")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComUIAnimationAdapter_Free = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_Free")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((Item_ScheduleSubLiveOptionBase)(this)).u_ComUIAnimationAdapter_Free;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComU_Free_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComU_Free_HeadImage")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComTxt_FreeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_FreeTextMeshProUGUI")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComImg_SelectFrameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectFrameRectTransform")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComPanel_RequireRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_RequireRectTransform")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComU_LiveRequireNone = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComU_LiveRequireNone")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComLiveRequire = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLiveRequire")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComSlot_SpecialityGroupYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_SpecialityGroupYIUIMatchUIElementSlot")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComSlot_List2_Content_2YIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_List2_Content_2YIUIMatchUIElementSlot")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComPanel_ExpCardListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_ExpCardListRectTransform")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComUIAnimationAdapter_ExpCardList = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_ExpCardList")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[0] = ((Item_ScheduleSubLiveOptionBase)(this)).u_ComUIAnimationAdapter_ExpCardList;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComImg_DisableMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_DisableMaskRectTransform")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComSpecialHeadRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSpecialHeadRectTransform")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComTxt_Pressure = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Pressure")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComSlot_Head_SmallYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_Head_SmallYIUIMatchUIElementSlot")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComSlot_LabelYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_LabelYIUIPrefabSlot")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_EventClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClick")));
			((Item_ScheduleSubLiveOptionBase)(this)).u_EventClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((Item_ScheduleSubLiveOptionBase)(this)).u_EventClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickAction))));
			((Item_ScheduleSubLiveOptionBase)(this)).u_UIItem_Schedule_Option_Label = (Item_Schedule_Option_Label)(YIUIFactory.InstantiateResetToFullScreen<Item_Schedule_Option_Label>((RectTransform)(((Item_ScheduleSubLiveOptionBase)(this)).u_ComSlot_LabelYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Schedule_Option_Label"), (UIBase)(((Item_ScheduleSubLiveOptionBase)(this)).u_UIItem_Schedule_Option_Label));
			((Item_ScheduleSubLiveOptionBase)(this)).u_ComSlot_LabelYIUIPrefabSlot.rumTimeChildUIBase = ((Item_ScheduleSubLiveOptionBase)(this)).u_UIItem_Schedule_Option_Label;
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((Item_ScheduleSubLiveOptionBase)(this)).u_EventClick)).Remove((UITaskEventHandleP0)(((Item_ScheduleSubLiveOptionBase)(this)).u_EventClickHandle));
		}

		[AsyncStateMachine(typeof(<OnEventClickAction>d__109))]
		protected unsafe virtual ETTask OnEventClickAction()
		{
			<OnEventClickAction>d__109 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
