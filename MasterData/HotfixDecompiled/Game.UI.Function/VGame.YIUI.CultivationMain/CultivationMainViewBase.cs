namespace VGame.YIUI.CultivationMain
{
	public abstract class CultivationMainViewBase : BaseView
	{
		public enum EBtn
		{
			Team,
			Shop
		}

		public enum EUnlock
		{
			Unlocked,
			Locked
		}

		public enum EColor
		{
			Nomal,
			NotEnough
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventCoreShopAction>d__218 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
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
							goto IL_00d9;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d9;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d9:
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

		public const string PkgName = "CultivationMain";

		public const string ResName = "CultivationMainView";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/CultivationMainView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComBtn { get; private set; }

		public RectTransform u_ComBtn_CellboxRectTransform { get; private set; }

		public RectTransform u_ComImgCellboxRedPointRectTransform { get; private set; }

		public UIButton u_ComBtn_PrepareUIButton { get; private set; }

		public RectTransform u_ComImgPrepareRedPointImage { get; private set; }

		public UIButton u_ComBtn_PhoneUIButton { get; private set; }

		public Image u_ComImgPhoneRedPointImage { get; private set; }

		public UIAnimationAdapter u_ComItem_GoLiveUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComAvatarSlot_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComAvatarSlot_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComAvatarSlot_3YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComAvatarSlot_4YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComBtn_ScheduleSlotYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_RoleIDTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCultivationInquiryRectTransform { get; private set; }

		public UIButton u_ComNormalUIButton { get; private set; }

		public RectTransform u_ComRedDotRectTransform { get; private set; }

		public RectTransform u_ComGreyRectTransform { get; private set; }

		public RectTransform u_ComRedRectTransform { get; private set; }

		public TextMeshProUGUI u_ComRedDotCountText { get; private set; }

		public RectTransform u_ComCultivationShopRectTransform { get; private set; }

		public UIButton u_ComBtn_ShopUIButton { get; private set; }

		public TextMeshProUGUI u_ComTextShopLevelTextMeshProUGUI { get; private set; }

		public RectTransform u_ComItem_RedPointTxtCntRectTransform { get; private set; }

		public UIButton u_ComBtn_Shop_UpgradeUIButton { get; private set; }

		public UIStateBinder u_ComUnlock { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComTxt_NumUIStateBinder { get; private set; }

		public Tips_NotAchieved u_UITips_NotAchieved { get; private set; }

		public Item_GoLive u_UIItem_GoLive { get; private set; }

		public Item_TeamInfoBoard u_UIItem_TeamInfoBoard { get; private set; }

		public Item_Cultivation_Head u_UIItem_Cultivation_Head_1 { get; private set; }

		public Item_Cultivation_Head u_UIItem_Cultivation_Head_2 { get; private set; }

		public Item_Cultivation_Head u_UIItem_Cultivation_Head_3 { get; private set; }

		public Item_Cultivation_Head u_UIItem_Cultivation_Head_4 { get; private set; }

		public List<Item_Cultivation_Head> Item_Cultivation_HeadList { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public UIEventP0 u_EventInvestigate { get; private set; }

		protected UIEventHandleP0 u_EventInvestigateHandle { get; private set; }

		public UIEventP0 u_EventPhone { get; private set; }

		protected UIEventHandleP0 u_EventPhoneHandle { get; private set; }

		public UIEventP0 u_EventPrepare { get; private set; }

		protected UIEventHandleP0 u_EventPrepareHandle { get; private set; }

		public UIEventP0 u_EventCellBox { get; private set; }

		protected UIEventHandleP0 u_EventCellBoxHandle { get; private set; }

		public UIEventP0 u_EventExperienceUp { get; private set; }

		protected UIEventHandleP0 u_EventExperienceUpHandle { get; private set; }

		public UITaskEventP0 u_EventCoreShop { get; private set; }

		protected UITaskEventHandleP0 u_EventCoreShopHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationMainViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((CultivationMainViewBase)(this)).u_ComBtn = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn")));
			((CultivationMainViewBase)(this)).u_ComBtn_CellboxRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_CellboxRectTransform")));
			((CultivationMainViewBase)(this)).u_ComImgCellboxRedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImgCellboxRedPointRectTransform")));
			((CultivationMainViewBase)(this)).u_ComBtn_PrepareUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_PrepareUIButton")));
			((CultivationMainViewBase)(this)).u_ComImgPrepareRedPointImage = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImgPrepareRedPointImage")));
			((CultivationMainViewBase)(this)).u_ComBtn_PhoneUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_PhoneUIButton")));
			((CultivationMainViewBase)(this)).u_ComImgPhoneRedPointImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImgPhoneRedPointImage")));
			((CultivationMainViewBase)(this)).u_ComItem_GoLiveUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_GoLiveUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((CultivationMainViewBase)(this)).u_ComItem_GoLiveUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((CultivationMainViewBase)(this)).u_ComAvatarSlot_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComAvatarSlot_1YIUIPrefabSlot")));
			((CultivationMainViewBase)(this)).u_ComAvatarSlot_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComAvatarSlot_2YIUIPrefabSlot")));
			((CultivationMainViewBase)(this)).u_ComAvatarSlot_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComAvatarSlot_3YIUIPrefabSlot")));
			((CultivationMainViewBase)(this)).u_ComAvatarSlot_4YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComAvatarSlot_4YIUIPrefabSlot")));
			((CultivationMainViewBase)(this)).u_ComBtn_ScheduleSlotYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComBtn_ScheduleSlotYIUIPrefabSlot")));
			((CultivationMainViewBase)(this)).u_ComTxt_RoleIDTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RoleIDTextMeshProUGUI")));
			((CultivationMainViewBase)(this)).u_ComCultivationInquiryRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCultivationInquiryRectTransform")));
			((CultivationMainViewBase)(this)).u_ComNormalUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComNormalUIButton")));
			((CultivationMainViewBase)(this)).u_ComRedDotRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRedDotRectTransform")));
			((CultivationMainViewBase)(this)).u_ComGreyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGreyRectTransform")));
			((CultivationMainViewBase)(this)).u_ComRedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRedRectTransform")));
			((CultivationMainViewBase)(this)).u_ComRedDotCountText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRedDotCountText")));
			((CultivationMainViewBase)(this)).u_ComCultivationShopRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCultivationShopRectTransform")));
			((CultivationMainViewBase)(this)).u_ComBtn_ShopUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ShopUIButton")));
			((CultivationMainViewBase)(this)).u_ComTextShopLevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextShopLevelTextMeshProUGUI")));
			((CultivationMainViewBase)(this)).u_ComItem_RedPointTxtCntRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointTxtCntRectTransform")));
			((CultivationMainViewBase)(this)).u_ComBtn_Shop_UpgradeUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_Shop_UpgradeUIButton")));
			((CultivationMainViewBase)(this)).u_ComUnlock = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComUnlock")));
			((CultivationMainViewBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((CultivationMainViewBase)(this)).u_ComTxt_NumUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTxt_NumUIStateBinder")));
			((CultivationMainViewBase)(this)).u_EventInvestigate = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventInvestigate")));
			((CultivationMainViewBase)(this)).u_EventInvestigateHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationMainViewBase)(this)).u_EventInvestigate)).Add((UIEventDelegate)(new UIEventDelegate(OnEventInvestigateAction))));
			((CultivationMainViewBase)(this)).u_EventPhone = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventPhone")));
			((CultivationMainViewBase)(this)).u_EventPhoneHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationMainViewBase)(this)).u_EventPhone)).Add((UIEventDelegate)(new UIEventDelegate(OnEventPhoneAction))));
			((CultivationMainViewBase)(this)).u_EventPrepare = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventPrepare")));
			((CultivationMainViewBase)(this)).u_EventPrepareHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationMainViewBase)(this)).u_EventPrepare)).Add((UIEventDelegate)(new UIEventDelegate(OnEventPrepareAction))));
			((CultivationMainViewBase)(this)).u_EventCellBox = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCellBox")));
			((CultivationMainViewBase)(this)).u_EventCellBoxHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationMainViewBase)(this)).u_EventCellBox)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCellBoxAction))));
			((CultivationMainViewBase)(this)).u_EventExperienceUp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventExperienceUp")));
			((CultivationMainViewBase)(this)).u_EventExperienceUpHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationMainViewBase)(this)).u_EventExperienceUp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventExperienceUpAction))));
			((CultivationMainViewBase)(this)).u_EventCoreShop = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventCoreShop")));
			((CultivationMainViewBase)(this)).u_EventCoreShopHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((CultivationMainViewBase)(this)).u_EventCoreShop)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventCoreShopAction))));
			((CultivationMainViewBase)(this)).u_UITips_NotAchieved = (Tips_NotAchieved)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_NotAchieved>((string)("Tips_NotAchieved")));
			((CultivationMainViewBase)(this)).u_UIItem_GoLive = (Item_GoLive)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_GoLive>((string)("Item_GoLive")));
			((CultivationMainViewBase)(this)).u_UIItem_TeamInfoBoard = (Item_TeamInfoBoard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamInfoBoard>((string)("Item_TeamInfoBoard")));
			((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_1 = (Item_Cultivation_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_Cultivation_Head>((RectTransform)(((CultivationMainViewBase)(this)).u_ComAvatarSlot_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Cultivation_Head_1"), (UIBase)(((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_1));
			((CultivationMainViewBase)(this)).u_ComAvatarSlot_1YIUIPrefabSlot.rumTimeChildUIBase = ((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_1;
			((UIBase)(((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_1)).SetState((StateBindTreeNode)(((CultivationMainViewBase)(this)).u_ComAvatarSlot_1YIUIPrefabSlot.StateBindTreeNode));
			((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_2 = (Item_Cultivation_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_Cultivation_Head>((RectTransform)(((CultivationMainViewBase)(this)).u_ComAvatarSlot_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Cultivation_Head_2"), (UIBase)(((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_2));
			((CultivationMainViewBase)(this)).u_ComAvatarSlot_2YIUIPrefabSlot.rumTimeChildUIBase = ((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_2;
			((UIBase)(((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_2)).SetState((StateBindTreeNode)(((CultivationMainViewBase)(this)).u_ComAvatarSlot_2YIUIPrefabSlot.StateBindTreeNode));
			((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_3 = (Item_Cultivation_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_Cultivation_Head>((RectTransform)(((CultivationMainViewBase)(this)).u_ComAvatarSlot_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Cultivation_Head_3"), (UIBase)(((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_3));
			((CultivationMainViewBase)(this)).u_ComAvatarSlot_3YIUIPrefabSlot.rumTimeChildUIBase = ((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_3;
			((UIBase)(((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_3)).SetState((StateBindTreeNode)(((CultivationMainViewBase)(this)).u_ComAvatarSlot_3YIUIPrefabSlot.StateBindTreeNode));
			((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_4 = (Item_Cultivation_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_Cultivation_Head>((RectTransform)(((CultivationMainViewBase)(this)).u_ComAvatarSlot_4YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_Cultivation_Head_4"), (UIBase)(((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_4));
			((CultivationMainViewBase)(this)).u_ComAvatarSlot_4YIUIPrefabSlot.rumTimeChildUIBase = ((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_4;
			((UIBase)(((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_4)).SetState((StateBindTreeNode)(((CultivationMainViewBase)(this)).u_ComAvatarSlot_4YIUIPrefabSlot.StateBindTreeNode));
			((CultivationMainViewBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Big>((RectTransform)(((CultivationMainViewBase)(this)).u_ComBtn_ScheduleSlotYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Big"), (UIBase)(((CultivationMainViewBase)(this)).u_UIBtn_Common_Big));
			((CultivationMainViewBase)(this)).u_ComBtn_ScheduleSlotYIUIPrefabSlot.rumTimeChildUIBase = ((CultivationMainViewBase)(this)).u_UIBtn_Common_Big;
			((UIBase)(((CultivationMainViewBase)(this)).u_UIBtn_Common_Big)).SetState((StateBindTreeNode)(((CultivationMainViewBase)(this)).u_ComBtn_ScheduleSlotYIUIPrefabSlot.StateBindTreeNode));
			((CultivationMainViewBase)(this)).Item_Cultivation_HeadList = (List<Item_Cultivation_Head>)(new List<Item_Cultivation_Head>(ExprUtility.Add((2018297415), (-2018297411)))
			{
				((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_1,
				((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_2,
				((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_3,
				((CultivationMainViewBase)(this)).u_UIItem_Cultivation_Head_4
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationMainViewBase)(this)).u_EventInvestigate)).Remove((UIEventHandleP0)(((CultivationMainViewBase)(this)).u_EventInvestigateHandle));
			((UIEventP0)(((CultivationMainViewBase)(this)).u_EventPhone)).Remove((UIEventHandleP0)(((CultivationMainViewBase)(this)).u_EventPhoneHandle));
			((UIEventP0)(((CultivationMainViewBase)(this)).u_EventPrepare)).Remove((UIEventHandleP0)(((CultivationMainViewBase)(this)).u_EventPrepareHandle));
			((UIEventP0)(((CultivationMainViewBase)(this)).u_EventCellBox)).Remove((UIEventHandleP0)(((CultivationMainViewBase)(this)).u_EventCellBoxHandle));
			((UIEventP0)(((CultivationMainViewBase)(this)).u_EventExperienceUp)).Remove((UIEventHandleP0)(((CultivationMainViewBase)(this)).u_EventExperienceUpHandle));
			((UITaskEventP0)(((CultivationMainViewBase)(this)).u_EventCoreShop)).Remove((UITaskEventHandleP0)(((CultivationMainViewBase)(this)).u_EventCoreShopHandle));
		}

		protected virtual void OnEventInvestigateAction()
		{
		}

		protected virtual void OnEventPhoneAction()
		{
		}

		protected virtual void OnEventPrepareAction()
		{
		}

		protected virtual void OnEventCellBoxAction()
		{
		}

		protected virtual void OnEventExperienceUpAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventCoreShopAction>d__218))]
		protected unsafe virtual ETTask OnEventCoreShopAction()
		{
			<OnEventCoreShopAction>d__218 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void ApplyStateBtn(EBtn stateEnum)
		{
			((UIStateBinder)(((CultivationMainViewBase)(this)).u_ComBtn)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateUnlock(EUnlock stateEnum)
		{
			((UIStateBinder)(((CultivationMainViewBase)(this)).u_ComUnlock)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((CultivationMainViewBase)(this)).u_ComTxt_NumUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
