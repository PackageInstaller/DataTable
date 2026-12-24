namespace VGame.YIUI.Common
{
	public abstract class Item_CommonItem_BigBase : BaseComponent
	{
		public enum EItemRarity
		{
			Rarity_Grey,
			Rarity_Green,
			Rarity_Blue,
			Rarity_Purple,
			Rarity_Yellow
		}

		public enum EClicked
		{
			Clicked,
			UnClicked
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_CommonItem_Big";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CommonItem_Big.prefab";

		public UIStateBinder u_ComItem_CommonItem_BigUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_NewTextMeshProUGUI { get; private set; }

		public Image u_ComBtn_ItemImage { get; private set; }

		public YIUIButton u_ComBtn_ItemYIUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComSelectedRectTransform { get; private set; }

		public RectTransform u_ComRedPointRectTransform { get; private set; }

		public UIButton u_ComBtn_AddUIButton { get; private set; }

		public UIStateBinder u_ComBtn_AddUIStateBinder { get; private set; }

		public UIButton u_ComBtn_MinusUIButton { get; private set; }

		public UIStateBinder u_ComBtn_MinusUIStateBinder { get; private set; }

		public UIEventP0 u_EventBtnItem { get; private set; }

		protected UIEventHandleP0 u_EventBtnItemHandle { get; private set; }

		public UIEventP0 u_EventBtnAdd { get; private set; }

		protected UIEventHandleP0 u_EventBtnAddHandle { get; private set; }

		public UIEventP0 u_EventBtnMinus { get; private set; }

		protected UIEventHandleP0 u_EventBtnMinusHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CommonItem_BigBase)(this)).u_ComItem_CommonItem_BigUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_CommonItem_BigUIStateBinder")));
			((Item_CommonItem_BigBase)(this)).u_ComTxt_NewTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NewTextMeshProUGUI")));
			((Item_CommonItem_BigBase)(this)).u_ComBtn_ItemImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBtn_ItemImage")));
			((Item_CommonItem_BigBase)(this)).u_ComBtn_ItemYIUIButton = (YIUIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIButton>((string)("u_ComBtn_ItemYIUIButton")));
			((Item_CommonItem_BigBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_CommonItem_BigBase)(this)).u_ComSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectedRectTransform")));
			((Item_CommonItem_BigBase)(this)).u_ComRedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRedPointRectTransform")));
			((Item_CommonItem_BigBase)(this)).u_ComBtn_AddUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_AddUIButton")));
			((Item_CommonItem_BigBase)(this)).u_ComBtn_AddUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_AddUIStateBinder")));
			((Item_CommonItem_BigBase)(this)).u_ComBtn_MinusUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_MinusUIButton")));
			((Item_CommonItem_BigBase)(this)).u_ComBtn_MinusUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_MinusUIStateBinder")));
			((Item_CommonItem_BigBase)(this)).u_EventBtnItem = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnItem")));
			((Item_CommonItem_BigBase)(this)).u_EventBtnItemHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CommonItem_BigBase)(this)).u_EventBtnItem)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnItemAction))));
			((Item_CommonItem_BigBase)(this)).u_EventBtnAdd = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnAdd")));
			((Item_CommonItem_BigBase)(this)).u_EventBtnAddHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CommonItem_BigBase)(this)).u_EventBtnAdd)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnAddAction))));
			((Item_CommonItem_BigBase)(this)).u_EventBtnMinus = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnMinus")));
			((Item_CommonItem_BigBase)(this)).u_EventBtnMinusHandle = (UIEventHandleP0)(((UIEventP0)(((Item_CommonItem_BigBase)(this)).u_EventBtnMinus)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnMinusAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_CommonItem_BigBase)(this)).u_EventBtnItem)).Remove((UIEventHandleP0)(((Item_CommonItem_BigBase)(this)).u_EventBtnItemHandle));
			((UIEventP0)(((Item_CommonItem_BigBase)(this)).u_EventBtnAdd)).Remove((UIEventHandleP0)(((Item_CommonItem_BigBase)(this)).u_EventBtnAddHandle));
			((UIEventP0)(((Item_CommonItem_BigBase)(this)).u_EventBtnMinus)).Remove((UIEventHandleP0)(((Item_CommonItem_BigBase)(this)).u_EventBtnMinusHandle));
		}

		protected virtual void OnEventBtnItemAction()
		{
		}

		protected virtual void OnEventBtnAddAction()
		{
		}

		protected virtual void OnEventBtnMinusAction()
		{
		}

		public virtual void ApplyStateItemRarity(EItemRarity stateEnum)
		{
			((UIStateBinder)(((Item_CommonItem_BigBase)(this)).u_ComItem_CommonItem_BigUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateClicked(EClicked stateEnum)
		{
			((UIStateBinder)(((Item_CommonItem_BigBase)(this)).u_ComBtn_MinusUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
