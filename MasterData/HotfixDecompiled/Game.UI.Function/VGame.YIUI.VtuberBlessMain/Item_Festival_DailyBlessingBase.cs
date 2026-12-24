namespace VGame.YIUI.VtuberBlessMain
{
	public abstract class Item_Festival_DailyBlessingBase : BaseComponent
	{
		public const string PkgName = "VtuberBlessMain";

		public const string ResName = "Item_Festival_DailyBlessing";

		public const string ResLoadPath = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_DailyBlessing.prefab";

		public UIAnimationAdapter u_ComItem_Festival_DailyBlessingUIAnimationAdapter { get; private set; }

		public FestivalBlessItemWidthWatcher u_ComItem_Festival_DailyBlessingFestivalBlessItemWidthWatcher { get; private set; }

		public VerticalLayoutGroup u_ComNodeVerticalLayoutGroup { get; private set; }

		public TextMeshProUGUI u_ComTxt_BlessingContent_FoldTextMeshProUGUI { get; private set; }

		public LayoutElement u_ComTxt_BlessingContent_FoldLayoutElement { get; private set; }

		public RectTransform u_ComBtn_ExpandRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Item_Festival_ClickLikeBtn u_UIItem_Festival_ClickLikeBtn { get; private set; }

		public UIEventP0 u_EventClickExpandBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickExpandBtnHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Festival_DailyBlessingBase)(this)).u_ComItem_Festival_DailyBlessingUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Festival_DailyBlessingUIAnimationAdapter")));
			((Item_Festival_DailyBlessingBase)(this)).u_ComItem_Festival_DailyBlessingFestivalBlessItemWidthWatcher = (FestivalBlessItemWidthWatcher)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<FestivalBlessItemWidthWatcher>((string)("u_ComItem_Festival_DailyBlessingFestivalBlessItemWidthWatcher")));
			((Item_Festival_DailyBlessingBase)(this)).u_ComNodeVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComNodeVerticalLayoutGroup")));
			((Item_Festival_DailyBlessingBase)(this)).u_ComTxt_BlessingContent_FoldTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BlessingContent_FoldTextMeshProUGUI")));
			((Item_Festival_DailyBlessingBase)(this)).u_ComTxt_BlessingContent_FoldLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComTxt_BlessingContent_FoldLayoutElement")));
			((Item_Festival_DailyBlessingBase)(this)).u_ComBtn_ExpandRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_ExpandRectTransform")));
			((Item_Festival_DailyBlessingBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_Festival_DailyBlessingBase)(this)).u_EventClickExpandBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickExpandBtn")));
			((Item_Festival_DailyBlessingBase)(this)).u_EventClickExpandBtnHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Festival_DailyBlessingBase)(this)).u_EventClickExpandBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickExpandBtnAction))));
			((Item_Festival_DailyBlessingBase)(this)).u_UIItem_Festival_ClickLikeBtn = (Item_Festival_ClickLikeBtn)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Festival_ClickLikeBtn>((string)("Item_Festival_ClickLikeBtn")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_Festival_DailyBlessingBase)(this)).u_EventClickExpandBtn)).Remove((UIEventHandleP0)(((Item_Festival_DailyBlessingBase)(this)).u_EventClickExpandBtnHandle));
		}

		protected virtual void OnEventClickExpandBtnAction()
		{
		}
	}
}
