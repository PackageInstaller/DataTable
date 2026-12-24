namespace VGame.YIUI.VtuberBlessMain
{
	public abstract class Item_Festival_SelectedBlessingBase : BaseComponent
	{
		public enum EIsTop
		{
			Yes,
			No
		}

		public const string PkgName = "VtuberBlessMain";

		public const string ResName = "Item_Festival_SelectedBlessing";

		public const string ResLoadPath = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_SelectedBlessing.prefab";

		public UIAnimationAdapter u_ComItem_Festival_SelectedBlessingUIAnimationAdapter { get; private set; }

		public FestivalBlessItemWidthWatcher u_ComItem_Festival_SelectedBlessingFestivalBlessItemWidthWatcher { get; private set; }

		public VerticalLayoutGroup u_ComNodeVerticalLayoutGroup { get; private set; }

		public UIStateBinder u_ComIsTop { get; private set; }

		public TextMeshProUGUI u_ComTxt_RankTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_BlessingContent_ExpandTextMeshProUGUI { get; private set; }

		public LayoutElement u_ComTxt_BlessingContent_ExpandLayoutElement { get; private set; }

		public TextMeshProUGUI u_ComTxt_LikeRateTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBtn_ExpandRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Item_Festival_ClickLikeBtn u_UIItem_Festival_ClickLikeBtn { get; private set; }

		public UIEventP0 u_EventClickExpandBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickExpandBtnHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Festival_SelectedBlessingBase)(this)).u_ComItem_Festival_SelectedBlessingUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Festival_SelectedBlessingUIAnimationAdapter")));
			((Item_Festival_SelectedBlessingBase)(this)).u_ComItem_Festival_SelectedBlessingFestivalBlessItemWidthWatcher = (FestivalBlessItemWidthWatcher)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<FestivalBlessItemWidthWatcher>((string)("u_ComItem_Festival_SelectedBlessingFestivalBlessItemWidthWatcher")));
			((Item_Festival_SelectedBlessingBase)(this)).u_ComNodeVerticalLayoutGroup = (VerticalLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VerticalLayoutGroup>((string)("u_ComNodeVerticalLayoutGroup")));
			((Item_Festival_SelectedBlessingBase)(this)).u_ComIsTop = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsTop")));
			((Item_Festival_SelectedBlessingBase)(this)).u_ComTxt_RankTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RankTextMeshProUGUI")));
			((Item_Festival_SelectedBlessingBase)(this)).u_ComTxt_BlessingContent_ExpandTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BlessingContent_ExpandTextMeshProUGUI")));
			((Item_Festival_SelectedBlessingBase)(this)).u_ComTxt_BlessingContent_ExpandLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComTxt_BlessingContent_ExpandLayoutElement")));
			((Item_Festival_SelectedBlessingBase)(this)).u_ComTxt_LikeRateTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LikeRateTextMeshProUGUI")));
			((Item_Festival_SelectedBlessingBase)(this)).u_ComBtn_ExpandRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_ExpandRectTransform")));
			((Item_Festival_SelectedBlessingBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_Festival_SelectedBlessingBase)(this)).u_EventClickExpandBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickExpandBtn")));
			((Item_Festival_SelectedBlessingBase)(this)).u_EventClickExpandBtnHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Festival_SelectedBlessingBase)(this)).u_EventClickExpandBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickExpandBtnAction))));
			((Item_Festival_SelectedBlessingBase)(this)).u_UIItem_Festival_ClickLikeBtn = (Item_Festival_ClickLikeBtn)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Festival_ClickLikeBtn>((string)("Item_Festival_ClickLikeBtn")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_Festival_SelectedBlessingBase)(this)).u_EventClickExpandBtn)).Remove((UIEventHandleP0)(((Item_Festival_SelectedBlessingBase)(this)).u_EventClickExpandBtnHandle));
		}

		protected virtual void OnEventClickExpandBtnAction()
		{
		}

		public virtual void ApplyStateIsTop(EIsTop stateEnum)
		{
			((UIStateBinder)(((Item_Festival_SelectedBlessingBase)(this)).u_ComIsTop)).ApplyState(((int)stateEnum));
		}
	}
}
