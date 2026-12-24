namespace VGame.YIUI.CharacterDetails
{
	public abstract class TwoPeopleStarsViewBase : BaseView
	{
		public enum EItemState
		{
			Normal,
			Lock,
			Activate
		}

		public const string PkgName = "CharacterDetails";

		public const string ResName = "TwoPeopleStarsView";

		public const string ResLoadPath = "VGameUI/CharacterDetails/Prefabs/TwoPeopleStarsView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public Animator u_ComTwoPeopleStarsViewAnimator { get; private set; }

		public RectTransform u_ComLeftPanelRectTransform { get; private set; }

		public UIStateBinder u_ComItemState { get; private set; }

		public Image u_ComLeftIcon_CharacterImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_Medal_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Growth_TitleTextMeshProUGUI { get; private set; }

		public UIButton u_ComImageUIButton { get; private set; }

		public UIButton u_ComBtnSlideUIButton { get; private set; }

		public RectTransform u_ComClose_StyleViewRectTransform { get; private set; }

		public UIStateBinder u_ComItemState_1 { get; private set; }

		public Image u_ComRightIcon_CharacterImage { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal_0 { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal_1 { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal_2 { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal_3 { get; private set; }

		public Item_Attribute u_UIItem_Attribute_1 { get; private set; }

		public Item_Attribute u_UIItem_Attribute_2 { get; private set; }

		public Item_Attribute u_UIItem_Attribute_3 { get; private set; }

		public StyleViewComponent u_UIStyleViewComponent { get; private set; }

		public List<Item_IncreaseMedal> Item_IncreaseMedalList { get; private set; }

		public List<Item_Attribute> Item_AttributeList { get; private set; }

		public UIEventP0 u_EventOpen { get; private set; }

		protected UIEventHandleP0 u_EventOpenHandle { get; private set; }

		public UIEventP0 u_EventCloseTips { get; private set; }

		protected UIEventHandleP0 u_EventCloseTipsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((TwoPeopleStarsViewBase)(this)).u_ComTwoPeopleStarsViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTwoPeopleStarsViewAnimator")));
			((TwoPeopleStarsViewBase)(this)).u_ComLeftPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLeftPanelRectTransform")));
			((TwoPeopleStarsViewBase)(this)).u_ComItemState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItemState")));
			((TwoPeopleStarsViewBase)(this)).u_ComLeftIcon_CharacterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComLeftIcon_CharacterImage")));
			((TwoPeopleStarsViewBase)(this)).u_ComTxt_Medal_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Medal_TitleTextMeshProUGUI")));
			((TwoPeopleStarsViewBase)(this)).u_ComTxt_Growth_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Growth_TitleTextMeshProUGUI")));
			((TwoPeopleStarsViewBase)(this)).u_ComImageUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComImageUIButton")));
			((TwoPeopleStarsViewBase)(this)).u_ComBtnSlideUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnSlideUIButton")));
			((TwoPeopleStarsViewBase)(this)).u_ComClose_StyleViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComClose_StyleViewRectTransform")));
			((TwoPeopleStarsViewBase)(this)).u_ComItemState_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItemState_1")));
			((TwoPeopleStarsViewBase)(this)).u_ComRightIcon_CharacterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComRightIcon_CharacterImage")));
			((TwoPeopleStarsViewBase)(this)).u_EventOpen = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOpen")));
			((TwoPeopleStarsViewBase)(this)).u_EventOpenHandle = (UIEventHandleP0)(((UIEventP0)(((TwoPeopleStarsViewBase)(this)).u_EventOpen)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOpenAction))));
			((TwoPeopleStarsViewBase)(this)).u_EventCloseTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseTips")));
			((TwoPeopleStarsViewBase)(this)).u_EventCloseTipsHandle = (UIEventHandleP0)(((UIEventP0)(((TwoPeopleStarsViewBase)(this)).u_EventCloseTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseTipsAction))));
			((TwoPeopleStarsViewBase)(this)).u_UIItem_IncreaseMedal_0 = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal_0")));
			((TwoPeopleStarsViewBase)(this)).u_UIItem_IncreaseMedal_1 = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal_1")));
			((TwoPeopleStarsViewBase)(this)).u_UIItem_IncreaseMedal_2 = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal_2")));
			((TwoPeopleStarsViewBase)(this)).u_UIItem_IncreaseMedal_3 = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal_3")));
			((TwoPeopleStarsViewBase)(this)).u_UIItem_Attribute_1 = (Item_Attribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Attribute>((string)("Item_Attribute_1")));
			((TwoPeopleStarsViewBase)(this)).u_UIItem_Attribute_2 = (Item_Attribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Attribute>((string)("Item_Attribute_2")));
			((TwoPeopleStarsViewBase)(this)).u_UIItem_Attribute_3 = (Item_Attribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Attribute>((string)("Item_Attribute_3")));
			((TwoPeopleStarsViewBase)(this)).u_UIStyleViewComponent = (StyleViewComponent)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StyleViewComponent>((string)("StyleViewComponent")));
			((TwoPeopleStarsViewBase)(this)).Item_IncreaseMedalList = (List<Item_IncreaseMedal>)(new List<Item_IncreaseMedal>(4)
			{
				((TwoPeopleStarsViewBase)(this)).u_UIItem_IncreaseMedal_0,
				((TwoPeopleStarsViewBase)(this)).u_UIItem_IncreaseMedal_1,
				((TwoPeopleStarsViewBase)(this)).u_UIItem_IncreaseMedal_2,
				((TwoPeopleStarsViewBase)(this)).u_UIItem_IncreaseMedal_3
			});
			((TwoPeopleStarsViewBase)(this)).Item_AttributeList = (List<Item_Attribute>)(new List<Item_Attribute>(3)
			{
				((TwoPeopleStarsViewBase)(this)).u_UIItem_Attribute_1,
				((TwoPeopleStarsViewBase)(this)).u_UIItem_Attribute_2,
				((TwoPeopleStarsViewBase)(this)).u_UIItem_Attribute_3
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((TwoPeopleStarsViewBase)(this)).u_EventOpen)).Remove((UIEventHandleP0)(((TwoPeopleStarsViewBase)(this)).u_EventOpenHandle));
			((UIEventP0)(((TwoPeopleStarsViewBase)(this)).u_EventCloseTips)).Remove((UIEventHandleP0)(((TwoPeopleStarsViewBase)(this)).u_EventCloseTipsHandle));
		}

		protected virtual void OnEventOpenAction()
		{
		}

		protected virtual void OnEventCloseTipsAction()
		{
		}

		public virtual void ApplyStateItemState(EItemState stateEnum)
		{
			((UIStateBinder)(((TwoPeopleStarsViewBase)(this)).u_ComItemState_1)).ApplyState(((int)stateEnum));
		}
	}
}
