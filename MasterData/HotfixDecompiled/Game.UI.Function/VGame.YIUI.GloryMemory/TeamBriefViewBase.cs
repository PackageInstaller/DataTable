namespace VGame.YIUI.GloryMemory
{
	public abstract class TeamBriefViewBase : BaseView
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "TeamBriefView";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/TeamBriefView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComTempSlotTipsRectTransform { get; private set; }

		public RectTransform u_ComSlot_BadgesRectTransform { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_BadgesYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComItem_RedPoint_BadgeRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPoint_BadgeUIAnimationAdapter { get; private set; }

		public RectTransform u_ComPanel_SwitchRectTransform { get; private set; }

		public RectTransform u_ComBtn_ExplainRectTransform { get; private set; }

		public RectTransform u_ComItem_RedPointRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter { get; private set; }

		public Item_TeamSlot u_UIItem_TeamSlot_1 { get; private set; }

		public Item_TeamSlot u_UIItem_TeamSlot_2 { get; private set; }

		public Item_TeamSlot u_UIItem_TeamSlot_3 { get; private set; }

		public Item_TeamSlot u_UIItem_TeamSlot_4 { get; private set; }

		public Item_SmallVisualTeamSlot u_UITempTeamSlot { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public Item_TeamLogo u_UIItem_TeamLogo { get; private set; }

		public Item_Dragging_Teamers u_UIItem_Dragging_Teamers { get; private set; }

		public List<Item_TeamSlot> Item_TeamSlotList { get; private set; }

		public UIEventP0 u_EventSwitchPrev { get; private set; }

		protected UIEventHandleP0 u_EventSwitchPrevHandle { get; private set; }

		public UIEventP0 u_EventSwitchNext { get; private set; }

		protected UIEventHandleP0 u_EventSwitchNextHandle { get; private set; }

		public UIEventP0 u_EventClickTeamStory { get; private set; }

		protected UIEventHandleP0 u_EventClickTeamStoryHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((TeamBriefViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((TeamBriefViewBase)(this)).u_ComTempSlotTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTempSlotTipsRectTransform")));
			((TeamBriefViewBase)(this)).u_ComSlot_BadgesRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSlot_BadgesRectTransform")));
			((TeamBriefViewBase)(this)).u_ComSlot_BadgesYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_BadgesYIUIMatchUIElementSlot")));
			((TeamBriefViewBase)(this)).u_ComItem_RedPoint_BadgeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPoint_BadgeRectTransform")));
			((TeamBriefViewBase)(this)).u_ComItem_RedPoint_BadgeUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPoint_BadgeUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = ((TeamBriefViewBase)(this)).u_ComItem_RedPoint_BadgeUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((TeamBriefViewBase)(this)).u_ComPanel_SwitchRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_SwitchRectTransform")));
			((TeamBriefViewBase)(this)).u_ComBtn_ExplainRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_ExplainRectTransform")));
			((TeamBriefViewBase)(this)).u_ComItem_RedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointRectTransform")));
			((TeamBriefViewBase)(this)).u_ComItem_RedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[0] = ((TeamBriefViewBase)(this)).u_ComItem_RedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((TeamBriefViewBase)(this)).u_EventSwitchPrev = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSwitchPrev")));
			((TeamBriefViewBase)(this)).u_EventSwitchPrevHandle = (UIEventHandleP0)(((UIEventP0)(((TeamBriefViewBase)(this)).u_EventSwitchPrev)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSwitchPrevAction))));
			((TeamBriefViewBase)(this)).u_EventSwitchNext = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSwitchNext")));
			((TeamBriefViewBase)(this)).u_EventSwitchNextHandle = (UIEventHandleP0)(((UIEventP0)(((TeamBriefViewBase)(this)).u_EventSwitchNext)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSwitchNextAction))));
			((TeamBriefViewBase)(this)).u_EventClickTeamStory = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickTeamStory")));
			((TeamBriefViewBase)(this)).u_EventClickTeamStoryHandle = (UIEventHandleP0)(((UIEventP0)(((TeamBriefViewBase)(this)).u_EventClickTeamStory)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickTeamStoryAction))));
			((TeamBriefViewBase)(this)).u_UIItem_TeamSlot_1 = (Item_TeamSlot)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamSlot>((string)("Item_TeamSlot_1")));
			((TeamBriefViewBase)(this)).u_UIItem_TeamSlot_2 = (Item_TeamSlot)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamSlot>((string)("Item_TeamSlot_2")));
			((TeamBriefViewBase)(this)).u_UIItem_TeamSlot_3 = (Item_TeamSlot)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamSlot>((string)("Item_TeamSlot_3")));
			((TeamBriefViewBase)(this)).u_UIItem_TeamSlot_4 = (Item_TeamSlot)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamSlot>((string)("Item_TeamSlot_4")));
			((TeamBriefViewBase)(this)).u_UITempTeamSlot = (Item_SmallVisualTeamSlot)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SmallVisualTeamSlot>((string)("TempTeamSlot")));
			((TeamBriefViewBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
			((TeamBriefViewBase)(this)).u_UIItem_TeamLogo = (Item_TeamLogo)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamLogo>((string)("Item_TeamLogo")));
			((TeamBriefViewBase)(this)).u_UIItem_Dragging_Teamers = (Item_Dragging_Teamers)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Dragging_Teamers>((string)("Item_Dragging_Teamers")));
			((TeamBriefViewBase)(this)).Item_TeamSlotList = (List<Item_TeamSlot>)(new List<Item_TeamSlot>(4)
			{
				((TeamBriefViewBase)(this)).u_UIItem_TeamSlot_1,
				((TeamBriefViewBase)(this)).u_UIItem_TeamSlot_2,
				((TeamBriefViewBase)(this)).u_UIItem_TeamSlot_3,
				((TeamBriefViewBase)(this)).u_UIItem_TeamSlot_4
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((TeamBriefViewBase)(this)).u_EventSwitchPrev)).Remove((UIEventHandleP0)(((TeamBriefViewBase)(this)).u_EventSwitchPrevHandle));
			((UIEventP0)(((TeamBriefViewBase)(this)).u_EventSwitchNext)).Remove((UIEventHandleP0)(((TeamBriefViewBase)(this)).u_EventSwitchNextHandle));
			((UIEventP0)(((TeamBriefViewBase)(this)).u_EventClickTeamStory)).Remove((UIEventHandleP0)(((TeamBriefViewBase)(this)).u_EventClickTeamStoryHandle));
		}

		protected virtual void OnEventSwitchPrevAction()
		{
		}

		protected virtual void OnEventSwitchNextAction()
		{
		}

		protected virtual void OnEventClickTeamStoryAction()
		{
		}
	}
}
