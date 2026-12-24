namespace VGame.YIUI.CultivationNightHealing
{
	public abstract class NightHealingViewBase : BaseView
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventCloseDetailsTipAction>d__216 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 3);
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
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e8;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e8;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e8:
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

		public const string PkgName = "CultivationNightHealing";

		public const string ResName = "NightHealingView";

		public const string ResLoadPath = "VGameUI/CultivationNightHealing/Prefabs/NightHealingView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public Animator u_ComNightHealingViewAnimator { get; private set; }

		public CanvasRenderer u_ComMainFuncEntranceCanvasRenderer { get; private set; }

		public UIButton u_ComClickableButton { get; private set; }

		public RectTransform u_ComContainer_ButtonGroupRightRectTransform { get; private set; }

		public RectTransform u_ComBtn_CellboxRectTransform { get; private set; }

		public RectTransform u_ComImgCellboxRedPointRectTransform { get; private set; }

		public UIButton u_ComBtn_ExperienceUIButton { get; private set; }

		public RectTransform u_ComImgExperiRedPointImage { get; private set; }

		public UIButton u_ComBtn_PrepareUIButton { get; private set; }

		public RectTransform u_ComImgPrepareRedPointImage { get; private set; }

		public UIButton u_ComBtn_PhoneUIButton { get; private set; }

		public Image u_ComImgPhoneRedPointImage { get; private set; }

		public RectTransform u_ComNode_pressureValueRectTransform { get; private set; }

		public RectTransform u_ComCloseSubPopRectTransform { get; private set; }

		public UIButton u_ComCloseSubPopUIButton { get; private set; }

		public ClickEventPenetration u_ComCloseSubPopClickEventPenetration { get; private set; }

		public RectTransform u_ComTopOptionsRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComTopOptionsLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public ContentSizeFitter u_ComContentContentSizeFitter { get; private set; }

		public RectTransform u_ComSubEmotionOptionsRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComSubEmotionOptionsLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComSubBattleOptionsRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComSubBattleOptionsLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComSelectOptionsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_EmotionOptionYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Btn_MainYIUIPrefabSlot { get; private set; }

		public UIDataValueFloat u_DataPressureOffset1 { get; private set; }

		public UIDataValueFloat u_DataPressureOffset2 { get; private set; }

		public UIDataValueFloat u_DataPressureOffset3 { get; private set; }

		public UIDataValueFloat u_DataPressureOffset4 { get; private set; }

		public UIDataValueFloat u_DataPressureOffsetX1 { get; private set; }

		public UIDataValueFloat u_DataPressureOffsetX2 { get; private set; }

		public UIDataValueFloat u_DataPressureOffsetX3 { get; private set; }

		public UIDataValueFloat u_DataPressureOffsetX4 { get; private set; }

		public Item_TeamInfoBoard u_UIItem_TeamInfoBoard { get; private set; }

		public CultivationHeaderComp u_UICultivationHeaderComp { get; private set; }

		public Item_NightScheduleTopOption u_UIItem_NightScheduleTopOption { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public UIEventP0 u_EventExperience { get; private set; }

		protected UIEventHandleP0 u_EventExperienceHandle { get; private set; }

		public UIEventP0 u_EventPhone { get; private set; }

		protected UIEventHandleP0 u_EventPhoneHandle { get; private set; }

		public UIEventP0 u_EventPrepare { get; private set; }

		protected UIEventHandleP0 u_EventPrepareHandle { get; private set; }

		public UITaskEventP0 u_EventCloseDetailsTip { get; private set; }

		protected UITaskEventHandleP0 u_EventCloseDetailsTipHandle { get; private set; }

		public UIEventP0 u_EventCellbox { get; private set; }

		protected UIEventHandleP0 u_EventCellboxHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((NightHealingViewBase)(this)).u_ComNightHealingViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComNightHealingViewAnimator")));
			((NightHealingViewBase)(this)).u_ComMainFuncEntranceCanvasRenderer = (CanvasRenderer)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasRenderer>((string)("u_ComMainFuncEntranceCanvasRenderer")));
			((NightHealingViewBase)(this)).u_ComClickableButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickableButton")));
			((NightHealingViewBase)(this)).u_ComContainer_ButtonGroupRightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_ButtonGroupRightRectTransform")));
			((NightHealingViewBase)(this)).u_ComBtn_CellboxRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_CellboxRectTransform")));
			((NightHealingViewBase)(this)).u_ComImgCellboxRedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImgCellboxRedPointRectTransform")));
			((NightHealingViewBase)(this)).u_ComBtn_ExperienceUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ExperienceUIButton")));
			((NightHealingViewBase)(this)).u_ComImgExperiRedPointImage = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImgExperiRedPointImage")));
			((NightHealingViewBase)(this)).u_ComBtn_PrepareUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_PrepareUIButton")));
			((NightHealingViewBase)(this)).u_ComImgPrepareRedPointImage = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImgPrepareRedPointImage")));
			((NightHealingViewBase)(this)).u_ComBtn_PhoneUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_PhoneUIButton")));
			((NightHealingViewBase)(this)).u_ComImgPhoneRedPointImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImgPhoneRedPointImage")));
			((NightHealingViewBase)(this)).u_ComNode_pressureValueRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_pressureValueRectTransform")));
			((NightHealingViewBase)(this)).u_ComCloseSubPopRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCloseSubPopRectTransform")));
			((NightHealingViewBase)(this)).u_ComCloseSubPopUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseSubPopUIButton")));
			((NightHealingViewBase)(this)).u_ComCloseSubPopClickEventPenetration = (ClickEventPenetration)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ClickEventPenetration>((string)("u_ComCloseSubPopClickEventPenetration")));
			((NightHealingViewBase)(this)).u_ComTopOptionsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTopOptionsRectTransform")));
			((NightHealingViewBase)(this)).u_ComTopOptionsLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComTopOptionsLoopVerticalScrollRect")));
			((NightHealingViewBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((NightHealingViewBase)(this)).u_ComContentContentSizeFitter = (ContentSizeFitter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ContentSizeFitter>((string)("u_ComContentContentSizeFitter")));
			((NightHealingViewBase)(this)).u_ComSubEmotionOptionsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSubEmotionOptionsRectTransform")));
			((NightHealingViewBase)(this)).u_ComSubEmotionOptionsLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComSubEmotionOptionsLoopVerticalScrollRect")));
			((NightHealingViewBase)(this)).u_ComSubBattleOptionsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSubBattleOptionsRectTransform")));
			((NightHealingViewBase)(this)).u_ComSubBattleOptionsLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComSubBattleOptionsLoopVerticalScrollRect")));
			((NightHealingViewBase)(this)).u_ComSelectOptionsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectOptionsRectTransform")));
			((NightHealingViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((NightHealingViewBase)(this)).u_ComSlot_EmotionOptionYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_EmotionOptionYIUIPrefabSlot")));
			((NightHealingViewBase)(this)).u_ComSlot_Btn_MainYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_MainYIUIPrefabSlot")));
			((NightHealingViewBase)(this)).u_DataPressureOffset1 = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataPressureOffset1")));
			((NightHealingViewBase)(this)).u_DataPressureOffset2 = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataPressureOffset2")));
			((NightHealingViewBase)(this)).u_DataPressureOffset3 = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataPressureOffset3")));
			((NightHealingViewBase)(this)).u_DataPressureOffset4 = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataPressureOffset4")));
			((NightHealingViewBase)(this)).u_DataPressureOffsetX1 = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataPressureOffsetX1")));
			((NightHealingViewBase)(this)).u_DataPressureOffsetX2 = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataPressureOffsetX2")));
			((NightHealingViewBase)(this)).u_DataPressureOffsetX3 = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataPressureOffsetX3")));
			((NightHealingViewBase)(this)).u_DataPressureOffsetX4 = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataPressureOffsetX4")));
			((NightHealingViewBase)(this)).u_EventExperience = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventExperience")));
			((NightHealingViewBase)(this)).u_EventExperienceHandle = (UIEventHandleP0)(((UIEventP0)(((NightHealingViewBase)(this)).u_EventExperience)).Add((UIEventDelegate)(new UIEventDelegate(OnEventExperienceAction))));
			((NightHealingViewBase)(this)).u_EventPhone = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventPhone")));
			((NightHealingViewBase)(this)).u_EventPhoneHandle = (UIEventHandleP0)(((UIEventP0)(((NightHealingViewBase)(this)).u_EventPhone)).Add((UIEventDelegate)(new UIEventDelegate(OnEventPhoneAction))));
			((NightHealingViewBase)(this)).u_EventPrepare = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventPrepare")));
			((NightHealingViewBase)(this)).u_EventPrepareHandle = (UIEventHandleP0)(((UIEventP0)(((NightHealingViewBase)(this)).u_EventPrepare)).Add((UIEventDelegate)(new UIEventDelegate(OnEventPrepareAction))));
			((NightHealingViewBase)(this)).u_EventCloseDetailsTip = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventCloseDetailsTip")));
			((NightHealingViewBase)(this)).u_EventCloseDetailsTipHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((NightHealingViewBase)(this)).u_EventCloseDetailsTip)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventCloseDetailsTipAction))));
			((NightHealingViewBase)(this)).u_EventCellbox = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCellbox")));
			((NightHealingViewBase)(this)).u_EventCellboxHandle = (UIEventHandleP0)(((UIEventP0)(((NightHealingViewBase)(this)).u_EventCellbox)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCellboxAction))));
			((NightHealingViewBase)(this)).u_UIItem_TeamInfoBoard = (Item_TeamInfoBoard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamInfoBoard>((string)("Item_TeamInfoBoard")));
			((NightHealingViewBase)(this)).u_UICultivationHeaderComp = (CultivationHeaderComp)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationHeaderComp>((string)("CultivationHeaderComp")));
			((NightHealingViewBase)(this)).u_UIItem_NightScheduleTopOption = (Item_NightScheduleTopOption)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_NightScheduleTopOption>((string)("Item_NightScheduleTopOption")));
			((NightHealingViewBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((NightHealingViewBase)(this)).u_EventExperience)).Remove((UIEventHandleP0)(((NightHealingViewBase)(this)).u_EventExperienceHandle));
			((UIEventP0)(((NightHealingViewBase)(this)).u_EventPhone)).Remove((UIEventHandleP0)(((NightHealingViewBase)(this)).u_EventPhoneHandle));
			((UIEventP0)(((NightHealingViewBase)(this)).u_EventPrepare)).Remove((UIEventHandleP0)(((NightHealingViewBase)(this)).u_EventPrepareHandle));
			((UITaskEventP0)(((NightHealingViewBase)(this)).u_EventCloseDetailsTip)).Remove((UITaskEventHandleP0)(((NightHealingViewBase)(this)).u_EventCloseDetailsTipHandle));
			((UIEventP0)(((NightHealingViewBase)(this)).u_EventCellbox)).Remove((UIEventHandleP0)(((NightHealingViewBase)(this)).u_EventCellboxHandle));
		}

		protected virtual void OnEventExperienceAction()
		{
		}

		protected virtual void OnEventPhoneAction()
		{
		}

		protected virtual void OnEventPrepareAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventCloseDetailsTipAction>d__216))]
		protected unsafe virtual ETTask OnEventCloseDetailsTipAction()
		{
			<OnEventCloseDetailsTipAction>d__216 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnEventCellboxAction()
		{
		}
	}
}
