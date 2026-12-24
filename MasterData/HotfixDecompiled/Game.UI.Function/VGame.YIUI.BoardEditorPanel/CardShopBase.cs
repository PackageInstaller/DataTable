namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class CardShopBase : BaseComponent
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "CardShop";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/CardShop.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComLevelTxtTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_HelpUIButton { get; private set; }

		public VGameToggleGroup u_ComSwitchToggleGruopVGameToggleGroup { get; private set; }

		public TextMeshProUGUI u_ComTxt_SellTitleTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public RectTransform u_ComBuyRectTransform { get; private set; }

		public TextMeshProUGUI u_ComFreshNumTxtTextMeshProUGUI { get; private set; }

		public ScrollRect u_ComBuyScrollVerticalScrollRect { get; private set; }

		public RectTransform u_ComBuyContentRectTransform { get; private set; }

		public RectTransform u_ComEmpty_BuyRectTransform { get; private set; }

		public RectTransform u_ComRecycleRectTransform { get; private set; }

		public ScrollRect u_ComRecycleScrollVerticalScrollRect { get; private set; }

		public RectTransform u_ComSellContentRectTransform { get; private set; }

		public RectTransform u_ComEmpty_RecycleRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BtnViewYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BtnConfirmYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComCancelPurchaseRectTransform { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_1 { get; private set; }

		public RectTransform u_ComTips_HlepDetailRectTransform { get; private set; }

		public TextMeshProUGUI u_ComHelpTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComHelpListRectTransform { get; private set; }

		public Btn_Battle_CommonSmall u_UIBtn_Battle_CommonSmall { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_Battle_CommonBig { get; private set; }

		protected sealed override void UIBind()
		{
			((CardShopBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((CardShopBase)(this)).u_ComLevelTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLevelTxtTextMeshProUGUI")));
			((CardShopBase)(this)).u_ComBtn_HelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpUIButton")));
			((CardShopBase)(this)).u_ComSwitchToggleGruopVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComSwitchToggleGruopVGameToggleGroup")));
			((CardShopBase)(this)).u_ComTxt_SellTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SellTitleTextMeshProUGUI")));
			((CardShopBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((CardShopBase)(this)).u_ComBuyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBuyRectTransform")));
			((CardShopBase)(this)).u_ComFreshNumTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComFreshNumTxtTextMeshProUGUI")));
			((CardShopBase)(this)).u_ComBuyScrollVerticalScrollRect = (ScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ScrollRect>((string)("u_ComBuyScrollVerticalScrollRect")));
			((CardShopBase)(this)).u_ComBuyContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBuyContentRectTransform")));
			((CardShopBase)(this)).u_ComEmpty_BuyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmpty_BuyRectTransform")));
			((CardShopBase)(this)).u_ComRecycleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRecycleRectTransform")));
			((CardShopBase)(this)).u_ComRecycleScrollVerticalScrollRect = (ScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ScrollRect>((string)("u_ComRecycleScrollVerticalScrollRect")));
			((CardShopBase)(this)).u_ComSellContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSellContentRectTransform")));
			((CardShopBase)(this)).u_ComEmpty_RecycleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmpty_RecycleRectTransform")));
			((CardShopBase)(this)).u_ComSlot_BtnViewYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BtnViewYIUIPrefabSlot")));
			((CardShopBase)(this)).u_ComSlot_BtnConfirmYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BtnConfirmYIUIPrefabSlot")));
			((CardShopBase)(this)).u_ComCancelPurchaseRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCancelPurchaseRectTransform")));
			((CardShopBase)(this)).u_ComUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_1")));
			((CardShopBase)(this)).u_ComTips_HlepDetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_HlepDetailRectTransform")));
			((CardShopBase)(this)).u_ComHelpTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComHelpTxtTextMeshProUGUI")));
			((CardShopBase)(this)).u_ComHelpListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHelpListRectTransform")));
			((CardShopBase)(this)).u_UIBtn_Battle_CommonSmall = (Btn_Battle_CommonSmall)(YIUIFactory.InstantiateResetToFullScreen<Btn_Battle_CommonSmall>((RectTransform)(((CardShopBase)(this)).u_ComSlot_BtnViewYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Battle_CommonSmall"), (UIBase)(((CardShopBase)(this)).u_UIBtn_Battle_CommonSmall));
			((CardShopBase)(this)).u_ComSlot_BtnViewYIUIPrefabSlot.rumTimeChildUIBase = ((CardShopBase)(this)).u_UIBtn_Battle_CommonSmall;
			((CardShopBase)(this)).u_UIBtn_Battle_CommonBig = (Btn_Battle_CommonBig)(YIUIFactory.InstantiateResetToFullScreen<Btn_Battle_CommonBig>((RectTransform)(((CardShopBase)(this)).u_ComSlot_BtnConfirmYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Battle_CommonBig"), (UIBase)(((CardShopBase)(this)).u_UIBtn_Battle_CommonBig));
			((CardShopBase)(this)).u_ComSlot_BtnConfirmYIUIPrefabSlot.rumTimeChildUIBase = ((CardShopBase)(this)).u_UIBtn_Battle_CommonBig;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
